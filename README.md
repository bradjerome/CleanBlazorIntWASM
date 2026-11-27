# CleanBlazor

A proof-of-concept and template: a small Todo app built as a **Clean Architecture** Blazor Web App on **.NET 10**, using **Interactive WebAssembly with prerendering**, **lightweight MVVM**, the **Dual Interface** pattern, **EF Core with SQLite**, and a mock cookie sign-in with role-based authorization.

## Quick start

Requires Visual Studio with the *ASP.NET and web development* workload and the .NET 10 SDK.

1. Open `CleanBlazor.slnx`.
2. Set **`CleanBlazor.Web`** as the startup project.
3. Press **F5** (`https://localhost:7077`).

The SQLite database (`app.db`, in the `CleanBlazor.Web` folder) is created and seeded on first run. Delete `app.db*` to reset it.

Use the **Signed in as** selector at the top of the side nav:

| Signed in as | Can do |
|---|---|
| Nobody | See the Home page only |
| Average Joe | View and toggle todos |
| Admin User | Also create todos |

## Architecture

Dependencies point **inward**; inner projects know nothing about outer ones.

| Project | References | Responsibility |
|---|---|---|
| **Domain** | none | Entities (`TodoItem`, `TodoCategory`). |
| **Shared** | none | Contracts loaded by both server and browser: service interfaces, DTOs, `ApiRoutes`, `AppRoles`, `AppJsonContext`. Never put server-only code here. |
| **Application** | Domain, Shared | Business logic. Implements the Shared service interfaces and defines repository interfaces. |
| **Infrastructure** | Application, Domain | EF Core `AppDbContext`, repositories, `DbSeeder`. |
| **UI** | Shared | Razor class library with all pages, layouts, ViewModels and base components. Runs on server and browser. |
| **Web.Client** | UI | Browser composition root: registers Refit clients, logging, router. |
| **Web** | Application, Infrastructure, UI, Web.Client | Server composition root: registers real services, controllers, auth, error handling, logging. |

There are two composition roots because the app runs in two places, each with its own DI container. Both register the same ViewModels but different implementations of the same service interfaces.

## Render model

Pages use `InteractiveWebAssembly` with prerendering. On a full page load the server renders the HTML (calling services in-process), then WebAssembly starts and initializes the component again (calling services over HTTP). Two patterns handle this: **Dual Interface** (how services work in both places) and **MVVM with persistent state** (how data is not fetched twice).

## Dual Interface pattern

A service is written once as a shared interface in **Shared**. The interface does two jobs:

1. A C# contract for every implementation.
2. An HTTP contract: Refit attributes (`[Get]`, `[Post]`) using `ApiRoutes` constants.

Each host registers a different implementation, and consumers (ViewModels) cannot tell which they got:

| Where | `ITodoService` is | Registered in |
|---|---|---|
| Server (prerender) | `TodoService`, called directly, no HTTP | Application `DependencyInjection.cs` |
| Browser | Refit-generated HTTP client calling `/api/Todos/...` | Web.Client `Program.cs` |

The HTTP endpoint is `TodosController`, which inherits `BaseProxyController<ITodoService>` **and implements `ITodoService`**. The interface implementation is a compile-time safety net: add an interface method without an endpoint and the build fails, instead of the browser getting a 404.

Rules:
- Interfaces, DTOs and routes live in Shared. Names: `I{Name}Service`, `{Name}Service`, `{Name}Controller`.
- Every method returns `Task` and ends in `Async`.
- Use `ApiRoutes` constants on both the interface and the controller. Routes start with `/`.
- Controllers only forward calls. Logic belongs in the service, because the prerender path never goes through the controller.
- Register the real implementation on the server **and** the Refit client in the browser.
- Add each new DTO to `AppJsonContext` (`[JsonSerializable]`).
- Controller `[Authorize]` protects only the HTTP path. Protect pages with `[Authorize]` too, since prerender calls services directly.

