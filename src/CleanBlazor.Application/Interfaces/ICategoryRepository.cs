using CleanBlazor.Domain.Entities;

namespace CleanBlazor.Application.Interfaces;

/// <summary>Persistence port for categories. Implemented in Infrastructure.</summary>
public interface ICategoryRepository
{
    /// <summary>Gets all categories ordered by name.</summary>
    Task<List<TodoCategory>> GetAllAsync();

    /// <summary>Returns whether a category with the id exists.</summary>
    Task<bool> ExistsAsync(int id);
}
