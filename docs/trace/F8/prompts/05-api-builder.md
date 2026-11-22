# 05 · api-builder · F8 · green-api · round 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD ffd6371)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

- Every test in the red api commit `f1e5972` (`git show f1e5972 --stat` lists the files) passes, and every
  existing test stays green.
- `docs/contracts/api-contract.md` C8.6 rows, C8.6.1 (check-in window, check-in, auto-release **only while still
  running**: start + 15 min < now < end, strict; first run one interval after host start, never at start-up), C8.6.2
  (the `.ics` body), C9 (`Booking.checkedInAt`, `Booking.releasedAt`) and the C2.8 rows for check-in (409 BOOK-7,
  each 422 BOOK-7 kind, 403 BOOK-4 check-in, and `{verb}` `download the invite for` on the invite's 403), word for
  word.

## Task

Green on the API side for F8, outside-in in one dispatch: domain → services → persistence → api, per
`docs/contracts/api-contract.md` (C2 errors and C2.8 words, C4 status table, C5.2, C8.6, C8.6.1, C8.6.2, C9,
C10.2), `docs/contracts/data-model.md` (C2 slot, the `bookings` table, C8 audit entries `booking.checked_in`,
`booking.released`, channel `System`), `docs/contracts/architecture.md` (layers, `TimeProvider`, unit of work) and
`docs/contracts/testing.md` C5–C7.

- Replace every throwing stub the tester added: `Booking.CheckIn` and `Booking.Release`,
  `IBookingService.CheckInAsync` and `ReleaseDueAsync`, `Actor.System`, `IBookingRepository.ListDueForReleaseAsync`
  (the query selects kind Booking, room resources, `Confirmed`, `checked_in_at` null, start + 15 min < now < end).
- Api: the two controller actions with exact `[ProducesResponseType]` lists (C10.2; the invite's 200 is
  `text/calendar` only), the `.ics` writer (CRLF, 75-octet folding, RFC 5545 escaping, UTC), and a hosted service
  on `TimeProvider` that runs every minute, first one interval after start, resolving `IBookingService` from a new
  scope each run and calling `ReleaseDueAsync(Actor.System)`. The seeded test factories must never release anything
  (`Host_start_and_one_run_release_no_seeded_booking_that_has_ended`).
- Wire: `releasedAt` and `checkedInAt` on `BookingResponse`. A released row's `cancelledAt`, `cancelledBy` and
  `cancelReason` stay null on the wire; seeded 770 and 771 read `releasedAt` = the seed's release instant (today
  stored in `cancelled_at` for Released rows; the storage is your choice, test only the wire).
- F8 is the migration owner (`migrations: true`). If you add a column, one migration with `dotnet ef migrations add
  <Name> --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api`, and lesson F7/1 holds.
- Postman folder `F8 check-in and invite` must pass against the built API in your notes' judgement; the orchestrator
  runs it at QA.
- Run tests with `dotnet run --project tests/<project> -- --filter-class <Class>` (or `--filter-trait "Rule=<ID>"`);
  plain `dotnet test` with a directory is a usage error on this SDK. Api.Tests need Docker (it is up).

The tester's notes, to check against the tests, not to take on trust:
- At exactly start + 15 min check-in is allowed and the booking is not yet due; release is due from start + 16 in
  the tests (strictly after + 15).
- A Block on check-in is 422 BOOK-7 (C2.8's not-Confirmed row with `a block` as `{status}`); the invite on a Block is
  404.
- Two USER-2-only tests (`…without_a_token_is_401_USER_2`) already pass; keep them passing.
- 24 existing read-back tests are red only on the two new C9 fields.

Out of scope: the Angular app and the kit (F8's web step). Nothing staged or committed. Any package or project
reference goes in `requests[]`.

## Lessons from earlier features

- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.

## Reply: one JSON object as your agent file says
