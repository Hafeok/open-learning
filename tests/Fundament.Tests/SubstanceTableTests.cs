using Fundament.Domain.Elements;

namespace Fundament.Tests;

public class SubstanceTableTests
{
    private readonly SubstanceTable table = SubstanceTable.Read(new Dictionary<string, string>
    {
        ["elements/elements.table"] = """
            # Kommentar
            @ grundstoffer, metaller
            ! 20 | Inde i en stue
            2 | He | helium | | - | -268.93
            6 | C | kulstof | carbon | 3825 | -
            61 | Pm | promethium | | 1042 | ?
            80 | Hg | kviksølv | | -38.83 | 356.62
            87 | Fr | francium | | ~21 | ?
            118 | Og | oganesson | | ? | ?
            | H₂O | vand | | 0 | 100
            """,
    })!;

    [Fact]
    public void Content_without_a_table_gives_none() => Assert.Null(SubstanceTable.Read(new Dictionary<string, string>()));

    [Theory]
    [InlineData("Hg", -40, Phase.Solid)]
    [InlineData("Hg", -39, Phase.Liquid)]
    [InlineData("Hg", 357, Phase.Gas)]
    [InlineData("He", -273, Phase.Liquid)]
    [InlineData("He", -269, Phase.Gas)]
    [InlineData("C", 3824, Phase.Solid)]
    [InlineData("C", 3825, Phase.Gas)]
    [InlineData("Pm", 20, Phase.Solid)]
    [InlineData("Pm", 1042, Phase.Unknown)]
    [InlineData("Og", 20, Phase.Unknown)]
    public void The_temperature_decides_the_phase(string symbol, int temperature, Phase phase) =>
        Assert.Equal(phase, table.Find(symbol)!.PhaseAt(temperature));

    [Theory]
    [InlineData("H₂O", "Vand smelter ved 0 grader og koger ved 100 grader.")]
    [InlineData("Hg", "Kviksølv smelter ved minus 39 grader og koger ved 357 grader.")]
    [InlineData("He", "Helium bliver aldrig fast, hvor koldt det end er. Det koger ved minus 269 grader.")]
    [InlineData("C", "Kulstof bliver ikke flydende. Ved 3825 grader går det direkte fra fast til gas.")]
    [InlineData("Pm", "Promethium smelter ved 1042 grader. Det er usikkert, hvornår det koger.")]
    [InlineData("Fr", "Francium smelter nok ved 21 grader. Det er regnet ud, ikke målt.")]
    [InlineData("Og", "Der er lavet så få atomer af oganesson, at ingen ved, om det er fast, flydende eller gas.")]
    public void It_says_what_is_known_and_what_is_not(string symbol, string text) =>
        Assert.Equal(text, SubstanceText.About(table.Find(symbol)!));

    [Fact]
    public void Steps_stop_where_something_changes()
    {
        Assert.Equal(21, table.NextChange(20));
        Assert.Equal(-1, table.BeforeLastChange(20));
        Assert.Null(table.NextChange(3825));
        Assert.Null(table.BeforeLastChange(-270));
    }

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(2, 1, 18)]
    [InlineData(5, 2, 13)]
    [InlineData(21, 4, 3)]
    [InlineData(26, 4, 8)]
    [InlineData(56, 6, 2)]
    [InlineData(57, 8, 3)]
    [InlineData(71, 8, 17)]
    [InlineData(72, 6, 4)]
    [InlineData(103, 9, 17)]
    [InlineData(118, 7, 18)]
    public void An_element_stands_in_its_period_and_group(int number, int row, int column) =>
        Assert.Equal((row, column), SubstanceTable.PlaceOf(number));

    [Fact]
    public void The_scale_reads_the_same_both_ways()
    {
        for (int position = 0; position <= TemperatureScale.Length; position++)
        {
            Assert.InRange(TemperatureScale.PositionOf(TemperatureScale.TemperatureAt(position)), position - 0.6, position + 0.6);
        }
    }
}

/// <summary>The published table, when there is one. That it agrees with its source is checked by tools/elements/check.py.</summary>
public class SubstanceContentTests
{
    private static readonly SubstanceTable? Table = SubstanceTable.Read(
        ContentFiles.Paths.Where(p => p.StartsWith("elements/", StringComparison.Ordinal)).ToDictionary(p => p, ContentFiles.Read));

    [Fact]
    public void Every_element_is_there_once_and_the_concepts_exist()
    {
        if (Table is null)
        {
            return;
        }

        Assert.Equal(Enumerable.Range(1, 118), Table.Substances.Select(s => s.Number).OfType<int>());
        Assert.Distinct(Table.Substances.Select(s => s.Symbol));
        Assert.All(Table.Concepts, c => Assert.True(ContentFiles.Package.Graph.Contains(c)));
        Assert.All(Table.Substances.Where(s => s.Boils is not null && s.Melts is not null), s => Assert.True(s.Melts < s.Boils));
        Assert.All(
            Table.Substances.SelectMany(s => s.Changes).Concat(Table.Landmarks.Select(l => l.Temperature)),
            t => Assert.InRange(t, TemperatureScale.Coldest, TemperatureScale.Warmest));
    }
}
