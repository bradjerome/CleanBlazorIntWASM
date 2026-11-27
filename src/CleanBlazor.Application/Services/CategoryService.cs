using CleanBlazor.Application.Interfaces;
using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;

namespace CleanBlazor.Application.Services;

/// <summary>Use cases for categories. Server-side ICategoryService.</summary>
public class CategoryService(ICategoryRepository repository) : ICategoryService
{
    /// <summary>Gets all categories.</summary>
    public async Task<List<CategoryDTO>> GetAllAsync() =>
        (await repository.GetAllAsync())
            .Select(c => new CategoryDTO { Id = c.Id, Name = c.Name })
            .ToList();
}
