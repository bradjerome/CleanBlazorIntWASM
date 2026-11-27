using CleanBlazor.Shared.DTOs;

namespace CleanBlazor.UI.ViewModels;

/// <summary>Persistable snapshot of <see cref="TodosViewModel"/> data. One member per API.</summary>
public sealed record TodosState(List<TodoItemDTO>? Items);
