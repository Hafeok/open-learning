using Fundament.Domain.Tree;

namespace Fundament.Tests;

public class AnimalTreeTests
{
    private const string File = "tree/species/01.tree";

    private const string Chosen = """
        # Kommentar
        = Mammalia: pattedyr, Metazoa: andre dyr
        @ dyregrupper
        Metazoa | dyr
          ? De er uenige. | https://example.org/
          Porifera | havsvampe | sponge
          Mammalia | pattedyr | dog
            Panthera | | lion
              Panthera leo | løve | lion
              Panthera tigris | tiger
            Canis lupus | grå ulv | wolf
              Canis lupus familiaris | tamhund | dog
            †Dimetrodon | dimetrodon
            ‡Mammuthus primigenius | mammut
        """;

    private readonly AnimalTree tree = AnimalTree.Read(new Dictionary<string, string>
    {
        ["tree/animals.tree"] = Chosen,
        ["tree/species.index"] = "01 1 Porifera\n01 3 Mammalia\n",
    })!;

    private static string Species => "Porifera\n Oscarella rubra\nMammalia\n Muridae\n  Mus\n   musculus\n   spretus\n  Apodemus flavicollis\n";

    [Fact]
    public void Content_without_a_tree_gives_none() => Assert.Null(AnimalTree.Read(new Dictionary<string, string>()));

    [Fact]
    public void The_indentation_is_the_kinship()
    {
        Taxon dog = tree.Find("Canis lupus familiaris")!;
        Assert.Equal(["Canis lupus", "Mammalia", "Metazoa"], dog.Ancestors().Select(t => t.Name));
        Assert.Equal("tamhund", dog.Danish);
        Assert.Null(tree.Find("Panthera")!.Danish);
        Assert.Equal("https://example.org/", tree.Top.Dispute!.Source);
        Assert.Equal(Extinction.PlacedByFossils, tree.Find("Dimetrodon")!.Extinction);
        Assert.Equal(Extinction.PlacedByGenes, tree.Find("Mammuthus primigenius")!.Extinction);
        Assert.Equal(["dyregrupper"], tree.Concepts);
    }

    [Fact]
    public void Files_with_windows_line_endings_give_the_same_tree()
    {
        AnimalTree windows = AnimalTree.Read(new Dictionary<string, string>
        {
            ["tree/animals.tree"] = Chosen.ReplaceLineEndings("\r\n"),
            ["tree/species.index"] = "01 1 Porifera\r\n01 3 Mammalia\r\n",
        })!;
        windows.AddSpecies(File, Species.ReplaceLineEndings("\r\n"));

        Assert.Equal(tree.Top.SpeciesCount, windows.Top.SpeciesCount);
        Assert.Equal(tree.Chosen.Select(t => t.Name), windows.Chosen.Select(t => t.Name));
        Assert.NotNull(windows.Find("Mammalia/Muridae/Mus/Mus musculus"));
    }

    [Fact]
    public void Species_are_added_once_and_counted_before_they_are_read()
    {
        Assert.Equal(8, tree.Top.SpeciesCount);
        Assert.Equal(File, tree.MissingFile("Mammalia/Muridae/Mus"));
        Assert.Null(tree.MissingFile("Panthera leo"));

        tree.AddSpecies(File, Species);
        tree.AddSpecies(File, Species);

        Assert.Null(tree.MissingFile("Mammalia"));
        Assert.Equal(8, tree.Top.SpeciesCount);
        Assert.Equal(3, tree.Find("Mammalia/Muridae")!.SpeciesCount);
        Taxon mouse = tree.Find("Mammalia/Muridae/Mus/Mus musculus")!;
        Assert.Equal("Mammalia/Muridae/Mus/Mus musculus", tree.PathOf(mouse));
        Assert.Equal("Panthera leo", tree.PathOf(tree.Find("Panthera leo")!));
        Assert.Null(tree.Find("Mammalia/Muridae/Rattus"));
    }

    [Fact]
    public void A_branch_shows_its_own_figure_and_those_inside_it()
    {
        Assert.Equal("sponge", tree.Top.Figure);
        Assert.Equal(["lion", "wolf"], tree.Find("Mammalia")!.FiguresInside());
    }

    [Fact]
    public void The_overview_has_each_figure_once_on_the_closest_shelf()
    {
        IReadOnlyList<Shelf> shelves = tree.Shelves();
        Assert.Equal(["pattedyr", "andre dyr"], shelves.Select(s => s.Label));
        Assert.Equal(["Panthera leo", "Canis lupus", "Canis lupus familiaris"], shelves[0].Animals.Select(a => a.Name));
    }

    [Theory]
    [InlineData("ti", "Panthera tigris")]
    [InlineData("ULV", "Canis lupus")]
    [InlineData("leo", "Panthera leo")]
    public void Search_finds_the_start_of_a_word_in_either_name(string text, string first) =>
        Assert.Equal(first, tree.Search(text).First().Name);

    [Fact]
    public void Search_for_nothing_finds_nothing() => Assert.Empty(tree.Search(" "));
}

/// <summary>The published tree, when there is one. That it agrees with NCBI is checked by tools/tree/build.py.</summary>
public class AnimalContentTests
{
    private static readonly IReadOnlyDictionary<string, string> Files =
        ContentFiles.Paths.Where(p => p.StartsWith("tree/", StringComparison.Ordinal)).ToDictionary(p => p, ContentFiles.Read);

    [Fact]
    public void Everything_in_it_can_be_opened()
    {
        if (AnimalTree.Read(Files) is not { } tree)
        {
            return;
        }

        int counted = tree.Top.SpeciesCount;
        foreach ((string file, string text) in Files.Where(f => AnimalTree.IsSpecies(f.Key)))
        {
            tree.AddSpecies(file, text);
        }

        Assert.All(tree.Chosen, t => Assert.Null(tree.MissingFile(t.Name)));
        Assert.Equal(counted, CountSpecies(tree.Top));
        Assert.All(tree.Chosen, t => Assert.Same(t, tree.Find(tree.PathOf(t))));
        Assert.NotEmpty(tree.Shelves());

        static int CountSpecies(Taxon taxon) =>
            (taxon.Name.Count(c => c == ' ') == 1 ? 1 : 0) + taxon.Children.Sum(CountSpecies);
    }

    [Fact]
    public void Every_figure_is_drawn()
    {
        if (AnimalTree.Read(Files) is not { } tree)
        {
            return;
        }

        string figures = ContentFiles.Read("figures/tree.svg");
        Assert.All(tree.Chosen.Select(t => t.OwnFigure).OfType<string>(), f => Assert.Contains($"id=\"tree-{f}\"", figures));
    }

    [Fact]
    public void The_concepts_that_lead_into_it_exist() =>
        Assert.All(AnimalTree.Read(Files)?.Concepts ?? new HashSet<string>(), c => Assert.True(ContentFiles.Package.Graph.Contains(c)));
}
