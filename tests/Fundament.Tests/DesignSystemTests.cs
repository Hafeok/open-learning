using System.Text.RegularExpressions;
using Fundament.Domain.Content;

namespace Fundament.Tests;

/// <summary>The design system is one place, and the page that shows it shows all of it.</summary>
public sealed partial class DesignSystemTests
{
    private static readonly string Design = Path.Combine(Repository.Root, "src", "Fundament.Design");
    private static readonly string App = Path.Combine(Repository.Root, "src", "Fundament.App");
    private static readonly string Page = File.ReadAllText(Path.Combine(App, "Pages", "DesignPage.razor"));
    private static readonly string TaskAnswer = File.ReadAllText(Path.Combine(Design, "Components", "TaskAnswer.razor"));
    private static readonly string Tokens = File.ReadAllText(Path.Combine(Design, "wwwroot", "tokens.css"));

    [Fact]
    public void Every_component_is_on_the_page_that_shows_them()
    {
        // The forms are shown through TaskAnswer, and the tiles are a part of the answers that use them.
        IEnumerable<string> names = Repository.Components("Fundament.Design").Select(f => Path.GetFileNameWithoutExtension(f));
        Assert.All(names.Except(["TileSlots"]), n => Assert.Contains($"<{n} ", $"{Page}{TaskAnswer}".Replace(Environment.NewLine, " "), StringComparison.Ordinal));
    }

    [Fact]
    public void Every_form_of_task_has_a_component_and_an_example()
    {
        IEnumerable<string> forms = typeof(LearningTask).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(LearningTask)) && !t.IsAbstract)
            .Select(t => t.Name)
            .Except([nameof(TryTask)]);
        Assert.All(forms, form =>
        {
            Assert.Contains($"new {form}(", Page, StringComparison.Ordinal);
            Assert.Contains(form is nameof(MarkWordsTask) or nameof(PunctuateTask) ? $"case {nameof(SentenceTask)}" : $"case {form}", TaskAnswer, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void Every_sign_is_on_the_list()
    {
        string icon = File.ReadAllText(Path.Combine(Design, "Components", "Icon.razor"));
        IEnumerable<string> drawn = Drawn().Matches(icon).Select(m => m.Groups["name"].Value).Where(n => char.IsLower(n[0]));
        IEnumerable<string> listed = Regex.Matches(icon[icon.IndexOf("Signs =", StringComparison.Ordinal)..icon.IndexOf("];", StringComparison.Ordinal)], "\"([^\"]+)\"")
            .Select(m => m.Groups[1].Value);
        Assert.Equal(drawn.Order(StringComparer.Ordinal), listed.Order(StringComparer.Ordinal));

        string readme = File.ReadAllText(Path.Combine(Design, "README.md"));
        Assert.All(drawn, name => Assert.Contains($"`{name}`", readme, StringComparison.Ordinal));
    }

    /// <summary>A misspelt value gives no colour and no error, so nobody would see why.</summary>
    [Fact]
    public void Every_value_the_css_uses_is_there()
    {
        string css = Tokens + File.ReadAllText(Path.Combine(Design, "wwwroot", "components.css")) + File.ReadAllText(Path.Combine(App, "wwwroot", "app.css"));
        string markup = string.Concat(Repository.Components("Fundament.Design").Concat(Repository.Components("Fundament.App")).Select(File.ReadAllText));
        HashSet<string> set = [.. Set().Matches(css + markup).Select(m => m.Groups["name"].Value)];
        Assert.Empty(Used().Matches(css).Select(m => m.Groups["name"].Value).Except(set));
    }

    [GeneratedRegex("Name == \"(?<name>[^\"]+)\"")]
    private static partial Regex Drawn();

    [GeneratedRegex(@"(?<name>--[\w-]+)\s*:")]
    private static partial Regex Set();

    // With a comma there is something to fall back on.
    [GeneratedRegex(@"var\((?<name>--[\w-]+)\)")]
    private static partial Regex Used();
}
