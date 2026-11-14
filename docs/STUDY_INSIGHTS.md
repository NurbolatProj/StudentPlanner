# Study Insights

The authenticated `/insights` page provides 7-, 14-, and 30-day workload forecasts. `StudyInsightsService` loads only the current account's incomplete assignments, calendar events, and configured daily study capacity. A linked assignment or event owned by another user is never used as input.

## Planning method

`WorkloadPlanner.Analyze` is a deterministic function. It orders work by due date, priority descending, then ordinal title. Existing calendar blocks reduce the daily study capacity. Each assignment's estimated minutes are placed into available days no later than the due date. Remaining minutes become a capacity risk. The result also reports event overload, clustered due dates, approaching high-priority work, pending minutes, and the busiest day.

The planner produces a transparent suggestion, not an academic prediction. It does not use grade history, infer student ability, or promise that a plan is achievable. Calendar event durations are counted against the event's start date; overnight events are not split between days.

## Settings and limits

Daily study capacity is stored per account and validated from 30 to 720 minutes (default 120). Forecast horizon is limited to 7, 14, or 30 days. Pure calculation tests are in `StudentPlanner.Tests/Features/WorkloadPlannerTests.cs`; authenticated query isolation is covered by backend integration tests. Browser layout and accessibility require manual QA.
