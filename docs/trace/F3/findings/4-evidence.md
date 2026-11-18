# F3 finding 4 · evidence

Source: gate (g4, UiCheck after the F3/2 and F3/3 runner fix). Orchestrator's run at HEAD d46a20f.

## Command

In `tests/Aries.Bookings.Web.UiCheck`, Docker path (browser on loopback, secure context):

```text
npx -y -p node@24 node scripts/e2e.mjs runner/ parity/sign-in.spec.ts --grep-invert "· (1440|390|axe)$"
E2E_SHOTS= npx -y -p node@24 node scripts/e2e.mjs
```

## Result

Both sign-in error tests (F3-2.3) send exactly one `POST /api/sessions` and get 401, then fail on the words:

```text
USER-2 · a wrong password sends one POST /api/sessions, answers 401 and shows "not recognised"
USER-3 · a deactivated user with the right password gets one POST, 401 and the same words as a wrong password
Expected pattern: /not recognised/i
Received string:  "The email or password is wrong. Check both and try again.Check your email and password, then sign in againTrace ID 00-49ce…-00"
```

Per the web-tester's green notes: the signed screens `docs/design/screens/sign-in/error.html` and
`deactivated.html` title the error summary "Email or password not recognised"; the app shows the API's problem
detail from `src/Aries.Bookings.Services/AuthService.cs:20`, then a line and a Trace ID. The two cases' words are
the same as each other, so USER-3's no-leak holds.

Logs: `artifacts/f3-f23-green.log`, `artifacts/f3-f23-full.clean.log` (untracked).
