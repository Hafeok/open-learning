using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fundament.Domain.Elements;
using Fundament.Domain.Tree;

namespace Fundament.Domain.Content;

/// <param name="Speech">The recordings that are published, as path and hash. They may not be on the device yet.</param>
public sealed record LoadedContent(
    string Version,
    ContentPackage Package,
    IReadOnlyDictionary<string, string> Figures,
    IReadOnlyDictionary<string, string> Speech)
{
    /// <summary>The animals, or null when the content has no tree.</summary>
    public AnimalTree? Tree { get; init; }

    /// <summary>The periodic table, or null when the content has none.</summary>
    public SubstanceTable? Elements { get; init; }

    /// <summary>The files with the many species, as path and hash. Like the recordings, they come after the rest.</summary>
    public IReadOnlyDictionary<string, string> Species { get; init; } = new Dictionary<string, string>();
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

    Task<bool> HasFileAsync(string sha256);

    Task WriteSpeechAsync(string sha256, byte[] recording);

    Task KeepOnlyAsync(IReadOnlyCollection<string> sha256);
}

/// <summary>The published content cannot be used by this app. What is on the device stays.</summary>
public sealed class ContentRejectedException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// Keeps one whole version of the content on the device. The cached manifest is the switch: it is written
/// last, so an update that stops halfway leaves the old version in place.
/// </summary>
public sealed partial class ContentLibrary(IContentSource source, IContentCache cache)
{
    public const int SupportedSchema = 1;

    private string? current;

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
            string?[] files = await Task.WhenAll(manifest.Texts.Select(f => cache.ReadFileAsync(f.Sha256)));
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
        string[] files = await Task.WhenAll(manifest.Texts.Select(FetchAsync));
        LoadedContent content = Load(manifest, files);

        foreach ((ManifestFile file, string body) in manifest.Texts.Zip(files))
        {
            await cache.WriteFileAsync(file.Sha256, body);
        }

        await cache.WriteManifestAsync(text);
        await cache.KeepOnlyAsync(manifest.Files.Select(f => f.Sha256).ToHashSet());
        current = text;
        return content;
    }

    /// <summary>
    /// Fetches the recordings this device lacks. Called after the content is in use, so nothing waits for
    /// them. A damaged one is skipped, and what is missing is tried again the next time.
    /// </summary>
    public async Task FetchSpeechAsync(LoadedContent content)
    {
        foreach ((string path, string sha256) in content.Speech)
        {
            if (await cache.HasFileAsync(sha256))
            {
                continue;
            }

            byte[] recording = await source.ReadFileAsync(path);
            if (HashOf(recording) == sha256)
            {
                await cache.WriteSpeechAsync(sha256, recording);
            }
        }
    }

    /// <summary>Fetches the species this device lacks, in the same way. They are read in <see cref="ReadSpeciesAsync"/>.</summary>
    public async Task FetchSpeciesAsync(LoadedContent content)
    {
        foreach ((string path, string sha256) in content.Species)
        {
            if (!await cache.HasFileAsync(sha256))
            {
                await cache.WriteFileAsync(sha256, await FetchAsync(new ManifestFile(path, sha256)));
            }
        }
    }

    /// <summary>Reads species from the device, or from the source when they are not there yet.</summary>
    public Task<string> ReadSpeciesAsync(LoadedContent content, string path) =>
        FetchAsync(new ManifestFile(path, content.Species[path]));

    private static string HashOf(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    private async Task<string> FetchAsync(ManifestFile file)
    {
        if (await cache.ReadFileAsync(file.Sha256) is { } cached)
        {
            return cached;
        }

        byte[] bytes = await source.ReadFileAsync(file.Path);
        return HashOf(bytes) == file.Sha256
            ? Encoding.UTF8.GetString(bytes)
            : throw new ContentRejectedException($"{file.Path} does not match its hash");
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
        (string Path, string Text)[] files = manifest.Texts.Zip(texts, (f, t) => (f.Path, t)).ToArray();
        Dictionary<string, string> byPath = files.ToDictionary(f => f.Path, f => f.Text);
        try
        {
            return new LoadedContent(
                manifest.Version,
                ContentPackage.Read(files.Where(f => f.Path.EndsWith(".ttl", StringComparison.Ordinal)).Select(f => f.Text)),
                files.Where(f => f.Path.EndsWith(".svg", StringComparison.Ordinal))
                    .ToDictionary(f => Path.GetFileNameWithoutExtension(f.Path), f => f.Text),
                manifest.Files.Where(f => f.IsSpeech).ToDictionary(f => f.Path, f => f.Sha256))
            {
                Tree = AnimalTree.Read(byPath),
                Elements = SubstanceTable.Read(byPath),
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
        /// <summary>The files the content cannot be used without.</summary>
        [JsonIgnore]
        public IEnumerable<ManifestFile> Texts => Files.Where(f => !f.IsSpeech && !AnimalTree.IsSpecies(f.Path));
    }

    internal sealed record ManifestFile(string Path, string Sha256)
    {
        [JsonIgnore]
        public bool IsSpeech => Path.StartsWith(Speech.Folder, StringComparison.Ordinal);
    }

    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true)]
    [JsonSerializable(typeof(Manifest))]
    internal sealed partial class ManifestContext : JsonSerializerContext;
}
