using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Routes;
using Refit;

namespace CleanBlazor.Shared.Interfaces;

/// <summary>Dual interface for browser logging: C# contract plus HTTP contract.</summary>
public interface IClientLogService
{
    /// <summary>Writes a browser log entry to the server log.</summary>
    [Post(ApiRoutes.ClientLogs.Write)]
    Task WriteAsync([Body] ClientLogDTO entry);
}
