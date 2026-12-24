using System.Globalization;

namespace Fundament.Domain.Elements;

/// <summary>
/// The periodic table and a few other substances, with the temperatures where they change phase. It is something to
/// look things up in: it has no tasks and never changes the depth of a concept.
/// </summary>
public sealed class SubstanceTable
{
    private const string File = "elements/elements.table";

    private SubstanceTable(IReadOnlyList<Substance> substances, IReadOnlyList<Landmark> landmarks, IReadOnlySet<string> concepts)
    {
        Substances = substances;
        Landmarks = landmarks;
        Concepts = concepts;
    }

    /// <summary>The elements by atomic number, then the others.</summary>
    public IReadOnlyList<Substance> Substances { get; }

    /// <summary>The coldest first.</summary>
    public IReadOnlyList<Landmark> Landmarks { get; }

    /// <summary>The concepts that lead to the table. It is not a requirement for them, nor they for it.</summary>
    public IReadOnlySet<string> Concepts { get; }

    /// <summary>Reads the table, or returns null when the content has none.</summary>
    public static SubstanceTable? Read(IReadOnlyDictionary<string, string> files)
    {
        if (!files.TryGetValue(File, out string? text))
        {
            return null;
        }

        List<Substance> substances = [];
        List<Landmark> landmarks = [];
        HashSet<string> concepts = [];
        foreach (string row in text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            string[] fields = row.TrimStart('!', '@').Split('|', StringSplitOptions.TrimEntries);
            switch (row[0])
            {
                case '#':
                    break;
                case '@':
                    concepts.UnionWith(fields[0].Split(',', StringSplitOptions.TrimEntries));
                    break;
                case '!':
                    landmarks.Add(new Landmark(Degrees(fields[0])!.Value, fields[1]));
                    break;
                default:
                    substances.Add(ReadSubstance(fields));
                    break;
            }
        }

        return new SubstanceTable(substances, landmarks, concepts);
    }

    public Substance? Find(string symbol) => Substances.FirstOrDefault(s => s.Symbol == symbol);

    /// <summary>The nearest temperature that is warmer, where something changes phase, or null when there is none.</summary>
    public int? NextChange(int temperature) =>
        Substances.SelectMany(s => s.Changes).Where(c => c > temperature).Cast<int?>().Min();

    /// <summary>The warmest temperature where the last change on the way up to here has not happened yet.</summary>
    public int? BeforeLastChange(int temperature) =>
        Substances.SelectMany(s => s.Changes).Where(c => c <= temperature).Cast<int?>().Max() - 1;

    /// <summary>
    /// Where an element stands, counted from 1. The rows are the periods, and rows 8 and 9 are the two that are
    /// drawn below the table so it does not get too wide.
    /// </summary>
    public static (int Row, int Column) PlaceOf(int number)
    {
        int[] lastOfPeriod = [0, 2, 10, 18, 36, 54, 86, 118];
        int period = Array.FindIndex(lastOfPeriod, last => number <= last);
        int fromStart = number - lastOfPeriod[period - 1];
        int fromEnd = lastOfPeriod[period] - number;
        int length = lastOfPeriod[period] - lastOfPeriod[period - 1];
        return (fromStart, length) switch
        {
            ( <= 2, _) when number != 2 => (period, fromStart),
            (_, 32) when fromStart <= 17 => (period + 2, fromStart),
            _ => (period, 18 - fromEnd),
        };
    }

    private static Substance ReadSubstance(string[] fields) => new(
        fields[0].Length == 0 ? null : int.Parse(fields[0], CultureInfo.InvariantCulture),
        fields[1],
        fields[2],
        fields[3].Length == 0 ? null : fields[3])
    {
        Melts = Degrees(fields[4].TrimStart('~')),
        Boils = Degrees(fields[5]),
        IsCalculated = fields[4].StartsWith('~'),
        IsNeverSolid = fields[4] == "-",
        IsNeverLiquid = fields[5] == "-",
    };

    // Whole degrees, so what the screen says and when a substance changes always agree.
    private static int? Degrees(string text) => text is "-" or "?"
        ? null
        : (int)Math.Round(decimal.Parse(text, CultureInfo.InvariantCulture), MidpointRounding.AwayFromZero);
}
