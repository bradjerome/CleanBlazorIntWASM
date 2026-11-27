using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;

namespace CleanBlazor.UI.ViewModels;

/// <summary>ViewModel for the mock user selector at the top of the side nav.</summary>
public class UserSwitcherViewModel(IAuthService auth, AuthenticationStateProvider authState)
    : ViewModelBase, IRestorableState<UserSwitcherState>
{
    /// <summary>Gets the current serializable snapshot.</summary>
    public UserSwitcherState? State { get; private set; }

    /// <summary>Gets the mock users to choose from.</summary>
    public IReadOnlyList<UserDTO> Users => State?.Users ?? [];

    /// <summary>Gets the name of the signed-in user, or an empty string when signed out.</summary>
    public string SelectedUserName { get; private set; } = string.Empty;

    /// <summary>Uses restored data if present, otherwise fetches it, then reads who is signed in.</summary>
    public async Task InitializeAsync(UserSwitcherState? restored)
    {
        IsLoading = true;
        try
        {
            var usersTask = restored?.Users is { } users ? Task.FromResult(users) : auth.GetUsersAsync();
            await Task.WhenAll(usersTask);
            State = new UserSwitcherState(usersTask.Result);

            var user = (await authState.GetAuthenticationStateAsync()).User;
            SelectedUserName = user.Identity?.IsAuthenticated == true ? user.Identity.Name ?? string.Empty : string.Empty;
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>Signs in as the named user, or signs out when the name is empty. Returns true on success so the View can reload.</summary>
    public Task<bool> SwitchAsync(string userName) => RunAsync(async () =>
    {
        if (string.IsNullOrEmpty(userName))
        {
            await auth.LogoutAsync();
        }
        else
        {
            await auth.LoginAsync(new LoginDTO { UserName = userName });
        }

        SelectedUserName = userName;
    });
}
