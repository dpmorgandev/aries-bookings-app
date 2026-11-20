# 01 · web-tester · bug2 · red · round 1

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD 2ab524f)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

bug2 fixes USER-2's route rule (web-architecture C5: `/sign-in` is public, every other route has `authGuard`).

## Acceptance

- t1: a failing test reproduces the symptom, tagged Rule USER-2
- Given a signed-out visitor, When they open /, Then authGuard sends them to /sign-in (with returnUrl) and the
  not-found screen is not shown

## Task

Red (t1) for bug2. Symptom, from the live app: opening `/` with no session shows the not-found screen ("Not found ·
There is no page at /") instead of sending the visitor to sign-in. Cause as found at planning: the route table
(`src/Aries.Bookings.Web/src/app/app.routes.ts`) has no `''` route, so `/` falls to the unguarded `**` not-found route.
`/login` is not a route any contract names and is out of scope.

Write the reproduction as failing tests, each named with the 'USER-2 · ' prefix:

1. Vitest, in `src/Aries.Bookings.Web/src/app/app.routes.spec.ts` beside the existing USER-2 route tests and through
   the same providers: a visitor with no session who opens `/` lands on `/sign-in` with a `returnUrl` (the router's
   URL starts with `/sign-in?returnUrl=`), and the not-found message is not rendered. Its failure at HEAD must show
   the symptom (the URL stays `/` or the not-found message names `/`).
2. UiCheck, in `tests/Aries.Bookings.Web.UiCheck/journeys/` (or beside the not-found parity spec, whichever the suite's
   own layout puts a route-guard check in): signed out, `page.goto('/')` ends on `/sign-in` with a `returnUrl`, the
   sign-in screen's demo picker is visible, and no "Not found" heading is shown.

Do not change `app.routes.ts` or any non-test file. Gate in `src/Aries.Bookings.Web` under `npx -y -p node@24`:
`npm run build` exits 0 and `npm test` shows exactly the new test(s) failing for the symptom. Run the UiCheck test on
its own with `npm run e2e -- --ignore-snapshots -g "<its name>"` in `tests/Aries.Bookings.Web.UiCheck` and say how
it fails. Nothing staged or committed.

## Lessons from earlier features

- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/4: Pin any API detail that a signed screen shows word for word in api-contract, and mock the web's unit tests with the API's real problem body, not invented words.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/14: Map the empty ModelState key (an empty or null body) to the root path `$`, count it as a refused body so `request` is dropped, and test 400 keys with a raw empty body and a literal null as well as with objects.
- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.
- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.

## Reply: one JSON object as your agent file says
