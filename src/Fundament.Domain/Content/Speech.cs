using System.Security.Cryptography;
using System.Text;

namespace Fundament.Domain.Content;

/// <summary>
/// The recordings of what is read aloud. A recording is named after its text, so a changed text has none
/// until a new one is made.
/// </summary>
public static class Speech
{
    public const string Folder = "speech/";

    /// <summary>Where the recording of a text lies in the content. Marks for the figure's parts do not count.</summary>
    public static string PathOf(string text) => PathOfName(NameOf(text));

    /// <summary>The name of the recording, from the hash of the text.</summary>
    public static string NameOf(string text) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(MarkedText.Plain(text))))[..16];

    public static string PathOfName(string name) => $"{Folder}{name}.mp3";

    /// <summary>Whether the text is a single sound, such as "/s/", and not the name of the letter.</summary>
    public static bool IsSound(string text) => text is ['/', _, .., '/'];
}
