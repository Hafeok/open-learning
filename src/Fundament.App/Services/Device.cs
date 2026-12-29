using Fundament.Domain.Content;
using Fundament.Domain.Learning;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Fundament.App.Services;

/// <summary>A recording in the published content.</summary>
public sealed record Recording(ManifestFile File);

/// <summary>What the browser offers: speech, dragging, files and settings that stay on this device.</summary>
public sealed class Device(IJSRuntime js)
{
    private const string IdKey = "fundament.device";
    private const string LastExportKey = "fundament.last-export";
    private const string SilentKey = "fundament.no-speech";
    private const string ProfilesKey = "fundament.profiles";

    private IJSObjectReference? module;

    public string Id { get; private set; } = "";

    /// <summary>The Danish voice on this device, or null when it has none, or none yet.</summary>
    public string? Voice { get; private set; }

    /// <summary>The browser can be a second about its voices, so the app opens without them.</summary>
    public event Action? VoiceFound;

    /// <summary>Whether the browser promised not to evict the log.</summary>
    public bool IsPersistent { get; private set; }

    public async Task StartAsync()
    {
        module = await js.InvokeAsync<IJSObjectReference>("import", "./js/fundament.js");
        _ = FindVoiceAsync(module);
        IsPersistent = await module.InvokeAsync<bool>("persist");
        Id = await ReadAsync(IdKey) ?? "";
        if (Id.Length == 0)
        {
            Id = $"device-{Guid.NewGuid():N}"[..15];
            await WriteAsync(IdKey, Id);
        }
    }

    private async Task FindVoiceAsync(IJSObjectReference from)
    {
        Voice = await from.InvokeAsync<string?>("findVoice");
        if (Voice is not null)
        {
            VoiceFound?.Invoke();
        }
    }

    /// <summary>The profiles on this device, or null when it never kept a list.</summary>
    public async Task<IReadOnlyList<string>?> ReadProfilesAsync() => (await ReadAsync(ProfilesKey))?.Split(';');

    public Task WriteProfilesAsync(IEnumerable<string> profiles) => WriteAsync(ProfilesKey, string.Join(';', profiles));

    /// <summary>The subjects this device fetches no recordings for, or null when no adult has chosen.</summary>
    public async Task<IReadOnlyList<string>?> ReadSilentSubjectsAsync() =>
        (await ReadAsync(SilentKey))?.Split(';', StringSplitOptions.RemoveEmptyEntries);

    public Task WriteSilentSubjectsAsync(IEnumerable<string> subjects) => WriteAsync(SilentKey, string.Join(';', subjects));

    /// <summary>The settings of a profile that have a value, by the name they are kept under.</summary>
    public async Task<Dictionary<string, string>> ReadSettingsAsync(string profile, IEnumerable<string> names)
    {
        Dictionary<string, string> settings = [];
        foreach (string name in names)
        {
            if (await ReadAsync($"fundament.{name}.{profile}") is { Length: > 0 } value)
            {
                settings[name] = value;
            }
        }

        return settings;
    }

    /// <summary>Gives a profile the settings it does not have yet. What is here is never overwritten.</summary>
    public async Task AddSettingsAsync(string profile, IReadOnlyDictionary<string, string> settings)
    {
        Dictionary<string, string> here = await ReadSettingsAsync(profile, settings.Keys);
        foreach ((string name, string value) in settings.Where(s => !here.ContainsKey(s.Key)))
        {
            await WriteAsync($"fundament.{name}.{profile}", value);
        }
    }

    /// <summary>Those of the three original profiles that someone gave a name, an age or another setting.</summary>
    public async Task<IReadOnlyList<string>> FindProfilesWithSettingsAsync()
    {
        List<string> found = [];
        foreach (string profile in (string[])["profil-1", "profil-2", "profil-3"])
        {
            if ((await ReadSettingsAsync(profile, [.. Backup.SettingNames, .. Choices.OldSettings])).Count > 0)
            {
                found.Add(profile);
            }
        }

        return found;
    }

    // The name and the age are kept in this browser, not as events. They leave it only in a backup.
    public Task<string?> ReadNameAsync(string profile) => ReadAsync($"fundament.name.{profile}");

    public Task WriteNameAsync(string profile, string name) => WriteAsync($"fundament.name.{profile}", name);

    public async Task<int?> ReadAgeAsync(string profile) =>
        int.TryParse(await ReadAsync($"fundament.age.{profile}"), out int age) ? age : null;

    public Task WriteAgeAsync(string profile, int? age) => WriteAsync($"fundament.age.{profile}", $"{age}");

    /// <summary>Where the child is in the explanations. It stays on this device, also when a backup is made.</summary>
    public async Task<Places> ReadPlacesAsync(string profile) => Places.Parse(await ReadAsync($"fundament.places.{profile}"));

    public Task WritePlacesAsync(string profile, Places places) => WriteAsync($"fundament.places.{profile}", places.ToString());

    public Task<string?> ReadLastExportAsync() => ReadAsync(LastExportKey);

    public async Task ExportAsync(string fileName, string text, string date)
    {
        await Module.InvokeVoidAsync("download", fileName, text);
        await WriteAsync(LastExportKey, date);
    }

    public ValueTask SpeakAsync<T>(string text, DotNetObjectReference<T> listener) where T : class =>
        Module.InvokeVoidAsync("speak", text, listener);

    /// <summary>Plays a recording. False when it cannot be played, such as when it was never fetched and there is no network.</summary>
    public ValueTask<bool> PlayAsync(Recording recording) =>
        Module.InvokeAsync<bool>("play", recording.File);

    public ValueTask StopSpeakingAsync() => Module.InvokeVoidAsync("stopSpeaking");

    /// <summary>Scrolls no further than it takes to show all of the element.</summary>
    public ValueTask RevealAsync(ElementReference element) =>
        Module.InvokeVoidAsync("reveal", element);

    /// <summary>Begins at the top of a new step, with the way onward ready for Enter.</summary>
    public ValueTask BeginStepAsync() => Module.InvokeVoidAsync("beginStep");

    /// <summary>Shows what an answer still needs: the first empty place, or else the first thing to press.</summary>
    public ValueTask PointAtMissingAsync() => Module.InvokeVoidAsync("pointAtMissing");

    public ValueTask CelebrateAsync() => Module.InvokeVoidAsync("celebrate");

    public ValueTask EnableNamesAsync<T>(DotNetObjectReference<T> listener) where T : class =>
        Module.InvokeVoidAsync("enableNames", listener);

    /// <summary>Lets a mouse drag the tree around. A finger does it already.</summary>
    public ValueTask EnablePanAsync(ElementReference canvas) => Module.InvokeVoidAsync("enablePan", canvas);

    /// <summary>Puts a module in the middle, or shows the whole tree when there is none.</summary>
    public ValueTask ShowInTreeAsync(ElementReference canvas, string? id) => Module.InvokeVoidAsync("showInTree", canvas, id);

    public ValueTask JumpAsync(string id) => Module.InvokeVoidAsync("jump", id);

    private IJSObjectReference Module => module ?? throw new InvalidOperationException("The device is not started");

    private Task<string?> ReadAsync(string key) => Module.InvokeAsync<string?>("readSetting", key).AsTask();

    private Task WriteAsync(string key, string value) => Module.InvokeVoidAsync("writeSetting", key, value).AsTask();
}
