using Fundament.Domain.Rdf;
using Varve.Rdf;

namespace Fundament.Tests;

public class IndexedSourceTests
{
    /// <summary>The check of the content is only as good as this: an answer that lacks a quad would hide a mistake.</summary>
    [Fact]
    public void Every_question_has_the_same_answer_with_and_without_the_index()
    {
        IQuadSource plain = RdfGraph.Parse("""
            @prefix f: <https://example.org/fundament#> .
            f:a a f:Concept ; f:requires f:b , f:c ; f:label "a" .
            f:b a f:Concept ; f:requires f:c ; f:order 1 .
            f:c a f:Concept ; f:list ( f:a 1 "a" ) .
            """).Source;
        IndexedSource indexed = new(plain);
        List<Quad> all = Ask(plain, TermHandle.None, TermHandle.None, TermHandle.None);
        TermHandle[] terms = [TermHandle.None, .. all.SelectMany(q => new[] { q.Subject, q.Predicate, q.Object }).Distinct()];

        foreach (TermHandle subject in terms)
        {
            foreach (TermHandle predicate in terms)
            {
                foreach (TermHandle @object in terms)
                {
                    Assert.Equal(Ask(plain, subject, predicate, @object), Ask(indexed, subject, predicate, @object));
                    Quad quad = new(subject, predicate, @object);
                    Assert.Equal(plain.Contains(in quad), indexed.Contains(in quad));
                }
            }
        }
    }

    private static List<Quad> Ask(IQuadSource source, TermHandle subject, TermHandle predicate, TermHandle @object)
    {
        List<Quad> found = [];
        using IQuadCursor cursor = source.Match(subject, predicate, @object, GraphPattern.DefaultGraph);
        while (cursor.MoveNext())
        {
            found.Add(cursor.Current);
        }

        return found;
    }
}
