# 06 · web-tester · bug2 · fail-1 finding 1 red · round 1

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD ad2bd5d)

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

FAIL-1 red for finding bug2/1 (`docs/trace/bug2/findings/1.json`), plus review round 1's P2s
(`docs/trace/bug2/verdicts/1-reviewer.json` R2-R4). Everything here is a test or a test comment.

1. **bug2-1.1 (adds, David's "a").** Given one `npm run e2e -- --ignore-snapshots` run in
   `tests/Aries.Bookings.Web.UiCheck` in which a test fails, when the suite is run a second time in the same
   worktree, then the first run's Playwright JSON report, the failing test's `error-context.md` and `trace.zip`, and the
   API process's log from that run are still on disk, unchanged, in a folder named for the first run, separate from
   the second run's folder. Write it as a failing check that drives the real runner (`scripts/e2e.mjs`), with a
   test made to fail on purpose and kept out of the normal suite (for example, an env-gated project or spec that
   the check alone turns on). Use the suite's existing script style: a `node --test` file under the UiCheck folder,
   with a script in its `package.json` only if one already runs such checks. Put a `RES`/`USER`-style rule prefix
   in no test name. This is harness-side evidence keeping, so name the test 'bug2-1.1 · …'. It must fail at HEAD,
   because today `test-results/` is cleared and the reports go to fixed paths.
2. **R2.** In `src/Aries.Bookings.Web/src/app/app.routes.spec.ts` and `journeys/signed-out-root.spec.ts`, pin the
   exact URL a signed-out visitor at `/` lands on (`/sign-in?returnUrl=%2Ffind`), as the sibling `/admin/users`
   test does.
3. **R3.** Add 'USER-2 · a signed-in Member who opens / lands on /find' in `app.routes.spec.ts`, using the same
   harness the Member and Admin tests there use.
4. **R4.** Make the comment at `app.routes.spec.ts:52` true at HEAD (say why the test exists, not what the route
   table lacked), or remove it.

Items 2 to 4 pass at HEAD (green already redirects). Item 1 must fail. Do not change `scripts/e2e.mjs`,
`playwright.config.ts` or any non-test file in this round; the runner change comes next. Gate under
`npx -y -p node@24`: in `src/Aries.Bookings.Web`, `npm run build` and `npm test` (all pass). Then run item 1's check and
say how it fails. Nothing staged or committed.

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
