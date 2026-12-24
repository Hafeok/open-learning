namespace Fundament.Domain.Tree;

public enum Extinction
{
    None,

    /// <summary>Placed by bones and shells. Nobody has read its genes.</summary>
    PlacedByFossils,

    /// <summary>Placed by genes from its remains.</summary>
    PlacedByGenes,
}

/// <summary>Something the researchers do not agree on, and where that can be read.</summary>
public sealed record Dispute(string Text, string Source);

/// <summary>A branch of the tree, or an animal at the end of one.</summary>
public sealed class Taxon(string name, Taxon? parent)
{
    private readonly List<Taxon> children = [];

    /// <summary>The scientific name.</summary>
    public string Name { get; } = name;

    public Taxon? Parent { get; } = parent;

    /// <summary>Null when we have not found one.</summary>
    public string? Danish { get; init; }

    /// <summary>Its own figure. Null when it has none.</summary>
    public string? OwnFigure { get; init; }

    public Extinction Extinction { get; init; }

    public Dispute? Dispute { get; internal set; }

    public IReadOnlyList<Taxon> Children => children;

    /// <summary>A species has two words in its name, a subspecies three. Fossils are often known by one.</summary>
    public bool IsSpecies => Name.Contains(' ');

    /// <summary>How many species this branch holds, itself included. The ones not loaded yet count too.</summary>
    public int SpeciesCount { get; internal set; }

    /// <summary>Its own figure, or else that of the first animal in it, because a branch looks like those in it.</summary>
    public string? Figure => OwnFigure ?? children.Select(c => c.Figure).FirstOrDefault(f => f is not null);

    /// <summary>From the closest branch it belongs to, down to the root of the tree.</summary>
    public IEnumerable<Taxon> Ancestors()
    {
        for (Taxon? taxon = Parent; taxon is not null; taxon = taxon.Parent)
        {
            yield return taxon;
        }
    }

    /// <summary>The figures further in, the closest first, without the one it shows itself.</summary>
    public IEnumerable<string> FiguresInside()
    {
        HashSet<string?> seen = [null, Figure];
        for (List<Taxon> level = [this]; level.Count > 0; level = level.SelectMany(t => t.children).ToList())
        {
            foreach (Taxon taxon in level.Where(t => seen.Add(t.OwnFigure)))
            {
                yield return taxon.OwnFigure!;
            }
        }
    }

    internal void Add(Taxon child) => children.Add(child);
}
