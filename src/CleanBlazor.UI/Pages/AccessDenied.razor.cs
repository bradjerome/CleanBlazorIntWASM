using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;

namespace CleanBlazor.UI.Pages;

/// <summary>Code-behind for the access-denied page.</summary>
public partial class AccessDenied
{
    [CascadingParameter]
    private Task<AuthenticationState>? AuthState { get; set; }

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private ILogger<AccessDenied> Logger { get; set; } = default!;

    /// <summary>Logs the denial once, after the first interactive render.</summary>
    // Runs only in the browser, so each denial is logged once (browser logs are forwarded to the server log).
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        var user = AuthState is null ? null : (await AuthState).User;
        Logger.LogWarning(
            "Access denied for {User} at {Url}",
            user?.Identity?.IsAuthenticated == true ? user.Identity.Name : "anonymous",
            Navigation.Uri);
    }
}
