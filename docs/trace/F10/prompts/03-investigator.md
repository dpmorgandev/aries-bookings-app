# 03 · investigator · F10 · fail-1 · round 1

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD 7ebe2e1)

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

Find the root cause of F10 finding 1 and write it as finding `docs/trace/F10/findings/1.json`.

- Evidence: `docs/trace/F10/findings/1-evidence.md` (source: orchestrator, read while gating green at 7da68b6).
- Prompts so far: `docs/trace/F10/prompts/` (01 red, 02 green).
- Files: `.github/workflows/ci.yml` (job `e2e`), `tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs`,
  `tests/Aries.Bookings.Web.UiCheck/package.json`, `src/Aries.Bookings.Web/package.json`,
  `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs`, `docs/contracts/e2e.md` (C4),
  `docs/contracts/deployment.md` (C7, C8).
- Earlier findings in this node: none. Earlier root_cause_keys in the repo that may relate: F3/2
  `e2e-docker-origin-not-secure-context`, F3/3 `g4-uicheck-run-undefined-empty-e2e-shots-shoots-all`, F2/4
  `precommit-hook-has-no-all-mode-ci-scan-noop`.
- Confirm or refute that the e2e job on GitHub would fail, and check the rest of the e2e job's path the same way:
  what else e2e.mjs needs inside the Playwright container that the job does not provide (the .NET SDK version,
  `dotnet publish`, creating the database as `aries`, the port the app binds, the browser origin). Name each
  distinct cause and give testable Given/When/Then criteria for each, saying which side (layer) fixes it.

## Lessons from earlier features

- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Reply: one JSON object as your agent file says
