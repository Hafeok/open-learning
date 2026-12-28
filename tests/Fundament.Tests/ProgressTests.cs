using Fundament.Domain.Curriculum;
using Fundament.Domain.Learning;

namespace Fundament.Tests;

public class ProgressTests
{
    private const string Profile = "profil-1";
    private static readonly ConceptGraph Graph = ContentFiles.Package.Graph;
    private int minute;

    [Fact]
    public void The_example_in_the_domain_model_holds()
    {
        Progress progress = Project(Start("gange"), Goal("udveksling"));

        Assert.Equal(ConceptState.Known, progress.State("taelle"));
        Assert.Equal(ConceptState.Known, progress.State("plus"));
        Assert.Equal(ConceptState.Known, progress.State("gange"));
        Assert.Equal(ConceptState.Open, progress.State("dele"));
        Assert.Equal(ConceptState.Later, progress.State("udveksling"));
        Assert.Equal(
            ["alfabet", "lyd-og-bogstav", "omdrejning", "lyde-i-ord", "dele", "laese-ord", "forhold", "sammensatte-ord", "maskinord", "tandhjul", "udveksling"],
            progress.PathTo("udveksling"));
    }

    [Fact]
    public void Five_different_correct_tasks_master_a_concept()
    {
        LearningEvent[] four = [.. Enumerable.Range(1, 4).Select(i => Answer($"t{i}", true))];

        Assert.NotEqual(ConceptState.Mastered, Project(four).State("sammensatte-ord"));
        Assert.NotEqual(ConceptState.Mastered, Project([.. four, Answer("t4", true)]).State("sammensatte-ord"));
        Assert.Equal(ConceptState.Mastered, Project([.. four, Answer("t5", true)]).State("sammensatte-ord"));
    }

    [Fact]
    public void Mastery_has_the_time_of_the_fifth_correct_task_in_whatever_order_the_events_come()
    {
        LearningEvent[] events =
        [
            Answer("t1", true), Answer("t1", true), Answer("t2", true), Answer("t3", false),
            Answer("t3", true), Answer("t4", true), Answer("t5", true), Answer("t6", true),
        ];

        Assert.Equal(events[6].At, Project([.. events.Reverse()]).MasteredAt("sammensatte-ord"));
        Assert.Null(Project(events[..6]).MasteredAt("sammensatte-ord"));
    }

    [Fact]
    public void He_can_go_back_to_his_last_answer_to_each_task()
    {
        LearningEvent[] events = [Answer("t1", false), Answer("t2", true), Answer("t1", true)];

        Assert.Equal([events[1], events[2]], Project(events).LastAnswers("sammensatte-ord"));
        Assert.Empty(Project(events).LastAnswers("plus"));
    }

    [Fact]
    public void Where_he_left_off_is_the_concept_he_last_answered_in()
    {
        Assert.Null(Project(Goal("udveksling")).Latest);
        Assert.Equal("sammensatte-ord", Project(Answer("t1", true), Goal("udveksling")).Latest);
        Assert.Equal("sammensatte-ord", Project(Answer("t1", false)).Latest);
    }

    [Fact]
    public void Wrong_answers_never_take_mastery_away()
    {
        LearningEvent[] events =
        [
            .. Enumerable.Range(1, 5).Select(i => Answer($"t{i}", true)),
            .. Enumerable.Range(1, 9).Select(_ => Answer("t1", false)),
        ];

        Assert.Equal(ConceptState.Mastered, Project(events).State("sammensatte-ord"));
    }

    [Fact]
    public void Mastery_opens_what_stands_on_it()
    {
        Progress progress = Project(
            [Start("laese-ord"), .. Enumerable.Range(1, 5).Select(i => Answer($"t{i}", true))]);

        Assert.Equal(ConceptState.Open, progress.State("maskinord"));
    }

    [Fact]
    public void Five_wrong_with_no_correct_between_is_stuck()
    {
        LearningEvent[] wrong = [.. Enumerable.Range(1, 5).Select(_ => Answer("t1", false))];

        Assert.False(Project(wrong[..4]).IsStuck("sammensatte-ord"));
        Assert.True(Project(wrong).IsStuck("sammensatte-ord"));
        Assert.False(Project([.. wrong, Answer("t1", true)]).IsStuck("sammensatte-ord"));
    }

    [Fact]
    public void The_order_of_import_does_not_matter()
    {
        LearningEvent[] events = [Goal("dele"), Start("plus"), Goal("maskinord"), Start("laese-ord")];

        Progress progress = Project([.. events.Reverse()]);

        Assert.Equal("maskinord", progress.Goal);
        Assert.Equal(["laese-ord"], progress.StartLevel);
    }

    [Fact]
    public void A_level_makes_the_stages_below_it_known_with_what_they_stand_on()
    {
        Progress progress = Project(Level("Fysik", "Love"));

        Assert.All(Graph.Concepts.Where(c => c.Subject.Id == "Fysik" && c.Stage!.Order < 3),
            c => Assert.Equal(ConceptState.Known, progress.State(c.Id)));
        Assert.Equal(ConceptState.Known, progress.State("gange"));
        Assert.NotEqual(ConceptState.Known, progress.State("vaegtstangsreglen"));
    }

