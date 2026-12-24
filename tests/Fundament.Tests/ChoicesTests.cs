using Fundament.Domain.Content;
using Fundament.Domain.Learning;
using Varve.Store;

namespace Fundament.Tests;

public class ChoicesTests
{
    private static readonly DateTimeOffset At = new(2026, 12, 23, 12, 0, 0, TimeSpan.Zero);
    private static readonly string Profile = Profiles.New();

    private static readonly Dictionary<string, string> Old = new()
    {
        ["mark"] = "owl;math", ["form"] = "Figure", ["sizes"] = "plus=500;gange=100",
    };

    [Fact]
    public void The_last_choice_counts_and_only_his_own()
    {
        Choices choices = new(Profile,
        [
            Mark("fox;math", 2), Mark("owl;math", 1), Mark("lion;math", 3) with { Profile = Profiles.New() },
            new NumberSizeChosen(Guid.NewGuid(), Profile, At, "pi", "plus", 20),
        ]);

        Assert.Equal("fox;math", choices.Mark);
        Assert.Equal(AnswerForm.Number, choices.Form);
        Assert.Equal(20, choices.Size("plus"));
        Assert.Equal(0, choices.Size("gange"));
    }

    [Fact]
    public async Task Old_settings_become_events_once_and_a_real_choice_wins_over_them()
    {
        await using VarveProgressStore store = await VarveProgressStore.OpenAsync(new MemoryStorage(), TimeProvider.System);

        Assert.Equal(4, await store.AppendAsync(Choices.FromSettings(Profile, "pi", Old)));
        Assert.Equal(0, await store.AppendAsync(Choices.FromSettings(Profile, "ipad", Old)));
        await store.AppendAsync([Mark("fox;math", 0)]);

        Choices choices = new(Profile, store.ReadAll());
        Assert.Equal("fox;math", choices.Mark);
        Assert.Equal(AnswerForm.Figure, choices.Form);
        Assert.Equal(500, choices.Size("plus"));
        Assert.Equal(100, choices.Size("gange"));
    }

    [Fact]
    public void An_old_backup_brings_its_choices_but_never_replaces_one_that_is_here()
    {
        Backup backup = Backup.Parse($"""
            @prefix f: <https://example.org/fundament#> .
            f:{Profile} a f:Profile ; f:name "Testnavn" ; f:mark "owl;math" ; f:form "Figure" ; f:sizes "plus=500;gange=100" .
            """);

        IReadOnlyList<LearningEvent> added = Choices.WithoutOutdated(
            backup.Events, Choices.FromSettings(Profile, "pi", new Dictionary<string, string> { ["mark"] = "fox;math", ["sizes"] = "plus=20" }));

        Assert.Equal(["name"], backup.Settings[Profile].Keys);
        Assert.Equal(4, backup.Events.Count);
        Assert.Equal([typeof(AnswerFormChosen), typeof(NumberSizeChosen)], added.Select(e => e.GetType()));
        Assert.Equal("gange", added.OfType<NumberSizeChosen>().Single().Concept);
    }

    private static MarkChosen Mark(string mark, int minute) => new(Guid.NewGuid(), Profile, At.AddMinutes(minute), "pi", mark);
}
