using System.Security.Claims;
using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;
using CleanBlazor.Shared.Routes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace CleanBlazor.Web.Controllers;

/// <summary>HTTP endpoint for the mock sign-in. It owns the sign-in cookie; the service only knows the users.</summary>
[Route(ApiRoutes.Auth.Base)]
public class AuthController(IAuthService service, ILogger<AuthController> logger)
    : BaseProxyController<IAuthService>(service), IAuthService
{
    /// <summary>Gets the mock users that can be signed in as.</summary>
    [HttpGet(ApiRoutes.Auth.Users)]
    public Task<List<UserDTO>> GetUsersAsync() => _service.GetUsersAsync();

    /// <summary>Signs in as the named mock user by issuing the auth cookie.</summary>
    [HttpPost(ApiRoutes.Auth.Login)]
    public async Task<UserDTO> LoginAsync([FromBody] LoginDTO request)
    {
        var user = await _service.LoginAsync(request);

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, user.Name), new Claim(ClaimTypes.Role, user.Role)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        logger.LogInformation("{User} signed in with role {Role}", user.Name, user.Role);
        return user;
    }

    /// <summary>Signs the current user out by removing the auth cookie.</summary>
    [HttpPost(ApiRoutes.Auth.Logout)]
    public async Task LogoutAsync()
    {
        var name = User.Identity?.Name;
        await _service.LogoutAsync();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        logger.LogInformation("{User} signed out", name ?? "(nobody)");
    }
}
