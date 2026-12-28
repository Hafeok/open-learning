namespace Fundament.Domain.Content;

/// <summary>One tap in an explanation: a figure and the sentence that goes with it.</summary>
public sealed record ExplanationStep(string? Figure, string Text)
{
    /// <summary>What the facts in this step rest on.</summary>
    public IReadOnlyList<Source> Sources { get; init; } = [];

    /// <summary>A mirror to try out, in place of a figure. What the child does on one side happens on the other.</summary>
    public MirrorBoard? Mirror { get; init; }

    /// <summary>A kaleidoscope to try out, in place of a figure: the degrees between its two mirrors.</summary>
    public int? KaleidoscopeAngle { get; init; }

    /// <summary>A word in front of a mirror to try out, in place of a figure.</summary>
    public WordSheet? WordSheet { get; init; }

    /// <summary>The ids of the tasks the child meets right after this step, before the next one is explained.</summary>
    public IReadOnlyList<string> Then { get; init; } = [];
}

/// <summary>What teaches a concept. Its tasks are either written one by one or made from templates.</summary>
public sealed record Module(
    string ConceptId,
    string Question,
    IReadOnlyList<ExplanationStep> Steps,
    IReadOnlyList<LearningTask> Tasks)
{
    public IReadOnlyList<CalculationTemplate> Templates { get; init; } = [];

    /// <summary>The largest number of the calculations, for the child to choose from, smallest first. Empty without templates.</summary>
    public IReadOnlyList<int> Sizes { get; init; } = [];

    /// <summary>What the facts that belong to no single step or task rest on.</summary>
    public IReadOnlyList<Source> Sources { get; init; } = [];

    /// <summary>What all its facts rest on, in the order the child meets them. The cards have their own.</summary>
    public IReadOnlyList<Source> AllSources =>
        [.. Steps.SelectMany(s => s.Sources).Concat(Tasks.SelectMany(t => t.Sources)).Concat(Sources).Distinct()];

    /// <summary>The cards of its tasks, each once, by name. Not by group, because that would be the answer.</summary>
    public IEnumerable<PictureCard> Cards => Tasks.OfType<SortTask>().SelectMany(t => t.Cards)
        .DistinctBy(c => c.Id).OrderBy(c => c.Label, StringComparer.Ordinal);

    /// <summary>
    /// Whether a number in this module can be below zero. The child gets a minus key in all its tasks, because a key
    /// that came and went would give the sign away.
    /// </summary>
    public bool HasNegativeAnswers => Tasks.OfType<NumberTask>().Any(t => t.Answer.Value < 0);

    /// <summary>Whether a number in this module has a comma. The key for it is there in all tasks, like the minus.</summary>
    public bool HasDecimalAnswers => Tasks.OfType<NumberTask>().Any(t => t.Answer.IsDecimal);

    /// <summary>Whether a number in this module is a fraction.</summary>
    public bool HasFractionAnswers => Tasks.OfType<NumberTask>().Any(t => t.Answer.IsFraction);

    /// <summary>Every figure the child meets in it. A figure can come more than once.</summary>
    public IEnumerable<string> Figures => Steps.Select(s => s.Figure)
        .Concat(Tasks.Select(t => t.Figure))
        .Concat(Tasks.OfType<SortTask>().SelectMany(t => t.Cards).Select(c => c.Figure))
        .Concat(Tasks.OfType<MatchWordsTask>().SelectMany(t => t.Pictures).Select(p => p.Figure))
        .Concat(Tasks.OfType<FillSentencesTask>().SelectMany(t => t.Sentences).Select(s => s.Figure))
        .OfType<string>();

    /// <summary>The task with this id, also when it was made from a template.</summary>
    public LearningTask? FindTask(string id) =>
        Tasks.FirstOrDefault(t => t.Id == id) ?? Templates.Select(t => t.Find(id)).FirstOrDefault(t => t is not null);

    /// <summary>
    /// The numbers of a size start where the size below it ends, so a larger size always gives larger numbers.
    /// </summary>
    public NumberSize SizeUpTo(int upTo) => new(Sizes.LastOrDefault(s => s < upTo), upTo);
}
