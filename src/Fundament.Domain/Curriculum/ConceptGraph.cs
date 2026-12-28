using System.Globalization;
using Fundament.Domain.Rdf;
using Varve.Rdf;

namespace Fundament.Domain.Curriculum;

/// <summary>A named layer of a subject. Concepts never require anything from a higher one.</summary>
public sealed record Stage(string Id, string Label, int Order);

/// <summary>A kind of subject, like the languages. A column on the map of all subjects.</summary>
public sealed record Family(string Id, string Label, int Order);

/// <summary>
/// A theme that runs through the stages of a subject, like geometry. The ground carries every other subject.
/// It is only shown that way: what a concept cannot do without is still said by its requirements.
/// </summary>
public sealed record Strand(string Id, string Label, int Order = int.MaxValue, bool IsGround = false);

/// <summary>A subject. Without a description in the content, its label is its id and it comes last.</summary>
public sealed record Subject(string Id, string Label, int Order, Family? Family = null);

public sealed record Concept(
    string Id,
    string Label,
    Subject Subject,
    IReadOnlyList<string> Requires,
    string? Goal = null,
    Stage? Stage = null,
    int? MinAge = null,
    Strand? Strand = null)
{
    /// <summary>
    /// What a combination puts together, or nothing for every other concept. All of it is already in the foundation:
    /// a combination teaches what the known makes possible, and nothing new to stand on.
    /// </summary>
    public IReadOnlyList<string> Combines { get; init; } = [];

    /// <summary>Whether an answer is something the child makes, so nothing is right or wrong. It is then tried, not mastered.</summary>
    public bool IsCreation { get; init; }
}

/// <summary>The published concepts and what each of them stands on.</summary>
public sealed class ConceptGraph
{
    private readonly Dictionary<string, Concept> concepts;
    private readonly Dictionary<string, int> depths = [];
    private readonly Dictionary<string, IReadOnlySet<string>> foundations = [];
    private readonly ILookup<string, string> carriedBy;

    public ConceptGraph(IEnumerable<Concept> concepts)
    {
        this.concepts = concepts.ToDictionary(c => c.Id);
        foreach (string id in this.concepts.Keys)
        {
            Resolve(id, []);
        }

        carriedBy = this.concepts.Values
            .SelectMany(c => c.Requires.Select(r => (Required: r, c.Id)))
            .ToLookup(e => e.Required, e => e.Id);
    }

    public IReadOnlyCollection<Concept> Concepts => concepts.Values;

    public Concept this[string id] => concepts[id];

    public bool Contains(string id) => concepts.ContainsKey(id);

    public IReadOnlyList<Subject> Subjects =>
        concepts.Values.Select(c => c.Subject).Distinct().OrderBy(s => s.Order).ThenBy(s => s.Id, StringComparer.Ordinal).ToList();

    /// <summary>The named stages of a subject, from the lowest.</summary>
    public IReadOnlyList<Stage> Stages(string subject) =>
        concepts.Values.Where(c => c.Subject.Id == subject).Select(c => c.Stage).OfType<Stage>().Distinct()
            .OrderBy(s => s.Order).ToList();

    /// <summary>The longest way down to a concept that requires nothing.</summary>
    public int Depth(string id) => depths[id];

    /// <summary>Everything the concept stands on, directly or indirectly.</summary>
    public IReadOnlySet<string> Foundation(string id) => foundations[id];

    /// <summary>The concepts that stand directly on this one.</summary>
    public IEnumerable<string> Carries(string id) => carriedBy[id];

    /// <summary>
    /// Where to go from what has just been opened, best first: what can be learned now, and among that the
    /// combinations, so something new is put to use with the known before the next new thing.
    /// </summary>
    public IEnumerable<string> Onward(IEnumerable<string> opened, Func<string, bool> hasModule) => opened
        .OrderByDescending(hasModule)
        .ThenByDescending(c => concepts[c].Combines.Count > 0);

