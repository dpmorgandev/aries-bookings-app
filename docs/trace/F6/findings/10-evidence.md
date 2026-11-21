# F6 finding 10 · evidence

Source: QA step 6 (`/qa F6`, UI check), QA row "UI check · changed baselines". In `tests/Aries.Bookings.Web.UiCheck`:
`npm ci` (exit 0), then
`E2E_SHOTS=admin-utilisation,admin-bookings,activity,book,admin-resource,booking npm run e2e -- --update-snapshots=missing`
exited 1 at HEAD 18f28e5 (run 14:00-14:07 UTC): 249 passed, 24 failed; the journeys did not run (they depend on the
parity projects). Run folder `artifacts/e2e-runs/2026-11-21T14-00-49-319Z`, copied scrubbed to
`docs/trace/F6/findings/10-evidence/` (the 24 diff images in `diffs/`; the actual and expected images stay in the
run folder's `test-results/`). The same HEAD passed g1-g6 at 13:52-14:00 (gates.log), g4 being
`npm run e2e -- --ignore-snapshots`: 320 passed, so every behaviour check passes and only screenshot comparisons fail.

New baselines written by `--update-snapshots=missing` (screens first shot in F6, no fail): activity, admin-bookings,
admin-utilisation, and book · nudge (1440 and 390). The live API calls (Q1-Q20, SPA) and the Postman smoke (six
folders, 0 failed requests) all answered as expected before this step.

## The failures, verbatim (Playwright toHaveScreenshot)

```text
admin-resource · ready · 1440      | Expected 1440x1768, received 1440x1966. 281563 px (0.10) differ
admin-resource · busy · 1440       | Expected 1440x2363, received 1440x2560. 280549 px (0.08)
admin-resource · success · 1440    | Expected 1440x2159, received 1440x2357. 281977 px (0.09)
admin-resource · violation · 1440  | Expected 1440x1933, received 1440x2131. 281563 px (0.10)
admin-resource · preview · 1440    | Expected 1440x2743, received 1440x2941. 281563 px (0.07)
admin-resource · confirm · 1440    | Expected 1440x2363, received 1440x2560. 280431 px (0.08)
book · violation · 1440            | Expected 1440x1154, received 1440x1386. 345247 px (0.18)
booking · clash · 1440             | Expected 1440x1374, received 1440x1430. 80918 px (0.04)
booking · success · 1440           | Expected 1440x900,  received 1440x919.  28235 px (0.03)
admin-resource · ready · 390       | Expected 390x3095, received 390x3314. 79170 px (0.07)
admin-resource · loading · 390     | 1262 px (0.01) differ, same size
admin-resource · busy · 390        | Expected 390x3857, received 390x4075. 79206 px (0.05)
admin-resource · success · 390     | Expected 390x3693, received 390x3912. 79584 px (0.06)
admin-resource · violation · 390   | Expected 390x3354, received 390x3573. 79170 px (0.06)
admin-resource · preview · 390     | Expected 390x4611, received 390x4830. 79170 px (0.05)
admin-resource · confirm · 390     | Expected 390x3897, received 390x4115. 79498 px (0.05)
book · violation · 390             | Expected 390x1930, received 390x2236. 127044 px (0.15)
booking · ready · 390              | Expected 390x1249, received 390x1305. 21046 px (0.05)
booking · busy · 390               | Expected 390x1236, received 390x1292. 21046 px (0.05)
booking · confirm · 390            | 879 px (0.01) differ, same size
booking · clash · 390              | Expected 390x2295, received 390x2351. 21050 px (0.03)
booking · success · 390            | Expected 390x1364, received 390x1420. 21050 px (0.04)
booking · cancelled · 390          | Expected 390x844, received 390x846. 1645 px (0.01)
booking · already-cancelled · 390  | 865 px (0.01) differ, same size
```

/qa step 6: "A changed baseline is a `fail` row unless David typed `baseline: <screen>` in this node
(`tests/ratchet.rulings.txt` has the line)." `tests/ratchet.rulings.txt` holds no F6 baseline line; its newest
baseline lines are F5's (2026-11-21), including `baseline:find,book,admin-resource,admin-resources`.

F6's screens are admin-utilisation, admin-bookings, activity, book, admin-resource and booking; its regions in scope
include nudge, constraints, utilisation-summary, history-link and cancel (`docs/plans/build.dag.yaml` F6).

No words from David on this failure.
