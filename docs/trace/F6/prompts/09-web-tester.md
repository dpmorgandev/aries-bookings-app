# 09 · web-tester · F6 · red · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 302cad5)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UTIL-1 | MUST | Utilisation per resource over a period | Booked hours ÷ **available** hours (inside CON-4's window), so a room open 55 h a week that's booked 22 h is 40%. Cancelled bookings excluded. |
| UTIL-2 | MUST | Usage history | All bookings, filterable by resource, user, type and date range, including cancelled ones with who and why. |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |

Touched (already built; keep green, extend only where F6 reads them):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| CON-9 | COULD | Requires approval | Booking starts `Pending`; an admin approves or rejects. Pending bookings hold the slot. |
| CON-10 | MUST | Rules shown before you submit (N2) | While choosing a resource and slot, the UI shows the constraints that apply in plain words ("max 4 h · book 24 h ahead · Mon–Fri 08:00–19:00"), read from the same typed constraints the domain checks. *Benefit:* the user avoids the error instead of being told about it. |

## Acceptance

- Findings F6/2 and F6/3: every criterion below holds.

## Task

Answer findings F6/2 (`docs/trace/F6/findings/2.json`) and F6/3 (`docs/trace/F6/findings/3.json`). Read both in full;
the evidence is `docs/trace/F6/findings/1-evidence/`. Tests only; no production code.

- **F6-2.1 (Vitest, admin-bookings):** a booking-table spec with a kind Block row (seed 818, Kew, Mon 30/11/2026
  08:00 – Wed 02/12/2026 19:00 London) beside an Active and a Pending booking, asserting exactly what F6-2.1's `then`
  says (block status tag with its data-comp, class, icon and word; '—' for People / seats and For; both ends in full
  in Date and Time; no Cancel; the other two rows keep their tags). It must fail at HEAD.
- **F6-2.3 (Vitest, core/time):** tests for a new exported helper in `src/app/core/time/london-time.ts` that tells
  an ISO instant from other text, or formats a value as London date-time when it is an instant and returns it
  unchanged otherwise (pick one, name it in your notes), plus `valueWords` tests in `activity-words.spec.ts` for the
  six inputs F6-2.3 lists, across both 2026 clock changes. Add the helper as a throwing shell so the spec compiles.
  The new tests must fail at HEAD.
- **F6-2.2 and F6-2.4** are the existing UiCheck tests unchanged; write nothing for them.
- **F6-3.1 (UiCheck, `parity/admin-bookings.spec.ts`):** reach reject on the unfiltered last page through the spec's
  existing `lastPage()`, open 'Reject Board Room booking' in approvals, wait for its dialog, send nothing. Leave the
  pending state's reach as it is. Update the reach comment to match.
- **F6-3.3 (UiCheck, `parity/admin-resource.spec.ts`):** in the loading reach, hold GET /api/utilisation as well as
  GET /api/resources/<Board Room id>, both with `support/app.ts` `hold()`, and wait until both are sent. Change
  nothing else in F3's reach. **This edit is allowed** as an exception to "never change earlier tests": it extends an
  existing reach to hold the read of a region F6 brought into scope and weakens no check.
- Never change a parity check, a fixture, a baseline, or the F5-4.8 guard in `parity/find.spec.ts`.
- Every new test title starts `<ID> · ` and names its criterion (`F6-2.1`, `F6-2.3`).
- `npm run build`, `npm run lint` and `npm test` in `src/Aries.Bookings.Web` (as `npx -y -p node@24 npm …`); the
  UiCheck specs must type-check. **Do not run the UiCheck e2e**: the orchestrator runs it with David's web guard off.
- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files. Nothing staged or committed.

## Lessons from earlier features

- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.
- F6/1: Before green, make data-model C10 name every seed row that a signed screen's fixture fields read, catering orders and every audit action and channel included, and take any seed gap a tester names to David first.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F4/10: When a contract says two reads list the same rows, pin one bound, comparator and clock for both, and test it with a row before now on the clock's own day.
- F4/1: Before you brief a node whose e2e specs read seed.json rows, check that the app's seed writes those rows by then. If DATA-2 puts them in a later node, get David's yes to bring that part forward and brief the api-builder to seed them with seed.json's ids.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.

## Reply: one JSON object as your agent file says
