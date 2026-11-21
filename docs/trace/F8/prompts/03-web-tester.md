# 03 · web-tester · F8 · red-web · round 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD f1e5972)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

- Every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state (DAG).
- The check-in and invite calls follow `docs/contracts/api-contract.md` C8.6, C8.6.1, C8.6.2 and C9
  (`Booking.checkedInAt`, `Booking.releasedAt`) exactly as the red api tests at f1e5972 pin them.

## Task

Red on the Angular side for F8, following `docs/contracts/testing.md` (C9, C10), `docs/contracts/e2e.md` (C1
parity, pixel baselines, axe; C2 naming), `docs/contracts/web-architecture.md` (C2–C7, C11), `docs/contracts/
api-contract.md` (C8.6 with C8.6.1 and C8.6.2, C9), `docs/contracts/screens.md` and the signed screens.

- **Screens and regions in scope** (DAG): my-bookings region `check-in` (button, status-tag; states ready, busy,
  released) and booking region `calendar-invite` (a link; state ready). Extend the existing parity specs
  `parity/my-bookings.spec.ts` and `parity/booking.spec.ts`; never change earlier tests or baselines. Take the
  states those specs left to this node: my-bookings busy and released, booking released, plus the region's
  presence in my-bookings ready and booking ready. Each signed `docs/design/screens/<id>/screen.json` lists the
  states, regions, words and fixture fields; match its words exactly (the check-in line, "Released 10:30: not
  checked in within 15 min of the start.", "Download the calendar invite (.ics)", the booking released line).
  Lesson F6/10: a conditional region (the check-in button, the released line) shows only in the states its
  screen.json lists; test its absence in the other signed states reached with data that would trigger it (a car
  booking, a booking outside the window, a checked-in booking). Name in your notes which states you took and how
  each is reached.
- **Reaching states:** prefer the real seeded API (lesson F4/5: match each state's screen.json fixture to seed.json
  and the red api tests; seeded 838 is Sam's Focus Pod 1 at 10:15, seeded 770 and 771 are Released). Use `hold()`
  for busy. Route a call only where the seed cannot give the state, with the API's real response shapes, and say
  which in your notes.
- **Parity:** one test per state × width titled `<screen> · <state> · <width>`, calling `expectParity` and ending
  with the `toHaveScreenshot` call e2e C1 names.
- **e2e journeys** (new `journeys/check-in.spec.ts`): BOOK-7, the owner checks in from My bookings and the row shows
  checked in, read back with `request` from the API; BOOK-8, the booking page's invite link downloads
  `aries-booking-<id>.ics` whose body holds `UID:<id>@aries-bookings`. Lesson F4/7: each journey makes its own
  booking through the API and finds it by the id the API returned; never check in, release or change a seeded row
  that a parity spec shoots.
- **Vitest specs** beside the code: the check-in button shows only for an owner's Confirmed room booking inside the
  window (15 min before to 15 min after start, on the app's clock), posts once to `POST /api/bookings/{id}/check-in`
  and is `disabled` with `aria-busy="true"` in flight (UX-2; lesson F4/9: with several rows, a click on a second row's button while one is in flight), then shows the
  checked-in status; 409 and 422 BOOK-7 show their rule ID and the problem's words (lesson F3/11: show the error,
  keep the list); a booking with `releasedAt` shows the released line with the time in UX-1 form; the invite link's
  `href` is the C8.6.2 route for that id with a `download` attribute, and is absent for a Block. Mocks use the API's
  real problem bodies; URLs and bodies checked with exact equality.
- Every test title for a rule starts `<ID> · `. Throwing shells only: components, services and routes a spec needs
  to compile, with no behaviour.
- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` must exit 0; `npm test` must show each new rule spec
  failing. Run web commands as `npx -y -p node@24 npm …`. **Do not run the UiCheck e2e**: the orchestrator runs it at
  g4 with David's web guard off. Make the new UiCheck specs type-check and say they were not run. Never write a
  baseline.
- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.
- No secrets, keys or passwords as literals. Nothing staged or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F4/7: Have every e2e journey find its own write by the id the API returned, never by a title, name or slot that another journey on the one shared seeded database may also write, and prove it with a --workers=1 journeys-only run.
- F4/5: Before you brief or rule on a node's seed scope, list every in-scope state's screen.json fixture sources and match each one to what the node's seed and API serve. Fill a later node's field (catering) from seed.json on the real read rather than dropping the state.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.

## Reply: one JSON object as your agent file says
