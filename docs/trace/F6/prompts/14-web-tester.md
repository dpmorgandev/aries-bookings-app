# 14 · web-tester · F6 · red · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD e4f4122)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UTIL-2 | MUST | Usage history | All bookings, filterable by resource, user, type and date range, including cancelled ones with who and why. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |

Touched (already built; keep green, extend only where F6 reads them):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-4 | MUST | Cancel | The booker cancels their own; an admin cancels any, with a reason. A cancelled booking frees its slot and stays in history. Cancelling twice → 409. |
| CON-9 | COULD | Requires approval | Booking starts `Pending`; an admin approves or rejects. Pending bookings hold the slot. |

## Acceptance

- Finding F6/4 (`docs/trace/F6/findings/4.json`): F6-4.1 and F6-4.2 hold. (F6-4.3 is the UiCheck parity, unchanged;
  the orchestrator runs it at g4.)

## Task

Red for finding F6/4. Read the finding in full. Tests only; no production code.

- In `src/Aries.Bookings.Web/src/app/features/bookings/admin-bookings/admin-bookings.spec.ts`, add Vitest cases
  asserting exactly F6-4.1's and F6-4.2's `then`: in the cancel-any dialog (seed 828, Ben Carter, Thames) and the
  approvals reject dialog (seed 821, Aisha Rahman, Board Room), the Keep button is the region's only element whose
  data-comp starts `button ·`, `button · primitive · default` with no write in flight and `button · primitive ·
  disabled` (and disabled) while the POST is held; the danger button (Cancel / Cancelling…, Reject) carries no
  data-comp; in reject the row's Approve and Reject buttons are not drawn.
- They must fail at HEAD. Titles start `BOOK-4 · F6-4.1 · ` and `CON-9 · F6-4.2 · `.
- Never change a parity check, a reach, a fixture, a baseline or screen.json. No UiCheck file changes.
- `npm run build`, `npm run lint` and `npm test` in `src/Aries.Bookings.Web` (as `npx -y -p node@24 npm …`).
  **Do not run the UiCheck e2e.** The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files.
  Nothing staged or committed.

## Lessons from earlier features

- F6/4: Give every kit button inside a confirm dialog the data-comp its signed page gives it, default or disabled from the write state, and test each dialog button's data-comp in Vitest.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.

## Reply: one JSON object as your agent file says
