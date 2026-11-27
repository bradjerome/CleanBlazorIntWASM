using CleanBlazor.Application.Exceptions;
using CleanBlazor.Shared;
using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;
using Microsoft.Extensions.Logging;

namespace CleanBlazor.Application.Services;

/// <summary>
/// Mock user directory. Server-side IAuthService.
/// Replace the in-memory list with a real identity provider later; the rest of the app won't need to change.
/// </summary>
public class AuthService(ILogger<AuthService> logger) : IAuthService
{
    private static readonly List<UserDTO> Users =
    [
        new() { Name = "Average Joe", Role = AppRoles.AverageJoe },
        new() { Name = "Admin User", Role = AppRoles.AdminUser }
    ];

    /// <summary>Gets the mock users that can be signed in as.</summary>
    public Task<List<UserDTO>> GetUsersAsync() =>
        Task.FromResult(Users.Select(u => new UserDTO { Name = u.Name, Role = u.Role }).ToList());

    /// <summary>Looks up the named mock user. Throws InvalidRequestException if there is no such user.</summary>
    public Task<UserDTO> LoginAsync(LoginDTO request)
    {
        var user = Users.FirstOrDefault(u => string.Equals(u.Name, request.UserName, StringComparison.Ordinal));
        if (user is null)
        {
            // The attempted name is user input, so keep it to one capped line before logging it.
            var attempted = request.UserName.Length > 100 ? request.UserName[..100] : request.UserName;
            logger.LogWarning("Sign-in failed: unknown user {UserName}", attempted.Replace('\r', ' ').Replace('\n', ' '));
            throw new InvalidRequestException("That user does not exist.");
        }

        return Task.FromResult(new UserDTO { Name = user.Name, Role = user.Role });
    }

    /// <summary>Nothing to do here: the web layer owns the sign-in cookie.</summary>
    public Task LogoutAsync() => Task.CompletedTask;
}
