using Microsoft.AspNetCore.Mvc;

namespace CleanBlazor.Web.Controllers;

/// <summary>Base for thin controllers that forward every call to a service.</summary>
[ApiController]
public abstract class BaseProxyController<TService>(TService service) : ControllerBase
{
    /// <summary>The service calls are forwarded to.</summary>
    protected readonly TService _service = service;
}
