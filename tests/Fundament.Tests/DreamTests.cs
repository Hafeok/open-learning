using Fundament.Domain.Content;
using Fundament.Domain.Curriculum;
using Fundament.Domain.Learning;

namespace Fundament.Tests;

public class DreamTests
{
    private const string Profile = "profil-1";

    private static readonly DateTimeOffset At = new(2026, 12, 24, 10, 0, 0, TimeSpan.Zero);

    // omdrejning <- tandhjul <- udveksling, ild <- blanding (from 12 years), and rim beside them all.
    private static readonly ConceptGraph Graph = new(
    [
        Concept("omdrejning"), Concept("tandhjul", "omdrejning"), Concept("udveksling", "tandhjul"),
        Concept("ild"), Concept("blanding", "ild") with { MinAge = 12 }, Concept("rim"),
    ]);

    private static readonly Dream Driver = new("droem-test", "Racerkører", "Hvordan?", "Sådan.", "figur", 1,
    [
        new("Bilen", [new("udveksling", "Gear."), new("tandhjul", "Hjul.")]),
        new("Benzinen", [new("blanding", "Brændstof.")]),
    ]);

    [Theory]
    [InlineData("udveksling", "Gear.")]
    [InlineData("tandhjul", "Hjul.")]
    [InlineData("omdrejning", "Hjul.")]
    [InlineData("ild", "Brændstof.")]
    [InlineData("rim", null)]
    public void A_concept_has_its_own_use_or_that_of_the_nearest_it_carries(string concept, string? expected) =>
        Assert.Equal(expected, Driver.UseOf(concept, Graph)?.Text);

    [Fact]
    public void What_the_child_is_too_young_for_is_gone_from_the_dream_too()
    {
        ConceptGraph young = Graph.ForAge(8);
        Dream seen = Driver.In(young);
        Assert.Equal(["Bilen"], seen.Parts.Select(p => p.Label));
        Assert.Null(seen.UseOf("ild", young));
        Assert.Equal(2, Driver.In(Graph.ForAge(12)).Parts.Count);
    }

    [Fact]
    public void The_newest_choice_leads_and_a_goal_is_a_stop_on_the_way_to_the_dream()
    {
        Progress old = new(Graph, Profile, [Goal(0, "rim")]);
        Assert.Equal(("rim", null), (old.Goal, old.Dream));

        Progress dreaming = new(Graph, Profile, [Goal(0, "rim"), Dream(1)]);
        Assert.Equal((null, "droem-test"), (dreaming.Goal, dreaming.Dream));

        Progress both = new(Graph, Profile, [Dream(1), Goal(2, "tandhjul")]);
        Assert.Equal(("tandhjul", "droem-test"), (both.Goal, both.Dream));
    }

    [Fact]
    public void The_way_to_a_dream_has_each_concept_once_from_the_bottom_up() =>
        Assert.Equal(
            ["ild", "omdrejning", "blanding", "tandhjul", "udveksling"],
            new Progress(Graph, Profile, []).PathTo(Driver.Uses.Select(u => u.ConceptId)));

    private static GoalChosen Goal(int minute, string concept) =>
        new(Guid.NewGuid(), Profile, At.AddMinutes(minute), "test", concept);

    private static DreamChosen Dream(int minute) =>
        new(Guid.NewGuid(), Profile, At.AddMinutes(minute), "test", "droem-test");

    private static Concept Concept(string id, params string[] requires) =>
        new(id, id, new Subject("Test", "Test", 0), requires);
}
