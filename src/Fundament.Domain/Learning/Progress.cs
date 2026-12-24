using Fundament.Domain.Curriculum;

namespace Fundament.Domain.Learning;

public enum ConceptState
{
    /// <summary>Stands on something that is neither known nor mastered.</summary>
    Later,
    Open,
    Known,
    Mastered,
}

/// <summary>The projections of one profile's events over the concept graph.</summary>
public sealed class Progress
{
    public const int CorrectToMaster = 5;
    public const int WrongToBeStuck = 5;

    private readonly ConceptGraph graph;
    private readonly HashSet<string> known = [];
    private readonly Dictionary<string, string> levels = [];
    private readonly Dictionary<string, HashSet<string>> correctTasks = [];
    private readonly Dictionary<string, DateTimeOffset> masteredAt = [];
    private readonly Dictionary<string, List<TaskAnswered>> answers = [];
    private readonly Dictionary<string, List<TaskAnswered>> wrongInARow = [];

    public Progress(ConceptGraph graph, string profile, IEnumerable<LearningEvent> events)
    {
        this.graph = graph;

        // Import only unites sets of events, so the order has to come from the events themselves.
        foreach (LearningEvent learningEvent in events
            .Where(e => e.Profile == profile)
            .OrderBy(e => e.At)
            .ThenBy(e => e.Id))
        {
            Apply(learningEvent);
        }

        foreach (string concept in StartLevel.Concat(levels.SelectMany(l => Below(l.Key, l.Value))))
        {
            known.Add(concept);
            known.UnionWith(graph.Foundation(concept));
        }
    }

    /// <summary>The concept the child is on the way to. It is a stop on the way to the dream, when there are both.</summary>
    public string? Goal { get; private set; }

    /// <summary>What the child wants to be. It may be missing from the content on this device.</summary>
    public string? Dream { get; private set; }

    /// <summary>The concept the child last answered a task in, right or wrong. It is where the child left off.</summary>
    public string? Latest { get; private set; }

    /// <summary>The single concepts the parents once chose as known, and that no stage has replaced since.</summary>
    public IReadOnlyList<string> StartLevel { get; private set; } = [];

    /// <summary>The id of the stage the parents chose in a subject, or null when they have not.</summary>
    public string? Level(string subject) => levels.GetValueOrDefault(subject);

    /// <summary>No answer and no level yet, so the profile would begin at the very bottom.</summary>
    public bool IsUntouched => Latest is null && StartLevel.Count == 0 && levels.Count == 0;

    public ConceptState State(string concept) =>
        IsMastered(concept) ? ConceptState.Mastered
        : known.Contains(concept) ? ConceptState.Known
        : graph[concept].Requires.All(IsCarrying) ? ConceptState.Open
        : ConceptState.Later;

    public int CorrectCount(string concept) =>
        correctTasks.TryGetValue(concept, out HashSet<string>? tasks) ? tasks.Count : 0;

    /// <summary>
    /// When the child gave the answer that mastered the concept, or null. It is worked out and not an event: after an import
    /// the five answers can come from two devices, and then neither saw it happen.
    /// </summary>
    public DateTimeOffset? MasteredAt(string concept) =>
        masteredAt.TryGetValue(concept, out DateTimeOffset at) ? at : null;

    /// <summary>The child's last answer to each task in the concept, the one the child gave last at the end.</summary>
    public IReadOnlyList<TaskAnswered> LastAnswers(string concept) => answers.GetValueOrDefault(concept) ?? [];

    public bool HasSolved(string concept, string task) =>
        correctTasks.TryGetValue(concept, out HashSet<string>? tasks) && tasks.Contains(task);

    /// <summary>The wrong answers since the last correct one, oldest first.</summary>
    public IReadOnlyList<TaskAnswered> WrongInARow(string concept) => wrongInARow.GetValueOrDefault(concept) ?? [];

    public bool IsStuck(string concept) => WrongInARow(concept).Count >= WrongToBeStuck;

    /// <summary>The goal and everything below it that is not carrying yet, from the bottom up.</summary>
    public IReadOnlyList<string> PathTo(string goal) => PathTo([goal]);

    /// <summary>The same for several goals at once, such as everything a dream uses.</summary>
    public IReadOnlyList<string> PathTo(IEnumerable<string> goals) =>
        goals.SelectMany(g => graph.Foundation(g).Append(g))
            .Distinct()
            .Where(c => !IsCarrying(c))
            .OrderBy(graph.Depth)
            .ThenBy(c => c, StringComparer.Ordinal)
            .ToList();

    private bool IsMastered(string concept) => CorrectCount(concept) >= CorrectToMaster;

    private bool IsCarrying(string concept) => known.Contains(concept) || IsMastered(concept);

    private int? Order(string subject, string stage) =>
        graph.Stages(subject).FirstOrDefault(s => s.Id == stage)?.Order;

    // Read from the graph each time, so a concept added to a lower stage later is known too.
    private IEnumerable<string> Below(string subject, string stage) =>
        Order(subject, stage) is { } order
            ? graph.Concepts.Where(c => c.Subject.Id == subject && c.Stage?.Order < order).Select(c => c.Id)
            : [];

    private void Apply(LearningEvent learningEvent)
    {
        if (learningEvent is TaskAnswered answered && graph.Contains(answered.Concept))
        {
            Latest = answered.Concept;
        }

        if (learningEvent is TaskAnswered given)
        {
            if (!answers.TryGetValue(given.Concept, out List<TaskAnswered>? last))
            {
                answers[given.Concept] = last = [];
            }

            last.RemoveAll(a => a.Task == given.Task);
            last.Add(given);
        }

        switch (learningEvent)
        {
            case StartLevelSet start:
                // A log can come from a device with newer content than this one.
                StartLevel = start.Concepts.Where(graph.Contains).ToList();
                break;
            case SubjectLevelSet level:
                levels[level.Subject] = level.Stage;

                // Going up keeps every concept chosen before. Going down lets go of those above the stage.
                if (Order(level.Subject, level.Stage) is { } order)
                {
                    StartLevel = StartLevel
                        .Where(c => graph[c].Subject.Id != level.Subject || !(graph[c].Stage?.Order > order))
                        .ToList();
                }

                break;
            case GoalChosen goal when graph.Contains(goal.Concept):
                Goal = goal.Concept;
                break;
            case DreamChosen dream:
                // The old goal would keep leading somewhere else, so the newest choice is the one that counts.
                Dream = dream.Dream;
                Goal = null;
                break;
            case TaskAnswered { Correct: true } answer:
                if (!correctTasks.TryGetValue(answer.Concept, out HashSet<string>? tasks))
                {
                    correctTasks[answer.Concept] = tasks = [];
                }

                if (tasks.Add(answer.Task) && tasks.Count == CorrectToMaster)
                {
                    masteredAt[answer.Concept] = answer.At;
                }

                wrongInARow.Remove(answer.Concept);
                break;
            case TaskAnswered answer:
                if (!wrongInARow.TryGetValue(answer.Concept, out List<TaskAnswered>? wrong))
                {
                    wrongInARow[answer.Concept] = wrong = [];
                }

                wrong.Add(answer);
                break;
        }
    }
}