[Refit](https://github.com/reactiveui/refit) generates the HTTP client from the attributed interface, so no hand-written `HttpClient` code is needed.

## Lightweight MVVM pattern

| Layer | Example |
|---|---|
| **Model** | `TodoItemDTO`, `ITodoService` |
| **ViewModel** | `TodosViewModel`: plain C#, holds state, loads data |
| **View** | `Todos.razor`: markup that binds to the ViewModel |

Rule of thumb: if code would still make sense without a browser, it belongs in the ViewModel.

Building blocks (in `CleanBlazor.UI`):
- **`ViewModelBase`**: change notification (`OnStateChanged`, `SetProperty`), `IsLoading`, `ErrorMessage`, and `RunAsync` (turns API/network failures into a friendly message).
- **`IRestorableState<TState>`**: `State` plus `InitializeAsync(TState? restored)`.
- **`TodosState`**: one serializable record per page, one nullable member per API.
- **`MvvmComponentBase<TViewModel>`**: injects the ViewModel and re-renders on change. Use for pages with nothing to persist.
- **`MvvmComponentBase<TViewModel, TState>`**: also persists state across prerender. It seals `OnInitializedAsync`; override `OnViewModelInitializedAsync` instead.

### Avoiding the double fetch

With prerendering, a page initializes twice. The base component uses `[PersistentState]` (.NET 10) to serialize the ViewModel's state into the prerendered HTML and restore it in the browser. The ViewModel restores or fetches each member, in parallel:

```csharp
public async Task InitializeAsync(TodosState? restored)
{
    IsLoading = State is null;
    try
    {
        var itemsTask = restored?.Items is { } items ? Task.FromResult(items) : todos.GetAllAsync();
        await Task.WhenAll(itemsTask);
        State = new TodosState(itemsTask.Result);
    }
    finally
    {
        IsLoading = false;
    }
}
```

On a full page load there is no second fetch. On in-app navigation there is no prerender, so the ViewModel fetches over HTTP and keeps any earlier data visible while it refreshes.

Rules:
- Views are markup; logic goes in the ViewModel. Code-behind (`.razor.cs`) is for view-only concerns such as navigation.
- Never inject services into a View; inject them into the ViewModel.
- ViewModels avoid Blazor component types. `UserSwitcherViewModel` is a documented exception (it reads `AuthenticationStateProvider`).
- `State` has a private setter, and state records and DTOs must be JSON-serializable. **Never persist secrets**: persisted state is embedded in the page HTML.
- Register ViewModels as **scoped**, never singleton.
- Wrap loading in `try { ... } finally { IsLoading = false; }`.
- Public members have XML `<summary>` comments (missing ones raise CS1591 via `Directory.Build.props`).

ViewModels take interfaces in the constructor, so they can be unit tested with mocked services and no UI.

## Data access

EF Core with SQLite. `AppDbContext`, the repositories and `DbSeeder` live in Infrastructure; the Application layer only sees repository interfaces. The seeder adds 3 categories (Home, Work, Learning) and 6 items to an empty database. `EnsureCreated()` creates the schema at startup. To change database providers, change only the Infrastructure registration.

## Authentication and authorization (mock)

No passwords or identity provider. `IAuthService` (a dual interface) lists, signs in and signs out the two users; `AuthController` issues an HttpOnly, Secure, SameSite=Lax cookie. Auth state reaches the browser via `AddAuthenticationStateSerialization` / `Deserialization`. After switching users the page reloads so server and browser both pick up the new cookie.

| Resource | Access |
|---|---|
| Home, user list | Anonymous |
| Todos page, Todo and Category APIs | Signed in |
| New Todo page and create API | `Admin User` only |

Enforced by `<AuthorizeView>` in the nav, `[Authorize]` on pages plus `AuthorizeRouteView`, and `[Authorize]` on controllers. Denied pages go to `/access-denied`; denied API calls return ProblemDetails 401/403.

## Error handling and logging

- `GlobalExceptionHandler` maps exceptions to ProblemDetails (not found 404, invalid request 400, anything else 500 with a generic message; details are only logged).
- `ViewModelBase.RunAsync` shows API errors to the user; an `ErrorBoundary` in `MainLayout` catches rendering errors.
- **Serilog** logs to the console and `src\CleanBlazor.Web\logs\app-<date>.log`. Browser warnings and errors are forwarded to `POST /api/ClientLogs/Write` (rate limited, fields truncated to 2,000 characters). Sign-ins, 401/403 and access-denied events are logged.

## Adding a feature

1. **Domain**: entity.
2. **Shared**: `ApiRoutes`, DTO, service interface with Refit attributes, `AppJsonContext` entries.
3. **Application**: repository interface, service, DI registration.
4. **Infrastructure**: `DbSet`, repository, seeder.
5. **Web**: controller (`BaseProxyController`, implements the interface).
6. **Web.Client**: register the Refit client.
7. **UI**: state record, ViewModel (registered scoped), page, nav link.
8. **Verify**: load the page directly, then navigate to it from another page; confirm in DevTools that a direct load does not call the API a second time.

## Limitations and next steps

- Mock authentication only; replace for production.
- `EnsureCreated()` instead of EF migrations.
- No automated tests yet (ViewModel and service tests are the natural first additions).
