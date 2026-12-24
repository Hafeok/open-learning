using System.Globalization;
using System.Text.RegularExpressions;
using Fundament.Domain.Content;
using Fundament.Domain.Curriculum;
using Fundament.Domain.Rdf;
using Varve.Rdf;

namespace Fundament.Tests;

/// <summary>
/// What the shape of the graph says about the content. Cycles, unknown concepts and higher stages are refused in
/// <see cref="ContentTests"/>.
/// A finding that waits for the owner of the content stands in a list here. The lists must match exactly, so a new
/// mistake fails, and so does an entry that has been fixed but not removed.
/// </summary>
public class ContentGraphTests
{
    private static readonly string[] KnownIsolated = [];

    private static readonly string[] KnownGrades = [];

    private static readonly string[] KnownArithmetic = [];

    /// <summary>Maths the child can learn, but not yet put together with the rest. The next combination is chosen here.</summary>
    private static readonly string[] KnownUncombined = [];

    /// <summary>Modules where one of the two forms has fewer tasks than a module must have.</summary>
    private static readonly string[] KnownThinForms = ["tandhjul has 5 tasks for Figure"];

    private static readonly RdfGraph Rdf = RdfGraph.Parse(string.Join('\n', ContentFiles.Turtle));
    private static readonly ConceptGraph Graph = ContentFiles.Package.Graph;

    [Fact]
    public void No_requirement_is_already_given_by_another() => Assert.Empty(Redundant(Graph));

    [Fact]
    public void A_redundant_requirement_is_found() =>
        Assert.Equal(["c -> a"], Redundant(GraphOf(("a", []), ("b", ["a"]), ("c", ["a", "b"]))));

    [Fact]
    public void Related_concepts_do_not_already_stand_on_each_other() =>
        Assert.DoesNotContain(Related, r => Graph.Foundation(r.From).Contains(r.To) || Graph.Foundation(r.To).Contains(r.From));

    [Fact]
    public void Every_concept_is_connected_to_another()
    {
        HashSet<string> related = Related.SelectMany(r => new[] { r.From, r.To }).ToHashSet();
        AssertKnown(KnownIsolated, Graph.Concepts
            .Where(c => c.Requires.Count == 0 && !Graph.Carries(c.Id).Any() && !related.Contains(c.Id))
            .Select(c => c.Id));
    }

    [Fact]
    public void No_concept_belongs_to_an_earlier_grade_than_what_it_requires()
    {
        Dictionary<string, int> grades = Rdf.SubjectsOfType("Concept")
            .Where(c => Rdf.Text(c, "gradeBand") is not null)
            .ToDictionary(c => c.LocalName()!, c => int.Parse(Rdf.Text(c, "gradeBand")!, CultureInfo.InvariantCulture));
        AssertKnown(KnownGrades, EarlierThanRequired(Graph, grades));
    }

    [Fact]
    public void An_earlier_grade_is_found_also_through_a_concept_without_one() =>
        Assert.Equal(["c (3) -> a (9)"], EarlierThanRequired(
            GraphOf(("a", []), ("b", ["a"]), ("c", ["b"])), new() { ["a"] = 9, ["c"] = 3 }));

    [Fact]
    public void Everything_below_a_module_has_a_module() =>
        Assert.Empty(ContentFiles.Package.Modules.SelectMany(m => Graph.Foundation(m.ConceptId)
            .Where(below => ContentFiles.Package.ModuleFor(below) is null)
            .Select(below => $"{m.ConceptId} stands on {below}")));

    /// <summary>In a module with both forms the child meets only the chosen one, so the other tasks are hidden.</summary>
    [Fact]
    public void A_module_has_tasks_enough_in_each_form_the_child_can_choose() =>
        AssertKnown(KnownThinForms,
            from module in ContentFiles.Package.Modules
            let forms = module.Tasks.Select(t => t.Form).OfType<AnswerForm>().Distinct().ToList()
            where forms.Count > 1
            from form in forms
            let count = module.Tasks.Count(t => t.Form is null || t.Form == form)
            where count < 8
            select $"{module.ConceptId} has {count} tasks for {form}");

