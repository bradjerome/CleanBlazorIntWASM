using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CleanBlazor.Application.Interfaces;
using CleanBlazor.Infrastructure.Data;

namespace CleanBlazor.Infrastructure;

/// <summary>Server-side DI registration for the infrastructure layer.</summary>
public static class DependencyInjection
{
    /// <summary>Registers EF Core (SQLite) and the repositories.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o =>
            o.UseSqlite(config.GetConnectionString("Default") ?? "Data Source=app.db"));
        services.AddScoped<ITodoRepository, TodoRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        return services;
    }

    /// <summary>Creates and seeds the database.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        await DbSeeder.InitializeAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}
