using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc;

namespace CleanBlazor.Web.ErrorHandling;

/// <summary>
/// Handles the result of authorization checks. API callers get a logged 401/403 ProblemDetails response;
/// page requests are sent to the friendly access-denied page.
/// </summary>
public class AuthorizationResultHandler(IProblemDetailsService problemDetails, ILogger<AuthorizationResultHandler> logger)
    : IAuthorizationMiddlewareResultHandler
{
    /// <summary>Lets allowed requests through and turns denied ones into 401, 403 or a redirect.</summary>
    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        if (!authorizeResult.Challenged && !authorizeResult.Forbidden)
        {
            await next(context);
            return;
        }

        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            // The access-denied page logs the denial itself, so it isn't logged twice.
            context.Response.Redirect("/access-denied");
            return;
        }

        var forbidden = authorizeResult.Forbidden;
        var status = forbidden ? StatusCodes.Status403Forbidden : StatusCodes.Status401Unauthorized;
        logger.LogWarning(
            "Authorization failed with {Status} for {User} on {Method} {Path}",
            status,
            context.User.Identity?.Name ?? "anonymous",
            context.Request.Method,
            context.Request.Path);

        context.Response.StatusCode = status;
        await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = forbidden ? "Forbidden" : "Sign in required",
                Detail = forbidden
                    ? "Your account does not have permission to do this."
                    : "You must sign in to do this."
            }
        });
    }
}
