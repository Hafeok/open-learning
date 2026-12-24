using Fundament.Domain.Curriculum;
using Fundament.Domain.Learning;

namespace Fundament.Tests;

public class MapTests
{
    private static readonly ConceptGraph Graph = ContentFiles.Package.Graph;
    private static readonly Progress Nothing = new(Graph, "profil-1", []);

    public static TheoryData<string> AllConcepts => [.. Graph.Concepts.Select(c => c.Id)];

    [Fact]
    public void The_map_to_udveksling_has_its_whole_foundation()
    {
        IReadOnlyList<string> slice = MapSlice.TowardsGoal(Graph, Nothing, "udveksling");
        MapLayout layout = new(Graph, slice);

        Assert.All(Graph.Foundation("udveksling").Append("udveksling"), c => Assert.Contains(c, slice));
        Assert.Equal(6, layout.Rows);
        Assert.Contains(layout.Edges, e => e is { From.Concept.Id: "taelle", To.Concept.Id: "omdrejning" });
    }

    [Theory]
    [MemberData(nameof(AllConcepts))]
    public void Any_goal_gives_a_readable_map(string concept)
    {
        IReadOnlyList<string> slice = MapSlice.TowardsGoal(Graph, Nothing, concept);
        MapLayout layout = new(Graph, slice);

        Assert.Contains(concept, slice);
        Assert.InRange(slice.Count, 1, MapSlice.MaxConcepts);
        Assert.Equal(slice.Count, layout.Nodes.Select(n => (n.X, n.Row)).Distinct().Count());
        Assert.All(layout.Edges, e => Assert.True(e.From.Row < e.To.Row));
    }

    [Fact]
    public void Leaving_out_a_concept_keeps_the_connection_through_it()
    {
        MapLayout layout = new(Graph, ["taelle", "gange"]);

        Assert.Single(layout.Edges);
    }
}
