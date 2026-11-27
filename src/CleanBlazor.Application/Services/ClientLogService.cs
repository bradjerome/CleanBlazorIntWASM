using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;
using Microsoft.Extensions.Logging;

namespace CleanBlazor.Application.Services;

/// <summary>Writes browser log entries into the server log. Server-side IClientLogService.</summary>
public class ClientLogService(ILogger<ClientLogService> logger) : IClientLogService
{
    private const int MaxLength = 2000;

    /// <summary>Writes a browser log entry to the server log.</summary>
    public Task WriteAsync(ClientLogDTO entry)
    {
        // Browser input is untrusted: only warnings and errors are accepted, and text is cleaned and capped.
        var level = Enum.TryParse<LogLevel>(entry.Level, true, out var parsed) && parsed >= LogLevel.Warning
            ? parsed
            : LogLevel.Warning;

        logger.Log(
            level,
            "[Browser] {Category} at {Url}: {Message} {Exception}",
            Clean(entry.Category),
            Clean(entry.Url),
            Clean(entry.Message),
            Cap(entry.Exception));

        return Task.CompletedTask;
    }

    private static string Clean(string? value) =>
        Cap(value).Replace('\r', ' ').Replace('\n', ' ');

    private static string Cap(string? value) =>
        value is null ? string.Empty : value.Length <= MaxLength ? value : value[..MaxLength];
}
