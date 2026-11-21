# F6 finding 5 · evidence

Source: gate g4 (`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`) exited 1 at HEAD d96f6cd
(gates.log 12:31:28): 317 passed, 1 failed, 0 did not run. g1-g3 passed at the same HEAD (12:26-12:27). Every parity
state passed at both widths, so the journeys project ran for the first time in F6. Run folder:
`artifacts/e2e-runs/2026-11-21T12-27-40-101Z`, copied with path prefixes and names scrubbed to
`docs/trace/F6/findings/5-evidence/` (e2e.log, e2e.json, probe.log, api logs, the error context). This is the first g4
after F6/4's green (d96f6cd).

## The failure, verbatim

`[journeys] › journeys/app-shell.spec.ts:166:1 › A11Y-1 · app-shell · Sam on /bookings at 1440: one main holds every
data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation`

```text
Error: axe landmark-* violations
- Array []
+ Array [
+   "landmark-unique: section[aria-labelledby=\"mb-upcoming\"] > .k-pagination[aria-label=\"Pages\"][data-comp=\"pagination · pattern · first\"]",
+ ]
  at expectOneShellAroundTheScreen (journeys/app-shell.spec.ts:159:71)
```

The same journey failed on the deferred red tree 9bfa40d (orchestrator note from finding 1's event); at finding 1's
and finding 4's g4 the journeys did not run.

No QA row. No words from David.
