# 33 · web-builder · F6 · green · round 3

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD ff22bfb)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms for big meetings. |

## Task

Green for finding F6/10. Read it in full. The failing tests are the two `UTIL-4 · F6-10.2 · after Book Board Room is
refused …` cases in `src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts` (F6-10.1 in UiCheck runs at
g4; the before-submit F6-10.2 case passes now and must keep passing).

- In `book.ts`, make `isNudging` false while the last booking attempt's refusal is on screen (a 422 with
  violations, a 409 clash, a 400 with field issues, or any other refusal banner), so the nudge shows only in the
  signed nudge state. It still hides on Keep and on success as now. Change nothing in the availability read or in
  Switch/Keep. Change `book.html` only if needed.
- No test file changes; no reach, parity spec, screen.json, signed page or baseline change. No API, contract or
  package change; `package.json`, lockfiles, `angular.json` and tsconfig files are the orchestrator's.
- Gate the orchestrator runs: `npm run build`, `npm run lint`, `npm test` in `src/Aries.Bookings.Web` (as
  `npx -y -p node@24 npm …`), all passing. Run them yourself first. **Do not run the UiCheck e2e.** Nothing staged
  or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F6/6: Format a stored value as a time only when it parses to a valid instant (better still, only for fields known to be instants), and test text that is shaped like an instant but is not a real date.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.

## Reply: one JSON object as your agent file says
