using System.Globalization;

namespace Fundament.Domain.Content;

/// <summary>
/// A number as it is written: whole as "12", with a comma as "0,7", or as a fraction "6/8". Two numerals are equal when they
/// have the same value, however they are written, so 0,5 equals 1/2.
/// </summary>
public readonly struct Numeral : IEquatable<Numeral>
{
    /// <summary>With more digits than this the products of two numerals could be too large to compare.</summary>
    public const int MaxDigits = 9;

    private readonly long numerator;
    private readonly long denominator;

    private Numeral(long numerator, long denominator, bool isFraction)
    {
        this.numerator = numerator;
        this.denominator = denominator;
        IsFraction = isFraction;
    }

    /// <summary>Whether it is written with a fraction bar.</summary>
    public bool IsFraction { get; }

    /// <summary>Whether it is written with a comma.</summary>
    public bool IsDecimal => !IsFraction && Denominator > 1;

    public decimal Value => (decimal)numerator / Denominator;

    private long Denominator => denominator == 0 ? 1 : denominator; // The default value of a struct is the number 0.

    public static implicit operator Numeral(int number) => new(number, 1, false);

    /// <summary>
    /// Reads a number from the log, where a comma stands before the decimals, or from the content, where it is a point.
    /// Null when it is not a whole number yet, such as "3/" or "-".
    /// </summary>
    public static Numeral? Parse(string? text)
    {
        if (text is null || text.Count(char.IsAsciiDigit) > MaxDigits)
        {
            return null;
        }

        bool isNegative = text.StartsWith('-');
        string digits = isNegative ? text[1..] : text;
        int sign = isNegative ? -1 : 1;
        int split = digits.IndexOfAny(['/', ',', '.']);
        if (split < 0)
        {
            return Digits(digits) is { } whole ? new(sign * whole, 1, false) : null;
        }

        if (Digits(digits[..split]) is not { } before || Digits(digits[(split + 1)..]) is not { } after)
        {
            return null;
        }

        if (digits[split] == '/')
        {
            return after == 0 ? null : new(sign * before, after, true);
        }

        long scale = 1;
        for (int i = split + 1; i < digits.Length; i++)
        {
            scale *= 10;
        }

        return new(sign * ((before * scale) + after), scale, false);

        static long? Digits(string text) =>
            long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out long number) ? number : null;
    }

    /// <summary>This number and a step, taken a number of times. A fraction in either gives a fraction in its lowest terms.</summary>
    public Numeral Plus(Numeral step, int times)
    {
        long top = (numerator * step.Denominator) + (times * step.numerator * Denominator);
        long bottom = Denominator * step.Denominator;
        long shared = GreatestDivisor(Math.Abs(top), bottom);
        return IsFraction || step.IsFraction
            ? new(top / shared, bottom / shared, bottom != shared)
            : new(top, bottom, false);
    }

    /// <summary>
    /// How many whole steps there are from this number to another. It is counted without rounding: a sixth has no exact
    /// decimal, so with <see cref="Value"/> the last step would be lost.
    /// </summary>
    public int StepsTo(Numeral to, Numeral step)
    {
        Int128 distance = ((Int128)to.numerator * Denominator) - ((Int128)numerator * to.Denominator);
        return (int)(distance * step.Denominator / ((Int128)step.numerator * Denominator * to.Denominator));
    }

    /// <summary>The number as the log keeps it. A fraction stays as it was written, and zeros that end the decimals fall away.</summary>
    public override string ToString() => IsFraction
        ? string.Create(CultureInfo.InvariantCulture, $"{numerator}/{denominator}")
        : Value.ToString("0.#########", CultureInfo.InvariantCulture).Replace('.', ',');

    public bool Equals(Numeral other) => (Int128)numerator * other.Denominator == (Int128)other.numerator * Denominator;

    public override bool Equals(object? obj) => obj is Numeral other && Equals(other);

    public override int GetHashCode()
    {
        long shared = GreatestDivisor(Math.Abs(numerator), Denominator);
        return HashCode.Combine(numerator / shared, Denominator / shared);
    }

    public static bool operator ==(Numeral left, Numeral right) => left.Equals(right);

    public static bool operator !=(Numeral left, Numeral right) => !left.Equals(right);

    private static long GreatestDivisor(long a, long b) => b == 0 ? a : GreatestDivisor(b, a % b);
}
