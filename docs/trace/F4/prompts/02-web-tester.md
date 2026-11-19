# 02 · web-tester · F4 · red-web · round 1

Node: F4 · Bookings, no double booking, alternatives
Worktree: .claude/worktrees/F4 (HEAD 016eaf5)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-1 | MUST | No double booking | Two active bookings on the same resource may not overlap (including CON-7 buffers). Checked in the domain **and enforced by the database** (Postgres exclusion constraint on resource + time range, active bookings only), so two simultaneous requests can't both succeed. A clash returns **409** naming the conflicting slot. |
| BOOK-2 | MUST | Valid interval | End after start, both on a 15-minute grid, start not in the past. Else 422. |
| BOOK-4 | MUST | Cancel | The booker cancels their own; an admin cancels any, with a reason. A cancelled booking frees its slot and stays in history. Cancelling twice → 409. |
| BOOK-5 | SHOULD | Change a booking | Reschedule or change attendees; all rules re-checked as if new, ignoring the booking itself. |
| BOOK-6 | MUST | My bookings | A user sees their upcoming and past bookings. |
| BOOK-9 | MUST | Alternatives on a clash (N1) | A 409 (BOOK-1) or a 422 that a nearby slot or similar resource would avoid comes back with `alternatives[]`: the nearest free slots on the same resource that day, and free resources of the same type that meet the seats and features asked for (RES-3's search). The UI offers them as one-click bookings. *Benefit:* a refusal becomes a booking. |
| RES-3 | MUST | Users find a resource by need and time | Search by type, time slot, seats and features; results show only resources **free and allowed** for that slot. *Benefit:* the user's question is "what can I have at 2pm", not "is room 3 free". |
| RES-5 | MUST | Maintenance blocks (N3) | Admins close a resource for a period, with a reason. A block is stored as a booking of kind `Block`, so BOOK-1's exclusion constraint covers it with no extra code; future bookings that clash are listed for the admin first, and creating the block cancels them in the same transaction with the block's reason (ruled Q6, 2026-11-17). *Benefit:* nobody books a room being refitted or a car in for service. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |

Touched: RES-2 (retirement's affected bookings now listed), AUDIT-1, UX-2, API-5.

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| RES-2 | MUST | Admins edit and retire resources | Retiring blocks new bookings; existing future bookings are listed for the admin to cancel or keep. History stays. |
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |

## Acceptance

- Two concurrent creates on one slot: exactly one 201, one 409 (real Postgres) (API side; done in red api).
- The kit's date-field shows and takes dd/mm/yyyy, and its time-field 24-hour time, under an en-US browser locale.

## Task

Red on the Angular side for F4, following `docs/contracts/testing.md` (C9, C10), `docs/contracts/e2e.md` (C1 parity,
pixel baselines, axe; C2 naming), `docs/contracts/web-architecture.md` (C2–C7, C5a, C11), `docs/contracts/screens.md`,
`docs/contracts/design-system.md` (the kit's date-field and time-field) and the signed screens.

- **Screens and regions in scope** (DAG `regions_in_scope`): find, book, my-bookings, booking, admin-resource.
  Regions: search-form, results, booking-form, clash-panel, success, booking-list, booking-detail, change-form,
  cancel, resource-form, retire, block. Each screen's signed `docs/design/screens/<id>/screen.json` lists its states,
  regions, `req` tags, components and fixture fields; `docs/design/fixture/` holds the seed. Several states and
  regions belong to later nodes (for example nudge, pending, out-of-hours, catering, book-for, released, check-in,
  calendar-invite, constraints, constraint-preview, utilisation-summary, history-link): take a state into F4 only when
  its `req` tags are F4's rules or touches (or it is a structural state such as ready, loading, empty, error, busy);
  for a later-node region, check its presence only as screen.json lists it, and nothing more. Name in your notes
  which states you took and which you left, and why.
- **admin-resource** already has F3's parity spec: extend it with the `block` region's behaviour (RES-5: clashes
  listed first, then cancel-and-block) and retire's affected bookings list (RES-2), without changing F3's existing
  tests or baselines.
- **Parity specs:** `parity/<screen>.spec.ts` for find, book, my-bookings and booking, one test per state × width
  titled `<screen> · <state> · <width>`, reaching each state on the seeded app, calling `expectParity`, ending with
  the `toHaveScreenshot` call e2e C1 names; one `A11Y-1 · <screen> · axe` test per new screen. Reach busy states with
  `support/app.ts` `hold()` (held requests go to a sink, never the API: bug1).
- **e2e journeys** under `journeys/`: a Member finds a room, books it, sees it in my bookings, changes it and cancels
  it; a clash offers alternatives and one click books one (BOOK-9); against the real API.
- **Vitest specs** beside the code in `src/Aries.Bookings.Web`: the kit's date-field shows and takes dd/mm/yyyy and
  the time-field 24-hour time under an en-US locale and Europe/London across a clock change (UX-1, the acceptance
  line); every F4 write control is `disabled` with `aria-busy="true"` in flight, sends once on a double click, and
  the screen shows the new state only after the server's 2xx (UX-2); `Idempotency-Key` sent on `POST /api/bookings`
  and the blocks POST and reused on a retry (API-5, C5a); a 409 BOOK-1 shows the clashing slot and the
  `alternatives[]` as one-click bookings (BOOK-9); problem details reach the user labelled, naming the rule (BOOK-2
  422, BOOK-4 409/422, RES-2 422); request bodies checked with exact equality against api-contract C8.3, C8.4, C8.6
  (F3/8); mocks use the API's real problem bodies (F3/4).
- The API side is red (commit 016eaf5); read routes and shapes from api-contract C2.5, C8.3, C8.4, C8.6, C9, C11. The
  red api's 409 BOOK-1 body: `conflict{start,end}` and `alternatives[]` of `{kind: SameResourceOtherTime |
  OtherResourceSameTime, resourceId, resourceName, start, end, seats}`; a block with `cancelClashes: false` is 409
  BOOK-1 with `clashingBookings[]`.
- Every test title for a rule starts `<ID> · `. Throwing shells only: components, services and routes a spec needs to
  compile, with no behaviour.
- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` must exit 0; `npm test` must show each new rule spec
  failing. Run web commands as `npx -y -p node@24 npm …`. Run the new UiCheck specs once with
  `npx -y -p node@24 npm run e2e -- --ignore-snapshots <paths>` and report them failing; never write a baseline.
- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.
- No secrets or passwords as literals. Nothing staged or committed.

## Lessons from earlier features

- F3/8: Pin every write route's request body in api-contract C8, check web request bodies with exact equality, and give each edit form one UiCheck save against the real API.
- F3/9: Refuse an admin's write on their own account that removes their admin access (deactivation, Admin to Member) with 422 in Services by comparing the target id with actor.UserId, and pin the detail words in the contract.
- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
- F3/4: Pin any API detail that a signed screen shows word for word in api-contract, and mock the web's unit tests with the API's real problem body, not invented words.
- F3/14: Map the empty ModelState key (an empty or null body) to the root path `$`, count it as a refused body so `request` is dropped, and test 400 keys with a raw empty body and a literal null as well as with objects.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/13: Build every 400 through the one Api/Errors/ValidationProblems.cs factory (errors{} keyed `$.<camelCase>` for body fields, wire names for query and header), and assert the exact errors{} key set, never a case-insensitive substring.
- F3/12: When a fix adds or removes a status on a route, brief the tester to update the C10.2 OpenAPI route-table test and the builder to update that action's [ProducesResponseType] list (C7) in the same round.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.

## Reply: one JSON object as your agent file says
