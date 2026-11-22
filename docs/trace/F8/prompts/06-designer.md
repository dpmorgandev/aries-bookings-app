# 06 · designer · F8 · green-web (kit) · round 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD db0531e)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

The kit's `ab-booking-card` draws the signed `released` variant from a booking with `releasedAt` set, and the kit's
`api-shapes.ts` `Booking` carries C9's `checkedInAt` and `releasedAt`.

## Task

Kit slice for F8, before the web builder (design-system C8 "How each is built"). Read `docs/contracts/
design-system.md` C3, C7, C8, `docs/contracts/api-contract.md` C9 (`Booking.checkedInAt`, `Booking.releasedAt`,
and that a released row's wire `status` is `Cancelled`), the sink's released part in `docs/design/stylekit/
components/booking-card/` and `.k-booking-card--released` in `kit/css/booking.css`, and the signed released pages
`docs/design/screens/my-bookings/released.html` and `docs/design/screens/booking/released.html`.

- `src/Aries.Bookings.Web/src/app/kit/api-shapes.ts`: add `checkedInAt: string | null` and `releasedAt: string |
  null` to `Booking` (UTC instants, as the other instants).
- `src/Aries.Bookings.Web/src/app/kit/booking-card/`: add the `released` state, read from `releasedAt` set (it wins
  over `cancelled`, since a released row's wire status is `Cancelled`), with the host class `k-booking-card--released`,
  the sink's parts, its words ("Released HH:mm: not checked in." with the time in London through
  `src/app/core/time/london-time.ts`, and the Released status tag), as the signed pages draw it. Update the class's
  doc line that says released waits for the API. The existing kit spec (`booking-card.spec.ts`) and the two F8 specs
  `features/bookings/my-bookings/my-bookings.check-in.spec.ts` and `features/bookings/booking/booking.invite.spec.ts`
  show what they expect of the card; do not change any spec.
- Add the released state to `/kit` if the sink page does not show it yet.

`npx -y -p node@24 npm test -- --include src/app/kit/booking-card/booking-card.spec.ts` passes, and `npm run build`,
`npm run lint` (in `src/Aries.Bookings.Web`) and `node .claude/scripts/design/audit-kit.mjs` (from the repo root)
exit 0. No spec, screen, `core/` or CSS change unless the sink needs a part it lacks (then say so: a CSS change runs
gD). Nothing staged or committed.

## Lessons from earlier features

- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.

## Reply: one JSON object as your agent file says
