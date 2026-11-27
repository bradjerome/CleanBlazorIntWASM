using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;

namespace CleanBlazor.UI.ViewModels;

/// <summary>ViewModel for the Todos page.</summary>
public class TodosViewModel(ITodoService todos) : ViewModelBase, IRestorableState<TodosState>
{
    /// <summary>Gets the current serializable snapshot.</summary>
    public TodosState? State { get; private set; }

    /// <summary>Gets the loaded items.</summary>
    public IReadOnlyList<TodoItemDTO> Items => State?.Items ?? [];

    /// <summary>Gets the number of completed items.</summary>
    public int CompletedCount => Items.Count(i => i.IsCompleted);

    /// <summary>Uses restored data if present, otherwise fetches it. Data already shown stays visible while it refreshes.</summary>
    public async Task InitializeAsync(TodosState? restored)
    {
        IsLoading = State is null;
        try
        {
            var itemsTask = restored?.Items is { } items ? Task.FromResult(items) : todos.GetAllAsync();
            await Task.WhenAll(itemsTask);
            State = new TodosState(itemsTask.Result);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>Toggles an item and updates local state with the result.</summary>
    public Task<bool> ToggleAsync(int id) => RunAsync(async () =>
    {
        var updated = await todos.ToggleAsync(id);
        State = new TodosState(Items.Select(i => i.Id == id ? updated : i).ToList());
        NotifyStateChanged();
    });
}
