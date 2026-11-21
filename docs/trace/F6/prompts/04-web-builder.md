# 04 · web-builder · F6 · green-web · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 0377afd)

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

Green on the Angular side for F6: screens from the kit and each signed `docs/design/screens/<id>/screen.json`, wired
to the API, per `docs/contracts/web-architecture.md` (C2–C7, C5a's session cache keys, C11), `docs/contracts/screens.md`,
`docs/contracts/design-system.md` and `docs/contracts/api-contract.md` (C2.8's words, C8.4, C8.6, C8.7, C8.8, C9).

Make every test in the red web commit pass (`9bfa40d`; `git show 9bfa40d --stat` lists the files): 78 failing
Vitest specs in `src/Aries.Bookings.Web` (admin-utilisation, admin-bookings, activity, and the book, booking and
admin-resource additions). Replace every red shell. The 393 tests now passing must stay green, the two UTIL-4
failure-side checks among them. The API is green at `0377afd`.

Build the screens so the UiCheck parity specs and journeys in `9bfa40d` can pass (admin-utilisation, admin-bookings,
activity, book · nudge; journeys admin-utilisation, activity-filters, admin-cancels, right-size-nudge), but **do not
run UiCheck this round**: the host's web filter is on and stalls loopback, and the orchestrator runs it at g4 once
David turns it off. Never write a baseline.

Regions in scope: period-filter, utilisation-table, insights (admin-utilisation); filters, booking-table,
cancel-any, approvals (admin-bookings); filters, entries (activity); nudge, success (book); constraints,
utilisation-summary, history-link (admin-resource); history-link, cancel (booking).

The web-tester's notes, for you to check against the tests, not to take on trust:
- The utilisation screen opens on the last 4 full weeks by London date, no type; insights are read with
  `type=Room`. A ratio shows as `Math.round(r*100)%`, a null as `—`. peakHours `dayOfWeek` is an ISO int and the
  grid places each cell by day and hour, whatever order the API sends.
- admin-bookings opens with `{sort: 'start'}`; Status Confirmed sends `Active`; an empty cancel reason is sent as
  `{}` and the API's 422 BOOK-4 words are shown (no client-side required check); no Idempotency-Key on the
  cancellation; no optimistic update, a fresh read after each 2xx. Approve sends `{}`, Reject `{reason}`. While any
  write is in flight, every other write control is disabled (F4/9).
- Activity reads `GET /api/activity-entries`; it keeps `entityId` from the URL; a Member's User control offers only
  themselves and no `/api/users` read is sent. Option mappings: UI→`Ui`, Booking created→`booking.created`,
  Catering order→`CateringOrder`.
- The book nudge reads `GET /api/availability` with exactly `{type, start, end, attendees}` and takes its own
  resource's `smallerAlternative`; Keep puts it away; Switch moves to the alternative with the same slot and people
  and books nothing.
- History links open `/activity?entityId=<id>` (api-contract C8.8). The signed pages' hrefs differ
  (`?resourceId=`, `?booking=`); follow the tests and name it in your notes.
- `queryOf` drops `page=1` and `pageSize=25` (C9 defaults) before exact comparison.

Kit change: if you change `kit/tokens.css`, `kit/css/**` or the fonts, say so in your notes; the orchestrator then
runs design-system C12's audits (gD) before review.

The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.
`npm run build` and `npm run lint` must exit 0. Run web commands as `npx -y -p node@24 npm …`. Nothing staged or
committed.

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
