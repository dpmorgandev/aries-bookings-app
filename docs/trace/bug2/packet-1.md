# Review packet 1 · bug2 · Signed-out visitor at / sees Not found instead of /sign-in

HEAD 8abc8f2a90b984a5d25e45790245696d39e8a50f · main 26d28f8 · merge-base 26d28f8

## Rule rows


| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

bug2 fixes USER-2's route rule (web-architecture C5: `/sign-in` is public, every other route has `authGuard`).

## Acceptance (the node's, from the DAG)

```yaml
- id: bug2
  title: Signed-out visitor at / sees Not found instead of /sign-in
  kind: bug
  owner: loop
  depends_on: [F2]
  rules: []
  cuttable: []
  touches: [USER-2]
  fixes: [USER-2]
  design: false
  screens: [sign-in, not-found]
  regions_in_scope: [demo-picker, sign-in-form, message]
  gates: []
  release: false
  parallel_safe: false
  migrations: false
  budget: 45m
  status: in_progress
  attempts: 0
  signed_off: null
  cut: []
  acceptance: ["t1: a failing test reproduces the symptom, tagged Rule USER-2", "Given a signed-out visitor, When they open /, Then authGuard sends them to /sign-in (with returnUrl) and the not-found screen is not shown"]
```

## Findings in this node

(none)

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

## Commits

```text
8abc8f2 plan(bug2): gates g1-g5 pass at 11625b7
Node: bug2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

11625b7 feat(bug2): green web, / redirects to the guarded home
Node: bug2
Step: green
Rule: USER-2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

06449c2 plan(bug2): green prompt
Node: bug2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

0df322a test(bug2): red web, t1 reproduces / showing Not found
Node: bug2
Step: red
Rule: USER-2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

2bbeb61 plan(bug2): red prompt (t1)
Node: bug2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

2ab524f plan(bug2): start
Lessons: F4/6, F4/3, F3/7, F3/4, F3/2, F3/14, F3/10, F3/1, F2/1. No other node in progress. Migrations: none.
Node: bug2
Step: start
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

```

## gates.log

```text
2026-11-19T22:19:49Z · red-web · npm run build (exit 0); npm test (305: 304 passed, 1 failed: the new USER-2 / test, URL stays '/'); e2e --project=journeys --no-deps -g 'USER-2 · a signed-out visitor who opens /' (1 failed: URL stays '/', Not found shown) · exit 1 · HEAD 2bbeb61 (+ web-tester work, uncommitted)
2026-11-19T22:22:10Z · green-web · npm run build (exit 0); npm test (305/305) · exit 0 · HEAD 06449c2 (+ web-builder work, uncommitted)
2026-11-19T22:22:45Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 11625b7
2026-11-19T22:22:59Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 11625b7
2026-11-19T22:23:07Z · g1 · npm run lint (node@24) · exit 0 · HEAD 11625b7
2026-11-19T22:23:13Z · g1 · npm run build (node@24) · exit 0 · HEAD 11625b7
2026-11-19T22:23:17Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 11625b7
2026-11-19T22:23:20Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 11625b7
2026-11-19T22:23:25Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 11625b7
2026-11-19T22:23:38Z · g2 · npm test -- --reporters=json (node@24) ( Tests  305 passed (305) ) · exit 0 · HEAD 11625b7
2026-11-19T22:23:58Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 11625b7
2026-11-19T22:26:31Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 173 passed (2.3m) ) · exit 1 · HEAD 11625b7
2026-11-19T22:28:03Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 11625b7
2026-11-19T22:28:16Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 11625b7
2026-11-19T22:28:21Z · g1 · npm run lint (node@24) · exit 0 · HEAD 11625b7
2026-11-19T22:28:27Z · g1 · npm run build (node@24) · exit 0 · HEAD 11625b7
2026-11-19T22:28:30Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 11625b7
2026-11-19T22:28:33Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 11625b7
2026-11-19T22:28:37Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 11625b7
2026-11-19T22:28:48Z · g2 · npm test -- --reporters=json (node@24) ( Tests  305 passed (305) ) · exit 0 · HEAD 11625b7
2026-11-19T22:29:05Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 11625b7
2026-11-19T22:31:16Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 185 passed (1.9m) ) · exit 0 · HEAD 11625b7
2026-11-19T22:31:16Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 11625b7
2026-11-19T22:31:16Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 11625b7
2026-11-19T22:31:32Z · g4 note · first run at 22:26 had 2 timeouts at 1440 (book clash 409, booking ready; 30 s each), not layout or rule checks; book.spec + booking.spec re-run 43/43 in 29.8 s; full g1-g5 re-run passes (e2e 185/185) · exit 0 · HEAD 11625b7
```

