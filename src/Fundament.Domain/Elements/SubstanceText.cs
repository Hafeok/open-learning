namespace Fundament.Domain.Elements;

/// <summary>What is said about a substance on the screen.</summary>
public static class SubstanceText
{
    public static string Title(Substance substance) => Sentence(substance.Danish);

    public static string Name(Phase phase) => phase switch
    {
        Phase.Solid => "Fast",
        Phase.Liquid => "Flydende",
        Phase.Gas => "Gas",
        _ => "Usikkert",
    };

    /// <summary>A temperature with a real minus sign.</summary>
    public static string Degrees(int temperature) => $"{(temperature < 0 ? "−" : "")}{Math.Abs(temperature)}°";

    /// <summary>When it changes phase. The same whatever the thermometer shows, so it can be recorded.</summary>
    public static string About(Substance substance)
    {
        string name = Title(substance);
        return substance switch
        {
            { IsNeverSolid: true } =>
                $"{name} bliver aldrig fast, hvor koldt det end er. Det koger ved {Spoken(substance.Boils!.Value)}.",
            { IsNeverLiquid: true } =>
                $"{name} bliver ikke flydende. Ved {Spoken(substance.Melts!.Value)} går det direkte fra fast til gas.",
            { Melts: null } =>
                $"Der er lavet så få atomer af {substance.Danish}, at ingen ved, om det er fast, flydende eller gas.",
            { IsCalculated: true } =>
                $"{name} smelter nok ved {Spoken(substance.Melts!.Value)}. Det er regnet ud, ikke målt.",
            { Boils: null } =>
                $"{name} smelter ved {Spoken(substance.Melts!.Value)}. Det er usikkert, hvornår det koger.",
            _ => $"{name} smelter ved {Spoken(substance.Melts!.Value)} og koger ved {Spoken(substance.Boils!.Value)}.",
        };
    }

    private static string Spoken(int temperature) => $"{(temperature < 0 ? "minus " : "")}{Math.Abs(temperature)} grader";

    private static string Sentence(string text) => $"{char.ToUpperInvariant(text[0])}{text[1..]}";
}
