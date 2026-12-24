using Fundament.App.Services;
using Microsoft.AspNetCore.Components;

namespace Fundament.App.Components;

/// <summary>A page that needs a chosen profile. After a reload there is none, so it goes to the front page.</summary>
public abstract class ProfilePage : ComponentBase
{
    [Inject] protected AppState State { get; set; } = null!;

    [Inject] protected NavigationManager Navigation { get; set; } = null!;

    protected bool HasProfile => State.Profile is not null;

    protected override void OnInitialized()
    {
        if (!HasProfile)
        {
            Navigation.NavigateTo("");
        }
    }
}
