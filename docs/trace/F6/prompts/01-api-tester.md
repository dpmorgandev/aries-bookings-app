# 01 · api-tester · F6 · red-api · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD de6d821)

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

Red on the API side for F6, following `docs/contracts/testing.md` (C1–C8, C10), `docs/contracts/api-contract.md`
(C2 errors, C4 status table, C8.4's `smallerAlternative` (UTIL-4 nudge), C8.6's bookings list filters and
pagination (UTIL-2, API-4), C8.7 utilisation and insights, C8.8 activity, C9 shapes incl. `Page<T>` and
`ActivityEntry`) and `docs/contracts/data-model.md` (C8 audit entries, incl. the 2026-11-21 Constraint
`entity_id` / `resource_id` / `resource_type_code` rule; C9 utilisation, its steps 1–6; C10 seed data, incl. the
past bookings).

In scope: `GET /api/utilisation`, `GET /api/utilisation/insights`, `GET /api/activity-entries`, the bookings list
filters and paging that UTIL-2 and API-4 need, `smallerAlternative` on availability, and the seed's past bookings.
Out of scope (later nodes): the assistant (F7), AGENT/AUDIT-3/4.

- **Domain.Tests:** `UtilisationCalculator` per data-model C9: open time per local date with a 23 h and a 25 h
  Europe/London DST day; blocks subtracted from available hours; only `Confirmed` bookings counted (Pending,
  Cancelled, Rejected, Released and buffers excluded); clipping at `from` and `to`; no CON-4 → the whole period;
  A = 0 → null; the 55 h / 22 h → 0.400 example; seat utilisation weighted by hours; insights ranking and peak
  buckets by local weekday × hour; the nudge's choice (fewest seats ≥ attendees, same type, features asked).
  Derived values are literals in the test (testing C1).
- **Services.Tests:** utilisation and insights use cases against fake ports (one load per data-model C9, range
  ≤ 366 days else a 400-mapped failure); activity read: filters by user, entity type, entity id, action, channel,
  date range, newest first, paged; a Member sees only their own entries (another `userId` → forbidden).
- **Api.Tests** (real Postgres): every in-scope route, success and each listed failure (400 range or bad filter,
  401, 403 Member on utilisation, 403 Member asking another `userId`), with problem details naming the rule; a
  resource's own constraint change found from that resource (the entry's `entity_id` is the constraints row id and
  `resource_id` is the resource, per data-model C8 since F5/6: the contract says a resource page links with
  `entityId`, so test what C8.8 says and name any gap in your notes, do not invent a rule); cancelled bookings in
  UTIL-2's list with who and why; the seed's past bookings giving a non-zero utilisation for the last 4 weeks
  (DATA-2 and the acceptance line). Response shapes as C9.
- **Architecture.Tests:** keep the current guards green; extend only where a contract names a new guard for F6.
- **Postman:** a folder `F6 utilisation and activity`, request names starting with the rule ID (`UTIL-1 · `), using
  the collection's sign-in path (e2e C3).
- Leave `tests/rule-coverage.pending.txt` alone; the orchestrator removes F6's IDs in the red commit.
- Throwing stubs only where a test needs a type to compile. Every rule test carries `[Trait("Rule", "<ID>")]`.
- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; every Rule-traited test must fail on the stubs. Guards
  may pass; list them in your notes. Rule tests on already-built behaviour (BOOK-4, CON-9, existing list filters)
  that pass at HEAD: name each in your notes.
- Secrets in tests are generated at run time (`TestSecrets.NewPassword()`), never literals.
- The orchestrator owns csproj, props and package files: a package or reference you need is a `requests[]` item.
- Nothing staged or committed.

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
