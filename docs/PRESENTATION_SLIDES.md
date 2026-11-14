# Student Planner — 15-slide presentation plan

This outline describes the current .NET 10 application. The editable PowerPoint deliverables are stored outside the software repository in `C:\Users\user\Desktop\StudentPlanner-Presentation`; the v3 deck is the latest version. Replace the two full-name placeholders before submission. Add only screenshots captured from a verified application run; none are fabricated in the deck.

## 1. Student Planner

- Academic planning workspace built with C# and Blazor
- Team members: **[Student 1 full name]** and **[Student 2 full name]** — fill from verified team records
- Final project, [course / institution]

**Speaker notes:** Introduce the product and the team. Confirm exact names and course details before presenting; they are not available in the repository.

## 2. The planning problem

- Coursework details are spread across course lists, calendars, grade records, and reminders
- Students need to see deadlines alongside estimated work and study time
- Missed context makes weekly planning harder

**Speaker notes:** Explain the observed planning need. Avoid unsupported claims about measured student outcomes; this project has not run a user study.

## 3. Aim and goals

- Aim: provide one account-based workspace for academic planning
- Manage courses, assignments, calendar events, and grades
- Show GPA calculations, task recommendations, focus history, and workload risks
- Keep each account's records private

**Speaker notes:** Emphasize the implemented scope and transparent rules rather than predictive claims.

## 4. Project plan and methodology

- Model the academic entities and service contracts
- Build the Blazor pages and shared design system
- Add Identity, SQLite persistence, and EF migrations
- Verify service rules and authenticated flows with xUnit and TestServer
- Capture browser evidence as a final manual QA step

**Speaker notes:** Update contribution assignments to match the verified work of each student. The repository does not prove the full allocation or individual names.

## 5. Existing tools and technology comparison

| Approach | Useful for | Limitation for this project |
|---|---|---|
| Spreadsheet | Flexible lists and calculations | Calendar and reminders need manual coordination |
| General calendar | Time blocks and events | Does not inherently model courses, grades, or assignment estimates |
| Student Planner | Connects academic records, schedule, focus, and workload | Local SQLite deployment; browser QA and multi-device deployment still require validation |

**Speaker notes:** This is a feature-level comparison, not a benchmark or market study.

## 6. Technology stack

- C# / .NET 10 and ASP.NET Core
- Blazor Interactive Server and Razor Pages
- ASP.NET Core Identity
- Entity Framework Core 10 with SQLite
- xUnit and ASP.NET Core TestServer

**Speaker notes:** Identity forms use server validation and antiforgery. Tests use isolated SQLite databases.

## 7. Application architecture

- Razor pages depend on service interfaces
- EF services create a short-lived context through `IDbContextFactory`
- Current account ID is resolved server-side
- Successful writes publish change notifications for shared views
- Business rules live in services, not in UI components

**Speaker notes:** Show the page → service contract → owner-scoped EF → SQLite flow. Mock services remain for isolated tests and are not the production registration.

## 8. Database and Identity

- Identity users share `AppDbContext` with academic records
- Courses, assignments, grades, events, settings, and focus sessions are owner-scoped
- Foreign keys protect course relationships
- Four additive migrations evolve the schema without dropping existing rows
- Data Protection keys require host-level filesystem/key-at-rest protection

**Speaker notes:** New accounts do not automatically claim legacy unowned rows. Explain the local database path and deployment configuration.

## 9. UI/UX design system

- Dark and light themes use shared CSS variables
- Sidebar navigation and forms preserve the Academic Enterprise style
- Responsive rules cover compact layouts in CSS
- Visible keyboard focus and reduced-motion rules are present
- Browser and screen-reader checks remain a manual QA item

**Speaker notes:** Insert a real screenshot of the current sidebar and one page after browser capture. The deck currently marks those areas as placeholders.

## 10. Core academic features

- Dashboard summarizes active coursework and deadlines
- Calendar links study events with courses and assignments
- Assignments and courses support search, sorting, validation, and CRUD
- Grades calculate weighted course results and GPA
- Settings persist per account

**Speaker notes:** GPA scale conversion is a linear demonstration formula, not an institution's official grading policy.

## 11. Focus Lab

- Focus, short-break, and long-break sessions
- Optional assignment link validated against the signed-in owner
- Monotonic timing with pause/resume and periodic elapsed-time checkpoints
- History limited to the latest eight rows in an indexed server query
- Leftover sessions are marked Interrupted after disposal or process restart

**Speaker notes:** Restart recovery finalizes from the last checkpoint; the application does not resume a timer automatically. Abrupt termination can lose time since the last checkpoint.

## 12. Study Insights and task recommendations

- Forecast horizon: 7, 14, or 30 days
- Daily capacity is configurable per account
- Calendar blocks reduce available study time
- Work is allocated by due date, priority, and title, without planning after the deadline
- Risk notes explain overload and deadline clusters

**Speaker notes:** The planner is deterministic and explainable. It does not predict grades or guarantee that the proposed schedule is achievable.

## 13. Testing, security, and efficiency

- Current run: 44 tests passed on 2026-11-14; build has 0 warnings and 0 errors
- TestServer covers Identity and protected routes; SQLite tests cover data ownership and CRUD
- Focus history uses indexed ordering and bounded results
- No code coverage percentage or load-test result is claimed
- Cross-user access is rejected by server-side owner filters

**Speaker notes:** Replace the test count with the final QA report after the last verification run. A browser disconnect is not claimed as a real-browser test.

## 14. Demonstration screenshots and workflow

- **[Insert verified Dashboard screenshot]**
- **[Insert verified Focus Lab screenshot with sample data]**
- **[Insert verified Study Insights screenshot with a test account]**
- Demo path: sign in → create an assignment → review Dashboard → run a focus session → inspect workload

**Speaker notes:** Capture screenshots from a local test account with non-sensitive sample data. Do not show real user records or use mockups as runtime evidence.

## 15. Practical significance and conclusion

- One account-based place to organize academic work
- Workload estimates make capacity limits visible before deadlines
- Focus history helps students review time spent without predicting academic success
- Next steps: browser/device QA, names and screenshots, and deployment hardening

**Speaker notes:** State the project's limits plainly. This application is a local academic project, not a validated learning-outcomes intervention.
