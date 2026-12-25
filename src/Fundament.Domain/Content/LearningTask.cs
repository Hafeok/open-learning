using System.Globalization;

namespace Fundament.Domain.Content;

/// <summary>
/// What every form of task shares. A new form is a new record here, a case in <see cref="ContentPackage"/>,
/// a SHACL shape, and an answer component in the app. The rest only knows this type.
/// </summary>
public abstract record LearningTask(string Id, string ConceptId, string Prompt, string Hint, string Because)
{
    /// <summary>What the child is told after a correct answer.</summary>
    public virtual string WhenCorrect => $"Ja. {Because}";

    /// <summary>What the child is told after a wrong answer.</summary>
    public virtual string WhenWrong => $"Ikke endnu. {Hint}";

    /// <summary>A drawing beside the task.</summary>
    public string? Figure { get; init; }

    /// <summary>What the facts in the task rest on.</summary>
    public IReadOnlyList<Source> Sources { get; init; } = [];

    /// <summary>What the child answers with, when a concept can offer the child the choice. Null for the forms outside it.</summary>
    public virtual AnswerForm? Form => null;

    /// <summary>Judges an answer in the text form the event log keeps.</summary>
    public abstract bool IsCorrect(string answer);

    /// <summary>
    /// Whether an answer from the log can be laid out on the screen again. It cannot when the task has changed since.
    /// </summary>
    public virtual bool CanShow(string answer) => true;

    protected static bool AreAmong(IReadOnlyList<string>? words, IEnumerable<string> tiles)
    {
        List<string> left = [.. tiles];
        return words is not null && words.All(left.Remove);
    }

    /// <summary>
    /// The tiles that make up an answer, or null when none do. It looks for the tiles themselves, because a tile can
    /// hold the separator, as in "et barn, der går", or be the beginning of another.
    /// </summary>
    protected static IReadOnlyList<string>? FindTiles(
        string? answer, IReadOnlyList<string> tiles, int count, Func<int, string, string> write, string separator)
    {
        return answer is null ? null : Find(answer, []);

        IReadOnlyList<string>? Find(string rest, IReadOnlyList<string> found) => found.Count == count
            ? rest.Length == 0 ? found : null
            : tiles.Distinct()
                .Select(tile => (Tile: tile, Text: write(found.Count, tile) + (found.Count + 1 < count ? separator : "")))
                .Where(t => rest.StartsWith(t.Text, StringComparison.Ordinal))
                .Select(t => Find(rest[t.Text.Length..], [.. found, t.Tile]))
                .FirstOrDefault(f => f is not null);
    }
}

public enum AnswerForm
{
    Number,
    Figure,
}

/// <summary>
/// Something to make, say or do away from the screen. Nothing in it is right or wrong, so the child says when it is
/// finished. The hint is there from the start, for the one who cannot begin.
/// </summary>
public sealed record TryTask(string Id, string ConceptId, string Prompt, string Hint, string Because)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    /// <summary>What the child is told when it is finished: what to look for in what the child made.</summary>
    public override string WhenCorrect => Because;

    public override string WhenWrong => Hint;

    /// <summary>No attempt is wrong.</summary>
    public override bool IsCorrect(string answer) => true;
}

/// <summary>A task about a compound word. The answer is its parts joined with <see cref="Separator"/>.</summary>
public abstract record WordTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, string Word, IReadOnlyList<string> Parts)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    public const char Separator = '+';

    public override bool IsCorrect(string answer) => answer == Format(Parts);

    public static string Format(IEnumerable<string> parts) => string.Join(Separator, parts);

    /// <summary>The words of an answer, or null when it is not an answer to this task.</summary>
    public IReadOnlyList<string>? Read(string? answer) =>
        answer?.Split(Separator) is { } words && words.Length == Parts.Count ? words : null;
}

/// <summary>Put tiles into slots, in order.</summary>
public sealed record BuildWordTask(
    string Id,
    string ConceptId,
    string Prompt,
    string Hint,
    string Because,
    string Word,
    IReadOnlyList<string> Parts,
    IReadOnlyList<string> Distractors)
    : WordTask(Id, ConceptId, Prompt, Hint, Because, Word, Parts)
{
    /// <summary>All tiles, sorted, so their order on the screen does not follow from the answer.</summary>
    public IReadOnlyList<string> Tiles { get; } = Parts.Concat(Distractors).Order(StringComparer.Ordinal).ToList();

    public override bool CanShow(string answer) => AreAmong(Read(answer), Tiles);
}

