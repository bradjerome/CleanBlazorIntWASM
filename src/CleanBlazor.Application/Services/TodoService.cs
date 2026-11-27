using CleanBlazor.Application.Exceptions;
using CleanBlazor.Application.Interfaces;
using CleanBlazor.Domain.Entities;
using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;

namespace CleanBlazor.Application.Services;

/// <summary>Use cases for to-do items. Server-side ITodoService.</summary>
public class TodoService(ITodoRepository repository, ICategoryRepository categories) : ITodoService
{
    /// <summary>Gets all to-do items.</summary>
    public async Task<List<TodoItemDTO>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(ToDto).ToList();

    /// <summary>Flips an item's completion flag and returns the updated item.</summary>
    public async Task<TodoItemDTO> ToggleAsync(int id)
    {
        var item = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Todo item {id} not found.");

        item.IsCompleted = !item.IsCompleted;
        await repository.UpdateAsync(item);
        return ToDto(item);
    }

    /// <summary>Creates a new to-do item and returns it.</summary>
    public async Task<TodoItemDTO> CreateAsync(CreateTodoDTO request)
    {
        var title = request.Title?.Trim();
        if (string.IsNullOrEmpty(title) || title.Length > 200)
        {
            throw new InvalidRequestException("Title is required and must be 200 characters or fewer.");
        }

        if (!await categories.ExistsAsync(request.CategoryId))
        {
            throw new InvalidRequestException("Category does not exist.");
        }

        var item = await repository.AddAsync(new TodoItem { Title = title, CategoryId = request.CategoryId });
        return ToDto(item);
    }

    private static TodoItemDTO ToDto(TodoItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        IsCompleted = t.IsCompleted,
        CategoryName = t.Category?.Name ?? string.Empty
    };
}
