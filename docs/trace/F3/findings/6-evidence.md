# F3 finding 6 · evidence

Source: gate (g4, UiCheck after the F3/2 and F3/3 runner fix). Orchestrator's run at HEAD d46a20f.

## Command

In `tests/Aries.Bookings.Web.UiCheck`, Docker path: `E2E_SHOTS= npx -y -p node@24 node scripts/e2e.mjs`.

## Result

Five admin-users parity tests fail at 390 px only (ready, busy, success, confirm, deactivated); every 1440 state
passes:

```text
admin-users · ready · 390
Error: user-table › button ends inside the viewport width
expect(received).toBeLessThanOrEqual(expected)
Expected: <= 390.5
Received:    665
   at parity.ts:151
```

The busy, confirm and deactivated states fail on `user-table › button starts inside the viewport` (x = -73 per the
web-tester's notes). The admin-resources table at 390 passes.

Logs: `artifacts/f3-f23-full.clean.log` (untracked).
