using System.Globalization;
using System.Text.RegularExpressions;
using Fundament.Domain.Curriculum;

namespace Fundament.Tests;

/// <summary>Each subject has its own colours, and they can be read, told apart and never taken for a colour that means something.</summary>
public sealed partial class SubjectThemeTests
{
    // Distances in OKLab times 100. About 2 is the least an eye can see side by side.
    private const double BetweenSubjects = 8;
    private const double InFamily = 15;
    private const double InFamilyColourBlind = 9;
    private const double FromMeaning = 10;

    private static readonly string Tokens = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "design", "tokens.css"));

    private static readonly Dictionary<string, Theme> Themes = ThemeLine().Matches(Tokens)
        .ToDictionary(m => m.Groups["id"].Value, m => new Theme(
            Rgb(m.Groups["c"].Value), Rgb(m.Groups["e"].Value), Rgb(m.Groups["t"].Value), Token(m.Groups["on"].Value)));

    private static readonly IReadOnlyList<Subject> Subjects = ContentFiles.Package.Graph.Subjects.ToList();

    // Machado et al. 2009: protanopia and deuteranopia, on linear RGB.
    private static readonly double[][][] ColourBlindness =
    [
        [[0.152286, 1.052583, -0.204868], [0.114503, 0.786281, 0.099216], [-0.003882, -0.048116, 1.051998]],
        [[0.367322, 0.860646, -0.227968], [0.280085, 0.672501, 0.047413], [-0.011820, 0.042940, 0.968881]],
    ];

    [Fact]
    public void EverySubjectHasATheme() =>
        Assert.Equal(Subjects.Select(s => s.Id).Order(StringComparer.Ordinal), Themes.Keys.Order(StringComparer.Ordinal));

    [Fact]
    public void TextCanBeRead() => Assert.All(Themes, theme =>
    {
        (_, Theme t) = theme;
        Assert.True(Contrast(t.Full, t.On) >= 4.5, $"{theme.Key}: text on the full colour");
        Assert.True(Contrast(t.Light, Token("ink")) >= 7, $"{theme.Key}: ink on the light colour");
        Assert.All([t.Light, Token("surface"), Token("ground")], under =>
            Assert.True(Contrast(t.Edge, under) >= 4.5, $"{theme.Key}: the edge colour as text"));
    });

    /// <summary>A stripe can lie behind text. It is lighter than the subject behind dark text, and else darker.</summary>
    [Fact]
    public void TextCanBeReadOnAStripe() => Assert.All(Themes, theme =>
    {
        bool isLight = LightStripes().Match(Tokens).Groups["ids"].Value.Split(',').Contains($".theme-{theme.Key}");
        Match stripe = isLight ? LightStripes().Match(Tokens) : DarkStripe().Match(Tokens);
        string hex = stripe.Groups["stripe"].Value;
        double share = int.Parse(hex.AsSpan(7, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;

        double[] mixed = [.. theme.Value.Full.Zip(Rgb(hex), (under, over) => Coded(under, over, share))];
        Assert.True(Contrast(mixed, theme.Value.On) >= 4.5, $"{theme.Key}: text on a stripe");
    });

    [Fact]
    public void SubjectsCanBeToldApart()
    {
        for (int i = 0; i < Subjects.Count; i++)
        {
            foreach (Subject other in Subjects.Take(i))
            {
                (double[] a, double[] b) = (Themes[Subjects[i].Id].Full, Themes[other.Id].Full);
                bool isFamily = Subjects[i].Family == other.Family;
                string pair = $"{Subjects[i].Id} and {other.Id}: {Distance(a, b):0.0}";
                Assert.True(Distance(a, b) >= (isFamily ? InFamily : BetweenSubjects), pair);

                // A family shares its shape, so there the colour has to work for everyone. Else the shape helps, and always the sign.
                Assert.All(isFamily ? ColourBlindness : [], seen =>
                    Assert.True(Distance(Seen(seen, a), Seen(seen, b)) >= InFamilyColourBlind, $"{pair}, colour-blind"));
            }
        }
    }

    [Fact]
    public void NoSubjectLooksLikeAColourThatMeansSomething() => Assert.All(Themes, theme =>
        Assert.All(["correct", "part-a", "part-b", "spoken", "bedrock"], meaning =>
            Assert.True(Distance(theme.Value.Full, Token(meaning)) >= FromMeaning, $"{theme.Key} looks like {meaning}")));

    private static double[] Token(string name) => Rgb(Regex.Match(Tokens, $@"--{name}:\s*(#[0-9a-f]{{6}});").Groups[1].Value);

    /// <summary>Linear red, green and blue.</summary>
    private static double[] Rgb(string hex) => [.. new[] { 1, 3, 5 }.Select(i =>
    {
        double value = int.Parse(hex.AsSpan(i, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    })];

    // The browser mixes the coded values and not the light.
    private static double Coded(double under, double over, double share)
    {
        double Code(double light) => light <= 0.0031308 ? light * 12.92 : (1.055 * Math.Pow(light, 1 / 2.4)) - 0.055;
        double mixed = (Code(under) * (1 - share)) + (Code(over) * share);
        return mixed <= 0.04045 ? mixed / 12.92 : Math.Pow((mixed + 0.055) / 1.055, 2.4);
    }

    private static double Contrast(double[] a, double[] b)
    {
        double[] light = [.. new[] { a, b }.Select(c => (0.2126 * c[0]) + (0.7152 * c[1]) + (0.0722 * c[2]) + 0.05).Order()];
        return light[1] / light[0];
    }

    private static double[] Seen(double[][] matrix, double[] colour) => [.. Times(matrix, colour).Select(v => Math.Clamp(v, 0, 1))];

    private static double Distance(double[] a, double[] b) => 100 * Math.Sqrt(OkLab(a).Zip(OkLab(b), (x, y) => (x - y) * (x - y)).Sum());

    private static double[] OkLab(double[] colour) => Times(
        [[0.2104542553, 0.7936177850, -0.0040720468], [1.9779984951, -2.4285922050, 0.4505937099], [0.0259040371, 0.7827717662, -0.8086757660]],
        [.. Times(
            [[0.4122214708, 0.5363325363, 0.0514459929], [0.2119034982, 0.6806995451, 0.1073969566], [0.0883024619, 0.2817188376, 0.6299787005]],
            colour).Select(Math.Cbrt)]);

    private static double[] Times(double[][] matrix, double[] vector) => [.. matrix.Select(row => row.Zip(vector, (m, v) => m * v).Sum())];

    [GeneratedRegex(@"\.theme-(?<id>\w+) \{ --c: (?<c>#\w{6}); --e: (?<e>#\w{6}); --t: (?<t>#\w{6}); --on: var\(--(?<on>[\w-]+)\); \}")]
    private static partial Regex ThemeLine();

    [GeneratedRegex(@":is\((?<ids>[^)]+)\)\.f-striped \{ --stripe: (?<stripe>#\w{8}); \}")]
    private static partial Regex LightStripes();

    [GeneratedRegex(@"\.f-on-colour[^{]*\{[^}]*--stripe: (?<stripe>#\w{8}); \}")]
    private static partial Regex DarkStripe();

    private sealed record Theme(double[] Full, double[] Edge, double[] Light, double[] On);
}
