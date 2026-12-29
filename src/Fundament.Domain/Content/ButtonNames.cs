namespace Fundament.Domain.Content;

/// <summary>
/// The names of the buttons that show a drawing. A press that rests on a button says its name, so each name needs a
/// recording. They are gathered here, so the tool that lists texts without a recording finds them.
/// </summary>
public static class ButtonNames
{
    /// <summary>The names that are the same everywhere.</summary>
    public static readonly IReadOnlyList<string> Fixed =
    [
        "Hjem", "Skift", "Vælg dit dyr", "Færdig", "Alle fag", "Alle dyr", "Mit træ", "Hele kortet", "Hele træet", "Se på kortet",
        "Dyrenes stamtræ", "Det periodiske system", "Vis mig noget nyt", "Vis andre", "Nyt mål", "Det vil jeg være", "Vælg som mål",
        "Gå i gang", "Gå til forsiden", "Se hvordan", "Til opgaven", "Næste", "Tilbage", "Prøv selv", "Tal", "Figur",
        "Svar", "En anden opgave", "Næste opgave", "Prøv igen", "Se, hvad du har bygget", "En opgave til",
        "Færre spejlbilleder", "Flere spejlbilleder", "Se det ægte stykke", "Drej", "Stop", "Nyt glas", "Visk ud",
        "Vend arket", "Papir", "Gennemsigtig plast", "Et vink", "Sæt i gang", "Hvor ved vi det fra?", "Vis alle",
    ];

    /// <summary>The animals a child can choose for their own door, by the name of the drawing.</summary>
    public static readonly IReadOnlyDictionary<string, string> Animals = new Dictionary<string, string>
    {
        ["lion"] = "Løve", ["owl"] = "Ugle", ["octopus"] = "Blæksprutte", ["elephant"] = "Elefant",
        ["dolphin"] = "Delfin", ["fox"] = "Ræv", ["penguin"] = "Pingvin", ["t-rex"] = "Tyrannosaurus",
        ["shark"] = "Haj", ["horse"] = "Hest", ["butterfly"] = "Sommerfugl", ["wolf"] = "Ulv",
        ["giraffe"] = "Giraf", ["sea-turtle"] = "Havskildpadde", ["bee"] = "Bi", ["polar-bear"] = "Isbjørn",
    };

    /// <summary>Said when a module has no task left. Not a button, but a text of the app itself, so it needs a recording as well.</summary>
    public const string AllSolved = "Du har løst alle opgaverne her.";

    public static string Onward(string concept) => $"Videre til {concept}";

    public static string StepDown(string concept) => $"Gå et skridt ned: {concept}";

    public static string BackTo(string concept) => $"Tilbage til {concept}";

    /// <summary>Every name worth a recording: the fixed ones, the animals, the concepts with a module, and the ways between them.</summary>
    public static IEnumerable<string> In(ContentPackage package) => Fixed
        .Append(AllSolved)
        .Concat(Animals.Values)
        .Concat(package.Modules
            .Select(m => package.Graph[m.ConceptId].Label)
            .SelectMany(label => new[] { label, Onward(label), StepDown(label), BackTo(label) }))
        .Distinct();
}
