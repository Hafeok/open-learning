using Fundament.Domain.Content;

namespace Fundament.Domain.Learning;

/// <summary>
/// Something that happened on a device. The id is global, so the logs of two devices can be united.
/// </summary>
public abstract record LearningEvent(Guid Id, string Profile, DateTimeOffset At, string Device);

/// <summary>
/// Single concepts chosen as known. The app no longer writes it, but what the parents chose with it still holds.
/// </summary>
public sealed record StartLevelSet(
    Guid Id, string Profile, DateTimeOffset At, string Device, IReadOnlyList<string> Concepts)
    : LearningEvent(Id, Profile, At, Device);

/// <summary>The stage the child is on in a subject. Everything in the stages below it is known.</summary>
public sealed record SubjectLevelSet(
    Guid Id, string Profile, DateTimeOffset At, string Device, string Subject, string Stage)
    : LearningEvent(Id, Profile, At, Device);

public sealed record GoalChosen(Guid Id, string Profile, DateTimeOffset At, string Device, string Concept)
    : LearningEvent(Id, Profile, At, Device);

/// <summary>What the child wants to be. The id is a dream in the content, such as "droem-racerkoerer".</summary>
public sealed record DreamChosen(Guid Id, string Profile, DateTimeOffset At, string Device, string Dream)
    : LearningEvent(Id, Profile, At, Device);

/// <summary>The animal and shape the child chose for their own door, such as "owl;math".</summary>
public sealed record MarkChosen(Guid Id, string Profile, DateTimeOffset At, string Device, string Mark)
    : LearningEvent(Id, Profile, At, Device);

/// <summary>What the child chose to answer with, when a concept offers both.</summary>
public sealed record AnswerFormChosen(Guid Id, string Profile, DateTimeOffset At, string Device, AnswerForm Form)
    : LearningEvent(Id, Profile, At, Device);

/// <summary>How large the child chose the numbers of a concept.</summary>
public sealed record NumberSizeChosen(
    Guid Id, string Profile, DateTimeOffset At, string Device, string Concept, int Size)
    : LearningEvent(Id, Profile, At, Device);

public sealed record TaskAnswered(
    Guid Id, string Profile, DateTimeOffset At, string Device, string Task, string Concept, string Answer, bool Correct)
    : LearningEvent(Id, Profile, At, Device);

/// <summary>
/// The child has finished something that has no right answer, such as a story. Nobody judges it, and what the child made
/// is not in the log.
/// </summary>
public sealed record AttemptCompleted(
    Guid Id, string Profile, DateTimeOffset At, string Device, string Task, string Concept)
    : LearningEvent(Id, Profile, At, Device);
