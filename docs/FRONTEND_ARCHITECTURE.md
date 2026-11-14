# Frontend Architecture

## Runtime

The application targets .NET 10 and uses Blazor Interactive Server. Authenticated Razor components render the student workspace. ASP.NET Core Razor Pages provide Identity registration, login, and POST logout. Production data services use EF Core 10 with SQLite; scoped mock implementations remain in the repository for isolated service tests and are not the production data source.

## Component structure

- `Components/Layout` contains the application shell, navigation, theme controls, and circuit error notice.
- `Components/Pages` contains Dashboard, Calendar, Assignments, Courses, Grades, Settings, Account, Focus Lab, and Study Insights.
- `Components/Common` contains shared UI components such as confirmation and priority/status badges.
- `Models/PlannerModels.cs` contains shared domain models, enums, settings contracts, and GPA calculations.
- `Services/Interfaces` contains page-facing service contracts. Pages do not access EF contexts directly.
- `Services/Database` contains owner-scoped EF Core implementations. Each operation obtains and disposes a context through `IDbContextFactory<AppDbContext>`.
- `Services/Focus` measures focus time with `Stopwatch.GetTimestamp`, checkpoints elapsed time, and persists session lifecycle.
- `Services/Insights` contains the owner-scoped query service and deterministic workload planner.

## State and data flow

The signed-in account ID comes from `ICurrentUserService`, backed by the server authentication state. EF services apply that ID to read and write queries. Page mutations publish each service's `Changed` notification after a successful commit; subscribed pages reload shared data. User preferences are stored per account in SQLite. Theme updates notify the layout and relevant pages.

The Focus Lab uses a scoped service for one circuit's active timer and persists the session record in SQLite. Active elapsed time uses a monotonic clock. Pause, periodic checkpoints, stop, completion, component navigation, and service disposal write lifecycle state. A process-instance identifier lets a later server process mark leftover open sessions as interrupted while retaining the last checkpoint. Recovery does not resume a timer automatically.

## Data contracts and tests

Pages retain the existing service interfaces in `Services/Interfaces`. EF-backed registrations are configured in `Program.cs`; mock services remain available to tests. Automated tests use isolated SQLite databases and do not target the user's default database. See [Backend Architecture](BACKEND_ARCHITECTURE.md), [Backend Testing](BACKEND_TESTING.md), and [Focus Lab](FOCUS_LAB.md).
