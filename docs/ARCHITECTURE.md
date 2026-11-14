# System Architecture

## Runtime and dependencies

`StudentPlanner` targets .NET 10. ASP.NET Core hosts Blazor Interactive Server components and Identity Razor Pages. EF Core 10 persists accounts and planner records in SQLite. The production database and Data Protection key paths are configurable; see the root README before running against an existing profile.

## Layers

```mermaid
flowchart LR
    Browser --> Blazor[Authorized Razor components]
    Blazor --> Contracts[Service interfaces]
    Contracts --> Ef[Owner-scoped EF services]
    Ef --> Factory[IDbContextFactory]
    Factory --> Sqlite[(SQLite / AppDbContext)]
    Identity[Razor Pages + ASP.NET Core Identity] --> Sqlite
    Blazor --> CurrentUser[AuthenticationStateProvider]
    CurrentUser --> Ef
```

Pages own transient presentation state and call asynchronous interfaces. EF services create a context per operation, validate linked rows against the authenticated owner, save, and publish `Changed` notifications. Business computations such as GPA, priority scoring, and workload planning remain in C# services or pure functions.

## State and trust boundaries

The browser never supplies an authoritative owner ID. `CurrentUserService` resolves it from the server authentication state. Database services filter every account-owned read and mutation by that ID. Focus timing uses a server monotonic clock; periodic checkpoints and lifecycle transitions are persisted.

## Verification and limits

HTTP TestServer and SQLite integration tests cover server behavior; they do not prove visual browser compatibility or cross-platform deployment. Current environment evidence and unverified checks are tracked in `FINAL_QA_REPORT.md`.
