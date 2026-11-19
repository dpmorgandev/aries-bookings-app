# 09 · api-tester · F10 · red-api · round 2 (finding F10/2)

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD 8e55e39)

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

Finding `docs/trace/F10/findings/2.json`. On David's yes, e2e C3 (`docs/contracts/e2e.md`) was changed in 8e55e39 to
describe the collection's sign-in as it is; the collection needs no behaviour change.

1. Write criterion F10-2.4 as a repository check in `tests/Aries.Bookings.Architecture.Tests/` (a new class, untraited
   like `CiWorkflowTests`): read `tests/postman/aries-bookings.postman_collection.json` and `docs/contracts/e2e.md`.
   Every key in the collection's top-level `variable` array is named in e2e C3; every `X-Sign-In-As` header anywhere in
   the collection is disabled and has the value `Admin` or `Member`; no folder's pre-request script sets `role`. It
   should pass on HEAD, since the contract change landed first. Prove each of its checks bites: point it, temporarily,
   at a copy of the collection with an extra variable, an enabled `X-Sign-In-As`, and a folder script that sets
   `role`, and report that each fails; then delete the copy.
2. Reviewer P2 R3 (`docs/trace/F10/verdicts/1-reviewer.json`): `AssertStepsInOrder` in `CiWorkflowTests.cs` says "in
   deployment C8's order" for every job, but e2e C4 owns the e2e job's steps. Make the message name the right contract
   item per job. Change no assertion.

Criteria F10-2.1 to F10-2.3 are newman runs against a local app; the orchestrator records them at QA. Do not write
them as tests here.

Run `dotnet run --project tests/Aries.Bookings.Architecture.Tests` and report each new test's result.
`dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0.
Change only Architecture test files; nothing staged or committed.

## Lessons from earlier features

- F10/2: When a fix changes how a tool works beyond what its contract says, offer the contract change to David before review, and check any script-order assumption against the tool's documented run order.
- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Reply: one JSON object as your agent file says
