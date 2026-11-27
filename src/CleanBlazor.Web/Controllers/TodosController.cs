using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CleanBlazor.Shared;
using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;
using CleanBlazor.Shared.Routes;

namespace CleanBlazor.Web.Controllers;

/// <summary>HTTP endpoint used by the browser's Refit client. Requires sign-in.</summary>
[Authorize]
[Route(ApiRoutes.Todos.Base)]
public class TodosController(ITodoService service)
    : BaseProxyController<ITodoService>(service), ITodoService
{
    /// <summary>Gets all to-do items.</summary>
    [HttpGet(ApiRoutes.Todos.GetAll)]
    public Task<List<TodoItemDTO>> GetAllAsync() => _service.GetAllAsync();

    /// <summary>Flips an item's completion flag and returns the updated item.</summary>
    [HttpPost(ApiRoutes.Todos.Toggle)]
    public Task<TodoItemDTO> ToggleAsync(int id) => _service.ToggleAsync(id);

    /// <summary>Creates a new to-do item and returns it. Only admins may do this.</summary>
    [Authorize(Roles = AppRoles.AdminUser)]
    [HttpPost(ApiRoutes.Todos.Create)]
    public Task<TodoItemDTO> CreateAsync([FromBody] CreateTodoDTO request) => _service.CreateAsync(request);
}
