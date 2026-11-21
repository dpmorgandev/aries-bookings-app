# F6 finding 4 · evidence

Source: gate g4 (`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`) exited 1 at HEAD dd6adde
(gates.log 12:13:08): 266 passed, 6 failed, 46 did not run (the journeys project, which depends on both parity
projects). g1-g3 passed at the same HEAD (12:08-12:09). Run folder: `artifacts/e2e-runs/2026-11-21T12-09-33-163Z`,
copied with path prefixes and names scrubbed to `docs/trace/F6/findings/4-evidence/` (e2e.log, e2e.json, probe.log,
api logs, one error context per failure). This is the first g4 after the FAIL-1 re-entry for findings F6/1-F6/3
(green commits 48994c6 web, 61623b8 api; UiCheck reach edits in 06c322f).

The 11 other g4 failures of finding 1's event now pass: activity ready, overflow and member-own (F6-1.4),
admin-bookings cancelled, admin-resource loading (F6-3.3) and the find F5-4.8 guard (F6-2.4), at both widths.

## The 6 failures, by first error

| Tests (both widths) | First error, verbatim |
|---|---|
| admin-bookings · confirm | `cancel-any has a button component` · locator `[data-region="cancel-any"]` `[data-comp="button"], [data-comp^="button ·"]` · `Expected: 1 Received: 0` (parity.ts:210) |
| admin-bookings · busy | `cancel-any has a button component` · same locator · `Expected: 1 Received: 0` (parity.ts:210) |
| admin-bookings · reject | `approvals has a button component` · locator `[data-region="approvals"]` `[data-comp="button"], [data-comp^="button ·"]` · `Expected: 1 Received: 0` (parity.ts:210) |

At finding 1's g4 (HEAD 7aa6fb7) confirm and busy stopped earlier, at `booking-table has a status-tag component`,
and reject at `booking-table has a pagination component`; so these checks first ran in this event.

No QA row. No words from David.