/// <summary>Find the place where the first word ends.</summary>
public sealed record SplitWordTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, string Word, IReadOnlyList<string> Parts)
    : WordTask(Id, ConceptId, Prompt, Hint, Because, Word, Parts)
{
    public override bool CanShow(string answer) => Read(answer) is [{ Length: > 0 }, _] words && string.Concat(words) == Word;
}

/// <summary>
/// Write a number. With <paramref name="Build"/> the child is asked to build it with blocks first, and the number says
/// what the child found.
/// </summary>
/// <param name="Answer">The number. Another way to write the same value is just as right.</param>
public sealed record NumberTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, Numeral Answer, string? Build = null)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    public override AnswerForm? Form => AnswerForm.Number;

    /// <summary>
    /// Whether the number must be written just like the answer. It is for a fraction in its lowest terms, or one with a
    /// given denominator.
    /// </summary>
    public bool IsExact { get; init; }

    public override bool IsCorrect(string answer) =>
        Numeral.Parse(answer) is { } number && number == Answer && (!IsExact || number.ToString() == Answer.ToString());

    /// <summary>
    /// The number as the child reads it: from five digits on, a point stands between the groups of three, as in
    /// "25.000", and a number below zero has a real minus sign. The log keeps the digits, and a hyphen for the minus.
    /// It can be a number the child has only begun to write, such as "0,".
    /// </summary>
    public static string Show(string number)
    {
        if (number.StartsWith('-'))
        {
            return $"−{Show(number[1..])}";
        }

        int split = number.IndexOfAny([',', '/']);
        return split < 0 ? ShowDigits(number)
            : ShowDigits(number[..split]) + number[split] + (number[split] == '/' ? ShowDigits(number[(split + 1)..]) : number[(split + 1)..]);
    }

    private static string ShowDigits(string digits) => digits.Length < 5
        ? digits
        : string.Concat(digits.Select((digit, i) => i > 0 && (digits.Length - i) % 3 == 0 ? $".{digit}" : $"{digit}"));
}

/// <summary>Fill a number of cells with rows of the same length. Every shape with the right number is correct.</summary>
public sealed record GridTask(string Id, string ConceptId, string Prompt, string Hint, string Because, int Cells)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    public const int MaxRows = 4;
    public const int MaxColumns = 6;

    public override AnswerForm? Form => AnswerForm.Figure;

    /// <summary>Whether any shape on the board has the right number of cells.</summary>
    public bool IsPossible => Enumerable.Range(1, MaxRows).Any(r => Cells % r == 0 && Cells / r is > 0 and <= MaxColumns);

    public override bool IsCorrect(string answer) => Parse(answer) is { } shape && shape.Rows * shape.Columns == Cells;

    /// <summary>The shape an answer describes, or null when it is none that fits on the board.</summary>
    public static (int Rows, int Columns)? Parse(string? answer) =>
        answer?.Split(Separator) is [string rows, string columns]
        && int.TryParse(rows, NumberStyles.None, CultureInfo.InvariantCulture, out int r)
        && int.TryParse(columns, NumberStyles.None, CultureInfo.InvariantCulture, out int c)
        && r is > 0 and <= MaxRows && c is > 0 and <= MaxColumns
            ? (r, c)
            : null;

    public static string Format(int rows, int columns) => string.Create(CultureInfo.InvariantCulture, $"{rows}{Separator}{columns}");

    private const string Separator = " · ";
}

