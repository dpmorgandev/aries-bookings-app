# Review packet 1 · bug1 · CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out

HEAD 393148556b9d9cc9321779e6f05337d5f5092c8c · main 0cba534

## Rule rows

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

  acceptance: ["t1: a failing test reproduces the symptom, tagged Rule A11Y-1", "Given the UiCheck run in CI's setup (app and browser in one Linux container, E2E_DATABASE to a postgres:17 service), When npm run e2e runs against the committed baselines, Then all its tests pass, admin-users at 390 matches its baselines and the admin-resource clicks complete", "Given the e2e job in the CI run on main, When the bug1 merge is pushed, Then it ends green"]

## Lessons from earlier features

- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/3: Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.

## Commits

```text
3931485 plan(bug1): gates g1-g5 pass
Node: bug1
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

5cbc083 fix(bug1): green, a held request goes to a sink in the worker, never to the API
Node: bug1
Step: green
Rule: A11Y-1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

d883bea plan(bug1): green prompt (UiCheck support is web-tester scope)
Node: bug1
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

e1e54e9 test(bug1): red web, t1: a busy state's held write reaches the shared database
Node: bug1
Step: red
Rule: A11Y-1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

320ef9f plan(bug1): red web prompt
Node: bug1
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

7fd53d1 plan(bug1): start
Node: bug1
Step: start
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

```

## gates.log

```text
2026-11-19T04:03:41Z · red-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree) · exit 0 · HEAD 320ef9f
2026-11-19T04:03:41Z · red-build · npm run build in src/Aries.Bookings.Web · exit 0 · HEAD 320ef9f
2026-11-19T04:03:41Z · red-t1 · npm run e2e -- --ignore-snapshots --grep "held writes and the shared database" (2 write tests pass, 2 A11Y-1 read tests fail: Hampstead already retired; Grace Owusu not in the seed) · exit 1 · HEAD 320ef9f
2026-11-19T04:17:20Z · green-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree; no baseline for the agent id) · exit 0 · HEAD d883bea
2026-11-19T04:17:20Z · green-t1 · npm run e2e -- --ignore-snapshots --grep "held writes and the shared database" ( 4 passed ) · exit 0 · HEAD d883bea
2026-11-19T04:17:49Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 5cbc083
2026-11-19T04:18:00Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 5cbc083
2026-11-19T04:18:08Z · g1 · npm run lint (node@24) · exit 0 · HEAD 5cbc083
2026-11-19T04:18:13Z · g1 · npm run build (node@24) · exit 0 · HEAD 5cbc083
2026-11-19T04:18:16Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 5cbc083
2026-11-19T04:18:20Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 5cbc083
2026-11-19T04:18:24Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 5cbc083
2026-11-19T04:18:36Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 5cbc083
2026-11-19T04:18:49Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 5cbc083
2026-11-19T04:19:59Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 103 passed (55.5s) ) · exit 0 · HEAD 5cbc083
2026-11-19T04:19:59Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 5cbc083
2026-11-19T04:20:00Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 5cbc083
```

## Diff (git diff main...HEAD, excluding docs/specs, requirements.md and review packets)

