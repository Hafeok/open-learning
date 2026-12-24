using Fundament.Domain.Content;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Fundament.App.Services;

/// <summary>Reads the published content from where the app itself came from.</summary>
public sealed class HttpContentSource(HttpClient http) : IContentSource
{
    private const string Root = "content/";

    public async Task<string> ReadManifestAsync() =>
        System.Text.Encoding.UTF8.GetString(await ReadFileAsync("manifest.json"));

    public async Task<byte[]> ReadFileAsync(string path)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, Root + path);
        request.SetBrowserRequestCache(BrowserRequestCache.NoCache);
        using HttpResponseMessage response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync();
    }
}
