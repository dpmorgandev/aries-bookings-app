# 18 · web-builder · F6 · green · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 139c03e)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |

Touched (already built; keep green, extend only where F6 reads them):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- Finding F6/5 (`docs/trace/F6/findings/5.json`): F6-5.1 to F6-5.4 hold.

## Task

Green for finding F6/5. Read the finding in full. The failing test is `A11Y-1 · F6-5.1 · …` in
`src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.spec.ts` (F6-5.2 there must keep passing;
F6-5.3, appended to `tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts`, runs at g4).

- In `my-bookings.html`, pass each pager's accessible name into the `#pager` template through its context, beside
  key and noun: the Upcoming pager is named "Upcoming pages", the Past pager keeps the signed "Pages". Change no
  data-comp, summary text, link or the kit pagination pattern.
- No test file changes; no reach, parity spec, screen.json, signed page or baseline change. No API, contract or
  package change; `package.json`, lockfiles, `angular.json` and tsconfig files are the orchestrator's.
- Gate the orchestrator runs: `npm run build`, `npm run lint`, `npm test` in `src/Aries.Bookings.Web` (as
  `npx -y -p node@24 npm …`), all passing. Run them yourself first. **Do not run the UiCheck e2e.** Nothing staged
  or committed.

## Lessons from earlier features

- F6/5: Give each landmark a screen can draw more than once (one pager per list) a name unique on the page, and test the page with every list over its page size.
- F6/4: Give every kit button inside a confirm dialog the data-comp its signed page gives it, default or disabled from the write state, and test each dialog button's data-comp in Vitest.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.

## Reply: one JSON object as your agent file says
