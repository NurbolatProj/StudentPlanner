# Final Rubric Assessment

This is a candid engineering estimate against the 20 criterion titles supplied for this task. Scores use 0–5 per criterion for a possible 100; they are not an instructor grade and are not mapped to a letter grade. The exact named rubric DOCX is not present in the repository. Browser/platform behavior and presentation identities are called out separately from verified implementation.

**Estimated total: 76.0 / 100.** Implementation is substantially stronger than the prior audit estimate, but visual/browser coverage, accessibility review, platform testing, code coverage, and verified team/presentation details still constrain the estimate. Do not represent this as a guaranteed academic score.

| # | Criterion | Score | Evidence and verified implementation | Remaining limitation / status |
|---:|---|---:|---|---|
| 1 | Code Structure and Design | 4.0 | Page-facing interfaces, EF services, business calculators, and `IDbContextFactory`; see `StudentPlanner/Services` and `docs/ARCHITECTURE.md` | Some Razor pages still combine substantial markup and handler logic; estimated |
| 2 | Component Reusability | 3.8 | Shared confirmation/status/priority components in `StudentPlanner/Components/Common` | Page forms and modal shells still contain page-specific repeated markup; estimated |
| 3 | Cross-Platform Compatibility | 3.0 | .NET 10 browser/server architecture and responsive CSS | macOS/Linux and alternate browser runs are NOT VERIFIED |
| 4 | State Management | 4.3 | Scoped services, `Changed` events, persisted settings and focus lifecycle in `FocusSessionService.cs` | Real circuit reconnect behavior is NOT VERIFIED; restart recovery is policy-based |
| 5 | User Interface Design | 3.7 | Shared CSS tokens, themes, focus styles, and page-specific layouts | Only login/register rendered in browser; authenticated page appearance NOT VERIFIED |
| 6 | User Experience | 3.5 | CRUD workflows, form validation, notifications, confirmation, and recovery messages | Full manual flows and dialog focus behavior NOT VERIFIED |
| 7 | Responsiveness | 3.3 | CSS media queries and mobile navigation are implemented | Required viewport matrix 320–1920 px is NOT VERIFIED in browser |
| 8 | Core Functionality | 4.4 | Automated service/integration coverage for academic records, dashboard, settings, Identity, and owner isolation | Authenticated browser CRUD walkthrough NOT VERIFIED |
| 9 | Advanced Features | 4.2 | Focus Lab, workload insights, GPA, and assignment priority recommendation services | Forecasts are heuristic; no outcome study or load test |
| 10 | Error Handling and Resilience | 4.2 | Validation, owner checks, safe UI messages, logging, recoverable Focus failures and stale-session finalization | Forced database/circuit failure UX NOT VERIFIED |
| 11 | Efficiency | 4.1 | Focus history filtered, aggregated, sorted, indexed, and bounded in SQL | No before/after benchmark; other dashboard queries not profiled |
| 12 | Scalability | 3.2 | Short-lived EF contexts and indexed owner queries | Recovery assumes one app process per SQLite file; multi-instance/high-load scale is NOT VERIFIED |
| 13 | Resource Utilization | 3.8 | Async scoped persistence and bounded recent history; timer uses monotonic clock and cancellation | No memory/CPU profile; checkpoint writes every 15 seconds |
| 14 | Testing Coverage | 4.2 | 44 passing tests, including SQLite, TestServer, service rules, migration backfill, and Focus lifecycle | Percentage coverage and browser E2E are NOT VERIFIED |
| 15 | Quality Assurance | 3.0 | Restore/build/test plus login/register render and protected-route browser check | Full browser, responsive, accessibility, and multi-platform QA NOT VERIFIED |
| 16 | Documentation | 4.1 | Architecture, database, frontend/backend testing, security, Focus, Insights, UI, QA, and rubric docs updated | Exact official rubric copy and verified team contribution names still required |
| 17 | Innovation | 3.8 | Workload planning and transparent recommendations address student scheduling needs | No user study or validation of learning outcomes |
| 18 | Creative Use of Blazor/C#/.NET Features | 4.2 | Interactive Server, Identity, EF Core, service contracts, async operations, pure workload planner | Conventional stack; no external user evaluation |
| 19 | Professionalism | 4.0 | Non-destructive migrations, owner isolation, test evidence, deployment limitations documented | Security review, production hosting, and screenshots remain outstanding |
| 20 | Presentation | 3.2 | Current 15-slide Markdown outline and editable PPTX cover architecture, features, QA, practical significance, and limitations; all slides rendered and inspected, package/layout validators report 0 findings | Full names and runtime screenshots are deliberate placeholders; final deck not opened in PowerPoint |

## Evidence categories

### Verified implementation

- Restore and build on .NET SDK 10.0.404; build has 0 warnings and 0 errors.
- 42 xUnit tests passed on this run.
- Integration tests apply migrations to disposable SQLite databases.
- Owner-filtered services cover account isolation. Focus tests cover stale-process recovery and a bounded ordered history query.
- Browser rendered login and registration pages; anonymous `/focus` redirected to login.

### Not verified in this environment

- Authenticated visual use of all planner pages, browser CRUD, screenshots, all responsive sizes, full keyboard/screen-reader interaction, alternate browsers/OS, real disconnect/reconnect, code coverage percentage, performance under load, and production security review.

### Presentation status

An editable 15-slide PowerPoint is supplied, alongside the Markdown slide script. The latest version includes the final 44-test result; it was rendered slide-by-slide and the package/layout validators reported zero findings. It intentionally retains placeholders for the two students' verified full names, course/institution details, and real application screenshots. Fill these before submission and open the final file in PowerPoint to review transitions, fonts, and notes.
