# bug2 finding 1 · evidence

Source: gate g4 after green, HEAD 11625b7, and review round 1 (reviewer FAIL R1: `docs/trace/bug2/verdicts/1-reviewer.json`).

## The failed gate (gates.log line 12)

```text
2026-11-19T22:26:31Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24) ( 173 passed (2.3m) ) · exit 1 · HEAD 11625b7
```

The orchestrator read this from that run's `artifacts/test-results/e2e.log` before it was overwritten:

```text
  2 failed
    [1440] › parity\book.spec.ts:123:1 › BOOK-1 · book · Thames 24/11/2026 14:00–15:00, the seed's taken slot, is refused by the API with 409 and the clash panel names 14:00–15:00
    [1440] › support\suite.ts:19:7 › booking · ready · 1440
  10 did not run
  173 passed (2.3m)

  1) [1440] › parity\book.spec.ts:123:1 › BOOK-1 · book · Thames 24/11/2026 14:00–15:00 …
    Test timeout of 30000ms exceeded.
```

From the first failure's `error-context.md`, the page snapshot at timeout: the book page for Thames had rendered.
It showed "Back to results" (/find), heading "Thames", "6 / 8 people / seats", "Room · London office · L4, 8 seats ·
Times are UK time.", and the Request region with the Date field. So the page loaded, and the test was still waiting
on a later step (the submit and the 409 clash panel) when the 30 s ran out. The orchestrator did not copy the
second failure's (booking · ready · 1440) context before it was overwritten.

**What was lost, and why:** the full e2e.log, both error contexts and the traces were overwritten. The
orchestrator re-ran the gate script instead of going to FAIL-1, and that script writes to the same paths. That is
reviewer finding R1, and the orchestrator owns it.

## Runs since, logs kept

| When (UTC) | Command | Result |
|---|---|---|
| 22:28 | `npm run e2e -- --ignore-snapshots parity/book.spec.ts parity/booking.spec.ts` | 43/43 in 29.8 s (`artifacts/bug2-g4-rerun.log`) |
| 22:31 | full g1-g5 (gates.log 22) | e2e 185/185 in 1.9 m |
| 22:37 | `npm run e2e -- --ignore-snapshots`, run 1 | 185/185 in 1.7 m (`artifacts/bug2-evidence/e2e-run1.log`) |
| 22:39 | the same, run 2 | 185/185 in 1.8 m (`artifacts/bug2-evidence/e2e-run2.log`) |

So the two failing tests passed in 4 of 4 later runs, all at the same HEAD 11625b7.

## What bug2 changed

Only `src/Aries.Bookings.Web/src/app/app.routes.ts` (+1 line: `{ path: '', pathMatch: 'full', redirectTo: 'find' }`)
and two new tests (`app.routes.spec.ts`, `journeys/signed-out-root.spec.ts`). Neither failing test opens `/`. Both
go straight to `/book?…` and `/bookings/<id>`.

## The same symptom, earlier

During F4's finding 11 kit work (F4 prompt 49), the designer's full e2e run had 2 failures. Both were 30 s
timeouts, at 'admin-resource · busy · 390' and 'admin-resources · ready · 390', both in test sign-in or
`page.goto`, not in a layout check. A re-run of `parity/admin-resource*` passed 49/49. Those were different tests on
different screens, on the same Windows machine, under the same Playwright config (`retries: 0`, 30 s test
timeout). That run was not followed up either.

## Machine load at 22:26

Load around the time of the failure, from the orchestrator's own commands: the g1–g3 builds and test runs had just
finished in the same script (g3 runs Postgres in Docker through Testcontainers). The F4 QA app and its Postgres
container had been stopped earlier (20:49). No other e2e run was in progress.