## Diff stat

```text
 docs/plans/build.dag.yaml                                         |  2 +-
 docs/trace/bug2/gates.log                                         | 25 +++++++++++++++++++++++++
 docs/trace/bug2/prompts/01-web-tester.md                          | 54 ++++++++++++++++++++++++++++++++++++++++++++++++++++++
 docs/trace/bug2/prompts/02-web-builder.md                         | 50 ++++++++++++++++++++++++++++++++++++++++++++++++++
 src/Aries.Bookings.Web/src/app/app.routes.spec.ts                 |  8 ++++++++
 src/Aries.Bookings.Web/src/app/app.routes.ts                      |  2 ++
 tests/Aries.Bookings.Web.UiCheck/journeys/signed-out-root.spec.ts | 16 ++++++++++++++++
 tests/rule-counts.json                                            |  2 +-
 8 files changed, 157 insertions(+), 2 deletions(-)
```

## Diff (git diff main...HEAD, excluding docs/specs, requirements.md and review packets)

```diff
diff --git a/docs/plans/build.dag.yaml b/docs/plans/build.dag.yaml
index d2f9976..9bd312b 100644
--- a/docs/plans/build.dag.yaml
+++ b/docs/plans/build.dag.yaml
@@ -338,7 +338,7 @@ nodes:
   parallel_safe: false
   migrations: false
   budget: 45m
-  status: pending
+  status: in_progress
   attempts: 0
   signed_off: null
   cut: []
diff --git a/docs/trace/bug2/gates.log b/docs/trace/bug2/gates.log
new file mode 100644
index 0000000..6c85f1e
--- /dev/null
+++ b/docs/trace/bug2/gates.log
@@ -0,0 +1,25 @@
+2026-11-19T22:19:49Z · red-web · npm run build (exit 0); npm test (305: 304 passed, 1 failed: the new USER-2 / test, URL stays '/'); e2e --project=journeys --no-deps -g 'USER-2 · a signed-out visitor who opens /' (1 failed: URL stays '/', Not found shown) · exit 1 · HEAD 2bbeb61 (+ web-tester work, uncommitted)
+2026-11-19T22:22:10Z · green-web · npm run build (exit 0); npm test (305/305) · exit 0 · HEAD 06449c2 (+ web-builder work, uncommitted)
+2026-11-19T22:22:45Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 11625b7
+2026-11-19T22:22:59Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 11625b7
+2026-11-19T22:23:07Z · g1 · npm run lint (node@24) · exit 0 · HEAD 11625b7
+2026-11-19T22:23:13Z · g1 · npm run build (node@24) · exit 0 · HEAD 11625b7
+2026-11-19T22:23:17Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:23:20Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:23:25Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:23:38Z · g2 · npm test -- --reporters=json (node@24) ( Tests  305 passed (305) ) · exit 0 · HEAD 11625b7
+2026-11-19T22:23:58Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:26:31Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 173 passed (2.3m) ) · exit 1 · HEAD 11625b7
+2026-11-19T22:28:03Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 11625b7
+2026-11-19T22:28:16Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 11625b7
+2026-11-19T22:28:21Z · g1 · npm run lint (node@24) · exit 0 · HEAD 11625b7
+2026-11-19T22:28:27Z · g1 · npm run build (node@24) · exit 0 · HEAD 11625b7
+2026-11-19T22:28:30Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:28:33Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:28:37Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:28:48Z · g2 · npm test -- --reporters=json (node@24) ( Tests  305 passed (305) ) · exit 0 · HEAD 11625b7
+2026-11-19T22:29:05Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:31:16Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 185 passed (1.9m) ) · exit 0 · HEAD 11625b7
+2026-11-19T22:31:16Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 11625b7
+2026-11-19T22:31:16Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 11625b7
+2026-11-19T22:31:32Z · g4 note · first run at 22:26 had 2 timeouts at 1440 (book clash 409, booking ready; 30 s each), not layout or rule checks; book.spec + booking.spec re-run 43/43 in 29.8 s; full g1-g5 re-run passes (e2e 185/185) · exit 0 · HEAD 11625b7
diff --git a/docs/trace/bug2/prompts/01-web-tester.md b/docs/trace/bug2/prompts/01-web-tester.md
new file mode 100644
index 0000000..22221b2
--- /dev/null
+++ b/docs/trace/bug2/prompts/01-web-tester.md
@@ -0,0 +1,54 @@
+# 01 · web-tester · bug2 · red · round 1
+
+Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
+Worktree: .claude/worktrees/bug2 (HEAD 2ab524f)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+bug2 fixes USER-2's route rule (web-architecture C5: `/sign-in` is public, every other route has `authGuard`).
+
+## Acceptance
+
+- t1: a failing test reproduces the symptom, tagged Rule USER-2
+- Given a signed-out visitor, When they open /, Then authGuard sends them to /sign-in (with returnUrl) and the
+  not-found screen is not shown
+
+## Task
+
+Red (t1) for bug2. Symptom, from the live app: opening `/` with no session shows the not-found screen ("Not found ·
+There is no page at /") instead of sending the visitor to sign-in. Cause as found at planning: the route table
+(`src/Aries.Bookings.Web/src/app/app.routes.ts`) has no `''` route, so `/` falls to the unguarded `**` not-found route.
+`/login` is not a route any contract names and is out of scope.
+
+Write the reproduction as failing tests, each named with the 'USER-2 · ' prefix:
+
+1. Vitest, in `src/Aries.Bookings.Web/src/app/app.routes.spec.ts` beside the existing USER-2 route tests and through
+   the same providers: a visitor with no session who opens `/` lands on `/sign-in` with a `returnUrl` (the router's
+   URL starts with `/sign-in?returnUrl=`), and the not-found message is not rendered. Its failure at HEAD must show
+   the symptom (the URL stays `/` or the not-found message names `/`).
+2. UiCheck, in `tests/Aries.Bookings.Web.UiCheck/journeys/` (or beside the not-found parity spec, whichever the suite's
+   own layout puts a route-guard check in): signed out, `page.goto('/')` ends on `/sign-in` with a `returnUrl`, the
+   sign-in screen's demo picker is visible, and no "Not found" heading is shown.
+
+Do not change `app.routes.ts` or any non-test file. Gate in `src/Aries.Bookings.Web` under `npx -y -p node@24`:
+`npm run build` exits 0 and `npm test` shows exactly the new test(s) failing for the symptom. Run the UiCheck test on
+its own with `npm run e2e -- --ignore-snapshots -g "<its name>"` in `tests/Aries.Bookings.Web.UiCheck` and say how
+it fails. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
+- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/4: Pin any API detail that a signed screen shows word for word in api-contract, and mock the web's unit tests with the API's real problem body, not invented words.
+- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
+- F3/14: Map the empty ModelState key (an empty or null body) to the root path `$`, count it as a refused body so `request` is dropped, and test 400 keys with a raw empty body and a literal null as well as with objects.
+- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
+- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.
+- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/bug2/prompts/02-web-builder.md b/docs/trace/bug2/prompts/02-web-builder.md
new file mode 100644
index 0000000..ecab59e
--- /dev/null
+++ b/docs/trace/bug2/prompts/02-web-builder.md
@@ -0,0 +1,50 @@
+# 02 · web-builder · bug2 · green · round 1
+
+Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
+Worktree: .claude/worktrees/bug2 (HEAD 0df322a)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+bug2 fixes USER-2's route rule (web-architecture C5: `/sign-in` is public, every other route has `authGuard`).
+
+## Acceptance
+
+- t1: a failing test reproduces the symptom, tagged Rule USER-2
+- Given a signed-out visitor, When they open /, Then authGuard sends them to /sign-in (with returnUrl) and the
+  not-found screen is not shown
+
+## Task
+
+Green for bug2. Red is committed at HEAD and fails:
+
+- `src/Aries.Bookings.Web/src/app/app.routes.spec.ts`: 'USER-2 · a visitor with no session who opens / lands on
+  sign-in with a returnUrl, not the not-found message' (the router URL stays `/`).
+- `tests/Aries.Bookings.Web.UiCheck/journeys/signed-out-root.spec.ts`: 'USER-2 · a signed-out visitor who opens /
+  lands on /sign-in with a returnUrl and the demo picker, not Not found'.
+
+`app.routes.ts` has no `''` route, so `/` falls to the unguarded `**` not-found route. Add the root route so `/`
+goes to the app's home behind `authGuard` (web-architecture C5: every route but `/sign-in` and `/kit` is guarded; a
+signed-in user at `/` lands on the same home the sign-in page lands on). Keep `**` last and the not-found behaviour
+for unknown paths unchanged.
+
+In `src/Aries.Bookings.Web` under `npx -y -p node@24`: `npm test` all green, `npm run lint` and `npm run build` clean.
+In `tests/Aries.Bookings.Web.UiCheck`: `npx -y -p node@24 npm run e2e -- --ignore-snapshots --project=journeys
+--no-deps -g "USER-2 · a signed-out visitor who opens /"` passes. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
+- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/4: Pin any API detail that a signed screen shows word for word in api-contract, and mock the web's unit tests with the API's real problem body, not invented words.
+- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
+- F3/14: Map the empty ModelState key (an empty or null body) to the root path `$`, count it as a refused body so `request` is dropped, and test 400 keys with a raw empty body and a literal null as well as with objects.
+- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
+- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.
+- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.
+
+## Reply: one JSON object as your agent file says
diff --git a/src/Aries.Bookings.Web/src/app/app.routes.spec.ts b/src/Aries.Bookings.Web/src/app/app.routes.spec.ts
index 4541fef..88d44f8 100644
--- a/src/Aries.Bookings.Web/src/app/app.routes.spec.ts
+++ b/src/Aries.Bookings.Web/src/app/app.routes.spec.ts
@@ -49,6 +49,14 @@ describe('app routes', () => {
     expect(TestBed.inject(Router).url).toBe('/sign-in?returnUrl=%2Fadmin%2Fusers');
   });
 
+  // bug2: `/` has no route of its own, so a signed-out visitor fell to the unguarded `**` and saw "There is no page at /".
+  it('USER-2 · a visitor with no session who opens / lands on sign-in with a returnUrl, not the not-found message', async () => {
+    await harness.navigateByUrl('/');
+
+    expect(TestBed.inject(Router).url, 'the router URL after opening /').toMatch(/^\/sign-in\?returnUrl=/);
+    expect(words(message()), 'the not-found message').not.toContain('There is no page at');
+  });
+
   it('USER-2 · a Member who opens /admin/users is turned away with a message naming the path', async () => {
     TestBed.inject(SessionStore).set(sam);
 
diff --git a/src/Aries.Bookings.Web/src/app/app.routes.ts b/src/Aries.Bookings.Web/src/app/app.routes.ts
index 7f44841..37e48a1 100644
--- a/src/Aries.Bookings.Web/src/app/app.routes.ts
+++ b/src/Aries.Bookings.Web/src/app/app.routes.ts
@@ -14,7 +14,9 @@ import { AdminUsers } from './features/users/admin-users/admin-users';
 
 // web-architecture C5: /sign-in is public; every other route has authGuard; admin routes add roleGuard('Admin').
 // `forbidden` is where roleGuard sends the wrong role: the not-found screen's forbidden state, naming the path.
+// `/` goes to the home the sign-in page lands on (/find), so authGuard decides it like any other route.
 export const routes: Routes = [
+  { path: '', pathMatch: 'full', redirectTo: 'find' },
   { path: 'sign-in', component: SignIn, title: 'Sign in · Aries bookings' },
   { path: 'find', component: Find, canActivate: [authGuard], title: 'Find · Aries bookings' },
   { path: 'book', component: Book, canActivate: [authGuard], title: 'Book · Aries bookings' },
diff --git a/tests/Aries.Bookings.Web.UiCheck/journeys/signed-out-root.spec.ts b/tests/Aries.Bookings.Web.UiCheck/journeys/signed-out-root.spec.ts
new file mode 100644
index 0000000..bd59773
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/journeys/signed-out-root.spec.ts
@@ -0,0 +1,16 @@
+import { expect, test } from '@playwright/test';
+import { preparePage } from '../support/app';
+
+// bug2 (web-architecture C5, USER-2): `/sign-in` is public and every other route has authGuard, `/` included. A
+// visitor with no session who opens `/` is sent to sign-in with a returnUrl, never shown the not-found screen ("Not
+// found · There is no page at /"). Signed out: no stored session, nothing intercepted, nothing written.
+test('USER-2 · a signed-out visitor who opens / lands on /sign-in with a returnUrl and the demo picker, not Not found', async ({ page }) => {
+  await preparePage(page);
+
+  await page.goto('/');
+
+  await expect(page, 'opening / signed out ends on sign-in with a returnUrl').toHaveURL(/\/sign-in\?returnUrl=/);
+  await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
+  await expect(page.getByRole('heading', { name: 'Not found' }), 'no not-found heading').toHaveCount(0);
+  await expect(page.getByText('There is no page at'), 'no not-found message').toHaveCount(0);
+});
diff --git a/tests/rule-counts.json b/tests/rule-counts.json
index 34dccaf..0252822 100644
--- a/tests/rule-counts.json
+++ b/tests/rule-counts.json
@@ -18,7 +18,7 @@
   "RES-3": 37,
   "RES-5": 60,
   "USER-1": 68,
-  "USER-2": 111,
+  "USER-2": 113,
   "USER-3": 57,
   "UX-1": 72,
   "UX-2": 43,
```
