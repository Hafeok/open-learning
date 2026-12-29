namespace Fundament.Domain.Content;

/// <summary>A place on the way through a module: a step to read and try, or a task about what was just explained.</summary>
public sealed record LessonStop(int Step, LearningTask? Task = null);

/// <summary>
/// The way through a module, where explanation and tasks take turns. The tasks that no step points to come after it.
/// </summary>
public sealed class Lesson
{
    public Lesson(Module module)
    {
        Stops = [.. module.Steps.Index().SelectMany(s => s.Item.Then
            .Select(id => new LessonStop(s.Index, module.FindTask(id)))
            .Where(stop => stop.Task is not null)
            .Prepend(new LessonStop(s.Index)))];
    }

    public IReadOnlyList<LessonStop> Stops { get; }

    /// <summary>
    /// The next place to go. A solved task is passed over, so a child who reads the explanation again is not held up.
    /// Null when the way is at its end.
    /// </summary>
    public int? After(int stop, Func<LearningTask, bool> isSolved) =>
        First(stop + 1, s => s.Task is null || !isSolved(s.Task));

    /// <summary>The next task that is not solved, for the child who wants to try before reading on. Null when there is none.</summary>
    public int? TaskAfter(int stop, Func<LearningTask, bool> isSolved) =>
        First(stop + 1, s => s.Task is not null && !isSolved(s.Task));

    /// <summary>Where the explanation of what a task is about begins: right after the task before it.</summary>
    public int ExplanationOf(int stop)
    {
        int step = stop;
        while (step > 0 && Stops[step].Task is not null)
        {
            step--;
        }

        while (step > 0 && Stops[step - 1].Task is null)
        {
            step--;
        }

        return step;
    }

    /// <summary>
    /// Where a child who comes back goes on: at the task it was at, or else at the step it was reading, or else right after
    /// the last task it solved. Null when that is past the end, or when the child has only solved tasks from after the explanation.
    /// </summary>
    public int? Resume(string? currentTask, int? step, bool hasBegun, Func<LearningTask, bool> isSolved)
    {
        if (currentTask is not null)
        {
            return First(0, s => s.Task?.Id == currentTask) is { } at
                ? isSolved(Stops[at].Task!) ? After(at, isSolved) : at
                : null;
        }

        if (step is not null)
        {
            return First(0, s => s.Step == step); // The step itself comes before its tasks.
        }

        int last = Stops.Index().LastOrDefault(s => s.Item.Task is { } task && isSolved(task), (-1, null!)).Index;
        return last >= 0 ? After(last, isSolved) : hasBegun ? null : 0;
    }

    private int? First(int from, Func<LessonStop, bool> fits)
    {
        for (int i = from; i < Stops.Count; i++)
        {
            if (fits(Stops[i]))
            {
                return i;
            }
        }

        return null;
    }
}
