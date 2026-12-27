using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fundament.Domain.Elements;
using Fundament.Domain.Tree;

namespace Fundament.Domain.Content;

/// <param name="Figures">The published figures, as name and file. They may not be on the device yet.</param>
/// <param name="Speech">The published recordings, as path and file. They may not be on the device yet.</param>
public sealed record LoadedContent(
    string Version,
    ContentPackage Package,
    IReadOnlyDictionary<string, ManifestFile> Figures,
    IReadOnlyDictionary<string, ManifestFile> Speech)
{
    /// <summary>
    /// Whether a device waits with the recordings in the modules until an adult chooses them. A site that is open to all
    /// says so, because they take up hundreds of MB. See Fundament.Publishing.
    /// </summary>
    public bool SpeechIsChosen { get; init; }

    /// <summary>The animals, or null when the content has no tree.</summary>
    public AnimalTree? Tree { get; init; }

    /// <summary>The periodic table, or null when the content has none.</summary>
    public SubstanceTable? Elements { get; init; }

    /// <summary>The modules that are read when they are opened. Empty when the content has no index, and then all are read at once.</summary>
    public ContentIndex Index { get; init; } = ContentIndex.Empty;

    /// <summary>The files with the many species, as path and hash. Like the recordings, they come after the rest.</summary>
    public IReadOnlyDictionary<string, string> Species { get; init; } = new Dictionary<string, string>();

    /// <summary>
    /// The recordings that only the modules of these subjects use. The questions are not among them: they are on the
    /// cards, so a child who cannot read yet can still hear what there is to choose from.
    /// </summary>
    public IReadOnlyList<ManifestFile> SpeechOnlyIn(IReadOnlySet<string> subjects)
    {
        HashSet<string> names = [.. Package.RecordingsIn(s => subjects.Contains(s.Id))];
        names.ExceptWith(Package.RecordingsIn(s => !subjects.Contains(s.Id)));
        names.ExceptWith(Package.QuestionRecordings);
        return [.. names.Select(Content.Speech.PathOfName).Where(Speech.ContainsKey).Select(path => Speech[path])];
    }
}

/// <summary>One published file and the hash of what is in it.</summary>
public sealed record ManifestFile(string Path, string Sha256)
{
    /// <summary>How many bytes it takes up. 0 when the manifest does not tell.</summary>
    public long Size { get; init; }

    /// <summary>The file it is published in together with others, or null when it is a file of its own. See Fundament.Publishing.</summary>
    public string? Pack { get; init; }

    /// <summary>Where in the pack it begins.</summary>
    public long Offset { get; init; }

    /// <summary>Reads it from the pack. Empty when the pack is too short, and then the hash is wrong.</summary>
    public byte[] ReadFrom(byte[] pack) =>
        Offset >= 0 && Size >= 0 && Offset + Size <= pack.Length ? pack[(int)Offset..(int)(Offset + Size)] : [];

    [JsonIgnore]
    public bool IsSpeech => Path.StartsWith(Speech.Folder, StringComparison.Ordinal);

    [JsonIgnore]
    public bool IsFigure => Path.EndsWith(".svg", StringComparison.Ordinal);

    /// <summary>Whether the app cannot open without it. The number of the others grows by dozens with every module.</summary>
    [JsonIgnore]
    public bool IsNeededToOpen => !IsSpeech && !IsFigure && !AnimalTree.IsSpecies(Path);
}

/// <summary>Where the published content comes from.</summary>
public interface IContentSource
{
    Task<string> ReadManifestAsync();

    Task<byte[]> ReadFileAsync(string path);
}

/// <summary>The content kept on this device. Files are found by their hash, so two versions can be there at once.</summary>
public interface IContentCache
{
    Task<string?> ReadManifestAsync();

    Task WriteManifestAsync(string manifest);

    Task<string?> ReadFileAsync(string sha256);

    Task WriteFileAsync(string sha256, string text);

    /// <summary>Those of the files the device lacks. None on a device that cannot keep any.</summary>
    Task<IReadOnlyCollection<string>> FindMissingAsync(IReadOnlyCollection<string> sha256);

