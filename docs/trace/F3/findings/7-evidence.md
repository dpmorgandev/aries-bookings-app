# F3 finding 7 · evidence

Source: gate (g4). Orchestrator's full gate run at HEAD 843e745, after the fixes for F3/1 to F3/6.

## Command

`f3-gates.sh` g1 to g4 (g1, g2, g3 all exit 0: build, format, lint, web build, Domain 41/41, Services 79/79,
Architecture 16/16, Vitest, Api 182/182). g4 runs, in `tests/Aries.Bookings.Web.UiCheck` (testing C10):

```text
npx -y -p node@24 npm run e2e -- --ignore-snapshots
```

## Result

`1 failed, 91 passed`. Rule A11Y-1: 19 tests, 1 failing.

```text
A11Y-1 · admin-resources · axe
Error: expect(received).toEqual(expected) // deep equality
+   "admin-resources · forbidden · 1440 · focus: nothing took focus",
+   "admin-resources · forbidden · 390 · focus: nothing took focus",
```

The Tab check now starts from the top of the document (F3/5's fix), so this is the page itself: in the forbidden
state nothing on the page can take focus. Finding F3/5's notes (`docs/trace/F3/findings/5.json`, root_cause "Also:")
name a cause: `admin-resources.html:19` and `:42` hide the "Add a resource" link and the "Load resources again"
button on a 403, the add form is hidden at `:114`, F3 has no app shell (`app.html:1` is only the router outlet), and
the signed `docs/design/screens/admin-resources/forbidden.html:33` draws a "Back to find" link in the page header
that the build leaves out. Not yet shown by the orchestrator; for the investigator to confirm or correct.

Log: `artifacts/test-results/e2e.log` (untracked).
