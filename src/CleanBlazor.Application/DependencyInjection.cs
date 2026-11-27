using Microsoft.Extensions.DependencyInjection;
using CleanBlazor.Application.Services;
using CleanBlazor.Shared.Interfaces;

namespace CleanBlazor.Application;

/// <summary>Server-side DI registration for the application layer.</summary>
public static class DependencyInjection
{
    /// <summary>Registers the use-case services.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITodoService, TodoService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IClientLogService, ClientLogService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
