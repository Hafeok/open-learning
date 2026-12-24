using Fundament.Domain.Rdf;
using Varve.Rdf;

namespace Fundament.Domain.Learning;

/// <summary>What a file moves between devices: the events, and the settings of each profile by name.</summary>
public sealed record Backup(
    IReadOnlyList<LearningEvent> Events, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Settings)
{
    /// <summary>
    /// Every setting of a profile. They tell whose the file is. They are not events, because what is written in the
    /// log stays in its history.
    /// </summary>
    public static readonly IReadOnlyList<string> SettingNames = ["name", "age"];

    private const string ProfileType = "Profile";

    public string ToTurtle() => LearningEventRdf.ToTurtle(Events.SelectMany(LearningEventRdf.ToTriples).Concat(SettingTriples()));

    /// <exception cref="FormatException">The text is not a backup.</exception>
    public static Backup Parse(string turtle)
    {
        RdfGraph graph = RdfGraph.Parse(turtle);
        Dictionary<string, IReadOnlyDictionary<string, string>> settings = [];
        List<LearningEvent> events = [.. LearningEventRdf.Read(graph)];
        foreach (RdfTerm subject in graph.SubjectsOfType(ProfileType))
        {
            if (subject.LocalName() is { } profile && Profiles.IsUnique(profile))
            {
                settings[profile] = Values(SettingNames);
                events.AddRange(Choices.FromSettings(profile, "", Values(Choices.OldSettings)));
            }

            Dictionary<string, string> Values(IEnumerable<string> names) => names
                .Select(name => (name, value: graph.Text(subject, name)))
                .Where(s => !string.IsNullOrEmpty(s.value))
                .ToDictionary(s => s.name, s => s.value!);
        }

        return events.Count == 0 && settings.Count == 0
            ? throw new FormatException("The file holds neither events nor profiles")
            : new(events, settings);
    }

    private IEnumerable<(RdfTerm, RdfTerm, RdfTerm)> SettingTriples()
    {
        foreach ((string profile, IReadOnlyDictionary<string, string> values) in Settings.Where(s => s.Value.Count > 0))
        {
            RdfTerm subject = Vocabulary.Term(profile);
            yield return (subject, Vocabulary.Type, Vocabulary.Term(ProfileType));
            foreach ((string name, string value) in values)
            {
                yield return (subject, Vocabulary.Term(name), Vocabulary.Text(value));
            }
        }
    }
}
