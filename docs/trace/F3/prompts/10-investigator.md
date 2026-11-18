# 10 · investigator · F3 · fail-1 · round 1

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD 92de809)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-1 | MUST | Admins add users | Name, email (unique, case-insensitive, else **409**), role `Admin` or `Member`. |
| USER-3 | SHOULD | Deactivate, never delete | A deactivated user can't sign in (401) or make any change (403); their history stays. *Benefit:* utilisation history stays true. |
| RES-1 | MUST | Admins add resources | Name (unique per type), type (`Room`, `Car`, `Catering`, extensible), location, description, and type-specific attributes: rooms have seats and features (screen, VC, whiteboard); cars have seats and a plate. |
| RES-2 | MUST | Admins edit and retire resources | Retiring blocks new bookings; existing future bookings are listed for the admin to cancel or keep. History stays. |
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |
| UX-3 | SHOULD | Reference data is cached in the session | Signed-in user, resources, rules and catering items are held in memory and cleared on any write; availability, bookings and activity are always fetched fresh. No server-side cache. |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |

USER-2 and UX-1 are touched, not owned: keep their existing tests green. UX-2, UX-3 and A11Y-1 are web-side.

## Task

Find the root cause of F3 finding 2 (k = 2). Evidence: `docs/trace/F3/findings/2-evidence.md`. The node's prompts:
`docs/trace/F3/prompts/`. F3/1 (`docs/trace/F3/findings/1.json`) fixed the SPA fallback, and the app now renders
in the UiCheck run, but all 71 tests still fail: the demo sign-in click throws `crypto.randomUUID is not a
function` when the Docker-run browser reaches the app at `http://host.docker.internal:<port>`, so no session is
stored.

Decide where the cause lives: the app (an API that needs a secure context, used on a page served over plain HTTP
from a non-localhost host), the runner (the off-Linux Docker path of e2e C1 reaching the app on a host that isn't a
secure context), or the contract. Weigh what each fix proves: the app runs on live over HTTPS and in CI on Linux
against 127.0.0.1. Name the cause with file and line, kind and layer, the fix in words, and Given/When/Then
criteria a tester can write as failing tests.

The evidence lists other symptoms that may be a second cause: an empty `E2E_SHOTS` still takes shots; 4
`toBeVisible` failures and 5 long timeouts (540 s, 240 s, 120 s) are unexplained. If one of them is a distinct
cause, say so in `notes` with what you found; at most one cause per finding.

Earlier findings and their root-cause keys (reuse a key only for the same cause):
- F0/1: spec · time-active-not-bounded-by-wall-clock-window
- F1/1: harness · stop-hook-status-trim-and-roles-check-noop
- F1/2: harness · screens-preamble-every-snippet-as-bytes-too-large
- F1/3: harness · snippet-cut-last-instance-wins
- F1/4: harness · sink-fullpage-shot-wraps-past-16k
- F1/5: spec · screens-catalogue-and-fixture-gaps-w1
- F1/6: spec · screens-catalogue-and-fixture-gaps-w2
- F1/7: spec · screens-catalogue-and-fixture-gaps-w3
- F1/8: spec · screens-catalogue-and-fixture-gaps-w3
- F2/1: harness · red-gate-demands-guard-tests-fail
- F2/2: brief · red-brief-lists-success-only-for-platform-rules
- F2/3: code · dev-proxy-and-launch-profile-port-mismatch
- F2/4: harness · precommit-hook-has-no-all-mode-ci-scan-noop
- F2/5: harness · qa-start-app-wrong-content-root-no-spa
- F2/6: spec · trace-tool-not-shielded-from-root-central-packages
- F2/7: spec · stop-hook-g1-blames-agent-for-preexisting-dirty-paths
- F3/1: code · spa-fallback-route-catches-static-bundle-files

## Reply: one JSON object as your agent file says
