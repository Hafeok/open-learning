using Fundament.Domain.Content;
using Microsoft.JSInterop;

namespace Fundament.App.Services;

/// <summary>Keeps the content in the browser's Cache Storage.</summary>
public sealed class BrowserContentCache(IJSRuntime js) : IContentCache
{
    private const string ManifestKey = "manifest";

    private readonly Lazy<Task<IJSObjectReference>> module =
        new(() => js.InvokeAsync<IJSObjectReference>("import", "./js/content-cache.js").AsTask());

    public Task<string?> ReadManifestAsync() => ReadFileAsync(ManifestKey);

    public Task WriteManifestAsync(string manifest) => WriteFileAsync(ManifestKey, manifest);

    public async Task<string?> ReadFileAsync(string sha256) =>
        await (await module.Value).InvokeAsync<string?>("read", sha256);

    public async Task WriteFileAsync(string sha256, string text) =>
        await (await module.Value).InvokeVoidAsync("write", sha256, text);

    public async Task<IReadOnlyCollection<string>> FindMissingAsync(IReadOnlyCollection<string> sha256) =>
        await (await module.Value).InvokeAsync<string[]>("findMissing", sha256);

    public async Task WriteSpeechAsync(string sha256, byte[] recording) =>
        await (await module.Value).InvokeVoidAsync("writeSpeech", sha256, recording);

    public async Task<IReadOnlyCollection<string>> ReadPlacesAsync() =>
        await (await module.Value).InvokeAsync<string[]>("readPlaces");

    public async Task AddPlaceAsync(string place) => await (await module.Value).InvokeVoidAsync("addPlace", place);

    public async Task KeepOnlyAsync(IReadOnlyCollection<string> sha256) =>
        await (await module.Value).InvokeVoidAsync("keepOnly", sha256.Append(ManifestKey));
}
