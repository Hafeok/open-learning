using System.Globalization;
using System.Text.RegularExpressions;

namespace Fundament.Domain.Content;

/// <summary>How large the numbers are: the largest one the child meets is above <paramref name="Above"/> and at most <paramref name="UpTo"/>.</summary>
public readonly record struct NumberSize(int Above, int UpTo);

/// <summary>A number a template picks, when it is not free to be anything the size allows.</summary>
public readonly record struct NumberRange(int From, int To);

/// <summary>
/// Makes calculations with new numbers. It is the template that is approved, and the answer is worked out
/// from the calculation itself. A task is named after its numbers, such as "plus-to-tal_12_5", so the log
/// tells tasks apart, and the same task can be made again from its id.
/// </summary>
public sealed partial class CalculationTemplate
{
    /// <summary>In the texts, the whole calculation as the child would write it.</summary>
    private const string WholeCalculation = "{stykke}";

    /// <summary>In the texts, the answer.</summary>
    private const string TheAnswer = "{svar}";

    private const char Separator = '_';
    private const int SmallestFree = 2;

    private readonly string calculation;
    private readonly string prompt;
    private readonly string hint;
    private readonly string because;
    private readonly Arithmetic arithmetic;
    private readonly char[] letters;
    private readonly IReadOnlyDictionary<char, NumberRange> ranges;

    /// <param name="id">The id of the template.</param>
    /// <param name="conceptId">The concept its tasks exercise.</param>
    /// <param name="calculation">What gives the answer, such as "{a · b} : {a}". Every letter is in a brace, and each brace is one number to the child.</param>
    /// <param name="prompt">Like the other texts, it may use the letters in braces, {stykke} and {svar}.</param>
    /// <param name="hint">What the child is told after a wrong answer.</param>
    /// <param name="because">What the child is told after a correct answer.</param>
    /// <param name="ranges">The letters with a range of their own.</param>
    public CalculationTemplate(
        string id,
        string conceptId,
        string calculation,
        string prompt,
        string hint,
        string because,
        IReadOnlyDictionary<char, NumberRange> ranges)
    {
        Id = id;
        ConceptId = conceptId;
        this.calculation = calculation;
        this.prompt = prompt;
        this.hint = hint;
        this.because = because;
        this.ranges = ranges;
        arithmetic = Arithmetic.Parse(calculation);
        letters = arithmetic.Letters.Distinct().Order().ToArray();
    }

    public string Id { get; }

    public string ConceptId { get; }

    /// <summary>The calculation of a task with its numbers, such as "12 : 3", or null when the task is not from here.</summary>
    public string? CalculationOf(string taskId) => Read(taskId) is { } numbers ? Fill(calculation, numbers) : null;

    /// <summary>A task with random numbers of this size, or null when the template has none.</summary>
    public NumberTask? Create(NumberSize size, Random random)
    {
        char[] free = letters.Where(l => !ranges.ContainsKey(l)).ToArray();
        Dictionary<char, int> numbers = [];
        int rounds = free.Length == 0 ? 5000 : 300;
        for (int round = 0; round < rounds; round++)
        {
            // The numbers with a range are kept while the free ones are tried. Otherwise 2 times something
            // would come far more often than 9 times something, because more of those are small enough.
            foreach ((char letter, NumberRange range) in ranges)
            {
                numbers[letter] = random.Next(range.From, range.To + 1);
            }

            for (int attempt = 0; attempt < (free.Length == 0 ? 1 : 200); attempt++)
            {
                foreach (char letter in free)
                {
                    numbers[letter] = random.Next(SmallestFree, size.UpTo + 1);
                }

                if (Fits(numbers, size))
                {
                    return Make(numbers);
                }
            }
        }

        return null;
    }

    /// <summary>The task with this id, or null when it is not from here or not of the size.</summary>
    public NumberTask? Find(string taskId, NumberSize? size = null) =>
        Read(taskId) is { } numbers && (size is not { } wanted || Fits(numbers, wanted)) ? Make(numbers) : null;

    private bool Fits(Dictionary<char, int> numbers, NumberSize size)
    {
        int largest = 0;
        return arithmetic.Evaluate(numbers, n => largest = Math.Max(largest, n)) is not null
            && largest > size.Above
            && largest <= size.UpTo;
    }

    private NumberTask Make(Dictionary<char, int> numbers)
    {
        int answer = arithmetic.Evaluate(numbers)!.Value;
        return new NumberTask(
            string.Join(Separator, letters.Select(l => numbers[l].ToString(CultureInfo.InvariantCulture)).Prepend(Id)),
            ConceptId,
            Text(prompt),
            Text(hint),
            Text(because),
            answer);

        string Text(string template) => Fill(
            template.Replace(WholeCalculation, calculation).Replace(TheAnswer, answer.ToString(CultureInfo.InvariantCulture)),
            numbers);
    }

    private Dictionary<char, int>? Read(string taskId)
    {
        string[] parts = taskId.Split(Separator);
        if (parts[0] != Id || parts.Length != letters.Length + 1)
        {
            return null;
        }

        Dictionary<char, int> numbers = [];
        foreach ((char letter, string part) in letters.Zip(parts.Skip(1)))
        {
            if (!int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out int number))
            {
                return null;
            }

            numbers[letter] = number;
        }

        return arithmetic.Evaluate(numbers) is null ? null : numbers;
    }

    private static string Fill(string text, Dictionary<char, int> numbers) => Braces().Replace(text, match =>
        Arithmetic.Parse(match.Groups[1].Value).Evaluate(numbers) is { } value
            ? value.ToString(CultureInfo.InvariantCulture)
            : throw new FormatException($"{match.Value} has no value in \"{text}\""));

    [GeneratedRegex(@"\{([^}]*)\}")]
    private static partial Regex Braces();
}