/// <summary>Put a number at its place on a number line. Every tick is a place, so the answer is exact.</summary>
/// <param name="From">The number at the first tick.</param>
/// <param name="To">The number at the last tick.</param>
/// <param name="Step">How far there is from one tick to the next. Written as a fraction, it makes the ticks fractions.</param>
/// <param name="Marks">The numbers written under the line. The rest the child has to work out.</param>
public sealed record LineTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, Numeral Answer, Numeral From, Numeral To, Numeral Step,
    IReadOnlyList<Numeral> Marks)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    /// <summary>With fewer ticks the child could guess, and with more they are too narrow to hit.</summary>
    public const int MinTicks = 9;
    public const int MaxTicks = 21;

    public override AnswerForm? Form => AnswerForm.Figure;

    /// <summary>The numbers at the ticks, from the left.</summary>
    public IReadOnlyList<Numeral> Ticks { get; } = Step.Value > 0 && To.Value > From.Value
        ? Enumerable.Range(0, From.StepsTo(To, Step) + 1).Select(i => From.Plus(Step, i)).ToList()
        : [];

    /// <summary>
    /// Whether the line ends at a tick, the answer and all marks have one, and the answer is not written there already.
    /// </summary>
    public bool IsPossible =>
        Ticks.Count is >= MinTicks and <= MaxTicks && Ticks[^1] == To && Ticks.Contains(Answer)
        && Marks.Count >= 2 && Marks.All(Ticks.Contains) && !Marks.Contains(Answer);

    public override bool IsCorrect(string answer) => Numeral.Parse(answer) == Answer;

    public override bool CanShow(string answer) => Ticks.Select(t => t.ToString()).Contains(answer);
}

/// <summary>A point in a plane: how far across, and how far up.</summary>
public readonly record struct PlanePoint(Numeral X, Numeral Y)
{
    /// <summary>Reads a point from the content, where it is "3 -2", or null when it is not one.</summary>
    public static PlanePoint? Parse(string text) =>
        text.Split(' ') is [var x, var y] && Numeral.Parse(x) is { } across && Numeral.Parse(y) is { } up ? new(across, up) : null;

    /// <summary>The point as the log keeps it. The semicolon keeps it apart from the comma in a decimal.</summary>
    public override string ToString() => $"({X}; {Y})";
}

/// <summary>One of the two number lines in a plane.</summary>
/// <param name="Name">What the numbers count, such as "timer".</param>
public sealed record PlaneAxis(Numeral From, Numeral To, Numeral Step, string? Name = null)
{
    /// <summary>With fewer lines the child could guess, and with more they are too close to hit.</summary>
    public const int MinTicks = 6;
    public const int MaxTicks = 13;

    public IReadOnlyList<Numeral> Ticks { get; } = Step.Value > 0 && To.Value > From.Value
        ? Enumerable.Range(0, From.StepsTo(To, Step) + 1).Select(i => From.Plus(Step, i)).ToList()
        : [];

    public bool IsPossible => Ticks.Count is >= MinTicks and <= MaxTicks && Ticks[^1] == To;
}

/// <summary>Put points at their places in a coordinate system. Every crossing of two lines is a place, so the answer is exact.</summary>
/// <param name="Points">The points to place. Their order does not matter.</param>
/// <param name="Given">Points that are drawn there already.</param>
public sealed record PointTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because,
    IReadOnlyList<PlanePoint> Points, PlaneAxis Across, PlaneAxis Up, IReadOnlyList<PlanePoint> Given)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    public const int MaxPoints = 6;

    // No Form: to place a point is what the child learns here, and not another way to show a number.

    /// <summary>Whether all points are different and have a place, and the answer is not drawn there already.</summary>
    public bool IsPossible =>
        Across.IsPossible && Up.IsPossible && Points.Count is >= 1 and <= MaxPoints
        && Points.Concat(Given).All(HasPlace) && Points.Concat(Given).Distinct().Count() == Points.Count + Given.Count;

    public override bool IsCorrect(string answer) => Read(answer) is { } placed && placed.ToHashSet().SetEquals(Points);

    public override bool CanShow(string answer) => Read(answer) is not null;

    public static string Format(IEnumerable<PlanePoint> points) =>
        string.Join(Separator, points.OrderBy(p => p.X.Value).ThenBy(p => p.Y.Value));

    /// <summary>The points of an answer, or null when it is not an answer to this task.</summary>
    public IReadOnlyList<PlanePoint>? Read(string? answer)
    {
        List<PlanePoint?>? points = answer?.Split(Separator)
            .Select(t => t is ['(', .. var inside, ')'] ? PlanePoint.Parse(inside.Replace("; ", " ")) : null).ToList();
        return points is not null && points.Count == Points.Count && points.Distinct().Count() == points.Count
            && points.All(p => p is { } point && HasPlace(point) && !Given.Contains(point))
            ? points.Select(p => p!.Value).ToList()
            : null;
    }

    private bool HasPlace(PlanePoint point) => Across.Ticks.Contains(point.X) && Up.Ticks.Contains(point.Y);

    private const string Separator = ", ";
}

