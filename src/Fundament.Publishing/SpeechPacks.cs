using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Fundament.Domain.Content;

namespace Fundament.Publishing;

/// <summary>
/// Puts the recordings together in packs, for a host that limits the number of files. The manifest still lists each
/// recording with its hash, and tells which pack it is in and where. The recordings of a module lie together, so a
/// subject without sound is hardly fetched with the others, and a changed module only changes its own packs.
/// </summary>
public static class SpeechPacks
{
    public const string Folder = "packs/";

    /// <summary>A recording that is played before it is on the device waits for its whole pack.</summary>
    public const int LargestPack = 512 * 1024;

    /// <param name="root">The folder with the published content. The recordings in it are replaced by packs.</param>
    public static void Pack(string root)
    {
        string manifestFile = Path.Combine(root, "manifest.json");
        JsonNode manifest = JsonNode.Parse(File.ReadAllText(manifestFile))!;
        JsonArray files = manifest["files"]!.AsArray();
        Dictionary<string, JsonNode> waiting = files
            .Where(f => PathOf(f!).StartsWith(Speech.Folder, StringComparison.Ordinal) && f!["pack"] is null)
            .ToDictionary(f => PathOf(f!), f => f!);

        ContentIndex index = ContentIndex.Parse(File.ReadAllText(Path.Combine(root, ContentIndex.FileName)));
        IEnumerable<IEnumerable<string>> groups =
        [
            .. index.Modules.Select(m => m.Recordings.Select(Speech.PathOfName)),
            // Animals, substances and buttons. The names are hashes, so a new one only changes the pack it falls in.
            .. waiting.Keys.Order(StringComparer.Ordinal).GroupBy(path => path[..(Speech.Folder.Length + 2)]).ToArray(),
        ];

        Directory.CreateDirectory(Path.Combine(root, Folder));
        foreach (IEnumerable<string> group in groups)
        {
            List<(JsonNode Entry, byte[] Bytes)> pack = [];
            foreach (string path in group)
            {
                if (!waiting.Remove(path, out JsonNode? entry))
                {
                    continue; // Not recorded, or in the pack of an earlier module.
                }

                byte[] bytes = File.ReadAllBytes(Path.Combine(root, path));
                if (pack.Sum(p => p.Bytes.Length) + bytes.Length > LargestPack)
                {
                    Write(root, pack);
                    pack.Clear();
                }

                pack.Add((entry, bytes));
            }

            Write(root, pack);
        }

        // Such a host is open to all, and a visitor should not get hundreds of MB without asking for them.
        manifest["speechIsChosen"] = true;

        // The version tells what the content is, and that is the same.
        File.WriteAllText(manifestFile, manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = false }));
    }

    private static void Write(string root, List<(JsonNode Entry, byte[] Bytes)> pack)
    {
        if (pack.Count == 0)
        {
            return;
        }

        byte[] all = [.. pack.SelectMany(p => p.Bytes)];
        string name = $"{Folder}{Convert.ToHexStringLower(SHA256.HashData(all))[..16]}.bin";
        File.WriteAllBytes(Path.Combine(root, name), all);
        int offset = 0;
        foreach ((JsonNode entry, byte[] bytes) in pack)
        {
            entry["pack"] = name;
            entry["offset"] = offset;
            entry["size"] = bytes.Length;
            offset += bytes.Length;
            File.Delete(Path.Combine(root, PathOf(entry)));
        }
    }

    private static string PathOf(JsonNode file) => (string)file["path"]!;
}
