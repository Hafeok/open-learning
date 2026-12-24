namespace Fundament.Domain.Content;

/// <summary>Where the tasks the child meets in a module come from.</summary>
public interface IPractice
{
    /// <summary>Whether there is another task to go to than the one the child has.</summary>
    bool HasOthers { get; }

    /// <summary>The task with this id, or null when it is not among them.</summary>
    LearningTask? Find(string id);

    /// <summary>The task to follow another, or the first one. Null when all are solved.</summary>
    LearningTask? Next(LearningTask? after, Func<LearningTask, bool> isSolved);
}

/// <summary>Tasks written one by one. It starts over at the end and leaves out what is solved.</summary>
public sealed class TaskList(IReadOnlyList<LearningTask> tasks) : IPractice
{
    public bool HasOthers => tasks.Count > 1;

    public LearningTask? Find(string id) => tasks.FirstOrDefault(t => t.Id == id);

    public LearningTask? Next(LearningTask? after, Func<LearningTask, bool> isSolved)
    {
        int next = after is null ? 0 : tasks.Index().First(t => t.Item.Id == after.Id).Index + 1;
        return tasks.Skip(next).Concat(tasks.Take(next)).FirstOrDefault(t => !isSolved(t));
    }
}

/// <summary>Calculations of a size, made as the child goes. The templates take turns, so it never runs out.</summary>
public sealed class Calculations(IReadOnlyList<CalculationTemplate> templates, NumberSize size, Random random) : IPractice
{
    private const int TriesForNew = 20;

    public bool HasOthers => true;

    public LearningTask? Find(string id) => templates.Select(t => t.Find(id, size)).FirstOrDefault(t => t is not null);

    public LearningTask? Next(LearningTask? after, Func<LearningTask, bool> isSolved)
    {
        int next = after is null ? 0 : templates.Index().First(t => t.Item.Find(after.Id) is not null).Index + 1;
        LearningTask? solved = null;
        foreach (CalculationTemplate template in templates.Skip(next).Concat(templates.Take(next)))
        {
            for (int i = 0; i < TriesForNew && template.Create(size, random) is { } task; i++)
            {
                if (!isSolved(task))
                {
                    return task;
                }

                solved = task;
            }
        }

        // With small numbers the child can have solved them all. Then an old one comes back.
        return solved;
    }
}