/// <summary>Put all the tiles in order. The prompt says which end comes first.</summary>
/// <param name="Order">The tiles in the right order.</param>
public sealed record OrderTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, IReadOnlyList<string> Order)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    /// <summary>
    /// All tiles as they lie on the screen. The order is mixed, but the same every time, and it follows from
    /// neither the answer nor the size of the numbers.
    /// </summary>
    public IReadOnlyList<string> Tiles { get; } = Order.OrderBy(t => Mix($"{Id} {t}")).ToList();

    public override bool IsCorrect(string answer) => answer == Format(Order);

    public override bool CanShow(string answer) => AreAmong(Read(answer), Tiles);

    public static string Format(IEnumerable<string> tiles) => string.Join(Separator, tiles);

    /// <summary>The tiles of an answer, or null when it is not an answer to this task.</summary>
    public IReadOnlyList<string>? Read(string? answer) =>
        FindTiles(answer, Tiles, Order.Count, (_, tile) => tile, Separator);

    private const string Separator = ", ";

    // FNV-1a. The hash code of a string differs from one start of the app to the next.
    private static uint Mix(string text) => text.Aggregate(2166136261, (hash, c) => unchecked((hash ^ c) * 16777619));
}

/// <summary>Predict which way each gear in a row turns. The first one turns clockwise.</summary>
/// <param name="Teeth">The number of teeth on each gear, from the left.</param>
public sealed record GearTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, IReadOnlyList<int> Teeth)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    public override AnswerForm? Form => AnswerForm.Figure;

    /// <summary>Two gears that touch turn opposite ways.</summary>
    public static bool TurnsClockwise(int gear) => gear % 2 == 0;

    public override bool IsCorrect(string answer) => answer == Format(Enumerable.Range(1, Teeth.Count - 1).Select(TurnsClockwise));

    public override bool CanShow(string answer) => answer.Split(", ").Length == Teeth.Count - 1;

    /// <summary>The ways of the gears after the first.</summary>
    public static string Format(IEnumerable<bool> clockwise) => string.Join(", ", clockwise.Select(c => c ? "med uret" : "mod uret"));
}

/// <summary>Fill the cells on the other side of a mirror. The answer follows from the figure.</summary>
public sealed record MirrorTask(string Id, string ConceptId, string Prompt, string Hint, string Because, MirrorBoard Board)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    public override bool IsCorrect(string answer) => answer == MirrorBoard.Format(Board.ImageCells);

    public override bool CanShow(string answer) => MirrorBoard.Format(Board.Parse(answer)) == answer;
}

/// <summary>A thing to sort, shown as a picture with its name.</summary>
public sealed record PictureCard(string Id, string Label, string Figure)
{
    /// <summary>The address of the page that says what it is.</summary>
    public string? Source { get; init; }
}

public sealed record SortGroup(string Label, IReadOnlyList<PictureCard> Cards);

