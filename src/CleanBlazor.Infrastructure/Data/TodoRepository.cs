using Microsoft.EntityFrameworkCore;
using CleanBlazor.Application.Interfaces;
using CleanBlazor.Domain.Entities;

namespace CleanBlazor.Infrastructure.Data;

/// <summary>EF Core implementation of ITodoRepository.</summary>
public class TodoRepository(AppDbContext db) : ITodoRepository
{
    /// <summary>Gets all items with their category, ordered by category then id.</summary>
    public Task<List<TodoItem>> GetAllAsync() =>
        db.TodoItems
            .AsNoTracking()
            .Include(t => t.Category)
            .OrderBy(t => t.Category!.Name).ThenBy(t => t.Id)
            .ToListAsync();

    /// <summary>Gets one item with its category, or null if not found.</summary>
    public Task<TodoItem?> GetByIdAsync(int id) =>
        db.TodoItems.Include(t => t.Category).SingleOrDefaultAsync(t => t.Id == id);

    /// <summary>Adds a new item and returns it with its category loaded.</summary>
    public async Task<TodoItem> AddAsync(TodoItem item)
    {
        db.TodoItems.Add(item);
        await db.SaveChangesAsync();
        await db.Entry(item).Reference(t => t.Category).LoadAsync();
        return item;
    }

    /// <summary>Saves changes made to an item.</summary>
    public async Task UpdateAsync(TodoItem item)
    {
        db.TodoItems.Update(item);
        await db.SaveChangesAsync();
    }
}
