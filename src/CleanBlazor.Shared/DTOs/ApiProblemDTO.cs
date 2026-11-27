namespace CleanBlazor.Shared.DTOs;

/// <summary>The error body (RFC 7807 ProblemDetails) returned by the API on failures.</summary>
public class ApiProblemDTO
{
    /// <summary>Gets or sets the short error title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the error detail safe to show the user.</summary>
    public string? Detail { get; set; }

    /// <summary>Gets or sets the HTTP status code.</summary>
    public int? Status { get; set; }
}