    /// <summary>
    /// What a combination stands on is used in it too, so counting does not need one of its own.
    /// </summary>
    [Fact]
    public void Maths_with_a_module_is_put_together_with_the_rest()
    {
        HashSet<string> used = Graph.Concepts
            .Where(c => c.Combines.Count > 0 && ContentFiles.Package.ModuleFor(c.Id) is not null)
            .SelectMany(c => Graph.Foundation(c.Id).Append(c.Id))
            .ToHashSet();
        AssertKnown(KnownUncombined, ContentFiles.Package.Modules.Select(m => m.ConceptId)
            .Where(c => Graph[c].Subject.Id == "Matematik" && !used.Contains(c)));
    }

    /// <summary>
    /// Only arithmetic that is written out between two numbers is seen. A task the child must calculate, whose texts do not
    /// say so, passes.
    /// </summary>
    [Fact]
    public void A_module_only_uses_the_arithmetic_it_stands_on() =>
        AssertKnown(KnownArithmetic, ContentFiles.Package.Modules.SelectMany(m => TextsOf(m)
            .SelectMany(ArithmeticIn)
            .Distinct()
            .Where(used => used != m.ConceptId && !Graph.Foundation(m.ConceptId).Contains(used))
            .Select(used => $"{m.ConceptId} uses {used}")));

    [Theory]
    [InlineData("1500 plus 38 er 1538.", "plus")]
    [InlineData("Søjlen er på 7, og {a:7 gange 5} er 35.", "gange")]
    [InlineData("24 delt med 8 er 3, og 3 minus 1 er 2.", "minus dele")]
    [InlineData("Hvad er 3 · 4 + 2?", "plus gange")]
    [InlineData("Batteriet har plus og minus. Der er minus 5 grader kl. 12:30.", "")]
    [InlineData("Pilen drejer 3 gange rundt.", "")]
    public void Arithmetic_is_found_between_numbers(string text, string expected) =>
        Assert.Equal(expected, string.Join(' ', ArithmeticIn(text)));

    private static IEnumerable<(string From, string To)> Related => Rdf.SubjectsOfType("Concept")
        .SelectMany(c => Rdf.Objects(c, "related").Select(r => (c.LocalName()!, r.LocalName()!)));

    private static ConceptGraph GraphOf(params (string Id, string[] Requires)[] concepts) =>
        new(concepts.Select(c => new Concept(c.Id, c.Id, new Subject("Test", "Test", 0), c.Requires)));

    private static IEnumerable<string> Redundant(ConceptGraph graph) => graph.Concepts.SelectMany(c => c.Requires
        .Where(r => c.Requires.Any(other => graph.Foundation(other).Contains(r)))
        .Select(r => $"{c.Id} -> {r}"));

    /// <summary>
    /// Follows the requirements down to the nearest concepts with a grade, so each mistake is reported once, where
    /// it is made.
    /// </summary>
    private static IEnumerable<string> EarlierThanRequired(ConceptGraph graph, Dictionary<string, int> grades)
    {
        return graph.Concepts.Where(c => grades.ContainsKey(c.Id)).SelectMany(c => NearestWithGrade(c.Id)
            .Distinct()
            .Where(r => grades[r] > grades[c.Id])
            .Select(r => $"{c.Id} ({grades[c.Id]}) -> {r} ({grades[r]})"));

        IEnumerable<string> NearestWithGrade(string id) =>
            graph[id].Requires.SelectMany(r => grades.ContainsKey(r) ? [r] : NearestWithGrade(r));
    }

    private static IEnumerable<string> TextsOf(Module module) => module.Steps.Select(s => s.Text)
        .Append(module.Question)
        .Concat(module.Tasks
            .Concat(module.Templates.Select(t => t.Create(module.SizeUpTo(module.Sizes[0]), new Random(1))).OfType<LearningTask>())
            .SelectMany(t => new[] { t.Prompt, t.Hint, t.Because }));

    private static IEnumerable<string> ArithmeticIn(string text)
    {
        string plain = MarkedText.Plain(text);
        return new[] { ("plus", @"plus|\+"), ("minus", "minus|−"), ("gange", "gange|·"), ("dele", "delt med|:") }
            .Where(o => Regex.IsMatch(plain, $@"\d ({o.Item2}) \d"))
            .Select(o => o.Item1);
    }

    private static void AssertKnown(IEnumerable<string> known, IEnumerable<string> found) =>
        Assert.Equal(known.Order(StringComparer.Ordinal), found.Order(StringComparer.Ordinal));
}
