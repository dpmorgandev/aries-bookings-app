# 15 · web-builder · F6 · green · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD b456490)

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

- Finding F6/4 (`docs/trace/F6/findings/4.json`): F6-4.1 to F6-4.3 hold.

## Task

Green for finding F6/4. Read the finding in full. The failing tests are the four `BOOK-4 · F6-4.1 · …` and
`CON-9 · F6-4.2 · …` cases in
`src/Aries.Bookings.Web/src/app/features/bookings/admin-bookings/admin-bookings.spec.ts`.

- In `admin-bookings.html`, give the cancel-any dialog's Keep button and the reject dialog's Keep button the kit
  button data-comp: `button · primitive · disabled` while any write is in flight, `button · primitive · default`
  otherwise, the same pattern as the approvals row buttons. Leave the danger buttons without a data-comp, as the
  signed pages draw them (`docs/design/screens/admin-bookings/confirm.html`, `busy.html`, `reject.html`).
- No test file changes; no reach, parity spec, screen.json, signed page or baseline change. No API, contract or
  package change; `package.json`, lockfiles, `angular.json` and tsconfig files are the orchestrator's.
- Gate the orchestrator runs: `npm run build`, `npm run lint`, `npm test` in `src/Aries.Bookings.Web` (as
  `npx -y -p node@24 npm …`), all passing. Run them yourself first. **Do not run the UiCheck e2e.** Nothing staged
  or committed.

## Lessons from earlier features

- F6/4: Give every kit button inside a confirm dialog the data-comp its signed page gives it, default or disabled from the write state, and test each dialog button's data-comp in Vitest.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.

## Reply: one JSON object as your agent file says
