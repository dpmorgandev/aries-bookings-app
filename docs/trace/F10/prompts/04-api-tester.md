# 04 · api-tester · F10 · red-api · round 1 (finding F10/1)

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD f4a5707)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| HAND-2 | MUST | Live app link | With demo credentials in the README. |

F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
skeleton released to Render and Neon).

## Acceptance

- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
  from the job-level if into a step).
- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
  the 9 seeded resources.
- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
  onrender.com URL is recorded for the README.

## Task

Red for finding `docs/trace/F10/findings/1.json`. Read it, and `docs/contracts/e2e.md` C4 (changed in f4a5707 on
David's yes: the e2e job sets up Node from `.nvmrc` and runs `npm ci` in `src/Aries.Bookings.Web` before the UiCheck
install, because `npm run e2e` builds the web app first, e2e C1).

Write criteria F10-1.1 and F10-1.2 as failing tests in
`tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs` (untraited, like the class's other tests):

- F10-1.1: in `jobs.e2e`'s ordered steps, a step running `npm ci` with `working-directory: src/Aries.Bookings.Web`
  comes after checkout and before the step running `npm run e2e` in `tests/Aries.Bookings.Web.UiCheck`. Its failure
  message names the missing web-folder install.
- F10-1.2: an `actions/setup-node` step with `node-version-file: .nvmrc` comes before that web-folder `npm ci` and
  before `npm run e2e`.

Update `E2e_job_sets_up_dotnet_then_runs_npm_ci_and_npm_run_e2e_in_UiCheck` if its exact step list now contradicts
C4, without weakening what it checks. F10-1.3 (the real CI run on main) is not a unit test; leave it to QA.

Run `dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class "*CiWorkflowTests"` and report
each new test's result on HEAD: both must fail, and every other test in the class must still pass.
`dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0.
Change only that test file; nothing staged or committed.

## Lessons from earlier features

- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Reply: one JSON object as your agent file says
