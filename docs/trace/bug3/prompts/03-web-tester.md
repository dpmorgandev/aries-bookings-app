# 03 · web-tester · bug3 · red-web · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD fca990a)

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

- t1: a failing test reproduces each web-side symptom below, tagged with its Rule, and fails for the reported reason.
- Every corrected behaviour below is pinned; no existing test or baseline is weakened or changed.

## Task

Red on the Angular side for bug3, a bug node over merged code. Each item is a defect in built screens. Follow
`docs/contracts/testing.md` (C9, C10), `docs/contracts/e2e.md` (C1 parity, axe; C2 naming),
`docs/contracts/web-architecture.md`, `docs/contracts/assistant.md` (C5 proposals, C7 the UI follows the agent),
`docs/contracts/api-contract.md` (C8, C9), `docs/contracts/screens.md` and the signed
`docs/design/screens/<id>/screen.json` for assistant, booking, my-bookings, book and activity. The API side is red
already (commits 54d06eb, fca990a); the web side reads the API as it is now, plus `docs/contracts/assistant.md`
C2's new tool shapes, which do not reach the web.

Web-side items (node numbering):

- **1 · AGENT-1, A11Y-1 — the assistant composer.** Enter adds a newline instead of sending. Wanted: Enter sends
  (when the message is not empty and no turn is in flight), Shift+Enter adds a newline, IME composition never sends.
  At a short window (1440 × 540) and at 390 wide, the Send button sits below the fold. Wanted: the composer and Send
  stay in view without scrolling the page while the log scrolls. Vitest for the key handling; an e2e or parity
  check at 1440 × 540 that Send's bounding box is inside the viewport.
- **2 · AGENT-4 — proposal cards in the log.** Cards collect at the end of the conversation instead of under the
  reply that made them. Wanted: each card stays directly after the assistant turn that returned it, also after later
  turns arrive. Vitest over the chat-log with two turns, each with a proposal.
- **3 · AGENT-4 — the page behind the panel.** After "Confirm cancellation" in the panel, the booking page already
  open behind it still shows Confirmed until reloaded. Wanted: the open booking page shows the new status (re-read
  or updated from the confirmation's result) without a reload; same for a confirmed change.
- **4 · AUDIT-2 — the Activity chip.** Activity opened with a resource id as `entityId` labels the filter chip
  "Record: Board Room 23/11/2026 15:00–17:00" (one booking). Wanted: when `entityId` is a resource, the chip names
  the resource. Check the activity screen.json for the chip's signed words; if no signed words cover a resource
  chip, say so in `notes` and test only that it does not name a booking.
- **10 · UTIL-4 — the book nudge.** The nudge region draws beside a 422, a 409 or a success when the availability
  read failed (`book.html` nudgeProblem branch), and `submit()` clears the problem before the POST, so the nudge
  returns while a write is in flight and on a client-side shape error. Wanted: the nudge shows only in its signed
  states; test its absence in busy, invalid, a 422, a 409, success, and nudge-read-error followed by a refusal.
- **11 · BOOK-7, BOOK-6 — my-bookings and booking.**
  - The my-bookings check-in region lists every row with `releasedAt`, with no owner or age check, so an admin's
    list or old past pages fill it. Wanted: the region lists only the caller's own room bookings that can be checked
    in now or were released recently. Read the my-bookings screen.json and api-contract C8.6.1 for what "recent"
    is. If neither says, test only the owner check and name the gap in `notes`.
  - The booking page keeps the previous booking's change, cancel and history regions on screen while the next id
    loads or fails. Wanted: navigating from one booking to another clears them until the new booking answers, and a
    failed read shows only the error.

Rules for the step:

- Every rule test title starts `<ID> · `. Throwing shells only where a spec needs a member to compile.
- Prefer the seeded API for e2e. Route a call only where the seed can't give the state, using the API's real shapes.
  Lesson F4/7 applies: a journey finds its own write by the id the API returned.
- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` exit 0, and `npm test` shows each new rule spec
  failing. Run web commands as `npx -y -p node@24 npm …`. **Do not run the UiCheck e2e.** The orchestrator runs it at
  g4 with David's web guard off. Make new UiCheck specs type-check, and say they weren't run. Never write a
  baseline.
- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files; any change to them is a
  `requests[]` item. No secrets as literals. Nothing staged or committed.

## Lessons from earlier features

- F8/3: When a C2.8 words row is signed after a red step, re-brief that side's tester to assert each title and detail exactly with Problem.AssertWords, with a BST date for any London HH:mm, before the builder is dispatched.
- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F6/9: When a test asks for a read's query exactly, leave out API-4's paging defaults (page=1, pageSize=25) first, as src/testing/requests.ts queryOf does, so that paging never counts as a filter.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/7: When two contracts give the same threshold differently, take the edge case to David before red and pin it with a test; never let a brief pick a side and leave the edge unpinned.
- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.

## Reply: one JSON object as your agent file says
