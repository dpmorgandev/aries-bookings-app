# 17 · web-tester · F6 · red · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 7ab2964)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |

Touched (already built; keep green, extend only where F6 reads them):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- Finding F6/5 (`docs/trace/F6/findings/5.json`): F6-5.1 to F6-5.3 hold. (F6-5.4 is the existing app-shell journey,
  unchanged; the orchestrator runs it at g4.)

## Task

Red for finding F6/5. Read the finding in full. Tests only; no production code.

- **F6-5.1 and F6-5.2 (Vitest):** in
  `src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.spec.ts`, assert exactly each `then`:
  with upcoming totalCount 6 and past 111, two `nav.k-pagination`, Upcoming's named "Upcoming pages", Past's
  "Pages", both `pagination · pattern · first`, with their summaries; with upcoming 4 and past 111, one pager, in
  Past, named "Pages", none in Upcoming. F6-5.1 must fail at HEAD (F6-5.2 may pass at HEAD; say so; it guards the
  signed state).
- **F6-5.3 (UiCheck):** a new test, in `tests/Aries.Bookings.Web.UiCheck/journeys/` beside `app-shell.spec.ts`
  (reuse its helpers; do not change its existing tests), that signs Sam in on /bookings at 1440, answers the upcoming
  read with `support/app.ts` `answer()` at totalCount 6 so it holds whatever order the journeys run in, waits for
  both lists, and runs axe with its default rules: no landmark-* violation, and exactly two navigation landmarks
  besides Primary, named "Upcoming pages" and "Pages". Title starts `A11Y-1 · F6-5.3 · `. It must type-check.
- Never change a parity check, a reach, a fixture, a baseline, screen.json or an existing journey.
- Titles start `<ID> · ` and name the criterion. `npm run build`, `npm run lint` and `npm test` in
  `src/Aries.Bookings.Web` (as `npx -y -p node@24 npm …`). **Do not run the UiCheck e2e**: the orchestrator runs it
  with David's web guard off. The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files.
  Nothing staged or committed.

## Lessons from earlier features

- F6/5: Give each landmark a screen can draw more than once (one pager per list) a name unique on the page, and test the page with every list over its page size.
- F6/4: Give every kit button inside a confirm dialog the data-comp its signed page gives it, default or disabled from the write state, and test each dialog button's data-comp in Vitest.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.

## Reply: one JSON object as your agent file says
