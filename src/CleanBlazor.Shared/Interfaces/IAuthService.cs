using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Routes;
using Refit;

namespace CleanBlazor.Shared.Interfaces;

/// <summary>Dual interface for the mock sign-in: C# contract plus HTTP contract.</summary>
public interface IAuthService
{
    /// <summary>Gets the mock users that can be signed in as.</summary>
    [Get(ApiRoutes.Auth.Users)]
    Task<List<UserDTO>> GetUsersAsync();

    /// <summary>Signs in as the named mock user and returns that user.</summary>
    [Post(ApiRoutes.Auth.Login)]
    Task<UserDTO> LoginAsync([Body] LoginDTO request);

    /// <summary>Signs the current user out.</summary>
    [Post(ApiRoutes.Auth.Logout)]
    Task LogoutAsync();
}
