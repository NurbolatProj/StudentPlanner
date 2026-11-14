# Final QA Report

**Run date:** 2026-11-14 (environment local date)  
**Workspace:** `C:\Users\user\Desktop\StudentPlanner`  
**Branch:** `frontend/ui-update`  
**Runtime:** Windows x64, .NET SDK 10.0.404; .NET runtime 10.0.15  
**Database safety:** The user's default database was not opened or migrated. Automated tests used isolated databases. The manual web check used an ignored disposable database and Data Protection directory under `StudentPlanner.Tests/bin/Debug/net10.0/qa-runtime`.

## Automated results

| Check | Status | Result |
|---|---|---|
| `dotnet restore StudentPlanner.slnx` | PASS | All projects up to date |
| `dotnet build StudentPlanner.slnx` | PASS | 0 warnings, 0 errors |
| `dotnet test StudentPlanner.slnx` | PASS | 44 passed, 0 failed, 0 skipped |
| EF migrations | PASS | Integration tests apply the final checked-in migration chain, including prior open-session finalization and the partial unique index, to disposable SQLite databases; no user database was migrated |
| EF model snapshot | PASS | `dotnet ef migrations has-pending-model-changes` reports no model changes since the latest migration |
| Code coverage | NOT VERIFIED | `XPlat Code Coverage` collector is unavailable in this environment; no report or percentage is claimed |
| Load/performance benchmark | NOT VERIFIED | No controlled benchmark or profile was run |

The .NET 10 SDK is installed. An initial non-elevated restore did not run successfully in the managed environment; the approved .NET tool invocation succeeded. `dotnet --info` also emitted a Windows Service Control Manager access warning while inspecting workload data; it still reported SDK 10.0.404 and runtime 10.0.15. An isolated local web run rendered the auth pages before the final Focus-session uniqueness addition; that schema change is verified in the final migration integration tests, not by another browser launch.

## Feature and security checks

| Area | Status | Evidence or limit |
|---|---|---|
| Identity registration/login/logout | PASS (automated) | TestServer integration tests cover password policy, antiforgery, cookies, lockout, logout, and protected routes |
| Identity screens render | PASS (browser) | Login and registration pages rendered in the local in-app browser at its default desktop viewport; no credentials or registration data were entered |
| Protected Focus Lab route | PASS (browser) | Anonymous `/focus` request redirected to `/login?ReturnUrl=%2Ffocus` |
| Academic CRUD and validation | PASS (automated) | Backend integration and service tests cover create/update/delete, missing rows, relationships, validation, and dashboard synchronization; signed-in UI CRUD was not manually performed |
| Cross-user isolation | PASS (automated) | Disposable SQLite tests verify owner filters and reject cross-owner relationships |
| Focus start/pause/resume/complete | PASS (automated) | Feature tests cover monotonic timing, pause/resume, completion, and persisted duration |
| Focus bounded history | PASS (automated) | 30-row fixture verifies top-eight bound, ordering including equal timestamps, aggregate counts, and owner isolation |
| Focus interruption/disposal/recovery | PASS (automated) | Tests verify checkpoint preservation, prior-process recovery, interrupted status, disposal, and duplicate-end prevention; this is not a real browser disconnect test |
| Study Insights | PASS (automated) | Pure planner and owner-scoped query tests cover allocation, capacity, risks, and user isolation |
| Settings persistence | PASS (automated) | Account-scoped SQLite service tests pass; not manually changed in browser |
| Presentation package | PASS (render/package validation) | Latest 15-slide editable PPTX rendered slide-by-slide; finalizer reports 0 package/layout findings; final file was not opened in PowerPoint |
| Application runtime errors | NOT VERIFIED | Login/register SSR and protected-route redirect rendered; full authenticated page flows and forced database/circuit failures were not manually exercised |

## Browser and responsive verification matrix

| Viewport / platform | Status | Notes |
|---|---|---|
| Default in-app browser desktop viewport | PARTIAL | Login and registration rendered; protected Focus route redirected correctly |
| 1920 CSS px | NOT VERIFIED | No viewport-specific capture or full-page inspection |
| 1366 CSS px | NOT VERIFIED | No viewport-specific capture or full-page inspection |
| 1024 CSS px | NOT VERIFIED | No viewport-specific capture or full-page inspection |
| 768 CSS px | NOT VERIFIED | No viewport-specific capture or full-page inspection |
| 375 CSS px | NOT VERIFIED | No viewport-specific capture or full-page inspection |
| 320 CSS px | NOT VERIFIED | No viewport-specific capture or full-page inspection |
| Authenticated Dashboard, Calendar, Assignments, Courses, Grades, Focus, Insights, Settings, Account | NOT VERIFIED | Browser authentication data was not entered; automated service/HTTP tests cover portions of these flows |
| macOS/Linux or alternate browsers | NOT VERIFIED | The Windows .NET build does not establish compatibility on other OS/browser combinations |

## Known limitations and manual defense checklist

- No coverage percentage, performance benchmark, or production-scale claim is available.
- Focus recovery assumes one active application process per SQLite file; multiple server processes sharing the same database are NOT VERIFIED and can finalize each other's open sessions.
- Browser checks did not submit login/registration forms and did not enter account data. Run authenticated workflows with a dedicated test account before defense.
- Check all listed page widths, light/dark themes, keyboard operation, dialog Escape/focus restoration, and touch targets in a real browser.
- Run an explicit circuit drop/reconnect and server restart while a session is active. Confirm the last checkpoint is shown as `Interrupted`; automatic timer resume is not supported.
- Review Data Protection key storage and HTTPS settings for the deployment host. The application does not encrypt persisted key files itself.
- The exact named rubric DOCX was not in the repository. The assessment uses the 20 criterion titles supplied in the task and should be checked against the instructor's exact document before submission.
