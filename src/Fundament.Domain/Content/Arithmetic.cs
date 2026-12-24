using System.Globalization;

namespace Fundament.Domain.Content;

/// <summary>
/// A calculation with whole numbers, as the child meets it: "2 + 3 · 4". It knows + − · and :, "%" for what is left
/// over, parentheses, and single letters for numbers. Multiplication and division go first, then from the
/// left. A part in braces, such as "{a · b} : {a}", is worked out beforehand and shown as one number.
/// </summary>
public abstract record Arithmetic
{
    private Arithmetic()
    {
    }

    /// <summary>
    /// The result, or null when the child could not work it out with the numbers the child knows: every number on the way
    /// is at least 1, and a division has nothing left over.
    /// </summary>
    /// <param name="letters">The number of each letter.</param>
    /// <param name="meets">Called with each number the child sees or works out.</param>
    public abstract int? Evaluate(IReadOnlyDictionary<char, int> letters, Action<int>? meets = null);

    public abstract IEnumerable<char> Letters { get; }

    public static Arithmetic Parse(string text)
    {
        Parser parser = new(text);
        Arithmetic read = parser.Sum();
        return parser.IsAtEnd ? read : throw parser.Unexpected();
    }

    private sealed record Number(int Value) : Arithmetic
    {
        public override IEnumerable<char> Letters => [];

        public override int? Evaluate(IReadOnlyDictionary<char, int> letters, Action<int>? meets = null)
        {
            meets?.Invoke(Value);
            return Value;
        }
    }

    private sealed record Letter(char Name) : Arithmetic
    {
        public override IEnumerable<char> Letters => [Name];

        public override int? Evaluate(IReadOnlyDictionary<char, int> letters, Action<int>? meets = null)
        {
            int value = letters[Name];
            meets?.Invoke(value);
            return value;
        }
    }

    private sealed record Shown(Arithmetic Inner) : Arithmetic
    {
        public override IEnumerable<char> Letters => Inner.Letters;

        public override int? Evaluate(IReadOnlyDictionary<char, int> letters, Action<int>? meets = null)
        {
            int? value = Inner.Evaluate(letters);
            if (value is { } shown)
            {
                meets?.Invoke(shown);
            }

            return value;
        }
    }

    private sealed record Step(char Sign, Arithmetic Left, Arithmetic Right) : Arithmetic
    {
        public override IEnumerable<char> Letters => Left.Letters.Concat(Right.Letters);

        public override int? Evaluate(IReadOnlyDictionary<char, int> letters, Action<int>? meets = null)
        {
            if (Left.Evaluate(letters, meets) is not { } left || Right.Evaluate(letters, meets) is not { } right)
            {
                return null;
            }

            long value = Sign switch
            {
                '+' => (long)left + right,
                '−' => left - right,
                '·' => (long)left * right,
                '%' => left < right ? 0 : left % right, // Not even one time is a number the child does not have.
                _ => left % right == 0 ? left / right : 0,
            };
            if (value is < 1 or > int.MaxValue)
            {
                return null;
            }

            meets?.Invoke((int)value);
            return (int)value;
        }
    }

    private sealed class Parser(string text)
    {
        private int position;

        public bool IsAtEnd => Peek() == '\0';

        public Arithmetic Sum() => Steps(Product, "+−");

        public FormatException Unexpected() => new($"Cannot read \"{text}\" at {position}");

        private Arithmetic Product() => Steps(Atom, "·:%");

        private Arithmetic Steps(Func<Arithmetic> operand, string signs)
        {
            Arithmetic left = operand();
            while (Peek() is var sign && sign != '\0' && signs.Contains(sign))
            {
                position++;
                left = new Step(sign, left, operand());
            }

            return left;
        }

        private Arithmetic Atom()
        {
            char next = Peek();
            if (char.IsAsciiDigit(next))
            {
                int start = position;
                while (position < text.Length && char.IsAsciiDigit(text[position]))
                {
                    position++;
                }

                return new Number(int.Parse(text.AsSpan(start, position - start), NumberStyles.None, CultureInfo.InvariantCulture));
            }

            position++;
            return next switch
            {
                >= 'a' and <= 'z' => new Letter(next),
                '(' => Until(')'),
                '{' => new Shown(Until('}')),
                _ => throw Unexpected(),
            };
        }

        private Arithmetic Until(char end)
        {
            Arithmetic inner = Sum();
            if (Peek() != end)
            {
                throw Unexpected();
            }

            position++;
            return inner;
        }

        /// <summary>The next sign that is not a space, or '\0' at the end.</summary>
        private char Peek()
        {
            while (position < text.Length && text[position] == ' ')
            {
                position++;
            }

            return position < text.Length ? text[position] : '\0';
        }
    }
}
