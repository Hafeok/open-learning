using System.Text.RegularExpressions;

namespace Fundament.Domain.Content;

/// <summary>
/// A piece of a word. Part is 'a' or 'b' when it belongs to a coloured part of the figure. Language is "en", "de" or "fr"
/// when it is not Danish.
/// </summary>
public readonly record struct TextRun(string Text, char? Part, string? Language = null);

/// <summary>
/// Text where {a:...} and {b:...} mark the two parts a figure also shows, and {en:...}, {de:...} and {fr:...} mark words in
/// another language, which another voice says. Marks cannot stand inside each other.
/// </summary>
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
            string? language = match.Groups["language"].Success ? match.Groups["language"].Value : null;
            string[] pieces = (match.Groups["text"].Success ? match.Groups["text"].Value : match.Value).Split(' ');
            for (int i = 0; i < pieces.Length; i++)
            {
                if (i > 0 && word.Count > 0)
                {
                    words.Add(word);
                    word = [];
                }

                if (pieces[i].Length > 0)
                {
                    word.Add(new TextRun(pieces[i], part, language));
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

    /// <summary>The text as the voices need it: the marks for the figure are gone, and the marks for languages are kept.</summary>
    public static string Spoken(string text)
    {
        List<string> words = [];
        string? current = null;
        foreach (IReadOnlyList<TextRun> word in Words(text))
        {
            string said = "";
            foreach (TextRun run in word)
            {
                // The mark before ends at the end of its last word, and not after the space.
                if (run.Language != current && current is not null)
                {
                    if (said.Length == 0)
                    {
                        words[^1] += "}";
                    }
                    else
                    {
                        said += "}";
                    }
                }

                said += run.Language != current && run.Language is not null ? $"{{{run.Language}:{run.Text}" : run.Text;
                current = run.Language;
            }

            words.Add(said);
        }

        return string.Join(' ', words) + (current is null ? "" : "}");
    }

    /// <summary>Whether some of the text is in another language than Danish.</summary>
    public static bool HasForeign(string text) => Words(text).Any(w => w.Any(r => r.Language is not null));

    /// <summary>The language of a text that is marked from end to end, and the text without the mark.</summary>
    public static (string? Language, string Text) Unwrap(string text) =>
        Token().Match(text) is { Success: true } match && match.Length == text.Length && match.Groups["language"].Success
            ? (match.Groups["language"].Value, match.Groups["text"].Value)
            : (null, text);

    /// <summary>The opposite of <see cref="Unwrap"/>.</summary>
    public static string Wrap(string? language, string text) => language is null ? text : $"{{{language}:{text}}}";

    [GeneratedRegex(@"\{(?:(?<part>[ab])|(?<language>en|de|fr)):(?<text>[^{}]*)\}|[^{]+|\{")]
    private static partial Regex Token();
}
