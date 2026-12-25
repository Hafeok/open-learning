using Varve.Rdf;

namespace Fundament.Tests;

/// <summary>
/// A source with an index on subject, predicate and object. The one it is made from looks through every quad to
/// answer a question, so the time it took to check the content against the shapes grew with the square of the
/// content. It must not change after this is made.
/// </summary>
internal sealed class IndexedSource : IQuadSource
{
    private readonly IQuadSource source;
    private readonly List<Quad> all = [];
    private readonly Dictionary<TermHandle, List<Quad>> bySubject;
    private readonly Dictionary<TermHandle, List<Quad>> byPredicate;
    private readonly Dictionary<TermHandle, List<Quad>> byObject;

    public IndexedSource(IQuadSource source)
    {
        this.source = source;
        bySubject = new(source.TermComparer);
        byPredicate = new(source.TermComparer);
        byObject = new(source.TermComparer);
        using IQuadCursor cursor = source.Match(TermHandle.None, TermHandle.None, TermHandle.None, GraphPattern.Any);
        while (cursor.MoveNext())
        {
            Quad quad = cursor.Current;
            all.Add(quad);
            Add(bySubject, quad.Subject, quad);
            Add(byPredicate, quad.Predicate, quad);
            Add(byObject, quad.Object, quad);
        }
    }

    public IEqualityComparer<TermHandle> TermComparer => source.TermComparer;

    public bool TryInternalise(RdfTerm term, out TermHandle handle) => source.TryInternalise(term, out handle);

    public bool TryExternalise(TermHandle handle, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out RdfTerm? term) =>
        source.TryExternalise(handle, out term);

    public bool TryGetInlineValue(TermHandle handle, out InlineValue value) => source.TryGetInlineValue(handle, out value);

    public bool TryGetTripleTermComponents(TermHandle handle, out TermHandle subject, out TermHandle predicate, out TermHandle @object) =>
        source.TryGetTripleTermComponents(handle, out subject, out predicate, out @object);

    public bool Contains(in Quad quad)
    {
        Quad wanted = quad;
        return Smallest(quad.Subject, quad.Predicate, quad.Object).Any(q =>
            Is(q.Subject, wanted.Subject) && Is(q.Predicate, wanted.Predicate) && Is(q.Object, wanted.Object) && Is(q.Graph, wanted.Graph));
    }

    public IQuadCursor Match(TermHandle subject, TermHandle predicate, TermHandle @object, GraphPattern graph) =>
        new Cursor(Find(subject, predicate, @object, graph).GetEnumerator());

    public CardinalityEstimate Estimate(TermHandle subject, TermHandle predicate, TermHandle @object, GraphPattern graph) =>
        CardinalityEstimate.Estimated(new QuadCount(Smallest(subject, predicate, @object).Count));

    private IEnumerable<Quad> Find(TermHandle subject, TermHandle predicate, TermHandle @object, GraphPattern graph) =>
        Smallest(subject, predicate, @object).Where(q =>
            (subject.IsNone || Is(q.Subject, subject))
            && (predicate.IsNone || Is(q.Predicate, predicate))
            && (@object.IsNone || Is(q.Object, @object))
            && graph.Matches(q.Graph));

    // The shortest list that holds every quad with these terms.
    private List<Quad> Smallest(TermHandle subject, TermHandle predicate, TermHandle @object)
    {
        List<Quad> smallest = all;
        Consider(bySubject, subject);
        Consider(byPredicate, predicate);
        Consider(byObject, @object);
        return smallest;

        void Consider(Dictionary<TermHandle, List<Quad>> index, TermHandle term)
        {
            if (!term.IsNone && (index.GetValueOrDefault(term) ?? []) is var found && found.Count < smallest.Count)
            {
                smallest = found;
            }
        }
    }

    private bool Is(TermHandle one, TermHandle other) => source.TermComparer.Equals(one, other);

    private static void Add(Dictionary<TermHandle, List<Quad>> index, TermHandle term, Quad quad)
    {
        if (!index.TryGetValue(term, out List<Quad>? quads))
        {
            index[term] = quads = [];
        }

        quads.Add(quad);
    }

    private sealed class Cursor(IEnumerator<Quad> quads) : IQuadCursor
    {
        public Quad Current => quads.Current;

        public bool MoveNext() => quads.MoveNext();

        public void Dispose() => quads.Dispose();
    }
}
