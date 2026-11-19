# 11 · investigator · F3 · fail-1 · round 1

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD eb13bc6)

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

Find the root cause of F3 finding 3 (k = 3), the second distinct cause that finding F3/2's notes name
(`docs/trace/F3/findings/2.json`, the paragraph starting "Also: a distinct second cause"). Evidence: the same run,
`docs/trace/F3/findings/2-evidence.md`, section "Also seen": the gate run set `E2E_SHOTS=` empty so as to take no
shots, yet `sign-in · ready` at both widths failed only on `A snapshot doesn't exist … writing actual`, and the run
left an untracked `tests/Aries.Bookings.Web.UiCheck/parity/sign-in.spec.ts-snapshots/` behind.

F3/2 points at `tests/Aries.Bookings.Web.UiCheck/parity.ts:159-160` (an empty value read as unset → every screen
shot), `scripts/e2e.mjs:129` (forwarding the variable into Docker) and `docs/contracts/e2e.md:41` (no value means
"no shots"). Confirm or correct that. Decide what a gate run (/feature g4, before QA has made baselines) should do
with shots versus what QA does (`E2E_SHOTS=<the node's screens> npm run e2e -- --update-snapshots=missing`), and
where the cause lives: the runner, the contract, or the /feature gate command. Name the cause with file and line,
kind and layer, the fix in words, and Given/When/Then criteria a tester can write as failing tests. Do not
re-investigate the secure-context cause; that is F3/2.

Earlier findings and their root-cause keys (reuse a key only for the same cause):
- F2/5: harness · qa-start-app-wrong-content-root-no-spa
- F2/7: spec · stop-hook-g1-blames-agent-for-preexisting-dirty-paths
- F3/1: code · spa-fallback-route-catches-static-bundle-files
- F3/2: spec · e2e-docker-origin-not-secure-context
- F1/1–F1/8, F2/1–F2/6, F0/1: see `docs/trace/F3/prompts/10-investigator.md`

## Reply: one JSON object as your agent file says
