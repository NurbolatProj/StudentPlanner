# Focus Lab

The authenticated `/focus` page supports focus, short-break, and long-break sessions. A session can optionally reference one of the current user's assignments. The service rechecks ownership on the server before creating the record.

## Lifecycle

1. Start validates the session type, 1–240 minute duration, and optional assignment owner. A filtered unique SQLite index permits at most one unfinished session per account, including across circuits.
2. `Stopwatch.GetTimestamp()` measures active elapsed time monotonically. Pause freezes accrued ticks; resume starts a new monotonic segment.
3. Pause and periodic 15-second checkpoints write elapsed seconds to SQLite. Stopping, completion, component navigation, and scoped-service disposal set `EndTime`, elapsed seconds, and a status.
4. A process instance ID identifies open rows created by the current server process. When a later process reads statistics or starts a session, older open rows are finalized as `Interrupted`; the most recent checkpoint is retained. The migration also finalizes any open pre-migration rows before creating the unique active-session index.

The recovery policy marks stale sessions interrupted and does not automatically resume them. An abrupt termination can lose the interval since the last checkpoint. If the final database write fails during disposal, the open row remains recoverable by the next process. Repeated end requests return no second record after the active session has been cleared.

The process-instance recovery check assumes one active application process uses a given SQLite database. Running multiple independent server processes against the same file is not supported by this lease-free recovery policy; a scaled deployment would need heartbeat/lease coordination and a server database.

## Statistics and history

The database stores `StartTimeUtcTicks` as an indexed sortable key because SQLite does not support ordering `DateTimeOffset` directly. Today/week totals and completed-session aggregates are calculated by filtered database queries. Recent history is ordered by UTC ticks and ID and limited to eight rows. All queries are scoped to the authenticated owner and use `AsNoTracking` for read operations.

## Tests and manual QA

`StudentPlanner.Tests/Features/FocusSessionServiceTests.cs` covers monotonic timing, pause/resume, stop/complete idempotency, owner isolation, foreign-assignment rejection, bounded/stable recent results, recovery from a prior process, and service disposal. These unit/integration tests do not simulate a real browser disconnect. Follow the Focus Lab items in `FRONTEND_TESTING.md` and record results in `FINAL_QA_REPORT.md`.
