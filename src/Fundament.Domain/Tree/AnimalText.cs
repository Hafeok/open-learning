using System.Globalization;

namespace Fundament.Domain.Tree;

/// <summary>What an animal or a branch is called on the screen.</summary>
public static class AnimalText
{
    private static readonly NumberFormatInfo Danish = new() { NumberGroupSeparator = "." };

    /// <summary>The Danish name, or the scientific one when there is no Danish.</summary>
    public static string Title(Taxon taxon) => taxon.Danish is { } danish ? Sentence(danish) : taxon.Name;

    /// <summary>The scientific name, or null when the title already says it.</summary>
    public static string? Scientific(Taxon taxon) => Title(taxon) == taxon.Name ? null : taxon.Name;

    /// <summary>How we know where an animal belongs that nobody can meet, or null when it still lives.</summary>
    public static string? Extinct(Taxon taxon) => taxon.Extinction switch
    {
        Extinction.PlacedByFossils => "Den er uddød. Forskerne har placeret den efter dens fossiler, ikke efter dens gener.",
        Extinction.PlacedByGenes => "Den er uddød. Forskerne har læst dens gener i rester af den.",
        _ => null,
    };

    /// <summary>Everything that is read aloud on the screen of an animal or a branch.</summary>
    public static IEnumerable<string> Spoken(Taxon taxon) =>
        new[] { Title(taxon), Extinct(taxon), taxon.Dispute?.Text }.OfType<string>();

    public static string Sentence(string text) => $"{char.ToUpper(text[0])}{text[1..]}";

    /// <summary>How many species a branch holds, or null for a species.</summary>
    public static string? Count(Taxon taxon) => taxon switch
    {
        { IsSpecies: true } or { SpeciesCount: 0 } => null,
        { SpeciesCount: 1 } => "1 art",
        _ => $"{taxon.SpeciesCount.ToString("N0", Danish)} arter",
    };
}
