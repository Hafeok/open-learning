using Fundament.Domain.Learning;
using Fundament.Domain.Rdf;
using Varve.Rdf;
using Varve.Store;
using Varve.Store.Log;

namespace Fundament.Tests;

public class ProfilesTests
{
    private static readonly DateTimeOffset At = new(2026, 12, 23, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_new_profile_is_unique_and_never_a_number()
    {
        Assert.NotEqual(Profiles.New(), Profiles.New());
        Assert.False(Profiles.IsNumbered(Profiles.New()));
        Assert.True(Profiles.IsNumbered("profil-1"));
    }

    [Fact]
    public async Task Two_ipads_with_a_first_profile_each_are_never_mixed()
    {
        LearningEvent[] a = [Goal("ipad-a"), Goal("ipad-a")];
        await using VarveProgressStore store = await OpenAsync(new MemoryStorage(), [Goal("ipad-b")]);

        await store.AppendAsync(Read(ToOldBackup(a)));

        Assert.Equal([1, 2], store.ReadAll().GroupBy(e => e.Profile).Select(g => g.Count()).Order());
    }

    [Fact]
    public async Task An_old_backup_and_the_upgraded_device_agree_on_the_profile()
    {
        LearningEvent[] a = [Goal("ipad-a"), Goal("ipad-a")];
        await using VarveProgressStore upgraded = await OpenAsync(new MemoryStorage(), a);
        await using VarveProgressStore other = await OpenAsync(new MemoryStorage(), []);

        Assert.Equal(1, await other.AppendAsync(Read(ToOldBackup(a[..1]))));
        Assert.Equal(1, await other.AppendAsync(Read(LearningEventRdf.ToTurtle(upgraded.ReadAll()))));
        Assert.Equal(0, await other.AppendAsync(Read(ToOldBackup(a))));

        Assert.Equal(Profiles.Unique("ipad-a", "profil-1"), Assert.Single(other.ReadAll().Select(e => e.Profile).Distinct()));
    }

    [Fact]
    public async Task A_log_from_before_the_ids_keeps_them_after_an_import_and_a_restart()
    {
        // Two devices were united by number before, so this is one profile here.
        MemoryStorage storage = new();
        await WriteOldLogAsync(storage, [Goal("pi"), Goal("pi"), Goal("ipad")]);
        string id;
        await using (VarveProgressStore store = await VarveProgressStore.OpenAsync(storage, TimeProvider.System))
        {
            id = Assert.Single(store.ReadAll().Select(e => e.Profile).Distinct());
            Assert.Equal(id, store.NumberedProfiles["profil-1"]);
            await store.AppendAsync([Goal("ipad"), Goal("ipad"), Goal("ipad"), Goal("pi") with { Profile = id }]);
        }

        await using VarveProgressStore reopened = await VarveProgressStore.OpenAsync(storage, TimeProvider.System);

        Assert.Equal(id, reopened.NumberedProfiles["profil-1"]);
        Assert.Equal(4, reopened.ReadAll().Count(e => e.Profile == id));
        Assert.Equal(3, reopened.ReadAll().Count(e => e.Profile == Profiles.Unique("ipad", "profil-1")));
    }

    [Fact]
    public async Task An_old_backup_with_known_events_goes_to_the_profile_that_holds_them()
    {
        LearningEvent shared = Goal("ipad");
        MemoryStorage storage = new();
        await WriteOldLogAsync(storage, [Goal("pi"), Goal("pi"), shared]);
        await using VarveProgressStore store = await VarveProgressStore.OpenAsync(storage, TimeProvider.System);

        await store.AppendAsync([shared, Goal("ipad"), Goal("ipad"), Goal("ipad")]);

        Assert.Single(store.ReadAll().Select(e => e.Profile).Distinct());
    }

    [Fact]
    public void A_backup_moves_every_setting()
    {
        string profile = Profiles.New();
        string file = new Backup([Goal("pi") with { Profile = profile }], new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            [profile] = new Dictionary<string, string> { ["name"] = "Testnavn", ["age"] = "8" },
        }).ToTurtle();

        Backup read = Backup.Parse(file);

        Assert.Single(read.Events);
        Assert.Equal(new Dictionary<string, string> { ["name"] = "Testnavn", ["age"] = "8" }, read.Settings[profile]);
    }

    private static GoalChosen Goal(string device) => new(Guid.NewGuid(), "profil-1", At, device, "gange");

    private static string ToOldBackup(IEnumerable<LearningEvent> events) => LearningEventRdf.ToTurtle(events);

    private static IReadOnlyList<LearningEvent> Read(string turtle) => LearningEventRdf.Read(RdfGraph.Parse(turtle));

    private static async Task<VarveProgressStore> OpenAsync(MemoryStorage storage, LearningEvent[] events)
    {
        await WriteOldLogAsync(storage, events);
        return await VarveProgressStore.OpenAsync(storage, TimeProvider.System);
    }

    // As the app wrote it before the ids: the number itself is in the log.
    private static async Task WriteOldLogAsync(MemoryStorage storage, LearningEvent[] events)
    {
        await using Dataset dataset = await Dataset.CreateAsync(
            storage, new DatasetId(Guid.NewGuid()), new DatasetOptions { Clock = TimeProvider.System });
        if (events.Length == 0)
        {
            return;
        }

        CommitRequestBuilder request = new();
        foreach ((var s, var p, var o) in events.SelectMany(LearningEventRdf.ToTriples))
        {
            request.Assert(RequestTerm.FromTerm(s), RequestTerm.FromTerm(p), RequestTerm.FromTerm(o));
        }

        await dataset.CommitAsync(request, CancellationToken.None);
    }
}
