using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CleanBlazor.UI.Layout;

/// <summary>Code-behind for the main layout.</summary>
public partial class MainLayout : LayoutComponentBase
{
    private ErrorBoundary? _errorBoundary;

    /// <summary>Clears a caught error when the user navigates to another page.</summary>
    protected override void OnParametersSet() => _errorBoundary?.Recover();
}
