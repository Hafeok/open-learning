using System.Security.Cryptography;
using System.Text;
using Fundament.Domain.Content;

namespace Fundament.Tests;

public class ContentLibraryTests
{
    private readonly FakeSource source = new();
    private readonly FakeCache cache = new();

    public ContentLibraryTests() => source.Publish("1", ("a.ttl", ""), ("figures/x.svg", "<svg>1</svg>"));

    private ContentLibrary NewLibrary() => new(source, cache);

    [Fact]
    public async Task The_first_version_is_fetched_and_can_be_opened_later_without_the_source()
    {
        Assert.Null(await NewLibrary().OpenCachedAsync());
        Assert.Equal("1", (await NewLibrary().FetchUpdateAsync())!.Version);

        source.IsOffline = true;
        LoadedContent opened = (await NewLibrary().OpenCachedAsync())!;
        Assert.Equal("1", opened.Version);
        Assert.Equal("<svg>1</svg>", opened.Figures["x"]);
    }

    [Fact]
    public async Task Only_changed_files_are_fetched_and_old_ones_are_removed()
    {
        await NewLibrary().FetchUpdateAsync();
        source.Fetched.Clear();
        source.Publish("2", ("a.ttl", ""), ("figures/x.svg", "<svg>2</svg>"));

        LoadedContent updated = (await NewLibrary().FetchUpdateAsync())!;

        Assert.Equal("<svg>2</svg>", updated.Figures["x"]);
        Assert.Equal(["figures/x.svg"], source.Fetched);
        Assert.Equal(2, cache.Files.Count);
    }

    [Fact]
    public async Task The_version_in_use_is_not_an_update()
    {
        await NewLibrary().FetchUpdateAsync();
        ContentLibrary library = NewLibrary();
        await library.OpenCachedAsync();

        Assert.Null(await library.FetchUpdateAsync());
    }

    [Theory]
    [InlineData("damaged file")]
    [InlineData("newer schema")]
    [InlineData("unreadable content")]
    [InlineData("no hashes")]
    [InlineData("not a manifest")]
    public async Task Content_that_cannot_be_used_leaves_the_old_in_place(string problem)
    {
        await NewLibrary().FetchUpdateAsync();
        source.Publish("2", ("a.ttl", problem == "unreadable content" ? "not turtle" : ""), ("figures/x.svg", "<svg>2</svg>"));
        switch (problem)
        {
            case "damaged file":
                source.Files["figures/x.svg"] = "<svg>";
                break;
            case "newer schema":
                source.Manifest = source.Manifest.Replace("\"schema\": 1", "\"schema\": 2");
                break;
            case "no hashes":
                source.Manifest = source.Manifest.Replace("sha256", "other");
                break;
            case "not a manifest":
                source.Manifest = "<!DOCTYPE html>";
                break;
        }

        await Assert.ThrowsAsync<ContentRejectedException>(NewLibrary().FetchUpdateAsync);
        Assert.Equal("1", (await NewLibrary().OpenCachedAsync())!.Version);
    }

    [Fact]
    public async Task Species_are_fetched_after_the_rest_and_then_kept_on_the_device()
    {
        const string species = "tree/species/01.tree";
        source.Publish("1", ("tree/animals.tree", "Metazoa | dyr"), ("tree/species.index", "01 1 Metazoa"), (species, "Metazoa\n Canis lupus"));
        LoadedContent fetched = (await NewLibrary().FetchUpdateAsync())!;
        Assert.DoesNotContain(species, source.Fetched);
        await NewLibrary().FetchSpeciesAsync(fetched);
        source.IsOffline = true;

        ContentLibrary library = NewLibrary();
        LoadedContent opened = (await library.OpenCachedAsync())!;

        Assert.Equal(species, opened.Tree!.MissingFile("Metazoa"));
        Assert.Equal("Metazoa\n Canis lupus", await library.ReadSpeciesAsync(opened, species));
    }

