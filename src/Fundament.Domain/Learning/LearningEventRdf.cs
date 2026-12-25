using System.Buffers;
using System.Globalization;
using System.Text;
using Fundament.Domain.Content;
using Fundament.Domain.Rdf;
using Varve.Rdf;
using Varve.Turtle;

namespace Fundament.Domain.Learning;

/// <summary>Learning events as RDF: the same triples in the store and in an exported file.</summary>
public static class LearningEventRdf
{
    private const string UuidPrefix = "urn:uuid:";

    public static IEnumerable<(RdfTerm Subject, RdfTerm Predicate, RdfTerm Object)> ToTriples(LearningEvent learningEvent)
    {
        RdfTerm subject = Vocabulary.Iri(UuidPrefix + learningEvent.Id.ToString("D"));
        yield return (subject, Vocabulary.Type, Vocabulary.Term(learningEvent.GetType().Name));
        yield return (subject, Vocabulary.Term("profile"), Vocabulary.Term(learningEvent.Profile));
        yield return (subject, Vocabulary.Term("at"), Vocabulary.Typed(
            learningEvent.At.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'", CultureInfo.InvariantCulture), "dateTime"));
        yield return (subject, Vocabulary.Term("device"), Vocabulary.Text(learningEvent.Device));

        switch (learningEvent)
        {
            case StartLevelSet start:
                foreach (string concept in start.Concepts)
                {
                    yield return (subject, Vocabulary.Term("concept"), Vocabulary.Term(concept));
                }

                break;
            case SubjectLevelSet level:
                yield return (subject, Vocabulary.Term("subject"), Vocabulary.Term(level.Subject));
                yield return (subject, Vocabulary.Term("stage"), Vocabulary.Term(level.Stage));
                break;
            case GoalChosen goal:
                yield return (subject, Vocabulary.Term("concept"), Vocabulary.Term(goal.Concept));
                break;
            case DreamChosen dream:
                yield return (subject, Vocabulary.Term("dream"), Vocabulary.Term(dream.Dream));
                break;
            case MarkChosen mark:
                yield return (subject, Vocabulary.Term("mark"), Vocabulary.Text(mark.Mark));
                break;
            case AnswerFormChosen form:
                yield return (subject, Vocabulary.Term("form"), Vocabulary.Text(form.Form.ToString()));
                break;
            case NumberSizeChosen size:
                yield return (subject, Vocabulary.Term("concept"), Vocabulary.Term(size.Concept));
                yield return (subject, Vocabulary.Term("size"),
                    Vocabulary.Typed(size.Size.ToString(CultureInfo.InvariantCulture), "integer"));
                break;
            case TaskAnswered answer:
                yield return (subject, Vocabulary.Term("concept"), Vocabulary.Term(answer.Concept));
                yield return (subject, Vocabulary.Term("task"), Vocabulary.Term(answer.Task));
                yield return (subject, Vocabulary.Term("answer"), Vocabulary.Text(answer.Answer));
                yield return (subject, Vocabulary.Term("correct"), Vocabulary.Typed(answer.Correct ? "true" : "false", "boolean"));
                break;
            case AttemptCompleted attempt:
                yield return (subject, Vocabulary.Term("concept"), Vocabulary.Term(attempt.Concept));
                yield return (subject, Vocabulary.Term("task"), Vocabulary.Term(attempt.Task));
                break;
            default:
                throw new ArgumentException($"Unknown event {learningEvent.GetType().Name}", nameof(learningEvent));
        }
    }

    /// <summary>The complete events of a graph. Anything else in it is ignored.</summary>
    public static IReadOnlyList<LearningEvent> Read(RdfGraph graph) =>
        new[]
            {
                nameof(StartLevelSet), nameof(SubjectLevelSet), nameof(GoalChosen), nameof(TaskAnswered),
                nameof(DreamChosen), nameof(MarkChosen), nameof(AnswerFormChosen), nameof(NumberSizeChosen),
                nameof(AttemptCompleted),
            }
            .SelectMany(type => graph.SubjectsOfType(type).Select(s => ReadEvent(graph, s, type)))
            .OfType<LearningEvent>()
            .OrderBy(e => e.At)
            .ThenBy(e => e.Id)
            .ToList();

    public static string ToTurtle(IEnumerable<LearningEvent> events) => ToTurtle(events.SelectMany(ToTriples));

    internal static string ToTurtle(IEnumerable<(RdfTerm Subject, RdfTerm Predicate, RdfTerm Object)> triples)
    {
        InMemoryDatasetBuilder builder = new();
        List<Quad> quads = [];
        foreach ((RdfTerm s, RdfTerm p, RdfTerm o) in triples)
        {
            quads.Add(new Quad(builder.Internalise(s), builder.Internalise(p), builder.Internalise(o)));
        }

        InMemoryDataset terms = builder.ToDataset();
        ArrayBufferWriter<byte> output = new();
        using (TurtleWriter writer = new(output, new TurtleWriteOptions { Syntax = RdfSyntax.Turtle }))
        {
            writer.DeclarePrefix("f"u8, Encoding.UTF8.GetBytes(Vocabulary.Namespace));
            writer.DeclarePrefix("xsd"u8, Encoding.UTF8.GetBytes(Vocabulary.XsdNamespace));
            foreach (Quad quad in quads)
            {
                writer.Write(in quad, terms);
            }

            writer.Flush();
        }

        return Encoding.UTF8.GetString(output.WrittenSpan);
    }

    private static LearningEvent? ReadEvent(RdfGraph graph, RdfTerm subject, string type)
    {
        string iri = subject.Value();
        if (!iri.StartsWith(UuidPrefix, StringComparison.Ordinal)
            || !Guid.TryParseExact(iri[UuidPrefix.Length..], "D", out Guid id)
            || graph.Objects(subject, "profile").FirstOrDefault()?.LocalName() is not { } profile
            || !DateTimeOffset.TryParse(
                graph.Text(subject, "at"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset at)
            || graph.Text(subject, "device") is not { } device)
        {
            return null;
        }

        List<string> concepts = graph.Objects(subject, "concept").Select(t => t.LocalName()).OfType<string>()
            .Order(StringComparer.Ordinal).ToList();
        if (type == nameof(StartLevelSet))
        {
            return new StartLevelSet(id, profile, at, device, concepts);
        }

        if (type == nameof(SubjectLevelSet))
        {
            return graph.Objects(subject, "subject").FirstOrDefault()?.LocalName() is { } about
                && graph.Objects(subject, "stage").FirstOrDefault()?.LocalName() is { } stage
                    ? new SubjectLevelSet(id, profile, at, device, about, stage)
                    : null;
        }

        if (type == nameof(DreamChosen))
        {
            return graph.Objects(subject, "dream").FirstOrDefault()?.LocalName() is { } dream
                ? new DreamChosen(id, profile, at, device, dream)
                : null;
        }

        if (type == nameof(MarkChosen))
        {
            return graph.Text(subject, "mark") is { } mark ? new MarkChosen(id, profile, at, device, mark) : null;
        }

        if (type == nameof(AnswerFormChosen))
        {
            return Enum.TryParse(graph.Text(subject, "form"), out AnswerForm form)
                ? new AnswerFormChosen(id, profile, at, device, form)
                : null;
        }

        if (concepts.Count != 1)
        {
            return null;
        }

        if (type == nameof(GoalChosen))
        {
            return new GoalChosen(id, profile, at, device, concepts[0]);
        }

        if (type == nameof(NumberSizeChosen))
        {
            return int.TryParse(graph.Text(subject, "size"), NumberStyles.None, CultureInfo.InvariantCulture, out int size)
                ? new NumberSizeChosen(id, profile, at, device, concepts[0], size)
                : null;
        }

        if (graph.Objects(subject, "task").FirstOrDefault()?.LocalName() is not { } task)
        {
            return null;
        }

        if (type == nameof(AttemptCompleted))
        {
            return new AttemptCompleted(id, profile, at, device, task, concepts[0]);
        }

        return graph.Text(subject, "answer") is { } answer
            && graph.Text(subject, "correct") is "true" or "false"
                ? new TaskAnswered(
                    id, profile, at, device, task, concepts[0], answer, graph.Text(subject, "correct") == "true")
                : null;
    }
}
