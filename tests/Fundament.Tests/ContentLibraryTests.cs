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
    }

    [Fact]
    public async Task The_first_visit_opens_without_the_figures_and_fetches_them_afterwards()
    {
        LoadedContent content = (await NewLibrary().FetchUpdateAsync())!;
        Assert.Equal(["a.ttl"], source.Fetched);

        await NewLibrary().FetchTheRestAsync(content);
        source.IsOffline = true;

        Assert.Equal("<svg>1</svg>", await NewLibrary().ReadFigureAsync(content, "x"));
        Assert.Null(await NewLibrary().ReadFigureAsync(content, "unknown"));
    }

    [Fact]
    public async Task A_figure_that_is_shown_before_it_is_on_the_device_is_fetched_and_kept()
    {
        LoadedContent content = (await NewLibrary().FetchUpdateAsync())!;
        Assert.Equal("<svg>1</svg>", await NewLibrary().ReadFigureAsync(content, "x"));

        source.IsOffline = true;
        Assert.Equal("<svg>1</svg>", await NewLibrary().ReadFigureAsync(content, "x"));
    }

    [Fact]
    public async Task A_module_in_the_index_is_read_when_it_is_opened()
    {
        PublishModule("1", "Q?", "S.");
        LoadedContent content = (await NewLibrary().FetchUpdateAsync())!;

        Assert.Equal(new ModuleSummary("a", "Q?", null), content.Package.SummaryFor("a"));
        Assert.Equal("S.", content.Package.ModuleFor("a")!.Steps.Single().Text);
        Assert.Equal(2, content.Package.Recordings.Count());
    }

    [Fact]
    public async Task A_changed_module_that_cannot_be_read_leaves_the_old_in_place()
    {
        PublishModule("1", "Q?", "S.");
        await NewLibrary().FetchUpdateAsync();
        PublishModule("2", "Q?", "S.", "f:tasks ( [ a f:FutureTask ; f:exercises f:a ] )");

        await Assert.ThrowsAsync<ContentRejectedException>(NewLibrary().FetchUpdateAsync);
        Assert.Equal("1", (await NewLibrary().OpenCachedAsync())!.Version);
    }

    // The index is made from the readable part, as a newer app would make it.
    // Recordings have their text as their sound.
    private void PublishModule(string version, string question, string step, string tasks = "f:tasks ()", params string[] recorded)
    {
        string Text(string t) => $"""
            @prefix f: <https://example.org/fundament#> .
            f:modul-a a f:Module ; f:teaches f:a ; f:question "{question}" ; f:steps ( [ f:text "{step}" ] ) ; {t} .
            """;
        IndexedModule known = ContentIndex.Build([Text("f:tasks ()")]).Modules.Single();
        string hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Text(tasks))));
        const string concept = """
            @prefix f: <https://example.org/fundament#> .
            f:Fag a f:Subject ; f:label "Fag" .
            f:a a f:Concept ; f:label "A" ; f:subject f:Fag .
            """;
        source.Publish(
            version,
            [
                ("index.json", new ContentIndex([known with { Files = [hash] }]).ToJson()),
                ("curriculum/a.ttl", concept),
                ("modules/a.ttl", Text(tasks)),
                .. recorded.Select(text => (Speech.PathOf(text), text)),
            ]);
    }

    [Fact]
    public async Task Only_changed_files_are_fetched_and_old_ones_are_removed()
    {
        await NewLibrary().FetchUpdateAsync();
        source.Fetched.Clear();
        source.Publish("2", ("a.ttl", ""), ("figures/x.svg", "<svg>2</svg>"));

        LoadedContent updated = (await NewLibrary().FetchUpdateAsync())!;

        Assert.Equal(["figures/x.svg"], source.Fetched);
        Assert.Equal("<svg>2</svg>", await NewLibrary().ReadFigureAsync(updated, "x"));
        Assert.Equal(2, cache.Files.Count);
    }

    [Fact]
    public async Task An_update_tells_how_many_of_the_new_files_are_here()
    {
        await NewLibrary().FetchUpdateAsync();
        source.Publish("2", ("a.ttl", ""), ("figures/x.svg", "<svg>2</svg>"), ("figures/y.svg", "<svg>3</svg>"));
        ContentLibrary library = NewLibrary();
        List<(int, int)> told = [];
        library.FilesFetched += () => told.Add(library.UpdateFiles);

        await library.FetchUpdateAsync();

        Assert.Equal([(0, 2), (1, 2), (2, 2)], told);
    }

    [Fact]
    public async Task The_rest_counts_what_is_here_and_not_what_is_damaged_or_unwanted()
    {
        source.Publish("1", ("a.ttl", ""), ("figures/x.svg", "x"), ("speech/y.mp3", "y"), ("speech/z.mp3", "z"));
        source.Files["figures/x.svg"] = "damaged";
        ContentLibrary library = NewLibrary();
        LoadedContent content = (await library.FetchUpdateAsync())!;
        Assert.Equal((0, 0), library.RestFiles);

        library.Unwanted = new HashSet<string> { content.Speech["speech/z.mp3"].Sha256 };
        await library.FetchTheRestAsync(content);
        Assert.Equal((1, 2), library.RestFiles);
        Assert.False(library.IsFetchingRest);

        library.Unwanted = new HashSet<string> { content.Speech["speech/y.mp3"].Sha256 };
        await library.RemoveUnwantedAsync();
        Assert.Equal((0, 1), library.RestFiles);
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
        await NewLibrary().FetchTheRestAsync(fetched);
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

        await NewLibrary().FetchTheRestAsync(content);
        source.Fetched.Clear();
        source.Publish("2", ("a.ttl", ""), ("speech/x.mp3", "sound"));
        await NewLibrary().FetchTheRestAsync((await NewLibrary().FetchUpdateAsync())!);

        Assert.Empty(source.Fetched);
        Assert.Equal(["", "sound"], cache.Files.Values.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task A_damaged_recording_is_skipped()
    {
        source.Publish("1", ("a.ttl", ""), ("speech/x.mp3", "sound"), ("speech/y.mp3", "other"));
        source.Files["speech/x.mp3"] = "noise";

        await NewLibrary().FetchTheRestAsync((await NewLibrary().FetchUpdateAsync())!);

        Assert.Equal(["", "other"], cache.Files.Values.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Recordings_in_a_pack_are_fetched_at_once_and_a_damaged_one_is_skipped()
    {
        static string Entry(string path, string text, int offset) =>
            $$"""{ "path": "{{path}}", "sha256": "{{Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)))}}", "size": {{text.Length}}, "pack": "packs/1.bin", "offset": {{offset}} }""";
        source.Files["packs/1.bin"] = "onetwoXXXXX";
        source.Manifest = $$"""{ "version": "1", "schema": 1, "files": [{{Entry("speech/x.mp3", "one", 0)}}, {{Entry("speech/y.mp3", "two", 3)}}, {{Entry("speech/z.mp3", "three", 6)}}] }""";

        LoadedContent content = (await NewLibrary().FetchUpdateAsync())!;
        await NewLibrary().FetchTheRestAsync(content);

        Assert.Equal(["packs/1.bin"], source.Fetched);
        Assert.Equal(["one", "two"], cache.Files.Values.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task A_subject_without_sound_keeps_the_question_and_what_is_used_elsewhere()
    {
        PublishModule("1", "Q?", "S.", recorded: ["Q?", "S.", "Hjem"]);
        LoadedContent content = (await NewLibrary().FetchUpdateAsync())!;
        ManifestFile only = Assert.Single(content.SpeechOnlyIn(new HashSet<string> { "Fag" }));
        Assert.Equal(Speech.PathOf("S."), only.Path);
        Assert.Equal(7, only.Size);
        Assert.Empty(content.SpeechOnlyIn(new HashSet<string> { "Other" }));

        ContentLibrary library = NewLibrary();
        library.Unwanted = new HashSet<string> { only.Sha256 };
        await library.FetchTheRestAsync(content);
        Assert.DoesNotContain(only.Path, source.Fetched);
        Assert.Superset(new HashSet<string> { "Q?", "Hjem" }, cache.Files.Values.ToHashSet());

        library.Unwanted = new HashSet<string>();
        source.Fetched.Clear();
        await library.FetchTheRestAsync(content);
        Assert.Equal([only.Path], source.Fetched);

        library.Unwanted = new HashSet<string> { only.Sha256 };
        await library.RemoveUnwantedAsync();
        Assert.DoesNotContain("S.", cache.Files.Values);
        Assert.Contains("Q?", cache.Files.Values);
    }

    [Fact]
    public async Task Two_that_fetch_the_rest_at_once_fetch_each_file_once()
    {
        LoadedContent content = (await NewLibrary().FetchUpdateAsync())!;
        source.Fetched.Clear();
        source.Wait = new TaskCompletionSource();
        ContentLibrary library = NewLibrary();

        Task both = Task.WhenAll(library.FetchTheRestAsync(content), library.FetchTheRestAsync(content));
        source.Wait.SetResult();
        await both;

        Assert.Equal(["figures/x.svg"], source.Fetched);
    }

    private sealed class FakeSource : IContentSource
    {
        public Dictionary<string, string> Files { get; } = [];

        public List<string> Fetched { get; } = [];

        public string Manifest { get; set; } = "";

        public bool IsOffline { get; set; }

        /// <summary>Holds every file back until it is set.</summary>
        public TaskCompletionSource? Wait { get; set; }

        public void Publish(string version, params (string Path, string Text)[] files)
        {
            foreach ((string path, string text) in files)
            {
                Files[path] = text;
            }

            string list = string.Join(", ", files.Select(f =>
                $$"""{ "path": "{{f.Path}}", "sha256": "{{Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(f.Text)))}}", "size": 7 }"""));
            Manifest = $$"""{ "version": "{{version}}", "schema": 1, "files": [{{list}}] }""";
        }

        public Task<string> ReadManifestAsync() =>
            IsOffline ? throw new HttpRequestException() : Task.FromResult(Manifest);

        public async Task<byte[]> ReadFileAsync(string path)
        {
            Fetched.Add(path);
            await (Wait?.Task ?? Task.CompletedTask);
            return IsOffline ? throw new HttpRequestException() : Encoding.UTF8.GetBytes(Files[path]);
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

        public Task<IReadOnlyCollection<string>> FindMissingAsync(IReadOnlyCollection<string> sha256) =>
            Task.FromResult<IReadOnlyCollection<string>>([.. sha256.Where(f => !Files.ContainsKey(f))]);

        public Task WriteSpeechAsync(string sha256, byte[] recording) =>
            WriteFileAsync(sha256, Encoding.UTF8.GetString(recording));

        public Task RemoveAsync(IReadOnlyCollection<string> sha256)
        {
            foreach (string file in sha256)
            {
                Files.Remove(file);
            }

            return Task.CompletedTask;
        }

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