/// <summary>Put every card in the group it belongs to.</summary>
public sealed record SortTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, IReadOnlyList<SortGroup> Groups)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    /// <summary>All cards, sorted by name, so their order on the screen does not follow from the answer.</summary>
    public IReadOnlyList<PictureCard> Cards { get; } =
        Groups.SelectMany(g => g.Cards).OrderBy(c => c.Label, StringComparer.Ordinal).ToList();

    public override bool IsCorrect(string answer) =>
        answer == Format(c => Groups.Index().First(g => g.Item.Cards.Contains(c)).Index);

    public override bool CanShow(string answer) => Read(answer) is not null;

    /// <summary>The answer as the log keeps it, such as "Fugle: and, ugle; Pattedyr: hund, ko".</summary>
    public string Format(Func<PictureCard, int> groupOf) => string.Join("; ", Groups.Select((group, index) =>
        $"{group.Label}: {string.Join(", ", Cards.Where(c => groupOf(c) == index).Select(c => c.Label))}"));

    /// <summary>The group of each card in an answer, or null when it is not an answer to this task.</summary>
    public IReadOnlyList<int>? Read(string? answer)
    {
        if (answer?.Split("; ") is not { } groups || groups.Length != Groups.Count)
        {
            return null;
        }

        string[][] labels = [.. groups.Zip(Groups, (text, group) =>
            text.StartsWith($"{group.Label}: ", StringComparison.Ordinal) ? text[(group.Label.Length + 2)..].Split(", ") : [])];
        int[] places = [.. Cards.Select(c => Array.FindIndex(labels, l => l.Contains(c.Label)))];
        return places.Contains(-1) ? null : places;
    }
}

/// <summary>A picture and the word the child should be able to read.</summary>
public sealed record WordPicture(string Word, string Figure);

/// <summary>
/// Read some words and put each at its picture. The picture shows that the word was read, so the words are
/// never read aloud, and a word too many keeps the last one from being found by elimination.
/// </summary>
public sealed record MatchWordsTask(
    string Id,
    string ConceptId,
    string Prompt,
    string Hint,
    string Because,
    IReadOnlyList<WordPicture> Pictures,
    IReadOnlyList<string> Distractors)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    /// <summary>All words, sorted, so their order on the screen does not follow from the answer.</summary>
    public IReadOnlyList<string> Tiles { get; } =
        Pictures.Select(p => p.Word).Concat(Distractors).Order(StringComparer.Ordinal).ToList();

    public override bool IsCorrect(string answer) => answer == Format(Pictures.Select(p => p.Word));

    public override bool CanShow(string answer) => AreAmong(Read(answer), Tiles);

    /// <summary>What each picture shows and the word the child put there, such as "sol: sol, mus: hus".</summary>
    public string Format(IEnumerable<string> words) =>
        string.Join(", ", Pictures.Zip(words, (picture, word) => $"{picture.Word}: {word}"));

    /// <summary>The words of an answer, or null when it is not an answer to this task.</summary>
    public IReadOnlyList<string>? Read(string? answer) =>
        FindTiles(answer, Tiles, Pictures.Count, (index, word) => $"{Pictures[index].Word}: {word}", ", ");
}

/// <summary>A sentence about a picture. The word goes where the text has a <see cref="Gap"/>.</summary>
public sealed record GapSentence(string Text, string Word, string Figure, string? Language = null)
{
    public const char Gap = '_';

    public string Before => Text[..Text.IndexOf(Gap)].TrimEnd();

    public string After => Text[(Text.IndexOf(Gap) + 1)..].TrimStart();

    /// <summary>The sentence as it is said.</summary>
    public string Whole => MarkedText.Wrap(Language, With(Word));

    public string With(string word) => Text.Replace(Gap.ToString(), word);
}

/// <summary>
/// Put a word in the gap of each sentence. This is for words that cannot be drawn, such as "er" and "det".
/// The whole sentence may be read aloud, since the task is to know the written word, but the words may not.
/// </summary>
public sealed record FillSentencesTask(
    string Id,
    string ConceptId,
    string Prompt,
    string Hint,
    string Because,
    IReadOnlyList<GapSentence> Sentences,
    IReadOnlyList<string> Distractors)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    /// <summary>All words, sorted, so their order on the screen does not follow from the answer.</summary>
    public IReadOnlyList<string> Tiles { get; } =
        Sentences.Select(s => s.Word).Concat(Distractors).Order(StringComparer.Ordinal).ToList();

    public override bool IsCorrect(string answer) => answer == Format(Sentences.Select(s => s.Word));

    public override bool CanShow(string answer) => AreAmong(Read(answer), Tiles);

    /// <summary>The sentences with the child's words in them, such as "Det er en ko. Må jeg få en is?".</summary>
    public string Format(IEnumerable<string> words) =>
        string.Join(' ', Sentences.Zip(words, (sentence, word) => sentence.With(word)));

    /// <summary>The words of an answer, or null when it is not an answer to this task.</summary>
    public IReadOnlyList<string>? Read(string? answer) =>
        FindTiles(answer, Tiles, Sentences.Count, (index, word) => Sentences[index].With(word), " ");
}

