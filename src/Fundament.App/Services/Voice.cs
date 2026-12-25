using Fundament.Design;
using Fundament.Domain.Content;
using Microsoft.JSInterop;

namespace Fundament.App.Services;

/// <summary>Says a text with its recording. Without one, a Danish voice on the device says it, if there is one.</summary>
public sealed class Voice(AppState state, Device device) : IVoice
{
    public event Action? Found
    {
        add => device.VoiceFound += value;
        remove => device.VoiceFound -= value;
    }

    public bool CanSay(string text) => state.RecordingOf(text) is not null || HasVoiceFor(text);

    public async Task SayAsync<T>(string text, DotNetObjectReference<T> listener) where T : class
    {
        if ((state.RecordingOf(text) is { } recording && await device.PlayAsync(recording)) || !HasVoiceFor(text))
        {
            return;
        }

        await device.SpeakAsync(MarkedText.Plain(text), listener);
    }

    public Task StopAsync() => device.StopSpeakingAsync().AsTask();

    // A voice on the device would say the name of the letter, and that is not its sound.
    private bool HasVoiceFor(string text) => device.Voice is not null && !Speech.IsSound(text);
}
