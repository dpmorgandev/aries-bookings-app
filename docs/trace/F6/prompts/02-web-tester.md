# 02 · web-tester · F6 · red-web · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD e02946e)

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

Red on the Angular side for F6, following `docs/contracts/testing.md` (C9, C10), `docs/contracts/e2e.md` (C1 parity,
pixel baselines, axe; C2 naming; the `admin-utilisation.spec.ts` and `activity-filters.spec.ts` journey rows),
`docs/contracts/web-architecture.md` (C2–C7, C5a, C11; UX-3's session cache), `docs/contracts/screens.md` and the
signed screens.

- **Screens and regions in scope** (DAG `regions_in_scope`): admin-utilisation, admin-bookings, activity (new
  screens: a parity spec each), and book, admin-resource, booking (existing specs: extend them, never change earlier
  tests or baselines). Regions: period-filter, utilisation-table, insights, filters, booking-table, cancel-any,
  approvals, entries, nudge, success, constraints, utilisation-summary, history-link, cancel. Each screen's signed
  `docs/design/screens/<id>/screen.json` lists its states, regions, tags and fixture fields; `docs/design/fixture/`
  holds the seed. Take a state into F6 when its tags are F6's rules or touches, or it is a structural state a new
  region changes (lesson F11/1: run every existing parity state of book, admin-resource and booking in red and name
  each newly checked fixture field the app cannot yet show). Leave later-node regions (ask-assistant,
  calendar-invite, proposal) to their nodes. Name in your notes which states you took and which you left, and why.
- **Parity:** one test per state × width titled `<screen> · <state> · <width>`, reaching each state on the seeded
  app, calling `expectParity`, ending with the `toHaveScreenshot` call e2e C1 names. Reach loading and busy states
  with `support/app.ts` `hold()`.
- **e2e journeys** under `journeys/`, as e2e.md's two F6 rows: `admin-utilisation.spec.ts` (figures equal the API's
  response for the same query, read with `request`, not literals; UTIL-1, UTIL-3, UTIL-4) and
  `activity-filters.spec.ts` (Admin filters by user and entity type, every row matches; a Member sees only their own
  rows; AUDIT-2). Also: an Admin cancels a Member's booking with a reason and it shows Cancelled with who and why in
  admin-bookings (BOOK-4, UTIL-2); a Member booking 2 people into the 12-seat room is offered the smaller free room
  and may ignore it (UTIL-4).
- **Vitest specs** beside the code in `src/Aries.Bookings.Web`: the utilisation table shows the API's figures as
  percentages and the period filter sends `from`, `to`, `type` (UTIL-1, UTIL-4); insights render most used, least
  used, peak hours and half-empty (UTIL-3, UTIL-4); admin-bookings filters by resource, user, type, date range and
  status and pages (UTIL-2, API-4), cancel-any requires a reason (BOOK-4), approve and reject a pending one (CON-9);
  activity filters by user, entity type, entity id, action, channel and date range, pages, newest first (AUDIT-2,
  API-4); a Member's activity view offers no other user (AUDIT-2); the book nudge shows `smallerAlternative` and can
  be ignored (UTIL-4); history links on admin-resource and booking open activity with `entityId` set (AUDIT-2);
  every F6 write control is `disabled` with `aria-busy="true"` in flight and sends once (UX-2); query strings and
  bodies checked with exact equality against api-contract C8.6, C8.7, C8.8 (F3/8); mocks use the API's real problem
  bodies.
- The API side is red (commit e02946e); read routes and shapes from api-contract C2, C8.4, C8.6, C8.7, C8.8, C9 and
  from the red api tests under `tests/Aries.Bookings.Api.Tests/Utilisation/`, `Activity/` and
  `Bookings/UsageHistoryEndpointTests.cs`. Where the contract leaves a wire detail open (peakHours `dayOfWeek` form,
  peakHours order), follow the red api tests and name the choice in your notes.
- Every test title for a rule starts `<ID> · `. Throwing shells only: components, services and routes a spec needs to
  compile, with no behaviour.
- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` must exit 0; `npm test` must show each new rule spec
  failing. Run web commands as `npx -y -p node@24 npm …`. **Do not run the UiCheck e2e this round**: the host's web
  filter is on and stalls loopback; the orchestrator runs it at g4 once David turns the filter off. Make the new
  UiCheck specs type-check (its tsc or lint script) and say in your notes they were not run. Never write a baseline.
- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.
- No secrets or passwords as literals. Nothing staged or committed.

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
