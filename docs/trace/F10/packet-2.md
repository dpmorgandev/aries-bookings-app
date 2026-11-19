# F10 review packet 2 (HEAD 9b26fab)

## Rules
## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| HAND-2 | MUST | Live app link | With demo credentials in the README. |

F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
skeleton released to Render and Neon).

## Lessons
- F10/2: When a fix changes how a tool works beyond what its contract says, offer the contract change to David before review, and check any script-order assumption against the tool's documented run order.
- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Commits (git log main..HEAD with trailers)
```text
9b26fab plan(F10): gates g1-g5 pass after finding 2
Node: F10
Step: work
Finding: F10/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

9d2133c test(F10): Postman collection pinned to e2e C3 (finding 2)
Node: F10
Step: red
Rule: HAND-2
Finding: F10/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

87cf077 plan(F10): finding 2 red prompt
Node: F10
Step: work
Finding: F10/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

8e55e39 spec(F10): e2e C3 describes the Postman sign-in path; rulings for F10/1 and F10/2
Node: F10
Step: work
Rule: HAND-2
Finding: F10/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

68339a6 plan(F10): finding 2, waiting on David (spec fix e2e C3, rule change check)
Node: F10
Step: work
Finding: F10/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

13f60ae plan(F10): investigator prompt for finding 2
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

37ad61e docs(context): f10-review-1-fail-postman-contract
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

40c9682 plan(F10): review 1 FAIL (reviewer R1), security PASS; finding 2 evidence
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

5085ca6 plan(F10): review 1 packet and prompts
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

46ba706 plan(F10): gates g1-g5 pass after finding 1
Node: F10
Step: work
Finding: F10/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

1a4b22e fix(F10): e2e job sets up Node and installs the web app's packages
Node: F10
Step: green
Rule: HAND-2
Finding: F10/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

78ad372 plan(F10): finding 1 green prompt
Node: F10
Step: work
Finding: F10/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

5d68a87 test(F10): red for finding 1 (e2e job web install and Node)
Node: F10
Step: red
Rule: HAND-2
Finding: F10/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

64f9583 plan(F10): finding 1 red prompt
Node: F10
Step: work
Finding: F10/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

f4a5707 spec(F10): e2e C4 job installs the web build's prerequisites; Neon database neondb
Node: F10
Step: work
Finding: F10/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

c6e49bf plan(F10): finding 1, waiting on David (spec fix, e2e C4)
Node: F10
Step: work
Finding: F10/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

a874c01 plan(F10): investigator prompt for finding 1
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

7ebe2e1 docs(context): f10-finding-1-e2e-web-packages (green prompt sha corrected)
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

9342369 docs(context): f10-finding-1-e2e-web-packages
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

fb08229 plan(F10): finding 1 evidence (e2e job installs no web packages)
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

1a8e0a9 plan(F10): gates g1-g5 pass
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

7da68b6 feat(F10): green api
Node: F10
Step: green
Rule: HAND-2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

1a0168b plan(F10): green api prompt
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

d3c1e41 test(F10): red api
Postman: folder F10 skeleton live (HAND-2, C20 #10); one sign-in path with a per-role token cache, stores a session only on 201, waits Retry-After on 429; fixed roles via a disabled X-Sign-In-As header. 132 pm.test lines unchanged. F2 2, F3 2, F10 2 demo sign-ins per folder.
Node: F10
Step: red
Rule: HAND-2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

ef411f0 plan(F10): red api prompt
Node: F10
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

fbed49e plan(F10): start
Node: F10
Step: start
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>

```

## gates.log
```text
2026-11-19T02:03:17Z · red-scope · node .claude/hooks/lib/roles.mjs check api-tester (whole tree; --since had no baseline; tree clean at dispatch) · exit 0 · HEAD ef411f0
2026-11-19T02:03:17Z · red-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD ef411f0
2026-11-19T02:03:17Z · red-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class *CiWorkflowTests (16: 5 fail, 11 guards pass) · exit 2 · HEAD ef411f0
2026-11-19T02:04:55Z · green-scope · node .claude/hooks/lib/roles.mjs check api-builder (whole tree) · exit 0 · HEAD 1a0168b
2026-11-19T02:04:55Z · green-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class *CiWorkflowTests (16/16) · exit 0 · HEAD 1a0168b
2026-11-19T02:05:27Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 7da68b6
2026-11-19T02:05:38Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 7da68b6
2026-11-19T02:05:41Z · g1 · npm run lint (node@24) · exit 1 · HEAD 7da68b6
2026-11-19T02:06:13Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 7da68b6
2026-11-19T02:06:25Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 7da68b6
2026-11-19T02:06:35Z · g1 · npm run lint (node@24) · exit 0 · HEAD 7da68b6
2026-11-19T02:06:42Z · g1 · npm run build (node@24) · exit 0 · HEAD 7da68b6
2026-11-19T02:06:45Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 7da68b6
2026-11-19T02:06:49Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 7da68b6
2026-11-19T02:06:53Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 32 ) · exit 0 · HEAD 7da68b6
2026-11-19T02:07:06Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 7da68b6
2026-11-19T02:07:19Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 7da68b6
2026-11-19T02:08:29Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 99 passed (54.0s) ) · exit 0 · HEAD 7da68b6
2026-11-19T02:08:29Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 7da68b6
2026-11-19T02:08:29Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 7da68b6
2026-11-19T02:17:02Z · red-scope · node .claude/hooks/lib/roles.mjs check api-tester (whole tree) · exit 0 · HEAD 64f9583
2026-11-19T02:17:02Z · red-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 64f9583
2026-11-19T02:17:02Z · red-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class *CiWorkflowTests (18: the 2 F10/1 tests fail, 16 pass) · exit 2 · HEAD 64f9583
2026-11-19T02:18:06Z · green-scope · node .claude/hooks/lib/roles.mjs check api-builder (whole tree) · exit 0 · HEAD 78ad372
2026-11-19T02:18:06Z · green-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class *CiWorkflowTests (18/18) · exit 0 · HEAD 78ad372
2026-11-19T02:18:13Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 1a4b22e
2026-11-19T02:18:24Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 1a4b22e
2026-11-19T02:18:31Z · g1 · npm run lint (node@24) · exit 0 · HEAD 1a4b22e
2026-11-19T02:18:36Z · g1 · npm run build (node@24) · exit 0 · HEAD 1a4b22e
2026-11-19T02:18:39Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:18:43Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:18:47Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 34 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:18:57Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:19:11Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:31:18Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) (  ) · exit 1 · HEAD 1a4b22e
2026-11-19T02:31:38Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 1a4b22e
2026-11-19T02:31:50Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 1a4b22e
2026-11-19T02:31:55Z · g1 · npm run lint (node@24) · exit 0 · HEAD 1a4b22e
2026-11-19T02:32:00Z · g1 · npm run build (node@24) · exit 0 · HEAD 1a4b22e
2026-11-19T02:32:02Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:32:05Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:32:09Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 34 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:32:19Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:32:32Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:34:15Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 97 passed (1.5m) ) · exit 1 · HEAD 1a4b22e
2026-11-19T02:37:31Z · env · dotnet build-server shutdown (David: "a", after two g4 page-load timeouts) · exit 0 · HEAD 1a4b22e
2026-11-19T02:39:32Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; after build-server shutdown) (  99 passed (54.8s) ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:39:32Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 1a4b22e
2026-11-19T02:39:33Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 1a4b22e
2026-11-19T02:43:23Z · review-1 · reviewer FAIL (R1 P1), security PASS · patch-id ace9617b95e3ebf262ec18dcda6016fc91f9f632 · HEAD 5085ca6
2026-11-19T02:54:54Z · red-scope · node .claude/hooks/lib/roles.mjs check api-tester (whole tree) · exit 0 · HEAD 87cf077
2026-11-19T02:54:54Z · red-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 87cf077
2026-11-19T02:54:54Z · red-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests (37/37; F10-2.4 guards pass: spec fixed first, bite shown on a mutated copy) · exit 0 · HEAD 87cf077
2026-11-19T02:55:03Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 9d2133c
2026-11-19T02:55:14Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 9d2133c
2026-11-19T02:55:19Z · g1 · npm run lint (node@24) · exit 0 · HEAD 9d2133c
2026-11-19T02:55:25Z · g1 · npm run build (node@24) · exit 0 · HEAD 9d2133c
2026-11-19T02:55:28Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 9d2133c
2026-11-19T02:55:32Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 9d2133c
2026-11-19T02:55:37Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 9d2133c
2026-11-19T02:55:46Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 9d2133c
2026-11-19T02:56:01Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 9d2133c
2026-11-19T02:57:10Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 99 passed (53.8s) ) · exit 0 · HEAD 9d2133c
2026-11-19T02:57:10Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 9d2133c
2026-11-19T02:57:11Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 9d2133c
```

