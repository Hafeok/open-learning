using Microsoft.JSInterop;

namespace Fundament.App.Services;

public enum AppUpdatePhase
{
    Checking,
    UpToDate,
    Fetching,

    /// <summary>The new app is on the device, and takes over when the old one is closed or an adult says so.</summary>
    Ready,

    /// <summary>Not every file could be fetched. Those that were are kept for the next try.</summary>
    Failed,

    Unreachable,

    /// <summary>The browser cannot keep the app, so it always comes from the host.</summary>
    Unavailable,
}

/// <summary>How far this device is with a new version of the app itself. The content has its own way here.</summary>
public sealed class AppUpdate(IJSRuntime js, ILogger<AppUpdate> logger)
{
    private IJSObjectReference? module;

    public AppUpdatePhase Phase { get; private set; }

    /// <summary>The files fetched so far of the new app, and how many it has. 0 until the first is here.</summary>
    public (int Done, int All) Files { get; private set; }

    public event Action? Changed;

    public async Task StartAsync()
    {
        if (module is not null)
        {
            return;
        }

        try
        {
            module = await js.InvokeAsync<IJSObjectReference>("import", "./js/app-update.js");
            await module.InvokeVoidAsync("watch", DotNetObjectReference.Create(this)); // Lives as long as the app.
        }
        catch (JSException e)
        {
            logger.LogWarning(e, "A new version of the app cannot be followed");
            Report(nameof(AppUpdatePhase.Unavailable), 0, 0);
        }
    }

    /// <summary>Looks for a newer app, or tries again.</summary>
    public async Task CheckAsync()
    {
        if (module is not null)
        {
            await module.InvokeVoidAsync("check");
        }
    }

    /// <summary>Opens the new app now. The page is loaded again.</summary>
    public async Task TakeOverAsync() => await module!.InvokeVoidAsync("takeOver");

    [JSInvokable]
    public void Report(string phase, int done, int all)
    {
        Phase = Enum.Parse<AppUpdatePhase>(phase);
        Files = (done, all);
        Changed?.Invoke();
    }
}
