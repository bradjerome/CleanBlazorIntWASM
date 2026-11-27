namespace CleanBlazor.Shared.DTOs;

/// <summary>A log entry sent from the browser to be written to the server log.</summary>
public class ClientLogDTO
{
    /// <summary>Gets or sets the log level name, for example "Warning" or "Error".</summary>
    public string Level { get; set; } = "Error";

    /// <summary>Gets or sets the logger category (usually the class name).</summary>
    public string? Category { get; set; }

    /// <summary>Gets or sets the formatted message.</summary>
    public string? Message { get; set; }

    /// <summary>Gets or sets the exception text, if any.</summary>
    public string? Exception { get; set; }

    /// <summary>Gets or sets the page URL where it happened.</summary>
    public string? Url { get; set; }
}
