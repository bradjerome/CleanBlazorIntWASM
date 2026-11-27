using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;

namespace CleanBlazor.UI.ViewModels;

/// <summary>ViewModel for the New Todo page.</summary>
public class NewTodoViewModel(ICategoryService categories, ITodoService todos)
    : ViewModelBase, IRestorableState<NewTodoState>
{
    /// <summary>Gets the current serializable snapshot.</summary>
    public NewTodoState? State { get; private set; }

    /// <summary>Gets the categories to choose from.</summary>
    public IReadOnlyList<CategoryDTO> Categories => State?.Categories ?? [];

    /// <summary>Gets the form model the View binds to. Its validation rules live on <see cref="CreateTodoDTO"/>.</summary>
    public CreateTodoDTO Model { get; } = new();

    /// <summary>Uses restored data if present, otherwise fetches it.</summary>
    public async Task InitializeAsync(NewTodoState? restored)
    {
        IsLoading = true;
        ErrorMessage = null;
        Model.Title = string.Empty;
        Model.CategoryId = 0;
        try
        {
            var categoriesTask = restored?.Categories is { } c ? Task.FromResult(c) : categories.GetAllAsync();
            await Task.WhenAll(categoriesTask);
            State = new NewTodoState(categoriesTask.Result);

            if (Model.CategoryId == 0 && State.Categories is { Count: > 0 } list)
            {
                Model.CategoryId = list[0].Id;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>Creates the item from <see cref="Model"/>. Returns true on success so the View can navigate away.</summary>
    public Task<bool> SaveAsync() => RunAsync(() => todos.CreateAsync(Model));
}
