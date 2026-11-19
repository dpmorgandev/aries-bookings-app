# F3 finding 5 · evidence

Source: gate (g4, UiCheck after the F3/2 and F3/3 runner fix). Orchestrator's run at HEAD d46a20f.

## Command

In `tests/Aries.Bookings.Web.UiCheck`, Docker path: `E2E_SHOTS= npx -y -p node@24 node scripts/e2e.mjs`.
Full suite 76 of 88 passed.

## Result

Three A11Y-1 axe tests fail: `A11Y-1 · admin-resource · axe`, `A11Y-1 · admin-resources · axe`,
`A11Y-1 · admin-users · axe`. No axe violations and no undersized targets; the only problems are from the Tab check
in `support/app.ts` `accessibilityProblems`. admin-users:

```text
- Array []
+ Array [
+   "admin-users · busy · 1440 · focus: nothing took focus",
+   "admin-users · success · 1440 · focus: nothing took focus",
+   "admin-users · deactivated · 1440 · focus: nothing took focus",
+   "admin-users · busy · 390 · focus: nothing took focus",
+   "admin-users · success · 390 · focus: nothing took focus",
+   "admin-users · deactivated · 390 · focus: nothing took focus",
+ ]
```

Per the web-tester's green notes, the same "focus: nothing took focus" after one Tab appears in admin-resource
busy and success, and admin-resources busy, success and forbidden, at 1440 and 390. sign-in and not-found axe pass,
and the ready states of the admin screens pass. Not yet shown: whether the app (focus lost or trapped after a write
or a dialog) or the Tab check is at fault.

Logs: `artifacts/f3-f23-full.clean.log` (untracked).
