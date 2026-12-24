namespace Fundament.Domain.Content;

/// <summary>Where the image lies, seen from the figure.</summary>
public enum MirrorSide
{
    Right,
    Left,
    Down,
    Up,
}

/// <summary>A figure of cells beside a mirror. '#' is a filled cell and '.' an empty one.</summary>
public sealed record MirrorBoard(IReadOnlyList<string> Figure, MirrorSide Side)
{
    /// <summary>The most cells from the mirror and out, so the board fits on the screen.</summary>
    public const int MaxDepth = 4;

    /// <summary>The most cells along the mirror.</summary>
    public const int MaxLength = 6;

    private const char Filled = '#';
    private const char Empty = '.';
    private const char RowSeparator = '/';

    public int Rows => Figure.Count;

    public int Columns => Figure[0].Length;

    /// <summary>The mirror stands up, and the image is beside the figure. Otherwise it lies down.</summary>
    public bool IsUpright => Side is MirrorSide.Right or MirrorSide.Left;

    public bool IsFigureFirst => Side is MirrorSide.Right or MirrorSide.Down;

    /// <summary>The cell a cell lands on. It is the same both ways.</summary>
    public (int Row, int Column) Across(int row, int column) =>
        IsUpright ? (row, Columns - 1 - column) : (Rows - 1 - row, column);

    public bool[,] FigureCells => Cells((row, column) => Figure[row][column] == Filled);

    public bool[,] ImageCells => Cells((row, column) =>
    {
        (int r, int c) = Across(row, column);
        return Figure[r][c] == Filled;
    });

    /// <summary>The cells of an answer, or none filled when it does not fit this board.</summary>
    public bool[,] Parse(string? answer)
    {
        string[] rows = answer?.Split(RowSeparator) ?? [];
        return rows.Length == Rows && rows.All(r => r.Length == Columns)
            ? Cells((row, column) => rows[row][column] == Filled)
            : new bool[Rows, Columns];
    }

    /// <summary>Cells as the log keeps them, row by row, such as "..#/###/#.#".</summary>
    public static string Format(bool[,] cells) => string.Join(RowSeparator, Enumerable.Range(0, cells.GetLength(0)).Select(row =>
        string.Concat(Enumerable.Range(0, cells.GetLength(1)).Select(column => cells[row, column] ? Filled : Empty))));

    private bool[,] Cells(Func<int, int, bool> isFilled)
    {
        bool[,] cells = new bool[Rows, Columns];
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                cells[row, column] = isFilled(row, column);
            }
        }

        return cells;
    }
}