    [Fact]
    public async Task A_cache_that_lost_a_file_is_not_used()
    {
        await NewLibrary().FetchUpdateAsync();
        cache.Files.Remove(cache.Files.Keys.First());

        Assert.Null(await NewLibrary().OpenCachedAsync());
        Assert.Equal("1", (await NewLibrary().FetchUpdateAsync())!.Version);
    }

    [Fact]
    public async Task Recordings_are_fetched_after_the_content_and_kept()
    {
        source.Publish("1", ("a.ttl", ""), ("speech/x.mp3", "sound"), ("speech/y.mp3", "other"));
        LoadedContent content = (await NewLibrary().FetchUpdateAsync())!;
        Assert.Equal(["a.ttl"], source.Fetched);
        Assert.Equal("1", (await NewLibrary().OpenCachedAsync())!.Version);

        await NewLibrary().FetchSpeechAsync(content);
        source.Fetched.Clear();
        source.Publish("2", ("a.ttl", ""), ("speech/x.mp3", "sound"));
        await NewLibrary().FetchSpeechAsync((await NewLibrary().FetchUpdateAsync())!);

        Assert.Empty(source.Fetched);
        Assert.Equal(["", "sound"], cache.Files.Values.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task A_damaged_recording_is_skipped()
    {
        source.Publish("1", ("a.ttl", ""), ("speech/x.mp3", "sound"), ("speech/y.mp3", "other"));
        source.Files["speech/x.mp3"] = "noise";

        await NewLibrary().FetchSpeechAsync((await NewLibrary().FetchUpdateAsync())!);

        Assert.Equal(["", "other"], cache.Files.Values.Order(StringComparer.Ordinal));
    }

    private sealed class FakeSource : IContentSource
    {
        public Dictionary<string, string> Files { get; } = [];

        public List<string> Fetched { get; } = [];

        public string Manifest { get; set; } = "";

        public bool IsOffline { get; set; }

        public void Publish(string version, params (string Path, string Text)[] files)
        {
            foreach ((string path, string text) in files)
            {
                Files[path] = text;
            }

            string list = string.Join(", ", files.Select(f =>
                $$"""{ "path": "{{f.Path}}", "sha256": "{{Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(f.Text)))}}" }"""));
            Manifest = $$"""{ "version": "{{version}}", "schema": 1, "files": [{{list}}] }""";
        }

        public Task<string> ReadManifestAsync() =>
            IsOffline ? throw new HttpRequestException() : Task.FromResult(Manifest);

        public Task<byte[]> ReadFileAsync(string path)
        {
            Fetched.Add(path);
            return IsOffline ? throw new HttpRequestException() : Task.FromResult(Encoding.UTF8.GetBytes(Files[path]));
        }
    }

    private sealed class FakeCache : IContentCache
    {
        private string? manifest;

        public Dictionary<string, string> Files { get; } = [];

        public Task<string?> ReadManifestAsync() => Task.FromResult(manifest);

        public Task WriteManifestAsync(string text)
        {
            manifest = text;
            return Task.CompletedTask;
        }

        public Task<string?> ReadFileAsync(string sha256) => Task.FromResult(Files.GetValueOrDefault(sha256));

        public Task WriteFileAsync(string sha256, string text)
        {
            Files[sha256] = text;
            return Task.CompletedTask;
        }

        public Task<bool> HasFileAsync(string sha256) => Task.FromResult(Files.ContainsKey(sha256));

        public Task WriteSpeechAsync(string sha256, byte[] recording) =>
            WriteFileAsync(sha256, Encoding.UTF8.GetString(recording));

        public Task KeepOnlyAsync(IReadOnlyCollection<string> sha256)
        {
            foreach (string stale in Files.Keys.Except(sha256).ToList())
            {
                Files.Remove(stale);
            }

            return Task.CompletedTask;
        }
    }
}
