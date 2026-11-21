# F6 finding 1 · evidence

Source: gate g4 (`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`) exited 1 at HEAD 7aa6fb7
(gates.log 07:41:07): 255 passed, 17 failed, 46 did not run (the journeys project, which depends on both parity
projects). g1-g3 passed at the same HEAD (07:36-07:37). Run folder: `artifacts/e2e-runs/2026-11-21T07-37-26-387Z`,
copied with path prefixes and names scrubbed to `docs/trace/F6/findings/1-evidence/` (e2e.log, e2e.json, probe.log,
api logs, one error context per failure).

The same parity states failed on the red-web commit 9bfa40d (deferred red run, gates.log 07:32:24), as red should.

## The 17 failures, by first error

| Group | Tests (both widths unless named) | First error, verbatim |
|---|---|---|
| A | activity · ready, overflow, member-own | `entries shows seed.cateringItems[sandwich-platter].name` (ready), `[vegan-lunch-box]` (overflow), `[breakfast-pastries]` (member-own): `Expected substring: "Sandwich platter"`; the received row text lists only booking entries |
| B | admin-bookings · confirm, busy, cancelled | `booking-table has a status-tag component` · `Expected: 1 Received: 0` |
| B | admin-bookings · reject | `booking-table has a pagination component` · `Expected: 1 Received: 0` |
| C | admin-resource · loading | `utilisation-summary has a skeleton component` · `Expected: 1 Received: 0` |
| D | find · CON-10 · F5-4.8 · src/Aries.Bookings.Web/src/app holds no regex over CON-4 words … (1440 only) | `files outside core/time and the kit with a clock-time regular expression` · Received `["features/activity/activity/activity-words.ts"]` |

## Orchestrator note (an open question carried from green, not a conclusion)

The api-builder's green reply and the orchestrator's stop snapshot both name a seed question: the signed activity
pages show catering.ordered, user.deactivated, booking.released, UI and on-behalf entries that data-model C10 does
not name (lesson F4/1). Group A may be that question; the investigator decides.

No QA row. No words from David.
