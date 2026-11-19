# 35 · web-builder · F3 · green-web · round 1 · after F3/11 (brief fixed) · findings F3/8, F3/10 (opus), F3/11

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD d279a6e)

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

Green on the web side for three findings (`docs/trace/F3/findings/8.json`, `10.json`, `11.json`, all `open`). Read
each one's root cause, `proposed_fix` and acceptance, and the amended contracts: `docs/contracts/api-contract.md`
(C2.8, C8.3), `docs/contracts/web-architecture.md` (C4.3, C7 and its 403 entry) and `docs/contracts/e2e.md` (C1
check 7). Red is committed (e4d1cd6, web); the API is green (d279a6e) and now sends the C2.8 409 words.

- **F3/8:** give the update call its own input type without `type`, separate from the create input, and have
  `ResourcesService.update` take it. `AdminResource.body()` sends no `type` key on a PUT (it may still use the loaded
  resource's type to decide between features and a plate). The create body is unchanged.
- **F3/10** is the same cause as F3/4 a second time; follow the finding's `different_approach`, not one more
  single-string patch. In `admin-resources.html` and `admin-resource.html`, a 403 on the screen's own read shows the
  title "You don’t have access to this." and that screen's own signed line from its `forbidden.html` (web-architecture
  C7), never the API's detail. In `admin-resource.ts`, the client-side name and seats shape messages are the signed
  words of `docs/design/screens/admin-resource/violation.html:51-52`. Every other error the screens show stays the
  API's words, shown verbatim. Do not edit `src/testing/pinned-problems.ts` or any spec.
- **F3/11, corrected brief.** The earlier brief told you to show an empty list when `GET /api/bookings` 404s. That
  was wrong: it hid a failed read, against web-architecture C7 and your own Never list. Instead:
  1. In `ResourcesService.futureBookings`, remove the `catchError` that turns a 404 into an empty page. Every error,
     404 included, reaches the screen as C7's problem, and the retire region shows its existing alert ("The future
     bookings didn’t load.", Try again, trace ID). For a 4xx do not say "The server didn’t answer"; keep that line
     for status 0 and 5xx only.
  2. Ask the API for the set: add `status=Active` to the query, remove the browser-side filter and recount, and show
     the page's items and `totalCount` as the API sends them (C4.3). Leave `from` as it is; F4 settles its format.
  3. `GET /api/bookings` is F4's route, so in F3 it always answers 404. Keep "Retire <name>" reachable under the error
     alert (David ruled this, 2026-11-18). When the list did not load, the confirm dialog says only "New bookings on
     <name> are refused; its history stays." with no count. After retiring, the success state lists the API's own
     `affectedBookings`, as it does today.

Make every test in red commit e4d1cd6 pass, with no spec changed. In `src/Aries.Bookings.Web`:
`npx -y -p node@24 npm run lint`, `npm test` (all pass) and `npm run build` exit 0. Then in
`tests/Aries.Bookings.Web.UiCheck` (Docker is running): `npx -y -p node@24 npm run e2e -- --ignore-snapshots`, all
pass. No snapshot file written. Change only `src/Aries.Bookings.Web/` and no spec file. Nothing staged or committed.

## Lessons from earlier features

- F3/11 (this node): Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F3/10 (this node): Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
- F3/9 (this node): Refuse an admin's write on their own account that removes their admin access (deactivation, Admin to Member) with 422 in Services by comparing the target id with actor.UserId, and pin the detail words in the contract.
- F3/8 (this node): Pin every write route's request body in api-contract C8, check web request bodies with exact equality, and give each edit form one UiCheck save against the real API.
- F3/7 (this node): Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/6 (this node): In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
- F3/5 (this node): Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
- F3/4 (this node): Pin any API detail that a signed screen shows word for word in api-contract, and mock the web's unit tests with the API's real problem body, not invented words.
- F3/3 (this node): Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
- F3/2 (this node): Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.

## Reply: one JSON object as your agent file says
