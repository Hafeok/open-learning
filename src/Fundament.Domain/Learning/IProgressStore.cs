namespace Fundament.Domain.Learning;

/// <summary>
/// The device's own log of learning events. The app knows only this, so the storage can be replaced
/// if a browser cannot run it.
/// </summary>
public interface IProgressStore : IAsyncDisposable
{
    /// <summary>
    /// Appends the events whose id the log does not hold, as one commit, and gives numbered profiles their unique id.
    /// Returns how many were new.
    /// </summary>
    ValueTask<int> AppendAsync(IReadOnlyCollection<LearningEvent> learningEvents, CancellationToken cancellationToken = default);

    /// <summary>Every event, with the unique id of its profile.</summary>
    IReadOnlyList<LearningEvent> ReadAll();

    /// <summary>The unique ids of the numbered profiles that the log was written with.</summary>
    IReadOnlyDictionary<string, string> NumberedProfiles { get; }
}
