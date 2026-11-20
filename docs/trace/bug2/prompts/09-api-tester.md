# 09 · api-tester · bug2 · fail-1 finding 2 red · round 1

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD 3608da6)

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

FAIL-1 red for finding bug2/2 (`docs/trace/bug2/findings/2.json`, criteria bug2-2.1 and bug2-2.2, approved by
David). The test to change is `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs`,
`E2e_job_uploads_the_test_results_and_html_report_on_failure` (lines 337-347). It exists on main, so G11 protects it
from you: **do not edit it.** It already fails at HEAD (bug2-2.1's red): it asserts the old
`tests/Aries.Bookings.Web.UiCheck/test-results` and `.../playwright-report` paths; ci.yml now uploads
`artifacts/e2e-runs`.

Return the change as one `requests[]` item, kind `protected-file`, whose `what` holds the **exact new C# text** for
the method (and any named constant beside `UiCheck`), ready to paste. It must:
- keep the checks that jobs.e2e has exactly one `actions/upload-artifact` step with `if: failure()`;
- replace the two `Assert.Contains` lines with one check that the step's `path` includes `artifacts/e2e-runs`,
  held in a named constant with a comment that `scripts/e2e.mjs` writes each run's e2e.json, playwright-report/ and
  test-results/ there (e2e C4);
- give a failure message naming the expected path, the runner and e2e C4 (bug2-2.2: with the old pair of paths it
  fails and names `artifacts/e2e-runs`);
- stay untraited (testing C2) and keep its name.

Before replying, grep `tests/` and `.github/` for `UiCheck/test-results`, `playwright-report` and `test-results`
and list every other test or file that pins the old paths (lesson bug2/2). Nothing staged or committed; no file
changed.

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
