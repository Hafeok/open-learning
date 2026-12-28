using System.Globalization;
using System.Text.RegularExpressions;

namespace Fundament.Tests;

/// <summary>Reads what a figure says about how it moves, as live.js does. The attributes are in the README of the design system.</summary>
internal static partial class LiveFigure
{
    private static readonly Dictionary<string, int> Tracks = new() { ["move"] = 2, ["turn"] = 1, ["size"] = 2, ["count"] = 1 };

    public static IEnumerable<string> Mistakes(string svg)
    {
        List<Dictionary<string, string>> tags = [.. Tag().Matches(svg).Select(t => Attribute().Matches(t.Value)
            .ToDictionary(a => a.Groups[1].Value, a => a.Groups[2].Value))];
        List<Dictionary<string, string>> parts = [.. tags.Skip(1).Where(t => t.Keys.Any(k => k.StartsWith("data-", StringComparison.Ordinal) && IsMotion(k)))];
        if (!tags[0].TryGetValue("data-live", out string? live) || Numbers(live) is not [var from, var to] || from >= to)
        {
            yield return "data-live on the svg must be the lowest and the highest number";
            yield break;
        }

        if (tags[0].TryGetValue("data-start", out string? start) && (Numbers(start) is not [var at] || at < from || at > to))
        {
            yield return "data-start must be a number between them";
        }

        if (parts.Count == 0)
        {
            yield return "nothing moves";
        }

        foreach (Dictionary<string, string> part in parts)
        {
            foreach ((string name, int count) in Tracks.Where(t => part.ContainsKey($"data-{t.Key}")))
            {
                if (!IsTrack(part[$"data-{name}"], count))
                {
                    yield return $"data-{name} must be stops in rising order, each with {count} numbers: {part[$"data-{name}"]}";
                }
            }

            bool turns = part.ContainsKey("data-turn") || part.ContainsKey("data-size");
            if (turns && (!part.TryGetValue("data-around", out string? around) || Numbers(around) is not [_, _]))
            {
                yield return "data-around must say where the middle is";
            }

            if (part.ContainsKey("data-grip") && !part.ContainsKey("data-move") && !part.ContainsKey("data-turn"))
            {
                yield return "data-grip is only for a part that moves or turns";
            }

            if ((turns || part.ContainsKey("data-move")) && !part.ContainsKey("transform")
                || (part.ContainsKey("data-show") || part.ContainsKey("data-way")) && !part.ContainsKey("visibility"))
            {
                yield return "the drawing must show where the part is at the start";
            }
        }
    }

    private static bool IsMotion(string attribute) => Tracks.ContainsKey(attribute[5..]) || attribute is "data-show" or "data-way";

    private static bool IsTrack(string text, int count)
    {
        double before = double.NegativeInfinity;
        foreach (string stop in text.Split(' '))
        {
            if (stop.Split(':') is not [var at, var values] || Numbers(at) is not [var place] || place <= before || Numbers(values)?.Length != count)
            {
                return false;
            }

            before = place;
        }

        return true;
    }

    private static double[]? Numbers(string text)
    {
        double?[] read = [.. text.Split(',').Select(n => double.TryParse(n, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : (double?)null)];
        return read.Contains(null) ? null : [.. read.Select(n => n!.Value)];
    }

    [GeneratedRegex("<[a-z]+[^>]*>")]
    private static partial Regex Tag();

    [GeneratedRegex("([a-z-]+)=\"([^\"]*)\"")]
    private static partial Regex Attribute();
}
