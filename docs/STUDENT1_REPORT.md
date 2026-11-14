# Student 1 Backend Implementation Report

## Implemented

- EF Core 10 / SQLite integration using the existing planner models and service contracts.
- `AppDbContext`, relationship/index configuration, configurable persistent database path and an initial migration.
- EF-backed course, assignment, grade, schedule and dashboard services; query contracts for assignment filtering and schedule ranges.
- Safe course deletion restrictions, optional schedule course references, foreign-key validation and calendar overlap checks.
- Non-destructive startup migration and transactional Development-only sample seeding for an entirely empty database.
- A deterministic, explainable assignment priority scorer integrated into the current Dashboard assignment card.
- SQLite relational integration tests, including file-backed persistence across fresh factories/services, and backend technical documentation.
- Priority policy validation that rejects negative or non-finite weights and recommendation scores.
- ASP.NET Core Identity accounts, HTTP form registration/login/POST logout, protected Blazor routes, and account profile editing.
- Server-derived owner scoping for course, assignment, grade, schedule, dashboard and recommendation data.
- Per-account SQLite settings and an additive migration that preserves pre-Identity records as unowned.
- Authentication and multi-user security documentation and HTTP/security regression tests.

## Architecture decisions

Database services use `IDbContextFactory<AppDbContext>` and create/dispose a context per operation. Existing service interfaces and change notifications remain in place. Identity and planner data share one SQLite `AppDbContext`; browser settings were moved to per-user `UserPlannerSettings`. `CourseId` is the persisted relationship; UI-only course labels and calculated/convenience properties are excluded from EF mapping.

The GPA demonstration formula was preserved. Assignment priority is a heuristic with visible scoring factors, not an institutional or measured prediction.

## Historical verification status (2026-11-13)

The following entries are retained as a dated record of the earlier backend milestone. They are superseded by the current project QA report below; the old test count and migration inventory are not current.

- `dotnet restore StudentPlanner.slnx`: succeeded; projects were up to date.
- `dotnet build StudentPlanner.slnx --no-restore --verbosity minimal`: succeeded with 0 warnings and 0 errors.
- `dotnet test StudentPlanner.slnx --no-build --verbosity minimal`: 34 passed, 0 failed, 0 skipped.
- HTTP TestServer verification: registration, antiforgery, Identity password hashing, invalid login, lockout, Remember Me cookie, logout POST/cookie revocation, protected-route redirects, and cookie validation after recreating the host passed with isolated SQLite and Data Protection files.
- SQLite security verification: User A/B ownership isolation, settings separation, cross-owner CourseId rejection, Dashboard scoping, and legacy-row preservation/invisibility passed.
- Runtime: the `http` launch profile started on `http://localhost:5048` with a unique temporary database and key directory; migrations and development seeding completed, and the persistent XML key was written. ASP.NET Core emitted its expected warning that key files are not encrypted at rest. A direct local HTTP request was denied by the execution sandbox's socket permissions.
- Browser: a local browser tab previously failed to connect with `ERR_CONNECTION_TIMED_OUT`; interactive visual QA remains unverified. Static UI rendering and server auth flows are covered through HTTP integration tests.
- At that time the two then-existing checked-in migrations were pending in the temporary verification environment. Later migrations were added; see the current report below.

Backend persistence, authentication HTTP flow, multi-user service authorization, and automated integration acceptance are verified. Run the documented browser checklist on the target machine to confirm interactive rendering, responsive behavior, and visual appearance.

## Student 1 contribution summary

Student 1 implemented database persistence, relational integrity, service integration, dashboard calculations, recommendations, Identity, record ownership, safe additive migrations, security tests, and backend/security documentation. No cloud services, real database resets, or commit/push operations were used.

## Current project and Focus Lab update (2026-11-14)

Focus Lab and Study Insights are authenticated features backed by user-scoped SQLite services. The Focus Lab now checkpoints active elapsed seconds every 15 seconds and on pause, finalizes sessions on component/service disposal, and recovers open rows from a prior server process as `Interrupted`. Recovery preserves the last checkpoint and does not resume the timer automatically. Its recent history is bounded to eight owner-scoped rows ordered in the database using an indexed UTC tick key. An additive migration backfills this key for existing session rows.

Current baseline and post-change automated results: restore succeeded; solution build succeeded with 0 warnings and 0 errors; tests passed **44/44**. The focus tests cover bounded ordered history, stale-process recovery, checkpoint persistence, disposal/idempotency, stop/complete, measured duration, pause/resume, duplicate active-session rejection across circuits, user isolation, and cross-owner assignment rejection. An integration test verifies the history sort-key migration backfill, legacy open-row finalization, and recovery behavior. The suite applies checked-in migrations only to disposable SQLite databases. No migration was run against the user's default database in this implementation session.

Code coverage percentage was not measured. Browser-based visual QA, a real circuit disconnect/reconnect, other operating systems, and load/performance measurements remain unverified. See `FINAL_QA_REPORT.md` for exact statuses and the manual checklist. The repository does not contain verified full names for either student; fill those from team records before presenting.
