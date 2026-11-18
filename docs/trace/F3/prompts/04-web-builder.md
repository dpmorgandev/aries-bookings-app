# 04 · web-builder · F3 · green-web · round 1

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD b870525)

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

Green on the Angular side for F3: the five screens sign-in, admin-users, admin-resources, admin-resource and
not-found, built from the kit (`src/app/kit/` CSS and the snippets under `docs/design/stylekit/components/`) and
each signed `docs/design/screens/<id>/screen.json` with its state pages, wired to the API built in b870525. Follow
web-architecture (C2–C7, C5a), design-system and screens contracts.

Make every spec in red commit 9b68d42 pass and replace every throwing shell under `src/Aries.Bookings.Web/src/app`:
142 rule-titled Vitest specs plus 6 untitled problem specs (`git show 9b68d42 --stat`). `npm run build`, `npm run
lint` and `npm test` in `src/Aries.Bookings.Web` must exit 0; run them as `npx -y -p node@24 npm …`. Each screen's
markup must also satisfy the UiCheck parity specs in `tests/Aries.Bookings.Web.UiCheck/parity/` (regions with
`data-region`, `data-req`, `data-comp` in screen.json's order, the fixture text, the axe pass). They can't run yet
(their packages wait on David), so read them and build to them.

The web-tester's notes, for you to check against the specs, not to take on trust:
- `app.config.spec.ts` and `app.routes.spec.ts` run against `appConfig.providers`: wire
  `provideHttpClient(withInterceptors([...]))` with the auth, idempotency, cache and error interceptors, an
  `X-Client: web` header on every `/api` call (AUDIT-1 channel, api-contract C3.6) and `withComponentInputBinding()`.
- Admin routes use `authGuard` and `roleGuard('Admin')`. A Member is sent to the not-found page's forbidden state
  with a message naming the path (the signed screen; see the open question below).
- The retire region's preview lists a resource's future bookings, but `GET /api/bookings` is F4's. The spec
  answers `GET /api/bookings?resourceId=<id>`; make that read, and show an empty list when it 404s.
- The signed add-resource form has no description field, but the API takes one: send `''`.
- Kit Angular components (icon, field, error-summary, violation-list, confirm-dialog) don't exist; build the screens
  from the kit's CSS classes and snippets. Don't edit `src/app/kit/**`; a kit change is a `requests[]` item.
- Busy is the native `disabled` plus `aria-busy="true"` on the control.

Open questions David has not ruled on yet; build as the specs have them: the Member-on-admin message (specs follow
the signed screen), and whether a deactivation reason is required (specs ask for a reason; the API keeps it
optional).

`package.json`, lockfiles, `angular.json`, tsconfig and eslint config are the orchestrator's: a change is a
`requests[]` item. No secret in any file. List refactor candidates in your JSON if you see any.

## Lessons from earlier features

- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says, and quote C9 in any API-side brief, because architecture names no port.
- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.
- F1/7: The third wave with the same gap (F1/5, F1/6): check the catalogue entry and the fixture against every state before the wave, including the shell and the page under an overlay.

## Reply: one JSON object as your agent file says
