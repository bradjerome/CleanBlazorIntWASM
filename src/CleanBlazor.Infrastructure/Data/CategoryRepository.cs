using Microsoft.EntityFrameworkCore;
using CleanBlazor.Application.Interfaces;
using CleanBlazor.Domain.Entities;

namespace CleanBlazor.Infrastructure.Data;

/// <summary>EF Core implementation of <see cref="ICategoryRepository"/>.</summary>
public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    /// <summary>Gets all categories ordered by name.</summary>
    public Task<List<TodoCategory>> GetAllAsync() =>
        db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    /// <summary>Returns whether a category with the id exists.</summary>
    public Task<bool> ExistsAsync(int id) => db.Categories.AnyAsync(c => c.Id == id);
}
