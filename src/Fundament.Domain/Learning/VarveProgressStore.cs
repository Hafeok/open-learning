using Fundament.Domain.Rdf;
using Varve.Rdf;
using Varve.Store;
using Varve.Store.Log;

namespace Fundament.Domain.Learning;

/// <summary>Learning events in a Varve dataset, on whatever storage the host gives it.</summary>
public sealed class VarveProgressStore : IProgressStore
{
    private readonly Dataset dataset;
    private readonly IAsyncDisposable? storage;

    // This is the only writer, so what was read at the start and written since is all there is.
    private readonly List<LearningEvent> events;

    private VarveProgressStore(Dataset dataset, IAsyncDisposable? storage)
    {
        this.dataset = dataset;
        this.storage = storage;
        using DatasetView view = dataset.Pin();
        IReadOnlyList<LearningEvent> written = LearningEventRdf.Read(new RdfGraph(view));

        // The log keeps the numbers it was written with. No number is written any more, so the ids never change.
        NumberedProfiles = Profiles.UniqueIds(written, []);
        events = [.. WithUniqueIds(written, NumberedProfiles)];
    }

    public IReadOnlyDictionary<string, string> NumberedProfiles { get; }

    /// <summary>Opens the log, or creates it the first time. The store takes over the storage.</summary>
    public static async ValueTask<VarveProgressStore> OpenAsync(
        IStorage storage, TimeProvider clock, CancellationToken cancellationToken = default)
    {
        DatasetOptions options = new() { Clock = clock };
        bool exists = !(await storage.Log.ReadManifestAsync(cancellationToken)).IsEmpty;
        Dataset dataset = exists
            ? await Dataset.OpenAsync(storage, options, cancellationToken)
            : await Dataset.CreateAsync(storage, new DatasetId(Guid.NewGuid()), options, cancellationToken);
        return new VarveProgressStore(dataset, storage as IAsyncDisposable);
    }

    public async ValueTask<int> AppendAsync(
        IReadOnlyCollection<LearningEvent> learningEvents, CancellationToken cancellationToken = default)
    {
        HashSet<Guid> existing = events.Select(e => e.Id).ToHashSet();
        List<LearningEvent> added = WithUniqueIds(learningEvents, Profiles.UniqueIds(learningEvents, events))
            .Where(e => existing.Add(e.Id))
            .ToList();
        if (added.Count == 0)
        {
            return 0;
        }

        CommitRequestBuilder request = new();
        foreach ((RdfTerm s, RdfTerm p, RdfTerm o) in added.SelectMany(LearningEventRdf.ToTriples))
        {
            request.Assert(RequestTerm.FromTerm(s), RequestTerm.FromTerm(p), RequestTerm.FromTerm(o));
        }

        CommitResult result = await dataset.CommitAsync(request, cancellationToken);
        if (result.Outcome != CommitOutcome.Committed)
        {
            throw new IOException($"The events were not stored: {result.Outcome} {result.Reason}");
        }

        events.AddRange(added);
        return added.Count;
    }

    public IReadOnlyList<LearningEvent> ReadAll() => events;

    private static IEnumerable<LearningEvent> WithUniqueIds(
        IEnumerable<LearningEvent> events, IReadOnlyDictionary<string, string> ids) =>
        events.Select(e => ids.TryGetValue(e.Profile, out string? id) ? e with { Profile = id } : e);

    public async ValueTask DisposeAsync()
    {
        await dataset.DisposeAsync();
        if (storage is not null)
        {
            await storage.DisposeAsync();
        }
    }
}
