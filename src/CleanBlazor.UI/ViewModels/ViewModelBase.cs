using CleanBlazor.Shared.DTOs;
using Refit;

namespace CleanBlazor.UI.ViewModels;

/// <summary>Base class for ViewModels: change notification, a loading flag and shared error handling.</summary>
public abstract class ViewModelBase
{
    private bool _isLoading;
    private string? _errorMessage;

    /// <summary>Raised when the View should re-render.</summary>
    public event Action? OnStateChanged;

    /// <summary>Gets or sets whether data is loading.</summary>
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    /// <summary>Gets the last error to show the user, if any.</summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        protected set => SetProperty(ref _errorMessage, value);
    }

    /// <summary>Runs an action, turning API and network failures into <see cref="ErrorMessage"/>. Returns true on success.</summary>
    protected async Task<bool> RunAsync(Func<Task> action)
    {
        ErrorMessage = null;
        try
        {
            await action();
            return true;
        }
        catch (ApiException ex)
        {
            var problem = await ex.GetContentAsAsync<ApiProblemDTO>();
            ErrorMessage = problem?.Detail ?? problem?.Title ?? "The server reported an error.";
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not reach the server. Check your connection.";
        }

        return false;
    }

    /// <summary>Raises <see cref="OnStateChanged"/>.</summary>
    protected void NotifyStateChanged() => OnStateChanged?.Invoke();

    /// <summary>Sets a field and notifies only if the value changed.</summary>
    protected void SetProperty<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        NotifyStateChanged();
    }
}
