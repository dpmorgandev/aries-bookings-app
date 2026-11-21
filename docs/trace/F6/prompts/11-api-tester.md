# 11 · api-tester · F6 · red · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD aff0de5)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| DATA-2 | MUST | Seed data | Demo users (an admin, members), rooms, cars, catering items, and some past bookings so utilisation has something to show. |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |

Touched (already built; keep green, extend only where F6 reads them):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |
| UTIL-1 | MUST | Utilisation per resource over a period | Booked hours ÷ **available** hours (inside CON-4's window), so a room open 55 h a week that's booked 22 h is 40%. Cancelled bookings excluded. |

## Acceptance

- Finding F6/1 (`docs/trace/F6/findings/1.json`): F6-1.1, F6-1.2 and F6-1.3 hold. (F6-1.4 is the UiCheck activity
  parity, unchanged; the orchestrator runs it at g4.)

## Task

Red for finding F6/1. Read the finding in full, and data-model C10 in `docs/contracts/data-model.md` (it now names
the seed's catering orders and its whole activity log, from `docs/design/fixture/seed.json`).

- Write failing Api integration tests (real Postgres, the existing harness) on a **freshly seeded** database
  (`Seed:Enabled=true`, `Clock:FixedNow=2026-11-23T10:00:00Z`), beside `tests/Aries.Bookings.Api.Tests/Bookings/SeededBookingsTests.cs`
  and `tests/Aries.Bookings.Api.Tests/Activity/ActivityEndpointTests.cs`, asserting exactly each `then`:
  - **F6-1.1** (`Rule` DATA-2): GET /api/activity-entries as Priya: totalCount 969; item 1 catering.ordered of
    CateringOrder …600000000052, Priya, Ui, 2026-11-23T09:30:00Z, label naming Sandwich platter; item 2
    booking.created of booking …400000000820 by Priya on behalf of Jordan Lee, Ui.
  - **F6-1.2** (`Rule` AUDIT-2): Priya's `userId` filter totals 151; Sam's own read totals 135;
    `action=user.deactivated` gives one User entry for Lucy Evans; the ids read newest first across pages equal
    seed.json's `activity` ids in reverse (compare the whole list, paging through it).
  - **F6-1.3** (`Rule` DATA-2): booking …820's catering is order …600000000052, Sandwich platter, headcount 10, Active;
    `action=booking.released` gives the entries for …770 and …771, channel System, reason "Not checked in within 15 min".
  Read the expected rows from seed.json in the test where a count or list is long; pin the named values literally.
- Instants: assert what the API answers for this fixed clock (the seed shifts by whole weeks from seed.json's design
  now, Mon 23/11/2026 10:00, so on this clock the instants are seed.json's own).
- If a test needs a seed hook to exist to compile, add a throwing stub; no seed rows in this step.
- `SeededUtilisationTests` and every existing test stay unchanged and green.
- Every new test carries `Trait("Rule", "<ID>")` and its criterion id in the name or display name.
- Gate the orchestrator runs: `dotnet build Aries.Bookings.sln -warnaserror`; each new class with
  `dotnet test --project tests/Aries.Bookings.Api.Tests -- --filter-class <class>`, every Rule-traited test failing.
  Run them yourself first. No production code beyond stubs, no package or project reference (a `requests[]` item).
  Nothing staged or committed.

## Lessons from earlier features

- F6/1: Before green, make data-model C10 name every seed row that a signed screen's fixture fields read, catering orders and every audit action and channel included, and take any seed gap a tester names to David first.
- F4/1: Before you brief a node whose e2e specs read seed.json rows, check that the app's seed writes those rows by then. If DATA-2 puts them in a later node, get David's yes to bring that part forward and brief the api-builder to seed them with seed.json's ids.
- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
- F4/10: When a contract says two reads list the same rows, pin one bound, comparator and clock for both, and test it with a row before now on the clock's own day.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.

## Reply: one JSON object as your agent file says
