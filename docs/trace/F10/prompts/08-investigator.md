# 08 · investigator · F10 · fail-1 · round 1

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD 37ad61e)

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

Find the root cause of F10 finding 2 and write it as finding `docs/trace/F10/findings/2.json`.

- Evidence: `docs/trace/F10/findings/2-evidence.md` (the reviewer's R1, P1, round 1, and the api-tester's red receipt
  on the same point). Verdicts: `docs/trace/F10/verdicts/1-reviewer.json`, `docs/trace/F10/verdicts/1-security.json`.
- Prompts so far: `docs/trace/F10/prompts/` (01 red, 02 green, 03 investigator, 04-05 finding 1).
- Files: `tests/postman/aries-bookings.postman_collection.json` (the collection pre-request script and the requests
  carrying a disabled `X-Sign-In-As` header), `tests/postman/README.md`, `docs/contracts/e2e.md` C3.
- Earlier findings in this node: F10/1 `e2e-ci-job-skips-web-build-prerequisites` (spec, e2e C4).
- Decide which is wrong, the collection or e2e C3. Check the api-tester's claim that a folder-level pre-request
  script setting `role` cannot work because Postman runs folder scripts after the collection script, and whether the
  per-role token cache, the 429 back-off and the disabled-header pin are each needed to keep a folder run under the
  10-a-minute demo sign-in limit (api-contract C1.8) and the F3 role-pinned requests correct. Give testable
  Given/When/Then criteria, and a spec fix with an exact quote and new wording if the contract is the one to change.

## Lessons from earlier features

- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Reply: one JSON object as your agent file says
