using Fundament.Domain.Curriculum;

namespace Fundament.Tests;

public class SkillTreeTests
{
    private static readonly Subject Math = new("Matematik", "Matematik", 1);
    private static readonly ConceptGraph Graph = ContentFiles.Package.Graph;
    private static readonly SkillTree Whole = new(Graph, c => ContentFiles.Package.ModuleFor(c) is not null);

    [Fact]
    public void A_module_lies_in_the_tier_after_the_last_it_needs()
    {
        // a carries b and d, b carries c, and c carries d. b has no module.
        ConceptGraph graph = new([Of("a"), Of("b", "a"), Of("c", "b"), Of("d", "a", "c"), Of("e", "d"), Of("f"), Of("g", "f", "d")]);
        SkillTree tree = new(graph, c => c != "b");

        Assert.Equal(
            [("a", 0), ("f", 0), ("c", 1), ("d", 2), ("e", 3), ("g", 3)],
            tree.Nodes.Select(n => (n.Concept.Id, n.Tier)).OrderBy(n => n.Tier).ThenBy(n => n.Id));
        Assert.Equal(
            ["a-c", "c-d", "d-e", "d-g", "f-g"],
            tree.Edges.Select(e => $"{e.From.Concept.Id}-{e.To.Concept.Id}").Order());
        Assert.Equal([1, 2], tree.Edges.Single(e => e.From.Concept.Id == "f").Through.Select(p => p.Tier));
    }

    [Fact]
    public void Every_module_is_there_once_and_after_what_it_needs()
    {
        List<string> order = [.. Whole.Nodes.Select(n => n.Concept.Id)];

        Assert.Equal(ContentFiles.Package.Modules.Select(m => m.ConceptId).Order(), order.Order());
        Assert.All(order.Index(), c => Assert.DoesNotContain(order.Skip(c.Index), Graph.Foundation(c.Item).Contains));
        Assert.All(Whole.Edges, e => Assert.Equal(e.To.Tier - e.From.Tier - 1, e.Through.Count));
    }

    [Fact]
    public void No_module_lies_on_another_or_outside()
    {
        Assert.All(Whole.Nodes, n => Assert.InRange(n.X, 0.499, Whole.Width - 0.499));
        Assert.All(Whole.Nodes.GroupBy(n => n.Tier), tier =>
            Assert.All(tier.Zip(tier.Skip(1)), pair => Assert.True(pair.Second.X - pair.First.X > 0.999)));
    }

    [Fact]
    public void Without_modules_there_is_an_empty_tree()
    {
        SkillTree tree = new(Graph, _ => false);

        Assert.Empty(tree.Nodes);
        Assert.Equal(0, tree.Tiers);
    }

    private static Concept Of(string id, params string[] requires) => new(id, id, Math, requires);
}
