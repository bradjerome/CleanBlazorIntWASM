using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;
using CleanBlazor.Shared.Routes;

namespace CleanBlazor.Web.Controllers;

/// <summary>HTTP endpoint for categories, used by the browser's Refit client. Requires sign-in.</summary>
[Authorize]
[Route(ApiRoutes.Categories.Base)]
public class CategoriesController(ICategoryService service)
    : BaseProxyController<ICategoryService>(service), ICategoryService
{
    /// <summary>Gets all categories.</summary>
    [HttpGet(ApiRoutes.Categories.GetAll)]
    public Task<List<CategoryDTO>> GetAllAsync() => _service.GetAllAsync();
}
