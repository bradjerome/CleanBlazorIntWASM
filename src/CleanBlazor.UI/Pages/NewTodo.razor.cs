using CleanBlazor.UI.Components;
using CleanBlazor.UI.ViewModels;
using Microsoft.AspNetCore.Components;

namespace CleanBlazor.UI.Pages;

/// <summary>Code-behind for the New Todo page.</summary>
public partial class NewTodo : MvvmComponentBase<NewTodoViewModel, NewTodoState>
{
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private async Task SaveAsync()
    {
        if (await ViewModel.SaveAsync())
        {
            Navigation.NavigateTo("todos");
        }
    }
}
