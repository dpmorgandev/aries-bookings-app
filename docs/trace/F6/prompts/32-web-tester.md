# 32 · web-tester · F6 · red · round 3

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD ebf751c)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms for big meetings. |

## Acceptance

- Finding F6/10 (`docs/trace/F6/findings/10.json`): F6-10.1 and F6-10.2 hold.

## Task

Red for finding F6/10. Read the finding in full. Tests only; no production code.

- **F6-10.2 (Vitest, the book component spec under `src/Aries.Bookings.Web/src/app/features/bookings/book/`):** with
  the criterion's Board Room data and an availability answer naming Focus Pod 2 as smallerAlternative, the nudge is
  rendered before any submit (with 'Switch to Focus Pod 2' and 'Keep Board Room'); after the POST answers (a) 422
  with violations and (b) 409 BOOK-1 with alternatives, no `[data-region="nudge"]` is rendered and the
  violation-list or clash-panel is shown. Use the spec's existing request helpers.
- **F6-10.1 (UiCheck):** in `tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts`, after the existing book ·
  violation reach and its parity check, assert `[data-region="nudge"]` has count 0 and that error-summary,
  rules-panel, violation-list and catering are each present once. **This edit is allowed** as an exception to "never
  change earlier tests": it adds checks after an existing reach and weakens nothing. Do not add a general
  "unlisted regions absent" rule to `parity.ts`. Change no reach, fixture, baseline or screen.json. It must
  type-check. The screenshot half of F6-10.1 is the existing baseline; touch no snapshot file.
- Each new check must fail at HEAD (the before-submit nudge case in F6-10.2 may pass; say so, it guards). Titles
  start `UTIL-4 · F6-10.x · `.
- `npm run build`, `npm run lint` and `npm test` in `src/Aries.Bookings.Web` (as `npx -y -p node@24 npm …`).
  **Do not run the UiCheck e2e**: the orchestrator runs it with David's web guard off. The orchestrator owns
  `package.json`, lockfiles, `angular.json` and tsconfig files. Nothing staged or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F6/9: When a test asks for a read's query exactly, leave out API-4's paging defaults (page=1, pageSize=25) first, as src/testing/requests.ts queryOf does, so that paging never counts as a filter.
- F6/7: When two contracts give the same threshold differently, take the edge case to David before red and pin it with a test; never let a brief pick a side and leave the edge unpinned.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.

## Reply: one JSON object as your agent file says