/// <summary>A text to point in. Several tasks can ask about the same one.</summary>
/// <param name="ReadAlone">Reading is what the task is about, so the lines are never read aloud.</param>
public sealed record Passage(IReadOnlyList<string> Lines, bool ReadAlone = false);

/// <summary>
/// Point at the lines in a text that show the answer. What a text means cannot be worked out by a machine, but which
/// line says it can be judged.
/// </summary>
/// <param name="Evidence">The lines to point at, word for word as they stand in the passage.</param>
public sealed record EvidenceTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, Passage Passage, IReadOnlyList<string> Evidence)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    /// <summary>With fewer lines the child could guess, and with more the text is too long for the screen.</summary>
    public const int MinLines = 6;
    public const int MaxLines = 12;
    public const int MaxEvidence = 3;

    /// <summary>Whether no two lines are the same, and the evidence stands in the text.</summary>
    public bool IsPossible =>
        Passage.Lines.Count is >= MinLines and <= MaxLines && Passage.Lines.Distinct().Count() == Passage.Lines.Count
        && Evidence.Count is >= 1 and <= MaxEvidence && Evidence.Distinct().Count() == Evidence.Count
        && Evidence.All(Passage.Lines.Contains);

    public override bool IsCorrect(string answer) => answer == Format(Evidence);

    public override bool CanShow(string answer) => Read(answer) is not null;

    /// <summary>The lines as the log keeps them: in the order of the text, whatever order they were pointed at.</summary>
    public string Format(IEnumerable<string> lines) =>
        string.Join(Separator, Passage.Lines.Where(lines.ToHashSet().Contains));

    /// <summary>The lines of an answer, or null when it is not an answer to this task.</summary>
    public IReadOnlyList<string>? Read(string? answer) =>
        FindTiles(answer, Passage.Lines, Evidence.Count, (_, line) => line, Separator) is { } lines && Format(lines) == answer
            ? lines
            : null;

    private const string Separator = " / ";
}

/// <summary>
/// A sentence or a short text where the child chooses words by tapping them. The answer is the text with the choices
/// written into it, so the log can be read as it is.
/// </summary>
public abstract record SentenceTask(string Id, string ConceptId, string Prompt, string Hint, string Because, string Text)
    : LearningTask(Id, ConceptId, Prompt, Hint, Because)
{
    /// <summary>With fewer words the child could guess.</summary>
    public const int MinWords = 5;

    /// <summary>The language of the text, or null when it is Danish.</summary>
    public string? Language { get; init; }

    /// <summary>The words between the spaces, as the content writes them.</summary>
    protected IReadOnlyList<string> Written { get; } = Text.Split(' ');

    public int Count => Written.Count;

    /// <summary>
    /// The text as it is read aloud, which is how it stands on the screen before anything is chosen. With the missing marks
    /// the voice would pause and give the answer away.
    /// </summary>
    public string Heard =>
        MarkedText.Wrap(Language, string.Join(' ', Enumerable.Range(0, Count).Select(i => Show(i, new HashSet<int>()))));

    /// <summary>The words that must be chosen.</summary>
    public abstract IReadOnlySet<int> Chosen { get; }

    /// <summary>The words that may be chosen or left alone.</summary>
    protected virtual IReadOnlySet<int> Optional { get; } = new HashSet<int>();

    /// <summary>Whether a facit can be laid out, and there is something to choose and something to leave.</summary>
    public bool IsPossible =>
        Count >= MinWords && Chosen.Count > 0 && Chosen.Count < Count && Chosen.Concat(Optional).All(CanChoose)
        && Read(Format(Chosen)) is not null;

    public virtual bool CanChoose(int word) => true;

    /// <summary>A word as it stands on the screen when the given words are chosen.</summary>
    public abstract string Show(int word, IReadOnlySet<int> chosen);

    public string Format(IReadOnlySet<int> chosen) =>
        string.Join(' ', Enumerable.Range(0, Count).Select(i => Log(i, chosen)));

    /// <summary>The words chosen in an answer, or null when it is not an answer to this task.</summary>
    public IReadOnlySet<int>? Read(string? answer)
    {
        if (answer?.Split(' ') is not { } words || words.Length != Count)
        {
            return null;
        }

        HashSet<int> chosen = [.. Enumerable.Range(0, Count).Where(i => CanChoose(i) && IsChosen(words[i]))];
        return Format(chosen) == answer ? chosen : null;
    }

    public override bool IsCorrect(string answer) =>
        Read(answer) is { } chosen && Chosen.IsSubsetOf(chosen) && chosen.Except(Chosen).All(Optional.Contains);

    public override bool CanShow(string answer) => Read(answer) is not null;

    /// <summary>A word as the log keeps it.</summary>
    protected virtual string Log(int word, IReadOnlySet<int> chosen) => Show(word, chosen);

    protected abstract bool IsChosen(string logged);
}

