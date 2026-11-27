using System.Diagnostics;
using Microsoft.AspNetCore.Components;

namespace CleanBlazor.Web.Components.Pages;

/// <summary>Code-behind for the Error page.</summary>
public partial class Error : ComponentBase
{
    [CascadingParameter]
    private HttpContext? HttpContext { get; set; }

    private string? RequestId { get; set; }
    private bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    /// <summary>Reads the request id to show on the error page.</summary>
    protected override void OnInitialized() =>
        RequestId = Activity.Current?.Id ?? HttpContext?.TraceIdentifier;
}
