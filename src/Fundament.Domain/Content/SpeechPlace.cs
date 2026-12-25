using Fundament.Domain.Curriculum;
using Fundament.Domain.Elements;
using Fundament.Domain.Tree;

namespace Fundament.Domain.Content;

/// <summary>
/// The places in the app with recordings of their own. A device fetches those of a place when it is opened, and from
/// then on keeps them up to date. All recordings together are hundreds of megabytes, and few open every module.
/// </summary>
public static class SpeechPlace
{
    public const string Tree = "tree";
    public const string Elements = "elements";

    private const string ModulePrefix = "module/";
    private const string DreamPrefix = "dream/";

    public static string Module(string conceptId) => ModulePrefix + conceptId;

    public static string Dream(string id) => DreamPrefix + id;

    /// <summary>The recordings every device has: the buttons that are on many pages, and the questions on the cards to choose from.</summary>
    internal static IEnumerable<string> NamesEverywhere(ContentPackage package) => ButtonNames.Fixed
        .Concat(ButtonNames.Animals.Values)
        .Concat(package.Dreams.Select(d => d.Question))
        .Select(Speech.NameOf)
        .Concat(package.QuestionRecordings);

    /// <summary>The recordings of a place. None when the content no longer has it.</summary>
    internal static IEnumerable<string> NamesIn(string place, LoadedContent content) => place switch
    {
        Tree => content.Tree?.Chosen.SelectMany(AnimalText.Spoken).Select(Speech.NameOf) ?? [],
        Elements => content.Elements?.Substances.Select(SubstanceText.About).Select(Speech.NameOf) ?? [],
        _ when place.StartsWith(DreamPrefix, StringComparison.Ordinal) =>
            content.Package.Dreams.Where(d => d.Id == place[DreamPrefix.Length..]).SelectMany(d => d.Texts).Select(Speech.NameOf),
        _ when place.StartsWith(ModulePrefix, StringComparison.Ordinal) => NamesInModule(place[ModulePrefix.Length..], content.Package),
        _ => [],
    };

    // The module, and what the buttons that lead away from it and back again say.
    private static IEnumerable<string> NamesInModule(string conceptId, ContentPackage package)
    {
        ConceptGraph graph = package.Graph;
        if (!package.HasModule(conceptId) || !graph.Contains(conceptId))
        {
            return package.RecordingsOf(conceptId);
        }

        Concept concept = graph[conceptId];
        IEnumerable<string?> around =
        [
            ButtonNames.BackTo(concept.Label),
            concept.Goal,
            .. concept.Requires.SelectMany(r => new[] { ButtonNames.StepDown(graph[r].Label), graph[r].Goal }),
            .. graph.Carries(conceptId).Select(c => ButtonNames.Onward(graph[c].Label)),
        ];
        return package.RecordingsOf(conceptId).Concat(around.OfType<string>().Select(Speech.NameOf));
    }
}
