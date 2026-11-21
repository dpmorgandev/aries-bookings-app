# 03 · api-builder · F6 · green-api · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 9bfa40d)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UTIL-1 | MUST | Utilisation per resource over a period | Booked hours ÷ **available** hours (inside CON-4's window), so a room open 55 h a week that's booked 22 h is 40%. Cancelled bookings excluded. |
| UTIL-2 | MUST | Usage history | All bookings, filterable by resource, user, type and date range, including cancelled ones with who and why. |
| UTIL-3 | SHOULD | Insight, not just numbers | Most and least used resources, peak hours. *Benefit:* the real decision is "do we need more rooms or fewer cars". |
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms. |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |
| DATA-2 | MUST | Seed data | Demo users (an admin, members), rooms, cars, catering items, and some past bookings so utilisation has something to show. |

Touched (already built; keep green, extend only where F6 reads them):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-4 | MUST | Cancel | The booker cancels their own; an admin cancels any, with a reason. A cancelled booking frees its slot and stays in history. Cancelling twice → 409. |
| CON-9 | COULD | Requires approval | Booking starts `Pending`; an admin approves or rejects. Pending bookings hold the slot. |

## Acceptance

- Seeded past bookings give non-zero utilisation on the live app (DAG).
- The rule rows above, each with a success and a failure test where the contract names a failure.

## Task

Green on the API side for F6, outside-in in one dispatch: domain → services → persistence → api, per
`docs/contracts/architecture.md` (layers, Result and RuleViolation, time, unit of work), `docs/contracts/api-contract.md`
(C2 errors incl. C2.6's 400 shape; C4 status table; C8.4 `smallerAlternative`; C8.6 bookings list; C8.7 utilisation
and insights; C8.8 activity; C9 shapes incl. `Page<T>` and `ActivityEntry`), `docs/contracts/data-model.md` (C6
tables and indexes; C8 audit entries, incl. the Constraint `entity_id` / `resource_id` / `resource_type_code` rule;
C9 utilisation steps 1–6 and the nudge; C10 seed) and testing C5–C6.

Make every test in the red api commit pass (`e02946e`; `git show e02946e --stat` lists the files): the new
Rule-traited tests in Domain.Tests (Utilisation/), Services.Tests (Utilisation/, Activity/) and Api.Tests
(Utilisation/, Activity/, Bookings/UsageHistoryEndpointTests.cs). Replace every `NotImplementedException` under
`src/Aries.Bookings.{Domain,Services,Persistence,Api}`. The existing tests and Architecture.Tests 37/37 must stay
green. F6 has `migrations: true`: if an index or column data-model C6 names for these reads is missing, add one
migration with `dotnet ef migrations add <Name> --project src/Aries.Bookings.Persistence --startup-project
src/Aries.Bookings.Api`; if none is needed, say so in your notes.

Run tests with `dotnet run --project tests/<project> -- --filter-class <Class>` (or `--filter-trait "Rule=<ID>"`);
plain `dotnet test` with a directory is a usage error on this SDK. Api.Tests need Docker (it is up).

The tester's notes, for you to check against the tests, not to take on trust:
- New port `IActivityRepository.ListAsync` (kept apart from `IAuditLog`, which stays add-only) and
  `IBookingRepository.ListConfirmedOverlappingAsync(resourceIds, from, to)`: one load for all resources asked
  (data-model C9). `BookingRepository` has a throwing stub; the Persistence `ActivityRepository` and both controllers
  do not exist yet.
- The range cap reads as 366 London dates inclusive (`to − from + 1 ≤ 366`); a longer range, a `to` before `from`
  or a year-9999 `to` is refused before any load (lesson F5/2), as a 400 keyed by `from`/`to` (C2.6: no ruleId on
  400s). Services returns the failure; the controller maps it to the 400.
- `peakHours.dayOfWeek` is an ISO int (1 = Monday) in the red tests; their order and whether zero buckets appear
  are not pinned.
- `entityId=<resource>` on the activity read also matches entries whose `resource_id` is that resource (a room's
  constraint change); an admin's `userId` filter matches the actor or the on-behalf-of user.
- A Member asking for another `userId` is 403 `AUDIT-2`; a Member on utilisation or insights is 403 `USER-2`.
- The seeded figures in `SeededUtilisationTests` are literals worked from the fixture by data-model C9 for
  2026-10-26..2026-11-22; the seed's past bookings must give them, generated with the fixed seed C10 names.
- Where data-model C9 (`attendees ÷ seats < 0.5`) and api-contract C8.4 differ on the nudge's edge, no test pins
  the 50% case: follow data-model C9 and name it in your notes.
- Update the OpenAPI route statuses and each new action's `[ProducesResponseType]` list (lesson F3/12).

Out of scope (later nodes): the assistant (F7), check-in (BOOK-7), calendar invite (BOOK-8). The seed's audit log
is what C10 names (one `booking.created` per seeded booking, plus the cancellation entries); write no more than that.

## Lessons from earlier features

- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.
- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.
- F5/2: Bound every per-request loop by a constant or a contract cap, never by a client-sent value such as end − start, and test each rule check with a year-9999 end.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F4/10: When a contract says two reads list the same rows, pin one bound, comparator and clock for both, and test it with a row before now on the clock's own day.
- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control.
- F4/1: Before you brief a node whose e2e specs read seed.json rows, check that the app's seed writes those rows by then. If DATA-2 puts them in a later node, get David's yes to bring that part forward.

## Reply: one JSON object as your agent file says
