# 07 · web-builder · bug3 · green-web · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 7fe1b82)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms for big meetings. |
| BOOK-6 | MUST | My bookings | A user sees their upcoming and past bookings. |
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- Every new spec from the red commits cf873bf and 1a35483 passes, with no test or assertion changed (29 failing now, 2 pins).
- The whole web suite stays green, and npm run build and npm run lint exit 0.
- Every signed state of assistant, booking, my-bookings, book and activity keeps its parity and baseline.

## Task

Green on the web side for bug3, a bug node over merged code. Follow the signed `docs/design/screens/<id>/screen.json` for
each screen, `docs/contracts/web-architecture.md`, `docs/contracts/screens.md`, `docs/contracts/design-system.md` and `docs/contracts/assistant.md`.
Work only in `src/Aries.Bookings.Web/src/app/`. The specs (the tests are the spec):

- `features/assistant/assistant-panel/assistant-panel.composer.spec.ts` (AGENT-1): Enter sends; Shift+Enter adds a
  newline; no send while an input method composes (isComposing, or keyCode 229), when the box is blank, or while a turn
  is in flight.
- `features/assistant/assistant-panel/assistant-panel.follow.spec.ts` (AGENT-4): each proposal card directly after the
  reply that made it, inside the chat log. **David's screen ruling, 2026-11-22:** "Cards under replies; signed states
  unchanged (Recommended)". Each card keeps its `data-region="proposal"` wrapper; a signed state with one proposal keeps
  its parity. Confirming a cancellation or change in the panel updates the booking page open behind it, with no reload.
- `features/activity/activity/activity.resource-chip.spec.ts` (AUDIT-2): opened for a resource, the one filter chip
  reads exactly `Resource: <name>`. **David's signed words, 2026-11-22:** "\"Resource: Board Room\" (Recommended)".
  The name comes from the cached resources list (ResourcesService.list(), UX-3), with no read of the one resource, and
  no chip names a booking. Use the User and Channel chips' style.
- `features/bookings/book/book.nudge-states.spec.ts` (UTIL-4): the nudge region only in its signed state. It is never
  drawn while busy, invalid, after success, or after a failed nudge read.
- `features/bookings/booking/booking.next-booking.spec.ts` (BOOK-6): moving from one booking to the next clears the old
  booking's card and regions at once; a 404 or 500 shows only its error, and the title is Booking.
- `features/bookings/my-bookings/my-bookings.check-in-owner.spec.ts` (BOOK-7): the check-in region lists only the
  caller's own bookings, so for an admin, never another person's.

The new journey `tests/Aries.Bookings.Web.UiCheck/journeys/assistant-composer.spec.ts` runs at g4; do not run the e2e.
Run the specs with `npm test -- --include <spec>` in `src/Aries.Bookings.Web` (node 24). Any new package goes in
`requests[]`. Don't change any test. List refactor candidates in your JSON. Nothing staged or committed.

## Lessons from earlier features

- F8/5: When a brief or criterion asks for a caught exception to be logged, name architecture C10. Tell the builder to log SecretRedactor.Redact(exception.ToString()) with no exception object attached, and the tester to throw a message that holds a secret and check every captured line and exception text for it.
- F8/4: When a route answers 404 for a kind (a Block), check the kind before the owner-or-admin check, and test that 404 as a Member, another Admin and the maker.
- F8/3: When a C2.8 words row is signed after a red step, re-brief that side's tester to assert each title and detail exactly with Problem.AssertWords, with a BST date for any London HH:mm, before the builder is dispatched.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.
- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F6/9: When a test asks for a read's query exactly, leave out API-4's paging defaults (page=1, pageSize=25) first, as src/testing/requests.ts queryOf does, so that paging never counts as a filter.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/7: When two contracts give the same threshold differently, take the edge case to David before red and pin it with a test; never let a brief pick a side and leave the edge unpinned.

## Reply: one JSON object as your agent file says
