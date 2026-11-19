# 02 · api-builder · F10 · green-api · round 1

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD d3c1e41)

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

Green for F10. Make the five failing tests in `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs` pass by
changing `.github/workflows/ci.yml` only, per `docs/contracts/deployment.md` (C7, C8) and `docs/contracts/e2e.md` (C4):

- `No_job_level_expression_uses_hashFiles`: GitHub rejects `hashFiles` in a job-level `if`, so no job runs on main.
  Remove it from `jobs.e2e.if`. A step-level file check is your call; `tests/Aries.Bookings.Web.UiCheck/package.json`
  is on main now.
- `E2e_job_runs_only_on_pushes_to_main`: the e2e job runs on pushes to `main` only, not on `workflow_dispatch`.
- `E2e_database_points_at_the_postgres_service_as_its_user`, `E2e_database_names_no_database`,
  `E2e_database_carries_no_password`: give the `npm run e2e` step an `E2E_DATABASE` connection string that reaches
  the job's `postgres` service as its `POSTGRES_USER`, with no `Database=` and no password (the service trusts its
  private network). Read `tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs` to see how it is used.

Keep the 11 passing guards passing. Run
`dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class "*CiWorkflowTests"` (16/16) and the
whole Architecture project. Nothing else changes; nothing staged or committed.

## Lessons from earlier features

- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Reply: one JSON object as your agent file says
