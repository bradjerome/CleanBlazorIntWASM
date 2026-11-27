using CleanBlazor.Domain.Entities;

namespace CleanBlazor.Application.Interfaces;

/// <summary>Persistence for to-do items. Implemented in Infrastructure.</summary>
public interface ITodoRepository
{
    /// <summary>Gets all items with their category, ordered by category then id.</summary>
    Task<List<TodoItem>> GetAllAsync();

    /// <summary>Gets one item with its category, or null if not found.</summary>
    Task<TodoItem?> GetByIdAsync(int id);

    /// <summary>Saves changes made to an item.</summary>
    Task UpdateAsync(TodoItem item);

    /// <summary>Adds a new item and returns it with its category loaded.</summary>
    Task<TodoItem> AddAsync(TodoItem item);
}
