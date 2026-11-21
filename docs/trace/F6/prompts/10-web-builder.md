# 10 · web-builder · F6 · green · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 06c322f)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UTIL-2 | MUST | Usage history | All bookings, filterable by resource, user, type and date range, including cancelled ones with who and why. |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |

Touched (already built; keep green, extend only where F6 reads them):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| CON-10 | MUST | Rules shown before you submit (N2) | While choosing a resource and slot, the UI shows the constraints that apply in plain words ("max 4 h · book 24 h ahead · Mon–Fri 08:00–19:00"), read from the same typed constraints the domain checks. *Benefit:* the user avoids the error instead of being told about it. |

## Acceptance

- Finding F6/2 (`docs/trace/F6/findings/2.json`): F6-2.1 to F6-2.4 hold.

## Task

Green for finding F6/2. Read the finding in full. The failing tests are in commit 06c322f (`test(F6): red web for
findings 2 and 3`):

- `src/Aries.Bookings.Web/src/app/features/bookings/admin-bookings/admin-bookings.spec.ts`: the three
  `UTIL-2 · F6-2.1 · Kew’s block …` tests. Draw each booking-table row from `kind` as well as `status`: a Block row gets
  the kit's block status tag (class `k-status-tag--block`, the lock icon, the word `Block`, data-comp
  `status-tag · primitive · block`, exactly as `docs/design/screens/admin-bookings/confirm.html:135-137` draws it), `—`
  in People / seats and in For (no fallback to bookedBy), no Cancel, and both ends in full in Date and Time when start
  and end fall on different London days (`Mon 30/11/2026–Wed 02/12/2026`, `08:00 Mon–19:00 Wed`), through core/time's
  helpers, as the kit booking-card does. Booking rows keep their Confirmed, Pending and Cancelled tags.
- `src/Aries.Bookings.Web/src/app/core/time/london-time.spec.ts` and
  `src/Aries.Bookings.Web/src/app/features/activity/activity/activity-words.spec.ts`: the `AUDIT-2 · F6-2.3 …`
  tests. Implement the `formatIfInstant` shell in `core/time/london-time.ts`; have `valueWords` call it; delete the
  INSTANT regex from `activity-words.ts`, so `activity-words.ts` holds no date or time pattern (F6-2.4: the F5-4.8
  guard in `tests/Aries.Bookings.Web.UiCheck/parity/find.spec.ts` must pass unchanged).
- Do not draw the block's reason: the wire has no block reason (a Backlog item, not this step).
- No test file changes. No API, contract or package change; `package.json`, lockfiles, `angular.json` and tsconfig
  files are the orchestrator's (a `requests[]` item).
- Gate the orchestrator runs: `npm run build`, `npm run lint`, `npm test` in `src/Aries.Bookings.Web` (as
  `npx -y -p node@24 npm …`), all passing. Run them yourself first. **Do not run the UiCheck e2e**: the orchestrator
  runs it with David's web guard off. Nothing staged or committed.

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
