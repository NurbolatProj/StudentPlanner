# Frontend Testing and Manual QA

## Automated checks

The current environment provides .NET SDK 10.0.404. Restore, build, and the xUnit suite run against `StudentPlanner.slnx` with the .NET 10 target. The suite covers GPA and service rules, database-backed CRUD, authentication endpoints, authorization and owner isolation, dashboard synchronization, Focus Lab lifecycle/history, and Study Insights logic. Exact current outcomes belong in `docs/FINAL_QA_REPORT.md` and `docs/STUDENT1_REPORT.md`; do not copy old counts into this guide.

```powershell
dotnet restore StudentPlanner.slnx
dotnet build StudentPlanner.slnx
dotnet test StudentPlanner.slnx
```

No browser automation or code coverage percentage is implied by a successful test run. Use `dotnet test StudentPlanner.slnx --collect:"XPlat Code Coverage"` only when a compatible collector is installed; this repository does not currently pin Coverlet.

## Manual browser checklist

- Register two accounts and verify that each sees only its own records.
- Create, edit, complete, and delete assignments; verify Dashboard counts and recommendations refresh.
- Create/edit courses, grades, and schedule events; verify course references, GPA, and calendar overlap validation.
- Save settings, refresh the page, and verify stored account preferences and theme.
- Start, pause, resume, stop, complete, and navigate away from a Focus Lab session. Verify recent history and statistics.
- Check invalid forms, unavailable records, a database failure, and a disconnected/reconnected circuit. Confirm safe messages and recoverable form state.
- Keyboard-test navigation and dialogs. Verify visible focus, Escape handling where supported, and that focus returns to the invoking control.
- Review Dashboard, Calendar, Assignments, Courses, Grades, Focus Lab, Study Insights, Settings, Account, Login, and Register at 1920, 1366, 1024, 768, 375, and 320 CSS pixels.
- Repeat key flows in supported Windows, macOS, and Linux browser combinations before claiming cross-platform compatibility.

Record actual browser/device results with the date and browser version in `docs/FINAL_QA_REPORT.md`. Server-side TestServer coverage is not a substitute for visual browser testing.
