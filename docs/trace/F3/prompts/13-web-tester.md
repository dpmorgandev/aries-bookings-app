# 13 · web-tester · F3 · green-web · round 1 · findings F3/2, F3/3

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD 8c055ec)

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

Green for findings F3/2 and F3/3: the runner fix. Builders cannot write under `tests/Aries.Bookings.Web.UiCheck/`,
so this green step is yours. Make the 14 failing tests of red commit 8c055ec pass, and keep its 3 shot-filter guards
green. The tests are in `parity/sign-in.spec.ts` (the 5 USER-2/USER-3 sign-in tests) and `runner/runner.spec.ts`.
Read the findings' proposed fixes (`docs/trace/F3/findings/2.json`, `3.json`) and the amended e2e C1 and testing
C10, and check them rather than take them on trust.

- `support/secure-context.ts`: `secureOriginArgs(baseUrl)` and `assertSecureContext(page)` as your red notes say.
- `playwright.config.ts`: `secureOriginArgs(process.env.BASE_URL)` in `use.launchOptions.args`; `updateSnapshots:
  'none'` unless the command line asks; the guard runs once before any test (a `globalSetup` or the first sign-in),
  so an insecure origin fails the run within 60 s with one error.
- `support/app.ts`: `waitForStoredSession(page, role, 10_000)` replaces the unbounded wait in `signInThroughPicker`.
- `parity.ts`: `shotWanted` reads a set-but-empty or whitespace `E2E_SHOTS` as no screens; unset stays every screen.

Change nothing under `src/`: the app's use of `crypto.randomUUID` stays (web-architecture C5a). Prove it on the
Docker path: `npx -y -p node@24 node scripts/e2e.mjs runner/ parity/sign-in.spec.ts --grep-invert "· (1440|390|axe)$"`
passes 17 of 17. Then run the whole suite on the Docker path with no shots, `E2E_SHOTS= npx -y -p node@24 node
scripts/e2e.mjs`, and report its pass and fail counts, with the first error of each remaining failure: those are the
parity and axe results the gate will meet, and are not yours to fix in this step unless the runner causes them. If
the switch has no effect in the image's Chromium, use the finding's other mechanism (a loopback port forward inside
the container) and say so. Write no snapshot file (delete any a run leaves, and say so). Nothing staged or committed.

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