```diff
diff --git a/docs/plans/build.dag.yaml b/docs/plans/build.dag.yaml
index e2e7b07..e554b4b 100644
--- a/docs/plans/build.dag.yaml
+++ b/docs/plans/build.dag.yaml
@@ -316,7 +316,7 @@ nodes:
   parallel_safe: false
   migrations: false
   budget: 45m
-  status: pending
+  status: in_progress
   attempts: 0
   signed_off: null
   cut: []
diff --git a/docs/trace/bug1/gates.log b/docs/trace/bug1/gates.log
new file mode 100644
index 0000000..246b4ab
--- /dev/null
+++ b/docs/trace/bug1/gates.log
@@ -0,0 +1,17 @@
+2026-11-19T04:03:41Z · red-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree) · exit 0 · HEAD 320ef9f
+2026-11-19T04:03:41Z · red-build · npm run build in src/Aries.Bookings.Web · exit 0 · HEAD 320ef9f
+2026-11-19T04:03:41Z · red-t1 · npm run e2e -- --ignore-snapshots --grep "held writes and the shared database" (2 write tests pass, 2 A11Y-1 read tests fail: Hampstead already retired; Grace Owusu not in the seed) · exit 1 · HEAD 320ef9f
+2026-11-19T04:17:20Z · green-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree; no baseline for the agent id) · exit 0 · HEAD d883bea
+2026-11-19T04:17:20Z · green-t1 · npm run e2e -- --ignore-snapshots --grep "held writes and the shared database" ( 4 passed ) · exit 0 · HEAD d883bea
+2026-11-19T04:17:49Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 5cbc083
+2026-11-19T04:18:00Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 5cbc083
+2026-11-19T04:18:08Z · g1 · npm run lint (node@24) · exit 0 · HEAD 5cbc083
+2026-11-19T04:18:13Z · g1 · npm run build (node@24) · exit 0 · HEAD 5cbc083
+2026-11-19T04:18:16Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 5cbc083
+2026-11-19T04:18:20Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 5cbc083
+2026-11-19T04:18:24Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 5cbc083
+2026-11-19T04:18:36Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 5cbc083
+2026-11-19T04:18:49Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 5cbc083
+2026-11-19T04:19:59Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 103 passed (55.5s) ) · exit 0 · HEAD 5cbc083
+2026-11-19T04:19:59Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 5cbc083
+2026-11-19T04:20:00Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 5cbc083
diff --git a/docs/trace/bug1/prompts/01-web-tester.md b/docs/trace/bug1/prompts/01-web-tester.md
new file mode 100644
index 0000000..047baed
--- /dev/null
+++ b/docs/trace/bug1/prompts/01-web-tester.md
@@ -0,0 +1,60 @@
+# 01 · web-tester · bug1 · red-web · round 1
+
+Node: bug1 · CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
+Worktree: .claude/worktrees/bug1 (HEAD 7fd53d1)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+
+## Acceptance
+
+- t1: a failing test reproduces the symptom, tagged Rule A11Y-1.
+- Given the UiCheck run in CI's setup (app and browser in one Linux container, E2E_DATABASE to a postgres:17 service),
+  When npm run e2e runs against the committed baselines, Then all its tests pass, admin-users at 390 matches its
+  baselines and the admin-resource clicks complete.
+- Given the e2e job in the CI run on main, When the bug1 merge is pushed, Then it ends green.
+
+## Task
+
+Red for bug1. Read `docs/contracts/e2e.md` (C1, C2, C4) and `docs/contracts/testing.md`. The symptom: CI run
+44450638491 on main (job `e2e`, `npm run e2e` in `tests/Aries.Bookings.Web.UiCheck`, two workers, projects `1440` and
+`390`, one database) failed 10 of 99:
+
+- `admin-users · ready, busy, success, violation, confirm, deactivated · 390`: `toHaveScreenshot` failed, each page 33 px
+  taller than its baseline (390×899 against 390×866).
+- `admin-resource · busy, success, confirm · 390`: `locator.click` timed out waiting for
+  `[data-region="resource-form"]` button `/^Retire Hampstead/`.
+- `A11Y-1 · admin-resource · axe` (1440): `locator.click` timed out at the 9-minute test limit.
+
+The orchestrator's reading of CI's failure artefacts (error-context page snapshots), not yet proven: the CI page for
+`admin-users · ready · 390` lists a **Grace Owusu** row, the user an admin-users write state adds (one extra row is the
+33 px). The CI page for `admin-resource · busy · 390` shows Hampstead already **Retired**, so its Retire button is
+gone. So the parity write states (success, confirm, deactivated, retire and the like) change the one seeded database
+that every project and worker shares, and what a later screenshot sees depends on which test ran first. Locally the
+order happened to hide it; CI's did not.
+
+1. Confirm or refute that reading from `parity.ts`, `support/` (`app.ts`, `fixture.ts`, `suite.ts`), the parity specs
+   and `scripts/e2e.mjs`.
+2. Write t1: a test tagged `A11Y-1 · ` (e2e C2 naming) that reproduces it deterministically on any machine. For
+   example: run an admin-users write state, then the admin-users ready state, in one fixed order on one worker, and
+   assert the ready state sees only the seeded users; the same for admin-resource after a retire. It must fail on
+   HEAD **for the reported reason** (an extra user row, or Hampstead already retired), and its failure message must
+   say so. Put it under `tests/Aries.Bookings.Web.UiCheck/runner/` or beside the parity specs, as fits the suite.
+3. Run it with `npx -y -p node@24 npm run e2e -- --ignore-snapshots <its path or a --grep>` and report the exact
+   failure lines. Run the whole UiCheck once with `--ignore-snapshots` and report the counts.
+
+Change only `tests/Aries.Bookings.Web.UiCheck/` (never a `*-snapshots/` folder); nothing staged or committed.
+
+## Lessons from earlier features
+
+- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
+- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
+- F3/3: Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
+- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/bug1/prompts/02-web-tester.md b/docs/trace/bug1/prompts/02-web-tester.md
new file mode 100644
index 0000000..55dcf0f
--- /dev/null
+++ b/docs/trace/bug1/prompts/02-web-tester.md
@@ -0,0 +1,51 @@
+# 02 · web-tester · bug1 · green-web · round 1
+
+Node: bug1 · CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
+Worktree: .claude/worktrees/bug1 (HEAD e1e54e9)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+
+## Acceptance
+
+- t1: a failing test reproduces the symptom, tagged Rule A11Y-1.
+- Given the UiCheck run in CI's setup (app and browser in one Linux container, E2E_DATABASE to a postgres:17 service),
+  When npm run e2e runs against the committed baselines, Then all its tests pass, admin-users at 390 matches its
+  baselines and the admin-resource clicks complete.
+- Given the e2e job in the CI run on main, When the bug1 merge is pushed, Then it ends green.
+
+## Task
+
+Green for bug1. The fix lives in `tests/Aries.Bookings.Web.UiCheck/`, which only your role may write, so you make it.
+t1 (e1e54e9) is the two serial pairs at the end of `parity/admin-users.spec.ts` and `parity/admin-resource.spec.ts`:
+on HEAD the read tests fail because a busy state's write, held by `support/app.ts` `hold()`, reaches the shared
+database when it is let go.
+
+Make a busy state's held write unable to change the shared database, so that every later test reads the seed, keeping
+e2e C1 as it is (one server, one fresh database per run) and changing no app code. For example, `hold()` answers the
+held request itself when it lets go (fulfil it, or abort it) instead of sending it to the API; or `hold()` keeps the
+request away from the API in a way that `page.unrouteAll()` cannot undo. Every busy state must still show its busy
+UI exactly as now: its shots and assertions do not change.
+
+If t1 cannot be made to pass without a per-test database reset, an API change or an e2e contract change, do not build
+it: say so in your reply with the reason, and change nothing.
+
+Never weaken t1 or any other test. Run t1
+(`npx -y -p node@24 npm run e2e -- --ignore-snapshots --grep "held writes and the shared database"`, 4/4), then the
+whole UiCheck with `--ignore-snapshots` (report the counts), then once comparing shots
+(`npx -y -p node@24 npm run e2e`, no snapshot update), and report the counts. Change only
+`tests/Aries.Bookings.Web.UiCheck/` (never a `*-snapshots/` folder); nothing staged or committed.
+
+## Lessons from earlier features
+
+- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
+- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
+- F3/3: Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
+- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.
+
+## Reply: one JSON object as your agent file says
diff --git a/tests/Aries.Bookings.Web.UiCheck/parity/admin-resource.spec.ts b/tests/Aries.Bookings.Web.UiCheck/parity/admin-resource.spec.ts
index 81daf15..62491c3 100644
--- a/tests/Aries.Bookings.Web.UiCheck/parity/admin-resource.spec.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/parity/admin-resource.spec.ts
@@ -1,4 +1,4 @@
-import { Page, expect, test } from '@playwright/test';
+import { Page, Request, expect, test } from '@playwright/test';
 import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
 import { apiResource, futureBookingsOf, page as pageOf, resource, variant } from '../support/fixture';
 import { ROLE_REFUSED_DETAIL, roleRefused } from '../support/pinned-problems';
@@ -142,3 +142,34 @@ test('USER-2 · admin-resource · forbidden shows its own signed line, not the A
     .toHaveText('Resource settings are for admins, and you are signed in as a member. Go back to find to book a room.');
   await expect(page.locator('main')).not.toContainText(ROLE_REFUSED_DETAIL);
 });
+
+// bug1 (CI run 44450638491): busy holds the retirement unanswered so that the one shared database keeps Hampstead in
+// service, but a held request is no guarantee. In CI's A11Y-1 · admin-resource · axe the busy page at 390 closed with
+// its POST still held; the next page's real read of Hampstead said retired (CI's trace, 03:22:57 false, 03:22:59
+// true), and every later Retire Hampstead click waited out its test (busy, success, confirm · 390; the axe test at its
+// 9-minute limit). Here the hold is let go on purpose with page.unrouteAll(), which sends a held request on
+// (Playwright 1.65.1), as the closing page did by chance; the next test, on the same worker and in this fixed order,
+// must still read the seed.
+test.describe.serial('admin-resource · held writes and the shared database', () => {
+  test('A11Y-1 · admin-resource · busy, then its held retirement let go, as a closing page can let it go', async ({ page }) => {
+    const writes: Request[] = [];
+    page.on('request', (r) => {
+      if (r.method() === 'POST' && new URL(r.url()).pathname.startsWith('/api/resources/')) writes.push(r);
+    });
+    await preparePage(page);
+    await states.busy(page);
+    expect(writes.map((w) => new URL(w.url()).pathname), 'busy holds one write').toEqual([`/api/resources/${hampstead.id}/retirement`]);
+    await page.unrouteAll();
+    await Promise.all(writes.map((w) => w.response()));
+  });
+
+  test('A11Y-1 · admin-resource · Hampstead after busy is still in service as seeded, its Retire button there', async ({ page }) => {
+    await preparePage(page);
+    const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === `/api/resources/${hampstead.id}`);
+    await openReady(page, hampstead.id, hampstead.name);
+    const body = (await (await read).json()) as { retired: boolean };
+    expect(body.retired, `GET /api/resources/${hampstead.id}: ${hampstead.name} is already retired, which the seed is not; a busy state's held POST /api/resources/${hampstead.id}/retirement reached the shared database`).toBe(false);
+    await expect(form(page).getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) }),
+      `${hampstead.name}'s Retire button in resource-form (gone once it is retired)`).toHaveCount(1);
+  });
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/parity/admin-users.spec.ts b/tests/Aries.Bookings.Web.UiCheck/parity/admin-users.spec.ts
index 283cc71..4e7f01e 100644
--- a/tests/Aries.Bookings.Web.UiCheck/parity/admin-users.spec.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/parity/admin-users.spec.ts
@@ -1,6 +1,6 @@
-import { Page, expect, test } from '@playwright/test';
+import { Page, Request, expect, test } from '@playwright/test';
 import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
