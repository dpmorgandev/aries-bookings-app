# 18 · web-tester · F3 · red-web · round 1 · findings F3/6, F3/4 (web)

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD dddb03b)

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

## Acceptance

- Every write in F3 records an AUDIT-1 entry in the same transaction.
- The one en-GB time helper shows dd/mm/yyyy and 24-hour time under an en-US browser locale.
- Every write control is disabled and busy while in flight; the list shows the new row only after the server
  confirms.
- The signed-in user and the resources list are cached in the session and cleared on any write.
- `POST /api/users` and `POST /api/resources`: the same `Idempotency-Key` and body returns the first response; a
  different body is 422 `idempotency-key-reused`.
- The UI check's axe pass (WCAG 2.2 AA) is clean on every F3 screen.

## Task

Red for findings F3/6 and F3/4 (web side). Both are `status: open` after David's "yes to all"; read each finding
(`docs/trace/F3/findings/6.json`, `4.json`) and the amended contracts: e2e C1 check 4 (`docs/contracts/e2e.md`),
api-contract C3.5 and web-architecture C7's new "401 on sign-in" entry. Write each criterion as a test that fails
on HEAD dddb03b for the finding's reason. Change nothing that makes them pass.

1. **F3/6** (`tests/Aries.Bookings.Web.UiCheck/`): F3-6.3 and F3-6.4 as `page.setContent` probe tests of parity.ts's
   check 4 helper (export the helper as a seam if needed, behaviour unchanged): a button clipped by an
   `overflow-x: hidden` region still fails "ends inside the viewport width"; a button in the last column of a
   600 px table inside an `overflow-x: auto` frame passes and ends inside the frame and 0–390 px; the same table
   with `overflow-x: visible` fails expectParity on "no sideways scroll". F3-6.1 and F3-6.2 are the existing
   `admin-users · ready|busy|success|confirm|deactivated · 390` parity tests, failing for this cause; say so.
2. **F3/4, web** (`src/Aries.Bookings.Web/`, Vitest): the sign-in spec's 401 fixture at
   `features/sign-in/sign-in/sign-in.spec.ts:18` uses words the API never sends. Make it the real body
   (`type /problems/unauthenticated`, title "Not signed in", `ruleId USER-2`, detail "Email or password not
   recognised", a `traceId`). Add a spec that a 401 from `POST /api/sessions` shows that detail as the summary title
   and the line "Check your email and password, then sign in again", and **no** trace ID; it fails on HEAD
   (`sign-in.html:95-97` shows the trace ID). F3-4.3 is the existing UiCheck error-copy pair in
   `parity/sign-in.spec.ts`; check its assertions fit the amended contracts (exact title text, same words for both
   cases) and tighten them if they don't, still failing on HEAD.

Run: in the UiCheck folder `npx -y -p node@24 node scripts/e2e.mjs runner/ parity/sign-in.spec.ts parity/admin-users.spec.ts --grep-invert "axe$"`;
in `src/Aries.Bookings.Web` `npx -y -p node@24 npm test` and `npx -y -p node@24 npm run lint`. Report each new or
changed test's HEAD result. No snapshot file written. Nothing staged or committed.

## Lessons from earlier features

- F3/3 (this node): Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
- F3/2 (this node): Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/1 (this node): Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.
- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says, and quote C9 in any API-side brief, because architecture names no port.
- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.
- F1/7: The third wave with the same gap (F1/5, F1/6): check the catalogue entry and the fixture against every state before the wave, including the shell and the page under an overlay.

## Reply: one JSON object as your agent file says