    Task WriteSpeechAsync(string sha256, byte[] recording);

    Task RemoveAsync(IReadOnlyCollection<string> sha256);

    Task KeepOnlyAsync(IReadOnlyCollection<string> sha256);
}

/// <summary>The published content cannot be used by this app. What is on the device stays.</summary>
public sealed class ContentRejectedException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// Keeps one version of the content on the device. The cached manifest is the switch: it is written last, so an
/// update that stops halfway leaves the old version in place. The first visit only waits for what the app needs to
/// open. Figures, recordings and species come after it, and a figure that is shown before then is fetched on its own.
/// </summary>
public sealed partial class ContentLibrary(IContentSource source, IContentCache cache)
{
    public const int SupportedSchema = 1;

    // The browser fetches about this many from one host at a time anyway.
    private const int AtOnce = 6;

    // What is being fetched now, so a subject that is chosen meanwhile does not make two fetch the same.
    private readonly HashSet<string> underway = [];

    // The figures, recordings and species this device should have, and those of them it lacks.
    private readonly HashSet<string> wanted = [];
    private readonly HashSet<string> lacking = [];
    private int fetchingRest;

    private string? current;

    /// <summary>The files fetched so far of a new version, and how many it has that the old one has not. All is 0 when there is none.</summary>
    public (int Done, int All) UpdateFiles { get; private set; }

    /// <summary>How many of the figures, recordings and species this device should have are here. All is 0 until it is counted.</summary>
    public (int Done, int All) RestFiles => (wanted.Count - lacking.Count, wanted.Count);

    public bool IsFetchingRest => fetchingRest > 0;

    /// <summary>The numbers above changed.</summary>
    public event Action? FilesFetched;

    /// <summary>
    /// Hashes of the recordings an adult chose not to have here. They are not fetched. The choice never follows what a
    /// child opens, because the host would see it in what is fetched.
    /// </summary>
    public IReadOnlySet<string> Unwanted { get; set; } = new HashSet<string>();

    /// <summary>The version on this device, or null when there is none that can be used.</summary>
    public async Task<LoadedContent?> OpenCachedAsync()
    {
        if (await cache.ReadManifestAsync() is not { } text)
        {
            return null;
        }

        try
        {
            Manifest manifest = ReadManifest(text);
            string?[] files = await Task.WhenAll(manifest.NeededToOpen.Select(f => cache.ReadFileAsync(f.Sha256)));
            if (files.Contains(null))
            {
                return null;
            }

            LoadedContent content = Load(manifest, files!);
            current = text;
            return content;
        }
        catch (ContentRejectedException)
        {
            return null;
        }
    }

    /// <summary>
    /// Fetches the published version, or returns null when it is the one already in use. Only files that
    /// changed are fetched, and nothing on the device changes unless all of it can be used.
    /// </summary>
    public async Task<LoadedContent?> FetchUpdateAsync()
    {
        string text = await source.ReadManifestAsync();
        if (text == current)
        {
            return null;
        }

        Manifest manifest = ReadManifest(text);
        HashSet<string>? before = await ReadHashesInUseAsync();
        ManifestFile[] needed = manifest.NeededToOpen.ToArray();
        ManifestFile[] figures = before is null ? [] : [.. manifest.Files.Where(f => f.IsFigure && !before.Contains(f.Sha256))];
        UpdateFiles = (0, needed.Count(IsNew) + figures.Length);
        FilesFetched?.Invoke();
        string[] files = await Task.WhenAll(needed.Select(FetchAndCountAsync));
        LoadedContent content = Load(manifest, files);
        if (before is not null)
        {
            // The old version works, so the new one must be whole before it takes over.
            await Task.WhenAll(figures.Select(FetchAndCountAsync));
            await ReadModulesAsync(content.Package, content.Index.Modules.Where(m => !before.IsSupersetOf(m.Files)));
        }

        await cache.WriteManifestAsync(text);
        await cache.KeepOnlyAsync(manifest.Files.Select(f => f.Sha256).ToHashSet());
        current = text;
        return content;

        bool IsNew(ManifestFile file) => before?.Contains(file.Sha256) != true;

        async Task<string> FetchAndCountAsync(ManifestFile file)
        {
            string fetched = await FetchAndKeepAsync(file);
            if (IsNew(file))
            {
                UpdateFiles = (UpdateFiles.Done + 1, UpdateFiles.All);
                FilesFetched?.Invoke();
            }

            return fetched;
        }
    }

