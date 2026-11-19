# 49 · security · F3 · review · round 5

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD adf437f)
head_sha: adf437f30ae3bd7cd26e370b5584c988d7d3050c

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

Review packet: docs/trace/F3/packet-5.md (the diff main...HEAD, the commit log with trailers, gates.log, the rule
rows). Round 5. Judge the diff against your checklist (OWASP API Security Top 10 2023, web security, secrets in the
diff, raw SQL). F3 adds admin-only user and resource writes, so object- and function-level authorisation (API1,
API5), mass assignment through the create and edit bodies (API3), and the Idempotency-Key store (API-5) are in scope.
Write the verdict as your agent file says, with `head_sha` above.

## Reply: one JSON object as your agent file says
