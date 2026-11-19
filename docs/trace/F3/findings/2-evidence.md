# F3 finding 2 · evidence

Source: gate (g4, criterion F3-1.3 of finding F3/1). Second UiCheck run, by the orchestrator, after the F3/1 fix.

## Command

At HEAD ee977f2 on feature/F3, in `tests/Aries.Bookings.Web.UiCheck`:

```text
E2E_SHOTS= npx -y -p node@24 npm run e2e
```

Host: Windows. Per `scripts/e2e.mjs`, the tests run inside `mcr.microsoft.com/playwright:v1.65.1-noble` against
the app on the host at `http://host.docker.internal:<port>`.

## Result

`71 failed`, 0 passed. First error of each failed test:

| Count | First error |
|---|---|
| 60 | `Test timeout of 30000ms exceeded.` then `browserContext.close: Target page, context or browser has been closed` at `support/app.ts:41` in `signInThroughPicker` |
| 4 | `expect(locator).toBeVisible() failed` |
| 3 | `Test timeout of 540000ms exceeded.` |
| 1 | `Test timeout of 240000ms exceeded.` |
| 1 | `Test timeout of 120000ms exceeded.` |
| 2 | `A snapshot doesn't exist at /work/tests/Aries.Bookings.Web.UiCheck/parity/sign-in.spec.ts-snapshots/sign-in-ready-1440-linux.png, writing actual.` |

F3/1 is fixed: the sign-in page now renders, with the demo picker's "Sign in as Admin Priya Shah" and "Sign in as
Member Sam Okafor" buttons (page snapshot in the error context below).

## The sign-in click

In `signInThroughPicker` (support/app.ts:29-43) the click on "Sign in as Admin" lands (the button is `[active]` in
the page snapshot), but `sessionStorage['aries.session']` is never written and the test times out.

From the Playwright trace of `admin-resource · ready · 1440`
(`test-results/parity-admin-resource-admin-resource-·-ready-·-1440-1440/trace.zip`):
- network: the only API call is `GET /api/demo-accounts` (200). No `POST /api/demo-sessions` is sent.
- console, type error:

```text
ERROR TypeError: crypto.randomUUID is not a function
    at Object.run (http://host.docker.internal:59271/main-3CVKGYSW.js:5:149683)
    at e.signInAs (http://host.docker.internal:59271/main-3CVKGYS…
```

`crypto.randomUUID` appears in `src/Aries.Bookings.Web/src/app/core/write/write-action.ts:39` and
`src/Aries.Bookings.Web/src/app/core/write/idempotency.interceptor.ts:26`.

## Also seen (may be a second cause)

- `E2E_SHOTS=` was set empty to take no shots, yet two sign-in tests failed on a missing snapshot (`writing
  actual`). The runner's shot filter (`shoot()`, per the web-tester's red notes) may read an empty value as "all".
- The 4 `toBeVisible` failures and the 5 long timeouts (540 s, 240 s, 120 s) are not yet explained.

## Files

- Run log (ANSI stripped): `artifacts/e2e-second.clean.log` (untracked)
- Error context: `tests/Aries.Bookings.Web.UiCheck/test-results/parity-admin-resource-admin-resource-·-ready-·-1440-1440/error-context.md`
- Web: `src/Aries.Bookings.Web/src/app/core/write/`, `features/sign-in/`
- Runner: `tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs`, `support/app.ts`, `support/suite.ts`, `playwright.config.ts`
