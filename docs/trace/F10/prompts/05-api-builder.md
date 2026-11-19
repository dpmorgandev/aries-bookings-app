# 05 · api-builder · F10 · green-api · round 1 (finding F10/1)

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD 5d68a87)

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

Green for finding `docs/trace/F10/findings/1.json` (read its `proposed_fix`). Change only `.github/workflows/ci.yml`,
per `docs/contracts/e2e.md` C4 as changed in f4a5707: in job `e2e`, after `actions/setup-dotnet` and before the UiCheck
`npm ci`, add an `actions/setup-node` step with `node-version-file: .nvmrc`, then `npm ci` with
`working-directory: src/Aries.Bookings.Web`. npm caching on both lockfiles is your call. Leave the job-level `if`,
the container, the service, `E2E_DATABASE` and the upload step as they are; do not set `E2E_SKIP_BUILD`.

Failing tests to turn: `E2e_job_installs_the_web_folder_packages_after_checkout_and_before_npm_run_e2e` and
`E2e_job_sets_up_node_from_nvmrc_before_the_web_folder_install_and_npm_run_e2e` in
`tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs`. Run
`dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class "*CiWorkflowTests"` (18/18) and the
whole Architecture project. Nothing else changes; nothing staged or committed.

## Lessons from earlier features

- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Reply: one JSON object as your agent file says
