using Microsoft.AspNetCore.Components;
using CleanBlazor.UI.ViewModels;

namespace CleanBlazor.UI.Components;

/// <summary>Base View that also hands prerendered state to the interactive render, avoiding a second API call.</summary>
public abstract class MvvmComponentBase<TViewModel, TState> : MvvmComponentBase<TViewModel>
    where TViewModel : ViewModelBase, IRestorableState<TState>
    where TState : class
{
    /// <summary>Gets or sets state serialized into the prerendered HTML and restored on the client.</summary>
    [PersistentState] public TState? PersistedState { get; set; }

    /// <summary>Restores or fetches ViewModel data, then saves it for the prerender handoff. Sealed; override OnViewModelInitializedAsync instead.</summary>
    protected sealed override async Task OnInitializedAsync()
    {
        await ViewModel.InitializeAsync(PersistedState);
        PersistedState = ViewModel.State;
        await OnViewModelInitializedAsync();
    }

    /// <summary>Runs after the ViewModel has its data.</summary>
    protected virtual Task OnViewModelInitializedAsync() => Task.CompletedTask;
}