## Diff (git diff main...HEAD)
```diff
diff --git a/.github/workflows/ci.yml b/.github/workflows/ci.yml
index 0a54e73..e4d7510 100644
--- a/.github/workflows/ci.yml
+++ b/.github/workflows/ci.yml
@@ -52,7 +52,7 @@ jobs:
       - run: npm run build
 
   e2e:
-    if: github.ref == 'refs/heads/main' && hashFiles('tests/Aries.Bookings.Web.UiCheck/package.json') != ''
+    if: github.event_name == 'push' && github.ref == 'refs/heads/main'
     runs-on: ubuntu-latest
     container: mcr.microsoft.com/playwright:v1.65.1-noble
     services:
@@ -73,10 +73,23 @@ jobs:
       - uses: actions/setup-dotnet@v4
         with:
           global-json-file: global.json
+      - uses: actions/setup-node@v4
+        with:
+          node-version-file: .nvmrc
+          cache: npm
+          cache-dependency-path: |
+            src/Aries.Bookings.Web/package-lock.json
+            tests/Aries.Bookings.Web.UiCheck/package-lock.json
+      # scripts/e2e.mjs builds the web app first, so its packages must be installed too.
+      - run: npm ci
+        working-directory: src/Aries.Bookings.Web
       - run: npm ci
         working-directory: tests/Aries.Bookings.Web.UiCheck
       - run: npm run e2e
         working-directory: tests/Aries.Bookings.Web.UiCheck
+        env:
+          # The service by its label on the job's network; scripts/e2e.mjs adds Database=e2e_<timestamp>. No password (trust).
+          E2E_DATABASE: Host=postgres;Username=aries
       - uses: actions/upload-artifact@v4
         if: failure()
         with:
diff --git a/docs/context/20261119-020858-f10-finding-1-e2e-web-packages.md b/docs/context/20261119-020858-f10-finding-1-e2e-web-packages.md
new file mode 100644
index 0000000..14afb6e
--- /dev/null
+++ b/docs/context/20261119-020858-f10-finding-1-e2e-web-packages.md
@@ -0,0 +1,42 @@
+---
+timestamp: 2026-11-19T02:08:58Z
+previous-context: 20261119-013826-f3-signed-off-merged.md
+checkpoint: false
+node: F10
+step: fail-1
+branch: feature/F10
+head: fb08229
+tests: 642/642
+next-action: Dispatch the investigator on docs/trace/F10/findings/1-evidence.md
+---
+## Summary
+F10 Skeleton live started. Red (d3c1e41): CiWorkflowTests pins ci.yml (5 failing, 11 guards), Postman F10 folder,
+and the Postman 429 cascade fixed (one sign-in path, per-role token cache). Green (7da68b6): e2e if is push to main
+only, no job-level hashFiles; E2E_DATABASE Host=postgres;Username=aries. Gates g1-g5 pass, 642/642.
+FAIL-1 finding 1 (source orchestrator): the e2e job installs no packages in src/Aries.Bookings.Web, but e2e.mjs builds it.
+Harness queue refused by /harness-change's own rule (no harness finding or repeat for any of the six).
+
+## Done since last
+fb08229 plan(F10): finding 1 evidence (e2e job installs no web packages)
+1a8e0a9 plan(F10): gates g1-g5 pass
+7da68b6 feat(F10): green api
+1a0168b plan(F10): green api prompt
+d3c1e41 test(F10): red api
+ef411f0 plan(F10): red api prompt
+fbed49e plan(F10): start
+
+## State
+branch feature/F10 · head fb08229 · tests 642/642 · uncommitted 0 · blockers none · 27 min on F10
+
+## Next action
+Dispatch the investigator on docs/trace/F10/findings/1-evidence.md, then route the finding (red, green, gates, review).
+
+## Open decisions
+David's one-time C21 set-up (Neon, Render Blueprint on branch live, UptimeRobot) before the release step.
+e2e C3 says a folder sets role in its own pre-request script; folder scripts run after the collection's (spec fix to offer).
+admin-users 403 read shows the API detail; no signed forbidden line exists (contract gap, F3 reviewer R5).
+
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F10/findings/1-evidence.md
+docs/trace/F10/gates.log
diff --git a/docs/context/20261119-024340-f10-review-1-fail-postman-contract.md b/docs/context/20261119-024340-f10-review-1-fail-postman-contract.md
new file mode 100644
index 0000000..2a88de6
--- /dev/null
+++ b/docs/context/20261119-024340-f10-review-1-fail-postman-contract.md
@@ -0,0 +1,48 @@
+---
+timestamp: 2026-11-19T02:43:40Z
+previous-context: 20261119-020858-f10-finding-1-e2e-web-packages.md
+checkpoint: false
+node: F10
+step: fail-1
+branch: feature/F10
+head: 40c9682
+tests: 643/643
+next-action: Dispatch the investigator on docs/trace/F10/findings/2-evidence.md (Postman sign-in vs e2e C3)
+---
+## Summary
+Finding 1 fixed in code: ci.yml e2e job sets up Node from .nvmrc and runs npm ci in the web folder (spec fix e2e C4
+on David's yes; Neon database neondb on his ruling). Gates g1-g5 pass on 1a4b22e after two environment g4 timeouts
+and a build-server shutdown (David: "a"). Review 1: security PASS (P2: no permissions block; actions on v4 tags),
+reviewer FAIL R1 P1: the Postman X-Sign-In-As per-role sign-in disagrees with e2e C3. Finding 2 opened.
+
+## Done since last
+40c9682 plan(F10): review 1 FAIL (reviewer R1), security PASS; finding 2 evidence
+5085ca6 plan(F10): review 1 packet and prompts
+46ba706 plan(F10): gates g1-g5 pass after finding 1
+1a4b22e fix(F10): e2e job sets up Node and installs the web app's packages
+78ad372 plan(F10): finding 1 green prompt
+5d68a87 test(F10): red for finding 1 (e2e job web install and Node)
+64f9583 plan(F10): finding 1 red prompt
+f4a5707 spec(F10): e2e C4 job installs the web build's prerequisites; Neon database neondb
+c6e49bf plan(F10): finding 1, waiting on David (spec fix, e2e C4)
+a874c01 plan(F10): investigator prompt for finding 1
+
+## State
+branch feature/F10 · head 40c9682 · tests 643/643 · uncommitted 0 · blockers none · 62 min on F10
+
+## Next action
+Dispatch the investigator on docs/trace/F10/findings/2-evidence.md, then route finding 2 (likely a SPEC FIX for e2e C3).
+
+## Open decisions
+F10/1 criterion 1.3 (the real CI run on main ends green) waits for the push after sign-off.
+David's C21 Render Blueprint on branch live waits for the release; Neon is ready (database neondb).
+Reviewer P2s R2 (acceptance line says the file check moves into a step) and R3 (test message names C8 for e2e).
+Security P2s S1 (no permissions block) and S2 (actions on major tags).
+admin-users 403 read shows the API detail; no signed forbidden line exists (F3 reviewer R5).
+
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F10/findings/1.json
+docs/trace/F10/findings/2-evidence.md
+docs/trace/F10/verdicts/1-reviewer.json
+docs/trace/F10/verdicts/1-security.json
diff --git a/docs/contracts/deployment.md b/docs/contracts/deployment.md
index de6398c..24b63ed 100644
--- a/docs/contracts/deployment.md
+++ b/docs/contracts/deployment.md
@@ -162,7 +162,7 @@ pausing it afterwards saves instance hours.
 ### Neon
 
 C17. One project `aries-bookings`, region `aws-eu-central-1` (Frankfurt, beside Render's Frankfurt), Postgres 17,
-default branch `main`, database `aries`, the default owner role. No dev branch on Neon: local and CI use their own
+default branch `main`, database `neondb` (Neon's default; David, 2026-11-19), the default owner role. No dev branch on Neon: local and CI use their own
 Postgres. One manual snapshot before F9 (the free plan's one).
 
 ### Local run
diff --git a/docs/contracts/e2e.md b/docs/contracts/e2e.md
index 0e4d524..0395758 100644
--- a/docs/contracts/e2e.md
+++ b/docs/contracts/e2e.md
@@ -95,11 +95,8 @@ Replaces `tests/qa/*.http`. Kept current by the **api-tester** in each node's re
   `tests/postman/local.postman_environment.json` (`baseUrl` `http://localhost:5080`),
   `tests/postman/live.postman_environment.json` (`baseUrl` the Render URL), `tests/postman/README.md` (import the
   three files in Postman, pick an environment, set `role`, run a folder). No password or key is in any of them.
-- Variables: `baseUrl`, `role` (`Member` or `Admin`), and `token`, `tokenExpiresAt`, set only by the script.
-- **Sign-in, pre-request.** Collection auth is Bearer `{{token}}`. The collection's pre-request script: if `token` is
-  empty or `tokenExpiresAt` is under a minute away, `pm.sendRequest` `GET {{baseUrl}}/api/demo-accounts`, take the
-  entry whose `role` is `{{role}}`, `POST {{baseUrl}}/api/demo-sessions` `{ userId }`, and store `accessToken` and
-  `expiresAt`. A folder that needs the other role sets `role` in its own pre-request script.
+- Variables: `baseUrl` and `role` (`Member` or `Admin`), set by hand. Set only by the scripts: `token` and `tokenExpiresAt` (the token for `{{role}}`), `adminToken`, `adminTokenExpiresAt`, `memberToken` and `memberTokenExpiresAt` (one cached token per role for the run), and `signInBlockedUntil`.
+- **Sign-in, pre-request.** Collection auth is Bearer `{{token}}`. The collection's pre-request script is the one sign-in path. Postman runs it before any folder or request script, so neither of those can choose the role for it. The script first picks the request's role. A request that must run as one role carries a **disabled** header `X-Sign-In-As: Admin` or `Member`. A disabled header is never sent; the script reads it and sets that role's token as the request's `Authorization` header. A request that inherits the collection auth runs as `{{role}}`. A `noauth` request with no such header signs in nothing. If the role's cached token is missing or expires in under a minute, the script calls `pm.sendRequest` `GET {{baseUrl}}/api/demo-accounts`, takes the entry with that `role`, and sends `POST {{baseUrl}}/api/demo-sessions` `{ userId }`. Only a 201 with a string `accessToken` is stored, as that role's `accessToken` and `expiresAt`; a refused sign-in is never stored. On a 429 the script waits `Retry-After` (at most 65 s) and tries once more. If that is refused too, it sets `signInBlockedUntil`, and later requests go without a token until then instead of each signing in again. A request that signs in through the demo picker itself stores its 201 session as that role's token in its tests. A folder run so signs in at most once per role and stays under api-contract C1.8's 10 a minute. No folder script sets `role`.
 - **Structure.** One folder per node, in node order (`F2 skeleton`, `F3 users and resources`, …). Request names
   start with the rule ID: `BOOK-1 · same slot again → 409`. Each request has `pm.test`s for its status and `ruleId`.
   Create calls send `Idempotency-Key: {{$guid}}`; the API-5 pair stores one key in a collection variable and sends it
@@ -113,5 +110,7 @@ Replaces `tests/qa/*.http`. Kept current by the **api-tester** in each node's re
 
 Deployment owns `.github/workflows/ci.yml` (testing C12 lists the other steps). **On pushes to `main` only**, a
 separate job: `container: mcr.microsoft.com/playwright:v1.65.1-noble`, a `postgres:17` service container,
-`actions/setup-dotnet`, then `npm ci` and `npm run e2e` in `tests/Aries.Bookings.Web.UiCheck` (every parity spec,
+`actions/setup-dotnet` with `global-json-file: global.json`, `actions/setup-node` with `node-version-file: .nvmrc`,
+`npm ci` in `src/Aries.Bookings.Web` (the web build that `npm run e2e` runs first, C1), then `npm ci` and
+`npm run e2e` in `tests/Aries.Bookings.Web.UiCheck` (every parity spec,
 every axe test, every journey, every baseline). Failure artefacts (`test-results/`, the HTML report) are uploaded.
diff --git a/docs/plans/build.dag.yaml b/docs/plans/build.dag.yaml
index 130bbe8..cd9de11 100644
--- a/docs/plans/build.dag.yaml
+++ b/docs/plans/build.dag.yaml
@@ -288,8 +288,8 @@ nodes:
   parallel_safe: false
   migrations: false
   budget: 45m
-  status: pending
-  attempts: 0
+  status: in_progress
+  attempts: 2
   signed_off: null
   cut: []
   acceptance: ['Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job''s
diff --git a/docs/trace/F10/findings/1-evidence.md b/docs/trace/F10/findings/1-evidence.md
new file mode 100644
index 0000000..4de7f9c
--- /dev/null
+++ b/docs/trace/F10/findings/1-evidence.md
@@ -0,0 +1,19 @@
+# F10 finding 1 · evidence
+
+source: orchestrator (read while gating green at 7da68b6; no gate covers it)
+
+Acceptance line: "Given ci.yml on main, When pushed, Then every job in the CI run on main ends green."
+
+1. `.github/workflows/ci.yml`, job `e2e` (HEAD 7da68b6): its steps are checkout · setup-dotnet · `npm ci` with
+   `working-directory: tests/Aries.Bookings.Web.UiCheck` · `npm run e2e` in the same folder · upload on failure.
+   No step installs packages in `src/Aries.Bookings.Web`.
+2. `tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs:97-98`: unless `E2E_SKIP_BUILD=1`, `main()` first runs
+   `must('npm', ['run', 'build'], { cwd: web })`, the Angular build in `src/Aries.Bookings.Web`.
+3. `src/Aries.Bookings.Web/package.json` `build` runs `ng build`. Without `node_modules` there, `ng` is not found.
+   The same failure was seen locally at 02:05:41Z in this worktree before `npm ci` was run in the web folder
+   (`docs/trace/F10/gates.log`, g1 `npm run lint` exit 1: "'ng' is not recognized as an internal or external command").
+4. `CiWorkflowTests` (16/16 on 7da68b6) checks the e2e job's steps (`E2e_job_sets_up_dotnet_then_runs_npm_ci_and_npm_run_e2e_in_UiCheck`)
+   but not that the web app's packages are installed before `npm run e2e`.
+
+Expected on the first push to main after merge: job `e2e` fails at `npm run build` inside e2e.mjs; the acceptance
+line fails.
diff --git a/docs/trace/F10/findings/1.json b/docs/trace/F10/findings/1.json
new file mode 100644
index 0000000..a5d0f3c
--- /dev/null
+++ b/docs/trace/F10/findings/1.json
@@ -0,0 +1,77 @@
+{
+  "schema_version": 1,
+  "id": "F10/1",
+  "node": "F10",
+  "k": 1,
+  "rules": [
+    "HAND-2"
+  ],
+  "status": "open",
+  "source": "gate",
+  "source_ref": "orchestrator read while gating green at 7da68b6 (no gate covers it); docs/trace/F10/findings/1-evidence.md",
+  "what_failed": "Expected: on the first push to main after merge, every job in the CI run ends green. What will happen: job e2e fails inside `npm run e2e`. scripts/e2e.mjs first runs `npm run build` (that is, `ng build`) in src/Aries.Bookings.Web, and no step of the job installs that folder's packages, so `ng` is not found. Locally the same failure appeared in this worktree before the web folder had node_modules: g1 `npm run lint` exited 1 with \"'ng' is not recognized\".",
+  "root_cause": "Confirmed. Contract e2e C4 (docs/contracts/e2e.md:114-117) lists the e2e job's steps as `actions/setup-dotnet`, then `npm ci` and `npm run e2e` in tests/Aries.Bookings.Web.UiCheck. It leaves out what its own C1 (docs/contracts/e2e.md:41-45) makes `npm run e2e` do first, which is `npm run build` in src/Aries.Bookings.Web. Everything downstream followed C4 to the letter. ci.yml's e2e job (.github/workflows/ci.yml:71-82) has checkout, setup-dotnet, `npm ci` in UiCheck only (:76-77) and `npm run e2e` (:78-82). It has no setup-node and no `npm ci` in the web folder. scripts/e2e.mjs:97-98 runs `must('npm', ['run', 'build'], { cwd: web })` unless E2E_SKIP_BUILD=1, and src/Aries.Bookings.Web/package.json:7 makes that `ng build`, which needs @angular/cli from that folder's node_modules (package.json:24). The UiCheck lockfile installs only @axe-core/playwright and @playwright/test (tests/Aries.Bookings.Web.UiCheck/package.json:8-11). The guard CiWorkflowTests.cs:281-293 pins C4's list, so it passes on the broken job. The red brief (docs/trace/F10/prompts/01-api-tester.md:35-40) asked for C4 to be pinned. The green brief (02-api-builder.md:29-43) limited the change to E2E_DATABASE and the job-level if. Neither was wrong against the contract. Locally, g4 at 7da68b6 (docs/trace/F10/gates.log:18) ran on Windows with --ignore-snapshots and node_modules already present in the web folder, so CI's Linux path was never run. Same cause, no failure proven: the job has no setup-node, so its Angular build runs on whatever Node the Playwright image ships rather than .nvmrc's 24 (.nvmrc:1). The web job (ci.yml:44-46) and the Dockerfile (docs/contracts/deployment.md:18, 'Node major from .nvmrc') both use .nvmrc's Node. The rest of the e2e path, checked and refuted as causes: (a) .NET SDK: ci.yml:73-75 runs setup-dotnet from global.json:1 (10.0.402), so `dotnet publish` at e2e.mjs:100 has its SDK. (b) Database: e2e.mjs:62 appends Database=e2e_<timestamp> to Host=postgres;Username=aries (ci.yml:82). MigrateAsync (src/Aries.Bookings.Persistence/PersistenceServiceCollectionExtensions.cs:50) creates a missing database. aries is the service's POSTGRES_USER (ci.yml:62), its superuser, and auth is trust (ci.yml:64). (c) Port: on Linux inDocker is false (e2e.mjs:28), so the app binds http://127.0.0.1:<free port> (e2e.mjs:110). (d) Browser origin: Playwright runs as `npx playwright test` in the same job container (e2e.mjs:136) against BASE_URL http://127.0.0.1:<port> (e2e.mjs:126). That is loopback and a secure context, which global-setup.ts:18 asserts. (e) Shots: with E2E_SHOTS unset, every screen with a baseline is shot (tests/Aries.Bookings.Web.UiCheck/parity.ts:239-245), and all five parity specs have -linux.png baselines in parity/*-snapshots. Not checked from the repo: whether the image provides ICU for .NET.",
+  "root_cause_kind": "spec",
+  "root_cause_key": "e2e-ci-job-skips-web-build-prerequisites",
+  "layer": "tests",
+  "files": [
+    ".github/workflows/ci.yml:71",
+    ".github/workflows/ci.yml:76",
+    "tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs:98",
+    "src/Aries.Bookings.Web/package.json:7",
+    "tests/Aries.Bookings.Web.UiCheck/package.json:8",
+    "tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs:282",
+    "docs/contracts/e2e.md:116",
+    "docs/contracts/e2e.md:42",
+    ".nvmrc:1"
+  ],
+  "proposed_fix": "Spec side: change e2e C4's step list so that, before the UiCheck install, the job sets up Node from .nvmrc and runs `npm ci` in src/Aries.Bookings.Web, the folder whose build C1 says `npm run e2e` runs. Then re-extract the contracts. API side, tests: extend CiWorkflowTests so the e2e job's ordered steps are checkout, then setup-dotnet with global.json, then setup-node with node-version-file .nvmrc, then `npm ci` with working-directory src/Aries.Bookings.Web, then `npm ci` in UiCheck, then `npm run e2e` in UiCheck. API side, builder: change only .github/workflows/ci.yml. In job e2e, add an actions/setup-node step with node-version-file .nvmrc. Optionally use npm caching with both lockfiles as cache-dependency-path. Add an `npm ci` step with working-directory src/Aries.Bookings.Web. Both go after setup-dotnet and before the UiCheck `npm ci`. Leave E2E_DATABASE, the job-level if, the container, the service and the upload step as they are. Do not set E2E_SKIP_BUILD in CI: C1 requires the run to build once.",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F10-1.1",
+      "rule_id": "HAND-2",
+      "effect": "tightens",
+      "given": "`.github/workflows/ci.yml` at HEAD, whose e2e job installs packages only in tests/Aries.Bookings.Web.UiCheck, while scripts/e2e.mjs:98 runs `npm run build` in src/Aries.Bookings.Web",
+      "when": "CiWorkflowTests reads jobs.e2e's steps in order",
+      "then": "A step running `npm ci` with working-directory src/Aries.Bookings.Web comes after checkout and before the step running `npm run e2e` in tests/Aries.Bookings.Web.UiCheck. With no such step the test fails, naming the missing web-folder install. It fails on HEAD 7ebe2e1.",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F10-1.2",
+      "rule_id": "HAND-2",
+      "effect": "tightens",
+      "given": "The web job and the Dockerfile build the Angular app on .nvmrc's Node major, 24 (ci.yml:44-46, deployment C2), and the e2e job at HEAD has no actions/setup-node step",
+      "when": "CiWorkflowTests reads jobs.e2e's steps in order",
+      "then": "An actions/setup-node step with `node-version-file: .nvmrc` comes before the web-folder `npm ci` step and before `npm run e2e`. With none the test fails. It fails on HEAD 7ebe2e1.",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F10-1.3",
+      "rule_id": "HAND-2",
+      "effect": "tightens",
+      "given": "The fixed ci.yml merged and pushed to main, with David's say-so on the push",
+      "when": "The CI run on main finishes",
+      "then": "Job e2e ends green. Its log shows `ng build` completing in src/Aries.Bookings.Web, `dotnet publish` into artifacts/e2e-app, /health answering on http://127.0.0.1:<port>, and every parity spec, axe test, journey and baseline passing. Recorded as the F10 QA row for acceptance line 1.",
+      "testable": true,
+      "untestable_reason": null
+    }
+  ],
+  "brief_fix": null,
+  "spec_fix": {
+    "file": "docs/contracts/e2e.md",
+    "quote": "`actions/setup-dotnet`, then `npm ci` and `npm run e2e` in `tests/Aries.Bookings.Web.UiCheck`",
+    "new_wording": "`actions/setup-dotnet` with `global-json-file: global.json`, `actions/setup-node` with `node-version-file: .nvmrc`, `npm ci` in `src/Aries.Bookings.Web` (the web build that `npm run e2e` runs first, C1), then `npm ci` and `npm run e2e` in `tests/Aries.Bookings.Web.UiCheck`"
+  },
+  "tags": [
+    "ci",
+    "e2e",
+    "deployment",
+    "web-build",
+    "tests",
+    "hand-2"
+  ],
+  "lesson": "When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install."
+}
diff --git a/docs/trace/F10/findings/2-evidence.md b/docs/trace/F10/findings/2-evidence.md
new file mode 100644
index 0000000..a00461e
--- /dev/null
+++ b/docs/trace/F10/findings/2-evidence.md
@@ -0,0 +1,32 @@
+# F10 finding 2 · evidence
+
+source: verdict · `docs/trace/F10/verdicts/1-reviewer.json` (FAIL, round 1, head 5085ca6); security
+`docs/trace/F10/verdicts/1-security.json` PASS (P2s only).
+
+## R1 (P1), verbatim
+
+- file: `tests/postman/aries-bookings.postman_collection.json:26`
+- what: "The sign-in now picks a role from a disabled X-Sign-In-As header. It adds variables adminToken,
+  memberToken, their ExpiresAt pairs and signInBlockedUntil, and request test scripts write them."
+- why: "e2e C3 lists the variables as baseUrl, role, token and tokenExpiresAt, all set only by the collection script,
+  and says a folder that needs the other role sets role in its own pre-request script. The context file in this diff
+  lists the gap as an open spec fix to offer, but no spec or contract change was made. The contract and the
+  collection disagree until David rules."
+
+## Background from the red step
+
+The api-tester's red receipt (prompt `docs/trace/F10/prompts/01-api-tester.md`, commit d3c1e41) said: "e2e C3 says
+'A folder that needs the other role sets `role` in its own pre-request script'. That cannot work, because folder
+scripts run after the collection script, and F3 had already moved away from it. The X-Sign-In-As pin is what the
+collection does now. e2e C3 may want a line about it; that is a spec change, outside my scope."
+
+It also traced the F3 QA 429s to two causes: a 429 stored an undefined token, so every later request signed in again;
+and role-pinned requests signed in fresh each time. After the change, measured against a real local API: F2 2,
+F3 2, F10 2 demo sign-ins, F2 45/45 and F3 87/87 assertions, no 429.
+
+## P2s in the same verdict (not failing)
+
+- R2 `.github/workflows/ci.yml:55`: the DAG acceptance line says the hashFiles file check "moves from the job-level
+  if into a step"; no step-level check was added (e2e C4 asks for none; brief 02 left it to the builder).
+- R3 `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs:145`: AssertStepsInOrder's message says
+  "in deployment C8's order" for the e2e job, whose steps e2e C4 owns.
diff --git a/docs/trace/F10/findings/2.json b/docs/trace/F10/findings/2.json
new file mode 100644
index 0000000..22f2f68
--- /dev/null
+++ b/docs/trace/F10/findings/2.json
@@ -0,0 +1,93 @@
+{
+  "schema_version": 1,
+  "id": "F10/2",
+  "node": "F10",
+  "k": 2,
+  "rules": [
+    "HAND-2"
+  ],
+  "status": "open",
+  "source": "reviewer",
+  "source_ref": "R1",
+  "what_failed": "Expected: the Postman collection's sign-in matches e2e C3. C3 has one `token` and `tokenExpiresAt`, set only by the collection script, which signs in as `{{role}}` when `token` is empty or near expiry, and a folder that needs the other role sets `role` in its own pre-request script. Found: the collection at HEAD keeps one cached token per role (`adminToken`, `memberToken`, their `ExpiresAt` pairs). It adds `signInBlockedUntil` and a Retry-After back-off, and it picks the role per request from a disabled `X-Sign-In-As` header. Demo sign-in requests write those variables in their tests. No change was made to C3, so the collection and the contract disagree (reviewer R1, P1, round 1).",
+  "root_cause": "The contract is wrong, not the collection. e2e C3 (docs/contracts/e2e.md:98-102) describes a sign-in that cannot give a correct, rate-safe folder run. (1) Script order. Postman runs the collection's pre-request script before any folder or request pre-request script. That is Postman's documented order; no file in this repo shows it. So a folder script that sets `role` (e2e.md:102) runs after the collection script has already chosen the token for that request. On later requests C3's single `token` is still valid, so C3's own rule (sign in only when empty or under a minute from expiry, e2e.md:99-100) never signs in again, and the whole folder runs as the old role. The only way to make the switch happen is to clear `token`, and then every switch signs in again. That is the cascade QA saw in F3: 46 answers of 429 on POST /api/demo-sessions, 65 of 87 assertions failed (docs/qa/F3.md:25). (2) Roles are mixed inside one folder. F3's requests are mostly Admin, with Member requests between them (collection :808, :1392, :1442 among Admin pins such as :550 and :1494). F2 also pins a Member request (:373) and an Admin request (:406) next to requests that inherit `{{role}}` (:274, :434, :460). One role per folder cannot express this, and a request's own pre-request script runs after the collection script too. The collection script therefore needs a per-request marker it can read before the request is sent. The disabled `X-Sign-In-As` header (:26-27, header at :549-552) is such a marker, and Postman never sends a disabled header. (3) Whether each addition is needed under api-contract C1.8's 10 a minute (docs/contracts/api-contract.md:105-106). The per-role cache (:38-42, written at :59-60, and by the demo requests' tests at :203-204 and :244-245) is needed: with one token every Admin/Member switch costs a sign-in. Never storing a refused sign-in (:58-63) is needed: it removes the cause of the cascade, a stored undefined token after a 429. The Retry-After retry and `signInBlockedUntil` (:43-44, :64-70) are not needed for a single clean folder run, which makes 2 sign-ins. They are a safeguard for when the limit is already spent, for example several folders or by-hand calls inside one minute: later requests stop signing in instead of each drawing another 429. Keeping them is reasonable, but they are a safeguard, not a requirement. The README already documents all of this (tests/postman/README.md:13-27). How it reached review: the red brief (docs/trace/F10/prompts/01-api-tester.md:44-48) asked for the sign-in count to be fixed and limited the change to tests and Postman. The api-tester reported that C3 needs a spec change (d3c1e41). The orchestrator carried it as an open spec fix in docs/context/20261119-024340-f10-review-1-fail-postman-contract.md but did not offer it to David before review. That was a process slip; the defect itself is the contract text. Not verified from the repo: the reviewer's point that `pm.request.auth` is falsy on a request that inherits the collection auth (:27). The api-tester's measured local run (F2 45/45 and F3 87/87 assertions, 2 sign-ins each) suggests it holds, and criterion F10-2.2 makes it testable.",
+  "root_cause_kind": "spec",
+  "root_cause_key": "e2e-c3-postman-single-token-folder-role-sign-in",
+  "layer": "docs",
+  "files": [
+    "docs/contracts/e2e.md:98",
+    "docs/contracts/e2e.md:102",
+    "tests/postman/aries-bookings.postman_collection.json:26",
+    "tests/postman/aries-bookings.postman_collection.json:27",
+    "tests/postman/aries-bookings.postman_collection.json:38",
+    "tests/postman/aries-bookings.postman_collection.json:58",
+    "tests/postman/aries-bookings.postman_collection.json:64",
+    "tests/postman/aries-bookings.postman_collection.json:70",
+    "tests/postman/aries-bookings.postman_collection.json:81",
+    "tests/postman/aries-bookings.postman_collection.json:808",
+    "tests/postman/aries-bookings.postman_collection.json:1392",
+    "tests/postman/README.md:19",
+    "docs/contracts/api-contract.md:105",
+    "docs/qa/F3.md:25"
+  ],
+  "proposed_fix": "Spec side, on David's yes: replace e2e C3's Variables and Sign-in bullets with the wording in spec_fix. That wording describes the collection as it is now: one sign-in path in the collection script, the role taken per request from a disabled X-Sign-In-As header or else from {{role}} for inherited auth, one cached token per role, a refused sign-in never stored, one retry after Retry-After and then signInBlockedUntil, and the demo-picker requests keeping their own sessions. Drop the sentence about a folder setting role. Then run scripts/extract-contracts.mjs. The collection and README need no behaviour change. API-side tester: add the checks in the acceptance criteria. Add a newman-based check, or a documented QA row, that counts POST /api/demo-sessions per folder run against a local app with the rate limiter on. Add a repository check that every key in the collection's top-level `variable` array is named in e2e C3. If the reviewer's doubt about inherited auth turns out true (F10-2.2 fails), the builder changes the role pick at collection :27 so that a request with no auth of its own counts as inheriting. Do not change the contract wording for that case.",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F10-2.1",
+      "rule_id": "HAND-2",
+      "effect": "tightens",
+      "given": "A fresh local app (Seed:Enabled=true, Demo:PickerEnabled=true, the 10-a-minute demo sign-in limiter of api-contract C1.8 on) with all collection token variables empty, and environment role=Member",
+      "when": "`npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:<port> --folder \"F3 users and resources\"` runs once",
+      "then": "All 87 assertions pass. The API receives at most 2 POST /api/demo-sessions, counted from the API's request log, and none is answered 429. Run F2 the same way: all 45 pass and at most 2 POST /api/demo-sessions.",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F10-2.2",
+      "rule_id": "HAND-2",
+      "effect": "tightens",
+      "given": "The same local app, the F2 skeleton folder, and environment role=Admin, then a second run with role=Member",
+      "when": "newman runs --folder \"F2 skeleton\" once per role",
+      "then": "In both runs `USER-2 · me with a token → 200`, which inherits the collection auth, passes its 'role is {{role}}' test with role Admin in the first run and Member in the second. In both runs `USER-2 · resources as Member with retired` is answered as Member and `USER-2 · resources as Admin with retired → 200, a page` as Admin, whatever role is set.",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F10-2.3",
+      "rule_id": "HAND-2",
+      "effect": "tightens",
+      "given": "The same local app after 10 POST /api/demo-sessions from the same client in the last minute, so the next answer is 429 with Retry-After, and all collection token variables empty",
+      "when": "newman runs --folder \"F3 users and resources\"",
+      "then": "No adminToken, memberToken or token variable ever holds a value that is not a string, such as undefined. After the first 429 the script makes at most one more POST /api/demo-sessions per role, after waiting Retry-After. If that is refused too, signInBlockedUntil is set and no later request in the run sends POST /api/demo-sessions before that time.",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F10-2.4",
+      "rule_id": "HAND-2",
+      "effect": "changes",
+      "given": "docs/contracts/e2e.md after the spec fix is extracted, and tests/postman/aries-bookings.postman_collection.json at HEAD",
+      "when": "A repository check reads the collection's top-level `variable` keys and every request's headers",
+      "then": "Every top-level variable key (token, tokenExpiresAt, adminToken, adminTokenExpiresAt, memberToken, memberTokenExpiresAt, signInBlockedUntil) is named in e2e C3. Every X-Sign-In-As header in the collection is disabled and has value Admin or Member. No folder carries a pre-request script that sets `role`. On HEAD the first part fails, because C3 names only baseUrl, role, token and tokenExpiresAt.",
+      "testable": true,
+      "untestable_reason": null
+    }
+  ],
+  "brief_fix": null,
+  "spec_fix": {
+    "file": "docs/contracts/e2e.md",
+    "quote": "- Variables: `baseUrl`, `role` (`Member` or `Admin`), and `token`, `tokenExpiresAt`, set only by the script.\n- **Sign-in, pre-request.** Collection auth is Bearer `{{token}}`. The collection's pre-request script: if `token` is\n  empty or `tokenExpiresAt` is under a minute away, `pm.sendRequest` `GET {{baseUrl}}/api/demo-accounts`, take the\n  entry whose `role` is `{{role}}`, `POST {{baseUrl}}/api/demo-sessions` `{ userId }`, and store `accessToken` and\n  `expiresAt`. A folder that needs the other role sets `role` in its own pre-request script.",
+    "new_wording": "- Variables: `baseUrl` and `role` (`Member` or `Admin`), set by hand. Set only by the scripts: `token` and `tokenExpiresAt` (the token for `{{role}}`), `adminToken`, `adminTokenExpiresAt`, `memberToken` and `memberTokenExpiresAt` (one cached token per role for the run), and `signInBlockedUntil`.\n- **Sign-in, pre-request.** Collection auth is Bearer `{{token}}`. The collection's pre-request script is the one sign-in path. Postman runs it before any folder or request script, so neither of those can choose the role for it. The script first picks the request's role. A request that must run as one role carries a **disabled** header `X-Sign-In-As: Admin` or `Member`. A disabled header is never sent; the script reads it and sets that role's token as the request's `Authorization` header. A request that inherits the collection auth runs as `{{role}}`. A `noauth` request with no such header signs in nothing. If the role's cached token is missing or expires in under a minute, the script calls `pm.sendRequest` `GET {{baseUrl}}/api/demo-accounts`, takes the entry with that `role`, and sends `POST {{baseUrl}}/api/demo-sessions` `{ userId }`. Only a 201 with a string `accessToken` is stored, as that role's `accessToken` and `expiresAt`; a refused sign-in is never stored. On a 429 the script waits `Retry-After` (at most 65 s) and tries once more. If that is refused too, it sets `signInBlockedUntil`, and later requests go without a token until then instead of each signing in again. A request that signs in through the demo picker itself stores its 201 session as that role's token in its tests. A folder run so signs in at most once per role and stays under api-contract C1.8's 10 a minute. No folder script sets `role`."
+  },
+  "tags": [
+    "tests",
+    "postman",
+    "e2e",
+    "rate-limit",
+    "user-2",
+    "hand-2",
+    "docs"
+  ],
+  "lesson": "When a fix changes how a tool works beyond what its contract says, offer the contract change to David before review, and check any script-order assumption against the tool's documented run order."
+}
diff --git a/docs/trace/F10/gates.log b/docs/trace/F10/gates.log
new file mode 100644
index 0000000..c9fa2b9
--- /dev/null
+++ b/docs/trace/F10/gates.log
@@ -0,0 +1,65 @@
+2026-11-19T02:03:17Z · red-scope · node .claude/hooks/lib/roles.mjs check api-tester (whole tree; --since had no baseline; tree clean at dispatch) · exit 0 · HEAD ef411f0
+2026-11-19T02:03:17Z · red-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD ef411f0
+2026-11-19T02:03:17Z · red-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class *CiWorkflowTests (16: 5 fail, 11 guards pass) · exit 2 · HEAD ef411f0
+2026-11-19T02:04:55Z · green-scope · node .claude/hooks/lib/roles.mjs check api-builder (whole tree) · exit 0 · HEAD 1a0168b
+2026-11-19T02:04:55Z · green-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class *CiWorkflowTests (16/16) · exit 0 · HEAD 1a0168b
+2026-11-19T02:05:27Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 7da68b6
+2026-11-19T02:05:38Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 7da68b6
+2026-11-19T02:05:41Z · g1 · npm run lint (node@24) · exit 1 · HEAD 7da68b6
+2026-11-19T02:06:13Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 7da68b6
+2026-11-19T02:06:25Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 7da68b6
+2026-11-19T02:06:35Z · g1 · npm run lint (node@24) · exit 0 · HEAD 7da68b6
+2026-11-19T02:06:42Z · g1 · npm run build (node@24) · exit 0 · HEAD 7da68b6
+2026-11-19T02:06:45Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 7da68b6
+2026-11-19T02:06:49Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 7da68b6
+2026-11-19T02:06:53Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 32 ) · exit 0 · HEAD 7da68b6
+2026-11-19T02:07:06Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 7da68b6
+2026-11-19T02:07:19Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 7da68b6
+2026-11-19T02:08:29Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 99 passed (54.0s) ) · exit 0 · HEAD 7da68b6
+2026-11-19T02:08:29Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 7da68b6
+2026-11-19T02:08:29Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 7da68b6
+2026-11-19T02:17:02Z · red-scope · node .claude/hooks/lib/roles.mjs check api-tester (whole tree) · exit 0 · HEAD 64f9583
+2026-11-19T02:17:02Z · red-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 64f9583
+2026-11-19T02:17:02Z · red-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class *CiWorkflowTests (18: the 2 F10/1 tests fail, 16 pass) · exit 2 · HEAD 64f9583
+2026-11-19T02:18:06Z · green-scope · node .claude/hooks/lib/roles.mjs check api-builder (whole tree) · exit 0 · HEAD 78ad372
+2026-11-19T02:18:06Z · green-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class *CiWorkflowTests (18/18) · exit 0 · HEAD 78ad372
+2026-11-19T02:18:13Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 1a4b22e
+2026-11-19T02:18:24Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 1a4b22e
+2026-11-19T02:18:31Z · g1 · npm run lint (node@24) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:18:36Z · g1 · npm run build (node@24) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:18:39Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:18:43Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:18:47Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 34 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:18:57Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:19:11Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:31:18Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) (  ) · exit 1 · HEAD 1a4b22e
+2026-11-19T02:31:38Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 1a4b22e
+2026-11-19T02:31:50Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 1a4b22e
+2026-11-19T02:31:55Z · g1 · npm run lint (node@24) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:32:00Z · g1 · npm run build (node@24) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:32:02Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:32:05Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:32:09Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 34 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:32:19Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:32:32Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:34:15Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 97 passed (1.5m) ) · exit 1 · HEAD 1a4b22e
+2026-11-19T02:37:31Z · env · dotnet build-server shutdown (David: "a", after two g4 page-load timeouts) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:39:32Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; after build-server shutdown) (  99 passed (54.8s) ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:39:32Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 1a4b22e
+2026-11-19T02:39:33Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 1a4b22e
+2026-11-19T02:43:23Z · review-1 · reviewer FAIL (R1 P1), security PASS · patch-id ace9617b95e3ebf262ec18dcda6016fc91f9f632 · HEAD 5085ca6
+2026-11-19T02:54:54Z · red-scope · node .claude/hooks/lib/roles.mjs check api-tester (whole tree) · exit 0 · HEAD 87cf077
+2026-11-19T02:54:54Z · red-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 87cf077
+2026-11-19T02:54:54Z · red-class · dotnet run --project tests/Aries.Bookings.Architecture.Tests (37/37; F10-2.4 guards pass: spec fixed first, bite shown on a mutated copy) · exit 0 · HEAD 87cf077
+2026-11-19T02:55:03Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 9d2133c
+2026-11-19T02:55:14Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 9d2133c
+2026-11-19T02:55:19Z · g1 · npm run lint (node@24) · exit 0 · HEAD 9d2133c
+2026-11-19T02:55:25Z · g1 · npm run build (node@24) · exit 0 · HEAD 9d2133c
+2026-11-19T02:55:28Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 41 ) · exit 0 · HEAD 9d2133c
+2026-11-19T02:55:32Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 84 ) · exit 0 · HEAD 9d2133c
+2026-11-19T02:55:37Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 9d2133c
+2026-11-19T02:55:46Z · g2 · npm test -- --reporters=json (node@24) ( Tests  159 passed (159) ) · exit 0 · HEAD 9d2133c
+2026-11-19T02:56:01Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 227 ) · exit 0 · HEAD 9d2133c
+2026-11-19T02:57:10Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; by hand until the /feature g4 harness change) ( 99 passed (53.8s) ) · exit 0 · HEAD 9d2133c
+2026-11-19T02:57:10Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 9d2133c
+2026-11-19T02:57:11Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 9d2133c
diff --git a/docs/trace/F10/prompts/01-api-tester.md b/docs/trace/F10/prompts/01-api-tester.md
new file mode 100644
index 0000000..7e7c144
--- /dev/null
+++ b/docs/trace/F10/prompts/01-api-tester.md
@@ -0,0 +1,58 @@
+# 01 · api-tester · F10 · red-api · round 1
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD fbed49e)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Red for F10. Read `docs/contracts/deployment.md` (C7, C8, C13, C20, C21), `docs/contracts/e2e.md` (C3, C4) and
+`docs/contracts/testing.md`. Today CI on main fails before any job runs: GitHub rejects the e2e job's job-level
+`if: ... hashFiles(...)` ("a workflow file issue"). The e2e job also passes no `E2E_DATABASE` to
+`tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs` (line 5, 61), which then falls back to `docker run`, and the
+Playwright container has no Docker.
+
+- Write failing tests that pin `.github/workflows/ci.yml` to deployment C7 and C8 and e2e C4: triggers only `push`
+  to `main` and `workflow_dispatch`; the three jobs; no expression in any job-level `if` uses `hashFiles`; the
+  e2e job runs only on pushes to `main`, in the Playwright container with the `postgres:17` service, and gives
+  `npm run e2e` an `E2E_DATABASE` that points at that service without a `Database=`. Put them where testing says
+  repository checks belong (the Architecture tests, untraited or `Arch`-traited as testing says, since F10 has no
+  rule of its own). Report which fail on HEAD.
+- Add the node's Postman folder `F10 skeleton live` for the live environment (`tests/postman/live.postman_environment.json`):
+  `/health` → 200 `{"status":"ok"}`; the demo picker signs in as Admin and as Member; each lists the 9 seeded
+  resources. Names start with the rule or proof they check (`HAND-2 · `, `C20 · `). No password or key.
+- QA of F3 saw the F2 and F3 folders get 429s on `POST /api/demo-sessions` (10 a minute, api-contract C1.8) when run
+  against a fresh app: 44 to 46 demo sign-ins per F3 run, although e2e C3 says the pre-request script signs in only
+  when `token` is empty or near expiry. Find why the collection signs in so often (per-request `role` switches, a
+  cleared `token`, a script that ignores the cache) and fix it so a folder run stays under the limit, keeping every
+  assertion. Report the demo sign-in count per folder before and after.
+
+`dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0.
+Run the new tests with `dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class <class>` and
+report each one's HEAD result. Change only tests and Postman; nothing staged or committed.
+
+## Lessons from earlier features
+
+- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/prompts/02-api-builder.md b/docs/trace/F10/prompts/02-api-builder.md
new file mode 100644
index 0000000..f84e0d9
--- /dev/null
+++ b/docs/trace/F10/prompts/02-api-builder.md
@@ -0,0 +1,49 @@
+# 02 · api-builder · F10 · green-api · round 1
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD d3c1e41)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Green for F10. Make the five failing tests in `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs` pass by
+changing `.github/workflows/ci.yml` only, per `docs/contracts/deployment.md` (C7, C8) and `docs/contracts/e2e.md` (C4):
+
+- `No_job_level_expression_uses_hashFiles`: GitHub rejects `hashFiles` in a job-level `if`, so no job runs on main.
+  Remove it from `jobs.e2e.if`. A step-level file check is your call; `tests/Aries.Bookings.Web.UiCheck/package.json`
+  is on main now.
+- `E2e_job_runs_only_on_pushes_to_main`: the e2e job runs on pushes to `main` only, not on `workflow_dispatch`.
+- `E2e_database_points_at_the_postgres_service_as_its_user`, `E2e_database_names_no_database`,
+  `E2e_database_carries_no_password`: give the `npm run e2e` step an `E2E_DATABASE` connection string that reaches
+  the job's `postgres` service as its `POSTGRES_USER`, with no `Database=` and no password (the service trusts its
+  private network). Read `tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs` to see how it is used.
+
+Keep the 11 passing guards passing. Run
+`dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class "*CiWorkflowTests"` (16/16) and the
+whole Architecture project. Nothing else changes; nothing staged or committed.
+
+## Lessons from earlier features
+
+- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/prompts/03-investigator.md b/docs/trace/F10/prompts/03-investigator.md
new file mode 100644
index 0000000..cfe7951
--- /dev/null
+++ b/docs/trace/F10/prompts/03-investigator.md
@@ -0,0 +1,49 @@
+# 03 · investigator · F10 · fail-1 · round 1
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD 7ebe2e1)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Find the root cause of F10 finding 1 and write it as finding `docs/trace/F10/findings/1.json`.
+
+- Evidence: `docs/trace/F10/findings/1-evidence.md` (source: orchestrator, read while gating green at 7da68b6).
+- Prompts so far: `docs/trace/F10/prompts/` (01 red, 02 green).
+- Files: `.github/workflows/ci.yml` (job `e2e`), `tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs`,
+  `tests/Aries.Bookings.Web.UiCheck/package.json`, `src/Aries.Bookings.Web/package.json`,
+  `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs`, `docs/contracts/e2e.md` (C4),
+  `docs/contracts/deployment.md` (C7, C8).
+- Earlier findings in this node: none. Earlier root_cause_keys in the repo that may relate: F3/2
+  `e2e-docker-origin-not-secure-context`, F3/3 `g4-uicheck-run-undefined-empty-e2e-shots-shoots-all`, F2/4
+  `precommit-hook-has-no-all-mode-ci-scan-noop`.
+- Confirm or refute that the e2e job on GitHub would fail, and check the rest of the e2e job's path the same way:
+  what else e2e.mjs needs inside the Playwright container that the job does not provide (the .NET SDK version,
+  `dotnet publish`, creating the database as `aries`, the port the app binds, the browser origin). Name each
+  distinct cause and give testable Given/When/Then criteria for each, saying which side (layer) fixes it.
+
+## Lessons from earlier features
+
+- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/prompts/04-api-tester.md b/docs/trace/F10/prompts/04-api-tester.md
new file mode 100644
index 0000000..d76239c
--- /dev/null
+++ b/docs/trace/F10/prompts/04-api-tester.md
@@ -0,0 +1,55 @@
+# 04 · api-tester · F10 · red-api · round 1 (finding F10/1)
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD f4a5707)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Red for finding `docs/trace/F10/findings/1.json`. Read it, and `docs/contracts/e2e.md` C4 (changed in f4a5707 on
+David's yes: the e2e job sets up Node from `.nvmrc` and runs `npm ci` in `src/Aries.Bookings.Web` before the UiCheck
+install, because `npm run e2e` builds the web app first, e2e C1).
+
+Write criteria F10-1.1 and F10-1.2 as failing tests in
+`tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs` (untraited, like the class's other tests):
+
+- F10-1.1: in `jobs.e2e`'s ordered steps, a step running `npm ci` with `working-directory: src/Aries.Bookings.Web`
+  comes after checkout and before the step running `npm run e2e` in `tests/Aries.Bookings.Web.UiCheck`. Its failure
+  message names the missing web-folder install.
+- F10-1.2: an `actions/setup-node` step with `node-version-file: .nvmrc` comes before that web-folder `npm ci` and
+  before `npm run e2e`.
+
+Update `E2e_job_sets_up_dotnet_then_runs_npm_ci_and_npm_run_e2e_in_UiCheck` if its exact step list now contradicts
+C4, without weakening what it checks. F10-1.3 (the real CI run on main) is not a unit test; leave it to QA.
+
+Run `dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class "*CiWorkflowTests"` and report
+each new test's result on HEAD: both must fail, and every other test in the class must still pass.
+`dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0.
+Change only that test file; nothing staged or committed.
+
+## Lessons from earlier features
+
+- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
+- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/prompts/05-api-builder.md b/docs/trace/F10/prompts/05-api-builder.md
new file mode 100644
index 0000000..a71ef4e
--- /dev/null
+++ b/docs/trace/F10/prompts/05-api-builder.md
@@ -0,0 +1,46 @@
+# 05 · api-builder · F10 · green-api · round 1 (finding F10/1)
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD 5d68a87)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Green for finding `docs/trace/F10/findings/1.json` (read its `proposed_fix`). Change only `.github/workflows/ci.yml`,
+per `docs/contracts/e2e.md` C4 as changed in f4a5707: in job `e2e`, after `actions/setup-dotnet` and before the UiCheck
+`npm ci`, add an `actions/setup-node` step with `node-version-file: .nvmrc`, then `npm ci` with
+`working-directory: src/Aries.Bookings.Web`. npm caching on both lockfiles is your call. Leave the job-level `if`,
+the container, the service, `E2E_DATABASE` and the upload step as they are; do not set `E2E_SKIP_BUILD`.
+
+Failing tests to turn: `E2e_job_installs_the_web_folder_packages_after_checkout_and_before_npm_run_e2e` and
+`E2e_job_sets_up_node_from_nvmrc_before_the_web_folder_install_and_npm_run_e2e` in
+`tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs`. Run
+`dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --filter-class "*CiWorkflowTests"` (18/18) and the
+whole Architecture project. Nothing else changes; nothing staged or committed.
+
+## Lessons from earlier features
+
+- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
+- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/prompts/06-reviewer.md b/docs/trace/F10/prompts/06-reviewer.md
new file mode 100644
index 0000000..141a5e7
--- /dev/null
+++ b/docs/trace/F10/prompts/06-reviewer.md
@@ -0,0 +1,40 @@
+# 06 · reviewer · F10 · review · round 1
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD 46ba706)
+head_sha: 46ba706f34a4f90ce570161b9e8d1768223255cf
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Review round 1 of F10 from the packet `docs/trace/F10/packet-1.md` (diff, commits with trailers, gates.log, rule
+rows, lessons) against `docs/contracts/` (deployment C7, C8; e2e C1, C3, C4; testing). Finding F10/1 is in
+`docs/trace/F10/findings/1.json`. The release, the live checks and the README are later steps of this node and are
+not in this diff. Write your verdict to `docs/trace/F10/verdicts/1-reviewer.json` with `head_sha` as above.
+
+## Lessons from earlier features
+
+- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
+- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/prompts/07-security.md b/docs/trace/F10/prompts/07-security.md
new file mode 100644
index 0000000..be95e09
--- /dev/null
+++ b/docs/trace/F10/prompts/07-security.md
@@ -0,0 +1,36 @@
+# 07 · security · F10 · review · round 1
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD 46ba706)
+head_sha: 46ba706f34a4f90ce570161b9e8d1768223255cf
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Security review round 1 of F10 from the packet `docs/trace/F10/packet-1.md` (diff, commits, gates.log, rule rows)
+against `docs/contracts/` (deployment C7, C8, C14, C14a; e2e C3, C4). In scope: the CI workflow (triggers,
+permissions, secrets, the trusted Postgres service, third-party actions) and the Postman collection's sign-in script
+and live folder (tokens, keys or passwords in files or logs, the bundle check). Write your verdict to
+`docs/trace/F10/verdicts/1-security.json` with `head_sha` as above.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/prompts/08-investigator.md b/docs/trace/F10/prompts/08-investigator.md
new file mode 100644
index 0000000..48bdd92
--- /dev/null
+++ b/docs/trace/F10/prompts/08-investigator.md
@@ -0,0 +1,48 @@
+# 08 · investigator · F10 · fail-1 · round 1
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD 37ad61e)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Find the root cause of F10 finding 2 and write it as finding `docs/trace/F10/findings/2.json`.
+
+- Evidence: `docs/trace/F10/findings/2-evidence.md` (the reviewer's R1, P1, round 1, and the api-tester's red receipt
+  on the same point). Verdicts: `docs/trace/F10/verdicts/1-reviewer.json`, `docs/trace/F10/verdicts/1-security.json`.
+- Prompts so far: `docs/trace/F10/prompts/` (01 red, 02 green, 03 investigator, 04-05 finding 1).
+- Files: `tests/postman/aries-bookings.postman_collection.json` (the collection pre-request script and the requests
+  carrying a disabled `X-Sign-In-As` header), `tests/postman/README.md`, `docs/contracts/e2e.md` C3.
+- Earlier findings in this node: F10/1 `e2e-ci-job-skips-web-build-prerequisites` (spec, e2e C4).
+- Decide which is wrong, the collection or e2e C3. Check the api-tester's claim that a folder-level pre-request
+  script setting `role` cannot work because Postman runs folder scripts after the collection script, and whether the
+  per-role token cache, the 429 back-off and the disabled-header pin are each needed to keep a folder run under the
+  10-a-minute demo sign-in limit (api-contract C1.8) and the F3 role-pinned requests correct. Give testable
+  Given/When/Then criteria, and a spec fix with an exact quote and new wording if the contract is the one to change.
+
+## Lessons from earlier features
+
+- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
+- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/prompts/09-api-tester.md b/docs/trace/F10/prompts/09-api-tester.md
new file mode 100644
index 0000000..3da9cd6
--- /dev/null
+++ b/docs/trace/F10/prompts/09-api-tester.md
@@ -0,0 +1,56 @@
+# 09 · api-tester · F10 · red-api · round 2 (finding F10/2)
+
+Node: F10 · Skeleton live
+Worktree: .claude/worktrees/F10 (HEAD 8e55e39)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| HAND-2 | MUST | Live app link | With demo credentials in the README. |
+
+F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
+skeleton released to Render and Neon).
+
+## Acceptance
+
+- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
+  from the job-level if into a step).
+- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
+  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
+- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
+- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
+  the 9 seeded resources.
+- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
+  onrender.com URL is recorded for the README.
+
+## Task
+
+Finding `docs/trace/F10/findings/2.json`. On David's yes, e2e C3 (`docs/contracts/e2e.md`) was changed in 8e55e39 to
+describe the collection's sign-in as it is; the collection needs no behaviour change.
+
+1. Write criterion F10-2.4 as a repository check in `tests/Aries.Bookings.Architecture.Tests/` (a new class, untraited
+   like `CiWorkflowTests`): read `tests/postman/aries-bookings.postman_collection.json` and `docs/contracts/e2e.md`.
+   Every key in the collection's top-level `variable` array is named in e2e C3; every `X-Sign-In-As` header anywhere in
+   the collection is disabled and has the value `Admin` or `Member`; no folder's pre-request script sets `role`. It
+   should pass on HEAD, since the contract change landed first. Prove each of its checks bites: point it, temporarily,
+   at a copy of the collection with an extra variable, an enabled `X-Sign-In-As`, and a folder script that sets
+   `role`, and report that each fails; then delete the copy.
+2. Reviewer P2 R3 (`docs/trace/F10/verdicts/1-reviewer.json`): `AssertStepsInOrder` in `CiWorkflowTests.cs` says "in
+   deployment C8's order" for every job, but e2e C4 owns the e2e job's steps. Make the message name the right contract
+   item per job. Change no assertion.
+
+Criteria F10-2.1 to F10-2.3 are newman runs against a local app; the orchestrator records them at QA. Do not write
+them as tests here.
+
+Run `dotnet run --project tests/Aries.Bookings.Architecture.Tests` and report each new test's result.
+`dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0.
+Change only Architecture test files; nothing staged or committed.
+
+## Lessons from earlier features
+
+- F10/2: When a fix changes how a tool works beyond what its contract says, offer the contract change to David before review, and check any script-order assumption against the tool's documented run order.
+- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
+- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F10/verdicts/1-reviewer.json b/docs/trace/F10/verdicts/1-reviewer.json
new file mode 100644
index 0000000..12c1aac
--- /dev/null
+++ b/docs/trace/F10/verdicts/1-reviewer.json
@@ -0,0 +1,53 @@
+{
+  "schema_version": 1,
+  "agent": "reviewer",
+  "node": "F10",
+  "round": 1,
+  "head_sha": "5085ca671b9c65a2aaae293527033074b50005fd",
+  "verdict": "FAIL",
+  "rules_checked": [
+    "HAND-2"
+  ],
+  "rules_missing": [],
+  "findings": [
+    {
+      "id": "R1",
+      "rule_id": "HAND-2",
+      "severity": "P1",
+      "file": "tests/postman/aries-bookings.postman_collection.json",
+      "line": 26,
+      "what": "The sign-in now picks a role from a disabled X-Sign-In-As header. It adds variables adminToken, memberToken, their ExpiresAt pairs and signInBlockedUntil, and request test scripts write them.",
+      "why": "e2e C3 lists the variables as baseUrl, role, token and tokenExpiresAt, all set only by the collection script, and says a folder that needs the other role sets role in its own pre-request script. The context file in this diff lists the gap as an open spec fix to offer, but no spec or contract change was made. The contract and the collection disagree until David rules."
+    },
+    {
+      "id": "R2",
+      "rule_id": "HAND-2",
+      "severity": "P2",
+      "file": ".github/workflows/ci.yml",
+      "line": 55,
+      "what": "The hashFiles check is gone from the job-level if, and no step-level file check was added. The DAG acceptance line says the check moves from the job-level if into a step.",
+      "why": "Acceptance line 1 of F10 (docs/plans/build.dag.yaml) says the file check moves into a step. e2e C4 asks for no file check, and green brief 02 left a step-level check to the builder, so the acceptance wording and the code should be reconciled."
+    },
+    {
+      "id": "R3",
+      "rule_id": "HAND-2",
+      "severity": "P2",
+      "file": "tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs",
+      "line": 145,
+      "what": "AssertStepsInOrder's failure message says 'in deployment C8's order' for every job, including e2e.",
+      "why": "deployment C8 hands the e2e job's steps to e2e C4, so a failing e2e step check names the wrong contract item (code-quality: messages that mislead)."
+    }
+  ],
+  "notes": [
+    "head_sha: the prompt gave 46ba706f34a4f90ce570161b9e8d1768223255cf, the HEAD the packet was built from. The stop hook reports HEAD as 5085ca671b9c65a2aaae293527033074b50005fd, which the git log names 'plan(F10): review 1 packet and prompts'. This verdict uses the hook's HEAD so it can be recorded. The review read the code and tests in the worktree, whose ci.yml, CiWorkflowTests.cs, WorkflowYaml.cs and Postman collection match the packet's diff at 46ba706. I could not check from here that 5085ca6 adds only the packet and prompts.",
+    "HAND-2 is listed in tests/rule-coverage.exempt.txt ('proved by the handover, not a test') and is F9's rule; F10 only touches it. The Postman 'HAND-2 · ' requests are success paths against live, which fits a handover rule, so HAND-2 is not put in rules_missing.",
+    "Acceptance lines 2-5 (release to live, C20 #9, /health on live with Neon idle, the demo picker on live, UptimeRobot and the README URL) are later steps of this node and are not in this diff. F10-1.3 (a green e2e job on main) is left to QA, as the finding says.",
+    "Finding F10/1: criteria F10-1.1 and F10-1.2 are tests at CiWorkflowTests.cs:295-333. Their assertions match the criteria. ci.yml:76-87 adds setup-node from .nvmrc and npm ci in src/Aries.Bookings.Web, after setup-dotnet and before the UiCheck install, as e2e C4 now says. Lesson F10/1 was applied: every folder e2e.mjs runs npm or dotnet in has its toolchain and its install, and dotnet publish restores on its own. Lesson F0/1 (time.md) does not apply to this diff.",
+    "TDD order from the trailers: red d3c1e41 comes before green 7da68b6, and red 5d68a87 (Finding: F10/1) before green 1a4b22e (Finding: F10/1). The red and green commits carry Node, Step and Rule. No refactor commit.",
+    "Not verified: whether any red-step test was weakened between its red commit and HEAD. This reviewer has no git access, and the packet holds only main...HEAD. At HEAD, E2e_job_sets_up_dotnet_then_runs_npm_ci_and_npm_run_e2e_in_UiCheck still checks checkout, setup-dotnet with global.json, npm ci in UiCheck and npm run e2e in UiCheck, so nothing in it reads as loosened.",
+    "No NotImplementedException in src/ at HEAD. No new package or project reference: WorkflowYaml.cs is a hand-written YAML subset reader, which keeps to architecture C12. No migrations changed.",
+    "Not verified: the Postman sign-in counts the README states (F2 2, F3 2, F10 2, whole collection 4). gates.log has no newman run, and the collection script assumes pm.request.auth is falsy on a request that inherits auth, which the repo cannot show.",
+    "e2e C4's ordering between the web-folder npm ci and the UiCheck npm ci is not pinned by a test (F10-1.1 checks only that it comes before npm run e2e). That order has no effect on the result, so it is not raised as a finding.",
+    "The packet repeats the '## Rules' heading (packet-1.md lines 3-4). This is harness polish, not part of the diff."
+  ]
+}
diff --git a/docs/trace/F10/verdicts/1-security.json b/docs/trace/F10/verdicts/1-security.json
new file mode 100644
index 0000000..c9fbb4e
--- /dev/null
+++ b/docs/trace/F10/verdicts/1-security.json
@@ -0,0 +1,45 @@
+{
+  "schema_version": 1,
+  "agent": "security",
+  "node": "F10",
+  "round": 1,
+  "head_sha": "5085ca671b9c65a2aaae293527033074b50005fd",
+  "verdict": "PASS",
+  "rules_checked": [
+    "API2:2023",
+    "API8:2023"
+  ],
+  "rules_missing": [],
+  "findings": [
+    {
+      "id": "S1",
+      "rule_id": "API8:2023",
+      "severity": "P2",
+      "file": ".github/workflows/ci.yml",
+      "line": 12,
+      "what": "The workflow has no `permissions:` block, so the GITHUB_TOKEN gets the repo's default scope. Checkout also keeps that token in the e2e job's git config, where npm and dotnet scripts run.",
+      "why": "Hardening. Deployment C7 and C14 say CI has no secrets and C7 names no token scope. Every job only reads source and uploads an artifact, so a read-only contents scope and non-persisted checkout credentials would fit. Nothing exploitable is shown, since the trigger is main pushes only."
+    },
+    {
+      "id": "S2",
+      "rule_id": "API8:2023",
+      "severity": "P2",
+      "file": ".github/workflows/ci.yml",
+      "line": 93,
+      "what": "The first-party actions (checkout, setup-dotnet, setup-node, upload-artifact) are pinned to the mutable major tags v4, not commit SHAs. The new setup-node step at line 76 adds another.",
+      "why": "Hardening for CI supply chain. All are GitHub-owned actions and C8 specifies them by name, so this is low risk. The e2e job runs them with the Playwright image's root user."
+    }
+  ],
+  "notes": [
+    "head_sha: the dispatch prompt named 46ba706, but HEAD is now 5085ca6 (plan(F10): review 1 packet and prompts), so this verdict carries 5085ca6 as the stop hook requires. I read every file from the worktree at that HEAD. The one commit after 46ba706 adds the review packet and prompts under docs/trace, and I saw no change to ci.yml or the Postman files from it.",
+    "Scope: the F10 diff is .github/workflows/ci.yml, the Postman collection's sign-in script and F10 live folder, tests/postman/live.postman_environment.json, the Architecture test CiWorkflowTests.cs and docs. There is no change under src/.",
+    "CI triggers (deployment C7): `push` to `main` and `workflow_dispatch` only. There is no pull_request, pull_request_target or workflow_run trigger, so untrusted fork code never runs with CI's token. Checked at ci.yml:3-6.",
+    "CI secrets: ci.yml has no `secrets.` expression and no committed key. Only `actions/*` are used. The e2e job's `if` now also requires event_name == 'push', so a manual dispatch on main no longer runs it. C14 and C14a are met. Grep for sk-, ghp_, github_pat_ and PEM headers over .github and tests/postman found nothing.",
+    "Trusted Postgres service: POSTGRES_HOST_AUTH_METHOD=trust has no `ports:` mapping and is reachable only on the job container's private network by the label `postgres`. E2E_DATABASE (`Host=postgres;Username=aries`) carries no password. scripts/e2e.mjs generates the signing key and the seed password at random per run and gives them only to the child processes. It binds the app to 127.0.0.1 on Linux.",
+    "Postman sign-in script (collection pre-request, lines 18-76): it signs in only through GET /api/demo-accounts then POST /api/demo-sessions with a `userId`. It never sends or stores a password. A token is stored only on a 201, and the collection variables for tokens and expiry are committed empty. No console call prints a token or header: they print role names, status codes and the sendRequest error. The wait on 429 is bounded to 65 s. The disabled X-Sign-In-As header is never sent, and its value only picks the `adminToken` or `memberToken` cache key.",
+    "Postman live folder and bundle check (C20 #10): the folder is read-only. The bundle check fetches index.html's scripts and module preloads plus `chunk-*.js` imports, capped at 100. It searches for `sk-` followed by 20 or more key characters, and a hit is reported by file name only, with no file text. Requests go to baseUrl plus a relative path, so no outbound URL comes from response data beyond the same origin. The check covers only the OpenAI key pattern, which is what C20 #10 asks for. live.postman_environment.json holds only baseUrl (HTTPS onrender.com) and role.",
+    "Always checks: no raw SQL in the diff. No web XSS sinks and no change under src/Aries.Bookings.Web. No CORS change. No new package or project reference. The grep for local paths and other-project names in docs/ outside specs found nothing.",
+    "Observation, not a finding, because the step predates F10 and is not in the diff: the e2e job uploads test-results and playwright-report on failure, and playwright.config.ts sets trace to retain-on-failure. A trace can hold the demo session token and the per-run seed password. They belong to a throwaway database and app that die with the job, so the exposure is nil after the run.",
+    "API1:2023 Out: no route or list changed. API3:2023 Out: no request or response shape added. API4:2023 Out: no server change. The script only respects the existing 429 and Retry-After. API5:2023 Out: no admin capability added. API6:2023 Out: no booking, quota or confirmation flow touched. The Postman folder is read-only. API7:2023 Out: no outbound HTTP call in the app. The Postman calls go to the configured baseUrl. API9:2023 Out: no routes added. API10:2023 Out: no assistant adapter or tool handler touched. LLM01, LLM02, LLM05, LLM06 and LLM07 Out: F10 is not the assistant node, and the assistant is unchanged."
+  ]
+}
diff --git a/tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs b/tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs
new file mode 100644
index 0000000..14125bf
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs
@@ -0,0 +1,390 @@
+using System.Text.RegularExpressions;
+using Aries.Bookings.Architecture.Tests.Support;
+
+namespace Aries.Bookings.Architecture.Tests;
+
+/// <summary>
+/// Repository checks on <c>.github/workflows/ci.yml</c> against deployment C7 and C8 and e2e C4 (testing C1 puts
+/// repository checks in Architecture.Tests). Untraited: they prove no rule of requirements.md (testing C2), and they
+/// are not architecture C14's A1..A12 either. They read source text only, like rule coverage (testing C8).
+/// </summary>
+public sealed partial class CiWorkflowTests
+{
+    private const string WorkflowPath = ".github/workflows/ci.yml";
+    private const string UiCheck = "tests/Aries.Bookings.Web.UiCheck";
+    private const string WebFolder = "src/Aries.Bookings.Web";
+    private const string PlaywrightImage = "mcr.microsoft.com/playwright:v1.65.1-noble";
+
+    [GeneratedRegex(@"hashFiles\s*\(", RegexOptions.IgnoreCase)]
+    private static partial Regex HashFilesCall();
+
+    [GeneratedRegex(@"\$\{\{[^}]*\bsecrets\b", RegexOptions.IgnoreCase)]
+    private static partial Regex SecretsExpression();
+
+    [GeneratedRegex(@"\s+")]
+    private static partial Regex Whitespace();
+
+    private static YamlMapping Workflow() => WorkflowYaml.Load(Path.Combine(Solution.Root, WorkflowPath));
+
+    private static YamlMapping Mapping(YamlNode? node, string what) =>
+        Assert.IsType<YamlMapping>(node ?? throw new Xunit.Sdk.XunitException($"{WorkflowPath}: {what} is missing."));
+
+    private static string Text(YamlNode? node) => node is YamlScalar scalar ? scalar.Value.Trim() : string.Empty;
+
+    private static YamlMapping Jobs() => Mapping(Workflow()["jobs"], "jobs");
+
+    private static YamlMapping Job(string name) => Mapping(Jobs()[name], $"jobs.{name}");
+
+    private static IReadOnlyList<YamlMapping> Steps(string job) =>
+        [.. Assert.IsType<YamlSequence>(Job(job)["steps"]).Items.Select(step => Assert.IsType<YamlMapping>(step))];
+
+    private static IEnumerable<string> Scalars(YamlNode? node) => node switch
+    {
+        YamlScalar scalar => [scalar.Value],
+        YamlSequence sequence => sequence.Items.SelectMany(Scalars),
+        YamlMapping mapping => mapping.Entries.SelectMany(entry => Scalars(entry.Value)),
+        _ => [],
+    };
+
+    private static string Normalised(string expression)
+    {
+        var text = expression.Trim();
+        if (text.StartsWith("${{", StringComparison.Ordinal) && text.EndsWith("}}", StringComparison.Ordinal))
+        {
+            text = text[3..^2];
+        }
+
+        return Whitespace().Replace(text, " ").Trim();
+    }
+
+    /// <summary>The env a step sees: the workflow's, then the job's, then the step's own (later wins).</summary>
+    private static Dictionary<string, string> EnvironmentOf(YamlMapping job, YamlMapping step)
+    {
+        var environment = new Dictionary<string, string>(StringComparer.Ordinal);
+        foreach (var level in new[] { Workflow()["env"], job["env"], step["env"] })
+        {
+            if (level is YamlMapping mapping)
+            {
+                foreach (var entry in mapping.Entries)
+                {
+                    environment[entry.Key] = Text(entry.Value);
+                }
+            }
+        }
+
+        return environment;
+    }
+
+    /// <summary>An Npgsql connection string as key/value pairs, keys case-insensitive.</summary>
+    private static Dictionary<string, string> ConnectionParts(string connection) =>
+        connection.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
+            .Select(part => part.Split('=', 2))
+            .ToDictionary(pair => pair[0].Trim(), pair => pair.Length > 1 ? pair[1].Trim() : string.Empty, StringComparer.OrdinalIgnoreCase);
+
+    private static string WorkingDirectory(YamlMapping job, YamlMapping step)
+    {
+        var own = Text(step["working-directory"]);
+        if (own.Length > 0)
+        {
+            return own;
+        }
+
+        return job["defaults"] is YamlMapping defaults && defaults["run"] is YamlMapping run ? Text(run["working-directory"]) : string.Empty;
+    }
+
+    private static (YamlMapping Job, YamlMapping Step) E2eRunStep()
+    {
+        var job = Job("e2e");
+        var steps = Steps("e2e").Where(step => Text(step["run"]) == "npm run e2e" && WorkingDirectory(job, step) == UiCheck).ToList();
+        Assert.True(steps.Count == 1, $"jobs.e2e has {steps.Count} steps running `npm run e2e` in {UiCheck}; e2e C4 wants exactly one.");
+        return (job, steps[0]);
+    }
+
+    private static Dictionary<string, string> E2eDatabase()
+    {
+        var (job, step) = E2eRunStep();
+        var environment = EnvironmentOf(job, step);
+        Assert.True(
+            environment.TryGetValue("E2E_DATABASE", out var connection) && connection.Length > 0,
+            "The `npm run e2e` step gets no E2E_DATABASE, so scripts/e2e.mjs falls back to `docker run`, and the Playwright container has no Docker (e2e C4).");
+        return ConnectionParts(connection);
+    }
+
+    /// <summary>The first step at or after <paramref name="from"/> that matches; one step may run several commands.</summary>
+    private static int IndexOfStep(IReadOnlyList<YamlMapping> steps, Func<YamlMapping, bool> match, int from)
+    {
+        for (var index = Math.Max(from, 0); index < steps.Count; index++)
+        {
+            if (match(steps[index]))
+            {
+                return index;
+            }
+        }
+
+        return -1;
+    }
+
+    // contract: the item that owns the job's steps, named in the failure message. Deployment C8 owns api and web;
+    // C8 hands the e2e job's steps to e2e C4.
+    private static void AssertStepsInOrder(string job, string contract, IReadOnlyList<(string What, Func<YamlMapping, bool> Match)> expected)
+    {
+        var steps = Steps(job);
+        var at = -1;
+        var missing = new List<string>();
+        foreach (var (what, match) in expected)
+        {
+            var found = IndexOfStep(steps, match, at);
+            if (found < 0)
+            {
+                missing.Add(what);
+            }
+            else
+            {
+                at = found;
+            }
+        }
+
+        Assert.True(missing.Count == 0, $"jobs.{job} lacks, in {contract}'s order: {string.Join(" · ", missing)}");
+    }
+
+    private static Func<YamlMapping, bool> Uses(string action) =>
+        step => Text(step["uses"]).StartsWith(action + "@", StringComparison.Ordinal);
+
+    private static Func<YamlMapping, bool> Runs(string command) =>
+        step => Text(step["run"]).Split('\n').Select(line => Whitespace().Replace(line, " ").Trim()).Contains(command);
+
+    private static Func<YamlMapping, bool> With(string action, string key, string value) =>
+        step => Uses(action)(step) && step["with"] is YamlMapping with && Text(with[key]) == value;
+
+    [Fact]
+    public void Ci_runs_only_on_pushes_to_main_and_by_hand()
+    {
+        var on = Mapping(Workflow()["on"], "on");
+
+        Assert.Equal(["push", "workflow_dispatch"], on.Keys.Order(StringComparer.Ordinal));
+        var push = Mapping(on["push"], "on.push");
+        Assert.Equal(["branches"], push.Keys);
+        var branches = Assert.IsType<YamlSequence>(push["branches"]).Items.Select(Text).ToList();
+        // Deployment C7: main only; its fallback, if C20 #9 fails, adds live and nothing else.
+        Assert.True(
+            branches.SequenceEqual(["main"]) || branches.SequenceEqual(["main", "live"]),
+            $"on.push.branches is [{string.Join(", ", branches)}]; deployment C7 allows [main], or [main, live] as the C20 #9 fallback.");
+    }
+
+    [Fact]
+    public void Ci_cancels_a_superseded_run_of_the_same_ref()
+    {
+        var concurrency = Mapping(Workflow()["concurrency"], "concurrency");
+
+        Assert.Equal("ci-${{ github.ref }}", Text(concurrency["group"]));
+        Assert.Equal("true", Text(concurrency["cancel-in-progress"]));
+    }
+
+    [Fact]
+    public void Ci_has_exactly_the_api_web_and_e2e_jobs()
+    {
+        Assert.Equal(["api", "e2e", "web"], Jobs().Keys.Order(StringComparer.Ordinal));
+    }
+
+    [Fact]
+    public void Every_job_runs_on_ubuntu_latest()
+    {
+        var others = Jobs().Entries
+            .Where(job => Text(Mapping(job.Value, $"jobs.{job.Key}")["runs-on"]) != "ubuntu-latest")
+            .Select(job => job.Key)
+            .ToList();
+
+        Assert.True(others.Count == 0, $"Jobs not on ubuntu-latest (deployment C7, testing C12): {string.Join(", ", others)}");
+    }
+
+    [Fact]
+    public void Ci_uses_no_secrets()
+    {
+        var text = File.ReadAllText(Path.Combine(Solution.Root, WorkflowPath));
+
+        Assert.False(SecretsExpression().IsMatch(text), $"{WorkflowPath} reads a secret; deployment C7 and C14 say CI has none.");
+    }
+
+    [Fact]
+    public void No_job_level_expression_uses_hashFiles()
+    {
+        // GitHub rejects hashFiles outside steps ("a workflow file issue"), so no job of the run starts at all.
+        var offenders = Jobs().Entries
+            .SelectMany(job => Mapping(job.Value, $"jobs.{job.Key}").Entries
+                .Where(entry => entry.Key != "steps")
+                .Where(entry => Scalars(entry.Value).Any(value => HashFilesCall().IsMatch(value)))
+                .Select(entry => $"jobs.{job.Key}.{entry.Key}"))
+            .ToList();
+
+        Assert.True(offenders.Count == 0, $"hashFiles is only allowed inside steps; found at job level in: {string.Join(", ", offenders)}");
+    }
+
+    [Fact]
+    public void E2e_job_runs_only_on_pushes_to_main()
+    {
+        var condition = Normalised(Text(Job("e2e")["if"]));
+
+        Assert.DoesNotContain("||", condition, StringComparison.Ordinal);
+        var terms = condition.Split("&&", StringSplitOptions.TrimEntries).Select(term => term.Replace(" == ", "==", StringComparison.Ordinal)).ToList();
+        Assert.True(
+            terms.Contains("github.event_name=='push'") && terms.Contains("github.ref=='refs/heads/main'"),
+            $"jobs.e2e.if is `{condition}`; e2e C4 wants it on pushes to main only: github.event_name == 'push' && github.ref == 'refs/heads/main' (not a workflow_dispatch run, not another branch).");
+    }
+
+    [Fact]
+    public void E2e_job_runs_in_the_pinned_Playwright_container()
+    {
+        var container = Job("e2e")["container"];
+        var image = container is YamlMapping mapping ? Text(mapping["image"]) : Text(container);
+
+        Assert.Equal(PlaywrightImage, image);
+    }
+
+    [Fact]
+    public void E2e_job_has_one_postgres_17_service()
+    {
+        var services = Mapping(Job("e2e")["services"], "jobs.e2e.services");
+
+        var service = Assert.Single(services.Entries);
+        Assert.Equal("postgres:17", Text(Mapping(service.Value, $"jobs.e2e.services.{service.Key}")["image"]));
+    }
+
+    [Fact]
+    public void E2e_database_points_at_the_postgres_service_as_its_user()
+    {
+        var parts = E2eDatabase();
+        var service = Assert.Single(Mapping(Job("e2e")["services"], "jobs.e2e.services").Entries);
+        var serviceEnv = Mapping(service.Value, $"jobs.e2e.services.{service.Key}")["env"] as YamlMapping;
+
+        // In a container job a service is reached by its label on the job's network, on its own port.
+        Assert.Equal(service.Key, parts.GetValueOrDefault("Host"));
+        Assert.Equal(Text(serviceEnv?["POSTGRES_USER"]), parts.GetValueOrDefault("Username"));
+        Assert.True(!parts.TryGetValue("Port", out var port) || port == "5432", $"E2E_DATABASE port is {port}; the service listens on 5432.");
+    }
+
+    [Fact]
+    public void E2e_database_names_no_database()
+    {
+        var parts = E2eDatabase();
+
+        // scripts/e2e.mjs appends Database=e2e_<timestamp> itself, a fresh database for each run (e2e C1).
+        Assert.False(parts.ContainsKey("Database"), "E2E_DATABASE carries Database=; scripts/e2e.mjs adds its own.");
+    }
+
+    [Fact]
+    public void E2e_database_carries_no_password()
+    {
+        var parts = E2eDatabase();
+
+        // The throwaway service trusts its private network, so nothing secret is stored (deployment C7, C14).
+        Assert.False(parts.ContainsKey("Password"), "E2E_DATABASE carries a password; CI has no secrets and the service uses trust auth.");
+    }
+
+    [Fact]
+    public void E2e_job_sets_up_dotnet_then_runs_npm_ci_and_npm_run_e2e_in_UiCheck()
+    {
+        var job = Job("e2e");
+
+        AssertStepsInOrder("e2e", "e2e C4",
+        [
+            ("checkout", Uses("actions/checkout")),
+            ("setup-dotnet with global-json-file: global.json", With("actions/setup-dotnet", "global-json-file", "global.json")),
+            ($"npm ci in {UiCheck}", step => Runs("npm ci")(step) && WorkingDirectory(job, step) == UiCheck),
+            ($"npm run e2e in {UiCheck}", step => Runs("npm run e2e")(step) && WorkingDirectory(job, step) == UiCheck),
+        ]);
+    }
+
+    [Fact]
+    public void E2e_job_installs_the_web_folder_packages_after_checkout_and_before_npm_run_e2e()
+    {
+        var job = Job("e2e");
+        var steps = Steps("e2e");
+        var checkout = IndexOfStep(steps, Uses("actions/checkout"), 0);
+        var e2eRun = IndexOfStep(steps, step => Runs("npm run e2e")(step) && WorkingDirectory(job, step) == UiCheck, 0);
+        Assert.True(checkout >= 0, "jobs.e2e has no actions/checkout step.");
+        Assert.True(e2eRun >= 0, $"jobs.e2e has no step running `npm run e2e` in {UiCheck}.");
+
+        var webInstall = IndexOfStep(steps, step => Runs("npm ci")(step) && WorkingDirectory(job, step) == WebFolder, checkout + 1);
+
+        // scripts/e2e.mjs runs `npm run build` (ng build) in the web folder first (e2e C1), so its packages must be in.
+        Assert.True(
+            webInstall >= 0 && webInstall < e2eRun,
+            $"jobs.e2e is missing the web-folder install: no `npm ci` with working-directory {WebFolder} after checkout and before `npm run e2e` in {UiCheck}. That run builds the web app first (e2e C1, C4), so `ng` is not found.");
+    }
+
+    [Fact]
+    public void E2e_job_sets_up_node_from_nvmrc_before_the_web_folder_install_and_npm_run_e2e()
+    {
+        var job = Job("e2e");
+        var steps = Steps("e2e");
+        var checkout = IndexOfStep(steps, Uses("actions/checkout"), 0);
+        var e2eRun = IndexOfStep(steps, step => Runs("npm run e2e")(step) && WorkingDirectory(job, step) == UiCheck, 0);
+        var webInstall = IndexOfStep(steps, step => Runs("npm ci")(step) && WorkingDirectory(job, step) == WebFolder, 0);
+        var setupNode = IndexOfStep(steps, With("actions/setup-node", "node-version-file", ".nvmrc"), 0);
+        Assert.True(checkout >= 0, "jobs.e2e has no actions/checkout step.");
+        Assert.True(e2eRun >= 0, $"jobs.e2e has no step running `npm run e2e` in {UiCheck}.");
+
+        Assert.True(
+            setupNode >= 0,
+            "jobs.e2e has no actions/setup-node step with node-version-file: .nvmrc, so the web build runs on the container's Node, not .nvmrc's (e2e C4).");
+        Assert.True(setupNode > checkout, "jobs.e2e sets up Node before checkout, so .nvmrc is not there to read.");
+        Assert.True(setupNode < e2eRun, $"jobs.e2e sets up Node from .nvmrc after `npm run e2e` in {UiCheck}; e2e C4 wants it before.");
+        Assert.True(
+            webInstall < 0 || setupNode < webInstall,
+            $"jobs.e2e sets up Node from .nvmrc after `npm ci` in {WebFolder}; e2e C4 wants it before.");
+    }
+
+    [Fact]
+    public void E2e_job_uploads_the_test_results_and_html_report_on_failure()
+    {
+        var upload = Steps("e2e").Where(Uses("actions/upload-artifact")).ToList();
+
+        var step = Assert.Single(upload);
+        Assert.Equal("failure()", Normalised(Text(step["if"])));
+        var paths = Text(Mapping(step["with"], "upload-artifact with")["path"]).Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
+        Assert.Contains($"{UiCheck}/test-results", paths);
+        Assert.Contains($"{UiCheck}/playwright-report", paths);
+    }
+
+    [Fact]
+    public void Api_job_runs_the_C8_steps_in_order()
+    {
+        var testStep = (Func<YamlMapping, bool>)(step =>
+        {
+            var run = Text(step["run"]);
+            return run.Contains("-c Release", StringComparison.Ordinal) && run.Contains("--no-build", StringComparison.Ordinal)
+                && new[] { "Domain", "Services", "Architecture", "Api" }.All(project => run.Contains(project, StringComparison.Ordinal))
+                && run.Contains(".Tests", StringComparison.Ordinal);
+        });
+
+        AssertStepsInOrder("api", "deployment C8",
+        [
+            ("checkout", Uses("actions/checkout")),
+            ("the secrets scan `sh .githooks/pre-commit --all`", Runs("sh .githooks/pre-commit --all")),
+            ("setup-dotnet with global-json-file: global.json", With("actions/setup-dotnet", "global-json-file", "global.json")),
+            ("dotnet restore", Runs("dotnet restore")),
+            ("dotnet build -c Release --no-restore -warnaserror", Runs("dotnet build -c Release --no-restore -warnaserror")),
+            ("dotnet tool restore", Runs("dotnet tool restore")),
+            ("dotnet ef migrations has-pending-model-changes", Runs("dotnet ef migrations has-pending-model-changes --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api")),
+            ("the four test projects, -c Release --no-build", testStep),
+        ]);
+    }
+
+    [Fact]
+    public void Web_job_runs_the_C8_steps_in_the_web_folder()
+    {
+        var job = Job("web");
+        Func<YamlMapping, bool> InWeb(string command) => step => Runs(command)(step) && WorkingDirectory(job, step) == WebFolder;
+
+        AssertStepsInOrder("web", "deployment C8",
+        [
+            ("checkout", Uses("actions/checkout")),
+            ("setup-node with node-version-file: .nvmrc and cache: npm", step =>
+                With("actions/setup-node", "node-version-file", ".nvmrc")(step) && With("actions/setup-node", "cache", "npm")(step)),
+            ("npm ci", InWeb("npm ci")),
+            ("npm run lint", InWeb("npm run lint")),
+            ("npm test -- --watch=false", InWeb("npm test -- --watch=false")),
+            ("npm run build", InWeb("npm run build")),
+        ]);
+    }
+}
diff --git a/tests/Aries.Bookings.Architecture.Tests/PostmanCollectionTests.cs b/tests/Aries.Bookings.Architecture.Tests/PostmanCollectionTests.cs
new file mode 100644
index 0000000..6e94ec5
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/PostmanCollectionTests.cs
@@ -0,0 +1,156 @@
+using System.Text.Json;
+using System.Text.RegularExpressions;
+using Aries.Bookings.Architecture.Tests.Support;
+
+namespace Aries.Bookings.Architecture.Tests;
+
+/// <summary>
+/// Repository checks on <c>tests/postman/aries-bookings.postman_collection.json</c> against e2e C3's sign-in (testing C1
+/// puts repository checks in Architecture.Tests). Untraited, like <see cref="CiWorkflowTests"/>: they prove no rule of
+/// requirements.md (testing C2), and they are not architecture C14's A1..A12. They read source text only.
+/// </summary>
+public sealed partial class PostmanCollectionTests
+{
+    private const string CollectionPath = "tests/postman/aries-bookings.postman_collection.json";
+    private const string ContractPath = "docs/contracts/e2e.md";
+    private const string SignInHeader = "X-Sign-In-As";
+
+    [GeneratedRegex(@"\.set\s*\(\s*['""`]role['""`]")]
+    private static partial Regex SetsRole();
+
+    private static JsonElement Collection()
+    {
+        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(Solution.Root, CollectionPath)));
+        return document.RootElement.Clone();
+    }
+
+    private static string ContractC3()
+    {
+        var text = File.ReadAllText(Path.Combine(Solution.Root, ContractPath)).ReplaceLineEndings("\n");
+        var start = text.IndexOf("### C3.", StringComparison.Ordinal);
+        Assert.True(start >= 0, $"{ContractPath} has no `### C3.` section.");
+        var end = text.IndexOf("\n### ", start + 1, StringComparison.Ordinal);
+        return end < 0 ? text[start..] : text[start..end];
+    }
+
+    private static IEnumerable<(string Path, JsonElement Item)> Items(JsonElement container, string path)
+    {
+        if (!container.TryGetProperty("item", out var items) || items.ValueKind != JsonValueKind.Array)
+        {
+            yield break;
+        }
+
+        foreach (var item in items.EnumerateArray())
+        {
+            var name = item.TryGetProperty("name", out var value) ? value.GetString() ?? string.Empty : string.Empty;
+            var itemPath = path.Length == 0 ? name : $"{path} / {name}";
+            yield return (itemPath, item);
+            foreach (var child in Items(item, itemPath))
+            {
+                yield return child;
+            }
+        }
+    }
+
+    private static bool IsFolder(JsonElement item) =>
+        item.TryGetProperty("item", out var items) && items.ValueKind == JsonValueKind.Array;
+
+    private static IEnumerable<JsonElement> Headers(JsonElement item)
+    {
+        if (!item.TryGetProperty("request", out var request) || request.ValueKind != JsonValueKind.Object
+            || !request.TryGetProperty("header", out var headers) || headers.ValueKind != JsonValueKind.Array)
+        {
+            return [];
+        }
+
+        return [.. headers.EnumerateArray()];
+    }
+
+    private static string Str(JsonElement element, string property) =>
+        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
+            ? value.GetString() ?? string.Empty
+            : string.Empty;
+
+    private static string PreRequestScript(JsonElement item)
+    {
+        if (!item.TryGetProperty("event", out var events) || events.ValueKind != JsonValueKind.Array)
+        {
+            return string.Empty;
+        }
+
+        var lines = new List<string>();
+        foreach (var listener in events.EnumerateArray())
+        {
+            if (Str(listener, "listen") != "prerequest" || !listener.TryGetProperty("script", out var script)
+                || !script.TryGetProperty("exec", out var exec))
+            {
+                continue;
+            }
+
+            if (exec.ValueKind == JsonValueKind.String)
+            {
+                lines.Add(exec.GetString() ?? string.Empty);
+            }
+            else if (exec.ValueKind == JsonValueKind.Array)
+            {
+                lines.AddRange(exec.EnumerateArray().Select(line => line.GetString() ?? string.Empty));
+            }
+        }
+
+        return string.Join("\n", lines);
+    }
+
+    [Fact]
+    public void Every_collection_variable_is_named_in_e2e_C3()
+    {
+        var collection = Collection();
+        var c3 = ContractC3();
+        Assert.True(collection.TryGetProperty("variable", out var variables) && variables.ValueKind == JsonValueKind.Array,
+            $"{CollectionPath} has no top-level `variable` array.");
+
+        var keys = variables.EnumerateArray().Select(variable => Str(variable, "key")).ToList();
+        var unnamed = keys.Where(key => !c3.Contains($"`{key}`", StringComparison.Ordinal)).ToList();
+
+        Assert.True(unnamed.Count == 0,
+            $"{CollectionPath} has variables that e2e C3 ({ContractPath}) does not name in backticks: {string.Join(", ", unnamed)}. Name each in C3's Variables bullet, or drop it from the collection.");
+    }
+
+    [Fact]
+    public void Every_X_Sign_In_As_header_is_disabled_and_names_Admin_or_Member()
+    {
+        var wrong = new List<string>();
+        foreach (var (path, item) in Items(Collection(), string.Empty))
+        {
+            foreach (var header in Headers(item))
+            {
+                var key = Str(header, "key");
+                if (!key.Equals(SignInHeader, StringComparison.OrdinalIgnoreCase))
+                {
+                    continue;
+                }
+
+                var disabled = header.TryGetProperty("disabled", out var flag) && flag.ValueKind == JsonValueKind.True;
+                var value = Str(header, "value");
+                if (key != SignInHeader || !disabled || value is not ("Admin" or "Member"))
+                {
+                    wrong.Add($"`{path}`: key `{key}`, disabled {disabled.ToString().ToLowerInvariant()}, value `{value}`");
+                }
+            }
+        }
+
+        Assert.True(wrong.Count == 0,
+            $"e2e C3 wants every `{SignInHeader}` header disabled (never sent; the collection script reads it) with the value Admin or Member, spelled `{SignInHeader}` as the script matches it. Wrong in {CollectionPath}: {string.Join(" · ", wrong)}");
+    }
+
+    [Fact]
+    public void No_folder_pre_request_script_sets_role()
+    {
+        var setters = Items(Collection(), string.Empty)
+            .Where(entry => IsFolder(entry.Item) && SetsRole().IsMatch(PreRequestScript(entry.Item)))
+            .Select(entry => entry.Path)
+            .ToList();
+
+        Assert.True(setters.Count == 0,
+            $"e2e C3: no folder script sets `role`, because Postman runs the collection's pre-request script first and it has already picked the token. Folders in {CollectionPath} that set it: {string.Join(", ", setters)}. Pin a request with a disabled `{SignInHeader}` header instead.");
+    }
+}
diff --git a/tests/Aries.Bookings.Architecture.Tests/Support/WorkflowYaml.cs b/tests/Aries.Bookings.Architecture.Tests/Support/WorkflowYaml.cs
new file mode 100644
index 0000000..2799df0
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/Support/WorkflowYaml.cs
@@ -0,0 +1,389 @@
+namespace Aries.Bookings.Architecture.Tests.Support;
+
+/// <summary>A YAML node of the small subset GitHub workflow files here use.</summary>
+public abstract record YamlNode;
+
+public sealed record YamlScalar(string Value) : YamlNode;
+
+public sealed record YamlSequence(IReadOnlyList<YamlNode> Items) : YamlNode;
+
+public sealed record YamlMapping(IReadOnlyList<KeyValuePair<string, YamlNode>> Entries) : YamlNode
+{
+    public IEnumerable<string> Keys => Entries.Select(entry => entry.Key);
+
+    public YamlNode? this[string key] => Entries.FirstOrDefault(entry => entry.Key == key).Value;
+}
+
+/// <summary>
+/// Reads the YAML subset of <c>.github/workflows/*.yml</c> (no YAML package is referenced, architecture C12):
+/// block mappings and sequences, <c>- key: value</c> items, flow sequences <c>[a, b]</c> and flow mappings
+/// <c>{ k: v }</c> without nesting, plain and quoted scalars, block scalars <c>|</c> and <c>&gt;</c>, and comments.
+/// Anything else (anchors, tags, tabs, multi-document files) throws, so a check never reads a file it misunderstood.
+/// </summary>
+public static class WorkflowYaml
+{
+    public static YamlMapping Load(string path)
+    {
+        var reader = new Reader(File.ReadAllLines(path));
+        var root = reader.ParseDocument();
+        return root as YamlMapping ?? throw new FormatException($"{path}: the document is not a mapping.");
+    }
+
+    private sealed class Reader(string[] lines)
+    {
+        private int position;
+
+        public YamlNode ParseDocument()
+        {
+            if (!TryPeek(out var first))
+            {
+                throw new FormatException("The workflow file is empty.");
+            }
+
+            var node = ParseNode(first.Indent);
+            if (TryPeek(out var rest))
+            {
+                throw new FormatException($"Line {rest.Number}: unexpected content at indent {rest.Indent}.");
+            }
+
+            return node;
+        }
+
+        private YamlNode ParseNode(int indent)
+        {
+            TryPeek(out var line);
+            return IsSequenceItem(line.Text) ? ParseSequence(indent) : ParseMapping(indent);
+        }
+
+        private YamlMapping ParseMapping(int indent)
+        {
+            var entries = new List<KeyValuePair<string, YamlNode>>();
+            while (TryPeek(out var line) && line.Indent == indent && !IsSequenceItem(line.Text))
+            {
+                position = line.Index + 1;
+                var (key, value) = SplitKey(line);
+                if (entries.Any(entry => entry.Key == key))
+                {
+                    throw new FormatException($"Line {line.Number}: duplicate key '{key}'.");
+                }
+
+                entries.Add(new(key, ParseValue(value, indent, line.Number)));
+            }
+
+            if (TryPeek(out var after) && after.Indent > indent)
+            {
+                throw new FormatException($"Line {after.Number}: unexpected indent {after.Indent} inside a mapping at {indent}.");
+            }
+
+            return new YamlMapping(entries);
+        }
+
+        private YamlSequence ParseSequence(int indent)
+        {
+            var items = new List<YamlNode>();
+            while (TryPeek(out var line) && line.Indent == indent && IsSequenceItem(line.Text))
+            {
+                var rest = line.Text.Length > 1 ? line.Text[2..].TrimStart() : string.Empty;
+                if (rest.Length == 0)
+                {
+                    position = line.Index + 1;
+                    items.Add(TryPeek(out var child) && child.Indent > indent ? ParseNode(child.Indent) : new YamlScalar(string.Empty));
+                }
+                else if (LooksLikeMappingEntry(rest))
+                {
+                    // "- key: value" opens a mapping whose keys sit where "key" starts.
+                    var itemIndent = indent + (line.Text.Length - rest.Length);
+                    lines[line.Index] = new string(' ', itemIndent) + rest + TrailingComment(line);
+                    items.Add(ParseMapping(itemIndent));
+                }
+                else
+                {
+                    position = line.Index + 1;
+                    items.Add(ParseInlineValue(rest, line.Number));
+                }
+            }
+
+            return new YamlSequence(items);
+        }
+
+        private YamlNode ParseValue(string value, int indent, int number)
+        {
+            if (value.Length == 0)
+            {
+                if (TryPeek(out var child) && (child.Indent > indent || (child.Indent == indent && IsSequenceItem(child.Text))))
+                {
+                    return ParseNode(child.Indent);
+                }
+
+                return new YamlScalar(string.Empty);
+            }
+
+            if (value is "|" or "|-" or "|+" or ">" or ">-" or ">+")
+            {
+                return ReadBlockScalar(value, indent);
+            }
+
+            return ParseInlineValue(value, number);
+        }
+
+        private static YamlNode ParseInlineValue(string value, int number)
+        {
+            if (value.StartsWith('&') || value.StartsWith('*') || value.StartsWith('!'))
+            {
+                throw new FormatException($"Line {number}: anchors, aliases and tags are not read here.");
+            }
+
+            if (value.StartsWith('['))
+            {
+                var inner = Inner(value, '[', ']', number);
+                return new YamlSequence([.. SplitFlow(inner).Select(item => (YamlNode)new YamlScalar(Unquote(item, number)))]);
+            }
+
+            if (value.StartsWith('{'))
+            {
+                var inner = Inner(value, '{', '}', number);
+                var entries = new List<KeyValuePair<string, YamlNode>>();
+                foreach (var item in SplitFlow(inner))
+                {
+                    var colon = item.IndexOf(':', StringComparison.Ordinal);
+                    if (colon <= 0)
+                    {
+                        throw new FormatException($"Line {number}: '{item}' is not a key: value pair.");
+                    }
+
+                    entries.Add(new(item[..colon].Trim(), new YamlScalar(Unquote(item[(colon + 1)..].Trim(), number))));
+                }
+
+                return new YamlMapping(entries);
+            }
+
+            return new YamlScalar(Unquote(value, number));
+        }
+
+        private YamlScalar ReadBlockScalar(string indicator, int parentIndent)
+        {
+            var content = new List<string>();
+            var blockIndent = -1;
+            while (position < lines.Length)
+            {
+                var raw = lines[position];
+                if (raw.Trim().Length == 0)
+                {
+                    content.Add(string.Empty);
+                    position++;
+                    continue;
+                }
+
+                var lineIndent = raw.Length - raw.TrimStart(' ').Length;
+                if (lineIndent <= parentIndent)
+                {
+                    break;
+                }
+
+                if (blockIndent < 0)
+                {
+                    blockIndent = lineIndent;
+                }
+
+                content.Add(raw.Length >= blockIndent ? raw[Math.Min(blockIndent, lineIndent)..] : raw.Trim());
+                position++;
+            }
+
+            while (content.Count > 0 && content[^1].Length == 0)
+            {
+                content.RemoveAt(content.Count - 1);
+            }
+
+            var text = indicator.StartsWith('>')
+                ? string.Join(' ', content.Select(line => line.Trim()).Where(line => line.Length > 0))
+                : string.Join('\n', content);
+            return new YamlScalar(indicator.EndsWith('-') ? text : text + "\n");
+        }
+
+        private bool TryPeek(out Line line)
+        {
+            for (var index = position; index < lines.Length; index++)
+            {
+                var raw = lines[index];
+                if (raw.TrimStart(' ').StartsWith('\t'))
+                {
+                    throw new FormatException($"Line {index + 1}: tabs are not allowed for indentation.");
+                }
+
+                var text = StripComment(raw).TrimEnd();
+                var trimmed = text.TrimStart(' ');
+                if (trimmed.Length == 0)
+                {
+                    continue;
+                }
+
+                if (trimmed is "---" or "...")
+                {
+                    if (index == 0)
+                    {
+                        continue;
+                    }
+
+                    throw new FormatException($"Line {index + 1}: multi-document files are not read here.");
+                }
+
+                position = index;
+                line = new Line(index, text.Length - trimmed.Length, trimmed, raw);
+                return true;
+            }
+
+            position = lines.Length;
+            line = default;
+            return false;
+        }
+
+        private static (string Key, string Value) SplitKey(Line line)
+        {
+            var text = line.Text;
+            var separator = KeySeparator(text);
+            if (separator < 0)
+            {
+                throw new FormatException($"Line {line.Number}: expected 'key: value', found '{text}'.");
+            }
+
+            var key = Unquote(text[..separator].Trim(), line.Number);
+            var value = text[(separator + 1)..].Trim();
+            return (key, value);
+        }
+
+        private static bool LooksLikeMappingEntry(string text) => KeySeparator(text) > 0;
+
+        /// <summary>The colon that ends a plain or quoted key: followed by a space or the end of the line.</summary>
+        private static int KeySeparator(string text)
+        {
+            if (text.StartsWith('"') || text.StartsWith('\''))
+            {
+                var close = text.IndexOf(text[0], 1);
+                return close > 0 && close + 1 < text.Length && text[close + 1] == ':' ? close + 1 : -1;
+            }
+
+            if (text.StartsWith('[') || text.StartsWith('{'))
+            {
+                return -1;
+            }
+
+            for (var index = 0; index < text.Length; index++)
+            {
+                if (text[index] == ':' && (index + 1 == text.Length || text[index + 1] == ' '))
+                {
+                    return index;
+                }
+            }
+
+            return -1;
+        }
+
+        private static bool IsSequenceItem(string text) => text == "-" || text.StartsWith("- ", StringComparison.Ordinal);
+
+        private static string StripComment(string raw)
+        {
+            var quote = '\0';
+            for (var index = 0; index < raw.Length; index++)
+            {
+                var character = raw[index];
+                if (quote != '\0')
+                {
+                    if (character == quote)
+                    {
+                        quote = '\0';
+                    }
+                }
+                else if (character is '\'' or '"' && (index == 0 || raw[index - 1] is ' ' or ':' or '[' or '{' or ',' or '-'))
+                {
+                    quote = character;
+                }
+                else if (character == '#' && (index == 0 || raw[index - 1] == ' '))
+                {
+                    return raw[..index];
+                }
+            }
+
+            return raw;
+        }
+
+        private string TrailingComment(Line line) => line.Raw[StripComment(line.Raw).Length..];
+
+        private static string Inner(string value, char open, char close, int number)
+        {
+            if (!value.EndsWith(close))
+            {
+                throw new FormatException($"Line {number}: a flow collection must open and close on one line.");
+            }
+
+            var inner = value[1..^1];
+            if (inner.Contains(open, StringComparison.Ordinal))
+            {
+                throw new FormatException($"Line {number}: nested flow collections are not read here.");
+            }
+
+            return inner;
+        }
+
+        private static IEnumerable<string> SplitFlow(string inner)
+        {
+            var parts = new List<string>();
+            var quote = '\0';
+            var braces = 0;
+            var start = 0;
+            for (var index = 0; index < inner.Length; index++)
+            {
+                var character = inner[index];
+                if (quote != '\0')
+                {
+                    quote = character == quote ? '\0' : quote;
+                }
+                else if (character is '\'' or '"')
+                {
+                    quote = character;
+                }
+                else if (character == '{')
+                {
+                    braces++;
+                }
+                else if (character == '}')
+                {
+                    braces--;
+                }
+                else if (character == ',' && braces == 0)
+                {
+                    parts.Add(inner[start..index].Trim());
+                    start = index + 1;
+                }
+            }
+
+            parts.Add(inner[start..].Trim());
+            return parts.Where(part => part.Length > 0);
+        }
+
+        private static string Unquote(string value, int number)
+        {
+            if (value.Length >= 2 && value[0] == '\'' && value[^1] == '\'')
+            {
+                return value[1..^1].Replace("''", "'", StringComparison.Ordinal);
+            }
+
+            if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
+            {
+                var inner = value[1..^1];
+                if (inner.Contains('\\', StringComparison.Ordinal))
+                {
+                    throw new FormatException($"Line {number}: escapes in double-quoted scalars are not read here.");
+                }
+
+                return inner;
+            }
+
+            return value;
+        }
+
+        private readonly record struct Line(int Index, int Indent, string Text, string Raw)
+        {
+            public int Number => Index + 1;
+        }
+    }
+}
diff --git a/tests/postman/README.md b/tests/postman/README.md
index 89c3602..9e1a48d 100644
--- a/tests/postman/README.md
+++ b/tests/postman/README.md
@@ -10,10 +10,21 @@ By-hand exploration of the API and the QA smoke check (e2e C3).
 3. Set `role` in the environment to `Member` or `Admin`.
 4. Open a folder (one per node, `F2 skeleton` first) and run it.
 
-You never type a password. Before each request the collection signs in through the demo picker
-(`GET /api/demo-accounts`, then `POST /api/demo-sessions`) as `{{role}}` and keeps the token until a minute before
-it expires. Requests that need one particular role sign in as that role themselves. No password or key is stored in
-these files.
+You never type a password. One pre-request script, on the collection, does every sign-in through the demo picker
+(`GET /api/demo-accounts`, then `POST /api/demo-sessions`). It keeps one token per role and signs in again only
+when that role's token is missing or expires within a minute, because the API allows 10 sign-ins a minute per client
+(429 after that):
+
+- A request that inherits the collection's auth runs as `{{role}}`.
+- A request that must run as one role whatever `{{role}}` is carries a **disabled** header `X-Sign-In-As: Admin`
+  (or `Member`). Postman never sends a disabled header; the script reads it and adds that role's token.
+- Anonymous requests (auth "No Auth", no `X-Sign-In-As`) sign in nothing.
+- The demo sign-in requests themselves keep the session they make, so the next request as that role reuses it.
+
+A refused sign-in is never stored as a token. On a 429 the script waits for `Retry-After` and tries once more; if that
+is refused too, the later requests go without a token until `Retry-After` has passed, instead of each signing in
+again. Demo sign-ins per run: `F2 skeleton` 2, `F3 users and resources` 2, `F10 skeleton live` 2, the whole
+collection 4. No password or key is stored in these files.
 
 ## From the command line (QA)
 
@@ -26,8 +37,14 @@ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json
 The app must run with the demo seed on (`Seed:Enabled=true`) and the picker on (`Demo:PickerEnabled=true`). QA
 never runs the collection against `live`; that environment is for exploring by hand.
 
-`F3 users and resources` runs in order (later requests use the user and room the first ones create) and signs in as
-Admin or Member itself, once each. It writes: each run adds a user and a room named with the run's timestamp, then
-deactivates and retires them, so it can run again against the same database. Its last two requests try the demo
-Admin's own change to Member and own deactivation (F3/9); both must be 422 and change nothing. Against an API built
-before F3/9's fix they would demote and deactivate the demo Admin, so run the folder only against a build that has it.
+`F3 users and resources` runs in order (later requests use the user and room the first ones create) and runs as
+Admin or Member through `X-Sign-In-As`, one sign-in each. It writes: each run adds a user and a room named with the
+run's timestamp, then deactivates and retires them, so it can run again against the same database. Its last two
+requests try the demo Admin's own change to Member and own deactivation (F3/9); both must be 422 and change nothing.
+Against an API built before F3/9's fix they would demote and deactivate the demo Admin, so run the folder only against
+a build that has it.
+
+`F10 skeleton live` is for the `live` environment, by hand: `/health` answers `{"status":"ok"}` without the database
+(UptimeRobot pings it every 5 minutes, so Neon stays idle), the live link serves the web app with no OpenAI key in its
+scripts, and the demo picker signs in as Priya Shah (Admin) and as Sam Okafor (Member), each landing signed in and
+listing the 9 seeded resources. It changes nothing. The first request after Render has slept can take about a minute.
diff --git a/tests/postman/aries-bookings.postman_collection.json b/tests/postman/aries-bookings.postman_collection.json
index 822384f..0a04f4d 100644
--- a/tests/postman/aries-bookings.postman_collection.json
+++ b/tests/postman/aries-bookings.postman_collection.json
@@ -15,28 +15,64 @@
       "script": {
         "type": "text/javascript",
         "exec": [
-          "// e2e C3: sign in through the demo picker as {{role}} when there is no token or it expires within a minute.",
-          "const baseUrl = pm.variables.get('baseUrl');",
-          "const role = pm.variables.get('role') || 'Member';",
-          "const token = pm.collectionVariables.get('token');",
-          "const expiresAt = pm.collectionVariables.get('tokenExpiresAt');",
-          "const expiring = !expiresAt || new Date(expiresAt).getTime() - Date.now() < 60 * 1000;",
-          "if (!token || expiring) {",
-          "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-          "    if (error) { console.error(error); return; }",
-          "    const account = accounts.json().find((candidate) => candidate.role === role);",
-          "    if (!account) { console.error('No demo account with role ' + role); return; }",
-          "    pm.sendRequest({",
-          "      url: baseUrl + '/api/demo-sessions',",
-          "      method: 'POST',",
-          "      header: { 'Content-Type': 'application/json' },",
-          "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-          "    }, (signInError, session) => {",
-          "      if (signInError) { console.error(signInError); return; }",
-          "      pm.collectionVariables.set('token', session.json().accessToken);",
-          "      pm.collectionVariables.set('tokenExpiresAt', session.json().expiresAt);",
+          "// e2e C3: the one sign-in path. POST /api/demo-sessions allows 10 a minute per client (api-contract C1.8), so it",
+          "// signs in only when the role's token is missing or expires within a minute, keeps one token per role for the run,",
+          "// and never stores a refused sign-in (a stored failure made every later request sign in again: F3's QA saw 46 429s).",
+          "// - A request that inherits the collection's Bearer {{token}} runs as {{role}}.",
+          "// - A request that must run as one role whatever {{role}} is carries a disabled header `X-Sign-In-As: Admin` or",
+          "//   `Member` (disabled, so never sent); it gets that role's token as its Authorization header.",
+          "// - Any other request (auth: noauth) signs in nothing.",
+          "// - A request that signs in itself (the demo picker's own requests) stores its 201 session in `<role>Token` in its tests.",
+          "const pin = pm.request.headers.all().find((header) => header.disabled && header.key === 'X-Sign-In-As');",
+          "const role = pin ? pin.value : !pm.request.auth ? pm.variables.get('role') || 'Member' : null;",
+          "if (role) {",
+          "  const tokenKey = role.toLowerCase() + 'Token';",
+          "  const use = (token, expiresAt) => {",
+          "    if (pin) {",
+          "      pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
+          "    } else {",
+          "      pm.collectionVariables.set('token', token);",
+          "      pm.collectionVariables.set('tokenExpiresAt', expiresAt);",
+          "    }",
+          "  };",
+          "  const cached = pm.collectionVariables.get(tokenKey);",
+          "  const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
+          "  const blockedUntil = Number(pm.collectionVariables.get('signInBlockedUntil') || 0);",
+          "  if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
+          "    use(cached, until);",
+          "  } else if (Date.now() < blockedUntil) {",
+          "    console.warn('Demo sign-in is rate-limited until ' + new Date(blockedUntil).toISOString() + '; this request goes without a ' + role + ' token.');",
+          "  } else {",
+          "    const baseUrl = pm.variables.get('baseUrl');",
+          "    const signIn = (attempt) => pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
+          "      if (error || accounts.code !== 200) { console.error('GET /api/demo-accounts failed', error || accounts.code); return; }",
+          "      const account = accounts.json().find((candidate) => candidate.role === role);",
+          "      if (!account) { console.error('No demo account with role ' + role); return; }",
+          "      pm.sendRequest({",
+          "        url: baseUrl + '/api/demo-sessions',",
+          "        method: 'POST',",
+          "        header: { 'Content-Type': 'application/json' },",
+          "        body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
+          "      }, (signInError, session) => {",
+          "        if (signInError) { console.error(signInError); return; }",
+          "        if (session.code === 201 && typeof session.json().accessToken === 'string') {",
+          "          pm.collectionVariables.set(tokenKey, session.json().accessToken);",
+          "          pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
+          "          use(session.json().accessToken, session.json().expiresAt);",
+          "          return;",
+          "        }",
+          "        const waitSeconds = Math.min(Number(session.headers.get('Retry-After')) || 60, 65);",
+          "        if (session.code === 429 && attempt === 1) {",
+          "          console.warn('Demo sign-in as ' + role + ' answered 429; waiting ' + waitSeconds + ' s (Retry-After), then trying once more.');",
+          "          setTimeout(() => signIn(2), waitSeconds * 1000);",
+          "          return;",
+          "        }",
+          "        if (session.code === 429) { pm.collectionVariables.set('signInBlockedUntil', String(Date.now() + waitSeconds * 1000)); }",
+          "        console.error('Demo sign-in as ' + role + ' answered ' + session.code + '; this request goes without a token.');",
+          "      });",
           "    });",
-          "  });",
+          "    signIn(1);",
+          "  }",
           "}"
         ]
       }
@@ -44,12 +80,17 @@
   ],
   "variable": [
     { "key": "token", "value": "" },
-    { "key": "tokenExpiresAt", "value": "" }
+    { "key": "tokenExpiresAt", "value": "" },
+    { "key": "adminToken", "value": "" },
+    { "key": "adminTokenExpiresAt", "value": "" },
+    { "key": "memberToken", "value": "" },
+    { "key": "memberTokenExpiresAt", "value": "" },
+    { "key": "signInBlockedUntil", "value": "" }
   ],
   "item": [
     {
       "name": "F2 skeleton",
-      "description": "USER-2, API-1, API-2, API-3, DATA-1 on the skeleton's routes. Requests that need one role whatever {{role}} is sign in as that role in their own pre-request script.",
+      "description": "USER-2, API-1, API-2, API-3, DATA-1 on the skeleton's routes. Requests that need one role whatever {{role}} is carry a disabled X-Sign-In-As header (never sent); the collection script signs in once per role and reuses the token, and the two demo sign-in requests keep the sessions they make.",
       "item": [
         {
           "name": "API-1 · OpenAPI document → 200",
@@ -156,7 +197,12 @@
                 "exec": [
                   "pm.test('status 201', () => pm.response.to.have.status(201));",
                   "pm.test('a Member session', () => pm.expect(pm.response.json().user.role).to.eql('Member'));",
-                  "pm.test('a token', () => pm.expect(pm.response.json().accessToken).to.be.a('string').and.not.empty);"
+                  "pm.test('a token', () => pm.expect(pm.response.json().accessToken).to.be.a('string').and.not.empty);",
+                  "// Keep the session this request paid for: the collection reuses it as Member (demo sign-in allows 10 a minute).",
+                  "if (pm.response.code === 201 && typeof pm.response.json().accessToken === 'string') {",
+                  "  pm.collectionVariables.set('memberToken', pm.response.json().accessToken);",
+                  "  pm.collectionVariables.set('memberTokenExpiresAt', pm.response.json().expiresAt);",
+                  "}"
                 ]
               }
             }
@@ -192,7 +238,12 @@
                 "type": "text/javascript",
                 "exec": [
                   "pm.test('status 201', () => pm.response.to.have.status(201));",
-                  "pm.test('an Admin session', () => pm.expect(pm.response.json().user.role).to.eql('Admin'));"
+                  "pm.test('an Admin session', () => pm.expect(pm.response.json().user.role).to.eql('Admin'));",
+                  "// Keep the session this request paid for: the collection reuses it as Admin (demo sign-in allows 10 a minute).",
+                  "if (pm.response.code === 201 && typeof pm.response.json().accessToken === 'string') {",
+                  "  pm.collectionVariables.set('adminToken', pm.response.json().accessToken);",
+                  "  pm.collectionVariables.set('adminTokenExpiresAt', pm.response.json().expiresAt);",
+                  "}"
                 ]
               }
             }
@@ -301,28 +352,6 @@
         {
           "name": "USER-2 · resources as Member asking for retired → 200, none retired",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "const baseUrl = pm.variables.get('baseUrl');",
-                  "pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "  if (error) { console.error(error); return; }",
-                  "  const account = accounts.json().find((candidate) => candidate.role === 'Member');",
-                  "  pm.sendRequest({",
-                  "    url: baseUrl + '/api/demo-sessions',",
-                  "    method: 'POST',",
-                  "    header: { 'Content-Type': 'application/json' },",
-                  "    body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "  }, (signInError, session) => {",
-                  "    if (signInError) { console.error(signInError); return; }",
-                  "    pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + session.json().accessToken });",
-                  "  });",
-                  "});"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -338,7 +367,14 @@
           "request": {
             "auth": { "type": "noauth" },
             "method": "GET",
-            "header": [],
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
+              }
+            ],
             "url": {
               "raw": "{{baseUrl}}/api/resources?includeRetired=true",
               "host": ["{{baseUrl}}"],
@@ -350,28 +386,6 @@
         {
           "name": "USER-2 · resources as Admin with retired → 200, a page",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "const baseUrl = pm.variables.get('baseUrl');",
-                  "pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "  if (error) { console.error(error); return; }",
-                  "  const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "  pm.sendRequest({",
-                  "    url: baseUrl + '/api/demo-sessions',",
-                  "    method: 'POST',",
-                  "    header: { 'Content-Type': 'application/json' },",
-                  "    body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "  }, (signInError, session) => {",
-                  "    if (signInError) { console.error(signInError); return; }",
-                  "    pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + session.json().accessToken });",
-                  "  });",
-                  "});"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -386,7 +400,14 @@
           "request": {
             "auth": { "type": "noauth" },
             "method": "GET",
-            "header": [],
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
             "url": {
               "raw": "{{baseUrl}}/api/resources?includeRetired=true",
               "host": ["{{baseUrl}}"],
@@ -445,28 +466,6 @@
         {
           "name": "API-1 · DELETE /api/resources → 405",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "const baseUrl = pm.variables.get('baseUrl');",
-                  "pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "  if (error) { console.error(error); return; }",
-                  "  const account = accounts.json().find((candidate) => candidate.role === 'Member');",
-                  "  pm.sendRequest({",
-                  "    url: baseUrl + '/api/demo-sessions',",
-                  "    method: 'POST',",
-                  "    header: { 'Content-Type': 'application/json' },",
-                  "    body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "  }, (signInError, session) => {",
-                  "    if (signInError) { console.error(signInError); return; }",
-                  "    pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + session.json().accessToken });",
-                  "  });",
-                  "});"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -485,7 +484,14 @@
           "request": {
             "auth": { "type": "noauth" },
             "method": "DELETE",
-            "header": [],
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
+              }
+            ],
             "url": { "raw": "{{baseUrl}}/api/resources", "host": ["{{baseUrl}}"], "path": ["api", "resources"] }
           }
         }
@@ -493,7 +499,7 @@
     },
     {
       "name": "F3 users and resources",
-      "description": "USER-1, USER-3, RES-1, RES-2, AUDIT-1, API-5 (and USER-2 on the new Admin routes). Run in order: later requests use the user and room the first ones create. Each request signs in as Admin or Member itself; names carry the run's timestamp, so the folder can run again against the same data.",
+      "description": "USER-1, USER-3, RES-1, RES-2, AUDIT-1, API-5 (and USER-2 on the new Admin routes). Run in order: later requests use the user and room the first ones create. Each request runs as Admin or Member through a disabled X-Sign-In-As header; the collection script signs in once per role for the run. Names carry the run's timestamp, so the folder can run again against the same data.",
       "item": [
         {
           "name": "USER-1 · Admin adds a user → 201",
@@ -507,33 +513,7 @@
                   "const run = String(Date.now());",
                   "pm.collectionVariables.set('f3Run', run);",
                   "pm.collectionVariables.set('f3Email', 'f3.user.' + run + '@example.org');",
-                  "pm.collectionVariables.set('f3RoomName', 'F3 Room ' + run);",
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
+                  "pm.collectionVariables.set('f3RoomName', 'F3 Room ' + run);"
                 ]
               }
             },
@@ -564,6 +544,12 @@
               {
                 "key": "Idempotency-Key",
                 "value": "{{$guid}}"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -595,33 +581,7 @@
               "script": {
                 "type": "text/javascript",
                 "exec": [
-                  "pm.collectionVariables.set('f3EmailUpper', pm.collectionVariables.get('f3Email').toUpperCase());",
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
+                  "pm.collectionVariables.set('f3EmailUpper', pm.collectionVariables.get('f3Email').toUpperCase());"
                 ]
               }
             },
@@ -653,6 +613,12 @@
               {
                 "key": "Idempotency-Key",
                 "value": "{{$guid}}"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -679,40 +645,6 @@
         {
           "name": "USER-1 · Admin reads the user back → 200",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -729,7 +661,14 @@
               "type": "noauth"
             },
             "method": "GET",
-            "header": [],
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
             "url": {
               "raw": "{{baseUrl}}/api/users/{{f3UserId}}",
               "host": [
@@ -746,40 +685,6 @@
         {
           "name": "USER-1 · Admin searches users → 200, a page with the user",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -797,7 +702,14 @@
               "type": "noauth"
             },
             "method": "GET",
-            "header": [],
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
             "url": {
               "raw": "{{baseUrl}}/api/users?search={{f3Run}}",
               "host": [
@@ -819,40 +731,6 @@
         {
           "name": "USER-1 · Admin edits the user → 200",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -873,6 +751,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -900,40 +784,6 @@
         {
           "name": "USER-2 · Member lists users → 403",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Member whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3MemberToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Member');",
-                  "    if (!account) { console.error('No demo account with role Member'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -952,7 +802,14 @@
               "type": "noauth"
             },
             "method": "GET",
-            "header": [],
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
+              }
+            ],
             "url": {
               "raw": "{{baseUrl}}/api/users",
               "host": [
@@ -982,38 +839,12 @@
                   "pm.sendRequest({",
                   "  url: pm.variables.get('baseUrl') + '/api/users',",
                   "  method: 'POST',",
-                  "  header: { 'Content-Type': 'application/json', 'Idempotency-Key': key, 'Authorization': 'Bearer ' + pm.collectionVariables.get('f3AdminToken') },",
+                  "  header: { 'Content-Type': 'application/json', 'Idempotency-Key': key, 'Authorization': 'Bearer ' + pm.collectionVariables.get('adminToken') },",
                   "  body: { mode: 'raw', raw: JSON.stringify({ name: 'F3 Replay User', email: email, role: 'Member', isDriver: true }) }",
                   "}, (error, first) => {",
                   "  if (error) { console.error(error); return; }",
                   "  pm.collectionVariables.set('f3ReplayFirstId', first.json().id);",
-                  "});",
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
+                  "});"
                 ]
               }
             },
@@ -1042,6 +873,12 @@
               {
                 "key": "Idempotency-Key",
                 "value": "{{f3ReplayKey}}"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1068,40 +905,6 @@
         {
           "name": "API-5 · same Idempotency-Key, different body → 422 idempotency-key-reused",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1129,6 +932,12 @@
               {
                 "key": "Idempotency-Key",
                 "value": "{{f3ReplayKey}}"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1155,40 +964,6 @@
         {
           "name": "USER-3 · deactivation without a reason → 400",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1210,6 +985,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1238,40 +1019,6 @@
         {
           "name": "USER-3 · deactivation with an empty body → 400 keyed $",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1293,6 +1040,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1321,40 +1074,6 @@
         {
           "name": "USER-3 · Admin deactivates the user → 200, inactive",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1375,6 +1094,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1403,40 +1128,6 @@
         {
           "name": "USER-3 · deactivating again → 409",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1459,6 +1150,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1487,40 +1184,6 @@
         {
           "name": "RES-1 · Admin adds a room → 201",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1547,6 +1210,12 @@
               {
                 "key": "Idempotency-Key",
                 "value": "{{$guid}}"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1578,33 +1247,7 @@
               "script": {
                 "type": "text/javascript",
                 "exec": [
-                  "pm.collectionVariables.set('f3RoomNameUpper', pm.collectionVariables.get('f3RoomName').toUpperCase());",
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
+                  "pm.collectionVariables.set('f3RoomNameUpper', pm.collectionVariables.get('f3RoomName').toUpperCase());"
                 ]
               }
             },
@@ -1636,6 +1279,12 @@
               {
                 "key": "Idempotency-Key",
                 "value": "{{$guid}}"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1662,40 +1311,6 @@
         {
           "name": "RES-1 · room with a plate → 422",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1723,6 +1338,12 @@
               {
                 "key": "Idempotency-Key",
                 "value": "{{$guid}}"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1750,46 +1371,12 @@
           "name": "RES-1 · Member reads the room → 200",
           "event": [
             {
-              "listen": "prerequest",
+              "listen": "test",
               "script": {
                 "type": "text/javascript",
                 "exec": [
-                  "// Runs as Member whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3MemberToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Member');",
-                  "    if (!account) { console.error('No demo account with role Member'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
-            {
-              "listen": "test",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "pm.test('status 200', () => pm.response.to.have.status(200));",
-                  "pm.test('the same room', () => pm.expect(pm.response.json().name).to.eql(pm.collectionVariables.get('f3RoomName')));"
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('the same room', () => pm.expect(pm.response.json().name).to.eql(pm.collectionVariables.get('f3RoomName')));"
                 ]
               }
             }
@@ -1799,7 +1386,14 @@
               "type": "noauth"
             },
             "method": "GET",
-            "header": [],
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
+              }
+            ],
             "url": {
               "raw": "{{baseUrl}}/api/resources/{{f3RoomId}}",
               "host": [
@@ -1816,40 +1410,6 @@
         {
           "name": "USER-2 · Member adds a resource → 403",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Member whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3MemberToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Member');",
-                  "    if (!account) { console.error('No demo account with role Member'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1876,6 +1436,12 @@
               {
                 "key": "Idempotency-Key",
                 "value": "{{$guid}}"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1902,40 +1468,6 @@
         {
           "name": "RES-2 · Admin edits the room → 200",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -1956,6 +1488,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -1983,40 +1521,6 @@
         {
           "name": "AUDIT-1 · retirement without a reason → 400",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -2038,6 +1542,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -2066,40 +1576,6 @@
         {
           "name": "RES-2 · Admin retires the room → 200, retired with affected bookings",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -2121,6 +1597,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -2149,40 +1631,6 @@
         {
           "name": "RES-2 · retiring again → 409",
           "event": [
-            {
-              "listen": "prerequest",
-              "script": {
-                "type": "text/javascript",
-                "exec": [
-                  "// Runs as Admin whatever {{role}} is; the token is kept until a minute before it expires (demo sign-in allows 10 a minute).",
-                  "const tokenKey = 'f3AdminToken';",
-                  "const use = (token) => pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  use(cached);",
-                  "} else {",
-                  "  const baseUrl = pm.variables.get('baseUrl');",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      use(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
-                ]
-              }
-            },
             {
               "listen": "test",
               "script": {
@@ -2205,6 +1653,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -2238,11 +1692,9 @@
               "script": {
                 "type": "text/javascript",
                 "exec": [
-                  "// Runs as the demo Admin on their own account (F3/9). /api/me gives the id and name; the token is kept until a minute before it expires.",
-                  "const tokenKey = 'f3AdminToken';",
+                  "// Runs as the demo Admin on their own account (F3/9): X-Sign-In-As: Admin, so the collection script has signed in. /api/me gives the id and name.",
                   "const baseUrl = pm.variables.get('baseUrl');",
                   "const onOwnAccount = (token) => {",
-                  "  pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
                   "  pm.sendRequest({ url: baseUrl + '/api/me', method: 'GET', header: { Authorization: 'Bearer ' + token } }, (error, me) => {",
                   "    if (error) { console.error(error); return; }",
                   "    const self = me.json();",
@@ -2251,28 +1703,7 @@
                   "    pm.request.body.update(JSON.stringify({ name: self.name, email: self.email, role: 'Member', isDriver: self.isDriver }));",
                   "  });",
                   "};",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  onOwnAccount(cached);",
-                  "} else {",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      onOwnAccount(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
+                  "onOwnAccount(pm.collectionVariables.get('adminToken'));"
                 ]
               }
             },
@@ -2301,6 +1732,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -2333,11 +1770,9 @@
               "script": {
                 "type": "text/javascript",
                 "exec": [
-                  "// Runs as the demo Admin on their own account (F3/9). /api/me gives the id and name; the token is kept until a minute before it expires.",
-                  "const tokenKey = 'f3AdminToken';",
+                  "// Runs as the demo Admin on their own account (F3/9): X-Sign-In-As: Admin, so the collection script has signed in. /api/me gives the id and name.",
                   "const baseUrl = pm.variables.get('baseUrl');",
                   "const onOwnAccount = (token) => {",
-                  "  pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + token });",
                   "  pm.sendRequest({ url: baseUrl + '/api/me', method: 'GET', header: { Authorization: 'Bearer ' + token } }, (error, me) => {",
                   "    if (error) { console.error(error); return; }",
                   "    const self = me.json();",
@@ -2345,28 +1780,7 @@
                   "    pm.collectionVariables.set('f3AdminName', self.name);",
                   "  });",
                   "};",
-                  "const cached = pm.collectionVariables.get(tokenKey);",
-                  "const until = pm.collectionVariables.get(tokenKey + 'ExpiresAt');",
-                  "if (cached && until && new Date(until).getTime() - Date.now() > 60 * 1000) {",
-                  "  onOwnAccount(cached);",
-                  "} else {",
-                  "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
-                  "    if (error) { console.error(error); return; }",
-                  "    const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
-                  "    if (!account) { console.error('No demo account with role Admin'); return; }",
-                  "    pm.sendRequest({",
-                  "      url: baseUrl + '/api/demo-sessions',",
-                  "      method: 'POST',",
-                  "      header: { 'Content-Type': 'application/json' },",
-                  "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
-                  "    }, (signInError, session) => {",
-                  "      if (signInError) { console.error(signInError); return; }",
-                  "      pm.collectionVariables.set(tokenKey, session.json().accessToken);",
-                  "      pm.collectionVariables.set(tokenKey + 'ExpiresAt', session.json().expiresAt);",
-                  "      onOwnAccount(session.json().accessToken);",
-                  "    });",
-                  "  });",
-                  "}"
+                  "onOwnAccount(pm.collectionVariables.get('adminToken'));"
                 ]
               }
             },
@@ -2395,6 +1809,12 @@
               {
                 "key": "Content-Type",
                 "value": "application/json"
+              },
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
               }
             ],
             "body": {
@@ -2421,6 +1841,332 @@
           }
         }
       ]
+    },
+    {
+      "name": "F10 skeleton live",
+      "description": "The live skeleton, by hand against live.postman_environment.json (QA never runs Postman against live, e2e C3). Two demo sign-ins per run, one each as Admin and Member; every later request reuses them. On a cold Render instance the first request can take a minute.",
+      "item": [
+        {
+          "name": "C20 · /health with Neon idle → 200 {\"status\":\"ok\"}",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "// Deployment C13 and C20 #7: /health touches no database, so with UptimeRobot pinging it Neon's compute stays idle.",
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('body is exactly {\"status\":\"ok\"}', () => pm.expect(pm.response.json()).to.eql({ status: 'ok' }));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/health", "host": ["{{baseUrl}}"], "path": ["health"] }
+          }
+        },
+        {
+          "name": "HAND-2 · live app link serves the web app → 200 text/html",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('text/html', () => pm.expect(pm.response.headers.get('Content-Type')).to.include('text/html'));",
+                  "pm.test('the Angular shell', () => pm.expect(pm.response.text()).to.include('<app-root'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/", "host": ["{{baseUrl}}"], "path": [] }
+          }
+        },
+        {
+          "name": "C20 · no OpenAI key in the web bundle (#10)",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "// Deployment C20 #10 on live: every script the app loads (index.html's scripts and module preloads, then the chunks",
+                  "// they import) is fetched and searched for an OpenAI key. A hit fails by name only; no file text is printed.",
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "const baseUrl = pm.variables.get('baseUrl');",
+                  "const entry = [...pm.response.text().matchAll(/<(?:script[^>]+src|link[^>]+rel=\"modulepreload\"[^>]+href)=\"([^\"]+\\.js)\"/g)].map((match) => match[1].replace(/^\\//, ''));",
+                  "pm.test('index.html loads scripts', () => pm.expect(entry).to.not.be.empty);",
+                  "const seen = new Set();",
+                  "const check = (name) => {",
+                  "  if (seen.has(name) || seen.size >= 100) return;",
+                  "  seen.add(name);",
+                  "  pm.sendRequest({ url: baseUrl + '/' + name, method: 'GET' }, (error, script) => {",
+                  "    const text = error || !script ? '' : script.text();",
+                  "    pm.test(name + ' → 200, no sk- key', () => {",
+                  "      pm.expect(error, 'request error').to.eql(null);",
+                  "      pm.expect(script.code, name + ' status').to.eql(200);",
+                  "      pm.expect(/sk-[A-Za-z0-9_-]{20,}/.test(text), 'an sk- key in ' + name).to.eql(false);",
+                  "    });",
+                  "    [...text.matchAll(/chunk-[A-Za-z0-9]+\\.js/g)].forEach((match) => check(match[0]));",
+                  "  });",
+                  "};",
+                  "entry.forEach(check);"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/", "host": ["{{baseUrl}}"], "path": [] }
+          }
+        },
+        {
+          "name": "HAND-2 · demo picker lists Priya Shah (Admin) and Sam Okafor (Member) → 200",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('Priya Shah, Admin', () => pm.expect(pm.response.json().some((account) => account.name === 'Priya Shah' && account.role === 'Admin')).to.eql(true));",
+                  "pm.test('Sam Okafor, Member', () => pm.expect(pm.response.json().some((account) => account.name === 'Sam Okafor' && account.role === 'Member')).to.eql(true));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/api/demo-accounts", "host": ["{{baseUrl}}"], "path": ["api", "demo-accounts"] }
+          }
+        },
+        {
+          "name": "HAND-2 · demo picker signs in as Admin (Priya Shah) → 201",
+          "event": [
+            {
+              "listen": "prerequest",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "// The picker's own call: the userId of the seeded demo Admin (deployment C23), never a password.",
+                  "pm.sendRequest({ url: pm.variables.get('baseUrl') + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
+                  "  if (error) { console.error(error); return; }",
+                  "  const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
+                  "  if (!account) { console.error('No demo account with role Admin'); return; }",
+                  "  pm.request.body.update(JSON.stringify({ userId: account.userId }));",
+                  "});"
+                ]
+              }
+            },
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 201', () => pm.response.to.have.status(201));",
+                  "pm.test('signed in as Priya Shah, Admin', () => { const user = pm.response.json().user; pm.expect(user.name).to.eql('Priya Shah'); pm.expect(user.role).to.eql('Admin'); pm.expect(user.active).to.eql(true); });",
+                  "pm.test('a token that expires later', () => { const body = pm.response.json(); pm.expect(body.accessToken).to.be.a('string').and.not.empty; pm.expect(new Date(body.expiresAt).getTime()).to.be.above(Date.now()); });",
+                  "// Keep the session this request paid for: the collection reuses it as Admin (demo sign-in allows 10 a minute).",
+                  "if (pm.response.code === 201 && typeof pm.response.json().accessToken === 'string') {",
+                  "  pm.collectionVariables.set('adminToken', pm.response.json().accessToken);",
+                  "  pm.collectionVariables.set('adminTokenExpiresAt', pm.response.json().expiresAt);",
+                  "}"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "POST",
+            "header": [{ "key": "Content-Type", "value": "application/json" }],
+            "body": { "mode": "raw", "raw": "{ \"userId\": \"set by the pre-request script\" }" },
+            "url": { "raw": "{{baseUrl}}/api/demo-sessions", "host": ["{{baseUrl}}"], "path": ["api", "demo-sessions"] }
+          }
+        },
+        {
+          "name": "HAND-2 · Admin lands signed in: /api/me → 200 Priya Shah",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('Priya Shah, Admin', () => { const user = pm.response.json(); pm.expect(user.name).to.eql('Priya Shah'); pm.expect(user.role).to.eql('Admin'); });"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
+            "url": { "raw": "{{baseUrl}}/api/me", "host": ["{{baseUrl}}"], "path": ["api", "me"] }
+          }
+        },
+        {
+          "name": "HAND-2 · Admin lists the 9 seeded resources → 200",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "const seeded = ['Board Room', 'Thames', 'Kew', 'Hampstead', 'Focus Pod 1', 'Focus Pod 2', 'Pool Car 1', 'Pool Car 2', 'Van'];",
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('all 9 seeded resources listed', () => pm.expect(pm.response.json().items.map((item) => item.name)).to.include.members(seeded));",
+                  "pm.test('totalCount 9 (nothing else active)', () => pm.expect(pm.response.json().totalCount).to.eql(9));",
+                  "pm.test('none retired', () => pm.response.json().items.forEach((item) => pm.expect(item.retired).to.eql(false)));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/resources?pageSize=100",
+              "host": ["{{baseUrl}}"],
+              "path": ["api", "resources"],
+              "query": [{ "key": "pageSize", "value": "100" }]
+            }
+          }
+        },
+        {
+          "name": "HAND-2 · demo picker signs in as Member (Sam Okafor) → 201",
+          "event": [
+            {
+              "listen": "prerequest",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "// The picker's own call: the userId of the seeded demo Member (deployment C23), never a password.",
+                  "pm.sendRequest({ url: pm.variables.get('baseUrl') + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
+                  "  if (error) { console.error(error); return; }",
+                  "  const account = accounts.json().find((candidate) => candidate.role === 'Member');",
+                  "  if (!account) { console.error('No demo account with role Member'); return; }",
+                  "  pm.request.body.update(JSON.stringify({ userId: account.userId }));",
+                  "});"
+                ]
+              }
+            },
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 201', () => pm.response.to.have.status(201));",
+                  "pm.test('signed in as Sam Okafor, Member', () => { const user = pm.response.json().user; pm.expect(user.name).to.eql('Sam Okafor'); pm.expect(user.role).to.eql('Member'); pm.expect(user.active).to.eql(true); });",
+                  "pm.test('a token that expires later', () => { const body = pm.response.json(); pm.expect(body.accessToken).to.be.a('string').and.not.empty; pm.expect(new Date(body.expiresAt).getTime()).to.be.above(Date.now()); });",
+                  "// Keep the session this request paid for: the collection reuses it as Member (demo sign-in allows 10 a minute).",
+                  "if (pm.response.code === 201 && typeof pm.response.json().accessToken === 'string') {",
+                  "  pm.collectionVariables.set('memberToken', pm.response.json().accessToken);",
+                  "  pm.collectionVariables.set('memberTokenExpiresAt', pm.response.json().expiresAt);",
+                  "}"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "POST",
+            "header": [{ "key": "Content-Type", "value": "application/json" }],
+            "body": { "mode": "raw", "raw": "{ \"userId\": \"set by the pre-request script\" }" },
+            "url": { "raw": "{{baseUrl}}/api/demo-sessions", "host": ["{{baseUrl}}"], "path": ["api", "demo-sessions"] }
+          }
+        },
+        {
+          "name": "HAND-2 · Member lands signed in: /api/me → 200 Sam Okafor",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('Sam Okafor, Member', () => { const user = pm.response.json(); pm.expect(user.name).to.eql('Sam Okafor'); pm.expect(user.role).to.eql('Member'); });"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
+              }
+            ],
+            "url": { "raw": "{{baseUrl}}/api/me", "host": ["{{baseUrl}}"], "path": ["api", "me"] }
+          }
+        },
+        {
+          "name": "HAND-2 · Member lists the 9 seeded resources → 200",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "const seeded = ['Board Room', 'Thames', 'Kew', 'Hampstead', 'Focus Pod 1', 'Focus Pod 2', 'Pool Car 1', 'Pool Car 2', 'Van'];",
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('all 9 seeded resources listed', () => pm.expect(pm.response.json().items.map((item) => item.name)).to.include.members(seeded));",
+                  "pm.test('totalCount 9 (nothing else active)', () => pm.expect(pm.response.json().totalCount).to.eql(9));",
+                  "pm.test('none retired', () => pm.response.json().items.forEach((item) => pm.expect(item.retired).to.eql(false)));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/resources?pageSize=100",
+              "host": ["{{baseUrl}}"],
+              "path": ["api", "resources"],
+              "query": [{ "key": "pageSize", "value": "100" }]
+            }
+          }
+        }
+      ]
     }
   ]
 }
```
