using CleanBlazor.UI.Components;
using CleanBlazor.UI.ViewModels;
using Microsoft.AspNetCore.Components;

namespace CleanBlazor.UI.Layout;

/// <summary>Code-behind for the user selector.</summary>
public partial class UserSwitcher : MvvmComponentBase<UserSwitcherViewModel, UserSwitcherState>
{
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private async Task SwitchAsync(ChangeEventArgs e)
    {
        if (await ViewModel.SwitchAsync(e.Value?.ToString() ?? string.Empty))
        {
            // A full reload makes the server and the browser both pick up the new sign-in cookie.
            Navigation.NavigateTo(Navigation.Uri, forceLoad: true);
        }
    }
}
