using Microsoft.JSInterop;

namespace Fundament.Design;

/// <summary>What can say a text aloud. The app answers with a recording, or with a voice on the device.</summary>
public interface IVoice
{
    /// <summary>A voice was found after the app opened, so more can be said now.</summary>
    event Action? Found;

    /// <summary>Whether this device can say the text. If not, the button for it is not shown.</summary>
    bool CanSay(string text);

    /// <summary>Says the text. Calls OnWord on the listener with the index of each word, and with -1 at the end, when it is known.</summary>
    Task SayAsync<T>(string text, DotNetObjectReference<T> listener) where T : class;

    Task StopAsync();
}