    [Fact]
    public void The_lowest_level_makes_nothing_known() =>
        Assert.DoesNotContain(Graph.Concepts,
            c => Project(Level("Matematik", "Tal og former")).State(c.Id) == ConceptState.Known);

    [Fact]
    public void Going_up_keeps_the_concepts_chosen_one_by_one()
    {
        LearningEvent[] before = [Start("gange", "laese-ord")];
        string[] known = Known(Project(before));

        Progress progress = Project([.. before, Level("Matematik", "Regnearter")]);

        Assert.Equal(["gange", "laese-ord"], progress.StartLevel);
        Assert.Superset(known.ToHashSet(), Known(progress).ToHashSet());
        Assert.Equal(ConceptState.Known, progress.State("spejling"));
    }

    [Fact]
    public void Going_down_lets_go_of_what_is_above_in_that_subject_only()
    {
        Progress progress = Project(Start("gange", "laese-ord"), Level("Matematik", "Tal og former"));

        Assert.Equal(["laese-ord"], progress.StartLevel);
        Assert.NotEqual(ConceptState.Known, progress.State("gange"));
    }

    [Fact]
    public void The_last_level_in_a_subject_counts() =>
        Assert.Equal(StageId("Matematik", "Regnearter"),
            Project(Level("Matematik", "Modeller"), Level("Fysik", "Love"), Level("Matematik", "Regnearter")).Level("Matematik"));

    [Fact]
    public void Profiles_do_not_affect_each_other() =>
        Assert.Null(new Progress(Graph, "profil-2", [Goal("dele")]).Goal);

    private static string[] Known(Progress progress) =>
        [.. Graph.Concepts.Select(c => c.Id).Where(c => progress.State(c) == ConceptState.Known)];

    private static string StageId(string subject, string label) => Graph.Stages(subject).Single(s => s.Label == label).Id;

    [Fact]
    public void A_profile_is_untouched_until_an_answer_or_a_level()
    {
        Assert.True(Project().IsUntouched);
        Assert.False(Project(Level("Matematik", "Tal og former")).IsUntouched);
        Assert.False(Project(Start("gange")).IsUntouched);
        Assert.False(Project(Answer("t1", false)).IsUntouched);
    }

    [Fact]
    public void Five_finished_attempts_make_a_concept_without_right_answers_tried_and_open_the_way()
    {
        ConceptGraph graph = Stories();
        LearningEvent[] four = [.. Enumerable.Range(1, 4).Select(i => Attempt($"t{i}", "story"))];
        Progress before = new(graph, Profile, four);
        Progress after = new(graph, Profile, [.. four, Attempt("t4", "story")]);

        Assert.Equal(ConceptState.Open, before.State("story"));
        Assert.Equal(ConceptState.Later, before.State("book"));
        Assert.Equal(["story", "book"], before.PathTo("book"));
        Assert.Null(before.TriedAt("story"));
        Assert.True(before.HasSolved("story", "t4"));
        Assert.Equal("story", before.Latest);

        // The same task once more is an attempt too.
        Assert.Equal(ConceptState.Tried, after.State("story"));
        Assert.Equal(5, after.Laid("story"));
        Assert.Equal(ConceptState.Open, after.State("book"));
        Assert.Equal(["book"], after.PathTo("book"));
        Assert.NotNull(after.TriedAt("story"));
    }

    [Fact]
    public void Attempts_do_not_carry_a_concept_with_right_answers()
    {
        Progress progress = new(Stories(), Profile, Enumerable.Range(1, 5).Select(i => Attempt($"t{i}", "book")));

        Assert.Equal(ConceptState.Later, progress.State("book"));
        Assert.Equal(0, progress.Laid("book"));
    }

    [Fact]
    public void What_is_mastered_stays_so_when_the_concept_is_marked_as_without_right_answers()
    {
        Progress progress = new(Stories(), Profile, Enumerable.Range(1, 5).Select(i => Answer($"t{i}", true) with { Concept = "story" }));

        Assert.Equal(ConceptState.Mastered, progress.State("story"));
        Assert.Equal(5, progress.Laid("story"));
    }

    [Fact]
    public void The_mark_is_read_from_the_content() =>
        Assert.Contains(ContentFiles.Package.Graph.Concepts, c => c is { Id: "skrive-en-historie", IsCreation: true });

    private static ConceptGraph Stories()
    {
        Subject subject = new("Test", "Test", 0);
        return new([new("story", "", subject, []) { IsCreation = true }, new("book", "", subject, ["story"])]);
    }

    private AttemptCompleted Attempt(string task, string concept) => new(Guid.NewGuid(), Profile, Next(), "test", task, concept);

    private SubjectLevelSet Level(string subject, string label) =>
        new(Guid.NewGuid(), Profile, Next(), "test", subject, StageId(subject, label));

    private static Progress Project(params LearningEvent[] events) => new(Graph, Profile, events);

    private DateTimeOffset Next() => new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddMinutes(minute++);

    private StartLevelSet Start(params string[] concepts) => new(Guid.NewGuid(), Profile, Next(), "test", concepts);

    private GoalChosen Goal(string concept) => new(Guid.NewGuid(), Profile, Next(), "test", concept);

    private TaskAnswered Answer(string task, bool correct) =>
        new(Guid.NewGuid(), Profile, Next(), "test", task, "sammensatte-ord", "a+b", correct);
}
