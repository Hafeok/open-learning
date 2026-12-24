using System.Globalization;

namespace Fundament.Domain.Tree;

/// <summary>Animals that stand together in the overview, because they share a branch.</summary>
public sealed record Shelf(string Label, IReadOnlyList<Taxon> Animals);

/// <summary>
/// The animals and how they are related. Kinship is not a requirement, so this is a graph of its own and never
/// changes the depth of a concept. The chosen animals are in memory; the other species are read branch by branch.
/// </summary>
public sealed class AnimalTree
{
    private const string Root = "tree/";
    private const char Separator = '/';

    private readonly Dictionary<string, Taxon> branches = [];
    private readonly Dictionary<string, string> speciesFiles = [];
    private readonly HashSet<string> loaded = [];
    private readonly HashSet<string> concepts = [];
    private readonly List<(string Branch, string Label)> shelves = [];

    private AnimalTree()
    {
    }

    public Taxon Top { get; private set; } = null!;

    /// <summary>The chosen branches and animals, without the species that are read later.</summary>
    public IReadOnlyCollection<Taxon> Chosen => branches.Values;

    /// <summary>Whether the file holds the many species, which are only read when someone goes to their branch.</summary>
    public static bool IsSpecies(string path) => path.StartsWith(Root + "species/", StringComparison.Ordinal);

    /// <summary>Reads the tree, or returns null when the content has none.</summary>
    public static AnimalTree? Read(IReadOnlyDictionary<string, string> files)
    {
        if (!files.TryGetValue(Root + "animals.tree", out string? chosen))
        {
            return null;
        }

        AnimalTree tree = new();
        tree.ReadChosen(chosen);
        tree.ReadIndex(files.GetValueOrDefault(Root + "species.index", ""));
        return tree;
    }

    /// <summary>The concepts that lead into the tree. The tree is not a requirement for them, nor they for it.</summary>
    public IReadOnlySet<string> Concepts => concepts;

    /// <summary>The file with the rest of the branch that the path leads into, or null when all of it is here.</summary>
    public string? MissingFile(string path)
    {
        string branch = path.Split(Separator)[0];
        return speciesFiles.TryGetValue(branch, out string? file) && !loaded.Contains(file) ? file : null;
    }

    /// <summary>Adds the species of a file. A file is only added once.</summary>
    public void AddSpecies(string file, string text)
    {
        if (!loaded.Add(file))
        {
            return;
        }

        List<Taxon> line = [];
        foreach (ReadOnlySpan<char> row in text.AsSpan().EnumerateLines())
        {
            if (row.IsEmpty)
            {
                continue;
            }

            ReadOnlySpan<char> written = row.TrimStart(' ');
            int depth = row.Length - written.Length;
            string name = written.ToString();
            if (depth == 0)
            {
                line = [branches[name]];
                continue;
            }

            Taxon parent = line[depth - 1];
            Taxon taxon = new(char.IsLower(name[0]) ? $"{parent.Name} {name}" : name, parent);
            line.RemoveRange(depth, line.Count - depth);
            line.Add(taxon);
            parent.Add(taxon);
            if (taxon.IsSpecies)
            {
                // The chosen branch, and those under it, were counted from the index.
                foreach (Taxon group in line.Skip(1))
                {
                    group.SpeciesCount++;
                }
            }
        }
    }

    /// <summary>The address of a branch: its name, or for the species read later, the way there from a chosen branch.</summary>
    public string PathOf(Taxon taxon)
    {
        Stack<string> names = new([taxon.Name]);
        for (Taxon at = taxon; branches.GetValueOrDefault(at.Name) != at; at = at.Parent!)
        {
            names.Push(at.Parent!.Name);
        }

        return string.Join(Separator, names);
    }

    public Taxon? Find(string path)
    {
        string[] names = path.Split(Separator);
        Taxon? taxon = branches.GetValueOrDefault(names[0]);
        foreach (string name in names.Skip(1))
        {
            taxon = taxon?.Children.FirstOrDefault(c => c.Name == name);
        }

        return taxon;
    }

