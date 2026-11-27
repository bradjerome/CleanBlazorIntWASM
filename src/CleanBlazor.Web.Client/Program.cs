using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using CleanBlazor.Shared;
using CleanBlazor.Shared.Interfaces;
using CleanBlazor.UI;
using CleanBlazor.Web.Client.Logging;
using Refit;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Hides the per-request "info:" lines that HttpClient logs to the browser console.
builder.Logging.SetMinimumLevel(LogLevel.Warning);

// Browser side: the interface is implemented by a Refit HTTP client.
builder.Services.AddRefitGeneratedClient<ITodoService>(AppJsonContext.Default)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));
builder.Services.AddRefitGeneratedClient<ICategoryService>(AppJsonContext.Default)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));
builder.Services.AddRefitGeneratedClient<IClientLogService>(AppJsonContext.Default)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));
builder.Services.AddRefitGeneratedClient<IAuthService>(AppJsonContext.Default)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));

// Reads the signed-in user the server handed over after prerendering.
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();
builder.Services.AddSingleton<ILoggerProvider, ServerLoggerProvider>();
builder.Services.AddViewModels();

await builder.Build().RunAsync();



