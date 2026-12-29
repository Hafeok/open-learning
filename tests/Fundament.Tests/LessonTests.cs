using Fundament.Domain.Content;

namespace Fundament.Tests;

public sealed class LessonTests
{
    // Step, step, task a, step, task b, step.
    private static readonly Lesson Mixed = new(ModuleWith([], ["a"], ["b"], []));

    [Fact]
    public void Tasks_come_right_after_the_step_that_points_to_them() =>
        Assert.Equal(["0", "1", "1a", "2", "2b", "3"], Mixed.Stops.Select(s => $"{s.Step}{s.Task?.Id}"));

    [Fact]
    public void A_task_that_is_solved_is_passed_over()
    {
        Assert.Equal(2, Mixed.After(1, Solved()));
        Assert.Equal(3, Mixed.After(1, Solved("a")));
        Assert.Null(Mixed.After(5, Solved()));
    }

    [Fact]
    public void The_way_to_the_next_task_passes_the_steps_over()
    {
        Assert.Equal(2, Mixed.TaskAfter(-1, Solved()));
        Assert.Equal(4, Mixed.TaskAfter(-1, Solved("a")));
        Assert.Null(Mixed.TaskAfter(4, Solved()));
    }

    [Fact]
    public void The_explanation_of_a_task_begins_after_the_task_before_it()
    {
        Assert.Equal(0, Mixed.ExplanationOf(2));
        Assert.Equal(3, Mixed.ExplanationOf(4));
        Assert.Equal(2, new Lesson(ModuleWith(["a"], ["b", "c"])).ExplanationOf(4));
    }

    [Fact]
    public void A_child_who_comes_back_goes_on_where_it_was()
    {
        Assert.Equal(0, Mixed.Resume(null, null, false, Solved()));
        Assert.Equal(2, Mixed.Resume("a", null, true, Solved()));
        Assert.Equal(3, Mixed.Resume("a", null, true, Solved("a")));
        Assert.Equal(3, Mixed.Resume(null, null, true, Solved("a")));
        Assert.Equal(5, Mixed.Resume(null, null, true, Solved("a", "b")));
        Assert.Null(Mixed.Resume("c", null, true, Solved()));
        Assert.Null(Mixed.Resume(null, null, true, Solved("c")));
    }

    [Fact]
    public void A_child_who_was_reading_comes_back_to_the_step()
    {
        Assert.Equal(5, Mixed.Resume(null, 3, true, Solved()));
        Assert.Equal(1, Mixed.Resume(null, 1, true, Solved("a")));
        Assert.Equal(2, Mixed.Resume("a", 1, true, Solved()));
        Assert.Null(Mixed.Resume(null, 4, true, Solved()));
    }

    [Fact]
    public void Without_tasks_along_the_way_they_all_come_after_it()
    {
        Lesson plain = new(ModuleWith([], []));
        Assert.Equal(2, plain.Stops.Count);
        Assert.Null(plain.TaskAfter(-1, Solved()));
        Assert.Null(plain.After(1, Solved()));
        Assert.Null(plain.Resume(null, null, true, Solved("a")));
    }

    private static Func<LearningTask, bool> Solved(params string[] ids) => t => ids.Contains(t.Id);

    private static Module ModuleWith(params string[][] then) => new(
        "test",
        "Hvorfor?",
        [.. then.Select(t => new ExplanationStep(null, "Fordi.") { Then = t })],
        [.. new[] { "a", "b", "c" }.Select(id => new TryTask(id, "test", "Prøv.", "Vink.", "Fordi."))]);
}