    /// <summary>Finds chosen animals by their Danish or scientific name. Those that begin with the text come first.</summary>
    public IEnumerable<Taxon> Search(string text)
    {
        string wanted = text.Trim();
        return wanted.Length == 0
            ? []
            : Chosen
                .Select(t => (Taxon: t, Rank: Math.Min(Rank(t.Danish), Rank(t.Name))))
                .Where(t => t.Rank < int.MaxValue)
                .OrderBy(t => t.Rank)
                .ThenBy(t => (t.Taxon.Danish ?? t.Taxon.Name).Length)
                .Select(t => t.Taxon);

        int Rank(string? name) => name?.IndexOf(wanted, StringComparison.OrdinalIgnoreCase) switch
        {
            null or < 0 => int.MaxValue,
            0 => 0,
            int at when name[at - 1] == ' ' => 1,
            _ => 2,
        };
    }

    /// <summary>The animals with a figure of their own, for the one who finds the way by pictures.</summary>
    public IReadOnlyList<Shelf> Shelves()
    {
        ILookup<string, Taxon> animals = Chosen
            .Where(t => t.OwnFigure is not null && !t.Children.Any(c => ShowsFigure(c, t.OwnFigure)))
            .ToLookup(t => t.Ancestors().Prepend(t).First(a => shelves.Exists(s => s.Branch == a.Name)).Name);
        return shelves.Where(s => animals.Contains(s.Branch))
            .Select(s => new Shelf(s.Label, animals[s.Branch].ToList())).ToList();

        static bool ShowsFigure(Taxon taxon, string figure) =>
            taxon.OwnFigure == figure || taxon.Children.Any(c => ShowsFigure(c, figure));
    }

    private void ReadChosen(string text)
    {
        List<Taxon> line = [];
        foreach (string row in text.Split('\n'))
        {
            string written = row.Trim();
            if (written.Length == 0 || written[0] == '#')
            {
                continue;
            }

            switch (written[0])
            {
                case '=':
                    shelves.AddRange(Names(written).Select(n => n.Split(": ")).Select(n => (n[0], n[1])));
                    continue;
                case '@':
                    concepts.UnionWith(Names(written));
                    continue;
                case '?':
                    string[] dispute = Fields(written[1..]);
                    line[^1].Dispute = new Dispute(dispute[0], dispute[1]);
                    continue;
            }

            int depth = (row.Length - row.TrimStart(' ').Length) / 2;
            line.RemoveRange(depth, line.Count - depth);
            string[] fields = Fields(written);
            Taxon taxon = new(fields[0].TrimStart('†', '‡'), line.LastOrDefault())
            {
                Danish = Field(1),
                OwnFigure = Field(2),
                Extinction = fields[0][0] switch
                {
                    '†' => Extinction.PlacedByFossils,
                    '‡' => Extinction.PlacedByGenes,
                    _ => Extinction.None,
                },
            };
            branches.Add(taxon.Name, taxon);
            taxon.Parent?.Add(taxon);
            line.Add(taxon);
            if (taxon.Name.Count(c => c == ' ') == 1)
            {
                Count(taxon, 1);
            }

            string? Field(int at) => fields.ElementAtOrDefault(at) is { Length: > 0 } value ? value : null;
        }

        Top = line[0];

        static string[] Fields(string text) => text.Split('|', StringSplitOptions.TrimEntries);

        static string[] Names(string text) => text[1..].Split(',', StringSplitOptions.TrimEntries);
    }

    private void ReadIndex(string text)
    {
        foreach (string row in text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            string[] fields = row.Split(' ', 3);
            speciesFiles.Add(fields[2], $"{Root}species/{fields[0]}.tree");
            Count(branches[fields[2]], int.Parse(fields[1], CultureInfo.InvariantCulture));
        }
    }

    private static void Count(Taxon taxon, int species)
    {
        taxon.SpeciesCount += species;
        foreach (Taxon group in taxon.Ancestors())
        {
            group.SpeciesCount += species;
        }
    }
}
