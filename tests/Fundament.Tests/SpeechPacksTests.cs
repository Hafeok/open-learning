using System.Security.Cryptography;
using System.Text.Json;
using Fundament.Domain.Content;
using Fundament.Publishing;

namespace Fundament.Tests;

public sealed class SpeechPacksTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("fundament-packs").FullName;

    public void Dispose() => Directory.Delete(root, recursive: true);

    [Fact]
    public void Every_recording_can_be_read_from_its_pack_and_a_module_has_its_own()
    {
        Dictionary<string, byte[]> recordings = new[] { "a1", "a2", "both", "b1", "b2", "b3", "button" }
            .ToDictionary(Speech.PathOf, _ => RandomNumberGenerator.GetBytes(200 * 1024));
        Publish(recordings, ("a", ["a1", "a2", "both", "not recorded"]), ("b", ["b1", "both", "b2", "b3"]));

        SpeechPacks.Pack(root);

        Dictionary<string, ManifestFile> files = ReadManifest();
        Assert.Equal(recordings.Keys.Append("a.ttl").Order(), files.Keys.Order());
        Assert.Null(files["a.ttl"].Pack);
        Assert.Contains("\"speechIsChosen\":true", File.ReadAllText(Path.Combine(root, "manifest.json")));
        foreach ((string path, byte[] bytes) in recordings)
        {
            byte[] pack = File.ReadAllBytes(Path.Combine(root, files[path].Pack!));
            Assert.True(pack.Length <= SpeechPacks.LargestPack);
            Assert.Equal(bytes, files[path].ReadFrom(pack));
            Assert.False(File.Exists(Path.Combine(root, path)));
        }

        string[] PacksOf(params string[] texts) => [.. texts.Select(t => files[Speech.PathOf(t)].Pack!).Distinct()];
        Assert.Equal(2, PacksOf("a1", "a2", "both").Length);
        Assert.Equal(2, PacksOf("b1", "b2", "b3").Length);
        Assert.Empty(PacksOf("a1", "a2", "both").Intersect(PacksOf("b1", "b2", "b3", "button")));
        Assert.Empty(PacksOf("button").Intersect(PacksOf("b1", "b2", "b3")));
    }

    [Fact]
    public void A_pack_that_is_too_short_gives_nothing() =>
        Assert.Empty(new ManifestFile("speech/x.mp3", "") { Pack = "packs/x.bin", Offset = 5, Size = 6 }.ReadFrom(new byte[10]));

    private void Publish(Dictionary<string, byte[]> recordings, params (string Concept, string[] Texts)[] modules)
    {
        Directory.CreateDirectory(Path.Combine(root, Speech.Folder));
        foreach ((string path, byte[] bytes) in recordings)
        {
            File.WriteAllBytes(Path.Combine(root, path), bytes);
        }

        File.WriteAllText(Path.Combine(root, ContentIndex.FileName), new ContentIndex(
            [.. modules.Select(m => new IndexedModule([], new(m.Concept, m.Texts[0], null), [.. m.Texts.Select(Speech.NameOf)]))]).ToJson());
        File.WriteAllText(Path.Combine(root, "manifest.json"), JsonSerializer.Serialize(new
        {
            version = "1",
            schema = 1,
            files = recordings.Select(r => new { path = r.Key, sha256 = "", size = r.Value.Length }).Append(new { path = "a.ttl", sha256 = "", size = 0 }),
        }));
    }

    private Dictionary<string, ManifestFile> ReadManifest() =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "manifest.json"))).RootElement.GetProperty("files")
            .Deserialize<ManifestFile[]>(JsonSerializerOptions.Web)!.ToDictionary(f => f.Path);
}
