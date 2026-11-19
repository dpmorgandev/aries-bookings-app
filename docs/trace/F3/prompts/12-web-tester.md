# 12 · web-tester · F3 · red-web · round 1 · findings F3/2, F3/3

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD 90258d1)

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

Red for findings F3/2 and F3/3 (`docs/trace/F3/findings/2.json`, `3.json`; both `status: open`). Read each
finding's root cause and acceptance in full, and the amended contracts: e2e C1's new "Secure context (F3/2)"
bullet (`docs/contracts/e2e.md`) and testing C10's g4 exception (`docs/contracts/testing.md`). Your scope is
`tests/Aries.Bookings.Web.UiCheck/`. Write each criterion as a test that **fails on HEAD 90258d1 for the reason the
finding names**; change nothing that makes it pass yet (the runner fix is a separate dispatch after this commit).

- **F3-2.1, F3-2.2, F3-2.3** (USER-2, USER-2, USER-3): UiCheck tests on the Docker path (`npm run e2e`, Windows
  host): the page at `/sign-in` reports `isSecureContext` true and `typeof crypto.randomUUID === 'function'`; the
  demo picker's Admin and Member clicks each send exactly one `POST /api/demo-sessions` and store
  `aries.session` within 10 s with no console TypeError; the email form's wrong-password and deactivated-user
  submits each send one `POST /api/sessions`, answer 401 and show the same error summary.
- **F3-2.4** (A11Y-1, adds): with the secure-origin treatment off, the run fails within 60 s with one error naming
  the BASE_URL origin and "not a secure context", not per-test timeouts. Choose a form that a test can drive
  (for example the guard as an exported function the runner calls, tested with Node's test runner against a
  stubbed page, plus the bounded wait in `support/app.ts`); say which form in `notes`.
- **F3-3.1, F3-3.2** (A11Y-1): `E2E_SHOTS` set to `''` or whitespace shoots nothing and writes no snapshot; unset
  or naming the screen shoots it; without an explicit `--update-snapshots` a missing baseline fails and writes no
  file. Unit-level tests of the shot filter and the config are fine; no test may leave a `*-snapshots/` file.
- **F3-3.3** (A11Y-1, adds): `npm run e2e -- --ignore-snapshots` writes no snapshot and `e2e.json` holds an
  `A11Y-1 · <screen> · axe` result for each of sign-in, admin-users, admin-resources, admin-resource, not-found.
  If that already holds on HEAD for every part but the axe results passing, say so in `notes`.

Trait or title each test with its rule as the testing contract says (`'<ID> · '`). Run what you wrote and report
each test's HEAD result. Docker is up. `npm run lint` in the UiCheck folder if it has one. Nothing staged or
committed; no snapshot file created (delete any a run writes, and say so).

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
