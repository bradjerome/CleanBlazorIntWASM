using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Routes;
using Refit;

namespace CleanBlazor.Shared.Interfaces;

/// <summary>Dual interface for categories: C# contract plus HTTP contract.</summary>
public interface ICategoryService
{
    /// <summary>Gets all categories.</summary>
    [Get(ApiRoutes.Categories.GetAll)]
    Task<List<CategoryDTO>> GetAllAsync();
}
