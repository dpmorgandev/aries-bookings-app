# F3 finding 1 · evidence

Source: gate (g4 needs the A11Y-1 axe tests, which live only in the UiCheck project). First run of the UiCheck
suite, by the orchestrator, after David approved its packages (2026-11-18, "0yes to all").

## Command

At HEAD 64927a1 on feature/F3, in `tests/Aries.Bookings.Web.UiCheck`:

```text
E2E_SHOTS= npx -y -p node@24 npm run e2e
```

Host: Windows. Per `scripts/e2e.mjs`, off Linux the tests run inside `mcr.microsoft.com/playwright:v1.65.1-noble`
against the app on the host at `http://host.docker.internal:<port>`, the app bound to `0.0.0.0`.

## Result

`71 failed`, 0 passed (66 parity tests and the 5 `A11Y-1 · <screen> · axe` tests).

First error of each failed test:

| Count | First error |
|---|---|
| 51 | `Test timeout of 30000ms exceeded.` then `browserContext.close: Target page, context or browser has been closed` at `support/app.ts:41` in `signInThroughPicker` |
| 11 | `browserContext.close: Test ended.` at the same place |
| 9 | `expect(locator).toBeVisible() failed` · `locator('[data-region="demo-picker"]')` · `element(s) not found` (the sign-in tests, which open `/sign-in` directly) |

The browser console, captured 11 times in the run, says:

```text
"Failed to load module script: Expected a JavaScript-or-Wasm module script but the server responded with a MIME
type of "text/html". Strict MIME type checking is enforced for module scripts per HTML spec.",
source: http://host.docker.internal:50345/main-3CVKGYSW.js
```

So in every failure seen, the page never shows the demo picker, which Angular renders. In 11 of them the console
shows the app bundle `main-3CVKGYSW.js` answered as `text/html`. Not yet shown: that the other 60 have the same
cause.

## Facts checked by the orchestrator

- `artifacts/e2e-app/wwwroot/` holds `index.html`, `main-3CVKGYSW.js`, `styles-FEFIKESH.css`, `favicon.ico` and
  `media/`. The bundle named in the console error exists.
- `scripts/e2e.mjs` copies `dist/aries-bookings-web/browser` into `artifacts/e2e-app/wwwroot` after `dotnet
  publish`, then starts `dotnet artifacts/e2e-app/Aries.Bookings.Api.dll` with `cwd: appDir`, so the content root
  is the publish folder (the F2/5 cause, a wrong content root, does not apply as written).
- The app runs with `ASPNETCORE_ENVIRONMENT=E2e`, `Clock__FixedNow=2026-11-23T10:00:00Z`, a fresh database.
- `src/Aries.Bookings.Api/Program.cs` pipeline order: forwarded headers, the `/api` no-store middleware,
  `UseExceptionHandler`, `UseStatusCodePages`, `UseDefaultFiles`, `UseStaticFiles`, `UseRateLimiter`,
  `UseAuthentication`, `UseAuthorization`, controllers, OpenAPI, `/docs`, `/health`, `/health/ready`, then
  `MapFallbackToFile("{*path:regex(^(?!api(/|$)).*$)}", "index.html")`.
- F2's QA (docs/qa/F2.md) has a passing SPA row: `/` returned 200 `text/html` containing `app-root` from a
  Production publish started inside `artifacts/qa-app`. It did not request the JS bundle.

## Files

- Full run log (ANSI stripped): `artifacts/e2e-first.clean.log` (untracked; summarised above)
- One failure's context: `tests/Aries.Bookings.Web.UiCheck/test-results/parity-sign-in-sign-in-·-ready-·-390-390/error-context.md`
- Runner: `tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs`, `support/app.ts`
- API host: `src/Aries.Bookings.Api/Program.cs`, `src/Aries.Bookings.Api/Configuration/`
