using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

namespace CleanBlazor.Web.Client.Logging;

/// <summary>Sends browser warnings and errors to the server so they end up in the server log file.</summary>
public sealed class ServerLoggerProvider(IServiceProvider services) : ILoggerProvider
{
    /// <summary>Creates a logger for one category.</summary>
    public ILogger CreateLogger(string categoryName) => new ServerLogger(categoryName, services);

    /// <summary>Nothing to release.</summary>
    public void Dispose()
    {
    }

    private sealed class ServerLogger(string category, IServiceProvider services) : ILogger
    {
        [ThreadStatic]
        private static bool _sending;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            // Skip the HTTP client's own logs and anything logged while sending, so a failed send can't loop forever.
            if (!IsEnabled(logLevel) || _sending || category.StartsWith("System.Net.Http", StringComparison.Ordinal))
            {
                return;
            }

            var entry = new ClientLogDTO
            {
                Level = logLevel.ToString(),
                Category = category,
                Message = formatter(state, exception),
                Exception = exception?.ToString(),
                Url = services.GetService(typeof(NavigationManager)) is NavigationManager nav ? nav.Uri : null
            };

            _ = SendAsync(entry);
        }

        private async Task SendAsync(ClientLogDTO entry)
        {
            _sending = true;
            try
            {
                var client = (IClientLogService)services.GetService(typeof(IClientLogService))!;
                await client.WriteAsync(entry);
            }
            catch
            {
                // Logging must never throw; if the server is unreachable the entry is dropped.
            }
            finally
            {
                _sending = false;
            }
        }
    }
}
