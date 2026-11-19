# F4 finding 4 · evidence

Source: gate (e2e after finding 1's seed fix), HEAD after "feat(F4): finding 1, the demo seed writes seed.json's
bookings", run by the orchestrator on 2026-11-19.

`npx -y -p node@24 npm run e2e -- --ignore-snapshots` in tests/Aries.Bookings.Web.UiCheck: **169 passed, 4 failed,
9 did not run** (the journeys project waits on parity). Before the seed fix: 146 passed, 25 failed.

```text
failed | RES-2 · admin-resource · retire preview reads Board Room’s future bookings from the real API: the seed’s five, soonest first
  expect(locator).toHaveCount(expected) failed
  Locator: locator('[data-region="retire"]').locator('[data-comp^="impact-list"] tbody tr')
  Expected: 5  Received: 4

failed | my-bookings · cancelled · 1440   (and the same at 390)
  booking-list shows seed.cateringItems[vegan-lunch-box].name
  expect(received).toContain(expected)  Expected substring: "Vegan lunch box"
  Received string: "Upcoming · 4 Mon 23/11/2026 10:15–11:15 Focus Pod 1 … Past · 111 Wed 18/11/2026 09:15–11:15 Focus Pod 1 …"

failed | A11Y-1 · my-bookings · axe
  expect(received).toEqual(expected)
  - Array []
  + Array [ "my-bookings · loading · 1440 · focus: nothing took focus",
            "my-bookings · loading · 390 · focus: nothing took focus" ]
```

## Facts the orchestrator checked

- The api-tester's notes for finding 1 (red commit "test(F4): finding 1, red for the seeded bookings") said
  admin-resource's `futureBookings` sends `status=Active`, which on the wire is Confirmed only, so it drops seed 821
  (Board Room, Pending, Design review): 4 rows, not 5.
- Catering lines are out of F4 (David's ruling 2026-11-19 in `docs/plans/build.plan.md` §Rulings: "Catering lines
  and F6's utilisation shaping and acceptance stay in F6"; the builder did not seed them). RES-4 is not an F4 rule.
- The failing check is e2e C1 check 6 (text vs fixture: each `fixture[]` field of the region appears in its text).
