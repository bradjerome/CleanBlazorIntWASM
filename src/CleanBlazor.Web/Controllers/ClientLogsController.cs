using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using CleanBlazor.Shared.DTOs;
using CleanBlazor.Shared.Interfaces;
using CleanBlazor.Shared.Routes;

namespace CleanBlazor.Web.Controllers;

/// <summary>HTTP endpoint that receives browser log entries from the Refit client.</summary>
[Route(ApiRoutes.ClientLogs.Base)]
public class ClientLogsController(IClientLogService service)
    : BaseProxyController<IClientLogService>(service), IClientLogService
{
    /// <summary>Writes a browser log entry to the server log.</summary>
    [HttpPost(ApiRoutes.ClientLogs.Write)]
    [EnableRateLimiting("client-logs")]
    public Task WriteAsync([FromBody] ClientLogDTO entry) => _service.WriteAsync(entry);
}
