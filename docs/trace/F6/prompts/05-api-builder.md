# 05 · api-builder · F6 · refactor · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 4ffff5c)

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

Refactor on the API side for F6, from the candidates in your green reply (`feat(F6): green api`, 0377afd). Behaviour
must not change: every test that passes now passes after, and no test file changes.

- Take: `UtilisationService.WindowsAsync` reading constraints twice per type when one read can serve both types
  (only if a port member already serves it; a new port member is fine, a new package or project reference is not).
- Take: the repeated date-reading and allowed-values steps in `UtilisationController` and
  `ActivityEntriesController` only if one small shared helper removes both copies cleanly; otherwise leave them and
  say why.
- Leave: splitting `BookingService` (too wide for this step; name it as a later candidate).

Gate the orchestrator runs: `dotnet build Aries.Bookings.sln -warnaserror`, `dotnet format --verify-no-changes`, and
the full Domain, Services, Api and Architecture test projects. Run them yourself first. Nothing staged or committed.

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