-import { apiUser, page as pageOf, user, variant } from '../support/fixture';
+import { apiUser, page as pageOf, seed, user, variant } from '../support/fixture';
 import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';
 
 // docs/design/screens/admin-users, F3 regions: user-table, add-user, deactivate. Signed in as the seed's Admin.
@@ -123,3 +123,36 @@ test('USER-1 · admin-users · a duplicate email through the real API reads the
   await expect(addForm(page).locator('.k-error-summary__list li')).toHaveText([signed]);
   await expect(addForm(page).locator('.k-field__error')).toHaveText([signed]);
 });
+
+// bug1 (CI run 44450638491): busy holds its writes unanswered so that the one shared database stays as seeded, but a
+// held request is no guarantee. In CI an axe test's busy page closed with its write still held and the write reached
+// the API (CI's trace: the next page's real read already had the change); every later state then read a database the
+// seed does not have (admin-users · ready · 390 listed Grace Owusu, its page 33 px taller), in whatever order the run
+// put them. Here the hold is let go on purpose with page.unrouteAll(), which sends a held request on (Playwright
+// 1.65.1), as the closing page did by chance; the next test, on the same worker and in this fixed order, must still
+// read the seed.
+test.describe.serial('admin-users · held writes and the shared database', () => {
+  test('A11Y-1 · admin-users · busy, then its held writes let go, as a closing page can let them go', async ({ page }) => {
+    const writes: Request[] = [];
+    page.on('request', (r) => {
+      if (r.method() === 'POST' && new URL(r.url()).pathname.startsWith('/api/users')) writes.push(r);
+    });
+    await preparePage(page);
+    await states.busy(page);
+    expect(writes.map((w) => new URL(w.url()).pathname), 'busy holds its two writes').toEqual(['/api/users', `/api/users/${ben.id}/deactivation`]);
+    await page.unrouteAll();
+    await Promise.all(writes.map((w) => w.response()));
+  });
+
+  test('A11Y-1 · admin-users · ready after busy lists exactly the seeded users, with Ben Carter still active', async ({ page }) => {
+    await preparePage(page);
+    await states.ready(page);
+    const listed = (await table(page).getByRole('rowheader').allInnerTexts()).map((n) => n.trim()).sort();
+    const seeded = seed.users.map((u) => u.name).sort();
+    expect(listed.filter((n) => !seeded.includes(n)),
+      'users on ready that the seed does not have: a busy state\'s held POST /api/users reached the shared database').toEqual([]);
+    expect(listed, 'ready lists exactly the seeded users').toEqual(seeded);
+    await expect(table(page).getByRole('button', { name: new RegExp(`Deactivate.*${ben.name}`) }),
+      `${ben.name} is still active as seeded (a busy state's held deactivation did not reach the shared database)`).toHaveCount(1);
+  });
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/support/app.ts b/tests/Aries.Bookings.Web.UiCheck/support/app.ts
index 045079c..ea25c2c 100644
--- a/tests/Aries.Bookings.Web.UiCheck/support/app.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/support/app.ts
@@ -1,5 +1,7 @@
 import AxeBuilder from '@axe-core/playwright';
 import { Browser, Page, Request, Route, expect } from '@playwright/test';
+import { createServer } from 'node:http';
+import { AddressInfo, Socket } from 'node:net';
 import { DESIGN_NOW } from './fixture';
 import { assertSecureContext } from './secure-context';
 
@@ -79,16 +81,80 @@ export const api = (method: string, path: string | RegExp, query: Record<string,
   (typeof path === 'string' ? url.pathname === path : path.test(url.pathname)) &&
   Object.entries(query).every(([k, v]) => url.searchParams.get(k) === v);
 
+// bug1: a held request must never reach the API. Left paused in the route, it is not held at all: page.unrouteAll()
+// sends it on, and so does page.close() (Playwright 1.65.1, Chromium: 10 of 10 paused POSTs reached the server on a
+// page close, 0 of 10 on a context close). So a held request is sent on at once, with its own path and query, to a
+// sink: a server in this worker that takes it and never answers. The page sees it in flight exactly as before; the
+// API never sees it, whatever lets it go. The sink lets it go (closes the connection: the request fails, no answer
+// is made up) when the page's routes are removed with page.unrouteAll() or the page closes.
+
+/** A server in this worker that takes every request sent to it and never answers until `letGo()`. */
+async function openSink(): Promise<{ origin: string; letGo: () => void }> {
+  const held = new Set<Socket>();
+  let open = true;
+  const server = createServer((request) => {
+    if (!open) request.socket.destroy();
+  });
+  server.on('connection', (socket) => {
+    if (!open) return void socket.destroy();
+    held.add(socket);
+    socket.on('close', () => held.delete(socket));
+  });
+  server.unref();
+  await new Promise<void>((resolve, reject) => {
+    server.once('error', reject);
+    server.listen(0, '127.0.0.1', () => resolve());
+  });
+  const { port } = server.address() as AddressInfo;
+  return {
+    origin: `http://127.0.0.1:${port}`,
+    letGo: () => {
+      if (!open) return;
+      open = false;
+      for (const socket of held) socket.destroy();
+      server.close();
+    },
+  };
+}
+
+// The holds on each page, let go together when its routes are removed (page.unrouteAll) or it closes.
+const letGoes = new WeakMap<Page, (() => void)[]>();
+
+function letGoWithPage(page: Page, letGo: () => void) {
+  let list = letGoes.get(page);
+  if (!list) {
+    const all = (list = [] as (() => void)[]);
+    letGoes.set(page, all);
+    const letGoAll = () => all.splice(0).forEach((f) => f());
+    const unrouteAll = page.unrouteAll.bind(page);
+    page.unrouteAll = async (options) => {
+      try {
+        await unrouteAll(options);
+      } finally {
+        letGoAll();
+      }
+    };
+    page.once('close', letGoAll);
+  }
+  list.push(letGo);
+}
+
 /** Holds every request that matches, unanswered, so the screen stays in flight (busy and loading states). Resolves
- * once the first one has been sent. The held requests are dropped when the page closes. */
+ * once the first one has been sent. A held request goes to this worker's sink, never to the API, so a held write
+ * cannot change the shared database (bug1); it fails, unanswered, when the page's routes are removed or the page
+ * closes. */
 export async function hold(page: Page, matches: Matcher): Promise<{ sent: Promise<Request> }> {
   let markSent: (r: Request) => void = () => undefined;
   const sent = new Promise<Request>((resolve) => (markSent = resolve));
+  const sink = await openSink();
+  letGoWithPage(page, sink.letGo);
   await page.route((url) => url.pathname.startsWith('/api/'), async (route: Route) => {
     const request = route.request();
-    if (!matches(new URL(request.url()), request)) return route.fallback();
+    const url = new URL(request.url());
+    if (!matches(url, request)) return route.fallback();
     markSent(request);
-    // Never answered: the test ends with the request in flight.
+    // Never answered: the test ends with the request in flight, at the sink.
+    await route.continue({ url: `${sink.origin}${url.pathname}${url.search}` });
   });
   return { sent };
 }
```
