# 25 · web-tester · F4 · fail-1 findings 4, 5, 6 · round 1

Node: F4 · Bookings, no double booking, alternatives
Worktree: .claude/worktrees/F4 (HEAD 02fede2)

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

Touched (already built, extended here): RES-2 (retirement's `affectedBookings` now real), AUDIT-1 (every booking
write and block records one entry in the same unit of work), UX-2 (web), API-5 (Idempotency-Key on the new creates).

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| RES-2 | MUST | Admins edit and retire resources | Retiring blocks new bookings; existing future bookings are listed for the admin to cancel or keep. History stays. |
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |

## Acceptance

- Two concurrent creates on one slot: exactly one 201, one 409 (real Postgres).
- The kit's date-field shows and takes dd/mm/yyyy, and its time-field 24-hour time, under an en-US browser locale
  (web side; not yours).

## Task

FAIL-1 red/test round for three findings, David's ruling 2026-11-19 ("Proceed with recommendations", recorded in
`docs/plans/build.plan.md` §Rulings with the F4/5 correction). Read each finding JSON.

1. **F4/4** (`docs/trace/F4/findings/4.json`, criterion F4-4.4, effect changes). Update the admin-resource Vitest
   (`src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.spec.ts`, the retire-preview
   request check) so the one GET /api/bookings has params exactly `{resourceId, status: 'Active,Pending', from:
   '2026-11-23', sort: 'start', pageSize: '100'}`, exact equality (lesson F3/8). It must fail on HEAD (HEAD sends
   `Active`). The UiCheck retire-preview test stays unchanged (F4-4.5).
2. **F4/5** (`docs/trace/F4/findings/5.json`, criteria F4-5.1–F4-5.3, kind brief). In
   `tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts`, change only the `cancelled` reach: the past list's
   page-2 read still goes to the real seeded API; before the page sees it, fill each item's `catering`, and nothing
   else, from seed.json's row of the same id, with the mapping `support/bookings.ts` `apiBookingOf` already uses.
   Assert the item ids in order (740, 717, 698, 813, 688) and that every other field and totalCount are the API's
   own (F4-5.2). Comment at the reach: F4's API sends catering null by David's ruling of 2026-11-19; the node that
   seeds catering removes this fill. The BOOK-4 cancelled-Retrospective test keeps reading the unfilled API (F4-5.3).
3. **F4/6** (`docs/trace/F4/findings/6.json`; ruled: the app-shell is a new node before F5, and F4 leaves the
   my-bookings `loading` focus line to it). In the A11Y-1 axe test, leave out only the line
   `my-bookings · loading · <width> · focus: nothing took focus`, by an explicit, named exception in the spec (not a
   change to `support/app.ts`'s check for any other screen or state), with a comment citing F4/6 and David's ruling.
   Every other axe and focus check of that state still runs.

Run `npm test` in `src/Aries.Bookings.Web` (the F4-4.4 spec fails, the rest pass), and in
`tests/Aries.Bookings.Web.UiCheck` `npx -y -p node@24 npm run e2e -- --ignore-snapshots --grep "my-bookings"`
(the cancelled states and the axe test pass against HEAD's API). Say the counts. Nothing staged or committed.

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
