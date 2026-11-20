# 05 · api-builder · F5 · green-api · round 1

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 79ce5a1)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| CON-1 | MUST | Maximum duration | e.g. rooms 4 h, cars 3 days. |
| CON-2 | MUST | Minimum notice (lead time) | e.g. catering 24 h before the room booking starts. |
| CON-3 | MUST | Booking horizon | No booking further ahead than N days (e.g. 60). |
| CON-4 | MUST | Availability window | Days of the week and hours the resource can be booked (e.g. rooms Mon–Fri 08:00–19:00). Outside → 422. |
| CON-5 | MUST | Capacity | Attendees ≤ seats (rooms, cars). |
| CON-6 | SHOULD | Who may book | Restrict to roles or flagged users (e.g. cars need a "driver" flag). *Benefit:* compliance without manual checks. |
| CON-7 | SHOULD | Buffer between bookings | e.g. a car needs 30 min turnaround. The buffer counts in the overlap check (BOOK-1). |
| CON-8 | SHOULD | Booking-level quota (a constraint "on bookings") | Max active future bookings per user per resource type (e.g. 2 cars), **guarded in the database** so two simultaneous requests can't leave a user over the quota (ruled Q14, 2026-11-17). *Benefit:* stops hoarding. |
| CON-10 | MUST | Rules shown before you submit (N2) | While choosing a resource and slot, the UI shows the constraints that apply in plain words ("max 4 h · book 24 h ahead · Mon–Fri 08:00–19:00"), read from the same typed constraints the domain checks. *Benefit:* the user avoids the error instead of being told about it. |
| BOOK-3 | MUST | All constraints apply | CON-1..8 checked on create and on change; every violation listed. |
| RES-4 | MUST | How catering is modelled | **Ruled D2 (2026-11-17):** catering is an **add-on to a room booking** (headcount, menu item, notes), not a time-exclusive resource. Admins manage the catering menu items. It has its own notice rule (CON-2, e.g. 24 h before the meeting starts), headcount ≤ the room's seats (CON-5), and it is cancelled with its room booking. *Benefit:* matches how offices order food, and adds a second kind of rule beyond "no overlaps". |

Cuttable in this node, built because nothing is cut (the cut checkpoint fits):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| CON-9 | COULD | Requires approval | Booking starts `Pending`; an admin approves or rejects. Pending bookings hold the slot. |
| CON-11 | COULD | Preview a constraint change (N4) | Before an admin saves a tightened constraint, list the future active bookings it would break; the admin saves anyway (they stand) or cancels the change. *Benefit:* policy changes are safe, and constraints visibly apply to existing bookings, not only new ones. |
| BOOK-10 | COULD | Book on behalf of someone (N6) | An admin books for another user. The booking records who it is **for** (rules such as CON-5, CON-6, CON-8 apply to them) and who **made** it. *Benefit:* matches how PAs and office managers work. |

Touched (already built, extended here): RES-3 (availability now drops resources a CON rule refuses), BOOK-1 (CON-7
buffer enters the range), BOOK-5 (a change re-checks every constraint), AUDIT-1 (constraint, catering-item and
catering-order writes), UX-3 (web).

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| RES-3 | MUST | Users find a resource by need and time | Search by type, time slot, seats and features; results show only resources **free and allowed** for that slot. *Benefit:* the user's question is "what can I have at 2pm", not "is room 3 free". |
| BOOK-1 | MUST | No double booking | Two active bookings on the same resource may not overlap (including CON-7 buffers). Checked in the domain **and enforced by the database** (Postgres exclusion constraint on resource + time range, active bookings only), so two simultaneous requests can't both succeed. A clash returns **409** naming the conflicting slot. |
| BOOK-5 | SHOULD | Change a booking | Reschedule or change attendees; all rules re-checked as if new, ignoring the booking itself. |
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |

## Acceptance

- One 422 lists every violated constraint (BOOK-3: a booking breaking CON-1 and CON-4 at once returns both in
  `violations[]`).
- CON-10's text is read from the same typed constraints the domain checks (`GET /api/resources/{id}/rules`, the type
  rules route and the availability results' `rules` come from `ConstraintSet.Describe()`, never a second copy).

## Task

