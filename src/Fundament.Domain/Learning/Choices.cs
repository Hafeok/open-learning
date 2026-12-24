using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Fundament.Domain.Content;

namespace Fundament.Domain.Learning;

/// <summary>What one profile last chose for themselves: the projection of the child's own choices.</summary>
public sealed class Choices
{
    /// <summary>
    /// The settings that held these choices until they became events. A device or a backup can still have them.
    /// </summary>
    public static readonly IReadOnlyList<string> OldSettings = ["mark", "form", "sizes"];

    // An old setting does not say when it was chosen, so every real choice is newer.
    private static readonly DateTimeOffset BeforeEvents = DateTimeOffset.UnixEpoch;

    private readonly Dictionary<string, int> sizes = [];

    public Choices(string profile, IEnumerable<LearningEvent> events)
    {
        foreach (LearningEvent learningEvent in events.Where(e => e.Profile == profile).OrderBy(e => e.At).ThenBy(e => e.Id))
        {
            switch (learningEvent)
            {
                case MarkChosen mark:
                    Mark = mark.Mark;
                    break;
                case AnswerFormChosen form:
                    Form = form.Form;
                    break;
                case NumberSizeChosen size:
                    sizes[size.Concept] = size.Size;
                    break;
            }
        }
    }

    public string? Mark { get; }

    public AnswerForm Form { get; } = AnswerForm.Number;

    /// <summary>The size the child chose for a concept, or 0 when the child has not.</summary>
    public int Size(string concept) => sizes.GetValueOrDefault(concept);

    /// <summary>
    /// Old settings as events. The same setting becomes the same event on every device, so it is never added twice.
    /// </summary>
    public static IReadOnlyList<LearningEvent> FromSettings(
        string profile, string device, IReadOnlyDictionary<string, string> settings)
    {
        List<LearningEvent> events = [];
        if (settings.GetValueOrDefault("mark") is { Length: > 0 } mark)
        {
            events.Add(new MarkChosen(IdOf(profile, "mark", mark), profile, BeforeEvents, device, mark));
        }

        if (settings.GetValueOrDefault("form") is { } name && Enum.TryParse(name, out AnswerForm form))
        {
            events.Add(new AnswerFormChosen(IdOf(profile, "form", name), profile, BeforeEvents, device, form));
        }

        // Kept as "plus=500;gange=100".
        foreach (string entry in settings.GetValueOrDefault("sizes")?.Split(';') ?? [])
        {
            if (entry.Split('=') is [{ Length: > 0 } concept, var text]
                && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int size))
            {
                events.Add(new NumberSizeChosen(IdOf(profile, "sizes", entry), profile, BeforeEvents, device, concept, size));
            }
        }

        return events;
    }

    /// <summary>
    /// Leaves out the old settings that the log already has a choice for. Two old settings do not say which is newer,
    /// so the one that is here stays.
    /// </summary>
    public static IReadOnlyList<LearningEvent> WithoutOutdated(
        IEnumerable<LearningEvent> events, IEnumerable<LearningEvent> here)
    {
        HashSet<(string, Type, string?)> chosen = [.. here.Select(What)];
        return [.. events.Where(e => e.At != BeforeEvents || !chosen.Contains(What(e)))];

        static (string, Type, string?) What(LearningEvent e) => (e.Profile, e.GetType(), (e as NumberSizeChosen)?.Concept);
    }

    private static Guid IdOf(string profile, string name, string value) =>
        new(SHA256.HashData(Encoding.UTF8.GetBytes($"{profile}/{name}/{value}")).AsSpan(0, 16));
}
