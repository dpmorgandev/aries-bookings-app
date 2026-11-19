# 01 · api-tester · F10 · red-api · round 1

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD fbed49e)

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

Red for F10. Read `docs/contracts/deployment.md` (C7, C8, C13, C20, C21), `docs/contracts/e2e.md` (C3, C4) and
`docs/contracts/testing.md`. Today CI on main fails before any job runs: GitHub rejects the e2e job's job-level
`if: ... hashFiles(...)` ("a workflow file issue"). The e2e job also passes no `E2E_DATABASE` to
`tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs` (line 5, 61), which then falls back to `docker run`, and the
Playwright container has no Docker.

- Write failing tests that pin `.github/workflows/ci.yml` to deployment C7 and C8 and e2e C4: triggers only `push`
  to `main` and `workflow_dispatch`; the three jobs; no expression in any job-level `if` uses `hashFiles`; the
  e2e job runs only on pushes to `main`, in the Playwright container with the `postgres:17` service, and gives
  `npm run e2e` an `E2E_DATABASE` that points at that service without a `Database=`. Put them where testing says
  repository checks belong (the Architecture tests, untraited or `Arch`-traited as testing says, since F10 has no
  rule of its own). Report which fail on HEAD.
- Add the node's Postman folder `F10 skeleton live` for the live environment (`tests/postman/live.postman_environment.json`):
  `/health` → 200 `{"status":"ok"}`; the demo picker signs in as Admin and as Member; each lists the 9 seeded
  resources. Names start with the rule or proof they check (`HAND-2 · `, `C20 · `). No password or key.
- QA of F3 saw the F2 and F3 folders get 429s on `POST /api/demo-sessions` (10 a minute, api-contract C1.8) when run
  against a fresh app: 44 to 46 demo sign-ins per F3 run, although e2e C3 says the pre-request script signs in only
  when `token` is empty or near expiry. Find why the collection signs in so often (per-request `role` switches, a
  cleared `token`, a script that ignores the cache) and fix it so a folder run stays under the limit, keeping every
  assertion. Report the demo sign-in count per folder before and after.

`dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0.
Run the new tests with `dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class <class>` and
report each one's HEAD result. Change only tests and Postman; nothing staged or committed.

## Lessons from earlier features

- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Reply: one JSON object as your agent file says
