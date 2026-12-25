using Fundament.Domain.Content;
using Fundament.Domain.Learning;
using Fundament.Domain.Rdf;
using Varve.Store;

namespace Fundament.Tests;

public class ProgressStoreTests
{
    private static readonly DateTimeOffset At = new(2026, 12, 22, 15, 4, 0, 123, TimeSpan.Zero);

    private const string Profile = "profil-0123456789abcdef0123456789abcdef";

    private static readonly LearningEvent[] Events =
    [
        new StartLevelSet(Guid.NewGuid(), Profile, At, "pi", ["gange", "laese-ord"]),
        new GoalChosen(Guid.NewGuid(), Profile, At.AddMinutes(1), "pi", "udveksling"),
        new TaskAnswered(Guid.NewGuid(), Profile, At.AddMinutes(2), "pi", "sammensatte-ord-haandklaede",
            "sammensatte-ord", "hånd+klæde", true),
        new SubjectLevelSet(Guid.NewGuid(), Profile, At.AddMinutes(3), "pi", "Matematik", "stage-1"),
        new MarkChosen(Guid.NewGuid(), Profile, At.AddMinutes(4), "pi", "owl;math"),
        new AnswerFormChosen(Guid.NewGuid(), Profile, At.AddMinutes(5), "pi", AnswerForm.Figure),
        new NumberSizeChosen(Guid.NewGuid(), Profile, At.AddMinutes(6), "pi", "plus", 500),
        new DreamChosen(Guid.NewGuid(), Profile, At.AddMinutes(7), "pi", "droem-racerkoerer"),
        new AttemptCompleted(Guid.NewGuid(), Profile, At.AddMinutes(8), "pi", "skrive-en-historie-drage", "skrive-en-historie"),
    ];

    [Fact]
    public async Task Events_survive_closing_and_opening_the_log()
    {
        MemoryStorage storage = new();
        await using (VarveProgressStore store = await VarveProgressStore.OpenAsync(storage, TimeProvider.System))
        {
            Assert.Equal(Events.Length, await store.AppendAsync(Events));
        }

        await using VarveProgressStore reopened = await VarveProgressStore.OpenAsync(storage, TimeProvider.System);

        AssertSame(Events, reopened.ReadAll());
    }

    [Fact]
    public async Task Importing_two_devices_into_each_other_gives_the_union_once()
    {
        await using VarveProgressStore pi = await VarveProgressStore.OpenAsync(new MemoryStorage(), TimeProvider.System);
        await using VarveProgressStore ipad = await VarveProgressStore.OpenAsync(new MemoryStorage(), TimeProvider.System);
        await pi.AppendAsync(Events[..2]);
        await ipad.AppendAsync(Events[2..]);

        string fromPi = LearningEventRdf.ToTurtle(pi.ReadAll());
        string fromIpad = LearningEventRdf.ToTurtle(ipad.ReadAll());

        Assert.Equal(Events.Length - 2, await pi.AppendAsync(LearningEventRdf.Read(RdfGraph.Parse(fromIpad))));
        Assert.Equal(2, await ipad.AppendAsync(LearningEventRdf.Read(RdfGraph.Parse(fromPi))));
        Assert.Equal(0, await pi.AppendAsync(LearningEventRdf.Read(RdfGraph.Parse(fromIpad))));
        AssertSame(pi.ReadAll(), ipad.ReadAll());
    }

    [Fact]
    public void Incomplete_events_and_other_triples_are_ignored() =>
        Assert.Empty(LearningEventRdf.Read(RdfGraph.Parse("""
            @prefix f: <https://example.org/fundament#> .
            <urn:uuid:not-a-uuid> a f:GoalChosen ; f:profile f:profil-1 ; f:concept f:dele .
            <urn:uuid:00000000-0000-0000-0000-000000000001> a f:TaskAnswered ; f:profile f:profil-1 .
            <urn:uuid:00000000-0000-0000-0000-000000000002> a f:AttemptCompleted ; f:profile f:profil-1 ; f:concept f:dele .
            f:dele a f:Concept .
            """)));

    // Records compare lists by reference, so events are compared by the triples they stand for.
    // A log is in the order it was written, which differs between devices.
    private static void AssertSame(IEnumerable<LearningEvent> expected, IEnumerable<LearningEvent> actual) =>
        Assert.Equal(
            LearningEventRdf.ToTurtle(expected.OrderBy(e => e.At)), LearningEventRdf.ToTurtle(actual.OrderBy(e => e.At)));
}
