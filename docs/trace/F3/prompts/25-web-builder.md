# 25 · web-builder · F3 · green-web · round 1 · finding F3/7

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD af7ed55)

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

Green for finding F3/7 (`docs/trace/F3/findings/7.json`, code · web · `forbidden-state-omits-signed-back-to-find-link`).
Read its root cause and `proposed_fix`. On a 403 the admin-resources page has nothing a keyboard can reach: the
signed `docs/design/screens/admin-resources/forbidden.html:33` draws a "Back to find" link (`k-link
k-page-header__back`, arrow-left icon `aria-hidden`, router link to `/find`) at the top of the page header, before the
title row, and the build leaves it out. admin-resource's back link says "Back to resources" (to `/admin/resources`) in
every state, where its signed forbidden page (`docs/design/screens/admin-resource/forbidden.html:33`) says "Back to
find" to `/find`.

- `src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html`: in the 403 state only,
  draw the signed back link in the `page-header` region before the h1, reusing the back-link markup
  `admin-resource.html:53` already uses. Every other state keeps today's header (h1 and "Add a resource", no back
  link). The controls the signed forbidden page leaves out stay out.
- `src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html`: the header's back link
  depends on the state. On a 403 resource read it reads "Back to find" and links to `/find`; otherwise it stays
  "Back to resources" to `/admin/resources`.
- Do not add an app shell, do not make `/find` redirect (the `**` not-found route answers it in F3), and do not
  change any spec, the parity check or the guards. Change only `src/Aries.Bookings.Web/` and no spec file.

Make red commit af7ed55's tests pass:
- `src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.spec.ts`:
  `A11Y-1 · on a 403 the page header has one Back to find link to /find before the h1, and no add controls`
- `src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.spec.ts`:
  `USER-2 · on a 403 the back link reads Back to find and goes to /find, and no Back to resources link is on the page`
  (and keep `USER-2 · in the ready state the back link still reads Back to resources and goes to /admin/resources` green)
- `tests/Aries.Bookings.Web.UiCheck/parity/admin-resources.spec.ts`:
  `USER-2 · admin-resources · forbidden · Enter on Back to find opens /find in the app with no second resource read`
  and the existing `A11Y-1 · admin-resources · axe` (F3-7.2: today it fails only on
  `admin-resources · forbidden · 1440|390 · focus: nothing took focus`).

In `src/Aries.Bookings.Web`: `npx -y -p node@24 npm run lint`, `npx -y -p node@24 npm test` (all pass) and
`npx -y -p node@24 npm run build` exit 0. Then in `tests/Aries.Bookings.Web.UiCheck` (Docker is running):
`npx -y -p node@24 npm run e2e -- --ignore-snapshots --grep "admin-resource"`, all pass. No snapshot file written.
Nothing staged or committed. If the parity check flags the new link in a non-forbidden state, you drew it where the
signed page does not have it.

## Lessons from earlier features

- F3/7 (this node): Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/3 (this node): Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
- F3/2 (this node): Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/1 (this node): Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.
- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says, and quote C9 in any API-side brief, because architecture names no port.
- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.
- F1/7: The third wave with the same gap (F1/5, F1/6): check the catalogue entry and the fixture against every state before the wave, including the shell and the page under an overlay.

## Reply: one JSON object as your agent file says
