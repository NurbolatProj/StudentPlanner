# Backend Testing

Backend tests are in `StudentPlanner.Tests/BackendIntegrationTests.cs`; existing frontend/service tests remain in `FrontendServiceTests.cs`.

Most integration tests use Microsoft.Data.Sqlite with `Data Source=:memory:` and hold the SQLite connection open for the full test lifetime. Migration-focused tests apply the real checked-in EF migrations. Feature service tests may use `EnsureCreated` against a uniquely named temporary SQLite file to isolate a focused query/state scenario; they never target a developer database. A file-backed persistence test applies migrations twice, then creates, updates, reads, and deletes records using fresh factories/services. Together these tests exercise SQLite foreign keys, unique indexes, migration metadata, and provider behavior rather than relying only on EF's non-relational InMemory provider.

Coverage includes:

- HTTP registration, Identity password hashing, duplicate email and weak password rejection, cookie sign-in/out, antiforgery, and anonymous dashboard redirection.
- User A/B isolation for courses, assignments, grades, events, dashboard, and cross-user course references.
- Account-specific settings persistence and rejection of unauthenticated current-user access.
- Migration from the pre-Identity schema preserves legacy courses, assignments, grades, and events as unowned and invisible to new accounts.
- Initial migration and records loaded from a fresh context.
- File-backed records survive creating fresh context factories and service instances; migrations are safe to apply again.
- SQLite foreign-key enforcement and invalid course relationships.
- Unique course codes, updates, delete restrictions, and schedule `SET NULL` behavior.
- Assignment create/update/completion and missing-record results.
- Grade validation, credit normalization, GPA calculation and CRUD.
- Personal calendar events, linked events, date-range queries and overlap rejection.
- Dashboard counts, deadline projection, completion changes, settings scale and GPA synchronization.
- Recommendation score, reason, completed exclusion, deterministic ordering and urgency.
- Priority weights and scores reject negative or non-finite values.
- Focus Lab validates monotonic elapsed time, pause/resume, stop/complete idempotency, ownership, assignment links, bounded chronological history, stale-process recovery, checkpoint preservation, and async service disposal.

The tests do not automate an actual browser disconnect/reconnect or visual rendering. The Focus Lab restart test seeds a prior process ID in disposable SQLite; it does not simulate terminating a real browser or app process.

Run all tests with:

```powershell
dotnet restore StudentPlanner.slnx
dotnet test StudentPlanner.slnx
```

Current verification outcomes must be recorded in `docs/FINAL_QA_REPORT.md` and `docs/STUDENT1_REPORT.md`; do not infer results from a build alone. Code coverage has not been measured unless a real report and percentage are added there.

## Academic feature tests
`StudentPlanner.Tests/Features/WorkloadPlannerTests.cs` covers deadline grouping, priority ordering, deterministic allocation, scheduled capacity, overload and empty-input behavior. `FocusSessionServiceTests.cs` uses a disposable temporary SQLite file to verify persisted measured duration, pause/resume behavior, authenticated-user isolation, and rejection of another user's assignment. Do not point these tests at a developer or production database.