    /// <summary>What the version on the device consists of, or null when there is none.</summary>
    private async Task<HashSet<string>?> ReadHashesInUseAsync()
    {
        try
        {
            return (current ?? await cache.ReadManifestAsync()) is { } text
                ? ReadManifest(text).Files.Select(f => f.Sha256).ToHashSet()
                : null;
        }
        catch (ContentRejectedException)
        {
            return null;
        }
    }

    // A module can need a newer app, and that only shows when it is read. The pauses let the screen react.
    private static async Task ReadModulesAsync(ContentPackage package, IEnumerable<IndexedModule> modules)
    {
        try
        {
            foreach (IndexedModule module in modules)
            {
                package.ModuleFor(module.Summary.ConceptId);
                await Task.Yield();
            }
        }
        catch (Exception e)
        {
            throw new ContentRejectedException("A module cannot be read", e);
        }
    }

    /// <summary>
    /// Fetches the figures, recordings and species this device lacks. Called after the content is in use, so nothing
    /// waits for them. A damaged one is skipped, and what is missing is tried again the next time.
    /// </summary>
    public async Task FetchTheRestAsync(LoadedContent content)
    {
        ManifestFile[] rest =
        [
            .. content.Figures.Values,
            .. content.Speech.Values,
            .. content.Species.Select(f => new ManifestFile(f.Key, f.Value)),
        ];
        HashSet<string> missing = [.. await cache.FindMissingAsync([.. rest.Select(f => f.Sha256)])];
        wanted.Clear();
        wanted.UnionWith(rest.Select(f => f.Sha256).Where(f => !Unwanted.Contains(f)));
        lacking.Clear();
        lacking.UnionWith(wanted.Where(missing.Contains));
        fetchingRest++;
        FilesFetched?.Invoke();
        try
        {
            IGrouping<string, ManifestFile>[] published = [.. rest
                .Where(f => lacking.Contains(f.Sha256)).DistinctBy(f => f.Sha256).GroupBy(f => f.Pack ?? f.Path)];
            foreach (IGrouping<string, ManifestFile>[] some in published.Chunk(AtOnce))
            {
                await Task.WhenAll(some.Select(f => KeepAsync(f.Key, f)));
                FilesFetched?.Invoke();
            }
        }
        finally
        {
            fetchingRest--;
            FilesFetched?.Invoke();
        }

        async Task KeepAsync(string path, IEnumerable<ManifestFile> files)
        {
            ManifestFile[] mine = [.. files.Where(f => underway.Add(f.Sha256))];
            if (mine.Length == 0)
            {
                return;
            }

            try
            {
                byte[] fetched = await source.ReadFileAsync(path);
                foreach (ManifestFile file in mine)
                {
                    byte[] bytes = file.Pack is null ? fetched : file.ReadFrom(fetched);
                    if (HashOf(bytes) == file.Sha256 && !Unwanted.Contains(file.Sha256))
                    {
                        await (file.IsSpeech ? cache.WriteSpeechAsync(file.Sha256, bytes) : cache.WriteFileAsync(file.Sha256, Encoding.UTF8.GetString(bytes)));
                        lacking.Remove(file.Sha256);
                    }
                }
            }
            finally
            {
                underway.ExceptWith(mine.Select(f => f.Sha256));
            }
        }
    }

    /// <summary>Removes the recordings that are unwanted now.</summary>
    public Task RemoveUnwantedAsync()
    {
        wanted.ExceptWith(Unwanted);
        lacking.ExceptWith(Unwanted);
        return cache.RemoveAsync(Unwanted);
    }

