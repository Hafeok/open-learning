using System.Text;
using Varve.Rdf;
using Varve.Turtle;

namespace Fundament.Domain.Rdf;

/// <summary>
/// The triples of a source's default graph, by subject. It reads them once, because a lookup per property
/// in the source itself makes the app take many seconds to start in the browser.
/// </summary>
public sealed class RdfGraph
{
    private readonly Dictionary<RdfTerm, List<(RdfTerm Predicate, RdfTerm Object)>> triples = new(RdfTerm.Comparer);
    private readonly Dictionary<string, RdfTerm> predicates = [];

    public RdfGraph(IQuadSource source)
    {
        Source = source;
        Dictionary<TermHandle, RdfTerm> terms = new(source.TermComparer);
        using IQuadCursor cursor = source.Match(
            TermHandle.None, TermHandle.None, TermHandle.None, GraphPattern.DefaultGraph);
        while (cursor.MoveNext())
        {
            Quad quad = cursor.Current;
            RdfTerm subject = Externalise(quad.Subject);
            if (!triples.TryGetValue(subject, out List<(RdfTerm, RdfTerm)>? about))
            {
                triples[subject] = about = [];
            }

            about.Add((Externalise(quad.Predicate), Externalise(quad.Object)));
        }

        RdfTerm Externalise(TermHandle handle)
        {
            if (!terms.TryGetValue(handle, out RdfTerm? term))
            {
                terms[handle] = term = source.TryExternalise(handle, out RdfTerm? found)
                    ? found
                    : throw new InvalidOperationException("The source does not know its own term");
            }

            return term;
        }
    }

    public IQuadSource Source { get; }

    /// <param name="turtle">The document.</param>
    /// <param name="validateIris">Checking every IRI is a third of the time it takes to parse in the browser.</param>
    public static RdfGraph Parse(string turtle, bool validateIris = true)
    {
        InMemoryDatasetBuilder builder = new();
        TurtleOptions options = new() { Syntax = RdfSyntax.Turtle, ValidateIris = validateIris };
        ParseResult result = TurtleParser.Parse(
            Encoding.UTF8.GetBytes(turtle),
            (in QuadView quad) => builder.Add(
                quad.Subject.Materialise(), quad.Predicate.Materialise(), quad.Object.Materialise(), null!),
            in options);

        return result.Succeeded
            ? new RdfGraph(builder.ToDataset())
            : throw new FormatException(
                $"Invalid Turtle at line {result.FirstError.Position.Line}, column {result.FirstError.Position.Column}: {result.FirstError.Kind}");
    }

    /// <summary>The ids of everything that is described here.</summary>
    public IEnumerable<string> Ids => triples.Keys.Select(s => s.LocalName()).OfType<string>();

    /// <summary>The id of a subject, and then of everything it leads to, directly or through others.</summary>
    public IEnumerable<string> IdsFrom(RdfTerm subject)
    {
        HashSet<RdfTerm> seen = new(RdfTerm.Comparer) { subject };
        Queue<RdfTerm> next = new(seen);
        while (next.TryDequeue(out RdfTerm? term))
        {
            if (term.LocalName() is { } id)
            {
                yield return id;
            }

            foreach ((_, RdfTerm about) in triples.GetValueOrDefault(term) ?? [])
            {
                if (seen.Add(about))
                {
                    next.Enqueue(about);
                }
            }
        }
    }

    public IEnumerable<RdfTerm> SubjectsOfType(string localName)
    {
        RdfTerm type = Vocabulary.Term(localName);
        return triples.Keys.Where(s => Objects(s, Vocabulary.Type).Contains(type, RdfTerm.Comparer));
    }

    public IEnumerable<RdfTerm> Objects(RdfTerm subject, RdfTerm predicate) =>
        triples.TryGetValue(subject, out List<(RdfTerm Predicate, RdfTerm Object)>? about)
            ? about.Where(t => RdfTerm.Comparer.Equals(t.Predicate, predicate)).Select(t => t.Object)
            : [];

    public IEnumerable<RdfTerm> Objects(RdfTerm subject, string localName)
    {
        if (!predicates.TryGetValue(localName, out RdfTerm? predicate))
        {
            predicates[localName] = predicate = Vocabulary.Term(localName);
        }

        return Objects(subject, predicate);
    }

    public string? Text(RdfTerm subject, string localName) => Objects(subject, localName).FirstOrDefault()?.Value();

    public string RequiredText(RdfTerm subject, string localName) =>
        Text(subject, localName) ?? throw new FormatException($"{subject.Value()} has no {localName}");

    public IReadOnlyList<RdfTerm> List(RdfTerm subject, string localName)
    {
        List<RdfTerm> items = [];
        RdfTerm? node = Objects(subject, localName).FirstOrDefault();
        while (node is not null && !RdfTerm.Comparer.Equals(node, Vocabulary.Nil))
        {
            items.Add(Objects(node, Vocabulary.First).First());
            node = Objects(node, Vocabulary.Rest).FirstOrDefault();
        }

        return items;
    }
}