/// <summary>
/// Tap the words that are asked for, such as every noun. The text has them in brackets: "[Katten] sover på en [stol]."
/// </summary>
public sealed record MarkWordsTask(string Id, string ConceptId, string Prompt, string Hint, string Because, string Text)
    : SentenceTask(Id, ConceptId, Prompt, Hint, Because, Text)
{
    public override IReadOnlySet<int> Chosen { get; } =
        Text.Split(' ').Index().Where(w => w.Item.Contains('[')).Select(w => w.Index).ToHashSet();

    public override string Show(int word, IReadOnlySet<int> chosen) => Bare(Written[word]);

    protected override string Log(int word, IReadOnlySet<int> chosen)
    {
        string bare = Bare(Written[word]);
        if (!chosen.Contains(word))
        {
            return bare;
        }

        int start = bare.TakeWhile(c => !char.IsLetterOrDigit(c)).Count();
        int end = bare.Length - bare.Reverse().TakeWhile(c => !char.IsLetterOrDigit(c)).Count();
        return $"{bare[..start]}[{bare[start..end]}]{bare[end..]}";
    }

    public override bool CanChoose(int word) => Written[word].Any(char.IsLetterOrDigit);

    protected override bool IsChosen(string logged) => logged.Contains('[');

    private static string Bare(string text) => text.Replace("[", "").Replace("]", "");
}

/// <summary>
/// Put a mark where it is missing. The text is written as it should be, and the child sees it without the mark. After a
/// full stop the next word gets its capital letter by itself. A mark in brackets, "(,)", may be there or not.
/// </summary>
public sealed record PunctuateTask(
    string Id, string ConceptId, string Prompt, string Hint, string Because, string Text, string Mark)
    : SentenceTask(Id, ConceptId, Prompt, Hint, Because, Text)
{
    public const string FullStop = ".";

    public override IReadOnlySet<int> Chosen { get; } =
        Text.Split(' ').Index().Where(w => w.Item.EndsWith(Mark, StringComparison.Ordinal)).Select(w => w.Index).ToHashSet();

    protected override IReadOnlySet<int> Optional { get; } =
        Text.Split(' ').Index().Where(w => w.Item.EndsWith($"({Mark})", StringComparison.Ordinal)).Select(w => w.Index).ToHashSet();

    /// <summary>A word that already carries another mark ends there.</summary>
    public override bool CanChoose(int word) => char.IsLetterOrDigit(Bare(word)[^1]);

    public override string Show(int word, IReadOnlySet<int> chosen)
    {
        string bare = Bare(word);
        if (Mark == FullStop && word > 0 && (Chosen.Contains(word - 1) || chosen.Contains(word - 1)))
        {
            char first = chosen.Contains(word - 1) ? char.ToUpperInvariant(bare[0]) : char.ToLowerInvariant(bare[0]);
            bare = first + bare[1..];
        }

        return chosen.Contains(word) ? bare + Mark : bare;
    }

    protected override bool IsChosen(string logged) => logged.EndsWith(Mark, StringComparison.Ordinal);

    private string Bare(int word) => Written[word].EndsWith($"({Mark})", StringComparison.Ordinal)
        ? Written[word][..^(Mark.Length + 2)]
        : Chosen.Contains(word) ? Written[word][..^Mark.Length] : Written[word];
}
