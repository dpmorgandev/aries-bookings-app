# 28 · investigator · F3 · fail-1 · round 1

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD dd92279)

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

Find the root cause of F3 finding 8 (k = 8). Evidence: `docs/trace/F3/findings/8-evidence.md`. The blind review of
round 1 (`docs/trace/F3/verdicts/1-reviewer.json`) is FAIL with one P0 and four P1 findings; security passed.

- R1 (P0, RES-2): `admin-resource.ts:191` is said to send `type` in the PUT body, which `UpdateResourceRequest` does
  not have, so under `UnmappedMemberHandling.Disallow` every edit from the screen is a 400; the Vitest at
  `admin-resource.spec.ts:126` uses `toMatchObject` and no UiCheck test saves an edit.
- R2, R3 (P1, USER-1, RES-1): the 409 details in `UserService.cs:138` and `ResourceService.cs:159` are said to differ
  from the signed violation pages' words; R6 (P2) says the web specs mock invented problem words. Compare with
  F3/4's cause and fix.
- R4 (P1, RES-2): `resources.service.ts:104` is said to filter and count future bookings in the browser, send `from`
  as a browser-clock instant, and turn a 404 into "0 future bookings affected".
- R5 (P1, UX-1): the retire impact list shows dates and times with no `UX-1 · ` web or UiCheck test.

Confirm or correct each against the code, the contracts and the signed screens. They look like distinct causes:
write this finding for the most severe confirmed cause (R1 unless it does not hold), and name every other distinct
confirmed cause in your notes, one line each, so it can be dispatched as its own finding. Say whether R2/R3 is the
same cause as F3/4 (reuse its key only if so). Name the cause with file and line, kind and layer, the fix in words,
and Given/When/Then criteria.

Earlier root-cause keys in this node (reuse a key only for the same cause): F3/1 code · spa-fallback-route-catches-static-bundle-files; F3/2 spec · e2e-docker-origin-not-secure-context; F3/3 spec · g4-uicheck-run-undefined-empty-e2e-shots-shoots-all; F3/4 spec · sign-in-401-copy-unpinned-api-detail-diverges-from-signed-screen; F3/5 test · tab-check-starts-from-reach-focus-not-top; F3/6 spec · parity-viewport-check-ignores-data-table-scroll-frame; F3/7 code · forbidden-state-omits-signed-back-to-find-link. Earlier nodes' keys: see `docs/trace/F3/prompts/10-investigator.md`.

## Reply: one JSON object as your agent file says
