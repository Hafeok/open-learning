using Fundament.Domain.Curriculum;

namespace Fundament.Tests;

public class ConceptGraphTests
{
    private static readonly Subject Sprog = new("Sprog", "Sprog", 0);
    private static readonly ConceptGraph Graph = ContentFiles.Package.Graph;

    [Theory]
    [InlineData("taelle", 0)]
    [InlineData("sammensatte-ord", 4)]
    [InlineData("omdrejning", 1)]
    [InlineData("tandhjul", 6)]
    [InlineData("udveksling", 7)]
    public void Depth_is_the_longest_way_down(string concept, int depth) => Assert.Equal(depth, Graph.Depth(concept));

    [Fact]
    public void Minus_is_not_part_of_the_foundation_of_udveksling()
    {
        Assert.Equal(13, Graph.Foundation("udveksling").Count);
        Assert.DoesNotContain("minus", Graph.Foundation("udveksling"));
    }

    [Fact]
    public void A_cycle_is_refused() => Assert.Throws<InvalidOperationException>(() => new ConceptGraph(
    [
        new Concept("a", "A", Sprog, ["b"]),
        new Concept("b", "B", Sprog, ["a"]),
    ]));

    [Fact]
    public void A_combination_comes_first_among_what_can_be_learned_now()
    {
        ConceptGraph graph = new(
        [
            new Concept("known", "", Sprog, []),
            new Concept("new", "", Sprog, []),
            new Concept("next", "", Sprog, ["new"]),
            new Concept("both", "", Sprog, ["known", "new"]) { Combines = ["known", "new"] },
            new Concept("drawn", "", Sprog, ["known", "new"]) { Combines = ["known", "new"] },
        ]);
        Assert.Equal(["both", "next", "drawn"], graph.Onward(["next", "drawn", "both"], c => c != "drawn"));
    }

    [Fact]
    public void A_requirement_that_does_not_exist_is_refused() => Assert.Throws<InvalidOperationException>(
        () => new ConceptGraph([new Concept("a", "A", Sprog, ["b"])]));

    [Theory]
    [InlineData(null, "easy")]
    [InlineData(12, "easy")]
    [InlineData(13, "above easy heavy")]
    public void A_concept_above_the_age_is_gone_and_so_is_what_stands_on_it(int? age, string visible)
    {
        ConceptGraph graph = new(
        [
            new Concept("easy", "Easy", Sprog, []),
            new Concept("heavy", "Heavy", Sprog, ["easy"], MinAge: 13),
            new Concept("above", "Above", Sprog, ["heavy"]),
        ]);

        ConceptGraph seen = graph.ForAge(age);

        Assert.Equal(visible, string.Join(' ', seen.Concepts.Select(c => c.Id).Order(StringComparer.Ordinal)));
        Assert.Equal(age is 13 ? ["heavy"] : [], seen.Carries("easy"));
    }

    [Fact]
    public void A_line_never_takes_a_step_before_what_it_needs()
    {
        Subject math = new("Matematik", "Matematik", 1);
        ConceptGraph graph = new([Of("a"), Of("b", "a"), Of("c", "b"), Of("d"), Of("e", "f"), Of("f")]);

        // The order wanted decides between those that can be begun. f lies outside the line, so e waits, but is not lost.
        Assert.Equal(["d", "a", "b", "c", "e"], graph.InLine(["e", "c", "d", "b", "a"], _ => true, 5));
        Assert.Equal(["d", "a"], graph.InLine(["e", "c", "d", "b", "a"], _ => true, 2));
        Assert.Equal(["e", "c"], graph.InLine(["e", "c", "d"], c => c is "c" or "d" or "e", 2));

        Concept Of(string id, params string[] requires) => new(id, id, math, requires);
    }
}
