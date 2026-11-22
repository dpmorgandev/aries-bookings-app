# 07 · web-builder · F8 · green-web · round 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD after "feat(F8): kit released booking card")

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

- Every test in the red web commits passes: `052223c` and `ffd6371` (`git show <sha> --stat` lists the files: the
  Vitest specs `features/bookings/my-bookings/my-bookings.check-in.spec.ts` and
  `features/bookings/booking/booking.invite.spec.ts`, and the UiCheck specs). The 582 Vitest tests passing now
  stay green.
- Every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state (DAG).
- David's ruling "Data decides": the my-bookings check-in region shows on every row that qualifies (owner,
  Confirmed room booking, inside the window) in every state; booking calendar-invite shows on every loaded Booking
  page (ready, busy, confirm, clash, success, pending, violation) and never for a Block, cancelled, released,
  loading, error or forbidden.

## Task

Green on the Angular side for F8: my-bookings region `check-in` and booking region `calendar-invite`, plus the
released states of both screens, from the kit and the signed `docs/design/screens/my-bookings/screen.json` and
`docs/design/screens/booking/screen.json`, wired to the API, per `docs/contracts/web-architecture.md` (C2–C8,
C11), `docs/contracts/screens.md`, `docs/contracts/design-system.md` (C8, the busy-state rule) and
`docs/contracts/api-contract.md` (C2.8 check-in rows, C8.6, C8.6.1, C8.6.2, C9). The API is green at db0531e.

- `core/api` `Booking` gains `checkedInAt` and `releasedAt` (C9); the booking service gains the check-in POST (no
  body, no Idempotency-Key) and the invite download. The kit's `ab-booking-card` already draws `released` from
  `releasedAt` (the designer's commit); its two kit fields are optional only because `core/api` lacked them, so
  say in your notes once they are set, and do not edit the kit (it is the designer's).
- The invite link: the route is Owner/Admin and the token rides only on HttpClient (web-architecture C6), so a click
  fetches the `.ics` through the app's client and saves it as `aries-booking-<id>.ics`; the `href` stays the C8.6.2
  route with `download`, as the specs pin.
- Check-in: the window on the app's clock, every check-in button disabled with `aria-busy` while any one is in
  flight (lesson F4/9), the 409 and 422 BOOK-7 words from the API's problem shown in the region with the rule ID,
  the list kept (lesson F3/11).
- Build so the UiCheck specs can pass, but **do not run UiCheck**: the orchestrator runs it at g4 with David's web
  guard off. Never write a baseline.
- `npx -y -p node@24 npm test`, `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` exit 0.

The web-tester's notes, for you to check against the tests, not to take on trust:
- No signed words exist for a checked-in booking; the tests require the text "Checked in" and no button.
- The signed booking page's invite href `/api/bookings/<id>/invite.ics` predates C8.6.2; follow the contract.
- The BOOK-7 journey books as Priya (admin) for herself and expects her My bookings to list her booking; it checks
  Sam's 838 is not offered to her.
- The signed my-bookings pages leave out the "For <name>" meta line; the kit card always shows it (the designer's
  note). Follow the signed screens where the tests pin it, and name what you did.

Out of scope: the API, the kit, specs. Nothing staged or committed. Package changes go in `requests[]`.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.

## Reply: one JSON object as your agent file says
