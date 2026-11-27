using Microsoft.Extensions.DependencyInjection;
using CleanBlazor.UI.ViewModels;

namespace CleanBlazor.UI;

/// <summary>DI registration shared by the server and client hosts.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Registers ViewModels (scoped, never singleton).</summary>
    public static IServiceCollection AddViewModels(this IServiceCollection services)
    {
        services.AddScoped<TodosViewModel>();
        services.AddScoped<NewTodoViewModel>();
        services.AddScoped<UserSwitcherViewModel>();
        return services;
    }
}
