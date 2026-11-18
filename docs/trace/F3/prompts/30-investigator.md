# 30 · investigator · F3 · fail-1 · round 1

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD f26908a)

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

USER-2 and UX-1 are touched: add web specs where the F3 screens show them.

## Task

Find the root cause of F3 finding 10 (k = 10). Evidence: `docs/trace/F3/findings/10-evidence.md`. Review 1's R2, R3
(P1) and R6 (P2): the duplicate-email and duplicate-name 409 details (`UserService.cs:138`, `ResourceService.cs:159`)
differ from the signed violation pages' words, and some web mocks use words the API never sends. F3/8's
investigator judged this the same cause as F3/4 (key sign-in-401-copy-unpinned-api-detail-diverges-from-signed-screen):
F3/4's fix pinned only the sign-in 401. If you confirm the same key, this finding must carry `different_approach`:
a fix that closes the general gap (every detail a signed variant or screen shows is pinned and sent word for word),
not one more single-message patch. List every such detail in F3's signed screens and fixtures
(`docs/design/fixture/variants/`, `docs/design/screens/{admin-users,admin-resources,admin-resource,sign-in}/`)
against what the API sends today. Name the cause with file and line, kind and layer, the fix in words, and
Given/When/Then criteria.

Earlier root-cause keys in this node (reuse a key only for the same cause): F3/1 code · spa-fallback-route-catches-static-bundle-files; F3/2 spec · e2e-docker-origin-not-secure-context; F3/3 spec · g4-uicheck-run-undefined-empty-e2e-shots-shoots-all; F3/4 spec · sign-in-401-copy-unpinned-api-detail-diverges-from-signed-screen; F3/5 test · tab-check-starts-from-reach-focus-not-top; F3/6 spec · parity-viewport-check-ignores-data-table-scroll-frame; F3/7 code · forbidden-state-omits-signed-back-to-find-link; F3/8 spec · resource-put-body-unpinned-web-sends-type-api-disallows. Earlier nodes' keys: see `docs/trace/F3/prompts/10-investigator.md`.

## Reply: one JSON object as your agent file says
