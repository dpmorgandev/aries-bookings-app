# 01 · api-tester · F4 · red-api · round 1

Node: F4 · Bookings, no double booking, alternatives
Worktree: .claude/worktrees/F4 (HEAD 6973c73)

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

Red on the API side for F4, following `docs/contracts/testing.md` (C1–C8, C10; C6's BOOK-1 rows: database-only,
deterministic race T1a, burst T1b), `docs/contracts/api-contract.md` (C2 errors incl. C2.5 alternatives, C4
evaluation order, C8.3 blocks, C8.4 availability, C8.6 bookings, C9 shapes, C11 Idempotency-Key),
`docs/contracts/data-model.md` (C2 domain types, C4 BOOK-1 in the database, C5 blocks and retirement, C6 tables, C7
booking fields, C8 audit entries) and `docs/contracts/architecture.md` (audit, unit of work, time).

In scope for F4 (C8.6 rows): `GET /api/bookings` (members their own only), `GET /api/bookings/{id}`,
`POST /api/bookings`, `PUT /api/bookings/{id}`, `POST /api/bookings/{id}/cancellation`; C8.4
`GET /api/availability`; C8.3 `POST /api/resources/{id}/blocks` (block lifted by cancellation). Out of scope (later
nodes): check-in (BOOK-7), approval and rejection (CON-9), calendar invite (BOOK-8), `forUserId` (BOOK-10), catering
(RES-4), the CON-1..11 constraints beyond what BOOK-1 and BOOK-2 need. Where a body field belongs to a later node,
leave it out of your tests rather than asserting its behaviour.

- **Domain.Tests:** BOOK-1 overlap at its boundaries (touching intervals do not clash; cancelled bookings do not
  clash; a Block clashes); BOOK-2 (end after start, the 15-minute grid, start not in the past by the test clock);
  BOOK-4 (cancel own, admin cancels any with a reason, twice is refused); BOOK-5 (a change re-checks as new,
  ignoring itself); BOOK-9 alternatives (nearest free slots the same day on the same resource; same-type resources
  meeting seats and features).
- **Services.Tests:** the F4 use cases against hand-written fake ports: create, get, list (BOOK-6 upcoming and past;
  a Member asking for another userId is refused), change, cancel, availability search (RES-3: only free and
  allowed resources), create block (RES-5: clashes listed with `cancelClashes: false`, nothing written; cancelled in
  the same unit of work with `true`); retirement now lists the real affected future bookings (RES-2); each write
  records one activity entry with actor, action, entity, changes, reason and channel in the same unit of work
  (AUDIT-1); idempotent replay and key reuse on both creates (API-5).
- **Api.Tests** (real Postgres): every in-scope route above, each success and each listed failure (400, 401, 403,
  404, 409 BOOK-1 with `alternatives[]` naming the clashing slot, 409 BOOK-4, 422 BOOK-2, 422 BOOK-4 no reason) with
  problem details naming the rule; the three BOOK-1 rows of testing C6 (database-only 23P01, T1a, T1b; T1b is the
  acceptance line); a block covered by the exclusion constraint; a write that fails leaves no activity entry
  (AUDIT-1); the Idempotency-Key behaviour of C11 on `POST /api/bookings` and the blocks POST; response shapes as C9;
  every instant ISO-8601 UTC on the wire (UX-1's API half).
- **Architecture.Tests:** keep the current guards green; extend only where a contract names a new guard for F4.
- **Postman:** a folder `F4 bookings`, request names starting with the rule ID (`BOOK-1 · `), using the collection's
  sign-in path (e2e C3).
- Leave `tests/rule-coverage.pending.txt` alone; the orchestrator removes F4's IDs in the red commit.
- Throwing stubs only where a test needs a type to compile. Every rule test carries `[Trait("Rule", "<ID>")]`.
- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; every Rule-traited test must fail on the stubs. Guards
  may pass; list them in your notes.
- Secrets in tests are generated at run time (`TestSecrets.NewPassword()`), never literals.
- The orchestrator owns csproj, props and package files: a package or reference you need is a `requests[]` item.
- Nothing staged or committed.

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
