using CleanBlazor.Shared.DTOs;

namespace CleanBlazor.UI.ViewModels;

/// <summary>Persistable snapshot of <see cref="NewTodoViewModel"/> data. One member per API.</summary>
public sealed record NewTodoState(List<CategoryDTO>? Categories);
