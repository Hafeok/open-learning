using System.Text.RegularExpressions;

namespace Fundament.Domain.Content;

/// <summary>A piece of a word. Part is 'a' or 'b' when it belongs to a coloured part of the figure.</summary>
public readonly record struct TextRun(string Text, char? Part);

/// <summary>Text where {a:...} and {b:...} mark the two parts a figure also shows.</summary>
public static partial class MarkedText
{
    /// <summary>The words of the text, each as the runs it is made of.</summary>
    public static IReadOnlyList<IReadOnlyList<TextRun>> Words(string text)
    {
        List<IReadOnlyList<TextRun>> words = [];
        List<TextRun> word = [];
        foreach (Match match in Token().Matches(text))
        {
            char? part = match.Groups["part"].Success ? match.Groups["part"].Value[0] : null;
            string[] pieces = (part is null ? match.Value : match.Groups["text"].Value).Split(' ');
            for (int i = 0; i < pieces.Length; i++)
            {
                if (i > 0 && word.Count > 0)
                {
                    words.Add(word);
                    word = [];
                }

                if (pieces[i].Length > 0)
                {
                    word.Add(new TextRun(pieces[i], part));
                }
            }
        }

        if (word.Count > 0)
        {
            words.Add(word);
        }

        return words;
    }

    public static string Plain(string text) =>
        string.Join(' ', Words(text).Select(w => string.Concat(w.Select(r => r.Text))));

    [GeneratedRegex(@"\{(?<part>[ab]):(?<text>[^}]*)\}|[^{]+|\{")]
    private static partial Regex Token();
}