Green on the API side for F5, outside-in in one dispatch: domain → services → persistence → api, per
`docs/contracts/architecture.md` (audit, unit of work, idempotency, time), `docs/contracts/api-contract.md` (C2 incl.
C2.4, C2.5 and the C2.8 rows David pinned on 2026-11-20; C4 status table, with CON-9 and RES-4 state conflicts as
409; C8.3 catering items, a retirement's reason optional; C8.4 availability; C8.5 every route incl. the two
type-level routes; C8.6 `catering`, `forUserId`, approval and rejection; C9 shapes; C11), `docs/contracts/data-model.md`
(C2 types; C3 typed constraints and the effective set; C4 buffers in BOOK-1's range; C6 tables; C7 booking fields
and CON-8 in the database; C8 audit actions; the seed's type defaults, constraint rows and catering items) and testing
C5–C6.

Make every test in the red commits pass (`63bbdeb` and `936cd2e`; `git show <sha> --stat` lists the files): 267
Rule-traited tests across Domain.Tests, Services.Tests and Api.Tests. Replace every `NotImplementedException` under
`src/Aries.Bookings.{Domain,Services,Persistence,Api}`. The existing tests (Domain 116, Services 152, Api 378) and
Architecture.Tests 37/37 must stay green. F5 has `migrations: true` and owns this node's migration: add one with
`dotnet ef migrations add <Name> --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api`
for the `constraints`, `catering_items` and `catering_orders` tables and the booking columns data-model C6 names;
the buffer enters BOOK-1's exclusion range through `occupied_until` (C4). CON-8's database guard is the for-user's
`users` row locked `FOR UPDATE` in the create and change transaction (C7).

Run tests with `dotnet run --project tests/<project> -- --filter-trait "Rule=<ID>"` (or `--filter-class`); plain
`dotnet test` with a directory is a usage error on this SDK. Api.Tests need Docker (it is up).

The testers' notes, for you to check against the tests, not to take on trust:
- `BookingService` has a second, throwing constructor taking `IConstraintRepository`, `ICateringItemRepository` and
  `ICateringOrderRepository`; DI still resolves the old one. Register the new ports, build the new constructor and
  drop the old one. New port members `IUserRepository.LockAsync` and
  `IBookingRepository.ListActiveFutureForUserOfTypeAsync` have throwing Persistence implementations.
- The `ConstraintSet` wire is `{maxDurationMinutes, minNoticeMinutes, horizonDays, availabilityWindow {days, opens,
  closes}, whoMayBook {allowedRoles, requiredFlag}, bufferMinutes, quota, requiresApproval}`. GET on a resource
  returns its own rows only; PUT replaces the whole set for that scope, a null field removing that kind's row; each
  kind changed writes one `constraint.set` or `constraint.removed` entry.
- The type rules are the type's own rows only (Room: CON-1, CON-3, CON-4). The type preview checks every resource of
  the type that takes the type default for a kind, with the proposed values in the violation details.
- C2.8 placeholders as the tests fill them: `{type}` is the wire value (`Car`); `{status}` in 409 CON-9 is the C9
  wire status in lower case; `{notice}` and `{in}` are whole hours; `{date}` is the London date in UX-1 form. A
  duration that is not a whole number of hours is written with one decimal (`3.5 h`); a slot that crosses midnight is
  written as the web mocks write it (`18:00–01:00`).
- A rejection needs a reason (400 keyed `$.reason`); its stored status is `Rejected`, wire `Cancelled`, the reason in
  the audit entry. A Member sending another user's `forUserId` is 403 `BOOK-10`; `forUserId` on PUT is 400.
- `PostgresFixture` starts Postgres with `max_connections=300`.
- Update the OpenAPI route statuses and each new action's `[ProducesResponseType]` list (lesson F3/12).
- The seed (DATA-2) gains the type defaults, the resource constraint rows and the catering items data-model names.

Out of scope (later nodes): check-in (BOOK-7), calendar invite (BOOK-8), utilisation and the activity feed (F6),
the assistant (F7).

## Lessons from earlier features

- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.
- F1/7: The third wave with the same gap (F1/5, F1/6): check the catalogue entry and the fixture against every state before the wave, including the shell and the page under an overlay.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F3/13: Build every 400 through the one Api/Errors/ValidationProblems.cs factory (errors{} keyed `$.<camelCase>` for body fields, wire names for query and header), and assert the exact errors{} key set, never a case-insensitive substring.
- F3/14: Map the empty ModelState key (an empty or null body) to the root path `$`, count it as a refused body so `request` is dropped, and test 400 keys with a raw empty body and a literal null as well as with objects.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.

## Reply: one JSON object as your agent file says
