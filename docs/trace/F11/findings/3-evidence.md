# F11 finding 3 · evidence

Source: gate g4, the one retry FAIL-1 allows after F11/2 (environment), HEAD 0bd42ea (code as 514bfea), run folder
`artifacts/e2e-runs/2026-11-20T02-38-19-883Z` (raw copy kept, ignored).

```text
2026-11-20T02:41:10Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 193 passed (2.5m) ) · exit 1 · HEAD 0bd42ea
  ✘  188 [journeys] › journeys\app-shell.spec.ts:98:1 › A11Y-1 · app-shell · Sam on /bookings at 390: Tab from the top focuses the skip link, Enter moves focus to the shell’s main, and the next Tab reaches the booking list’s first control, not a nav link (15.3s)
  ✘  195 [journeys] › journeys\app-shell.spec.ts:133:1 › USER-2 · app-shell · Sam signs out from /bookings: … (15.4s)
  2 failed
  193 passed (2.5m)
```

Both fail on the same step:

```text
Error: GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn
expect(locator).toHaveCount(expected) failed
Locator:  locator('[data-region="booking-list"] [data-comp^="booking-card"]')
Expected: 9
Received: 10
  33 × locator resolved to 10 elements
```

Every parity test passed in this run (no sign-in stall). The web builder's report for green round 2
(`06-web-builder.md`) saw `USER-2 · app-shell · Sam signs out` fail the same way once (expected 9, got 10) and pass
in its next run. The journeys project runs its specs against one seeded app (`journeys/member-books.spec.ts` and
`journeys/clash-alternative.spec.ts` book as a Member).

Files: `3-evidence/e2e.log`, the two error contexts, `3-evidence/api.stdout.log`, `3-evidence/api.stderr.log`
(paths as `<repo>`; machine and user names searched for, none present).
