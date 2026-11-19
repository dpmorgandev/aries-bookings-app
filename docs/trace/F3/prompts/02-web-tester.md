# 02 · web-tester · F3 · red-web · round 1

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD 8c1f028)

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

Red on the Angular side for F3, following docs/contracts/testing.md (C1–C8, C10), e2e.md C1 (parity, pixel
baselines, axe) and C2, web-architecture.md (C2–C7, C5a, C11), screens.md and the signed screens.

- **Screens and regions in scope** (DAG `regions_in_scope`): sign-in, admin-users, admin-resources,
  admin-resource, not-found. Regions: demo-picker, sign-in-form, user-table, add-user, deactivate,
  resource-table, add-resource, resource-form, retire, block, message. Each screen's signed
  `docs/design/screens/<id>/screen.json` lists its states, regions, `req` tags, components and fixture fields;
  `docs/design/fixture/` holds the seed. `block` is drawn on admin-resource, but its behaviour (RES-5) is a later
  node: check the region's presence as screen.json lists it for F3's states, and nothing more.
- **UiCheck project** (first UI node, so it does not exist yet): `tests/Aries.Bookings.Web.UiCheck/` exactly as e2e
  C1 says (`playwright.config.ts`, `parity.ts` with `expectParity` and its own en-GB formatter, the `npm run e2e`
  script that builds and starts the app once). `package.json` and the lockfile are the orchestrator's: put
  `@playwright/test` 1.65.1 and `@axe-core/playwright` 4.14.0 (and anything else) in `requests[]` with the exact
  `package.json` you need, and write the specs against them.
- **Parity specs:** `parity/<screen>.spec.ts` for each of the five screens, one test per state × width titled
  `<screen> · <state> · <width>`, each reaching the state on the seeded app, calling `expectParity`, and ending with
  the `toHaveScreenshot` call e2e C1 names. One `A11Y-1 · <screen> · axe` test per screen as C1 describes.
- **Vitest specs** (`*.spec.ts` beside the code, in `src/Aries.Bookings.Web`): the one en-GB time helper gives
  dd/mm/yyyy and 24-hour time under an en-US locale and Europe/London across a clock change (UX-1); every F3 write
  control is `disabled` with `aria-busy="true"` while in flight, sends once on a double click, and the list shows
  the new row only after the server's 2xx, never on a refusal (UX-2); the signed-in user and the resources list are
  cached in the session and cleared on any write (UX-3); `Idempotency-Key` is sent on `POST /api/users` and `POST
  /api/resources` and reused on a retry of the same write (API-5, web-architecture C5a); problem details reach the
  user labelled, naming the rule (USER-1 409, RES-1 409/422, USER-3, RES-2 409); the admin routes are guarded for a
  Member (USER-2); the not-found page for an unknown route and an unknown id.
- Every test title for a rule starts `<ID> · ` (e.g. `UX-2 · add user button is busy while in flight`).
- Throwing shells only: components, services and routes a spec needs to compile, with no behaviour.
- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` must exit 0; `npm test` must show each new
  rule spec failing. Run the web commands as `npx -y -p node@24 npm …`. The UiCheck specs can't run until the
  packages are installed; say so in your notes, don't install them.
- The API side is done (commit 8c1f028): read the routes and shapes from api-contract C8.2, C8.3, C9 and C11.
- No secrets or passwords as literals; the demo picker signs in without one.
- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.

## Lessons from earlier features

- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says, and quote C9 in any API-side brief, because architecture names no port.
- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.
- F1/7: The third wave with the same gap (F1/5, F1/6): check the catalogue entry and the fixture against every state before the wave, including the shell and the page under an overlay.

## Reply: one JSON object as your agent file says
