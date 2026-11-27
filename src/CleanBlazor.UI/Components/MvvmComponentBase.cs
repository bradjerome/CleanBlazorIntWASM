using Microsoft.AspNetCore.Components;
using CleanBlazor.UI.ViewModels;

namespace CleanBlazor.UI.Components;

/// <summary>Base View: injects the ViewModel and re-renders when it changes.</summary>
public abstract class MvvmComponentBase<TViewModel> : ComponentBase, IDisposable
    where TViewModel : ViewModelBase
{
    /// <summary>Gets the injected ViewModel.</summary>
    [Inject] protected TViewModel ViewModel { get; set; } = default!;

    /// <summary>Subscribes to ViewModel changes so the page re-renders.</summary>
    protected override void OnInitialized() => ViewModel.OnStateChanged += HandleStateChanged;

    private void HandleStateChanged() => _ = InvokeAsync(StateHasChanged);

    /// <summary>Unsubscribes from ViewModel changes.</summary>
    public void Dispose()
    {
        ViewModel.OnStateChanged -= HandleStateChanged;
        GC.SuppressFinalize(this);
    }
}
