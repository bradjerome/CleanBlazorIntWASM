using Microsoft.EntityFrameworkCore;
using CleanBlazor.Domain.Entities;

namespace CleanBlazor.Infrastructure.Data;

/// <summary>Creates the database and inserts sample data when it is empty.</summary>
public static class DbSeeder
{
    /// <summary>Ensures the database exists and seeds it once.</summary>
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Categories.AnyAsync())
        {
            return;
        }

        db.Categories.AddRange(
            new TodoCategory
            {
                Name = "Home",
                Items =
                [
                    new() { Title = "Buy groceries" },
                    new() { Title = "Fix leaky faucet", IsCompleted = true },
                ]
            },
            new TodoCategory
            {
                Name = "Work",
                Items =
                [
                    new() { Title = "Write project proposal" },
                    new() { Title = "Review pull requests" },
                    new() { Title = "Book team offsite", IsCompleted = true },
                ]
            },
            new TodoCategory
            {
                Name = "Learning",
                Items = [new() { Title = "Finish the Blazor template" }]
            });

        await db.SaveChangesAsync();
    }
}
