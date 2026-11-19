# F4 finding 1 · evidence

Source: gate (npm test and e2e after green web), HEAD 8325f1f, run by the orchestrator on 2026-11-19.

## 1. `npm test` in src/Aries.Bookings.Web: 296/297

```text
 FAIL   aries-bookings-web  src/app/features/bookings/my-bookings/my-bookings.spec.ts > MyBookings > UX-2 · the booking list is aria-busy while it loads, and not after
AssertionError: expected 'true' not to be 'true' // Object.is equality
 ❯ src/app/features/bookings/my-bookings/my-bookings.spec.ts:75:51
     73|     await answer([bookings.interviewPrep], [bookings.kewInterview]);
     75|     expect(list()?.getAttribute('aria-busy')).not.toBe('true');
```

The spec's `reads()` is `backend.match(isRead)` (line 43); `HttpTestingController.match` removes the requests it
returns, so `answer()` (lines 49–53) finds none to flush.

## 2. `npm run e2e -- --ignore-snapshots` in tests/Aries.Bookings.Web.UiCheck: 146 passed, 25 failed, 9 did not run

Per test not passed: status | test | first lines of its error (from `artifacts/test-results/e2e.json`). The 9
"undefined" are the journeys project, which waits on the parity project.

```text
failed | RES-5 · admin-resource · block · preview · the real 409 lists Priya Shah’s Supplier meeting 24/11/2026 13:00–16:00 first, as signed, and cancels nothing | Error: POST …/blocks answered {"block":{…"kind":"Block","status":"Active","resource":{…"name":"Board Room"…  (201, nothing to clash with)
failed | RES-2 · admin-resource · retire preview reads Board Room’s future bookings from the real API: the seed’s five, soonest first | Expected: 5 rows in the impact list
failed | USER-2 · admin-resources · forbidden · Enter on Back to find opens /find in the app with no second resource read | Expected substring: "There is no page at /find."
failed | book · clash · 1440 | clash-panel not visible
failed | book · invalid · 1440 | booking-form shows the signed message line "End must be after the start. Pick an end after 14:10." Expected: true
failed | book · invalid · 390 | same
failed | booking · busy · 1440 | change-form Date Expected: "25/11/2026"
failed | booking · clash · 1440 | same
failed | booking · success · 1440 | same
failed | booking · forbidden · 1440 | booking-detail shows the signed message line "This booking isn’t yours." Expected: true
failed | A11Y-1 · booking · axe | change-form Date Expected: "25/11/2026"
failed | BOOK-4 · booking · the demo member opening Jordan Lee’s 820 gets the API’s 403 and the signed This booking isn’t yours. | GET /api/bookings/…0820 Expected: 403 (the API answers 404)
failed | BOOK-1 · booking · moving 828 to 24/11/2026 14:00–15:00 is refused with 409; … | change-form Date Expected: "25/11/2026"
failed | UX-2 · booking · a double click on Save change sends one PUT with exactly {start, end, attendees, title}; … | same
failed | booking · busy · 390 | same
failed | booking · clash · 390 | same
failed | booking · success · 390 | same
failed | booking · forbidden · 390 | "This booking isn’t yours." Expected: true
failed | my-bookings · ready · 1440 | booking cards Expected: 9
failed | my-bookings · cancelled · 1440 | same
failed | A11Y-1 · my-bookings · axe | same
failed | BOOK-6 · my-bookings · reads upcoming from=2026-11-23 sort=start and past to=2026-11-22 sort=-start, and shows Interview prep first | same
failed | BOOK-4 · my-bookings · Sam’s cancelled Retrospective stays in the past list: … | same
failed | my-bookings · ready · 390 | same
failed | my-bookings · cancelled · 390 | same
did not run (journeys): RES-5 admin blocks Board Room 02/12/2026 · RES-2 saving Pool Car 1 · BOOK-1 Thames seed slot · BOOK-9 one-click alternative · member books, changes and cancels Focus Pod 2 (UX-2, BOOK-6, UX-1, BOOK-5, BOOK-4)
```

## 3. Facts the orchestrator checked

- `src/Aries.Bookings.Persistence/Seed/DemoSeed.cs` writes users, resources and catering items but no bookings.
  data-model C10 (DATA-2) lists the seeded past and future bookings (Thames tomorrow 14:00–15:00, a Block on Kew),
  but DATA-2 is a rule of a later node in `docs/plans/build.dag.yaml` (the one with
  `rules: [UTIL-1, UTIL-2, UTIL-3, UTIL-4, AUDIT-2, API-4, DATA-2]`).
- e2e C1 (`docs/contracts/e2e.md`): the app under test runs with `Seed:Enabled=true`,
  `Clock:FixedNow=2026-11-23T10:00:00Z` and a fresh database; parity compares region text with
  `docs/design/fixture/seed.json`. The F4 specs read seed bookings by id (820, 828, …) from that file
  (`tests/Aries.Bookings.Web.UiCheck/support/bookings.ts`), and e2e C3 lists F4's `clash-alternative` journey as
  "Book the seed's taken slot (Thames tomorrow 14:00–15:00)".
- The web-builder's green notes name three spec defects: the my-bookings UX-2 unit spec (above); `book · invalid`
  types a 14:10 start that the kit time-field refuses, so no request and no 400 is ever sent; F3's admin-resources
  forbidden test expects "There is no page at /find." though F4 now routes /find (as its dispatch required).
- The `booking · …` change-form failures expect Date "25/11/2026" (seed 828), a booking the API does not have.
