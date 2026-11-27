using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Routes;
using Refit;

namespace CleanBlazor.Shared.Interfaces;

/// <summary>
/// Dual interface: a C# contract (server implements it directly)
/// and an HTTP contract (Refit generates the browser implementation).
/// </summary>
public interface ITodoService
{
    /// <summary>Gets all to-do items.</summary>
    [Get(ApiRoutes.Todos.GetAll)]
    Task<List<TodoItemDTO>> GetAllAsync();

    /// <summary>Flips an item's completion flag and returns the updated item.</summary>
    [Post(ApiRoutes.Todos.Toggle)]
    Task<TodoItemDTO> ToggleAsync(int id);

    /// <summary>Creates a new to-do item and returns it.</summary>
    [Post(ApiRoutes.Todos.Create)]
    Task<TodoItemDTO> CreateAsync([Body] CreateTodoDTO request);
}