    /// <summary>
    /// The first few of some concepts as one line to walk: each can be begun once those before it are done. The order given decides
    /// between those that can. When something outside the line has to come first for all of them, the order alone decides.
    /// </summary>
    /// <param name="isMissing">Whether the child could do the concept and has not yet. What has no module holds nobody back.</param>
    public IReadOnlyList<string> InLine(IEnumerable<string> concepts, Func<string, bool> isMissing, int count)
    {
        List<string> left = [.. concepts];
        List<string> line = [];
        while (left.Count > 0 && line.Count < count)
        {
            string next = left.Find(c => Foundation(c).All(f => line.Contains(f) || !isMissing(f))) ?? left[0];
            left.Remove(next);
            line.Add(next);
        }

        return line;
    }

    /// <summary>
    /// The concepts for someone of this age. The others are gone, so nothing that reads the graph can show
    /// them. What stands on a concept with a limit has at least the same one, so the foundation of what is left
    /// is always whole. Without an age, every concept with a limit is left out.
    /// </summary>
    public ConceptGraph ForAge(int? age) =>
        concepts.Keys.All(c => IsFor(c, age)) ? this : new(concepts.Values.Where(c => IsFor(c.Id, age)));

    private bool IsFor(string id, int? age) =>
        Foundation(id).Append(id).All(c => concepts[c].MinAge is not { } limit || age >= limit);

    public static ConceptGraph Read(RdfGraph graph) =>
        new(graph.SubjectsOfType("Concept").Select(t => ReadConcept(graph, t)));

    private static Concept ReadConcept(RdfGraph graph, RdfTerm term)
    {
        RdfTerm subject = graph.Objects(term, "subject").First();
        Stage? stage = graph.Objects(term, "stage").FirstOrDefault() is { } s
            ? new Stage(s.LocalName()!, graph.RequiredText(s, "label"), int.Parse(graph.RequiredText(s, "order"), CultureInfo.InvariantCulture))
            : null;

        return new Concept(
            term.LocalName()!,
            graph.RequiredText(term, "label"),
            new Subject(
                subject.LocalName()!,
                graph.Text(subject, "label") ?? subject.LocalName()!,
                Order(subject),
                graph.Objects(subject, "family").FirstOrDefault() is { } family
                    ? new Family(family.LocalName()!, graph.RequiredText(family, "label"), Order(family))
                    : null),
            graph.Objects(term, "requires").Select(t => t.LocalName()!).Order(StringComparer.Ordinal).ToList(),
            graph.Text(term, "goal"),
            stage,
            graph.Text(term, "minAge") is { } age ? int.Parse(age, CultureInfo.InvariantCulture) : null,
            graph.Objects(term, "strand").FirstOrDefault() is { } strand
                ? new Strand(
                    strand.LocalName()!,
                    graph.RequiredText(strand, "label"),
                    Order(strand),
                    graph.Text(strand, "isGround") == "true")
                : null)
        {
            Combines = graph.Objects(term, "combines").Select(t => t.LocalName()!).Order(StringComparer.Ordinal).ToList(),
            IsCreation = graph.Objects(term, "answerKind").Any(k => k.LocalName() == "answer-creation"),
        };

        int Order(RdfTerm about) =>
            graph.Text(about, "order") is { } order ? int.Parse(order, CultureInfo.InvariantCulture) : int.MaxValue;
    }

    private void Resolve(string id, HashSet<string> visiting)
    {
        if (depths.ContainsKey(id))
        {
            return;
        }

        if (!visiting.Add(id))
        {
            throw new InvalidOperationException($"{id} requires itself, directly or indirectly");
        }

        HashSet<string> foundation = [];
        int depth = 0;
        foreach (string required in concepts[id].Requires)
        {
            if (!concepts.ContainsKey(required))
            {
                throw new InvalidOperationException($"{id} requires {required}, which does not exist");
            }

            Resolve(required, visiting);
            foundation.Add(required);
            foundation.UnionWith(foundations[required]);
            depth = Math.Max(depth, depths[required] + 1);
        }

        visiting.Remove(id);
        depths[id] = depth;
        foundations[id] = foundation;
    }
}