    /// <summary>Reads a figure from the device, or from the source when it is not there yet. Null when the content has no such figure.</summary>
    public async Task<string?> ReadFigureAsync(LoadedContent content, string figure) =>
        content.Figures.TryGetValue(figure, out ManifestFile? file) ? await FetchAndKeepAsync(file) : null;

    /// <summary>Reads species from the device, or from the source when they are not there yet.</summary>
    public Task<string> ReadSpeciesAsync(LoadedContent content, string path) =>
        FetchAndKeepAsync(new ManifestFile(path, content.Species[path]));

    private static string HashOf(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    private async Task<string> FetchAndKeepAsync(ManifestFile file)
    {
        if (await cache.ReadFileAsync(file.Sha256) is { } cached)
        {
            return cached;
        }

        byte[] bytes = await source.ReadFileAsync(file.Path);
        if (HashOf(bytes) != file.Sha256)
        {
            throw new ContentRejectedException($"{file.Path} does not match its hash");
        }

        string text = Encoding.UTF8.GetString(bytes);
        await cache.WriteFileAsync(file.Sha256, text);
        return text;
    }

    private static Manifest ReadManifest(string text)
    {
        Manifest? manifest;
        try
        {
            manifest = JsonSerializer.Deserialize(text, ManifestContext.Default.Manifest);
        }
        catch (JsonException e)
        {
            throw new ContentRejectedException("The manifest cannot be read", e);
        }

        return manifest?.Schema == SupportedSchema
            ? manifest
            : throw new ContentRejectedException($"The app does not know content schema {manifest?.Schema}");
    }

    private static LoadedContent Load(Manifest manifest, IReadOnlyList<string> texts)
    {
        (ManifestFile File, string Text)[] files = manifest.NeededToOpen.Zip(texts).ToArray();
        Dictionary<string, string> byPath = files.ToDictionary(f => f.File.Path, f => f.Text);
        try
        {
            Dictionary<string, string> byHash = files.DistinctBy(f => f.File.Sha256).ToDictionary(f => f.File.Sha256, f => f.Text);
            ContentIndex index = byPath.TryGetValue(ContentIndex.FileName, out string? json) ? ContentIndex.Parse(json) : ContentIndex.Empty;
            index = new([.. index.Modules.Where(m => m.Files.All(byHash.ContainsKey))]);
            HashSet<string> later = [.. index.Modules.Select(m => m.Files[0])];
            return new LoadedContent(
                manifest.Version,
                ContentPackage.Read(
                    files.Where(f => f.File.Path.EndsWith(".ttl", StringComparison.Ordinal) && !later.Contains(f.File.Sha256)).Select(f => f.Text),
                    index.Modules.Select(m => (m, m.Files.Select(f => byHash[f])))),
                manifest.Files.Where(f => f.IsFigure).ToDictionary(f => Path.GetFileNameWithoutExtension(f.Path)),
                manifest.Files.Where(f => f.IsSpeech).ToDictionary(f => f.Path))
            {
                SpeechIsChosen = manifest.SpeechIsChosen,
                Tree = AnimalTree.Read(byPath),
                Elements = SubstanceTable.Read(byPath),
                Index = index,
                Species = manifest.Files.Where(f => AnimalTree.IsSpecies(f.Path)).ToDictionary(f => f.Path, f => f.Sha256),
            };
        }
        catch (Exception e)
        {
            // Whatever is wrong with it, the answer is the same: do not use it.
            throw new ContentRejectedException($"Content {manifest.Version} cannot be read", e);
        }
    }

    internal sealed record Manifest(string Version, int Schema, IReadOnlyList<ManifestFile> Files)
    {
        public bool SpeechIsChosen { get; init; }

        [JsonIgnore]
        public IEnumerable<ManifestFile> NeededToOpen => Files.Where(f => f.IsNeededToOpen);
    }

    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true)]
    [JsonSerializable(typeof(Manifest))]
    internal sealed partial class ManifestContext : JsonSerializerContext;
}
