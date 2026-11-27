namespace CleanBlazor.UI.ViewModels;

/// <summary>A ViewModel whose data can survive the prerender-to-interactive handoff.</summary>
public interface IRestorableState<TState> where TState : class
{
    /// <summary>Gets the current serializable snapshot.</summary>
    TState? State { get; }

    /// <summary>Uses <paramref name="restored"/> data if present, otherwise fetches it.</summary>
    Task InitializeAsync(TState? restored);
}
