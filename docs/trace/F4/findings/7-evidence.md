# F4 finding 7 · evidence

Source: gate (e2e after findings 4–6's fixes), HEAD after "feat(F4): finding 4, the retire preview asks for
Active,Pending", run by the orchestrator on 2026-11-19.

`npx -y -p node@24 npm run e2e -- --ignore-snapshots` in tests/Aries.Bookings.Web.UiCheck: **178 passed, 1 failed,
3 did not run**. Every parity test passed, so the journeys project ran for the first time in F4. Before: 169 passed,
4 failed, 9 did not run.

```text
✘ [journeys] › journeys\member-books.spec.ts:75:3 › a member books, changes and cancels Focus Pod 2 ›
  BOOK-6 · My bookings shows the new booking as Focus Pod 2, 24/11/2026 14:00–15:00, linked to its page
  Error: expect(locator).toHaveCount(expected) failed
  Locator: locator('[data-region="booking-list"] [data-comp^="booking-card"]').filter({ hasText: 'Team workshop' })
  Expected: 1  Received: 2
  14 × locator resolved to 2 elements
  at journeys\member-books.spec.ts:82:24
```

## Facts the orchestrator checked

- seed.json holds no booking titled "Team workshop" for Sam Okafor (0 rows).
- `member-books.spec.ts:17` and `clash-alternative.spec.ts:12` both take `title = clashVariant.request.title`
  ("Team workshop", variant clash-409). Both sign in as Sam (Member). clash-alternative books Thames
  24/11/2026 13:00–14:00 (expects 201, line 57); member-books books Focus Pod 2 24/11/2026 14:00–15:00.
- `playwright.config.ts`: `workers: 2`, `retries: 0`, `fullyParallel: false`. The journeys share one seeded
  database for the run.
