# 12 · api-builder · F6 · green · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 3eb7d95)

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

- Finding F6/1 (`docs/trace/F6/findings/1.json`): F6-1.1, F6-1.2 and F6-1.3 hold.

## Task

Green for finding F6/1. Read the finding and data-model C10 in `docs/contracts/data-model.md` (it now names the seed's
catering orders and its whole activity log). The failing tests are in commits 3b7d3c8 and 3eb7d95:

- `tests/Aries.Bookings.Api.Tests/Activity/SeededActivityTests.cs` (6) and
  `tests/Aries.Bookings.Api.Tests/Bookings/SeededCateringTests.cs` (2);
- `tests/Aries.Bookings.Api.Tests/Bookings/SeededBookingsTests.cs`
  `Every_seeded_booking_has_one_booking_created_entry_with_its_channel_and_reason_as_seed_json_lists_it` (now
  compares each entry's channel and reason with its own seed.json entry; 967 is Assistant and 968 Ui, no reason).

Extend the seed in `src/Aries.Bookings.Persistence/Seed/` (`DemoSeed.cs`, `SeedBookings.cs`, the generated
`SeedBookingData.g.cs` and its generator `generate-seed-bookings.mjs`), writing records directly as C10 allows:

- **Catering orders** from `docs/design/fixture/seed.json` `bookings[].catering`: same ids (kind 6), item, headcount,
  status, created and cancelled times, shifted with their booking.
- **Audit entries** from seed.json's `activity`, in its order (so the identity ids, or seed.json's own ids, give the
  same newest-first order, including entries that share an `occurredAt`): occurred_at, actor, on-behalf-of user,
  channel, action, entity type and id, resource, changes and reason. Replace what SeedBookings writes today with this
  list; keep the whole-week shift on every instant.
- If you regenerate `SeedBookingData.g.cs`, run its generator, do not hand-edit it, and keep its output stable.
- `SeededUtilisationTests`' figures and every other test stay unchanged and green. No test file changes, no
  migration unless a column is truly missing (say so if one is), no package or project reference (a `requests[]`
  item).
- Gate the orchestrator runs: `dotnet build Aries.Bookings.sln -warnaserror`; `dotnet format --verify-no-changes`;
  `dotnet test --project tests/Aries.Bookings.Api.Tests` whole (real Postgres), plus Domain, Services and
  Architecture tests, all passing. Run them yourself first. Nothing staged or committed.

## Lessons from earlier features

- F6/1: Before green, make data-model C10 name every seed row that a signed screen's fixture fields read, catering orders and every audit action and channel included, and take any seed gap a tester names to David first.
- F4/1: Before you brief a node whose e2e specs read seed.json rows, check that the app's seed writes those rows by then. If DATA-2 puts them in a later node, get David's yes to bring that part forward and brief the api-builder to seed them with seed.json's ids.
- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
- F4/10: When a contract says two reads list the same rows, pin one bound, comparator and clock for both, and test it with a row before now on the clock's own day.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.

## Reply: one JSON object as your agent file says
