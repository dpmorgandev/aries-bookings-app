# QA · bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Commit: HEAD fd6284b on main d89fceb · Run: 2026-11-20 01:03 Europe/London · App: http://localhost:5080
Suite: build ✓ · domain 116/116 · services 152/152 · architecture 37/37 (rule coverage ✓) · integration 378/378 · web 306/306 · ratchet ✓
E2E: parity 43/43 (plus 116 axe and support, 16 runner) · journeys 10/10 · shots 12 (new 0, changed 0) · Postman: F2 17/17, F3 30/30, F4 31/31, F10 13/13 requests

| Rule | What was tried | Result |
|---|---|---|
| USER-2 | 114 tests (Vitest `app.routes.spec.ts`: signed-out `/` lands on exactly `/sign-in?returnUrl=%2Ffind`, signed-in Member `/` lands on `/find`; journey `signed-out-root.spec.ts`: `/` → `/sign-in` with the demo picker, no Not found), all pass in the 185/185 run | pass |
| USER-2 | Live: `GET /api/bookings` with no token → 401 `/problems/unauthenticated`; as Member (demo session 201) → 200; Member `GET /api/users` → 403; Admin `GET /api/users` → 200 | pass |
| SPA | `/` 200 text/html (app-root), `/index.html` 200 text/html, `/login` 200 text/html (client route, no 404), `/sign-in` 200 text/html | pass |
| bug2-1.1 | `node --test scripts/e2e-evidence.test.mjs` at fd6284b: two real runner runs with the probe; the first, failed run's report, error context, trace and API log are unchanged in their own folder → 1/1 (gates.log `qa-bug2-1.1`) | pass |
| bug2-2.1 | `CiWorkflowTests.E2e_job_uploads_the_test_results_and_html_report_on_failure` passes against HEAD's ci.yml (`path: artifacts/e2e-runs`); Architecture 37/37 | pass |
| bug2-3.1 | No xunit identity value in `docs/trace` (0 lines), machine and OS user name in no tracked file and no `main..HEAD` commit (gates.log `bug2-3.1`, 00:02:47Z, after the option B rewrite) | pass |
| bug2/5 | Environment finding (Avast Web Shield, network filter errors at the stall instants). With a Web Shield exception for 127.0.0.1, g4 passed 185/185 in 1.6 m (stalled runs: 2.9 m, 3.2 m); criteria bug2-5.1 and 5.2 wait for David | pass |

## Live API calls
```text
$ curl -s -i http://localhost:5080/api/demo-accounts
HTTP/1.1 200 OK · [Priya Shah, Admin] [Sam Okafor, Member]
$ curl -s -i -X POST http://localhost:5080/api/demo-sessions -H Content-Type: application/json -d {"userId":"00000000-0000-4000-8000-100000000002"}
HTTP/1.1 201 Created · accessToken <token>
$ curl -s -i http://localhost:5080/api/bookings
HTTP/1.1 401 Unauthorized · type /problems/unauthenticated · title Not signed in
$ curl -s -i -H "Authorization: Bearer $TOKEN" http://localhost:5080/api/bookings        (Member)
HTTP/1.1 200 OK
$ curl -s -i -H "Authorization: Bearer $TOKEN" http://localhost:5080/api/users           (Member)
HTTP/1.1 403 Forbidden
$ curl -s -i -H "Authorization: Bearer $TOKEN" http://localhost:5080/api/users           (Admin)
HTTP/1.1 200 OK
$ curl -s -i http://localhost:5080/            → HTTP/1.1 200 OK · text/html
$ curl -s -i http://localhost:5080/index.html  → HTTP/1.1 200 OK · text/html
$ curl -s -i http://localhost:5080/login       → HTTP/1.1 200 OK · text/html
$ curl -s -i http://localhost:5080/sign-in     → HTTP/1.1 200 OK · text/html
```
A first try used `/api/admin/users`, which is not a route (404 for both roles); the admin route is `/api/users`.

## E2E
`E2E_SHOTS=sign-in,not-found npm run e2e -- --update-snapshots=missing` in `tests/Aries.Bookings.Web.UiCheck` (Docker
browser): 185 passed (2.5 m). No baseline was written or changed. The node's baselines, copied to `docs/qa/bug2/`:
sign-in ready, busy, error, deactivated and not-found empty, forbidden, each at 1440 and 390 (12 shots). Ratchet with
e2e.json: PASS (USER-2 114).

## Postman smoke
```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F2 skeleton"             → 17 requests, 45 assertions, 0 failed
$ … --folder "F3 users and resources"  → 30 requests, 87 assertions, 0 failed
$ … --folder "F4 bookings"             → 31 requests, 97 assertions, 0 failed
$ … --folder "F10 skeleton live"       → 13 requests, 29 assertions, 0 failed
```

## Sign-off
Waiting for David: type "sign off".
