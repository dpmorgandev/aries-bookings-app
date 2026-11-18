# F2 review packet 1

Node: F2 · Skeleton deployed and working · HEAD 4eb35e6e7e90b99088f531bac1f156d547df8f20

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Lessons

- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.

## gates.log

```text
2026-11-18T01:29:54Z · red-scope · node .claude/hooks/lib/roles.mjs check api-tester · exit 0 · HEAD 44b4585
2026-11-18T01:29:54Z · red-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 44b4585
2026-11-18T01:29:54Z · red-run · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml (dotnet test exits 35 on an MTP handshake mismatch) · exit 2 · 9/9 fail · HEAD 44b4585
2026-11-18T01:29:54Z · red-run · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml · exit 2 · 16/16 fail · HEAD 44b4585
2026-11-18T01:29:54Z · red-run · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml · exit 2 · 6/16 fail, 10 pass · FAIL · HEAD 44b4585
2026-11-18T01:29:54Z · red-run · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml · exit 2 · 69/69 fail · HEAD 44b4585
2026-11-18T01:29:54Z · red-gate · grep Trait("Rule", "<ID>") in tests for USER-2 API-1 API-2 API-3 DATA-1 · all five found · HEAD 44b4585
2026-11-18T01:34:38Z · red-run · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml (round 2) · exit 2 · 11/16 fail, 5 pass (A1, A2, A8, A12, Every_tested_rule_id_exists_in_requirements) · FAIL, second mechanical failure, FAIL-1 · HEAD 44b4585
2026-11-18T11:15:19Z · red-run · dotnet run --project tests/Aries.Bookings.{Domain,Services,Architecture,Api}.Tests -- --report-xunit-xml (revised 2a gate, harness 8933de5) · exit 2 each · Domain 9/9, Services 16/16, Api 69/69 fail; Architecture 9/16 fail, 7 guards pass, 0 Rule-traited pass · PASS · HEAD 0f476e1
2026-11-18T11:15:19Z · red-gate · grep Trait("Rule", "<ID>") in tests for USER-2 API-1 API-2 API-3 DATA-1 · all five found · PASS · HEAD 0f476e1
2026-11-18T11:45:35Z · green-scope · node .claude/hooks/lib/roles.mjs check api-builder · exit 0 · HEAD 367d220
2026-11-18T11:45:35Z · green-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · NotImplementedException in src 0 · HEAD 367d220
2026-11-18T11:45:35Z · green-tests · dotnet run --project tests/Aries.Bookings.{Services,Api}.Tests -- --filter-trait Rule=<ID> per rule · USER-2 15+29, API-1 5, API-2 11, API-3 12, DATA-1 6 · all pass (Services exit 8 = no tests for that rule) · PASS · HEAD 367d220
2026-11-18T11:47:10Z · green-commit · git commit (pre-commit privacy scan) · exit 1 · a local database credential in appsettings.Development.json and BookingsDbContextFactory.cs · HEAD 367d220
2026-11-18T12:12:54Z · green-r2-scope · builder round 2 (prompt 05, David: "we dont want any password ending up in github"): 4 files; stop hook G1 named orchestrator files · checked by hand · HEAD 367d220
2026-11-18T12:12:54Z · green-r2-suite · dotnet build -warnaserror exit 0; dotnet format --verify-no-changes exit 0; dotnet run Domain 9/9, Services 16/16, Architecture 16/16, Api 69/69 · PASS · HEAD 367d220
2026-11-18T12:12:54Z · web-lockfile · npm ci in node:24 (Linux) on the regenerated lockfile exit 0 (old lockfile: EUSAGE, 19 platform bindings missing); Windows npm ci, build, lint, test exit 0 · PASS · HEAD 367d220
2026-11-18T12:15:57Z · refactor · scope ok; dotnet build -warnaserror exit 0; format exit 0; Domain 9/9, Services 16/16, Architecture 16/16, Api 69/69 · PASS · HEAD a947677
2026-11-18T12:16:26Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 6c425d9
2026-11-18T12:16:36Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 6c425d9
2026-11-18T12:16:41Z · g1 · npm run lint (node@24) · exit 0 · HEAD 6c425d9
2026-11-18T12:16:46Z · g1 · npm run build (node@24) · exit 0 · HEAD 6c425d9
2026-11-18T12:16:49Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 9/ total: 9) · exit 0 · HEAD 6c425d9
2026-11-18T12:16:53Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 16/ total: 16) · exit 0 · HEAD 6c425d9
2026-11-18T12:16:58Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 16/ total: 16) · exit 0 · HEAD 6c425d9
2026-11-18T12:17:01Z · g2 · npm test -- --reporters=json (node@24) · exit 1 · HEAD 6c425d9
2026-11-18T12:17:14Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 69/ total: 69) · exit 0 · HEAD 6c425d9
2026-11-18T12:17:14Z · g4 · rule traits in artifacts/test-results/*.xml, none Fail · exit 0 · HEAD 6c425d9
2026-11-18T12:17:14Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 1 · HEAD 6c425d9
2026-11-18T12:24:00Z · g2 · npm test -- --reporters=default --reporters=json --output-file=../../artifacts/test-results/web.json (node@24; first run used --outputFile, my typo) · exit 0 · HEAD 6c425d9
2026-11-18T12:24:00Z · g5 · scripts/test-ratchet.mjs missing (never built in F0) · no result = FAIL · HEAD 6c425d9
2026-11-18T12:24:00Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results (written by the orchestrator per testing C10a) · exit 0 · USER-2 44, API-1 5, API-2 11, API-3 12, DATA-1 6 · HEAD 6c425d9
2026-11-18T12:18:22Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 415b737
2026-11-18T12:18:32Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 415b737
2026-11-18T12:18:37Z · g1 · npm run lint (node@24) · exit 0 · HEAD 415b737
2026-11-18T12:19:22Z · g1 · npm run build (node@24) · exit 0 · HEAD 415b737
2026-11-18T12:19:26Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 9/ total: 9) · exit 0 · HEAD 415b737
2026-11-18T12:19:30Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 16/ total: 16) · exit 0 · HEAD 415b737
2026-11-18T12:19:34Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 16/ total: 16) · exit 0 · HEAD 415b737
2026-11-18T12:19:40Z · g2 · npm test -- --reporters=json (node@24) · exit 0 · HEAD 415b737
2026-11-18T12:19:53Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 69/ total: 69) · exit 0 · HEAD 415b737
2026-11-18T12:19:54Z · g4 · rule traits in artifacts/test-results/*.xml, none Fail · exit 0 · HEAD 415b737
2026-11-18T12:19:54Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 415b737
```

## git log main..HEAD --format='%h %s%n%(trailers)'

```text
4eb35e6 plan(F2): gates g1-g5 pass
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

415b737 build(F2): test ratchet
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

6c425d9 refactor(F2): demo and seed options out of AddAuth
Node: F2
Step: refactor
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

a947677 plan(F2): refactor prompt
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

adcd5fe build(F2): compose, dotnet-ef manifest, cross-platform web lockfile
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

b5b00f2 feat(F2): green api
Node: F2
Step: green
Rule: USER-2
Rule: API-1
Rule: API-2
Rule: API-3
Rule: DATA-1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

367d220 plan(F2): green api prompt
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

f1a94ae test(F2): red api
Node: F2
Step: red
Rule: USER-2
Rule: API-1
Rule: API-2
Rule: API-3
Rule: DATA-1
Finding: F2/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

0f476e1 build(F2): rule-coverage pending and exempt files
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

63f2036 merge(F2): sync main
Node: F2
Step: work

44b4585 plan(F2): red api prompt
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

16741fb build(F2): packages
David: "Yes, add the spec list (Recommended)". Directory.Packages.props (architecture C12, testing C1), Directory.Build.props, BannedSymbols.txt (C13), UserSecretsId; Angular app via ng new (web-architecture C1 pins; tslib, compiler-cli, typescript-eslint, @eslint/js come with ng new and angular-eslint), .nvmrc 24.
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

244cc56 build(F2): projects
Node: F2
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN

9ed05fd plan(F2): start
Node: F2
Step: start
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmpkzeh4uHHXj1HeCWN
```

## git diff main...HEAD

```diff
diff --git a/.dockerignore b/.dockerignore
new file mode 100644
index 0000000..96a7a46
--- /dev/null
+++ b/.dockerignore
@@ -0,0 +1,9 @@
+**/bin
+**/obj
+**/node_modules
+**/dist
+tests/
+docs/
+.git
+.claude/
+.env
diff --git a/.env.example b/.env.example
new file mode 100644
index 0000000..dcb1b63
--- /dev/null
+++ b/.env.example
@@ -0,0 +1,6 @@
+# Copy to .env (git-ignored) and fill in your own local values. Nothing here is committed with a value.
+POSTGRES_USER=aries
+POSTGRES_DB=aries
+POSTGRES_PASSWORD=
+Auth__SigningKey=
+Seed__DemoPassword=
diff --git a/.github/workflows/ci.yml b/.github/workflows/ci.yml
new file mode 100644
index 0000000..0a54e73
--- /dev/null
+++ b/.github/workflows/ci.yml
@@ -0,0 +1,86 @@
+name: ci
+
+on:
+  push:
+    branches: [main]
+  workflow_dispatch:
+
+concurrency:
+  group: ci-${{ github.ref }}
+  cancel-in-progress: true
+
+jobs:
+  api:
+    runs-on: ubuntu-latest
+    steps:
+      - uses: actions/checkout@v4
+      - name: Secrets scan
+        run: sh .githooks/pre-commit --all
+      - uses: actions/setup-dotnet@v4
+        with:
+          global-json-file: global.json
+      - run: dotnet restore
+      - run: dotnet build -c Release --no-restore -warnaserror
+      - name: Model and migrations agree
+        env:
+          # Design time only: the model check never connects, so no credential is needed.
+          ConnectionStrings__Migrations: Host=localhost;Database=aries;Username=aries
+        run: |
+          dotnet tool restore
+          dotnet ef migrations has-pending-model-changes --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api
+      - name: Tests (Testcontainers pulls postgres:17; rule coverage runs in Architecture.Tests)
+        run: |
+          for project in Domain Services Architecture Api; do
+            dotnet run --project tests/Aries.Bookings.$project.Tests -c Release --no-build
+          done
+
+  web:
+    runs-on: ubuntu-latest
+    defaults:
+      run:
+        working-directory: src/Aries.Bookings.Web
+    steps:
+      - uses: actions/checkout@v4
+      - uses: actions/setup-node@v4
+        with:
+          node-version-file: .nvmrc
+          cache: npm
+          cache-dependency-path: src/Aries.Bookings.Web/package-lock.json
+      - run: npm ci
+      - run: npm run lint
+      - run: npm test -- --watch=false
+      - run: npm run build
+
+  e2e:
+    if: github.ref == 'refs/heads/main' && hashFiles('tests/Aries.Bookings.Web.UiCheck/package.json') != ''
+    runs-on: ubuntu-latest
+    container: mcr.microsoft.com/playwright:v1.65.1-noble
+    services:
+      postgres:
+        image: postgres:17
+        env:
+          POSTGRES_USER: aries
+          # Throwaway service on the job's private network: no password at all, so none is stored.
+          POSTGRES_HOST_AUTH_METHOD: trust
+          POSTGRES_DB: aries
+        options: >-
+          --health-cmd "pg_isready -U aries -d aries"
+          --health-interval 3s
+          --health-timeout 3s
+          --health-retries 20
+    steps:
+      - uses: actions/checkout@v4
+      - uses: actions/setup-dotnet@v4
+        with:
+          global-json-file: global.json
+      - run: npm ci
+        working-directory: tests/Aries.Bookings.Web.UiCheck
+      - run: npm run e2e
+        working-directory: tests/Aries.Bookings.Web.UiCheck
+      - uses: actions/upload-artifact@v4
+        if: failure()
+        with:
+          name: e2e-report
+          path: |
+            tests/Aries.Bookings.Web.UiCheck/test-results
+            tests/Aries.Bookings.Web.UiCheck/playwright-report
diff --git a/.gitignore b/.gitignore
index 52ece19..2069a9d 100644
--- a/.gitignore
+++ b/.gitignore
@@ -19,3 +19,9 @@ dist/
 # Playwright
 test-results/
 playwright-report/
+
+# Angular build copied in by the Dockerfile (architecture C1)
+src/Aries.Bookings.Api/wwwroot/
+
+# Local compose values (docker-compose.yml reads them); never committed
+.env
diff --git a/.nvmrc b/.nvmrc
new file mode 100644
index 0000000..a45fd52
--- /dev/null
+++ b/.nvmrc
@@ -0,0 +1 @@
+24
diff --git a/Aries.Bookings.sln b/Aries.Bookings.sln
new file mode 100644
index 0000000..f1567e2
--- /dev/null
+++ b/Aries.Bookings.sln
@@ -0,0 +1,146 @@
+﻿
+Microsoft Visual Studio Solution File, Format Version 12.00
+# Visual Studio Version 17
+VisualStudioVersion = 17.0.31903.59
+MinimumVisualStudioVersion = 10.0.40219.1
+Project("{2150E333-8FDC-42A3-9474-1A3956D46DE8}") = "src", "src", "{827E0CD3-B72D-47B6-A68D-7590B98EB39B}"
+EndProject
+Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Aries.Bookings.Domain", "src\Aries.Bookings.Domain\Aries.Bookings.Domain.csproj", "{8134A909-E721-4473-B132-781A0A25823E}"
+EndProject
+Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Aries.Bookings.Services", "src\Aries.Bookings.Services\Aries.Bookings.Services.csproj", "{6BC7EEC5-0707-402B-98D4-3B636AD1E771}"
+EndProject
+Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Aries.Bookings.Persistence", "src\Aries.Bookings.Persistence\Aries.Bookings.Persistence.csproj", "{090B63A9-49C0-4622-B5FE-BCF563426F82}"
+EndProject
+Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Aries.Bookings.Api", "src\Aries.Bookings.Api\Aries.Bookings.Api.csproj", "{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}"
+EndProject
+Project("{2150E333-8FDC-42A3-9474-1A3956D46DE8}") = "tests", "tests", "{0AB3BF05-4346-4AA6-1389-037BE0695223}"
+EndProject
+Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Aries.Bookings.Domain.Tests", "tests\Aries.Bookings.Domain.Tests\Aries.Bookings.Domain.Tests.csproj", "{6D2AC119-074D-4091-A931-3F671A7F9A84}"
+EndProject
+Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Aries.Bookings.Services.Tests", "tests\Aries.Bookings.Services.Tests\Aries.Bookings.Services.Tests.csproj", "{B6019AB6-D29F-4E24-9B22-5009660A33F3}"
+EndProject
+Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Aries.Bookings.Api.Tests", "tests\Aries.Bookings.Api.Tests\Aries.Bookings.Api.Tests.csproj", "{E534902D-CA7F-4563-AC89-0F89549DBEC2}"
+EndProject
+Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Aries.Bookings.Architecture.Tests", "tests\Aries.Bookings.Architecture.Tests\Aries.Bookings.Architecture.Tests.csproj", "{00CF6955-348C-498B-9CED-91C817E3773D}"
+EndProject
+Global
+	GlobalSection(SolutionConfigurationPlatforms) = preSolution
+		Debug|Any CPU = Debug|Any CPU
+		Debug|x64 = Debug|x64
+		Debug|x86 = Debug|x86
+		Release|Any CPU = Release|Any CPU
+		Release|x64 = Release|x64
+		Release|x86 = Release|x86
+	EndGlobalSection
+	GlobalSection(ProjectConfigurationPlatforms) = postSolution
+		{8134A909-E721-4473-B132-781A0A25823E}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Debug|Any CPU.Build.0 = Debug|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Debug|x64.ActiveCfg = Debug|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Debug|x64.Build.0 = Debug|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Debug|x86.ActiveCfg = Debug|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Debug|x86.Build.0 = Debug|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Release|Any CPU.ActiveCfg = Release|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Release|Any CPU.Build.0 = Release|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Release|x64.ActiveCfg = Release|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Release|x64.Build.0 = Release|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Release|x86.ActiveCfg = Release|Any CPU
+		{8134A909-E721-4473-B132-781A0A25823E}.Release|x86.Build.0 = Release|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Debug|Any CPU.Build.0 = Debug|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Debug|x64.ActiveCfg = Debug|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Debug|x64.Build.0 = Debug|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Debug|x86.ActiveCfg = Debug|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Debug|x86.Build.0 = Debug|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Release|Any CPU.ActiveCfg = Release|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Release|Any CPU.Build.0 = Release|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Release|x64.ActiveCfg = Release|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Release|x64.Build.0 = Release|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Release|x86.ActiveCfg = Release|Any CPU
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771}.Release|x86.Build.0 = Release|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Debug|Any CPU.Build.0 = Debug|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Debug|x64.ActiveCfg = Debug|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Debug|x64.Build.0 = Debug|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Debug|x86.ActiveCfg = Debug|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Debug|x86.Build.0 = Debug|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Release|Any CPU.ActiveCfg = Release|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Release|Any CPU.Build.0 = Release|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Release|x64.ActiveCfg = Release|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Release|x64.Build.0 = Release|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Release|x86.ActiveCfg = Release|Any CPU
+		{090B63A9-49C0-4622-B5FE-BCF563426F82}.Release|x86.Build.0 = Release|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Debug|Any CPU.Build.0 = Debug|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Debug|x64.ActiveCfg = Debug|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Debug|x64.Build.0 = Debug|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Debug|x86.ActiveCfg = Debug|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Debug|x86.Build.0 = Debug|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Release|Any CPU.ActiveCfg = Release|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Release|Any CPU.Build.0 = Release|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Release|x64.ActiveCfg = Release|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Release|x64.Build.0 = Release|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Release|x86.ActiveCfg = Release|Any CPU
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88}.Release|x86.Build.0 = Release|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Debug|Any CPU.Build.0 = Debug|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Debug|x64.ActiveCfg = Debug|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Debug|x64.Build.0 = Debug|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Debug|x86.ActiveCfg = Debug|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Debug|x86.Build.0 = Debug|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Release|Any CPU.ActiveCfg = Release|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Release|Any CPU.Build.0 = Release|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Release|x64.ActiveCfg = Release|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Release|x64.Build.0 = Release|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Release|x86.ActiveCfg = Release|Any CPU
+		{6D2AC119-074D-4091-A931-3F671A7F9A84}.Release|x86.Build.0 = Release|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Debug|Any CPU.Build.0 = Debug|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Debug|x64.ActiveCfg = Debug|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Debug|x64.Build.0 = Debug|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Debug|x86.ActiveCfg = Debug|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Debug|x86.Build.0 = Debug|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Release|Any CPU.ActiveCfg = Release|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Release|Any CPU.Build.0 = Release|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Release|x64.ActiveCfg = Release|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Release|x64.Build.0 = Release|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Release|x86.ActiveCfg = Release|Any CPU
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3}.Release|x86.Build.0 = Release|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Debug|Any CPU.Build.0 = Debug|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Debug|x64.ActiveCfg = Debug|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Debug|x64.Build.0 = Debug|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Debug|x86.ActiveCfg = Debug|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Debug|x86.Build.0 = Debug|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Release|Any CPU.ActiveCfg = Release|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Release|Any CPU.Build.0 = Release|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Release|x64.ActiveCfg = Release|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Release|x64.Build.0 = Release|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Release|x86.ActiveCfg = Release|Any CPU
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2}.Release|x86.Build.0 = Release|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Debug|Any CPU.Build.0 = Debug|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Debug|x64.ActiveCfg = Debug|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Debug|x64.Build.0 = Debug|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Debug|x86.ActiveCfg = Debug|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Debug|x86.Build.0 = Debug|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Release|Any CPU.ActiveCfg = Release|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Release|Any CPU.Build.0 = Release|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Release|x64.ActiveCfg = Release|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Release|x64.Build.0 = Release|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Release|x86.ActiveCfg = Release|Any CPU
+		{00CF6955-348C-498B-9CED-91C817E3773D}.Release|x86.Build.0 = Release|Any CPU
+	EndGlobalSection
+	GlobalSection(SolutionProperties) = preSolution
+		HideSolutionNode = FALSE
+	EndGlobalSection
+	GlobalSection(NestedProjects) = preSolution
+		{8134A909-E721-4473-B132-781A0A25823E} = {827E0CD3-B72D-47B6-A68D-7590B98EB39B}
+		{6BC7EEC5-0707-402B-98D4-3B636AD1E771} = {827E0CD3-B72D-47B6-A68D-7590B98EB39B}
+		{090B63A9-49C0-4622-B5FE-BCF563426F82} = {827E0CD3-B72D-47B6-A68D-7590B98EB39B}
+		{5EE29E4B-7A8C-47DD-B9DA-A65417A25C88} = {827E0CD3-B72D-47B6-A68D-7590B98EB39B}
+		{6D2AC119-074D-4091-A931-3F671A7F9A84} = {0AB3BF05-4346-4AA6-1389-037BE0695223}
+		{B6019AB6-D29F-4E24-9B22-5009660A33F3} = {0AB3BF05-4346-4AA6-1389-037BE0695223}
+		{E534902D-CA7F-4563-AC89-0F89549DBEC2} = {0AB3BF05-4346-4AA6-1389-037BE0695223}
+		{00CF6955-348C-498B-9CED-91C817E3773D} = {0AB3BF05-4346-4AA6-1389-037BE0695223}
+	EndGlobalSection
+EndGlobal
diff --git a/BannedSymbols.txt b/BannedSymbols.txt
new file mode 100644
index 0000000..ce33bec
--- /dev/null
+++ b/BannedSymbols.txt
@@ -0,0 +1,9 @@
+P:System.DateTime.Now;Use the injected TimeProvider (architecture C13)
+P:System.DateTime.UtcNow;Use the injected TimeProvider (architecture C13)
+P:System.DateTime.Today;Use the injected TimeProvider and OfficeTime (architecture C13)
+P:System.DateTimeOffset.Now;Use the injected TimeProvider (architecture C13)
+P:System.DateTimeOffset.UtcNow;Use the injected TimeProvider (architecture C13)
+M:System.TimeProvider.GetLocalNow;Use TimeProvider.GetUtcNow and OfficeTime (architecture C13)
+P:System.TimeZoneInfo.Local;Use OfficeTime (architecture C13)
+M:Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade.EnsureCreated;Use migrations (architecture C13)
+M:Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade.EnsureCreatedAsync(System.Threading.CancellationToken);Use migrations (architecture C13)
diff --git a/Directory.Build.props b/Directory.Build.props
new file mode 100644
index 0000000..57deb97
--- /dev/null
+++ b/Directory.Build.props
@@ -0,0 +1,14 @@
+<Project>
+  <!-- architecture C1: nullable, warnings as errors, BannedApiAnalyzers on every src C# project (C13). -->
+  <PropertyGroup>
+    <TargetFramework>net10.0</TargetFramework>
+    <Nullable>enable</Nullable>
+    <ImplicitUsings>enable</ImplicitUsings>
+    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
+    <LangVersion>latest</LangVersion>
+  </PropertyGroup>
+  <ItemGroup Condition="$(MSBuildProjectDirectory.Contains('$([System.IO.Path]::DirectorySeparatorChar)src$([System.IO.Path]::DirectorySeparatorChar)'))">
+    <PackageReference Include="Microsoft.CodeAnalysis.BannedApiAnalyzers" PrivateAssets="all" />
+    <AdditionalFiles Include="$(MSBuildThisFileDirectory)BannedSymbols.txt" />
+  </ItemGroup>
+</Project>
diff --git a/Directory.Packages.props b/Directory.Packages.props
new file mode 100644
index 0000000..eefa717
--- /dev/null
+++ b/Directory.Packages.props
@@ -0,0 +1,23 @@
+<Project>
+  <!-- Central versions (architecture C12, testing C1). A new package is a request David approves. -->
+  <PropertyGroup>
+    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
+  </PropertyGroup>
+  <ItemGroup>
+    <PackageVersion Include="Microsoft.EntityFrameworkCore" Version="10.0.15" />
+    <PackageVersion Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.15" />
+    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.3" />
+    <PackageVersion Include="EFCore.NamingConventions" Version="10.0.1" />
+    <PackageVersion Include="Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore" Version="10.0.15" />
+    <PackageVersion Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.0.15" />
+    <PackageVersion Include="Microsoft.AspNetCore.OpenApi" Version="10.0.15" />
+    <PackageVersion Include="Scalar.AspNetCore" Version="2.21.0" />
+    <PackageVersion Include="Riok.Mapperly" Version="4.3.1" />
+    <PackageVersion Include="Microsoft.CodeAnalysis.BannedApiAnalyzers" Version="5.6.0" />
+    <PackageVersion Include="xunit.v3" Version="4.0.3" />
+    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
+    <PackageVersion Include="Microsoft.AspNetCore.Mvc.Testing" Version="10.0.15" />
+    <PackageVersion Include="Microsoft.Extensions.TimeProvider.Testing" Version="10.11.0" />
+    <PackageVersion Include="NetArchTest.eNhancedEdition" Version="1.4.5" />
+  </ItemGroup>
+</Project>
diff --git a/Dockerfile b/Dockerfile
new file mode 100644
index 0000000..0cca21d
--- /dev/null
+++ b/Dockerfile
@@ -0,0 +1,25 @@
+# 1. Angular build (Node major from .nvmrc)
+FROM node:24-bookworm-slim AS web
+WORKDIR /web
+COPY src/Aries.Bookings.Web/package*.json ./
+RUN npm ci
+COPY src/Aries.Bookings.Web/ ./
+RUN npm run build
+
+# 2. .NET publish
+FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
+WORKDIR /src
+COPY global.json Aries.Bookings.sln Directory.*.props BannedSymbols.txt ./
+COPY src/ src/
+RUN dotnet publish src/Aries.Bookings.Api -c Release -o /app -p:PublishReadyToRun=true -r linux-x64 --self-contained false
+COPY --from=web /web/dist/aries-bookings-web/browser /app/wwwroot
+
+# 3. Runtime (tzdata from -extra: the rules convert to Europe/London in code)
+FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra
+WORKDIR /app
+COPY --from=api /app ./
+ENV ASPNETCORE_HTTP_PORTS=10000 \
+    DOTNET_gcServer=0 \
+    TZ=Etc/UTC
+EXPOSE 10000
+ENTRYPOINT ["dotnet", "Aries.Bookings.Api.dll"]
diff --git a/docker-compose.yml b/docker-compose.yml
new file mode 100644
index 0000000..4f7b521
--- /dev/null
+++ b/docker-compose.yml
@@ -0,0 +1,36 @@
+# docker compose up --build (deployment C18). Values come from .env (git-ignored); copy .env.example to .env first.
+services:
+  db:
+    image: postgres:17
+    environment:
+      POSTGRES_USER: ${POSTGRES_USER:?set POSTGRES_USER in .env}
+      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:?set POSTGRES_PASSWORD in .env}
+      POSTGRES_DB: ${POSTGRES_DB:?set POSTGRES_DB in .env}
+    volumes:
+      - pgdata:/var/lib/postgresql/data
+    ports:
+      - "5432:5432"
+    healthcheck:
+      test: ["CMD-SHELL", "pg_isready -U $${POSTGRES_USER} -d $${POSTGRES_DB}"]
+      interval: 5s
+      timeout: 5s
+      retries: 10
+
+  app:
+    build: .
+    depends_on:
+      db:
+        condition: service_healthy
+    ports:
+      - "8080:10000"
+    environment:
+      ConnectionStrings__Bookings: Host=db;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}
+      ConnectionStrings__Migrations: Host=db;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}
+      Auth__SigningKey: ${Auth__SigningKey:?set Auth__SigningKey in .env (32+ characters)}
+      Seed__Enabled: "true"
+      Seed__DemoPassword: ${Seed__DemoPassword:?set Seed__DemoPassword in .env}
+      Demo__PickerEnabled: "true"
+      OpenAI__ApiKey: ${OpenAI__ApiKey:-}
+
+volumes:
+  pgdata:
diff --git a/docs/plans/build.dag.yaml b/docs/plans/build.dag.yaml
index 49b27fd..c1fffd7 100644
--- a/docs/plans/build.dag.yaml
+++ b/docs/plans/build.dag.yaml
@@ -100,8 +100,8 @@ nodes:
   parallel_safe: true
   migrations: true
   budget: 3h
-  status: pending
-  attempts: 0
+  status: in_progress
+  attempts: 1
   signed_off: null
   cut: []
   acceptance: ['the seams before any feature: four layers, the ports in Services, internal Persistence records and mappers,
diff --git a/docs/trace/F2/findings/1-evidence.md b/docs/trace/F2/findings/1-evidence.md
new file mode 100644
index 0000000..30ce07b
--- /dev/null
+++ b/docs/trace/F2/findings/1-evidence.md
@@ -0,0 +1,44 @@
+# F2 finding 1 · evidence
+
+Step: red-api · gate: "each new test … every one fails (no `Pass` in its report)" (/feature 2a) · HEAD 44b4585
+with the api-tester's red work uncommitted on top. Same step failed mechanically twice, so behavioural (FAIL-1).
+
+## Round 1 (prompt docs/trace/F2/prompts/01-api-tester.md)
+
+`dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml …` · exit 2 · 16 tests, 6 fail,
+10 pass: A1, A2, A3, A4, A5, A6, A8, A10, A12, RuleCoverageTests.Every_tested_rule_id_exists_in_requirements.
+Domain 9/9, Services 16/16, Api 69/69 fail.
+
+## Round 2 (prompt docs/trace/F2/prompts/02-api-tester.md, B1 with the raw output)
+
+Same command · exit 2 · 16 tests, 11 fail, 5 pass:
+
+```text
+PASS LayerTests.A1_Domain_depends_on_no_framework_or_other_Aries_assembly
+PASS LayerTests.A2_Services_depends_on_no_EF_Core_AspNetCore_Npgsql_OpenAI_Persistence_or_Api
+PASS LayerTests.A8_Domain_entities_have_no_public_setters_and_no_hidden_parameterless_constructor
+PASS LayerTests.A12_Every_IService_method_that_is_not_a_read_or_sign_in_takes_Actor_first
+PASS RuleCoverageTests.Every_tested_rule_id_exists_in_requirements
+```
+
+The api-tester's notes on the five (round 2 reply, verbatim in part):
+- A1, A2, A8: "The only way to make A1 fail is to give Domain an outward dependency, which breaks the architecture
+  it guards" (testing C7).
+- A12: "honestly vacuous in F2: every I*Service method is Get*, List* or SignIn* … The only F2 candidate is
+  IIdempotencyService, which architecture C16 and C17 place in F2, but docs/plans/build.plan.md puts API-5 on F3."
+- Every_tested_rule_id_exists_in_requirements: "testing C8 item 5 calls it a 'typo guard, any priority' … It can
+  only fail on a misspelled Rule trait."
+- Contract conflict: "architecture C14 says each architecture test carries [Trait(\"Rule\", \"ARCH-n\")], but
+  testing C7 says [Trait(\"Arch\", \"A1\")] (not Rule)."
+
+## Contract lines
+
+- docs/contracts/testing.md C2: "A new rule-traited test that **passes at red** is a finding: it proves nothing."
+  The five passing tests carry `Trait("Arch", …)` or no trait, not `Rule`.
+- /feature 2a gate: every new test fails, with no `Pass` in its report; no exception for guards.
+
+## Also open, not this finding
+
+- REQUEST 1 (tests/rule-coverage.pending.txt and exempt.txt missing) is with David.
+- `dotnet test` exits 35 on this SDK (MTP handshake mismatch); gates run the test apps with `dotnet run`; the
+  skill's `--report-xunit` flag does not exist in xunit.v3 4.0.3 (`--report-xunit-xml` does).
diff --git a/docs/trace/F2/findings/1.json b/docs/trace/F2/findings/1.json
new file mode 100644
index 0000000..01f4dd6
--- /dev/null
+++ b/docs/trace/F2/findings/1.json
@@ -0,0 +1,75 @@
+{
+  "schema_version": 1,
+  "id": "F2/1",
+  "node": "F2",
+  "k": 1,
+  "rules": [
+    "USER-2",
+    "API-1",
+    "API-2",
+    "API-3",
+    "DATA-1"
+  ],
+  "status": "fixed",
+  "source": "gate",
+  "source_ref": "red-api 2a gate, rounds 1 and 2 (prompts 01-api-tester, 02-api-tester); evidence docs/trace/F2/findings/1-evidence.md",
+  "what_failed": "Expected every new test to fail at red with no Pass in its report. After two api-tester rounds, the Architecture.Tests run still shows 5 of 16 passing on the stubs: A1, A2, A8, A12 and RuleCoverageTests.Every_tested_rule_id_exists_in_requirements. All Domain (9), Services (16) and Api (69) tests fail as they should.",
+  "root_cause": "The /feature 2a gate at .claude/skills/feature/SKILL.md:69 says 'every one fails (no Pass in its report)' for every new test, and it has no carve-out for guard tests. The contracts make no such demand. testing C3 at docs/contracts/testing.md:56 makes a passing test a finding only for a new RULE-TRAITED test. tdd at .claude/skills/tdd/SKILL.md:27 scopes it the same way ('A new rule test that passes at red'). The architecture tests carry Trait(\"Arch\", ...), not Rule, per testing C7 at docs/contracts/testing.md:145 (tests/Aries.Bookings.Architecture.Tests/LayerTests.cs:83, 94, 228, 340). The coverage typo guard has no trait at all (tests/Aries.Bookings.Architecture.Tests/RuleCoverageTests.cs:81-89). These are guards on structure, and throwing stubs are allowed to supply structure: testing C3 at docs/contracts/testing.md:58 allows 'type headers, member signatures'. So on stubs that follow the architecture, the guards pass by design. A1 and A2 (LayerTests.cs:84-111) can only fail if Domain or Services gains an outward reference, which breaks what they guard. A8 (LayerTests.cs:229-253) can only fail if an entity gains a public setter. A12 (LayerTests.cs:341-359) has no non-exempt method to check in F2, because every I*Service method is Get*/List*/SignIn* (src/Aries.Bookings.Services/IUserService.cs:8, IResourceService.cs:8, IAuthService.cs:8,10). The typo guard (RuleCoverageTests.cs:86) can only fail on a misspelt Rule trait. The gate also contradicts the node's own acceptance line, 'architecture tests A1-A12 green' (docs/trace/F2/prompts/01-api-tester.md:19). The api-tester agent file repeats the over-broad demand at .claude/agents/api-tester.md:50 ('Every new test must fail on an assertion'), and brief 01 echoes it at docs/trace/F2/prompts/01-api-tester.md:45. The tests themselves are not weak: each asserts that its target set is not empty (LayerTests.cs:10, 31-39), and making them fail would mean breaking the architecture or weakening the stubs. Also: a contract conflict on the architecture-test trait. docs/contracts/architecture.md:213 (C14) says each test 'carries [Trait(\"Rule\", \"ARCH-n\")]', while docs/contracts/testing.md:145 (C7) says Trait(\"Arch\", \"A1\") 'not Rule, so the coverage check ignores them'. Following C14 would trip the typo guard at RuleCoverageTests.cs:86 and turn every green-by-design guard into a C3 finding. This needs its own spec finding. Also: A12 is vacuous in F2 because docs/contracts/architecture.md:270-271 (C17) puts the idempotency filter (IIdempotencyService, C16) in F2, but docs/plans/build.plan.md:26 puts API-5 on F3, so no Actor-first write method exists to check. This is a plan/contract conflict for David.",
+  "root_cause_kind": "harness",
+  "root_cause_key": "red-gate-demands-guard-tests-fail",
+  "layer": "harness",
+  "files": [
+    ".claude/skills/feature/SKILL.md:69",
+    ".claude/agents/api-tester.md:50",
+    ".claude/skills/tdd/SKILL.md:27",
+    "docs/contracts/testing.md:56",
+    "docs/contracts/testing.md:58",
+    "docs/contracts/testing.md:145",
+    "docs/contracts/architecture.md:213",
+    "docs/contracts/architecture.md:270",
+    "docs/plans/build.plan.md:26",
+    "docs/trace/F2/prompts/01-api-tester.md:19",
+    "docs/trace/F2/prompts/01-api-tester.md:45",
+    "tests/Aries.Bookings.Architecture.Tests/LayerTests.cs:84",
+    "tests/Aries.Bookings.Architecture.Tests/LayerTests.cs:95",
+    "tests/Aries.Bookings.Architecture.Tests/LayerTests.cs:229",
+    "tests/Aries.Bookings.Architecture.Tests/LayerTests.cs:341",
+    "tests/Aries.Bookings.Architecture.Tests/RuleCoverageTests.cs:82",
+    "src/Aries.Bookings.Services/IAuthService.cs:8"
+  ],
+  "proposed_fix": "Make the change through /harness-change. In .claude/skills/feature/SKILL.md step 2a, apply 'every one fails (no Pass)' only to new tests that carry a Rule trait, matching testing C3 and tdd. Name the guard tests explicitly: Architecture.Tests tests traited Arch, and the untraited rule-coverage and RuleIds checks. At red they must compile and run, and they may pass. The orchestrator lists each passing guard by name in the red commit body as a guard that passes on stubs that follow the architecture. A failing guard at red is allowed only when green will fix it (for example A5 to A7 and A9 to A11 before the seams exist). At gate 2 every guard must pass. Make the same change in .claude/agents/api-tester.md step 7: 'every new rule-traited test must fail; an Arch guard or the typo guard that can only fail by breaking what it guards may pass, one line per guard in notes, citing testing C7 or C8'. Keep the rule-traited demand exactly as strict as it is now. Do not change any test: A1, A2, A8, A12 and the typo guard stay as written.",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F2-1.1",
+      "rule_id": "USER-2",
+      "effect": "tightens",
+      "given": "the F2 red work at HEAD 44b4585 plus the uncommitted tests, where every Rule-traited test (USER-2, API-1, API-2, API-3, DATA-1) fails on the throwing stubs",
+      "when": "the orchestrator runs the revised 2a gate over Domain.Tests, Services.Tests, Api.Tests and Architecture.Tests",
+      "then": "the gate still fails if any one Rule-traited test reports Pass, and sends that test back to the api-tester once (B1). The rule-traited demand is no looser than before",
+      "testable": false,
+      "untestable_reason": "The 2a gate is prose in .claude/skills/feature/SKILL.md that the orchestrator carries out. No hook or script implements it, so no failing test can be written against it at HEAD. The proof is to rerun the gate after the /harness-change."
+    },
+    {
+      "id": "F2-1.2",
+      "rule_id": "API-1",
+      "effect": "changes",
+      "given": "the same red work, where A1, A2, A8, A12 (Trait Arch) and RuleCoverageTests.Every_tested_rule_id_exists_in_requirements (no trait) pass on stubs that follow architecture C1, C2 and C14",
+      "when": "the revised 2a gate runs",
+      "then": "the gate passes on these five. The red commit body names each one as a guard that passes on stubs that follow the architecture. At gate 2 (after green) all of A1-A12 and the coverage checks must pass",
+      "testable": false,
+      "untestable_reason": "This changes how the orchestrator applies a prose gate in a skill file, not code. It is checked by rerunning /feature F2 step 2a after the /harness-change David approves."
+    }
+  ],
+  "brief_fix": null,
+  "spec_fix": null,
+  "tags": [
+    "harness",
+    "red-gate",
+    "tdd",
+    "architecture-tests",
+    "rule-coverage",
+    "api-1"
+  ],
+  "lesson": "Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit."
+}
diff --git a/docs/trace/F2/gates.log b/docs/trace/F2/gates.log
new file mode 100644
index 0000000..42b6e9b
--- /dev/null
+++ b/docs/trace/F2/gates.log
@@ -0,0 +1,43 @@
+2026-11-18T01:29:54Z · red-scope · node .claude/hooks/lib/roles.mjs check api-tester · exit 0 · HEAD 44b4585
+2026-11-18T01:29:54Z · red-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 44b4585
+2026-11-18T01:29:54Z · red-run · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml (dotnet test exits 35 on an MTP handshake mismatch) · exit 2 · 9/9 fail · HEAD 44b4585
+2026-11-18T01:29:54Z · red-run · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml · exit 2 · 16/16 fail · HEAD 44b4585
+2026-11-18T01:29:54Z · red-run · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml · exit 2 · 6/16 fail, 10 pass · FAIL · HEAD 44b4585
+2026-11-18T01:29:54Z · red-run · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml · exit 2 · 69/69 fail · HEAD 44b4585
+2026-11-18T01:29:54Z · red-gate · grep Trait("Rule", "<ID>") in tests for USER-2 API-1 API-2 API-3 DATA-1 · all five found · HEAD 44b4585
+2026-11-18T01:34:38Z · red-run · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml (round 2) · exit 2 · 11/16 fail, 5 pass (A1, A2, A8, A12, Every_tested_rule_id_exists_in_requirements) · FAIL, second mechanical failure, FAIL-1 · HEAD 44b4585
+2026-11-18T11:15:19Z · red-run · dotnet run --project tests/Aries.Bookings.{Domain,Services,Architecture,Api}.Tests -- --report-xunit-xml (revised 2a gate, harness 8933de5) · exit 2 each · Domain 9/9, Services 16/16, Api 69/69 fail; Architecture 9/16 fail, 7 guards pass, 0 Rule-traited pass · PASS · HEAD 0f476e1
+2026-11-18T11:15:19Z · red-gate · grep Trait("Rule", "<ID>") in tests for USER-2 API-1 API-2 API-3 DATA-1 · all five found · PASS · HEAD 0f476e1
+2026-11-18T11:45:35Z · green-scope · node .claude/hooks/lib/roles.mjs check api-builder · exit 0 · HEAD 367d220
+2026-11-18T11:45:35Z · green-build · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · NotImplementedException in src 0 · HEAD 367d220
+2026-11-18T11:45:35Z · green-tests · dotnet run --project tests/Aries.Bookings.{Services,Api}.Tests -- --filter-trait Rule=<ID> per rule · USER-2 15+29, API-1 5, API-2 11, API-3 12, DATA-1 6 · all pass (Services exit 8 = no tests for that rule) · PASS · HEAD 367d220
+2026-11-18T11:47:10Z · green-commit · git commit (pre-commit privacy scan) · exit 1 · a local database credential in appsettings.Development.json and BookingsDbContextFactory.cs · HEAD 367d220
+2026-11-18T12:12:54Z · green-r2-scope · builder round 2 (prompt 05, David: "we dont want any password ending up in github"): 4 files; stop hook G1 named orchestrator files · checked by hand · HEAD 367d220
+2026-11-18T12:12:54Z · green-r2-suite · dotnet build -warnaserror exit 0; dotnet format --verify-no-changes exit 0; dotnet run Domain 9/9, Services 16/16, Architecture 16/16, Api 69/69 · PASS · HEAD 367d220
+2026-11-18T12:12:54Z · web-lockfile · npm ci in node:24 (Linux) on the regenerated lockfile exit 0 (old lockfile: EUSAGE, 19 platform bindings missing); Windows npm ci, build, lint, test exit 0 · PASS · HEAD 367d220
+2026-11-18T12:15:57Z · refactor · scope ok; dotnet build -warnaserror exit 0; format exit 0; Domain 9/9, Services 16/16, Architecture 16/16, Api 69/69 · PASS · HEAD a947677
+2026-11-18T12:16:26Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 6c425d9
+2026-11-18T12:16:36Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 6c425d9
+2026-11-18T12:16:41Z · g1 · npm run lint (node@24) · exit 0 · HEAD 6c425d9
+2026-11-18T12:16:46Z · g1 · npm run build (node@24) · exit 0 · HEAD 6c425d9
+2026-11-18T12:16:49Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 9/ total: 9) · exit 0 · HEAD 6c425d9
+2026-11-18T12:16:53Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 16/ total: 16) · exit 0 · HEAD 6c425d9
+2026-11-18T12:16:58Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 16/ total: 16) · exit 0 · HEAD 6c425d9
+2026-11-18T12:17:01Z · g2 · npm test -- --reporters=json (node@24) · exit 1 · HEAD 6c425d9
+2026-11-18T12:17:14Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 69/ total: 69) · exit 0 · HEAD 6c425d9
+2026-11-18T12:17:14Z · g4 · rule traits in artifacts/test-results/*.xml, none Fail · exit 0 · HEAD 6c425d9
+2026-11-18T12:17:14Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 1 · HEAD 6c425d9
+2026-11-18T12:24:00Z · g2 · npm test -- --reporters=default --reporters=json --output-file=../../artifacts/test-results/web.json (node@24; first run used --outputFile, my typo) · exit 0 · HEAD 6c425d9
+2026-11-18T12:24:00Z · g5 · scripts/test-ratchet.mjs missing (never built in F0) · no result = FAIL · HEAD 6c425d9
+2026-11-18T12:24:00Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results (written by the orchestrator per testing C10a) · exit 0 · USER-2 44, API-1 5, API-2 11, API-3 12, DATA-1 6 · HEAD 6c425d9
+2026-11-18T12:18:22Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 415b737
+2026-11-18T12:18:32Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 415b737
+2026-11-18T12:18:37Z · g1 · npm run lint (node@24) · exit 0 · HEAD 415b737
+2026-11-18T12:19:22Z · g1 · npm run build (node@24) · exit 0 · HEAD 415b737
+2026-11-18T12:19:26Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 9/ total: 9) · exit 0 · HEAD 415b737
+2026-11-18T12:19:30Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 16/ total: 16) · exit 0 · HEAD 415b737
+2026-11-18T12:19:34Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 16/ total: 16) · exit 0 · HEAD 415b737
+2026-11-18T12:19:40Z · g2 · npm test -- --reporters=json (node@24) · exit 0 · HEAD 415b737
+2026-11-18T12:19:53Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 69/ total: 69) · exit 0 · HEAD 415b737
+2026-11-18T12:19:54Z · g4 · rule traits in artifacts/test-results/*.xml, none Fail · exit 0 · HEAD 415b737
+2026-11-18T12:19:54Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 415b737
diff --git a/docs/trace/F2/prompts/01-api-tester.md b/docs/trace/F2/prompts/01-api-tester.md
new file mode 100644
index 0000000..a29f3d7
--- /dev/null
+++ b/docs/trace/F2/prompts/01-api-tester.md
@@ -0,0 +1,52 @@
+# 01 · api-tester · F2 · red-api · round 1
+
+Node: F2 · Skeleton deployed and working
+Worktree: .claude/worktrees/F2 (HEAD 16741fb)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
+| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
+| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
+| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |
+
+## Acceptance
+
+- The seams before any feature: four layers, the ports in Services, internal Persistence records and mappers, Result,
+  RuleViolation and problem details, architecture tests A1–A12 green.
+- CI green on main, render.yaml on branch live, released to live on Render + Neon.
+- On the live URL: demo-picker sign-in as Admin and as Member, list the seeded resources.
+- `/health` answers 200 without touching the database.
+- Deployment C20 proofs pass, #9 included (the orchestrator and David run these at release; not tests).
+
+## Task
+
+Red on the API side for F2, following docs/contracts/testing.md (C1–C8, C10) and the skeleton scope in
+docs/contracts/architecture.md C17, api-contract C8's routes marked [F2], data-model (the F2 migration's first
+tables, users and resources, and the demo seed, C10) and deployment C10/C11 for `/health`.
+
+- **Domain.Tests:** `Result` / `RuleViolation` / `ViolationKind` behaviour (architecture C3) at their boundaries;
+  `TestClock` and builders per testing C2.
+- **Services.Tests:** the F2 use cases (sign-in with a password, demo sign-in for seeded demo users only, current
+  user, list resources with members never seeing retired ones) against hand-written fake ports.
+- **Api.Tests** (real Postgres via Testcontainers, testing C5, C6): `POST /api/sessions`, `GET /api/demo-accounts`,
+  `POST /api/demo-sessions`, `GET /api/me`, `GET /api/resources` (each success and each listed failure: 400, 401,
+  403, 404, 429 where the contract lists it); problem-details shape with `ruleId` and `traceId` (API-2); unknown
+  fields and bad enums give 400 (API-3); `/health` 200 without the database; the OpenAPI document published
+  (API-1); migrations applied at start and `btree_gist` present (DATA-1); every `/api/...` response carries
+  `Cache-Control: no-store`.
+- **Architecture.Tests:** A1–A12 (architecture C14) and the rule-coverage check (testing C8).
+- **Postman:** the node's folder `F2 skeleton` per docs/contracts/e2e.md, request names starting with the rule ID.
+- Throwing stubs (`NotImplementedException`) only where a test needs a type to compile; no behaviour.
+- Every rule test carries `[Trait("Rule", "<ID>")]` for USER-2, API-1, API-2, API-3 and DATA-1.
+- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; each new test must fail on the stubs.
+- The orchestrator owns csproj, props and package files: a package or reference you need is a `requests[]` item.
+
+## Lessons from earlier features
+
+- none (F2 is the first /feature node).
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F2/prompts/02-api-tester.md b/docs/trace/F2/prompts/02-api-tester.md
new file mode 100644
index 0000000..64c6d13
--- /dev/null
+++ b/docs/trace/F2/prompts/02-api-tester.md
@@ -0,0 +1,57 @@
+# 02 · api-tester · F2 · red-api · round 2
+
+Node: F2 · Skeleton deployed and working
+Worktree: .claude/worktrees/F2 (HEAD 44b4585, your red work uncommitted on top)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
+| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
+| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
+| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |
+
+## Acceptance
+
+As in prompt 01 (docs/trace/F2/prompts/01-api-tester.md).
+
+## Task
+
+The red gate failed mechanically (B1). The gate is: every new test fails on the stubs, with no `Pass` in its report.
+Run by the orchestrator: `dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml
+--report-xunit-xml-filename Architecture.xml --results-directory artifacts/red` (exit 2; `dotnet test` crashes on
+this SDK with an MTP handshake mismatch, exit 35, so use `dotnet run`). Raw result, 16 tests, 10 pass:
+
+```text
+PASS Aries.Bookings.Architecture.Tests.RuleCoverageTests.Every_tested_rule_id_exists_in_requirements
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A4_No_src_assembly_references_a_test_package
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A2_Services_depends_on_no_EF_Core_AspNetCore_Npgsql_OpenAI_Persistence_or_Api
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A8_Domain_entities_have_no_public_setters_and_no_hidden_parameterless_constructor
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A6_No_Api_type_depends_on_a_Services_port
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A5_No_Api_type_except_Program_depends_on_Persistence_or_EF_Core
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A3_Persistence_depends_on_no_AspNetCore_or_Api
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A10_Domain_Restore_factories_are_called_only_from_Persistence
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A1_Domain_depends_on_no_framework_or_other_Aries_assembly
+PASS Aries.Bookings.Architecture.Tests.LayerTests.A12_Every_IService_method_that_is_not_a_read_or_sign_in_takes_Actor_first
+failed RuleIdsTests.RuleIds_Order_is_every_requirements_rule_id_in_document_order
+failed RuleCoverageTests.No_pending_rule_already_has_a_test
+failed RuleCoverageTests.Every_MUST_and_SHOULD_rule_has_a_test_unless_pending_or_exempt
+failed LayerTests.A11_IAuditLog_declares_exactly_one_method_Add
+failed LayerTests.A9_Persistence_records_and_repositories_are_internal_and_configurations_target_no_Domain_type
+failed LayerTests.A7_Controllers_are_sealed_ControllerBase_named_Controller_with_no_Domain_type_in_public_signatures
+```
+
+Domain 9/9, Services 16/16 and Api 69/69 fail; nothing to change there.
+
+For each of the 10 passing tests, either make it fail on the stubs for a reason green removes (an assertion green
+will satisfy), or, if it can only fail by breaking the architecture it guards, leave it and say so in `notes`, one
+line per test, citing the contract line (testing C2, C7, C8) that you rely on. Do not weaken any test to make it
+fail. Your requests[] item for the coverage files is with David; do not repeat it.
+
+## Lessons from earlier features
+
+- none (F2 is the first /feature node).
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F2/prompts/03-investigator.md b/docs/trace/F2/prompts/03-investigator.md
new file mode 100644
index 0000000..0a3122c
--- /dev/null
+++ b/docs/trace/F2/prompts/03-investigator.md
@@ -0,0 +1,27 @@
+# 03 · investigator · F2 · fail-1 · round 1
+
+Node: F2 · Skeleton deployed and working
+Worktree: .claude/worktrees/F2 (HEAD 44b4585, the api-tester's red work uncommitted on top)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
+| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
+| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
+| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |
+
+## Task
+
+Evidence: docs/trace/F2/findings/1-evidence.md. Prompts so far: docs/trace/F2/prompts/ (01, 02 to the
+api-tester). Earlier findings with root_cause_keys: none in F2; F1's are docs/trace/F1/findings/*.json.
+
+The red gate failed twice: five architecture tests (A1, A2, A8, A12 and the coverage typo guard) pass on the
+stubs. Find the root cause of the gate failure: is it the tests (`test`), the dispatch prompts (`brief`), the
+contracts (`spec`), or the /feature gate itself (`harness`)? The evidence also names a contract conflict
+(architecture C14 vs testing C7 on the architecture-test trait). If it is a second, distinct cause, say so in
+notes. Write the finding as your agent file says.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F2/prompts/04-api-builder.md b/docs/trace/F2/prompts/04-api-builder.md
new file mode 100644
index 0000000..9992d02
--- /dev/null
+++ b/docs/trace/F2/prompts/04-api-builder.md
@@ -0,0 +1,66 @@
+# 04 · api-builder · F2 · green-api · round 1
+
+Node: F2 · Skeleton deployed and working
+Worktree: .claude/worktrees/F2 (HEAD f1a94ae)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
+| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
+| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
+| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |
+
+## Acceptance
+
+- The seams before any feature: four layers, the ports in Services, internal Persistence records and mappers, Result,
+  RuleViolation and problem details, architecture tests A1–A12 green.
+- CI green on main, render.yaml on branch live, released to live on Render + Neon.
+- On the live URL: demo-picker sign-in as Admin and as Member, list the seeded resources.
+- `/health` answers 200 without touching the database.
+- Deployment C20 proofs pass, #9 included (the orchestrator and David run these at release; not tests).
+
+## Task
+
+Green on the API side for F2, outside-in in one dispatch: domain → services → persistence → api, per
+docs/contracts/architecture.md (C1–C17, C17 is F2's scope), api-contract (C1–C8, routes marked [F2]), data-model
+(the first migration: `btree_gist`, users, resources, resource types, idempotency_keys, the demo seed C10),
+deployment (C2 Dockerfile, `.dockerignore`, `render.yaml`, `.github/workflows/ci.yml`, `docker-compose.yml`, C10/C11
+`/health` and `/health/ready`) and testing C5 for the test host settings.
+
+Make every test in red commit f1a94ae pass, and replace every `NotImplementedException` in `src/`. The failing tests
+are listed in that commit's body (`git show -s f1a94ae`): Domain.Tests 9, Services.Tests 16, Api.Tests 69,
+Architecture.Tests A3–A7, A9–A11, RuleIds. The seven guards that pass now must still pass.
+
+Run tests with `dotnet run --project tests/<project> -- --filter-trait "Rule=<ID>"` (or `--filter-class`):
+`dotnet test` exits 35 on this SDK (MTP handshake mismatch). Api.Tests need Docker (it is up).
+
+The api-tester's red notes, for you to check against the tests, not to take on trust:
+- The test host runs in environment `Testing`; ProblemDetailsTests adds a test-only ProbeController through
+  `AddApplicationPart`, so the app must call `AddControllers` and `MapControllers`; ProblemCatalog needs a title for
+  CON-1, CON-4 and BOOK-1 (or a fallback).
+- Sign-in rate limits are partitioned per client IP and must work under TestServer, where `RemoteIpAddress` may be
+  null.
+- Tokens are issued on the FakeTimeProvider (2026-11-24T09:00Z): JWT lifetime validation uses the injected
+  `TimeProvider`; `expiresAt` is written with a `Z`.
+- `/health` is 200 `{status:"ok"}` while `ConnectionStrings:Bookings` is unreachable; `/health/ready` is 503 then;
+  start-up migrations use `ConnectionStrings:Migrations`.
+- Tests resolve `IPasswordHasher` from DI to hash test passwords.
+
+Known open questions you do not decide: `IIdempotencyService` (architecture C16/C17 in F2 vs API-5 planned on F3);
+build only what the tests and C17 require, and say in `notes[]` what you built for it. The architecture C14 vs
+testing C7 trait conflict stays as the tests have it (`Trait("Arch", …)`).
+
+Packages, csproj and props are the orchestrator's: a package, project reference or tool you need (for example
+`dotnet-ef` for the migration) is a `requests[]` item. No secret in any file; the OpenAI key is not F2's.
+
+List refactor candidates in your JSON if you see any.
+
+## Lessons from earlier features
+
+- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect
+  them to pass on stubs that follow the architecture, and name them in the red commit.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F2/prompts/05-api-builder.md b/docs/trace/F2/prompts/05-api-builder.md
new file mode 100644
index 0000000..c13f225
--- /dev/null
+++ b/docs/trace/F2/prompts/05-api-builder.md
@@ -0,0 +1,51 @@
+# 05 · api-builder · F2 · green-api · round 2
+
+Node: F2 · Skeleton deployed and working
+Worktree: .claude/worktrees/F2 (HEAD 367d220; your green work is staged, not committed: the pre-commit privacy scan
+rejected it)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
+| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
+| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
+| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |
+
+## Acceptance
+
+As in prompt 04 (docs/trace/F2/prompts/04-api-builder.md).
+
+## Task
+
+David ruled on your REQUEST for a privacy allow line, verbatim: "we dont want any password ending up in github im
+leaning towards c", where c was: read the local values from configuration so no credential string is in the repo.
+This overrides deployment C14/C18's committed `aries`/`aries` (a spec fix to follow; not yours).
+
+1. `src/Aries.Bookings.Api/appsettings.Development.json`: no connection-string password, no `Auth:SigningKey`
+   value, no `Seed:DemoPassword` value. They come from `dotnet user-secrets` (the Api has its `UserSecretsId`) or
+   environment variables. Keep non-secret settings (`Seed:Enabled`, `Demo:PickerEnabled`). When a required value is
+   missing at start, the app refuses with a message naming the setting (never its value).
+2. `src/Aries.Bookings.Persistence/BookingsDbContextFactory.cs`: no literal connection string. Read
+   `ConnectionStrings__Migrations` (environment) and fail with a message naming it when unset.
+3. `.github/workflows/ci.yml`: no fixed `POSTGRES_PASSWORD`. If the CI jobs need a database only through
+   Testcontainers (Api.Tests), drop the service; otherwise generate a per-run value in the job, never a literal.
+4. Do not change any test. Test-only values in `tests/` (made-up user passwords, `ApiFactory.TestSigningKey`) stay;
+   David has not ruled on them.
+5. Re-run: `dotnet build Aries.Bookings.sln -warnaserror`, all four test projects with `dotnet run --project …`
+   (`dotnet test` exits 35), `dotnet format --verify-no-changes`, and the privacy scan over your files with the deny
+   patterns of `.claude/hooks/privacy.txt`.
+
+The orchestrator wrote `docker-compose.yml`, `.env.example` (values empty), the `.env` line in `.gitignore` and
+`dotnet-tools.json` (dotnet-ef 10.0.15; it sits at the repo root, not `.config/`): leave them. Compose passes
+`ConnectionStrings__Bookings`, `ConnectionStrings__Migrations`, `Auth__SigningKey`, `Seed__DemoPassword` and
+`OpenAI__ApiKey` as environment variables; your names must match. Update ci.yml if it names `.config/`.
+
+## Lessons from earlier features
+
+- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect
+  them to pass on stubs that follow the architecture, and name them in the red commit.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F2/prompts/06-api-builder.md b/docs/trace/F2/prompts/06-api-builder.md
new file mode 100644
index 0000000..1b36bcf
--- /dev/null
+++ b/docs/trace/F2/prompts/06-api-builder.md
@@ -0,0 +1,37 @@
+# 06 · api-builder · F2 · refactor · round 1
+
+Node: F2 · Skeleton deployed and working
+Worktree: .claude/worktrees/F2 (HEAD adcd5fe)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
+| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
+| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
+| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |
+
+## Acceptance
+
+As in prompt 04 (docs/trace/F2/prompts/04-api-builder.md).
+
+## Task
+
+Refactor step for your green (b5b00f2). Your candidates were:
+1. `AuthServiceCollectionExtensions.AddAuth` also registers the Demo and Seed options; move them to `Configuration/`.
+2. `ProblemCatalog.RuleProblem` hard-codes USER-2 (when a second 401/403 rule appears).
+3. `StrictQueryFilter` handles only simple `[FromQuery]` parameters (when a complex query type appears).
+4. The three repositories repeat the `ToDomain` projection (on the third use with a different shape).
+
+Do 1 now. 2–4 each name a trigger that has not happened in F2: leave them, and do not add code for a future node.
+Behaviour does not change and no test changes. Then `dotnet build Aries.Bookings.sln -warnaserror`, `dotnet format
+--verify-no-changes`, and all four test projects with `dotnet run --project …` must pass.
+
+## Lessons from earlier features
+
+- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect
+  them to pass on stubs that follow the architecture, and name them in the red commit.
+
+## Reply: one JSON object as your agent file says
diff --git a/dotnet-tools.json b/dotnet-tools.json
new file mode 100644
index 0000000..d636ded
--- /dev/null
+++ b/dotnet-tools.json
@@ -0,0 +1,13 @@
+{
+  "version": 1,
+  "isRoot": true,
+  "tools": {
+    "dotnet-ef": {
+      "version": "10.0.15",
+      "commands": [
+        "dotnet-ef"
+      ],
+      "rollForward": false
+    }
+  }
+}
\ No newline at end of file
diff --git a/global.json b/global.json
new file mode 100644
index 0000000..328d92a
--- /dev/null
+++ b/global.json
@@ -0,0 +1 @@
+{ "sdk": { "version": "10.0.402", "rollForward": "latestFeature" }, "test": { "runner": "Microsoft.Testing.Platform" } }
diff --git a/render.yaml b/render.yaml
new file mode 100644
index 0000000..541bd86
--- /dev/null
+++ b/render.yaml
@@ -0,0 +1,28 @@
+services:
+  - type: web
+    name: aries-bookings
+    runtime: docker
+    plan: free
+    region: frankfurt
+    branch: live
+    autoDeployTrigger: checksPass
+    dockerfilePath: ./Dockerfile
+    dockerContext: .
+    healthCheckPath: /health
+    envVars:
+      - key: ASPNETCORE_ENVIRONMENT
+        value: Production
+      - key: Seed__Enabled
+        value: "true"
+      - key: Demo__PickerEnabled
+        value: "true"
+      - key: ConnectionStrings__Bookings
+        sync: false
+      - key: ConnectionStrings__Migrations
+        sync: false
+      - key: OpenAI__ApiKey
+        sync: false
+      - key: Seed__DemoPassword
+        sync: false
+      - key: Auth__SigningKey
+        generateValue: true
diff --git a/scripts/test-ratchet.mjs b/scripts/test-ratchet.mjs
new file mode 100644
index 0000000..d12dd11
--- /dev/null
+++ b/scripts/test-ratchet.mjs
@@ -0,0 +1,113 @@
+// Test ratchet (testing C10a). Usage: node scripts/test-ratchet.mjs <reports folder>
+// Counts passed tests per rule, compares with main's tests/rule-counts.json, fails on a drop, a deleted test file
+// or a changed snapshot without a ruling, and on pass writes the branch's counts to tests/rule-counts.json.
+import { execFileSync } from 'node:child_process';
+import fs from 'node:fs';
+import path from 'node:path';
+
+const RULE_ID = /^[A-Z][A-Z0-9]*-\d+$/;
+const TITLE_RULE = /^([A-Z][A-Z0-9]*-\d+) · /;
+
+function git(args) {
+  try {
+    return execFileSync('git', args, { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] });
+  } catch {
+    return null;
+  }
+}
+
+function countXunit(xml, counts) {
+  for (const match of xml.matchAll(/<test\b[^>]*>[\s\S]*?<\/test>/g)) {
+    const test = match[0];
+    if (!/\bresult="Pass"/.test(test)) continue;
+    for (const trait of test.matchAll(/<trait name="Rule" value="([^"]+)"/g)) add(counts, trait[1]);
+  }
+}
+
+function countJson(report, counts) {
+  for (const file of report.testResults ?? []) {
+    for (const test of file.assertionResults ?? []) countTitle(test.title ?? test.fullName, test.status, counts);
+  }
+  for (const suite of report.suites ?? []) countPlaywrightSuite(suite, counts);
+}
+
+function countPlaywrightSuite(suite, counts) {
+  for (const spec of suite.specs ?? []) {
+    const passed = (spec.tests ?? []).every(t => (t.results ?? []).some(r => r.status === 'passed'));
+    countTitle(spec.title, passed && (spec.tests ?? []).length > 0 ? 'passed' : 'failed', counts);
+  }
+  for (const child of suite.suites ?? []) countPlaywrightSuite(child, counts);
+}
+
+function countTitle(title, status, counts) {
+  if (status !== 'passed' || typeof title !== 'string') return;
+  const match = title.match(TITLE_RULE);
+  if (match) add(counts, match[1]);
+}
+
+function add(counts, id) {
+  if (RULE_ID.test(id)) counts[id] = (counts[id] ?? 0) + 1;
+}
+
+function readCounts(folder) {
+  const counts = {};
+  for (const name of fs.readdirSync(folder)) {
+    const file = path.join(folder, name);
+    if (name.endsWith('.xml')) countXunit(fs.readFileSync(file, 'utf8'), counts);
+    else if (name.endsWith('.json')) countJson(JSON.parse(fs.readFileSync(file, 'utf8')), counts);
+  }
+  return counts;
+}
+
+function readRulings() {
+  const file = 'tests/ratchet.rulings.txt';
+  if (!fs.existsSync(file)) return new Set();
+  return new Set(fs.readFileSync(file, 'utf8').split(/\r?\n/).map(l => l.split(' · ')[0].trim()).filter(Boolean));
+}
+
+function isTestFile(p) {
+  return (p.startsWith('tests/') && p.endsWith('.cs')) || p.endsWith('.spec.ts') ||
+    (p.startsWith('tests/postman/') && p.endsWith('.json'));
+}
+
+function changedSnapshots() {
+  const out = git(['diff', '--name-status', '--diff-filter=MD', 'main...HEAD']) ?? '';
+  return out.split(/\r?\n/).map(l => l.split('\t')[1]).filter(p => p && /-snapshots\//.test(p));
+}
+
+function screenOf(snapshotPath) {
+  return path.basename(snapshotPath).replace(/\.png$/, '').split('-')[0];
+}
+
+const folder = process.argv[2];
+if (!folder || !fs.existsSync(folder)) {
+  console.error('test-ratchet: usage: node scripts/test-ratchet.mjs <reports folder> (folder missing)');
+  process.exit(2);
+}
+
+const counts = readCounts(folder);
+const floorText = git(['show', 'main:tests/rule-counts.json']);
+const floor = floorText ? JSON.parse(floorText) : {};
+const rulings = readRulings();
+const offenders = [];
+
+for (const [id, min] of Object.entries(floor)) {
+  if ((counts[id] ?? 0) < min && !rulings.has(id)) offenders.push(`${id}: ${counts[id] ?? 0} passed, main has ${min}`);
+}
+const deleted = (git(['diff', '--name-status', '--diff-filter=D', 'main...HEAD']) ?? '')
+  .split(/\r?\n/).map(l => l.split('\t')[1]).filter(p => p && isTestFile(p));
+for (const p of deleted) if (!rulings.has(p)) offenders.push(`${p}: test file deleted`);
+for (const p of changedSnapshots()) {
+  if (!rulings.has(`baseline:${screenOf(p)}`)) offenders.push(`${p}: snapshot changed with no baseline ruling`);
+}
+
+if (offenders.length > 0) {
+  console.error(`test-ratchet: FAIL, ${offenders.length} offender(s)`);
+  for (const o of offenders) console.error(`  ${o}`);
+  process.exit(1);
+}
+
+const sorted = Object.fromEntries(Object.entries(counts).sort(([a], [b]) => a.localeCompare(b)));
+fs.writeFileSync('tests/rule-counts.json', JSON.stringify(sorted, null, 2) + '\n');
+console.log(`test-ratchet: PASS · floor ${floorText ? 'main' : 'none on main (0)'} · ` +
+  Object.entries(sorted).map(([id, n]) => `${id} ${n}`).join(', '));
diff --git a/src/Aries.Bookings.Api/Aries.Bookings.Api.csproj b/src/Aries.Bookings.Api/Aries.Bookings.Api.csproj
new file mode 100644
index 0000000..2dd6a35
--- /dev/null
+++ b/src/Aries.Bookings.Api/Aries.Bookings.Api.csproj
@@ -0,0 +1,17 @@
+<Project Sdk="Microsoft.NET.Sdk.Web">
+  <PropertyGroup>
+    <UserSecretsId>aries-bookings-api</UserSecretsId>
+  </PropertyGroup>
+  <ItemGroup>
+    <ProjectReference Include="..\Aries.Bookings.Services\Aries.Bookings.Services.csproj" />
+    <ProjectReference Include="..\Aries.Bookings.Persistence\Aries.Bookings.Persistence.csproj" />
+    <ProjectReference Include="..\Aries.Bookings.Domain\Aries.Bookings.Domain.csproj" />
+  </ItemGroup>
+  <ItemGroup>
+    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" />
+    <PackageReference Include="Microsoft.AspNetCore.OpenApi" />
+    <PackageReference Include="Scalar.AspNetCore" />
+    <PackageReference Include="Riok.Mapperly" PrivateAssets="all" />
+    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" PrivateAssets="all" />
+  </ItemGroup>
+</Project>
diff --git a/src/Aries.Bookings.Api/Auth/AspNetPasswordHasher.cs b/src/Aries.Bookings.Api/Auth/AspNetPasswordHasher.cs
new file mode 100644
index 0000000..7fe037e
--- /dev/null
+++ b/src/Aries.Bookings.Api/Auth/AspNetPasswordHasher.cs
@@ -0,0 +1,15 @@
+using Aries.Bookings.Services.Ports;
+using Microsoft.AspNetCore.Identity;
+
+namespace Aries.Bookings.Api.Auth;
+
+/// <summary>The <see cref="IPasswordHasher"/> adapter over ASP.NET Core's PBKDF2 hasher (no Identity stores).</summary>
+public sealed class AspNetPasswordHasher : IPasswordHasher
+{
+    private static readonly PasswordHasher<string> Hasher = new();
+
+    public string Hash(string password) => Hasher.HashPassword(string.Empty, password);
+
+    public bool Verify(string passwordHash, string password) =>
+        Hasher.VerifyHashedPassword(string.Empty, passwordHash, password) != PasswordVerificationResult.Failed;
+}
diff --git a/src/Aries.Bookings.Api/Auth/AuthOptions.cs b/src/Aries.Bookings.Api/Auth/AuthOptions.cs
new file mode 100644
index 0000000..89bf513
--- /dev/null
+++ b/src/Aries.Bookings.Api/Auth/AuthOptions.cs
@@ -0,0 +1,17 @@
+using System.ComponentModel.DataAnnotations;
+
+namespace Aries.Bookings.Api.Auth;
+
+/// <summary>Section <c>Auth</c> (architecture C9, C10). A missing or short key stops the app at boot.</summary>
+public sealed class AuthOptions
+{
+    public const string Issuer = "aries-bookings";
+    public const string Audience = "aries-bookings";
+
+    [Required(ErrorMessage = "Auth:SigningKey is not set. Set it as an environment variable (Auth__SigningKey) or a user secret.")]
+    [MinLength(32, ErrorMessage = "Auth:SigningKey must be at least 32 characters.")]
+    public string SigningKey { get; init; } = string.Empty;
+
+    [Range(1, 168)]
+    public int TokenHours { get; init; } = 8;
+}
diff --git a/src/Aries.Bookings.Api/Auth/AuthServiceCollectionExtensions.cs b/src/Aries.Bookings.Api/Auth/AuthServiceCollectionExtensions.cs
new file mode 100644
index 0000000..0715780
--- /dev/null
+++ b/src/Aries.Bookings.Api/Auth/AuthServiceCollectionExtensions.cs
@@ -0,0 +1,57 @@
+using System.Text;
+using Microsoft.AspNetCore.Authentication.JwtBearer;
+using Microsoft.AspNetCore.Authorization;
+using Microsoft.Extensions.Options;
+using Microsoft.IdentityModel.Tokens;
+
+namespace Aries.Bookings.Api.Auth;
+
+public static class AuthServiceCollectionExtensions
+{
+    private static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(1);
+
+    /// <summary>USER-2: JWT bearer on the injected clock, every route needs a token unless it says otherwise (architecture C9).</summary>
+    public static IServiceCollection AddAuth(this IServiceCollection services)
+    {
+        services.AddOptions<AuthOptions>().BindConfiguration("Auth").ValidateDataAnnotations().ValidateOnStart();
+        services.AddSingleton<TokenIssuer>();
+        services.AddHttpContextAccessor();
+        services.AddScoped<HttpActorAccessor>();
+
+        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
+        {
+            options.MapInboundClaims = false;
+            options.Events = new BearerProblemEvents();
+        });
+        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
+            .Configure<IOptions<AuthOptions>, TimeProvider>(ConfigureValidation);
+        services.AddAuthorizationBuilder().SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
+        return services;
+    }
+
+    private static void ConfigureValidation(JwtBearerOptions options, IOptions<AuthOptions> auth, TimeProvider clock) =>
+        options.TokenValidationParameters = new TokenValidationParameters
+        {
+            ValidIssuer = AuthOptions.Issuer,
+            ValidAudience = AuthOptions.Audience,
+            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.Value.SigningKey)),
+            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
+            ValidateIssuer = true,
+            ValidateAudience = true,
+            ValidateIssuerSigningKey = true,
+            ValidateLifetime = true,
+            RequireExpirationTime = true,
+            ClockSkew = ClockSkew,
+            NameClaimType = "name",
+            RoleClaimType = "role",
+            LifetimeValidator = (notBefore, expires, _, _) => IsWithinLifetime(clock.GetUtcNow(), notBefore, expires),
+        };
+
+    /// <summary>The token lifetime is checked on the injected <see cref="TimeProvider"/>, so tests can move the clock.</summary>
+    private static bool IsWithinLifetime(DateTimeOffset now, DateTime? notBefore, DateTime? expires) =>
+        expires is not null
+        && now - ClockSkew <= AsUtc(expires.Value)
+        && (notBefore is null || now + ClockSkew >= AsUtc(notBefore.Value));
+
+    private static DateTimeOffset AsUtc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
+}
diff --git a/src/Aries.Bookings.Api/Auth/BearerProblemEvents.cs b/src/Aries.Bookings.Api/Auth/BearerProblemEvents.cs
new file mode 100644
index 0000000..5e41787
--- /dev/null
+++ b/src/Aries.Bookings.Api/Auth/BearerProblemEvents.cs
@@ -0,0 +1,20 @@
+using Aries.Bookings.Api.Errors;
+using Microsoft.AspNetCore.Authentication.JwtBearer;
+
+namespace Aries.Bookings.Api.Auth;
+
+/// <summary>Writes the JWT handler's 401 and 403 as problem details naming USER-2 (api-contract C3.4).</summary>
+internal sealed class BearerProblemEvents : JwtBearerEvents
+{
+    public BearerProblemEvents()
+    {
+        OnChallenge = async context =>
+        {
+            context.HandleResponse();
+            context.Response.Headers.WWWAuthenticate = JwtBearerDefaults.AuthenticationScheme;
+            await context.HttpContext.TryWriteProblemAsync(
+                ProblemCatalog.Unauthenticated("Sign in to continue; your session may have expired."));
+        };
+        OnForbidden = async context => await context.HttpContext.TryWriteProblemAsync(ProblemCatalog.RoleNotAllowed());
+    }
+}
diff --git a/src/Aries.Bookings.Api/Auth/HttpActorAccessor.cs b/src/Aries.Bookings.Api/Auth/HttpActorAccessor.cs
new file mode 100644
index 0000000..9c4f9c0
--- /dev/null
+++ b/src/Aries.Bookings.Api/Auth/HttpActorAccessor.cs
@@ -0,0 +1,24 @@
+using Aries.Bookings.Domain.Audit;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services;
+
+namespace Aries.Bookings.Api.Auth;
+
+/// <summary>Builds the <see cref="Actor"/> from the token's claims; the web app's <c>X-Client: web</c> header means the UI channel (architecture C8).</summary>
+public sealed class HttpActorAccessor(IHttpContextAccessor accessor)
+{
+    private const string WebClientHeader = "X-Client";
+    private const string WebClientValue = "web";
+
+    public Actor Current
+    {
+        get
+        {
+            var http = accessor.HttpContext ?? throw new InvalidOperationException("There is no HTTP request to build an actor from.");
+            var userId = Guid.Parse(http.User.FindFirst("sub")!.Value);
+            var role = Enum.Parse<Role>(http.User.FindFirst("role")!.Value);
+            var isWeb = http.Request.Headers[WebClientHeader] == WebClientValue;
+            return new Actor(userId, role, isWeb ? Channel.Ui : Channel.Api, null);
+        }
+    }
+}
diff --git a/src/Aries.Bookings.Api/Auth/TokenIssuer.cs b/src/Aries.Bookings.Api/Auth/TokenIssuer.cs
new file mode 100644
index 0000000..a9c94b5
--- /dev/null
+++ b/src/Aries.Bookings.Api/Auth/TokenIssuer.cs
@@ -0,0 +1,41 @@
+using System.Text;
+using Aries.Bookings.Domain.Users;
+using Microsoft.Extensions.Options;
+using Microsoft.IdentityModel.JsonWebTokens;
+using Microsoft.IdentityModel.Tokens;
+
+namespace Aries.Bookings.Api.Auth;
+
+public sealed record IssuedToken(string AccessToken, DateTimeOffset ExpiresAt);
+
+/// <summary>Signs the HS256 JWT of architecture C9 on the injected clock: claims <c>sub</c>, <c>name</c>, <c>role</c>.</summary>
+public sealed class TokenIssuer(IOptions<AuthOptions> options, TimeProvider clock)
+{
+    private static readonly JsonWebTokenHandler Handler = new();
+
+    public IssuedToken Issue(User user)
+    {
+        var auth = options.Value;
+        var now = clock.GetUtcNow();
+        var expiresAt = now.AddHours(auth.TokenHours);
+        var descriptor = new SecurityTokenDescriptor
+        {
+            Issuer = AuthOptions.Issuer,
+            Audience = AuthOptions.Audience,
+            IssuedAt = now.UtcDateTime,
+            NotBefore = now.UtcDateTime,
+            Expires = expiresAt.UtcDateTime,
+            Claims = new Dictionary<string, object>
+            {
+                ["sub"] = user.Id.ToString(),
+                ["name"] = user.Name,
+                ["role"] = user.Role.ToString(),
+            },
+            SigningCredentials = new SigningCredentials(
+                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.SigningKey)),
+                SecurityAlgorithms.HmacSha256),
+        };
+
+        return new IssuedToken(Handler.CreateToken(descriptor), expiresAt);
+    }
+}
diff --git a/src/Aries.Bookings.Api/Configuration/ApiServiceCollectionExtensions.cs b/src/Aries.Bookings.Api/Configuration/ApiServiceCollectionExtensions.cs
new file mode 100644
index 0000000..78ef74c
--- /dev/null
+++ b/src/Aries.Bookings.Api/Configuration/ApiServiceCollectionExtensions.cs
@@ -0,0 +1,79 @@
+using System.Globalization;
+using System.Text.Json;
+using System.Text.Json.Serialization;
+using System.Threading.RateLimiting;
+using Aries.Bookings.Api.Errors;
+using Aries.Bookings.Api.Filters;
+using Aries.Bookings.Api.Serialization;
+using Microsoft.AspNetCore.Diagnostics;
+using Microsoft.AspNetCore.RateLimiting;
+using Microsoft.AspNetCore.Server.Kestrel.Core;
+
+namespace Aries.Bookings.Api.Configuration;
+
+public static class ApiServiceCollectionExtensions
+{
+    private const int SignInPermitsPerMinute = 10;
+    private const long MaxRequestBodyBytes = 64 * 1024;
+
+    /// <summary>Sections <c>Demo</c> (C9) and <c>Seed</c> (C10); a missing demo password with seeding on stops the app at boot.</summary>
+    public static IServiceCollection AddDemoAndSeedOptions(this IServiceCollection services)
+    {
+        services.AddOptions<DemoOptions>().BindConfiguration("Demo");
+        services.AddOptions<SeedOptions>().BindConfiguration("Seed").ValidateDataAnnotations().ValidateOnStart();
+        return services;
+    }
+
+    /// <summary>API-3 and api-contract C1: strict JSON (no unknown fields, no integer enums, RFC 3339 instants) and strict query strings.</summary>
+    public static IServiceCollection AddStrictControllers(this IServiceCollection services)
+    {
+        services.AddControllers(options => options.Filters.Add<StrictQueryFilter>())
+            .AddJsonOptions(options =>
+            {
+                options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
+                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
+                options.JsonSerializerOptions.Converters.Add(new UtcDateTimeOffsetConverter());
+            });
+        services.Configure<KestrelServerOptions>(options => options.Limits.MaxRequestBodySize = MaxRequestBodyBytes);
+        return services;
+    }
+
+    /// <summary>API-2: every 4xx and 5xx is a problem with <c>traceId</c> and <c>instance</c>; the one global exception handler.</summary>
+    public static IServiceCollection AddProblemHandling(this IServiceCollection services)
+    {
+        services.AddProblemDetails(options =>
+            options.CustomizeProblemDetails = context => ProblemCatalog.Stamp(context.HttpContext, context.ProblemDetails));
+        services.AddExceptionHandler<UnexpectedExceptionHandler>();
+
+        // The handler logs the redacted exception itself; the middleware's own log line would carry the raw one.
+        services.Configure<ExceptionHandlerOptions>(options => options.SuppressDiagnosticsCallback = _ => true);
+        return services;
+    }
+
+    /// <summary>Api-contract C3.8: sign-in routes allow 10 a minute per client IP, then 429 with <c>Retry-After</c>.</summary>
+    public static IServiceCollection AddSignInRateLimit(this IServiceCollection services) =>
+        services.AddRateLimiter(options =>
+        {
+            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
+            options.AddPolicy(RateLimitPolicies.SignIn, http => RateLimitPartition.GetFixedWindowLimiter(
+                http.Connection.RemoteIpAddress?.ToString() ?? "unknown-client",
+                _ => new FixedWindowRateLimiterOptions
+                {
+                    PermitLimit = SignInPermitsPerMinute,
+                    Window = TimeSpan.FromMinutes(1),
+                    QueueLimit = 0,
+                }));
+            options.OnRejected = WriteRateLimitedAsync;
+        });
+
+    private static async ValueTask WriteRateLimitedAsync(OnRejectedContext context, CancellationToken ct)
+    {
+        var seconds = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter)
+            ? (int)Math.Ceiling(retryAfter.TotalSeconds)
+            : 60;
+        context.HttpContext.Response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);
+
+        var problem = ProblemCatalog.RateLimited($"Too many sign-in attempts. Wait {seconds} seconds and try again.");
+        await context.HttpContext.TryWriteProblemAsync(problem);
+    }
+}
diff --git a/src/Aries.Bookings.Api/Configuration/BearerSecuritySchemeTransformer.cs b/src/Aries.Bookings.Api/Configuration/BearerSecuritySchemeTransformer.cs
new file mode 100644
index 0000000..bfd6f36
--- /dev/null
+++ b/src/Aries.Bookings.Api/Configuration/BearerSecuritySchemeTransformer.cs
@@ -0,0 +1,24 @@
+using Microsoft.AspNetCore.OpenApi;
+using Microsoft.OpenApi;
+
+namespace Aries.Bookings.Api.Configuration;
+
+/// <summary>Declares the bearer JWT scheme in the OpenAPI document (api-contract C7).</summary>
+internal sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
+{
+    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
+    {
+        document.Components ??= new OpenApiComponents();
+        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
+        {
+            ["Bearer"] = new OpenApiSecurityScheme
+            {
+                Type = SecuritySchemeType.Http,
+                Scheme = "bearer",
+                BearerFormat = "JWT",
+                Description = "The accessToken from POST /api/sessions or POST /api/demo-sessions.",
+            },
+        };
+        return Task.CompletedTask;
+    }
+}
diff --git a/src/Aries.Bookings.Api/Configuration/DemoOptions.cs b/src/Aries.Bookings.Api/Configuration/DemoOptions.cs
new file mode 100644
index 0000000..732d6dc
--- /dev/null
+++ b/src/Aries.Bookings.Api/Configuration/DemoOptions.cs
@@ -0,0 +1,7 @@
+namespace Aries.Bookings.Api.Configuration;
+
+/// <summary>Section <c>Demo</c> (architecture C9): the "sign in as" picker, on in the live app.</summary>
+public sealed class DemoOptions
+{
+    public bool PickerEnabled { get; init; }
+}
diff --git a/src/Aries.Bookings.Api/Configuration/RateLimitPolicies.cs b/src/Aries.Bookings.Api/Configuration/RateLimitPolicies.cs
new file mode 100644
index 0000000..c09036d
--- /dev/null
+++ b/src/Aries.Bookings.Api/Configuration/RateLimitPolicies.cs
@@ -0,0 +1,7 @@
+namespace Aries.Bookings.Api.Configuration;
+
+public static class RateLimitPolicies
+{
+    /// <summary>Sign-in routes: 10 a minute per client IP (api-contract C3.8).</summary>
+    public const string SignIn = "sign-in";
+}
diff --git a/src/Aries.Bookings.Api/Configuration/SeedOptions.cs b/src/Aries.Bookings.Api/Configuration/SeedOptions.cs
new file mode 100644
index 0000000..6aae489
--- /dev/null
+++ b/src/Aries.Bookings.Api/Configuration/SeedOptions.cs
@@ -0,0 +1,19 @@
+using System.ComponentModel.DataAnnotations;
+
+namespace Aries.Bookings.Api.Configuration;
+
+/// <summary>Section <c>Seed</c> (architecture C10, DATA-2): seeding needs the shared demo password.</summary>
+public sealed class SeedOptions : IValidatableObject
+{
+    public bool Enabled { get; init; }
+
+    public string? DemoPassword { get; init; }
+
+    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
+    {
+        if (Enabled && string.IsNullOrWhiteSpace(DemoPassword))
+        {
+            yield return new ValidationResult("Seed:DemoPassword must be set when Seed:Enabled is true.", [nameof(DemoPassword)]);
+        }
+    }
+}
diff --git a/src/Aries.Bookings.Api/Contracts/PageResponse.cs b/src/Aries.Bookings.Api/Contracts/PageResponse.cs
new file mode 100644
index 0000000..3ebb3f8
--- /dev/null
+++ b/src/Aries.Bookings.Api/Contracts/PageResponse.cs
@@ -0,0 +1,3 @@
+namespace Aries.Bookings.Api.Contracts;
+
+public sealed record PageResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
diff --git a/src/Aries.Bookings.Api/Contracts/ResourceResponse.cs b/src/Aries.Bookings.Api/Contracts/ResourceResponse.cs
new file mode 100644
index 0000000..605c099
--- /dev/null
+++ b/src/Aries.Bookings.Api/Contracts/ResourceResponse.cs
@@ -0,0 +1,13 @@
+namespace Aries.Bookings.Api.Contracts;
+
+/// <summary><c>Features</c> are rooms only and <c>Plate</c> cars only; the other is null (api-contract C9).</summary>
+public sealed record ResourceResponse(
+    Guid Id,
+    string Name,
+    string Type,
+    string Location,
+    string Description,
+    int? Seats,
+    IReadOnlyList<string>? Features,
+    string? Plate,
+    bool Retired);
diff --git a/src/Aries.Bookings.Api/Contracts/Sessions.cs b/src/Aries.Bookings.Api/Contracts/Sessions.cs
new file mode 100644
index 0000000..81c7759
--- /dev/null
+++ b/src/Aries.Bookings.Api/Contracts/Sessions.cs
@@ -0,0 +1,9 @@
+namespace Aries.Bookings.Api.Contracts;
+
+public sealed record SessionRequest(string Email, string Password);
+
+public sealed record DemoSessionRequest(Guid UserId);
+
+public sealed record SessionResponse(string AccessToken, DateTimeOffset ExpiresAt, UserResponse User);
+
+public sealed record DemoAccountResponse(Guid UserId, string Name, string Role);
diff --git a/src/Aries.Bookings.Api/Contracts/UserResponse.cs b/src/Aries.Bookings.Api/Contracts/UserResponse.cs
new file mode 100644
index 0000000..fa5e748
--- /dev/null
+++ b/src/Aries.Bookings.Api/Contracts/UserResponse.cs
@@ -0,0 +1,3 @@
+namespace Aries.Bookings.Api.Contracts;
+
+public sealed record UserResponse(Guid Id, string Name, string Email, string Role, bool IsDriver, bool Active);
diff --git a/src/Aries.Bookings.Api/Controllers/DemoController.cs b/src/Aries.Bookings.Api/Controllers/DemoController.cs
new file mode 100644
index 0000000..db19631
--- /dev/null
+++ b/src/Aries.Bookings.Api/Controllers/DemoController.cs
@@ -0,0 +1,57 @@
+using Aries.Bookings.Api.Auth;
+using Aries.Bookings.Api.Configuration;
+using Aries.Bookings.Api.Contracts;
+using Aries.Bookings.Api.Errors;
+using Aries.Bookings.Api.Mappers;
+using Aries.Bookings.Services;
+using Microsoft.AspNetCore.Authorization;
+using Microsoft.AspNetCore.Mvc;
+using Microsoft.AspNetCore.RateLimiting;
+using Microsoft.Extensions.Options;
+
+namespace Aries.Bookings.Api.Controllers;
+
+/// <summary>The "sign in as" demo picker (architecture C9); with <c>Demo:PickerEnabled</c> false both routes are 404.</summary>
+[ApiController]
+[Route("api")]
+[AllowAnonymous]
+public sealed class DemoController(
+    IDemoAccountService demoAccounts, IAuthService auth, TokenIssuer tokens, IOptions<DemoOptions> demo) : ControllerBase
+{
+    [HttpGet("demo-accounts")]
+    [ProducesResponseType<DemoAccountResponse[]>(StatusCodes.Status200OK)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
+    public async Task<IActionResult> ListAccounts(CancellationToken ct)
+    {
+        if (!demo.Value.PickerEnabled)
+        {
+            return NotFound();
+        }
+
+        var result = await demoAccounts.ListAsync(ct);
+        return result.IsSuccess ? Ok(result.Value.Select(ContractMapper.ToDemoAccount)) : this.ToProblem(result.Violations);
+    }
+
+    [HttpPost("demo-sessions")]
+    [EnableRateLimiting(RateLimitPolicies.SignIn)]
+    [ProducesResponseType<SessionResponse>(StatusCodes.Status201Created)]
+    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemCatalog.MediaType)]
+    public async Task<IActionResult> CreateSession(DemoSessionRequest request, CancellationToken ct)
+    {
+        if (!demo.Value.PickerEnabled)
+        {
+            return NotFound();
+        }
+
+        var result = await auth.SignInDemoAsync(request.UserId, ct);
+        if (!result.IsSuccess)
+        {
+            return this.ToProblem(result.Violations);
+        }
+
+        var response = ContractMapper.ToResponse(tokens.Issue(result.Value), result.Value);
+        return StatusCode(StatusCodes.Status201Created, response);
+    }
+}
diff --git a/src/Aries.Bookings.Api/Controllers/MeController.cs b/src/Aries.Bookings.Api/Controllers/MeController.cs
new file mode 100644
index 0000000..8086656
--- /dev/null
+++ b/src/Aries.Bookings.Api/Controllers/MeController.cs
@@ -0,0 +1,22 @@
+using Aries.Bookings.Api.Auth;
+using Aries.Bookings.Api.Contracts;
+using Aries.Bookings.Api.Errors;
+using Aries.Bookings.Api.Mappers;
+using Aries.Bookings.Services;
+using Microsoft.AspNetCore.Mvc;
+
+namespace Aries.Bookings.Api.Controllers;
+
+[ApiController]
+[Route("api/me")]
+public sealed class MeController(IUserService users, HttpActorAccessor actors) : ControllerBase
+{
+    [HttpGet]
+    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
+    public async Task<IActionResult> Get(CancellationToken ct)
+    {
+        var result = await users.GetCurrentUserAsync(actors.Current, ct);
+        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
+    }
+}
diff --git a/src/Aries.Bookings.Api/Controllers/ResourcesController.cs b/src/Aries.Bookings.Api/Controllers/ResourcesController.cs
new file mode 100644
index 0000000..f72bb4b
--- /dev/null
+++ b/src/Aries.Bookings.Api/Controllers/ResourcesController.cs
@@ -0,0 +1,35 @@
+using System.ComponentModel.DataAnnotations;
+using Aries.Bookings.Api.Auth;
+using Aries.Bookings.Api.Contracts;
+using Aries.Bookings.Api.Errors;
+using Aries.Bookings.Api.Mappers;
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Services;
+using Microsoft.AspNetCore.Mvc;
+
+namespace Aries.Bookings.Api.Controllers;
+
+[ApiController]
+[Route("api/resources")]
+public sealed class ResourcesController(IResourceService resources, HttpActorAccessor actors) : ControllerBase
+{
+    private const int DefaultPageSize = 25;
+    private const int MaxPageSize = 100;
+
+    [HttpGet]
+    [ProducesResponseType<PageResponse<ResourceResponse>>(StatusCodes.Status200OK)]
+    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
+    public async Task<IActionResult> List(
+        [FromQuery, AllowedValues(ResourceTypeCodes.Room, ResourceTypeCodes.Car, null)] string? type,
+        [FromQuery] string? location,
+        [FromQuery] bool includeRetired = false,
+        [FromQuery, Range(1, int.MaxValue)] int page = 1,
+        [FromQuery, Range(1, MaxPageSize)] int pageSize = DefaultPageSize,
+        CancellationToken ct = default)
+    {
+        var query = new ResourceQuery(type, location, includeRetired, page, pageSize);
+        var result = await resources.ListAsync(actors.Current, query, ct);
+        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
+    }
+}
diff --git a/src/Aries.Bookings.Api/Controllers/SessionsController.cs b/src/Aries.Bookings.Api/Controllers/SessionsController.cs
new file mode 100644
index 0000000..aaf4197
--- /dev/null
+++ b/src/Aries.Bookings.Api/Controllers/SessionsController.cs
@@ -0,0 +1,35 @@
+using Aries.Bookings.Api.Auth;
+using Aries.Bookings.Api.Configuration;
+using Aries.Bookings.Api.Contracts;
+using Aries.Bookings.Api.Errors;
+using Aries.Bookings.Api.Mappers;
+using Aries.Bookings.Services;
+using Microsoft.AspNetCore.Authorization;
+using Microsoft.AspNetCore.Mvc;
+using Microsoft.AspNetCore.RateLimiting;
+
+namespace Aries.Bookings.Api.Controllers;
+
+[ApiController]
+[Route("api/sessions")]
+public sealed class SessionsController(IAuthService auth, TokenIssuer tokens) : ControllerBase
+{
+    [HttpPost]
+    [AllowAnonymous]
+    [EnableRateLimiting(RateLimitPolicies.SignIn)]
+    [ProducesResponseType<SessionResponse>(StatusCodes.Status201Created)]
+    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemCatalog.MediaType)]
+    public async Task<IActionResult> Create(SessionRequest request, CancellationToken ct)
+    {
+        var result = await auth.SignInAsync(request.Email, request.Password, ct);
+        if (!result.IsSuccess)
+        {
+            return this.ToUnauthenticated(result.Violations[0].Message);
+        }
+
+        var response = ContractMapper.ToResponse(tokens.Issue(result.Value), result.Value);
+        return StatusCode(StatusCodes.Status201Created, response);
+    }
+}
diff --git a/src/Aries.Bookings.Api/Errors/HttpContextProblemExtensions.cs b/src/Aries.Bookings.Api/Errors/HttpContextProblemExtensions.cs
new file mode 100644
index 0000000..864ec0b
--- /dev/null
+++ b/src/Aries.Bookings.Api/Errors/HttpContextProblemExtensions.cs
@@ -0,0 +1,15 @@
+using Microsoft.AspNetCore.Mvc;
+
+namespace Aries.Bookings.Api.Errors;
+
+internal static class HttpContextProblemExtensions
+{
+    /// <summary>Answers outside a controller (auth handler, rate limiter, exception handler): status, stamp, write.</summary>
+    public static async ValueTask<bool> TryWriteProblemAsync(this HttpContext http, ProblemDetails problem)
+    {
+        http.Response.StatusCode = problem.Status!.Value;
+        ProblemCatalog.Stamp(http, problem);
+        var service = http.RequestServices.GetRequiredService<IProblemDetailsService>();
+        return await service.TryWriteAsync(new ProblemDetailsContext { HttpContext = http, ProblemDetails = problem });
+    }
+}
diff --git a/src/Aries.Bookings.Api/Errors/ProblemCatalog.cs b/src/Aries.Bookings.Api/Errors/ProblemCatalog.cs
new file mode 100644
index 0000000..acdb2b3
--- /dev/null
+++ b/src/Aries.Bookings.Api/Errors/ProblemCatalog.cs
@@ -0,0 +1,110 @@
+using System.Diagnostics;
+using Aries.Bookings.Domain.Common;
+using Microsoft.AspNetCore.Http;
+using Microsoft.AspNetCore.Mvc;
+
+namespace Aries.Bookings.Api.Errors;
+
+/// <summary>The one place a rule ID gets its title and type, and a kind its status (api-contract C2.2).</summary>
+internal static class ProblemCatalog
+{
+    public const string MediaType = "application/problem+json";
+
+    public const string UnauthenticatedType = "/problems/unauthenticated";
+    public const string RateLimitedType = "/problems/rate-limited";
+    public const string ConcurrencyType = "/problems/concurrency";
+
+    private static readonly Dictionary<string, string> RuleTitles = new(StringComparer.Ordinal)
+    {
+        [RuleIds.Book1] = "Resource already booked",
+        [RuleIds.Con1] = "Booking too long",
+        [RuleIds.Con4] = "Outside booking hours",
+    };
+
+    public static int StatusFor(ViolationKind kind) => kind switch
+    {
+        ViolationKind.NotFound => StatusCodes.Status404NotFound,
+        ViolationKind.Forbidden => StatusCodes.Status403Forbidden,
+        ViolationKind.Conflict => StatusCodes.Status409Conflict,
+        ViolationKind.BusinessRule => StatusCodes.Status422UnprocessableEntity,
+        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Every violation kind has a status."),
+    };
+
+    public static string TypeFor(string ruleId) => "/problems/" + ruleId.ToLowerInvariant();
+
+    public static string TitleFor(RuleViolation violation) =>
+        RuleTitles.TryGetValue(violation.RuleId, out var title) ? title : violation.Kind switch
+        {
+            ViolationKind.NotFound => "Not found",
+            ViolationKind.Forbidden => "Not allowed",
+            ViolationKind.Conflict => "Conflict",
+            _ => "Rule not met",
+        };
+
+    /// <summary>Status from the first violation's kind; a 422 lists every violation, a single violation's extensions go on the body.</summary>
+    public static ProblemDetails FromViolations(IReadOnlyList<RuleViolation> violations)
+    {
+        var first = violations[0];
+        var problem = new ProblemDetails
+        {
+            Type = TypeFor(first.RuleId),
+            Title = TitleFor(first),
+            Status = StatusFor(first.Kind),
+            Detail = violations.Count == 1 ? first.Message : $"{violations.Count} rules failed.",
+        };
+        problem.Extensions["ruleId"] = first.RuleId;
+        if (first.Kind == ViolationKind.BusinessRule)
+        {
+            problem.Extensions["violations"] = violations.Select(violation => new { ruleId = violation.RuleId, detail = violation.Message }).ToList();
+        }
+
+        if (violations.Count == 1 && first.Extensions is not null)
+        {
+            foreach (var (name, value) in first.Extensions)
+            {
+                problem.Extensions[name] = value;
+            }
+        }
+
+        return problem;
+    }
+
+    public static ProblemDetails Unauthenticated(string detail) => RuleProblem(
+        StatusCodes.Status401Unauthorized, UnauthenticatedType, "Not signed in", detail);
+
+    public static ProblemDetails RoleNotAllowed() => RuleProblem(
+        StatusCodes.Status403Forbidden,
+        TypeFor(RuleIds.User2),
+        "Not allowed",
+        "Your role can't use this route. Sign in as an Admin to continue.");
+
+    public static ProblemDetails RateLimited(string detail) => new()
+    {
+        Type = RateLimitedType,
+        Title = "Too many requests",
+        Status = StatusCodes.Status429TooManyRequests,
+        Detail = detail,
+    };
+
+    public static ProblemDetails Concurrency() => new()
+    {
+        Type = ConcurrencyType,
+        Title = "Changed meanwhile",
+        Status = StatusCodes.Status409Conflict,
+        Detail = "This record changed while you were working on it. Reload it and try again.",
+    };
+
+    /// <summary>Every problem carries <c>traceId</c> and <c>instance</c> (the request path); api-contract C2.1.</summary>
+    public static void Stamp(HttpContext http, ProblemDetails problem)
+    {
+        problem.Instance = http.Request.Path;
+        problem.Extensions["traceId"] = Activity.Current?.Id ?? http.TraceIdentifier;
+    }
+
+    private static ProblemDetails RuleProblem(int status, string type, string title, string detail)
+    {
+        var problem = new ProblemDetails { Type = type, Title = title, Status = status, Detail = detail };
+        problem.Extensions["ruleId"] = RuleIds.User2;
+        return problem;
+    }
+}
diff --git a/src/Aries.Bookings.Api/Errors/ResultExtensions.cs b/src/Aries.Bookings.Api/Errors/ResultExtensions.cs
new file mode 100644
index 0000000..430c871
--- /dev/null
+++ b/src/Aries.Bookings.Api/Errors/ResultExtensions.cs
@@ -0,0 +1,21 @@
+using Aries.Bookings.Domain.Common;
+using Microsoft.AspNetCore.Mvc;
+
+namespace Aries.Bookings.Api.Errors;
+
+public static class ResultExtensions
+{
+    /// <summary>The one way a controller answers a failed <see cref="Result{T}"/> (architecture C5.3).</summary>
+    public static ObjectResult ToProblem(this ControllerBase controller, IReadOnlyList<RuleViolation> violations) =>
+        controller.ProblemResult(ProblemCatalog.FromViolations(violations));
+
+    /// <summary>The 401 of a refused sign-in: the same body whatever the reason (api-contract C3.5).</summary>
+    internal static ObjectResult ToUnauthenticated(this ControllerBase controller, string detail) =>
+        controller.ProblemResult(ProblemCatalog.Unauthenticated(detail));
+
+    private static ObjectResult ProblemResult(this ControllerBase controller, ProblemDetails problem)
+    {
+        ProblemCatalog.Stamp(controller.HttpContext, problem);
+        return new ObjectResult(problem) { StatusCode = problem.Status, ContentTypes = { ProblemCatalog.MediaType } };
+    }
+}
diff --git a/src/Aries.Bookings.Api/Errors/SecretRedactor.cs b/src/Aries.Bookings.Api/Errors/SecretRedactor.cs
new file mode 100644
index 0000000..d9ba5d5
--- /dev/null
+++ b/src/Aries.Bookings.Api/Errors/SecretRedactor.cs
@@ -0,0 +1,23 @@
+using System.Text.RegularExpressions;
+
+namespace Aries.Bookings.Api.Errors;
+
+/// <summary>
+/// Replaces the configured secret values and anything shaped like an OpenAI key with <c>[redacted]</c>, so no log line
+/// carries one (architecture C10).
+/// </summary>
+public sealed partial class SecretRedactor(IEnumerable<string?> secrets)
+{
+    private const string Replacement = "[redacted]";
+
+    private readonly string[] secrets = [.. secrets.OfType<string>().Where(secret => secret.Length > 0)];
+
+    [GeneratedRegex("sk-[A-Za-z0-9_-]{8,}")]
+    private static partial Regex ApiKeyShape();
+
+    public string Redact(string text)
+    {
+        var redacted = secrets.Aggregate(text, (current, secret) => current.Replace(secret, Replacement, StringComparison.Ordinal));
+        return ApiKeyShape().Replace(redacted, Replacement);
+    }
+}
diff --git a/src/Aries.Bookings.Api/Errors/UnexpectedExceptionHandler.cs b/src/Aries.Bookings.Api/Errors/UnexpectedExceptionHandler.cs
new file mode 100644
index 0000000..2dcf476
--- /dev/null
+++ b/src/Aries.Bookings.Api/Errors/UnexpectedExceptionHandler.cs
@@ -0,0 +1,35 @@
+using Aries.Bookings.Services;
+using Microsoft.AspNetCore.Diagnostics;
+using Microsoft.AspNetCore.Mvc;
+
+namespace Aries.Bookings.Api.Errors;
+
+/// <summary>
+/// The one global handler (architecture C5.4, C5.5): a stale xmin is a 409, anything else a generic 500. The exception
+/// goes to the log only, redacted, and never into the body.
+/// </summary>
+public sealed partial class UnexpectedExceptionHandler(SecretRedactor redactor, ILogger<UnexpectedExceptionHandler> logger) : IExceptionHandler
+{
+    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
+    {
+        var problem = exception is PersistenceConflictException { Reason: ConflictReason.Concurrency }
+            ? ProblemCatalog.Concurrency()
+            : Unexpected(httpContext, exception);
+
+        return await httpContext.TryWriteProblemAsync(problem);
+    }
+
+    private ProblemDetails Unexpected(HttpContext httpContext, Exception exception)
+    {
+        LogUnexpected(httpContext.Request.Method, httpContext.Request.Path, redactor.Redact(exception.ToString()));
+        return new ProblemDetails
+        {
+            Status = StatusCodes.Status500InternalServerError,
+            Title = "Something went wrong",
+            Detail = "The request failed unexpectedly. Try again, and quote the traceId if it keeps happening.",
+        };
+    }
+
+    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception on {Method} {Path}: {Details}")]
+    private partial void LogUnexpected(string method, PathString path, string details);
+}
diff --git a/src/Aries.Bookings.Api/Filters/StrictQueryFilter.cs b/src/Aries.Bookings.Api/Filters/StrictQueryFilter.cs
new file mode 100644
index 0000000..4af1983
--- /dev/null
+++ b/src/Aries.Bookings.Api/Filters/StrictQueryFilter.cs
@@ -0,0 +1,37 @@
+using Microsoft.AspNetCore.Mvc;
+using Microsoft.AspNetCore.Mvc.Filters;
+using Microsoft.AspNetCore.Mvc.Infrastructure;
+using Microsoft.AspNetCore.Mvc.ModelBinding;
+
+namespace Aries.Bookings.Api.Filters;
+
+/// <summary>API-3: a query parameter the action does not bind is a 400 shape error naming it (api-contract C2.6).</summary>
+public sealed class StrictQueryFilter : IActionFilter
+{
+    public void OnActionExecuting(ActionExecutingContext context)
+    {
+        var known = context.ActionDescriptor.Parameters
+            .Where(parameter => parameter.BindingInfo?.BindingSource == BindingSource.Query)
+            .Select(parameter => parameter.BindingInfo?.BinderModelName ?? parameter.Name)
+            .ToHashSet(StringComparer.OrdinalIgnoreCase);
+
+        var modelState = new ModelStateDictionary();
+        foreach (var name in context.HttpContext.Request.Query.Keys.Where(name => !known.Contains(name)))
+        {
+            modelState.AddModelError(name, $"Unknown query parameter '{name}'. Remove it and try again.");
+        }
+
+        if (modelState.IsValid)
+        {
+            return;
+        }
+
+        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
+        var problem = factory.CreateValidationProblemDetails(context.HttpContext, modelState);
+        context.Result = new BadRequestObjectResult(problem);
+    }
+
+    public void OnActionExecuted(ActionExecutedContext context)
+    {
+    }
+}
diff --git a/src/Aries.Bookings.Api/Mappers/ContractMapper.cs b/src/Aries.Bookings.Api/Mappers/ContractMapper.cs
new file mode 100644
index 0000000..09a66e2
--- /dev/null
+++ b/src/Aries.Bookings.Api/Mappers/ContractMapper.cs
@@ -0,0 +1,34 @@
+using Aries.Bookings.Api.Auth;
+using Aries.Bookings.Api.Contracts;
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services;
+using Riok.Mapperly.Abstractions;
+
+namespace Aries.Bookings.Api.Mappers;
+
+/// <summary>Domain → contract. Responses are the contract records only, never an entity (api-contract C9).</summary>
+[Mapper]
+internal static partial class ContractMapper
+{
+    [MapProperty(nameof(User.IsActive), nameof(UserResponse.Active))]
+    [MapPropertyFromSource(nameof(UserResponse.IsDriver), Use = nameof(IsDriver))]
+    public static partial UserResponse ToResponse(User user);
+
+    public static DemoAccountResponse ToDemoAccount(User user) => new(user.Id, user.Name, user.Role.ToString());
+
+    [MapProperty(nameof(Resource.TypeCode), nameof(ResourceResponse.Type))]
+    [MapProperty(nameof(Resource.IsRetired), nameof(ResourceResponse.Retired))]
+    [MapPropertyFromSource(nameof(ResourceResponse.Features), Use = nameof(FeaturesOf))]
+    public static partial ResourceResponse ToResponse(Resource resource);
+
+    public static SessionResponse ToResponse(IssuedToken token, User user) => new(token.AccessToken, token.ExpiresAt, ToResponse(user));
+
+    public static PageResponse<ResourceResponse> ToResponse(Page<Resource> page) =>
+        new([.. page.Items.Select(ToResponse)], page.PageNumber, page.PageSize, page.TotalCount);
+
+    private static bool IsDriver(User user) => user.Flags.Contains(User.DriverFlag);
+
+    private static IReadOnlyList<string>? FeaturesOf(Resource resource) =>
+        resource.TypeCode == ResourceTypeCodes.Room ? [.. resource.Features.Order().Select(feature => feature.ToString())] : null;
+}
diff --git a/src/Aries.Bookings.Api/Program.cs b/src/Aries.Bookings.Api/Program.cs
new file mode 100644
index 0000000..0e737a8
--- /dev/null
+++ b/src/Aries.Bookings.Api/Program.cs
@@ -0,0 +1,78 @@
+using Aries.Bookings.Api.Auth;
+using Aries.Bookings.Api.Configuration;
+using Aries.Bookings.Api.Errors;
+using Aries.Bookings.Persistence;
+using Aries.Bookings.Services;
+using Aries.Bookings.Services.Ports;
+using Microsoft.AspNetCore.HttpOverrides;
+using Microsoft.AspNetCore.Mvc;
+using Microsoft.Extensions.Options;
+using Scalar.AspNetCore;
+
+var builder = WebApplication.CreateBuilder(args);
+var services = builder.Services;
+
+services.AddSingleton(TimeProvider.System);
+services.AddSingleton<IPasswordHasher, AspNetPasswordHasher>();
+services.AddSingleton(provider => new SecretRedactor(
+    new[] { "Auth:SigningKey", "OpenAI:ApiKey", "Seed:DemoPassword", "ConnectionStrings:Bookings", "ConnectionStrings:Migrations" }
+        .Select(key => provider.GetRequiredService<IConfiguration>()[key])));
+
+services.AddPersistence();
+services.AddScoped<IAuthService, AuthService>();
+services.AddScoped<IDemoAccountService, DemoAccountService>();
+services.AddScoped<IUserService, UserService>();
+services.AddScoped<IResourceService, ResourceService>();
+
+services.AddDemoAndSeedOptions();
+services.AddAuth();
+services.AddStrictControllers();
+services.AddProblemHandling();
+services.AddSignInRateLimit();
+services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
+services.Configure<ForwardedHeadersOptions>(options =>
+{
+    // Render's proxy sets X-Forwarded-For; without it every client shares the proxy's address and one rate limit.
+    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
+    options.KnownIPNetworks.Clear();
+    options.KnownProxies.Clear();
+});
+
+var app = builder.Build();
+
+// Architecture C11: migrate (and seed) before the app listens, so /health can't pass on a half-migrated database.
+var seed = app.Services.GetRequiredService<IOptions<SeedOptions>>().Value;
+await app.Services.MigrateDatabaseAsync(seed.Enabled ? seed.DemoPassword : null, CancellationToken.None);
+
+app.UseForwardedHeaders();
+app.Use(async (http, next) =>
+{
+    if (http.Request.Path.StartsWithSegments("/api"))
+    {
+        http.Response.OnStarting(() =>
+        {
+            http.Response.Headers.CacheControl = "no-store";
+            return Task.CompletedTask;
+        });
+    }
+
+    await next();
+});
+app.UseExceptionHandler();
+app.UseStatusCodePages();
+app.UseDefaultFiles();
+app.UseStaticFiles();
+app.UseRateLimiter();
+app.UseAuthentication();
+app.UseAuthorization();
+
+app.MapControllers();
+app.MapOpenApi().AllowAnonymous();
+app.MapScalarApiReference("/docs").AllowAnonymous();
+app.MapGet("/health", () => Results.Json(new { status = "ok" })).AllowAnonymous().ExcludeFromDescription();
+app.MapHealthChecks("/health/ready").AllowAnonymous();
+app.MapFallbackToFile("{*path:regex(^(?!api(/|$)).*$)}", "index.html").AllowAnonymous();
+
+app.Run();
+
+public partial class Program;
diff --git a/src/Aries.Bookings.Api/Properties/launchSettings.json b/src/Aries.Bookings.Api/Properties/launchSettings.json
new file mode 100644
index 0000000..c9748c8
--- /dev/null
+++ b/src/Aries.Bookings.Api/Properties/launchSettings.json
@@ -0,0 +1,23 @@
+{
+  "$schema": "https://json.schemastore.org/launchsettings.json",
+  "profiles": {
+    "http": {
+      "commandName": "Project",
+      "dotnetRunMessages": true,
+      "launchBrowser": true,
+      "applicationUrl": "http://localhost:5297",
+      "environmentVariables": {
+        "ASPNETCORE_ENVIRONMENT": "Development"
+      }
+    },
+    "https": {
+      "commandName": "Project",
+      "dotnetRunMessages": true,
+      "launchBrowser": true,
+      "applicationUrl": "https://localhost:7194;http://localhost:5297",
+      "environmentVariables": {
+        "ASPNETCORE_ENVIRONMENT": "Development"
+      }
+    }
+  }
+}
diff --git a/src/Aries.Bookings.Api/Serialization/UtcDateTimeOffsetConverter.cs b/src/Aries.Bookings.Api/Serialization/UtcDateTimeOffsetConverter.cs
new file mode 100644
index 0000000..ae7f97e
--- /dev/null
+++ b/src/Aries.Bookings.Api/Serialization/UtcDateTimeOffsetConverter.cs
@@ -0,0 +1,33 @@
+using System.Globalization;
+using System.Text.Json;
+using System.Text.Json.Serialization;
+using System.Text.RegularExpressions;
+
+namespace Aries.Bookings.Api.Serialization;
+
+/// <summary>
+/// Api-contract C1.3: instants are RFC 3339 with an explicit offset; the API always writes UTC with <c>Z</c>. An instant
+/// sent without an offset is a 400.
+/// </summary>
+public sealed partial class UtcDateTimeOffsetConverter : JsonConverter<DateTimeOffset>
+{
+    private const string WireFormat = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'";
+
+    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?(Z|[+-]\d{2}:\d{2})$")]
+    private static partial Regex Rfc3339WithOffset();
+
+    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
+    {
+        var text = reader.GetString();
+        if (text is null || !Rfc3339WithOffset().IsMatch(text)
+            || !DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var instant))
+        {
+            throw new JsonException("An instant must be RFC 3339 with an offset, for example 2026-11-20T14:00:00Z.");
+        }
+
+        return instant.ToUniversalTime();
+    }
+
+    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
+        writer.WriteStringValue(value.UtcDateTime.ToString(WireFormat, CultureInfo.InvariantCulture));
+}
diff --git a/src/Aries.Bookings.Api/appsettings.Development.json b/src/Aries.Bookings.Api/appsettings.Development.json
new file mode 100644
index 0000000..6d2d1c6
--- /dev/null
+++ b/src/Aries.Bookings.Api/appsettings.Development.json
@@ -0,0 +1,14 @@
+{
+  "Logging": {
+    "LogLevel": {
+      "Default": "Information",
+      "Microsoft.AspNetCore": "Warning"
+    }
+  },
+  "Seed": {
+    "Enabled": true
+  },
+  "Demo": {
+    "PickerEnabled": true
+  }
+}
diff --git a/src/Aries.Bookings.Api/appsettings.json b/src/Aries.Bookings.Api/appsettings.json
new file mode 100644
index 0000000..d71f1a8
--- /dev/null
+++ b/src/Aries.Bookings.Api/appsettings.json
@@ -0,0 +1,20 @@
+{
+  "Logging": {
+    "LogLevel": {
+      "Default": "Information",
+      "Microsoft.AspNetCore": "Warning",
+      "Microsoft.EntityFrameworkCore": "Warning",
+      "System.Net.Http.HttpClient": "Warning"
+    }
+  },
+  "AllowedHosts": "*",
+  "Auth": {
+    "TokenHours": 8
+  },
+  "Seed": {
+    "Enabled": false
+  },
+  "Demo": {
+    "PickerEnabled": false
+  }
+}
diff --git a/src/Aries.Bookings.Domain/Aries.Bookings.Domain.csproj b/src/Aries.Bookings.Domain/Aries.Bookings.Domain.csproj
new file mode 100644
index 0000000..35e3d84
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Aries.Bookings.Domain.csproj
@@ -0,0 +1,2 @@
+<Project Sdk="Microsoft.NET.Sdk">
+</Project>
diff --git a/src/Aries.Bookings.Domain/Audit/AuditEntry.cs b/src/Aries.Bookings.Domain/Audit/AuditEntry.cs
new file mode 100644
index 0000000..dfac690
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Audit/AuditEntry.cs
@@ -0,0 +1,15 @@
+namespace Aries.Bookings.Domain.Audit;
+
+/// <summary>One append-only history row (AUDIT-1), written in the same save as the change it records.</summary>
+public sealed record AuditEntry(
+    DateTimeOffset OccurredAt,
+    Guid? ActorUserId,
+    Guid? OnBehalfOfUserId,
+    Channel Channel,
+    string Action,
+    string EntityType,
+    Guid EntityId,
+    Guid? ResourceId,
+    IReadOnlyList<FieldChange> Changes,
+    string? Reason,
+    Guid? AssistantMessageId);
diff --git a/src/Aries.Bookings.Domain/Audit/Channel.cs b/src/Aries.Bookings.Domain/Audit/Channel.cs
new file mode 100644
index 0000000..95f0c9e
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Audit/Channel.cs
@@ -0,0 +1,9 @@
+namespace Aries.Bookings.Domain.Audit;
+
+public enum Channel
+{
+    Ui,
+    Api,
+    Assistant,
+    System,
+}
diff --git a/src/Aries.Bookings.Domain/Audit/FieldChange.cs b/src/Aries.Bookings.Domain/Audit/FieldChange.cs
new file mode 100644
index 0000000..98ffa3a
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Audit/FieldChange.cs
@@ -0,0 +1,3 @@
+namespace Aries.Bookings.Domain.Audit;
+
+public sealed record FieldChange(string Field, string? Before, string? After);
diff --git a/src/Aries.Bookings.Domain/Common/Result.cs b/src/Aries.Bookings.Domain/Common/Result.cs
new file mode 100644
index 0000000..da4e0e2
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Common/Result.cs
@@ -0,0 +1,32 @@
+namespace Aries.Bookings.Domain.Common;
+
+public sealed class Result<T>
+{
+    private readonly T? value;
+
+    private Result(T? value, IReadOnlyList<RuleViolation> violations)
+    {
+        this.value = value;
+        Violations = violations;
+    }
+
+    public bool IsSuccess => Violations.Count == 0;
+
+    public T Value => IsSuccess
+        ? value!
+        : throw new InvalidOperationException("A failed result has no value; read Violations instead.");
+
+    public IReadOnlyList<RuleViolation> Violations { get; }
+
+    public static Result<T> Success(T value) => new(value, []);
+
+    public static Result<T> Failure(params RuleViolation[] violations)
+    {
+        if (violations.Length == 0)
+        {
+            throw new ArgumentException("A failure needs at least one violation.", nameof(violations));
+        }
+
+        return new Result<T>(default, [.. violations.OrderBy(violation => RuleIds.PositionOf(violation.RuleId))]);
+    }
+}
diff --git a/src/Aries.Bookings.Domain/Common/RuleIds.cs b/src/Aries.Bookings.Domain/Common/RuleIds.cs
new file mode 100644
index 0000000..a2d44ca
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Common/RuleIds.cs
@@ -0,0 +1,146 @@
+namespace Aries.Bookings.Domain.Common;
+
+public static class RuleIds
+{
+    public const string User1 = "USER-1";
+    public const string User2 = "USER-2";
+    public const string User3 = "USER-3";
+    public const string Res1 = "RES-1";
+    public const string Res2 = "RES-2";
+    public const string Res3 = "RES-3";
+    public const string Res4 = "RES-4";
+    public const string Res5 = "RES-5";
+    public const string Con1 = "CON-1";
+    public const string Con2 = "CON-2";
+    public const string Con3 = "CON-3";
+    public const string Con4 = "CON-4";
+    public const string Con5 = "CON-5";
+    public const string Con6 = "CON-6";
+    public const string Con7 = "CON-7";
+    public const string Con8 = "CON-8";
+    public const string Con9 = "CON-9";
+    public const string Con10 = "CON-10";
+    public const string Con11 = "CON-11";
+    public const string Book1 = "BOOK-1";
+    public const string Book2 = "BOOK-2";
+    public const string Book3 = "BOOK-3";
+    public const string Book4 = "BOOK-4";
+    public const string Book5 = "BOOK-5";
+    public const string Book6 = "BOOK-6";
+    public const string Book7 = "BOOK-7";
+    public const string Book8 = "BOOK-8";
+    public const string Book9 = "BOOK-9";
+    public const string Book10 = "BOOK-10";
+    public const string Util1 = "UTIL-1";
+    public const string Util2 = "UTIL-2";
+    public const string Util3 = "UTIL-3";
+    public const string Util4 = "UTIL-4";
+    public const string Agent1 = "AGENT-1";
+    public const string Agent2 = "AGENT-2";
+    public const string Agent3 = "AGENT-3";
+    public const string Agent4 = "AGENT-4";
+    public const string Agent5 = "AGENT-5";
+    public const string Agent6 = "AGENT-6";
+    public const string Agent7 = "AGENT-7";
+    public const string Audit1 = "AUDIT-1";
+    public const string Audit2 = "AUDIT-2";
+    public const string Audit3 = "AUDIT-3";
+    public const string Audit4 = "AUDIT-4";
+    public const string Ux1 = "UX-1";
+    public const string Ux2 = "UX-2";
+    public const string Ux3 = "UX-3";
+    public const string A11y1 = "A11Y-1";
+    public const string Api1 = "API-1";
+    public const string Api2 = "API-2";
+    public const string Api3 = "API-3";
+    public const string Api4 = "API-4";
+    public const string Api5 = "API-5";
+    public const string Data1 = "DATA-1";
+    public const string Data2 = "DATA-2";
+    public const string Hand1 = "HAND-1";
+    public const string Hand2 = "HAND-2";
+    public const string Hand3 = "HAND-3";
+    public const string Hand5 = "HAND-5";
+    public const string Hand4 = "HAND-4";
+    public const string Out1 = "OUT-1";
+    public const string Out2 = "OUT-2";
+    public const string Out3 = "OUT-3";
+    public const string Out4 = "OUT-4";
+    public const string Out5 = "OUT-5";
+
+    /// <summary>Every rule ID of the brief, in document order; violations sort by it.</summary>
+    public static IReadOnlyList<string> Order { get; } =
+    [
+        User1,
+        User2,
+        User3,
+        Res1,
+        Res2,
+        Res3,
+        Res4,
+        Res5,
+        Con1,
+        Con2,
+        Con3,
+        Con4,
+        Con5,
+        Con6,
+        Con7,
+        Con8,
+        Con9,
+        Con10,
+        Con11,
+        Book1,
+        Book2,
+        Book3,
+        Book4,
+        Book5,
+        Book6,
+        Book7,
+        Book8,
+        Book9,
+        Book10,
+        Util1,
+        Util2,
+        Util3,
+        Util4,
+        Agent1,
+        Agent2,
+        Agent3,
+        Agent4,
+        Agent5,
+        Agent6,
+        Agent7,
+        Audit1,
+        Audit2,
+        Audit3,
+        Audit4,
+        Ux1,
+        Ux2,
+        Ux3,
+        A11y1,
+        Api1,
+        Api2,
+        Api3,
+        Api4,
+        Api5,
+        Data1,
+        Data2,
+        Hand1,
+        Hand2,
+        Hand3,
+        Hand5,
+        Hand4,
+        Out1,
+        Out2,
+        Out3,
+        Out4,
+        Out5,
+    ];
+
+    private static readonly Dictionary<string, int> Positions =
+        Order.Select((ruleId, position) => (ruleId, position)).ToDictionary(pair => pair.ruleId, pair => pair.position, StringComparer.Ordinal);
+
+    internal static int PositionOf(string ruleId) =>
+        Positions.TryGetValue(ruleId, out var position) ? position : int.MaxValue;
+}
diff --git a/src/Aries.Bookings.Domain/Common/RuleViolation.cs b/src/Aries.Bookings.Domain/Common/RuleViolation.cs
new file mode 100644
index 0000000..deba71d
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Common/RuleViolation.cs
@@ -0,0 +1,7 @@
+namespace Aries.Bookings.Domain.Common;
+
+public sealed record RuleViolation(
+    string RuleId,
+    ViolationKind Kind,
+    string Message,
+    IReadOnlyDictionary<string, object?>? Extensions = null);
diff --git a/src/Aries.Bookings.Domain/Common/ViolationKind.cs b/src/Aries.Bookings.Domain/Common/ViolationKind.cs
new file mode 100644
index 0000000..4574ec0
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Common/ViolationKind.cs
@@ -0,0 +1,9 @@
+namespace Aries.Bookings.Domain.Common;
+
+public enum ViolationKind
+{
+    NotFound,
+    Forbidden,
+    Conflict,
+    BusinessRule,
+}
diff --git a/src/Aries.Bookings.Domain/Resources/Resource.cs b/src/Aries.Bookings.Domain/Resources/Resource.cs
new file mode 100644
index 0000000..4440a02
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Resources/Resource.cs
@@ -0,0 +1,61 @@
+namespace Aries.Bookings.Domain.Resources;
+
+public sealed class Resource
+{
+    private Resource(
+        Guid id,
+        string typeCode,
+        string name,
+        string location,
+        string description,
+        int? seats,
+        IReadOnlySet<RoomFeature> features,
+        string? plate,
+        bool isRetired,
+        DateTimeOffset? retiredAt)
+    {
+        Id = id;
+        TypeCode = typeCode;
+        Name = name;
+        Location = location;
+        Description = description;
+        Seats = seats;
+        Features = features;
+        Plate = plate;
+        IsRetired = isRetired;
+        RetiredAt = retiredAt;
+    }
+
+    public Guid Id { get; }
+
+    public string TypeCode { get; }
+
+    public string Name { get; }
+
+    public string Location { get; }
+
+    public string Description { get; }
+
+    public int? Seats { get; }
+
+    public IReadOnlySet<RoomFeature> Features { get; }
+
+    public string? Plate { get; }
+
+    public bool IsRetired { get; }
+
+    public DateTimeOffset? RetiredAt { get; }
+
+    public static Resource Restore(
+        Guid id,
+        string typeCode,
+        string name,
+        string location,
+        string description,
+        int? seats,
+        IReadOnlySet<RoomFeature> features,
+        string? plate,
+        bool isRetired,
+        DateTimeOffset? retiredAt) =>
+        new(id, typeCode, name, location, description, seats, features, plate, isRetired, retiredAt);
+}
diff --git a/src/Aries.Bookings.Domain/Resources/ResourceTypeCodes.cs b/src/Aries.Bookings.Domain/Resources/ResourceTypeCodes.cs
new file mode 100644
index 0000000..e5817ea
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Resources/ResourceTypeCodes.cs
@@ -0,0 +1,8 @@
+namespace Aries.Bookings.Domain.Resources;
+
+/// <summary>The <c>resource_types</c> codes (data-model C6). Catering is not a bookable resource type.</summary>
+public static class ResourceTypeCodes
+{
+    public const string Room = "Room";
+    public const string Car = "Car";
+}
diff --git a/src/Aries.Bookings.Domain/Resources/RoomFeature.cs b/src/Aries.Bookings.Domain/Resources/RoomFeature.cs
new file mode 100644
index 0000000..498dd63
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Resources/RoomFeature.cs
@@ -0,0 +1,8 @@
+namespace Aries.Bookings.Domain.Resources;
+
+public enum RoomFeature
+{
+    Screen,
+    VideoConference,
+    Whiteboard,
+}
diff --git a/src/Aries.Bookings.Domain/Users/Role.cs b/src/Aries.Bookings.Domain/Users/Role.cs
new file mode 100644
index 0000000..68adc01
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Users/Role.cs
@@ -0,0 +1,7 @@
+namespace Aries.Bookings.Domain.Users;
+
+public enum Role
+{
+    Admin,
+    Member,
+}
diff --git a/src/Aries.Bookings.Domain/Users/User.cs b/src/Aries.Bookings.Domain/Users/User.cs
new file mode 100644
index 0000000..b0a0f77
--- /dev/null
+++ b/src/Aries.Bookings.Domain/Users/User.cs
@@ -0,0 +1,45 @@
+namespace Aries.Bookings.Domain.Users;
+
+public sealed class User
+{
+    /// <summary>The flag the demo picker lists (architecture C9).</summary>
+    public const string DemoFlag = "demo";
+
+    /// <summary>The flag that CON-6 asks for and the API shows as <c>isDriver</c>.</summary>
+    public const string DriverFlag = "driver";
+
+    private User(Guid id, string name, string email, string passwordHash, Role role, IReadOnlySet<string> flags, bool isActive)
+    {
+        Id = id;
+        Name = name;
+        Email = email;
+        PasswordHash = passwordHash;
+        Role = role;
+        Flags = flags;
+        IsActive = isActive;
+    }
+
+    public Guid Id { get; }
+
+    public string Name { get; }
+
+    public string Email { get; }
+
+    public string PasswordHash { get; }
+
+    public Role Role { get; }
+
+    public IReadOnlySet<string> Flags { get; }
+
+    public bool IsActive { get; }
+
+    public static User Restore(
+        Guid id,
+        string name,
+        string email,
+        string passwordHash,
+        Role role,
+        IReadOnlySet<string> flags,
+        bool isActive) =>
+        new(id, name, email, passwordHash, role, flags, isActive);
+}
diff --git a/src/Aries.Bookings.Persistence/Aries.Bookings.Persistence.csproj b/src/Aries.Bookings.Persistence/Aries.Bookings.Persistence.csproj
new file mode 100644
index 0000000..af20dfa
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Aries.Bookings.Persistence.csproj
@@ -0,0 +1,14 @@
+<Project Sdk="Microsoft.NET.Sdk">
+  <ItemGroup>
+    <ProjectReference Include="..\Aries.Bookings.Services\Aries.Bookings.Services.csproj" />
+    <ProjectReference Include="..\Aries.Bookings.Domain\Aries.Bookings.Domain.csproj" />
+  </ItemGroup>
+  <ItemGroup>
+    <PackageReference Include="Microsoft.EntityFrameworkCore" />
+    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" PrivateAssets="all" />
+    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" />
+    <PackageReference Include="EFCore.NamingConventions" />
+    <PackageReference Include="Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore" />
+    <PackageReference Include="Riok.Mapperly" PrivateAssets="all" />
+  </ItemGroup>
+</Project>
diff --git a/src/Aries.Bookings.Persistence/BookingsDbContext.cs b/src/Aries.Bookings.Persistence/BookingsDbContext.cs
new file mode 100644
index 0000000..6dd028a
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/BookingsDbContext.cs
@@ -0,0 +1,10 @@
+using Microsoft.EntityFrameworkCore;
+
+namespace Aries.Bookings.Persistence;
+
+/// <summary>The one context: repositories, the audit log and the unit of work share it per request (architecture C7).</summary>
+public sealed class BookingsDbContext(DbContextOptions<BookingsDbContext> options) : DbContext(options)
+{
+    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
+        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingsDbContext).Assembly);
+}
diff --git a/src/Aries.Bookings.Persistence/BookingsDbContextFactory.cs b/src/Aries.Bookings.Persistence/BookingsDbContextFactory.cs
new file mode 100644
index 0000000..76dfecd
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/BookingsDbContextFactory.cs
@@ -0,0 +1,23 @@
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Design;
+
+namespace Aries.Bookings.Persistence;
+
+/// <summary>Design time only (<c>dotnet ef migrations add</c>); it never connects, but the connection string must still be set.</summary>
+internal sealed class BookingsDbContextFactory : IDesignTimeDbContextFactory<BookingsDbContext>
+{
+    private const string SettingName = "ConnectionStrings__Migrations";
+
+    public BookingsDbContext CreateDbContext(string[] args)
+    {
+        var connection = Environment.GetEnvironmentVariable(SettingName);
+        if (string.IsNullOrWhiteSpace(connection))
+        {
+            throw new InvalidOperationException($"{SettingName} is not set. Set it as an environment variable before running dotnet ef.");
+        }
+
+        var options = new DbContextOptionsBuilder<BookingsDbContext>();
+        PersistenceServiceCollectionExtensions.Configure(options, connection);
+        return new BookingsDbContext(options.Options);
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Configurations/IdempotencyKeyRecordConfiguration.cs b/src/Aries.Bookings.Persistence/Configurations/IdempotencyKeyRecordConfiguration.cs
new file mode 100644
index 0000000..0725204
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Configurations/IdempotencyKeyRecordConfiguration.cs
@@ -0,0 +1,30 @@
+using Aries.Bookings.Persistence.Records;
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Metadata.Builders;
+
+namespace Aries.Bookings.Persistence.Configurations;
+
+internal sealed class IdempotencyKeyRecordConfiguration : IEntityTypeConfiguration<IdempotencyKeyRecord>
+{
+    public void Configure(EntityTypeBuilder<IdempotencyKeyRecord> builder)
+    {
+        builder.ToTable(
+            "idempotency_keys",
+            table =>
+            {
+                table.HasCheckConstraint("ck_idempotency_keys_key_length", "char_length(key) BETWEEN 1 AND 64");
+                table.HasCheckConstraint("ck_idempotency_keys_expiry", "expires_at > created_at");
+            });
+        builder.HasKey(key => new { key.UserId, key.Key });
+        builder.Property(key => key.Key).IsRequired();
+        builder.Property(key => key.Method).IsRequired();
+        builder.Property(key => key.Route).IsRequired();
+        builder.Property(key => key.RequestHash).IsRequired();
+        builder.HasOne<UserRecord>()
+            .WithMany()
+            .HasForeignKey(key => key.UserId)
+            .HasConstraintName("fk_idempotency_keys_user")
+            .OnDelete(DeleteBehavior.Restrict);
+        builder.HasIndex(key => key.ExpiresAt).HasDatabaseName("ix_idempotency_keys_expires_at");
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Configurations/ResourceRecordConfiguration.cs b/src/Aries.Bookings.Persistence/Configurations/ResourceRecordConfiguration.cs
new file mode 100644
index 0000000..fde0441
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Configurations/ResourceRecordConfiguration.cs
@@ -0,0 +1,28 @@
+using Aries.Bookings.Persistence.Records;
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Metadata.Builders;
+
+namespace Aries.Bookings.Persistence.Configurations;
+
+internal sealed class ResourceRecordConfiguration : IEntityTypeConfiguration<ResourceRecord>
+{
+    public void Configure(EntityTypeBuilder<ResourceRecord> builder)
+    {
+        builder.ToTable("resources", table => table.HasCheckConstraint("ck_resources_seats", "seats IS NULL OR seats > 0"));
+        builder.HasKey(resource => resource.Id);
+        builder.Property(resource => resource.TypeCode).IsRequired();
+        builder.Property(resource => resource.Name).IsRequired();
+        builder.Property(resource => resource.NameKey).IsRequired();
+        builder.Property(resource => resource.Location).IsRequired();
+        builder.Property(resource => resource.Description).IsRequired();
+        builder.Property(resource => resource.Features).HasDefaultValueSql("'{}'");
+        builder.Property(resource => resource.CreatedAt).IsRequired();
+        builder.Property(resource => resource.Version).IsRowVersion();
+        builder.HasOne<ResourceTypeRecord>()
+            .WithMany()
+            .HasForeignKey(resource => resource.TypeCode)
+            .HasConstraintName("fk_resources_type")
+            .OnDelete(DeleteBehavior.Restrict);
+        builder.HasIndex(resource => new { resource.TypeCode, resource.NameKey }).IsUnique().HasDatabaseName("ux_resources_type_name");
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Configurations/ResourceTypeRecordConfiguration.cs b/src/Aries.Bookings.Persistence/Configurations/ResourceTypeRecordConfiguration.cs
new file mode 100644
index 0000000..4867eba
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Configurations/ResourceTypeRecordConfiguration.cs
@@ -0,0 +1,21 @@
+using Aries.Bookings.Persistence.Records;
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Metadata.Builders;
+
+namespace Aries.Bookings.Persistence.Configurations;
+
+internal sealed class ResourceTypeRecordConfiguration : IEntityTypeConfiguration<ResourceTypeRecord>
+{
+    public void Configure(EntityTypeBuilder<ResourceTypeRecord> builder)
+    {
+        builder.ToTable("resource_types");
+        builder.HasKey(type => type.Code);
+        builder.Property(type => type.Name).IsRequired();
+
+        // Catering is not a bookable type: its row only holds catering's constraint defaults (data-model C6).
+        builder.HasData(
+            new ResourceTypeRecord { Code = "Room", Name = "Room", IsTimeExclusive = true, HasSeats = true, HasFeatures = true, HasPlate = false },
+            new ResourceTypeRecord { Code = "Car", Name = "Car", IsTimeExclusive = true, HasSeats = true, HasFeatures = false, HasPlate = true },
+            new ResourceTypeRecord { Code = "Catering", Name = "Catering", IsTimeExclusive = false, HasSeats = false, HasFeatures = false, HasPlate = false });
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Configurations/UserRecordConfiguration.cs b/src/Aries.Bookings.Persistence/Configurations/UserRecordConfiguration.cs
new file mode 100644
index 0000000..f402b98
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Configurations/UserRecordConfiguration.cs
@@ -0,0 +1,23 @@
+using Aries.Bookings.Persistence.Records;
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Metadata.Builders;
+
+namespace Aries.Bookings.Persistence.Configurations;
+
+internal sealed class UserRecordConfiguration : IEntityTypeConfiguration<UserRecord>
+{
+    public void Configure(EntityTypeBuilder<UserRecord> builder)
+    {
+        builder.ToTable("users", table => table.HasCheckConstraint("ck_users_role", "role IN ('Admin', 'Member')"));
+        builder.HasKey(user => user.Id);
+        builder.Property(user => user.Name).IsRequired();
+        builder.Property(user => user.Email).IsRequired();
+        builder.Property(user => user.PasswordHash).IsRequired();
+        builder.Property(user => user.Role).IsRequired();
+        builder.Property(user => user.Flags).HasDefaultValueSql("'{}'");
+        builder.Property(user => user.IsActive).HasDefaultValue(true);
+        builder.Property(user => user.CreatedAt).IsRequired();
+        builder.Property(user => user.Version).IsRowVersion();
+        builder.HasIndex(user => user.Email).IsUnique().HasDatabaseName("ux_users_email");
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Mappers/ResourceMapper.cs b/src/Aries.Bookings.Persistence/Mappers/ResourceMapper.cs
new file mode 100644
index 0000000..edde6a8
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Mappers/ResourceMapper.cs
@@ -0,0 +1,32 @@
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Persistence.Records;
+using Riok.Mapperly.Abstractions;
+
+namespace Aries.Bookings.Persistence.Mappers;
+
+[Mapper]
+internal static partial class ResourceMapper
+{
+    /// <summary>For an add. The repository sets <c>NameKey</c> and <c>CreatedAt</c>; <c>Version</c> (xmin) belongs to the database.</summary>
+    [MapperIgnoreTarget(nameof(ResourceRecord.NameKey))]
+    [MapperIgnoreTarget(nameof(ResourceRecord.CreatedAt))]
+    [MapperIgnoreTarget(nameof(ResourceRecord.Version))]
+    public static partial ResourceRecord ToRecord(Resource resource);
+
+    [MapperIgnoreTarget(nameof(ResourceRecord.NameKey))]
+    [MapperIgnoreTarget(nameof(ResourceRecord.CreatedAt))]
+    [MapperIgnoreTarget(nameof(ResourceRecord.Version))]
+    public static partial void Apply(Resource resource, ResourceRecord record);
+
+    public static Resource ToDomain(ResourceRecord record) => Resource.Restore(
+        record.Id,
+        record.TypeCode,
+        record.Name,
+        record.Location,
+        record.Description,
+        record.Seats,
+        record.Features.Select(Enum.Parse<RoomFeature>).ToHashSet(),
+        record.Plate,
+        record.IsRetired,
+        record.RetiredAt);
+}
diff --git a/src/Aries.Bookings.Persistence/Mappers/UserMapper.cs b/src/Aries.Bookings.Persistence/Mappers/UserMapper.cs
new file mode 100644
index 0000000..2ec7a29
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Mappers/UserMapper.cs
@@ -0,0 +1,27 @@
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Persistence.Records;
+using Riok.Mapperly.Abstractions;
+
+namespace Aries.Bookings.Persistence.Mappers;
+
+[Mapper]
+internal static partial class UserMapper
+{
+    /// <summary>For an add. The repository sets <c>CreatedAt</c>; <c>Version</c> (xmin) belongs to the database.</summary>
+    [MapperIgnoreTarget(nameof(UserRecord.CreatedAt))]
+    [MapperIgnoreTarget(nameof(UserRecord.Version))]
+    public static partial UserRecord ToRecord(User user);
+
+    [MapperIgnoreTarget(nameof(UserRecord.CreatedAt))]
+    [MapperIgnoreTarget(nameof(UserRecord.Version))]
+    public static partial void Apply(User user, UserRecord record);
+
+    public static User ToDomain(UserRecord record) => User.Restore(
+        record.Id,
+        record.Name,
+        record.Email,
+        record.PasswordHash,
+        Enum.Parse<Role>(record.Role),
+        record.Flags.ToHashSet(StringComparer.Ordinal),
+        record.IsActive);
+}
diff --git a/src/Aries.Bookings.Persistence/Migrations/20261118113209_InitialSchema.Designer.cs b/src/Aries.Bookings.Persistence/Migrations/20261118113209_InitialSchema.Designer.cs
new file mode 100644
index 0000000..2047217
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Migrations/20261118113209_InitialSchema.Designer.cs
@@ -0,0 +1,312 @@
+﻿// <auto-generated />
+using System;
+using Aries.Bookings.Persistence;
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Infrastructure;
+using Microsoft.EntityFrameworkCore.Migrations;
+using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
+using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
+
+#nullable disable
+
+namespace Aries.Bookings.Persistence.Migrations
+{
+    [DbContext(typeof(BookingsDbContext))]
+    [Migration("20261118113209_InitialSchema")]
+    partial class InitialSchema
+    {
+        /// <inheritdoc />
+        protected override void BuildTargetModel(ModelBuilder modelBuilder)
+        {
+#pragma warning disable 612, 618
+            modelBuilder
+                .HasAnnotation("ProductVersion", "10.0.15")
+                .HasAnnotation("Relational:MaxIdentifierLength", 63);
+
+            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.IdempotencyKeyRecord", b =>
+                {
+                    b.Property<Guid>("UserId")
+                        .HasColumnType("uuid")
+                        .HasColumnName("user_id");
+
+                    b.Property<string>("Key")
+                        .HasColumnType("text")
+                        .HasColumnName("key");
+
+                    b.Property<DateTimeOffset>("CreatedAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("created_at");
+
+                    b.Property<DateTimeOffset>("ExpiresAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("expires_at");
+
+                    b.Property<string>("Location")
+                        .HasColumnType("text")
+                        .HasColumnName("location");
+
+                    b.Property<string>("Method")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("method");
+
+                    b.Property<string>("RequestHash")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("request_hash");
+
+                    b.Property<string>("ResponseBody")
+                        .HasColumnType("text")
+                        .HasColumnName("response_body");
+
+                    b.Property<string>("Route")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("route");
+
+                    b.Property<int?>("StatusCode")
+                        .HasColumnType("integer")
+                        .HasColumnName("status_code");
+
+                    b.HasKey("UserId", "Key")
+                        .HasName("pk_idempotency_keys");
+
+                    b.HasIndex("ExpiresAt")
+                        .HasDatabaseName("ix_idempotency_keys_expires_at");
+
+                    b.ToTable("idempotency_keys", null, t =>
+                        {
+                            t.HasCheckConstraint("ck_idempotency_keys_expiry", "expires_at > created_at");
+
+                            t.HasCheckConstraint("ck_idempotency_keys_key_length", "char_length(key) BETWEEN 1 AND 64");
+                        });
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.ResourceRecord", b =>
+                {
+                    b.Property<Guid>("Id")
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("uuid")
+                        .HasColumnName("id");
+
+                    b.Property<DateTimeOffset>("CreatedAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("created_at");
+
+                    b.Property<string>("Description")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("description");
+
+                    b.PrimitiveCollection<string[]>("Features")
+                        .IsRequired()
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("text[]")
+                        .HasColumnName("features")
+                        .HasDefaultValueSql("'{}'");
+
+                    b.Property<bool>("IsRetired")
+                        .HasColumnType("boolean")
+                        .HasColumnName("is_retired");
+
+                    b.Property<string>("Location")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("location");
+
+                    b.Property<string>("Name")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("name");
+
+                    b.Property<string>("NameKey")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("name_key");
+
+                    b.Property<string>("Plate")
+                        .HasColumnType("text")
+                        .HasColumnName("plate");
+
+                    b.Property<DateTimeOffset?>("RetiredAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("retired_at");
+
+                    b.Property<int?>("Seats")
+                        .HasColumnType("integer")
+                        .HasColumnName("seats");
+
+                    b.Property<string>("TypeCode")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("type_code");
+
+                    b.Property<uint>("Version")
+                        .IsConcurrencyToken()
+                        .ValueGeneratedOnAddOrUpdate()
+                        .HasColumnType("xid")
+                        .HasColumnName("xmin");
+
+                    b.HasKey("Id")
+                        .HasName("pk_resources");
+
+                    b.HasIndex("TypeCode", "NameKey")
+                        .IsUnique()
+                        .HasDatabaseName("ux_resources_type_name");
+
+                    b.ToTable("resources", null, t =>
+                        {
+                            t.HasCheckConstraint("ck_resources_seats", "seats IS NULL OR seats > 0");
+                        });
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.ResourceTypeRecord", b =>
+                {
+                    b.Property<string>("Code")
+                        .HasColumnType("text")
+                        .HasColumnName("code");
+
+                    b.Property<bool>("HasFeatures")
+                        .HasColumnType("boolean")
+                        .HasColumnName("has_features");
+
+                    b.Property<bool>("HasPlate")
+                        .HasColumnType("boolean")
+                        .HasColumnName("has_plate");
+
+                    b.Property<bool>("HasSeats")
+                        .HasColumnType("boolean")
+                        .HasColumnName("has_seats");
+
+                    b.Property<bool>("IsTimeExclusive")
+                        .HasColumnType("boolean")
+                        .HasColumnName("is_time_exclusive");
+
+                    b.Property<string>("Name")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("name");
+
+                    b.HasKey("Code")
+                        .HasName("pk_resource_types");
+
+                    b.ToTable("resource_types", (string)null);
+
+                    b.HasData(
+                        new
+                        {
+                            Code = "Room",
+                            HasFeatures = true,
+                            HasPlate = false,
+                            HasSeats = true,
+                            IsTimeExclusive = true,
+                            Name = "Room"
+                        },
+                        new
+                        {
+                            Code = "Car",
+                            HasFeatures = false,
+                            HasPlate = true,
+                            HasSeats = true,
+                            IsTimeExclusive = true,
+                            Name = "Car"
+                        },
+                        new
+                        {
+                            Code = "Catering",
+                            HasFeatures = false,
+                            HasPlate = false,
+                            HasSeats = false,
+                            IsTimeExclusive = false,
+                            Name = "Catering"
+                        });
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.UserRecord", b =>
+                {
+                    b.Property<Guid>("Id")
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("uuid")
+                        .HasColumnName("id");
+
+                    b.Property<DateTimeOffset>("CreatedAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("created_at");
+
+                    b.Property<string>("Email")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("email");
+
+                    b.PrimitiveCollection<string[]>("Flags")
+                        .IsRequired()
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("text[]")
+                        .HasColumnName("flags")
+                        .HasDefaultValueSql("'{}'");
+
+                    b.Property<bool>("IsActive")
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("boolean")
+                        .HasDefaultValue(true)
+                        .HasColumnName("is_active");
+
+                    b.Property<string>("Name")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("name");
+
+                    b.Property<string>("PasswordHash")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("password_hash");
+
+                    b.Property<string>("Role")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("role");
+
+                    b.Property<uint>("Version")
+                        .IsConcurrencyToken()
+                        .ValueGeneratedOnAddOrUpdate()
+                        .HasColumnType("xid")
+                        .HasColumnName("xmin");
+
+                    b.HasKey("Id")
+                        .HasName("pk_users");
+
+                    b.HasIndex("Email")
+                        .IsUnique()
+                        .HasDatabaseName("ux_users_email");
+
+                    b.ToTable("users", null, t =>
+                        {
+                            t.HasCheckConstraint("ck_users_role", "role IN ('Admin', 'Member')");
+                        });
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.IdempotencyKeyRecord", b =>
+                {
+                    b.HasOne("Aries.Bookings.Persistence.Records.UserRecord", null)
+                        .WithMany()
+                        .HasForeignKey("UserId")
+                        .OnDelete(DeleteBehavior.Restrict)
+                        .IsRequired()
+                        .HasConstraintName("fk_idempotency_keys_user");
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.ResourceRecord", b =>
+                {
+                    b.HasOne("Aries.Bookings.Persistence.Records.ResourceTypeRecord", null)
+                        .WithMany()
+                        .HasForeignKey("TypeCode")
+                        .OnDelete(DeleteBehavior.Restrict)
+                        .IsRequired()
+                        .HasConstraintName("fk_resources_type");
+                });
+#pragma warning restore 612, 618
+        }
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Migrations/20261118113209_InitialSchema.cs b/src/Aries.Bookings.Persistence/Migrations/20261118113209_InitialSchema.cs
new file mode 100644
index 0000000..94311c5
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Migrations/20261118113209_InitialSchema.cs
@@ -0,0 +1,160 @@
+﻿using System;
+using Microsoft.EntityFrameworkCore.Migrations;
+
+#nullable disable
+
+#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
+
+namespace Aries.Bookings.Persistence.Migrations
+{
+    /// <inheritdoc />
+    public partial class InitialSchema : Migration
+    {
+        /// <inheritdoc />
+        protected override void Up(MigrationBuilder migrationBuilder)
+        {
+            // BOOK-1's exclusion constraint (resource + time range) needs btree_gist; it lands with the bookings table.
+            // Installing it now proves the extension works on Neon before any feature depends on it (deployment C20 #1).
+            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");
+
+            migrationBuilder.CreateTable(
+                name: "resource_types",
+                columns: table => new
+                {
+                    code = table.Column<string>(type: "text", nullable: false),
+                    name = table.Column<string>(type: "text", nullable: false),
+                    is_time_exclusive = table.Column<bool>(type: "boolean", nullable: false),
+                    has_seats = table.Column<bool>(type: "boolean", nullable: false),
+                    has_features = table.Column<bool>(type: "boolean", nullable: false),
+                    has_plate = table.Column<bool>(type: "boolean", nullable: false)
+                },
+                constraints: table =>
+                {
+                    table.PrimaryKey("pk_resource_types", x => x.code);
+                });
+
+            migrationBuilder.CreateTable(
+                name: "users",
+                columns: table => new
+                {
+                    id = table.Column<Guid>(type: "uuid", nullable: false),
+                    name = table.Column<string>(type: "text", nullable: false),
+                    email = table.Column<string>(type: "text", nullable: false),
+                    password_hash = table.Column<string>(type: "text", nullable: false),
+                    role = table.Column<string>(type: "text", nullable: false),
+                    flags = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
+                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
+                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
+                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
+                },
+                constraints: table =>
+                {
+                    table.PrimaryKey("pk_users", x => x.id);
+                    table.CheckConstraint("ck_users_role", "role IN ('Admin', 'Member')");
+                });
+
+            migrationBuilder.CreateTable(
+                name: "resources",
+                columns: table => new
+                {
+                    id = table.Column<Guid>(type: "uuid", nullable: false),
+                    type_code = table.Column<string>(type: "text", nullable: false),
+                    name = table.Column<string>(type: "text", nullable: false),
+                    name_key = table.Column<string>(type: "text", nullable: false),
+                    location = table.Column<string>(type: "text", nullable: false),
+                    description = table.Column<string>(type: "text", nullable: false),
+                    seats = table.Column<int>(type: "integer", nullable: true),
+                    features = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
+                    plate = table.Column<string>(type: "text", nullable: true),
+                    is_retired = table.Column<bool>(type: "boolean", nullable: false),
+                    retired_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
+                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
+                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
+                },
+                constraints: table =>
+                {
+                    table.PrimaryKey("pk_resources", x => x.id);
+                    table.CheckConstraint("ck_resources_seats", "seats IS NULL OR seats > 0");
+                    table.ForeignKey(
+                        name: "fk_resources_type",
+                        column: x => x.type_code,
+                        principalTable: "resource_types",
+                        principalColumn: "code",
+                        onDelete: ReferentialAction.Restrict);
+                });
+
+            migrationBuilder.CreateTable(
+                name: "idempotency_keys",
+                columns: table => new
+                {
+                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
+                    key = table.Column<string>(type: "text", nullable: false),
+                    method = table.Column<string>(type: "text", nullable: false),
+                    route = table.Column<string>(type: "text", nullable: false),
+                    request_hash = table.Column<string>(type: "text", nullable: false),
+                    status_code = table.Column<int>(type: "integer", nullable: true),
+                    location = table.Column<string>(type: "text", nullable: true),
+                    response_body = table.Column<string>(type: "text", nullable: true),
+                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
+                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
+                },
+                constraints: table =>
+                {
+                    table.PrimaryKey("pk_idempotency_keys", x => new { x.user_id, x.key });
+                    table.CheckConstraint("ck_idempotency_keys_expiry", "expires_at > created_at");
+                    table.CheckConstraint("ck_idempotency_keys_key_length", "char_length(key) BETWEEN 1 AND 64");
+                    table.ForeignKey(
+                        name: "fk_idempotency_keys_user",
+                        column: x => x.user_id,
+                        principalTable: "users",
+                        principalColumn: "id",
+                        onDelete: ReferentialAction.Restrict);
+                });
+
+            migrationBuilder.InsertData(
+                table: "resource_types",
+                columns: new[] { "code", "has_features", "has_plate", "has_seats", "is_time_exclusive", "name" },
+                values: new object[,]
+                {
+                    { "Car", false, true, true, true, "Car" },
+                    { "Catering", false, false, false, false, "Catering" },
+                    { "Room", true, false, true, true, "Room" }
+                });
+
+            migrationBuilder.CreateIndex(
+                name: "ix_idempotency_keys_expires_at",
+                table: "idempotency_keys",
+                column: "expires_at");
+
+            migrationBuilder.CreateIndex(
+                name: "ux_resources_type_name",
+                table: "resources",
+                columns: new[] { "type_code", "name_key" },
+                unique: true);
+
+            migrationBuilder.CreateIndex(
+                name: "ux_users_email",
+                table: "users",
+                column: "email",
+                unique: true);
+        }
+
+        /// <inheritdoc />
+        protected override void Down(MigrationBuilder migrationBuilder)
+        {
+            migrationBuilder.DropTable(
+                name: "idempotency_keys");
+
+            migrationBuilder.DropTable(
+                name: "resources");
+
+            migrationBuilder.DropTable(
+                name: "users");
+
+            migrationBuilder.DropTable(
+                name: "resource_types");
+
+            migrationBuilder.Sql("DROP EXTENSION IF EXISTS btree_gist;");
+        }
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Migrations/BookingsDbContextModelSnapshot.cs b/src/Aries.Bookings.Persistence/Migrations/BookingsDbContextModelSnapshot.cs
new file mode 100644
index 0000000..dace422
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Migrations/BookingsDbContextModelSnapshot.cs
@@ -0,0 +1,309 @@
+﻿// <auto-generated />
+using System;
+using Aries.Bookings.Persistence;
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Infrastructure;
+using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
+using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
+
+#nullable disable
+
+namespace Aries.Bookings.Persistence.Migrations
+{
+    [DbContext(typeof(BookingsDbContext))]
+    partial class BookingsDbContextModelSnapshot : ModelSnapshot
+    {
+        protected override void BuildModel(ModelBuilder modelBuilder)
+        {
+#pragma warning disable 612, 618
+            modelBuilder
+                .HasAnnotation("ProductVersion", "10.0.15")
+                .HasAnnotation("Relational:MaxIdentifierLength", 63);
+
+            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.IdempotencyKeyRecord", b =>
+                {
+                    b.Property<Guid>("UserId")
+                        .HasColumnType("uuid")
+                        .HasColumnName("user_id");
+
+                    b.Property<string>("Key")
+                        .HasColumnType("text")
+                        .HasColumnName("key");
+
+                    b.Property<DateTimeOffset>("CreatedAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("created_at");
+
+                    b.Property<DateTimeOffset>("ExpiresAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("expires_at");
+
+                    b.Property<string>("Location")
+                        .HasColumnType("text")
+                        .HasColumnName("location");
+
+                    b.Property<string>("Method")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("method");
+
+                    b.Property<string>("RequestHash")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("request_hash");
+
+                    b.Property<string>("ResponseBody")
+                        .HasColumnType("text")
+                        .HasColumnName("response_body");
+
+                    b.Property<string>("Route")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("route");
+
+                    b.Property<int?>("StatusCode")
+                        .HasColumnType("integer")
+                        .HasColumnName("status_code");
+
+                    b.HasKey("UserId", "Key")
+                        .HasName("pk_idempotency_keys");
+
+                    b.HasIndex("ExpiresAt")
+                        .HasDatabaseName("ix_idempotency_keys_expires_at");
+
+                    b.ToTable("idempotency_keys", null, t =>
+                        {
+                            t.HasCheckConstraint("ck_idempotency_keys_expiry", "expires_at > created_at");
+
+                            t.HasCheckConstraint("ck_idempotency_keys_key_length", "char_length(key) BETWEEN 1 AND 64");
+                        });
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.ResourceRecord", b =>
+                {
+                    b.Property<Guid>("Id")
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("uuid")
+                        .HasColumnName("id");
+
+                    b.Property<DateTimeOffset>("CreatedAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("created_at");
+
+                    b.Property<string>("Description")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("description");
+
+                    b.PrimitiveCollection<string[]>("Features")
+                        .IsRequired()
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("text[]")
+                        .HasColumnName("features")
+                        .HasDefaultValueSql("'{}'");
+
+                    b.Property<bool>("IsRetired")
+                        .HasColumnType("boolean")
+                        .HasColumnName("is_retired");
+
+                    b.Property<string>("Location")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("location");
+
+                    b.Property<string>("Name")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("name");
+
+                    b.Property<string>("NameKey")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("name_key");
+
+                    b.Property<string>("Plate")
+                        .HasColumnType("text")
+                        .HasColumnName("plate");
+
+                    b.Property<DateTimeOffset?>("RetiredAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("retired_at");
+
+                    b.Property<int?>("Seats")
+                        .HasColumnType("integer")
+                        .HasColumnName("seats");
+
+                    b.Property<string>("TypeCode")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("type_code");
+
+                    b.Property<uint>("Version")
+                        .IsConcurrencyToken()
+                        .ValueGeneratedOnAddOrUpdate()
+                        .HasColumnType("xid")
+                        .HasColumnName("xmin");
+
+                    b.HasKey("Id")
+                        .HasName("pk_resources");
+
+                    b.HasIndex("TypeCode", "NameKey")
+                        .IsUnique()
+                        .HasDatabaseName("ux_resources_type_name");
+
+                    b.ToTable("resources", null, t =>
+                        {
+                            t.HasCheckConstraint("ck_resources_seats", "seats IS NULL OR seats > 0");
+                        });
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.ResourceTypeRecord", b =>
+                {
+                    b.Property<string>("Code")
+                        .HasColumnType("text")
+                        .HasColumnName("code");
+
+                    b.Property<bool>("HasFeatures")
+                        .HasColumnType("boolean")
+                        .HasColumnName("has_features");
+
+                    b.Property<bool>("HasPlate")
+                        .HasColumnType("boolean")
+                        .HasColumnName("has_plate");
+
+                    b.Property<bool>("HasSeats")
+                        .HasColumnType("boolean")
+                        .HasColumnName("has_seats");
+
+                    b.Property<bool>("IsTimeExclusive")
+                        .HasColumnType("boolean")
+                        .HasColumnName("is_time_exclusive");
+
+                    b.Property<string>("Name")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("name");
+
+                    b.HasKey("Code")
+                        .HasName("pk_resource_types");
+
+                    b.ToTable("resource_types", (string)null);
+
+                    b.HasData(
+                        new
+                        {
+                            Code = "Room",
+                            HasFeatures = true,
+                            HasPlate = false,
+                            HasSeats = true,
+                            IsTimeExclusive = true,
+                            Name = "Room"
+                        },
+                        new
+                        {
+                            Code = "Car",
+                            HasFeatures = false,
+                            HasPlate = true,
+                            HasSeats = true,
+                            IsTimeExclusive = true,
+                            Name = "Car"
+                        },
+                        new
+                        {
+                            Code = "Catering",
+                            HasFeatures = false,
+                            HasPlate = false,
+                            HasSeats = false,
+                            IsTimeExclusive = false,
+                            Name = "Catering"
+                        });
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.UserRecord", b =>
+                {
+                    b.Property<Guid>("Id")
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("uuid")
+                        .HasColumnName("id");
+
+                    b.Property<DateTimeOffset>("CreatedAt")
+                        .HasColumnType("timestamp with time zone")
+                        .HasColumnName("created_at");
+
+                    b.Property<string>("Email")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("email");
+
+                    b.PrimitiveCollection<string[]>("Flags")
+                        .IsRequired()
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("text[]")
+                        .HasColumnName("flags")
+                        .HasDefaultValueSql("'{}'");
+
+                    b.Property<bool>("IsActive")
+                        .ValueGeneratedOnAdd()
+                        .HasColumnType("boolean")
+                        .HasDefaultValue(true)
+                        .HasColumnName("is_active");
+
+                    b.Property<string>("Name")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("name");
+
+                    b.Property<string>("PasswordHash")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("password_hash");
+
+                    b.Property<string>("Role")
+                        .IsRequired()
+                        .HasColumnType("text")
+                        .HasColumnName("role");
+
+                    b.Property<uint>("Version")
+                        .IsConcurrencyToken()
+                        .ValueGeneratedOnAddOrUpdate()
+                        .HasColumnType("xid")
+                        .HasColumnName("xmin");
+
+                    b.HasKey("Id")
+                        .HasName("pk_users");
+
+                    b.HasIndex("Email")
+                        .IsUnique()
+                        .HasDatabaseName("ux_users_email");
+
+                    b.ToTable("users", null, t =>
+                        {
+                            t.HasCheckConstraint("ck_users_role", "role IN ('Admin', 'Member')");
+                        });
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.IdempotencyKeyRecord", b =>
+                {
+                    b.HasOne("Aries.Bookings.Persistence.Records.UserRecord", null)
+                        .WithMany()
+                        .HasForeignKey("UserId")
+                        .OnDelete(DeleteBehavior.Restrict)
+                        .IsRequired()
+                        .HasConstraintName("fk_idempotency_keys_user");
+                });
+
+            modelBuilder.Entity("Aries.Bookings.Persistence.Records.ResourceRecord", b =>
+                {
+                    b.HasOne("Aries.Bookings.Persistence.Records.ResourceTypeRecord", null)
+                        .WithMany()
+                        .HasForeignKey("TypeCode")
+                        .OnDelete(DeleteBehavior.Restrict)
+                        .IsRequired()
+                        .HasConstraintName("fk_resources_type");
+                });
+#pragma warning restore 612, 618
+        }
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/PersistenceServiceCollectionExtensions.cs b/src/Aries.Bookings.Persistence/PersistenceServiceCollectionExtensions.cs
new file mode 100644
index 0000000..39fd9ce
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/PersistenceServiceCollectionExtensions.cs
@@ -0,0 +1,55 @@
+using Aries.Bookings.Persistence.Records;
+using Aries.Bookings.Persistence.Repositories;
+using Aries.Bookings.Persistence.Seed;
+using Aries.Bookings.Services.Ports;
+using Microsoft.EntityFrameworkCore;
+using Microsoft.Extensions.Configuration;
+using Microsoft.Extensions.DependencyInjection;
+
+namespace Aries.Bookings.Persistence;
+
+public static class PersistenceServiceCollectionExtensions
+{
+    /// <summary>Registers the context on app traffic (<c>ConnectionStrings:Bookings</c>), the repositories and the readiness check.</summary>
+    public static IServiceCollection AddPersistence(this IServiceCollection services)
+    {
+        services.AddDbContext<BookingsDbContext>((provider, options) =>
+            Configure(options, ConnectionString(provider.GetRequiredService<IConfiguration>(), "Bookings")));
+        services.AddScoped<IUserRepository, UserRepository>();
+        services.AddScoped<IDemoAccountRepository, DemoAccountRepository>();
+        services.AddScoped<IResourceRepository, ResourceRepository>();
+        services.AddScoped<IUnitOfWork, UnitOfWork>();
+        services.AddHealthChecks().AddDbContextCheck<BookingsDbContext>("database");
+        return services;
+    }
+
+    /// <summary>
+    /// Start-up (architecture C11): migrates on the direct connection, seeds an empty database when a demo password
+    /// is given, and sweeps expired idempotency keys. The app does not listen until this returns.
+    /// </summary>
+    public static async Task MigrateDatabaseAsync(
+        this IServiceProvider services, string? seedDemoPassword, CancellationToken ct)
+    {
+        var clock = services.GetRequiredService<TimeProvider>();
+        var options = new DbContextOptionsBuilder<BookingsDbContext>();
+        Configure(options, ConnectionString(services.GetRequiredService<IConfiguration>(), "Migrations"));
+        if (seedDemoPassword is not null)
+        {
+            var hasher = services.GetRequiredService<IPasswordHasher>();
+            options.UseAsyncSeeding((context, _, token) =>
+                DemoSeed.RunAsync((BookingsDbContext)context, seedDemoPassword, hasher, clock.GetUtcNow(), token));
+        }
+
+        await using var db = new BookingsDbContext(options.Options);
+        await db.Database.MigrateAsync(ct);
+        var now = clock.GetUtcNow();
+        await db.Set<IdempotencyKeyRecord>().Where(key => key.ExpiresAt <= now).ExecuteDeleteAsync(ct);
+    }
+
+    private static string ConnectionString(IConfiguration configuration, string name) =>
+        configuration.GetConnectionString(name)
+        ?? throw new InvalidOperationException($"ConnectionStrings:{name} is not set. Set it as an environment variable or a user secret.");
+
+    internal static void Configure(DbContextOptionsBuilder options, string connectionString) =>
+        options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention();
+}
diff --git a/src/Aries.Bookings.Persistence/Records/IdempotencyKeyRecord.cs b/src/Aries.Bookings.Persistence/Records/IdempotencyKeyRecord.cs
new file mode 100644
index 0000000..c247480
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Records/IdempotencyKeyRecord.cs
@@ -0,0 +1,24 @@
+namespace Aries.Bookings.Persistence.Records;
+
+internal sealed class IdempotencyKeyRecord
+{
+    public Guid UserId { get; set; }
+
+    public string Key { get; set; } = string.Empty;
+
+    public string Method { get; set; } = string.Empty;
+
+    public string Route { get; set; } = string.Empty;
+
+    public string RequestHash { get; set; } = string.Empty;
+
+    public int? StatusCode { get; set; }
+
+    public string? Location { get; set; }
+
+    public string? ResponseBody { get; set; }
+
+    public DateTimeOffset CreatedAt { get; set; }
+
+    public DateTimeOffset ExpiresAt { get; set; }
+}
diff --git a/src/Aries.Bookings.Persistence/Records/ResourceRecord.cs b/src/Aries.Bookings.Persistence/Records/ResourceRecord.cs
new file mode 100644
index 0000000..00fba6c
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Records/ResourceRecord.cs
@@ -0,0 +1,30 @@
+namespace Aries.Bookings.Persistence.Records;
+
+internal sealed class ResourceRecord
+{
+    public Guid Id { get; set; }
+
+    public string TypeCode { get; set; } = string.Empty;
+
+    public string Name { get; set; } = string.Empty;
+
+    public string NameKey { get; set; } = string.Empty;
+
+    public string Location { get; set; } = string.Empty;
+
+    public string Description { get; set; } = string.Empty;
+
+    public int? Seats { get; set; }
+
+    public string[] Features { get; set; } = [];
+
+    public string? Plate { get; set; }
+
+    public bool IsRetired { get; set; }
+
+    public DateTimeOffset? RetiredAt { get; set; }
+
+    public DateTimeOffset CreatedAt { get; set; }
+
+    public uint Version { get; set; }
+}
diff --git a/src/Aries.Bookings.Persistence/Records/ResourceTypeRecord.cs b/src/Aries.Bookings.Persistence/Records/ResourceTypeRecord.cs
new file mode 100644
index 0000000..bb3a1bb
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Records/ResourceTypeRecord.cs
@@ -0,0 +1,16 @@
+namespace Aries.Bookings.Persistence.Records;
+
+internal sealed class ResourceTypeRecord
+{
+    public string Code { get; set; } = string.Empty;
+
+    public string Name { get; set; } = string.Empty;
+
+    public bool IsTimeExclusive { get; set; }
+
+    public bool HasSeats { get; set; }
+
+    public bool HasFeatures { get; set; }
+
+    public bool HasPlate { get; set; }
+}
diff --git a/src/Aries.Bookings.Persistence/Records/UserRecord.cs b/src/Aries.Bookings.Persistence/Records/UserRecord.cs
new file mode 100644
index 0000000..3457c14
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Records/UserRecord.cs
@@ -0,0 +1,22 @@
+namespace Aries.Bookings.Persistence.Records;
+
+internal sealed class UserRecord
+{
+    public Guid Id { get; set; }
+
+    public string Name { get; set; } = string.Empty;
+
+    public string Email { get; set; } = string.Empty;
+
+    public string PasswordHash { get; set; } = string.Empty;
+
+    public string Role { get; set; } = string.Empty;
+
+    public string[] Flags { get; set; } = [];
+
+    public bool IsActive { get; set; }
+
+    public DateTimeOffset CreatedAt { get; set; }
+
+    public uint Version { get; set; }
+}
diff --git a/src/Aries.Bookings.Persistence/Repositories/DemoAccountRepository.cs b/src/Aries.Bookings.Persistence/Repositories/DemoAccountRepository.cs
new file mode 100644
index 0000000..1db5729
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Repositories/DemoAccountRepository.cs
@@ -0,0 +1,21 @@
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Persistence.Mappers;
+using Aries.Bookings.Persistence.Records;
+using Aries.Bookings.Services.Ports;
+using Microsoft.EntityFrameworkCore;
+
+namespace Aries.Bookings.Persistence.Repositories;
+
+internal sealed class DemoAccountRepository(BookingsDbContext db) : IDemoAccountRepository
+{
+    public async Task<IReadOnlyList<User>> ListAsync(CancellationToken ct)
+    {
+        var records = await db.Set<UserRecord>()
+            .AsNoTracking()
+            .Where(user => user.IsActive && user.Flags.Contains(User.DemoFlag))
+            .OrderBy(user => user.Role)
+            .ThenBy(user => user.Name)
+            .ToListAsync(ct);
+        return [.. records.Select(UserMapper.ToDomain)];
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Repositories/ResourceRepository.cs b/src/Aries.Bookings.Persistence/Repositories/ResourceRepository.cs
new file mode 100644
index 0000000..4509098
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Repositories/ResourceRepository.cs
@@ -0,0 +1,30 @@
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Persistence.Mappers;
+using Aries.Bookings.Persistence.Records;
+using Aries.Bookings.Services;
+using Aries.Bookings.Services.Ports;
+using Microsoft.EntityFrameworkCore;
+
+namespace Aries.Bookings.Persistence.Repositories;
+
+internal sealed class ResourceRepository(BookingsDbContext db) : IResourceRepository
+{
+    public async Task<Page<Resource>> ListAsync(ResourceQuery query, CancellationToken ct)
+    {
+        var matching = db.Set<ResourceRecord>()
+            .AsNoTracking()
+            .Where(resource => query.IncludeRetired || !resource.IsRetired)
+            .Where(resource => query.TypeCode == null || resource.TypeCode == query.TypeCode)
+            .Where(resource => query.Location == null || resource.Location == query.Location);
+
+        var totalCount = await matching.CountAsync(ct);
+        var records = await matching
+            .OrderBy(resource => resource.Name)
+            .ThenBy(resource => resource.Id)
+            .Skip((query.PageNumber - 1) * query.PageSize)
+            .Take(query.PageSize)
+            .ToListAsync(ct);
+
+        return new Page<Resource>([.. records.Select(ResourceMapper.ToDomain)], query.PageNumber, query.PageSize, totalCount);
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Repositories/UnitOfWork.cs b/src/Aries.Bookings.Persistence/Repositories/UnitOfWork.cs
new file mode 100644
index 0000000..4704da5
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Repositories/UnitOfWork.cs
@@ -0,0 +1,23 @@
+using Aries.Bookings.Services.Ports;
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Storage;
+
+namespace Aries.Bookings.Persistence.Repositories;
+
+internal sealed class UnitOfWork(BookingsDbContext db) : IUnitOfWork
+{
+    private IDbContextTransaction? transaction;
+
+    public async Task BeginAsync(CancellationToken ct) => transaction ??= await db.Database.BeginTransactionAsync(ct);
+
+    public async Task SaveChangesAsync(CancellationToken ct)
+    {
+        await db.SaveChangesAsync(ct);
+        if (transaction is not null)
+        {
+            await transaction.CommitAsync(ct);
+            await transaction.DisposeAsync();
+            transaction = null;
+        }
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Repositories/UserRepository.cs b/src/Aries.Bookings.Persistence/Repositories/UserRepository.cs
new file mode 100644
index 0000000..c85e3dc
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Repositories/UserRepository.cs
@@ -0,0 +1,22 @@
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Persistence.Mappers;
+using Aries.Bookings.Persistence.Records;
+using Aries.Bookings.Services.Ports;
+using Microsoft.EntityFrameworkCore;
+
+namespace Aries.Bookings.Persistence.Repositories;
+
+internal sealed class UserRepository(BookingsDbContext db) : IUserRepository
+{
+    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
+    {
+        var record = await db.Set<UserRecord>().AsNoTracking().SingleOrDefaultAsync(user => user.Id == id, ct);
+        return record is null ? null : UserMapper.ToDomain(record);
+    }
+
+    public async Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct)
+    {
+        var record = await db.Set<UserRecord>().AsNoTracking().SingleOrDefaultAsync(user => user.Email == normalisedEmail, ct);
+        return record is null ? null : UserMapper.ToDomain(record);
+    }
+}
diff --git a/src/Aries.Bookings.Persistence/Seed/DemoSeed.cs b/src/Aries.Bookings.Persistence/Seed/DemoSeed.cs
new file mode 100644
index 0000000..b5418ab
--- /dev/null
+++ b/src/Aries.Bookings.Persistence/Seed/DemoSeed.cs
@@ -0,0 +1,91 @@
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Persistence.Records;
+using Aries.Bookings.Services.Ports;
+using Microsoft.EntityFrameworkCore;
+
+namespace Aries.Bookings.Persistence.Seed;
+
+/// <summary>
+/// DATA-2, the part that exists in F2: demo users and resources (data-model C10). Writes records directly and only
+/// into an empty <c>users</c> table, so a restart never duplicates anything. Every account shares one password,
+/// stored hashed; later features add their own seed rows beside these.
+/// </summary>
+internal static class DemoSeed
+{
+    private const string Office = "London office";
+
+    private sealed record SeedUser(int Number, string Name, string Email, Role Role, string[] Flags, bool IsActive);
+
+    private sealed record SeedResource(
+        int Number, string Type, string Name, string Description, int Seats, RoomFeature[] Features, string? Plate);
+
+    private static readonly SeedUser[] Users =
+    [
+        new(1, "Priya Shah", "priya.shah@example.com", Role.Admin, [User.DemoFlag], true),
+        new(2, "Sam Okafor", "sam.okafor@example.com", Role.Member, [User.DriverFlag, User.DemoFlag], true),
+        new(3, "Maya Chen", "maya.chen@example.com", Role.Member, [User.DriverFlag], true),
+        new(4, "Jordan Lee", "jordan.lee@example.com", Role.Member, [], true),
+        new(5, "Tom Hughes", "tom.hughes@example.com", Role.Member, [], true),
+        new(6, "Aisha Rahman", "aisha.rahman@example.com", Role.Member, [], true),
+        new(7, "Ben Carter", "ben.carter@example.com", Role.Member, [], true),
+        new(8, "Lucy Evans", "lucy.evans@example.com", Role.Member, [], false),
+    ];
+
+    private static readonly SeedResource[] Resources =
+    [
+        new(1, "Room", "Board Room", "L5, 12 seats", 12, [RoomFeature.Screen, RoomFeature.VideoConference, RoomFeature.Whiteboard], null),
+        new(2, "Room", "Thames", "L4, 8 seats", 8, [RoomFeature.Screen, RoomFeature.VideoConference], null),
+        new(3, "Room", "Kew", "L4, 6 seats", 6, [RoomFeature.Screen, RoomFeature.Whiteboard], null),
+        new(4, "Room", "Hampstead", "L3, 4 seats", 4, [RoomFeature.Screen], null),
+        new(5, "Room", "Focus Pod 1", "L3, 2 seats", 2, [], null),
+        new(6, "Room", "Focus Pod 2", "L3, 2 seats", 2, [], null),
+        new(7, "Car", "Pool Car 1", "5 seats", 5, [], "AR24 BKA"),
+        new(8, "Car", "Pool Car 2", "5 seats", 5, [], "AR24 BKB"),
+        new(9, "Car", "Van", "3 seats", 3, [], "AR73 VAN"),
+    ];
+
+    public static async Task RunAsync(
+        BookingsDbContext db, string demoPassword, IPasswordHasher hasher, DateTimeOffset now, CancellationToken ct)
+    {
+        if (await db.Set<UserRecord>().AnyAsync(ct))
+        {
+            return;
+        }
+
+        var passwordHash = hasher.Hash(demoPassword);
+        db.Set<UserRecord>().AddRange(Users.Select(user => ToRecord(user, passwordHash, now)));
+        db.Set<ResourceRecord>().AddRange(Resources.Select(resource => ToRecord(resource, now)));
+        await db.SaveChangesAsync(ct);
+    }
+
+    /// <summary>Fixed ids, so every fresh database looks the same and the design fixtures line up.</summary>
+    private static Guid SeedId(int kind, int number) => new($"00000000-0000-4000-8000-{kind}{number:D11}");
+
+    private static UserRecord ToRecord(SeedUser user, string passwordHash, DateTimeOffset now) => new()
+    {
+        Id = SeedId(1, user.Number),
+        Name = user.Name,
+        Email = user.Email,
+        PasswordHash = passwordHash,
+        Role = user.Role.ToString(),
+        Flags = user.Flags,
+        IsActive = user.IsActive,
+        CreatedAt = now,
+    };
+
+    private static ResourceRecord ToRecord(SeedResource resource, DateTimeOffset now) => new()
+    {
+        Id = SeedId(2, resource.Number),
+        TypeCode = resource.Type,
+        Name = resource.Name,
+        NameKey = resource.Name.Trim().ToLowerInvariant(),
+        Location = Office,
+        Description = resource.Description,
+        Seats = resource.Seats,
+        Features = [.. resource.Features.Select(feature => feature.ToString())],
+        Plate = resource.Plate,
+        IsRetired = false,
+        CreatedAt = now,
+    };
+}
diff --git a/src/Aries.Bookings.Services/Actor.cs b/src/Aries.Bookings.Services/Actor.cs
new file mode 100644
index 0000000..b64fae7
--- /dev/null
+++ b/src/Aries.Bookings.Services/Actor.cs
@@ -0,0 +1,6 @@
+using Aries.Bookings.Domain.Audit;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Services;
+
+public sealed record Actor(Guid UserId, Role Role, Channel Channel, Guid? AssistantMessageId);
diff --git a/src/Aries.Bookings.Services/Aries.Bookings.Services.csproj b/src/Aries.Bookings.Services/Aries.Bookings.Services.csproj
new file mode 100644
index 0000000..0ce7814
--- /dev/null
+++ b/src/Aries.Bookings.Services/Aries.Bookings.Services.csproj
@@ -0,0 +1,5 @@
+<Project Sdk="Microsoft.NET.Sdk">
+  <ItemGroup>
+    <ProjectReference Include="..\Aries.Bookings.Domain\Aries.Bookings.Domain.csproj" />
+  </ItemGroup>
+</Project>
diff --git a/src/Aries.Bookings.Services/AuthService.cs b/src/Aries.Bookings.Services/AuthService.cs
new file mode 100644
index 0000000..69b57cb
--- /dev/null
+++ b/src/Aries.Bookings.Services/AuthService.cs
@@ -0,0 +1,36 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Ports;
+
+namespace Aries.Bookings.Services;
+
+public sealed class AuthService(IUserRepository users, IPasswordHasher passwordHasher) : IAuthService
+{
+    public async Task<Result<User>> SignInAsync(string email, string password, CancellationToken ct)
+    {
+        var user = await users.FindByEmailAsync(email.Trim().ToLowerInvariant(), ct);
+        var accepted = user is { IsActive: true } && passwordHasher.Verify(user.PasswordHash, password);
+
+        // One failure for an unknown email, a wrong password and a deactivated user: no account probing (USER-2, USER-3).
+        return accepted
+            ? Result<User>.Success(user!)
+            : Result<User>.Failure(new RuleViolation(
+                RuleIds.User2,
+                ViolationKind.Forbidden,
+                "The email or password is wrong. Check both and try again."));
+    }
+
+    public async Task<Result<User>> SignInDemoAsync(Guid userId, CancellationToken ct)
+    {
+        var user = await users.GetByIdAsync(userId, ct);
+        if (user is not { IsActive: true } || !user.Flags.Contains(User.DemoFlag))
+        {
+            return Result<User>.Failure(new RuleViolation(
+                RuleIds.User2,
+                ViolationKind.NotFound,
+                $"No demo account {userId} exists. Pick one from the demo account list."));
+        }
+
+        return Result<User>.Success(user);
+    }
+}
diff --git a/src/Aries.Bookings.Services/ConflictReason.cs b/src/Aries.Bookings.Services/ConflictReason.cs
new file mode 100644
index 0000000..0996b0f
--- /dev/null
+++ b/src/Aries.Bookings.Services/ConflictReason.cs
@@ -0,0 +1,9 @@
+namespace Aries.Bookings.Services;
+
+public enum ConflictReason
+{
+    Overlap,
+    DuplicateEmail,
+    DuplicateName,
+    Concurrency,
+}
diff --git a/src/Aries.Bookings.Services/DemoAccountService.cs b/src/Aries.Bookings.Services/DemoAccountService.cs
new file mode 100644
index 0000000..566b96e
--- /dev/null
+++ b/src/Aries.Bookings.Services/DemoAccountService.cs
@@ -0,0 +1,11 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Ports;
+
+namespace Aries.Bookings.Services;
+
+public sealed class DemoAccountService(IDemoAccountRepository demoAccounts) : IDemoAccountService
+{
+    public async Task<Result<IReadOnlyList<User>>> ListAsync(CancellationToken ct) =>
+        Result<IReadOnlyList<User>>.Success(await demoAccounts.ListAsync(ct));
+}
diff --git a/src/Aries.Bookings.Services/IAuthService.cs b/src/Aries.Bookings.Services/IAuthService.cs
new file mode 100644
index 0000000..87494a9
--- /dev/null
+++ b/src/Aries.Bookings.Services/IAuthService.cs
@@ -0,0 +1,11 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Services;
+
+public interface IAuthService
+{
+    Task<Result<User>> SignInAsync(string email, string password, CancellationToken ct);
+
+    Task<Result<User>> SignInDemoAsync(Guid userId, CancellationToken ct);
+}
diff --git a/src/Aries.Bookings.Services/IDemoAccountService.cs b/src/Aries.Bookings.Services/IDemoAccountService.cs
new file mode 100644
index 0000000..5ad6e81
--- /dev/null
+++ b/src/Aries.Bookings.Services/IDemoAccountService.cs
@@ -0,0 +1,9 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Services;
+
+public interface IDemoAccountService
+{
+    Task<Result<IReadOnlyList<User>>> ListAsync(CancellationToken ct);
+}
diff --git a/src/Aries.Bookings.Services/IResourceService.cs b/src/Aries.Bookings.Services/IResourceService.cs
new file mode 100644
index 0000000..f7bdaca
--- /dev/null
+++ b/src/Aries.Bookings.Services/IResourceService.cs
@@ -0,0 +1,9 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Resources;
+
+namespace Aries.Bookings.Services;
+
+public interface IResourceService
+{
+    Task<Result<Page<Resource>>> ListAsync(Actor actor, ResourceQuery query, CancellationToken ct);
+}
diff --git a/src/Aries.Bookings.Services/IUserService.cs b/src/Aries.Bookings.Services/IUserService.cs
new file mode 100644
index 0000000..22bbd1f
--- /dev/null
+++ b/src/Aries.Bookings.Services/IUserService.cs
@@ -0,0 +1,9 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Services;
+
+public interface IUserService
+{
+    Task<Result<User>> GetCurrentUserAsync(Actor actor, CancellationToken ct);
+}
diff --git a/src/Aries.Bookings.Services/Page.cs b/src/Aries.Bookings.Services/Page.cs
new file mode 100644
index 0000000..dfb3645
--- /dev/null
+++ b/src/Aries.Bookings.Services/Page.cs
@@ -0,0 +1,3 @@
+namespace Aries.Bookings.Services;
+
+public sealed record Page<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalCount);
diff --git a/src/Aries.Bookings.Services/PersistenceConflictException.cs b/src/Aries.Bookings.Services/PersistenceConflictException.cs
new file mode 100644
index 0000000..e20c6e3
--- /dev/null
+++ b/src/Aries.Bookings.Services/PersistenceConflictException.cs
@@ -0,0 +1,13 @@
+namespace Aries.Bookings.Services;
+
+/// <summary>A database constraint refused a save (Postgres 23P01 or 23505, or a stale xmin); architecture C5.</summary>
+public sealed class PersistenceConflictException : Exception
+{
+    public PersistenceConflictException(ConflictReason reason, Exception? innerException = null)
+        : base($"The save conflicted with existing data: {reason}.", innerException)
+    {
+        Reason = reason;
+    }
+
+    public ConflictReason Reason { get; }
+}
diff --git a/src/Aries.Bookings.Services/Ports/IAuditLog.cs b/src/Aries.Bookings.Services/Ports/IAuditLog.cs
new file mode 100644
index 0000000..3e392cf
--- /dev/null
+++ b/src/Aries.Bookings.Services/Ports/IAuditLog.cs
@@ -0,0 +1,9 @@
+using Aries.Bookings.Domain.Audit;
+
+namespace Aries.Bookings.Services.Ports;
+
+/// <summary>Append-only: the one method is the whole port (architecture C7, A11).</summary>
+public interface IAuditLog
+{
+    void Add(AuditEntry entry);
+}
diff --git a/src/Aries.Bookings.Services/Ports/IDemoAccountRepository.cs b/src/Aries.Bookings.Services/Ports/IDemoAccountRepository.cs
new file mode 100644
index 0000000..0b04c04
--- /dev/null
+++ b/src/Aries.Bookings.Services/Ports/IDemoAccountRepository.cs
@@ -0,0 +1,9 @@
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Services.Ports;
+
+public interface IDemoAccountRepository
+{
+    /// <summary>The active users flagged <see cref="User.DemoFlag"/>, in a stable order.</summary>
+    Task<IReadOnlyList<User>> ListAsync(CancellationToken ct);
+}
diff --git a/src/Aries.Bookings.Services/Ports/IPasswordHasher.cs b/src/Aries.Bookings.Services/Ports/IPasswordHasher.cs
new file mode 100644
index 0000000..8df6a7e
--- /dev/null
+++ b/src/Aries.Bookings.Services/Ports/IPasswordHasher.cs
@@ -0,0 +1,8 @@
+namespace Aries.Bookings.Services.Ports;
+
+public interface IPasswordHasher
+{
+    string Hash(string password);
+
+    bool Verify(string passwordHash, string password);
+}
diff --git a/src/Aries.Bookings.Services/Ports/IResourceRepository.cs b/src/Aries.Bookings.Services/Ports/IResourceRepository.cs
new file mode 100644
index 0000000..0fba539
--- /dev/null
+++ b/src/Aries.Bookings.Services/Ports/IResourceRepository.cs
@@ -0,0 +1,8 @@
+using Aries.Bookings.Domain.Resources;
+
+namespace Aries.Bookings.Services.Ports;
+
+public interface IResourceRepository
+{
+    Task<Page<Resource>> ListAsync(ResourceQuery query, CancellationToken ct);
+}
diff --git a/src/Aries.Bookings.Services/Ports/IUnitOfWork.cs b/src/Aries.Bookings.Services/Ports/IUnitOfWork.cs
new file mode 100644
index 0000000..012ec31
--- /dev/null
+++ b/src/Aries.Bookings.Services/Ports/IUnitOfWork.cs
@@ -0,0 +1,10 @@
+namespace Aries.Bookings.Services.Ports;
+
+/// <summary>The one save per use case (architecture C7): the change and its audit entry commit together.</summary>
+public interface IUnitOfWork
+{
+    /// <summary>Opens the transaction first when a use case must lock rows before it reads (CON-8).</summary>
+    Task BeginAsync(CancellationToken ct);
+
+    Task SaveChangesAsync(CancellationToken ct);
+}
diff --git a/src/Aries.Bookings.Services/Ports/IUserRepository.cs b/src/Aries.Bookings.Services/Ports/IUserRepository.cs
new file mode 100644
index 0000000..58c991e
--- /dev/null
+++ b/src/Aries.Bookings.Services/Ports/IUserRepository.cs
@@ -0,0 +1,10 @@
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Services.Ports;
+
+public interface IUserRepository
+{
+    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
+
+    Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct);
+}
diff --git a/src/Aries.Bookings.Services/ResourceQuery.cs b/src/Aries.Bookings.Services/ResourceQuery.cs
new file mode 100644
index 0000000..61dd3de
--- /dev/null
+++ b/src/Aries.Bookings.Services/ResourceQuery.cs
@@ -0,0 +1,3 @@
+namespace Aries.Bookings.Services;
+
+public sealed record ResourceQuery(string? TypeCode, string? Location, bool IncludeRetired, int PageNumber, int PageSize);
diff --git a/src/Aries.Bookings.Services/ResourceService.cs b/src/Aries.Bookings.Services/ResourceService.cs
new file mode 100644
index 0000000..4993dbf
--- /dev/null
+++ b/src/Aries.Bookings.Services/ResourceService.cs
@@ -0,0 +1,16 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Ports;
+
+namespace Aries.Bookings.Services;
+
+public sealed class ResourceService(IResourceRepository resources) : IResourceService
+{
+    public async Task<Result<Page<Resource>>> ListAsync(Actor actor, ResourceQuery query, CancellationToken ct)
+    {
+        // Members never see retired resources, whatever they ask for (api-contract C8.3).
+        var allowed = query with { IncludeRetired = query.IncludeRetired && actor.Role == Role.Admin };
+        return Result<Page<Resource>>.Success(await resources.ListAsync(allowed, ct));
+    }
+}
diff --git a/src/Aries.Bookings.Services/UserService.cs b/src/Aries.Bookings.Services/UserService.cs
new file mode 100644
index 0000000..34ca112
--- /dev/null
+++ b/src/Aries.Bookings.Services/UserService.cs
@@ -0,0 +1,19 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Ports;
+
+namespace Aries.Bookings.Services;
+
+public sealed class UserService(IUserRepository users) : IUserService
+{
+    public async Task<Result<User>> GetCurrentUserAsync(Actor actor, CancellationToken ct)
+    {
+        var user = await users.GetByIdAsync(actor.UserId, ct);
+        return user is null
+            ? Result<User>.Failure(new RuleViolation(
+                RuleIds.User2,
+                ViolationKind.NotFound,
+                $"No user {actor.UserId} exists. Sign in again."))
+            : Result<User>.Success(user);
+    }
+}
diff --git a/src/Aries.Bookings.Web/.editorconfig b/src/Aries.Bookings.Web/.editorconfig
new file mode 100644
index 0000000..f166060
--- /dev/null
+++ b/src/Aries.Bookings.Web/.editorconfig
@@ -0,0 +1,17 @@
+# Editor configuration, see https://editorconfig.org
+root = true
+
+[*]
+charset = utf-8
+indent_style = space
+indent_size = 2
+insert_final_newline = true
+trim_trailing_whitespace = true
+
+[*.ts]
+quote_type = single
+ij_typescript_use_double_quotes = false
+
+[*.md]
+max_line_length = off
+trim_trailing_whitespace = false
diff --git a/src/Aries.Bookings.Web/.gitignore b/src/Aries.Bookings.Web/.gitignore
new file mode 100644
index 0000000..854acd5
--- /dev/null
+++ b/src/Aries.Bookings.Web/.gitignore
@@ -0,0 +1,44 @@
+# See https://docs.github.com/get-started/getting-started-with-git/ignoring-files for more about ignoring files.
+
+# Compiled output
+/dist
+/tmp
+/out-tsc
+/bazel-out
+
+# Node
+/node_modules
+npm-debug.log
+yarn-error.log
+
+# IDEs and editors
+.idea/
+.project
+.classpath
+.c9/
+*.launch
+.settings/
+*.sublime-workspace
+
+# Visual Studio Code
+.vscode/*
+!.vscode/settings.json
+!.vscode/tasks.json
+!.vscode/launch.json
+!.vscode/extensions.json
+!.vscode/mcp.json
+.history/*
+
+# Miscellaneous
+/.angular/cache
+.sass-cache/
+/connect.lock
+/coverage
+/libpeerconnection.log
+testem.log
+/typings
+__screenshots__/
+
+# System files
+.DS_Store
+Thumbs.db
diff --git a/src/Aries.Bookings.Web/angular.json b/src/Aries.Bookings.Web/angular.json
new file mode 100644
index 0000000..e3d3598
--- /dev/null
+++ b/src/Aries.Bookings.Web/angular.json
@@ -0,0 +1,85 @@
+{
+  "$schema": "./node_modules/@angular/cli/lib/config/schema.json",
+  "version": 1,
+  "cli": {
+    "packageManager": "npm",
+    "schematicCollections": [
+      "angular-eslint"
+    ]
+  },
+  "newProjectRoot": "projects",
+  "projects": {
+    "aries-bookings-web": {
+      "projectType": "application",
+      "schematics": {},
+      "root": "",
+      "sourceRoot": "src",
+      "prefix": "app",
+      "architect": {
+        "build": {
+          "builder": "@angular/build:application",
+          "options": {
+            "browser": "src/main.ts",
+            "tsConfig": "tsconfig.app.json",
+            "assets": [
+              {
+                "glob": "**/*",
+                "input": "public"
+              }
+            ],
+            "styles": [
+              "src/styles.css"
+            ]
+          },
+          "configurations": {
+            "production": {
+              "budgets": [
+                {
+                  "type": "initial",
+                  "maximumWarning": "500kB",
+                  "maximumError": "1MB"
+                },
+                {
+                  "type": "anyComponentStyle",
+                  "maximumWarning": "4kB",
+                  "maximumError": "8kB"
+                }
+              ],
+              "outputHashing": "all"
+            },
+            "development": {
+              "optimization": false,
+              "extractLicenses": false,
+              "sourceMap": true
+            }
+          },
+          "defaultConfiguration": "production"
+        },
+        "serve": {
+          "builder": "@angular/build:dev-server",
+          "configurations": {
+            "production": {
+              "buildTarget": "aries-bookings-web:build:production"
+            },
+            "development": {
+              "buildTarget": "aries-bookings-web:build:development"
+            }
+          },
+          "defaultConfiguration": "development"
+        },
+        "test": {
+          "builder": "@angular/build:unit-test"
+        },
+        "lint": {
+          "builder": "@angular-eslint/builder:lint",
+          "options": {
+            "lintFilePatterns": [
+              "src/**/*.ts",
+              "src/**/*.html"
+            ]
+          }
+        }
+      }
+    }
+  }
+}
diff --git a/src/Aries.Bookings.Web/eslint.config.js b/src/Aries.Bookings.Web/eslint.config.js
new file mode 100644
index 0000000..8fedb6a
--- /dev/null
+++ b/src/Aries.Bookings.Web/eslint.config.js
@@ -0,0 +1,44 @@
+// @ts-check
+const eslint = require("@eslint/js");
+const { defineConfig } = require("eslint/config");
+const tseslint = require("typescript-eslint");
+const angular = require("angular-eslint");
+
+module.exports = defineConfig([
+  {
+    files: ["**/*.ts"],
+    extends: [
+      eslint.configs.recommended,
+      tseslint.configs.recommended,
+      tseslint.configs.stylistic,
+      angular.configs.tsRecommended,
+    ],
+    processor: angular.processInlineTemplates,
+    rules: {
+      "@angular-eslint/directive-selector": [
+        "error",
+        {
+          type: "attribute",
+          prefix: "app",
+          style: "camelCase",
+        },
+      ],
+      "@angular-eslint/component-selector": [
+        "error",
+        {
+          type: "element",
+          prefix: "app",
+          style: "kebab-case",
+        },
+      ],
+    },
+  },
+  {
+    files: ["**/*.html"],
+    extends: [
+      angular.configs.templateRecommended,
+      angular.configs.templateAccessibility,
+    ],
+    rules: {},
+  }
+]);
diff --git a/src/Aries.Bookings.Web/package-lock.json b/src/Aries.Bookings.Web/package-lock.json
new file mode 100644
index 0000000..77f7909
--- /dev/null
+++ b/src/Aries.Bookings.Web/package-lock.json
@@ -0,0 +1,9072 @@
+{
+  "name": "aries-bookings-web",
+  "version": "0.0.0",
+  "lockfileVersion": 3,
+  "requires": true,
+  "packages": {
+    "": {
+      "name": "aries-bookings-web",
+      "version": "0.0.0",
+      "dependencies": {
+        "@angular/common": "22.2.6",
+        "@angular/compiler": "22.2.6",
+        "@angular/core": "22.2.6",
+        "@angular/forms": "22.2.6",
+        "@angular/platform-browser": "22.2.6",
+        "@angular/router": "22.2.6",
+        "rxjs": "7.8.2",
+        "tslib": "2.8.1"
+      },
+      "devDependencies": {
+        "@angular/build": "22.2.7",
+        "@angular/cli": "22.2.7",
+        "@angular/compiler-cli": "22.2.6",
+        "@eslint/js": "10.0.1",
+        "angular-eslint": "22.7.0",
+        "eslint": "10.15.0",
+        "jsdom": "31.0.1",
+        "typescript": "6.0.3",
+        "typescript-eslint": "8.72.1",
+        "vitest": "5.1.0"
+      }
+    },
+    "node_modules/@ampproject/remapping": {
+      "version": "2.3.0",
+      "resolved": "https://registry.npmjs.org/@ampproject/remapping/-/remapping-2.3.0.tgz",
+      "integrity": "sha512-30iZtAPgz+LTIYoeivqYo853f02jBYSd5uGnGpkFV0M3xOt9aN73erkgYAmZU43x4VfqcnLxW9Kpg3R5LC4YYw==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "@jridgewell/gen-mapping": "^0.3.5",
+        "@jridgewell/trace-mapping": "^0.3.24"
+      },
+      "engines": {
+        "node": ">=6.0.0"
+      }
+    },
+    "node_modules/@angular-devkit/architect": {
+      "version": "0.2202.7",
+      "resolved": "https://registry.npmjs.org/@angular-devkit/architect/-/architect-0.2202.7.tgz",
+      "integrity": "sha512-l8apKEojW8WB5pqhK+BkO7+DZSCLNpvP+JBdBzDYagrtkKbtr1AKPuAE/2sVvlBE8SXyNCp3CX9gTtkk2q40mw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-devkit/core": "22.2.7",
+        "rxjs": "7.8.2"
+      },
+      "bin": {
+        "architect": "bin/cli.js"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0",
+        "npm": "^6.11.0 || ^7.5.6 || >=8.0.0",
+        "yarn": ">= 1.13.0"
+      }
+    },
+    "node_modules/@angular-devkit/core": {
+      "version": "22.2.7",
+      "resolved": "https://registry.npmjs.org/@angular-devkit/core/-/core-22.2.7.tgz",
+      "integrity": "sha512-cchZAMsV4d76RDZBlWzPhYxM/Hb6bmq71oUngdrwehMbBbdQu3W9C2tGlvxuPxbRKru9ZlUa14YVXQ0+QnhFtw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ajv": "8.20.0",
+        "ajv-formats": "3.0.1",
+        "jsonc-parser": "3.3.1",
+        "picomatch": "4.0.7",
+        "rxjs": "7.8.2",
+        "source-map": "0.8.0"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0",
+        "npm": "^6.11.0 || ^7.5.6 || >=8.0.0",
+        "yarn": ">= 1.13.0"
+      },
+      "peerDependencies": {
+        "chokidar": "^5.0.0"
+      },
+      "peerDependenciesMeta": {
+        "chokidar": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@angular-devkit/schematics": {
+      "version": "22.2.7",
+      "resolved": "https://registry.npmjs.org/@angular-devkit/schematics/-/schematics-22.2.7.tgz",
+      "integrity": "sha512-a1h7xNqBLQVo1e5eCyOU3axSbA9AFU6nnSH5QhlNhggfMeZde+eBrueSt25xsewoxlKO8EvkVT3+knMUkDYiGQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-devkit/core": "22.2.7",
+        "jsonc-parser": "3.3.1",
+        "magic-string": "1.4.1",
+        "ora": "9.4.1",
+        "rxjs": "7.8.2"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0",
+        "npm": "^6.11.0 || ^7.5.6 || >=8.0.0",
+        "yarn": ">= 1.13.0"
+      }
+    },
+    "node_modules/@angular-eslint/builder": {
+      "version": "22.7.0",
+      "resolved": "https://registry.npmjs.org/@angular-eslint/builder/-/builder-22.7.0.tgz",
+      "integrity": "sha512-LmnhgBMdQc4J121LrHSwPbRv89kFIiPv5yf3ar1lIjhSFdnMfnWdR5M823/BRsdKQ755Oubcg5b8Z2H7/7irDg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-devkit/architect": ">= 0.2200.0 < 0.2300.0",
+        "@angular-devkit/core": ">= 22.0.0 < 23.0.0"
+      },
+      "peerDependencies": {
+        "eslint": "^9.0.0 || ^10.0.0",
+        "typescript": "*"
+      }
+    },
+    "node_modules/@angular-eslint/bundled-angular-compiler": {
+      "version": "22.7.0",
+      "resolved": "https://registry.npmjs.org/@angular-eslint/bundled-angular-compiler/-/bundled-angular-compiler-22.7.0.tgz",
+      "integrity": "sha512-Rvsd/vqPxsDjBpBthAeXCbhzwFzXYUck5lKQPUoa93gDB7nqH7s8Qr8XZ3a1i4m2VluuZy1RUa4+gwuxvm98xw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@angular-eslint/eslint-plugin": {
+      "version": "22.7.0",
+      "resolved": "https://registry.npmjs.org/@angular-eslint/eslint-plugin/-/eslint-plugin-22.7.0.tgz",
+      "integrity": "sha512-oEDx2zGk+/pF43Ne4KCPbsSr6R6Wn/OVRDmqd/NrluJ1Di+H6nPn2iK5l4qxReh2HNmT+gK+/8XNKy3NS1Hv1g==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-eslint/bundled-angular-compiler": "22.7.0",
+        "@angular-eslint/utils": "22.7.0",
+        "ts-api-utils": "^2.1.0"
+      },
+      "peerDependencies": {
+        "@typescript-eslint/utils": "^8.0.0",
+        "eslint": "^9.0.0 || ^10.0.0",
+        "typescript": "*"
+      }
+    },
+    "node_modules/@angular-eslint/eslint-plugin-template": {
+      "version": "22.7.0",
+      "resolved": "https://registry.npmjs.org/@angular-eslint/eslint-plugin-template/-/eslint-plugin-template-22.7.0.tgz",
+      "integrity": "sha512-sQV3N0r+vJrDwpflinfF0KRMVxVDFbGt1lrP8HmRHW/OTBxj+1H8uLjNOzw7nFoED10SwVKZXyY7iU7c1oIlBA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-eslint/bundled-angular-compiler": "22.7.0",
+        "@angular-eslint/utils": "22.7.0",
+        "aria-query": "5.3.2",
+        "axobject-query": "4.1.0"
+      },
+      "peerDependencies": {
+        "@angular-eslint/template-parser": "22.7.0",
+        "@typescript-eslint/types": "^8.0.0",
+        "@typescript-eslint/utils": "^8.0.0",
+        "eslint": "^9.0.0 || ^10.0.0",
+        "typescript": "*"
+      }
+    },
+    "node_modules/@angular-eslint/schematics": {
+      "version": "22.7.0",
+      "resolved": "https://registry.npmjs.org/@angular-eslint/schematics/-/schematics-22.7.0.tgz",
+      "integrity": "sha512-IWg2+lSuqMiaMdu2IV7wcGTqKC4kf8VkWChnorBwgXJ/fCjXTuyNJLytBM7DHIc3ADlf+mF2G0SDxlVJh73eJA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-devkit/core": ">= 22.0.0 < 23.0.0",
+        "@angular-devkit/schematics": ">= 22.0.0 < 23.0.0",
+        "@angular-eslint/eslint-plugin": "22.7.0",
+        "@angular-eslint/eslint-plugin-template": "22.7.0",
+        "ignore": "7.0.14",
+        "semver": "7.8.6",
+        "strip-json-comments": "3.1.1"
+      }
+    },
+    "node_modules/@angular-eslint/schematics/node_modules/semver": {
+      "version": "7.8.6",
+      "resolved": "https://registry.npmjs.org/semver/-/semver-7.8.6.tgz",
+      "integrity": "sha512-9lpSSU4Mly3mrtruwLs1eLK6+gzbzqeBFwRNjIjE+9LuDpWdYctrQlQ3ej1Ilgi7gknpsTRnPoLP8DpCHqHIJw==",
+      "dev": true,
+      "license": "ISC",
+      "bin": {
+        "semver": "bin/semver.js"
+      },
+      "engines": {
+        "node": ">=10"
+      }
+    },
+    "node_modules/@angular-eslint/template-parser": {
+      "version": "22.7.0",
+      "resolved": "https://registry.npmjs.org/@angular-eslint/template-parser/-/template-parser-22.7.0.tgz",
+      "integrity": "sha512-li5OHfcTOb5/Nj4BxudE/fA4xyU6+UekAhuA30XppnFEqc+hBjHHqAz6/o3cW9Ye9v8CgSZ8nQlnh93JY/l54w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-eslint/bundled-angular-compiler": "22.7.0",
+        "eslint-scope": "9.1.2"
+      },
+      "peerDependencies": {
+        "eslint": "^9.0.0 || ^10.0.0",
+        "typescript": "*"
+      }
+    },
+    "node_modules/@angular-eslint/utils": {
+      "version": "22.7.0",
+      "resolved": "https://registry.npmjs.org/@angular-eslint/utils/-/utils-22.7.0.tgz",
+      "integrity": "sha512-jV8SG4An6r/NT1c7+nOEB74kUu5J582kslbf2kvkPhtvEwxGIhPcSGmsnqAXy048vdf4xgddrq1itsWMO+KJLA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-eslint/bundled-angular-compiler": "22.7.0"
+      },
+      "peerDependencies": {
+        "@typescript-eslint/utils": "^8.0.0",
+        "eslint": "^9.0.0 || ^10.0.0",
+        "typescript": "*"
+      }
+    },
+    "node_modules/@angular/build": {
+      "version": "22.2.7",
+      "resolved": "https://registry.npmjs.org/@angular/build/-/build-22.2.7.tgz",
+      "integrity": "sha512-tQGzQPHvPK2oG5CqAsOMayU49WliSLlFV001poDpClmZ5d7cBsPeUZZlsEv84aMkplFDfhxqj6Guqd38T9HRdQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@ampproject/remapping": "2.3.0",
+        "@angular-devkit/architect": "0.2202.7",
+        "@babel/core": "8.0.5",
+        "@inquirer/confirm": "6.3.2",
+        "@parcel/watcher": "2.6.0",
+        "@vitejs/plugin-basic-ssl": "2.3.0",
+        "beasties": "0.5.4",
+        "browserslist": "^4.26.0",
+        "chokidar": "5.0.0",
+        "esbuild": "0.28.2",
+        "https-proxy-agent": "9.1.0",
+        "jsonc-parser": "3.3.1",
+        "listr2": "11.1.0",
+        "magic-string": "1.4.1",
+        "mrmime": "2.0.1",
+        "oxc-parser": "0.156.0",
+        "parse5-html-rewriting-stream": "8.0.1",
+        "picomatch": "4.0.7",
+        "piscina": "5.3.2",
+        "rolldown": "1.2.16",
+        "sass": "1.104.1",
+        "sass-embedded": "1.104.1",
+        "semver": "7.8.5",
+        "source-map-support": "0.5.21",
+        "tinyglobby": "0.2.17",
+        "vite": "8.3.5",
+        "xxhash-wasm": "1.1.0"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0",
+        "npm": "^6.11.0 || ^7.5.6 || >=8.0.0",
+        "yarn": ">= 1.13.0"
+      },
+      "optionalDependencies": {
+        "@oxc-parser/binding-wasm32-wasi": "0.156.0",
+        "lmdb": "3.5.6"
+      },
+      "peerDependencies": {
+        "@angular/compiler": "^22.0.0",
+        "@angular/compiler-cli": "^22.0.0",
+        "@angular/core": "^22.0.0",
+        "@angular/localize": "^22.0.0",
+        "@angular/platform-browser": "^22.0.0",
+        "@angular/platform-server": "^22.0.0",
+        "@angular/service-worker": "^22.0.0",
+        "@angular/ssr": "^22.2.7",
+        "istanbul-lib-instrument": "^6.0.0",
+        "karma": "^6.4.0",
+        "less": "^4.2.0",
+        "ng-packagr": "^22.0.0",
+        "postcss": "^8.4.0",
+        "rollup": "^4.0.0",
+        "tailwindcss": "^2.0.0 || ^3.0.0 || ^4.0.0",
+        "tslib": "^2.3.0",
+        "typescript": ">=6.0 <6.1",
+        "vitest": "^4.0.8 || ^5.0.0"
+      },
+      "peerDependenciesMeta": {
+        "@angular/core": {
+          "optional": true
+        },
+        "@angular/localize": {
+          "optional": true
+        },
+        "@angular/platform-browser": {
+          "optional": true
+        },
+        "@angular/platform-server": {
+          "optional": true
+        },
+        "@angular/service-worker": {
+          "optional": true
+        },
+        "@angular/ssr": {
+          "optional": true
+        },
+        "istanbul-lib-instrument": {
+          "optional": true
+        },
+        "karma": {
+          "optional": true
+        },
+        "less": {
+          "optional": true
+        },
+        "ng-packagr": {
+          "optional": true
+        },
+        "postcss": {
+          "optional": true
+        },
+        "rollup": {
+          "optional": true
+        },
+        "tailwindcss": {
+          "optional": true
+        },
+        "vitest": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@angular/build/node_modules/vite": {
+      "version": "8.3.5",
+      "resolved": "https://registry.npmjs.org/vite/-/vite-8.3.5.tgz",
+      "integrity": "sha512-z1YpjieJ9g0ebTmQpLBv/oq9E3F9EIlOe+7LahW8SrE3LTiG3udBRUXQOlYXP9b+IC2q2phHeVxj9xGlw34OEQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "lightningcss": "^1.33.0",
+        "picomatch": "^4.0.7",
+        "postcss": "^8.5.30",
+        "rolldown": "~1.2.14",
+        "tinyglobby": "^0.2.17"
+      },
+      "bin": {
+        "vite": "bin/vite.js"
+      },
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      },
+      "funding": {
+        "url": "https://github.com/vitejs/vite?sponsor=1"
+      },
+      "optionalDependencies": {
+        "fsevents": "~2.3.3"
+      },
+      "peerDependencies": {
+        "@types/node": "^20.19.0 || >=22.12.0",
+        "@vitejs/devtools": "^0.7.1 || ^0.8.0",
+        "esbuild": "^0.27.0 || ^0.28.0",
+        "jiti": ">=1.21.0",
+        "less": "^4.0.0",
+        "sass": "^1.70.0",
+        "sass-embedded": "^1.70.0",
+        "stylus": ">=0.54.8",
+        "sugarss": "^5.0.0",
+        "terser": "^5.16.0",
+        "tsx": "^4.8.1",
+        "yaml": "^2.4.2"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        },
+        "@vitejs/devtools": {
+          "optional": true
+        },
+        "esbuild": {
+          "optional": true
+        },
+        "jiti": {
+          "optional": true
+        },
+        "less": {
+          "optional": true
+        },
+        "sass": {
+          "optional": true
+        },
+        "sass-embedded": {
+          "optional": true
+        },
+        "stylus": {
+          "optional": true
+        },
+        "sugarss": {
+          "optional": true
+        },
+        "terser": {
+          "optional": true
+        },
+        "tsx": {
+          "optional": true
+        },
+        "yaml": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@angular/cli": {
+      "version": "22.2.7",
+      "resolved": "https://registry.npmjs.org/@angular/cli/-/cli-22.2.7.tgz",
+      "integrity": "sha512-TtO2qiDJj3OjeqZ1V/SiDYkwBKDVk45PxDBxjNksw5sLe2H122RYjdcVPDteEGJjAJGwnP2qkQ5wa/6YRitNiA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-devkit/architect": "0.2202.7",
+        "@angular-devkit/core": "22.2.7",
+        "@angular-devkit/schematics": "22.2.7",
+        "@inquirer/prompts": "8.7.2",
+        "@listr2/prompt-adapter-inquirer": "4.2.7",
+        "@modelcontextprotocol/server": "2.3.1",
+        "@schematics/angular": "22.2.7",
+        "jsonc-parser": "3.3.1",
+        "listr2": "11.1.0",
+        "npm-package-arg": "14.0.0",
+        "parse5-html-rewriting-stream": "8.0.1",
+        "semver": "7.8.5",
+        "yargs": "18.1.0",
+        "zod": "4.6.6"
+      },
+      "bin": {
+        "ng": "bin/ng.js"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0",
+        "npm": "^6.11.0 || ^7.5.6 || >=8.0.0",
+        "yarn": ">= 1.13.0"
+      }
+    },
+    "node_modules/@angular/common": {
+      "version": "22.2.6",
+      "resolved": "https://registry.npmjs.org/@angular/common/-/common-22.2.6.tgz",
+      "integrity": "sha512-wL7qv2fb/qWIDhq6leX3SFGql76ljCPC6qXHB2KpKJ3GlppuF9fYJwLo+RicRyM72nFu9qQPzd9Zl9k3/eUisQ==",
+      "license": "MIT",
+      "dependencies": {
+        "tslib": "^2.3.0"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0"
+      },
+      "peerDependencies": {
+        "@angular/core": "22.2.6",
+        "rxjs": "^6.5.3 || ^7.4.0"
+      }
+    },
+    "node_modules/@angular/compiler": {
+      "version": "22.2.6",
+      "resolved": "https://registry.npmjs.org/@angular/compiler/-/compiler-22.2.6.tgz",
+      "integrity": "sha512-9QNqLAG+bqsTRDZZbggX50sS9NyWx3ACfgeLKUAaHPzebQXtIsAYIT6H8HNpR27GHJ2qJHi9yEm84hAJsKZCuQ==",
+      "license": "MIT",
+      "dependencies": {
+        "tslib": "^2.3.0"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0"
+      }
+    },
+    "node_modules/@angular/compiler-cli": {
+      "version": "22.2.6",
+      "resolved": "https://registry.npmjs.org/@angular/compiler-cli/-/compiler-cli-22.2.6.tgz",
+      "integrity": "sha512-9nNettf2g/BsgBLhDF65CAXqc97USoLynC3hkF6DwQxc1syzHQ5XOGpiHTp0YWPbe9/DKBQxOBOROVE0vhYMqw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/core": "8.0.1",
+        "@jridgewell/sourcemap-codec": "^1.6.0",
+        "chokidar": "^5.0.0",
+        "convert-source-map": "^1.5.1",
+        "reflect-metadata": "^0.2.0",
+        "semver": "^7.0.0",
+        "tslib": "^2.3.0",
+        "yargs": "^18.0.0"
+      },
+      "bin": {
+        "ng-xi18n": "bundles/src/bin/ng_xi18n.js",
+        "ngc": "bundles/src/bin/ngc.js"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0"
+      },
+      "peerDependencies": {
+        "@angular/compiler": "22.2.6",
+        "typescript": ">=6.0 <6.1"
+      },
+      "peerDependenciesMeta": {
+        "typescript": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@angular/compiler-cli/node_modules/@babel/core": {
+      "version": "8.0.1",
+      "resolved": "https://registry.npmjs.org/@babel/core/-/core-8.0.1.tgz",
+      "integrity": "sha512-5FgxM4dLQpMJHSiVATk8foW263dVHQHBVpXYiimNECVWG01f4nFyEbQixeT6Mwvg7TayREJ2gpKl3o2RoMdnqw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/code-frame": "^8.0.0",
+        "@babel/generator": "^8.0.0",
+        "@babel/helper-compilation-targets": "^8.0.0",
+        "@babel/helpers": "^8.0.0",
+        "@babel/parser": "^8.0.0",
+        "@babel/template": "^8.0.0",
+        "@babel/traverse": "^8.0.0",
+        "@babel/types": "^8.0.0",
+        "@types/gensync": "^1.0.5",
+        "convert-source-map": "^2.0.0",
+        "empathic": "^2.0.1",
+        "gensync": "^1.0.0-beta.2",
+        "import-meta-resolve": "^4.2.0",
+        "json5": "^2.2.3",
+        "obug": "^2.1.1",
+        "semver": "^7.7.3"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/babel"
+      }
+    },
+    "node_modules/@angular/compiler-cli/node_modules/@babel/core/node_modules/convert-source-map": {
+      "version": "2.0.0",
+      "resolved": "https://registry.npmjs.org/convert-source-map/-/convert-source-map-2.0.0.tgz",
+      "integrity": "sha512-Kvp459HrV2FEJ1CAsi1Ku+MY3kasH19TFykTz2xWmMeq6bk2NU3XXvfJ+Q61m0xktWwt+1HSYf3JZsTms3aRJg==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@angular/core": {
+      "version": "22.2.6",
+      "resolved": "https://registry.npmjs.org/@angular/core/-/core-22.2.6.tgz",
+      "integrity": "sha512-atESNSPsM0dBXU88aDtByBP4W/wb8USbhL16lsePyxBvAWtM1Xn7QBB489QTmHpY6VCXHnqMhXWcrZsDpoIBsw==",
+      "license": "MIT",
+      "dependencies": {
+        "tslib": "^2.3.0"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0"
+      },
+      "peerDependencies": {
+        "@angular/compiler": "22.2.6",
+        "rxjs": "^6.5.3 || ^7.4.0",
+        "zone.js": "~0.15.0 || ~0.16.0"
+      },
+      "peerDependenciesMeta": {
+        "@angular/compiler": {
+          "optional": true
+        },
+        "zone.js": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@angular/forms": {
+      "version": "22.2.6",
+      "resolved": "https://registry.npmjs.org/@angular/forms/-/forms-22.2.6.tgz",
+      "integrity": "sha512-W7t8w6l5ftGJSCYvMLfsnpWQclIjNY0zfpZ/B3EIUhEO9gzi13m4GkR43oepyK2/oGPLUNtFnhr+YSFE0BucjQ==",
+      "license": "MIT",
+      "dependencies": {
+        "@standard-schema/spec": "^1.0.0",
+        "tslib": "^2.3.0",
+        "zod": "^4.0.10"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0"
+      },
+      "peerDependencies": {
+        "@angular/common": "22.2.6",
+        "@angular/core": "22.2.6",
+        "@angular/platform-browser": "22.2.6",
+        "rxjs": "^6.5.3 || ^7.4.0"
+      }
+    },
+    "node_modules/@angular/platform-browser": {
+      "version": "22.2.6",
+      "resolved": "https://registry.npmjs.org/@angular/platform-browser/-/platform-browser-22.2.6.tgz",
+      "integrity": "sha512-xXSgdnnLLv/3aEC/pqyrUd0xlyYURGZG2HR3sOIN3bsIoctGFvzA5iwt/GEKpIDA1rn+NnKNLK/EKQaPA4YZEw==",
+      "license": "MIT",
+      "dependencies": {
+        "tslib": "^2.3.0"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0"
+      },
+      "peerDependencies": {
+        "@angular/animations": "22.2.6",
+        "@angular/common": "22.2.6",
+        "@angular/core": "22.2.6"
+      },
+      "peerDependenciesMeta": {
+        "@angular/animations": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@angular/router": {
+      "version": "22.2.6",
+      "resolved": "https://registry.npmjs.org/@angular/router/-/router-22.2.6.tgz",
+      "integrity": "sha512-Xs5X2GYKxpC1Z6YFpiHvwBA+/O1myXzhham0XKYFqsGGyEjVW2tskGK3Fq5Ebcaw1OMtsvJY2XAs19zPxf5WsA==",
+      "license": "MIT",
+      "dependencies": {
+        "tslib": "^2.3.0"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0"
+      },
+      "peerDependencies": {
+        "@angular/common": "22.2.6",
+        "@angular/core": "22.2.6",
+        "@angular/platform-browser": "22.2.6",
+        "rxjs": "^6.5.3 || ^7.4.0"
+      }
+    },
+    "node_modules/@babel/code-frame": {
+      "version": "8.0.6",
+      "resolved": "https://registry.npmjs.org/@babel/code-frame/-/code-frame-8.0.6.tgz",
+      "integrity": "sha512-uMHhvmDmwFiLuiozaoRYTZHqMFuu3fem/X9JY78lohAuLoh8LSGGC8JqUzo2cVuBsBxkjMZNk56CE7ock8Xxkw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/helper-validator-identifier": "^8.0.6",
+        "js-tokens": "^10.0.0"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/compat-data": {
+      "version": "8.1.2",
+      "resolved": "https://registry.npmjs.org/@babel/compat-data/-/compat-data-8.1.2.tgz",
+      "integrity": "sha512-XvUnYY6D/bJMB88821n7HFmiwFS6feV7vZLxxudRgWnnwAGtOnDa7C+6svNciIN+BAZDY6WEdIeKHaEW9c0LPg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/core": {
+      "version": "8.0.5",
+      "resolved": "https://registry.npmjs.org/@babel/core/-/core-8.0.5.tgz",
+      "integrity": "sha512-2/oWkgTbBYoqioCWAE4XJobOrzwxTDa5/XjDP3tJ1BhDr/owcd9qnXBp4xc3/2G5X4bvXM04nrxbRJxFcXAxFQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/code-frame": "^8.0.0",
+        "@babel/generator": "^8.0.5",
+        "@babel/helper-compilation-targets": "^8.0.5",
+        "@babel/helpers": "^8.0.5",
+        "@babel/parser": "^8.0.5",
+        "@babel/template": "^8.0.0",
+        "@babel/traverse": "^8.0.5",
+        "@babel/types": "^8.0.5",
+        "@types/gensync": "^1.0.5",
+        "convert-source-map": "^2.0.0",
+        "empathic": "^2.0.1",
+        "gensync": "^1.0.0-beta.2",
+        "import-meta-resolve": "^4.2.0",
+        "json5": "^2.2.3",
+        "obug": "^2.1.1",
+        "verkit": "^0.3.2"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/babel"
+      }
+    },
+    "node_modules/@babel/core/node_modules/convert-source-map": {
+      "version": "2.0.0",
+      "resolved": "https://registry.npmjs.org/convert-source-map/-/convert-source-map-2.0.0.tgz",
+      "integrity": "sha512-Kvp459HrV2FEJ1CAsi1Ku+MY3kasH19TFykTz2xWmMeq6bk2NU3XXvfJ+Q61m0xktWwt+1HSYf3JZsTms3aRJg==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@babel/generator": {
+      "version": "8.1.2",
+      "resolved": "https://registry.npmjs.org/@babel/generator/-/generator-8.1.2.tgz",
+      "integrity": "sha512-tAjURz1NaCZGtdG3hB6gjaIeTVo4XFD4TnbqIEneADVJ1Jpt2NxhPBAjbhius8ulUG5b/P2b56ec1ClJZa2aBQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/parser": "^8.1.2",
+        "@babel/types": "^8.1.2",
+        "@jridgewell/gen-mapping": "0.4.0-beta.0",
+        "@jridgewell/trace-mapping": "^0.3.31",
+        "@types/jsesc": "^2.5.0",
+        "jsesc": "^3.0.2"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/generator/node_modules/@jridgewell/gen-mapping": {
+      "version": "0.4.0-beta.0",
+      "resolved": "https://registry.npmjs.org/@jridgewell/gen-mapping/-/gen-mapping-0.4.0-beta.0.tgz",
+      "integrity": "sha512-JdGNkbE4GlNPYQhM0L95fBQr7ctLZJ276QXQLTad4t1oSdnnCI3fDq9DW3BqYAWv8Wc3+HS+4Gsii1oPMCfz1w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@jridgewell/sourcemap-codec": "^1.6.0-beta.0",
+        "@jridgewell/trace-mapping": "^0.3.24"
+      }
+    },
+    "node_modules/@babel/helper-compilation-targets": {
+      "version": "8.0.7",
+      "resolved": "https://registry.npmjs.org/@babel/helper-compilation-targets/-/helper-compilation-targets-8.0.7.tgz",
+      "integrity": "sha512-ilAZCdOOlOVA7dQbaFNw2f/59p6GW33NxTopc3DvEE3efp3ZXTrGX/yZScaKw8/vd9bq31Ag0EcXiLw32bAgJg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/compat-data": "^8.0.5",
+        "@babel/helper-validator-option": "^8.0.0",
+        "browserslist": "^4.24.0",
+        "flru": "1.0.2",
+        "verkit": "^0.5.0"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/helper-compilation-targets/node_modules/verkit": {
+      "version": "0.5.0",
+      "resolved": "https://registry.npmjs.org/verkit/-/verkit-0.5.0.tgz",
+      "integrity": "sha512-u4J1hr6Y+C/hit34GwL3eIcUf3wngT8TlYUjK7tk0jxydKLAq3sYvifjdTDA6U3KCKRcQCQDGf/srjxfZF3l7g==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18.12.0"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sxzz"
+      }
+    },
+    "node_modules/@babel/helper-globals": {
+      "version": "8.0.6",
+      "resolved": "https://registry.npmjs.org/@babel/helper-globals/-/helper-globals-8.0.6.tgz",
+      "integrity": "sha512-OdnA/N52LhzFpeUuVz5YGuSWjc7TPHiFmVYZbPlSgExocO2GwbxVpSni9MVs5wwW+wZ4kPuwBEBN9pIPDYz1mA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/helper-string-parser": {
+      "version": "8.1.2",
+      "resolved": "https://registry.npmjs.org/@babel/helper-string-parser/-/helper-string-parser-8.1.2.tgz",
+      "integrity": "sha512-TRz5Z0MgfIfWqwEIq/pCpUpEXQxUt2Ig2ZbxG3SdmhSbHMAFFYGOix0kI4JLV371/TA+qWnQ4xWHPWjojkyRFA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/helper-validator-identifier": {
+      "version": "8.0.6",
+      "resolved": "https://registry.npmjs.org/@babel/helper-validator-identifier/-/helper-validator-identifier-8.0.6.tgz",
+      "integrity": "sha512-HYx0YmuchRxRSpnjvcNffnPS8DCauKNmnumIuHG3jnQAVewRA7kfJGwF13ayEpSZs7s4R/oBH4eppuXcAQd5JQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/helper-validator-option": {
+      "version": "8.0.0",
+      "resolved": "https://registry.npmjs.org/@babel/helper-validator-option/-/helper-validator-option-8.0.0.tgz",
+      "integrity": "sha512-U4Dybxh4WESWHt5XhBeExi4DrY0/DNK1aHpQbsrQXCUbFHuMweT0TpLEWKvaraV2Y6fS+ZXunsZ8zIuZIgvF2Q==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/helpers": {
+      "version": "8.1.2",
+      "resolved": "https://registry.npmjs.org/@babel/helpers/-/helpers-8.1.2.tgz",
+      "integrity": "sha512-BmtiG8H9OUWSTFOgl9jtPYmfDi6uc21Pf4GUxkgGoZnzMIzpDnhkl5gsGJW6wb1jmKCyU565F8IYe5mwOTctfw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/template": "^8.1.2",
+        "@babel/types": "^8.1.2"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/parser": {
+      "version": "8.1.2",
+      "resolved": "https://registry.npmjs.org/@babel/parser/-/parser-8.1.2.tgz",
+      "integrity": "sha512-ZDKU7vaX0VORd2BhaO+3FKr/30TKjbUy3SMZcydiPngnAb+MesgUoh5SJcE5EwEyBj14M5J6fK56GuBqvYmOpw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/types": "^8.1.2"
+      },
+      "bin": {
+        "parser": "bin/babel-parser.js"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/template": {
+      "version": "8.1.2",
+      "resolved": "https://registry.npmjs.org/@babel/template/-/template-8.1.2.tgz",
+      "integrity": "sha512-9B3FA5HZWK7rTJ7nU2F03qAc/t80O/WB5YQ7NKYdvmMwpq7EUyN04APNQWpkqwSqWtOsuwR0jMSRYLFoAd1m9A==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/code-frame": "^8.0.6",
+        "@babel/parser": "^8.1.2",
+        "@babel/types": "^8.1.2"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/traverse": {
+      "version": "8.1.2",
+      "resolved": "https://registry.npmjs.org/@babel/traverse/-/traverse-8.1.2.tgz",
+      "integrity": "sha512-J8OoydypQO6HGgRYiiHPMj0iBfz2XpSm5hkmd0+OEHWgQFzYL8TEvYq2y4Gu8vxRCa7g06BilFZ0Imiye5jzzg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/code-frame": "^8.0.6",
+        "@babel/generator": "^8.1.2",
+        "@babel/helper-globals": "^8.0.6",
+        "@babel/parser": "^8.1.2",
+        "@babel/template": "^8.1.2",
+        "@babel/types": "^8.1.2",
+        "obug": "^3.0.0"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@babel/traverse/node_modules/obug": {
+      "version": "3.0.0",
+      "resolved": "https://registry.npmjs.org/obug/-/obug-3.0.0.tgz",
+      "integrity": "sha512-5vvB5+W7ePv+p3uqxi+RcW1XAzLW0/hxt3/4X4Lc4qHudzOhmBiBwOY6DRob4WnanAEGvNcLjF+KNOufrUoEQw==",
+      "dev": true,
+      "funding": [
+        "https://github.com/sponsors/sxzz",
+        "https://opencollective.com/debug"
+      ],
+      "license": "MIT",
+      "engines": {
+        "node": ">=12.20.0"
+      }
+    },
+    "node_modules/@babel/types": {
+      "version": "8.1.2",
+      "resolved": "https://registry.npmjs.org/@babel/types/-/types-8.1.2.tgz",
+      "integrity": "sha512-uXt6qt2f5G61jZwNIzK1RKu7l5Xjt1VXtPPOGuVveha9fxbx0QM94U1kM4pFZKTRLjWK+X8vmwjwbIemJjiQTA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@babel/helper-string-parser": "^8.1.2",
+        "@babel/helper-validator-identifier": "^8.0.6"
+      },
+      "engines": {
+        "node": "^22.18.0 || >=24.11.0"
+      }
+    },
+    "node_modules/@bufbuild/protobuf": {
+      "version": "2.17.0",
+      "resolved": "https://registry.npmjs.org/@bufbuild/protobuf/-/protobuf-2.17.0.tgz",
+      "integrity": "sha512-hcPkSz6D7MiTU/5VBBhK+kxaYDoOdQ6yJRFJ3kS8Nydp+VZXfg1vrpABKPNod8bXMufsVCmiUJVIKFzCzta4uw==",
+      "dev": true,
+      "license": "(Apache-2.0 AND BSD-3-Clause)"
+    },
+    "node_modules/@cacheable/memory": {
+      "version": "2.2.0",
+      "resolved": "https://registry.npmjs.org/@cacheable/memory/-/memory-2.2.0.tgz",
+      "integrity": "sha512-CTLKqLItRCEixEAewD3/j9DB3/o96gpTPD4eJ1v+DGOlxZRZncRQkGYqqnAGCscYd6RNeXfGeiuCphsPtqyIfQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@cacheable/utils": "^2.5.0",
+        "@keyv/bigmap": "^1.3.1",
+        "hookified": "^1.15.1",
+        "keyv": "^5.6.0"
+      }
+    },
+    "node_modules/@cacheable/utils": {
+      "version": "2.5.0",
+      "resolved": "https://registry.npmjs.org/@cacheable/utils/-/utils-2.5.0.tgz",
+      "integrity": "sha512-buipgOVDkkPXNR5+xBpDw7Zk2n1EvU7qBJCNUcL7rhQ//kfpOXPAvQ511Os0vpLYJ1pZnvudNytkQt2hst3wqA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "hashery": "^1.5.1",
+        "keyv": "^5.6.0"
+      }
+    },
+    "node_modules/@emnapi/core": {
+      "version": "2.0.0-beta.2",
+      "resolved": "https://registry.npmjs.org/@emnapi/core/-/core-2.0.0-beta.2.tgz",
+      "integrity": "sha512-MzCVoWtcg4Pm2B3je5mMvYMvj3MmBKw+fU7vbsJc9/iT8ip6/eYIHo/Dsm/mr+wsHB6SEyJDuxB09Yy6r/8+4A==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "peer": true,
+      "dependencies": {
+        "@emnapi/wasi-threads": "2.2.0",
+        "tslib": "^2.4.0"
+      }
+    },
+    "node_modules/@emnapi/runtime": {
+      "version": "2.0.0-beta.2",
+      "resolved": "https://registry.npmjs.org/@emnapi/runtime/-/runtime-2.0.0-beta.2.tgz",
+      "integrity": "sha512-JcrSPzPvZuNZvJqPTF9Fw25LbOJ8avzFVlaf2grmH4Cku0oGP47tRgqPZadcfj3YoZMHkFVnCYFbQM8I+i5QEw==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "peer": true,
+      "dependencies": {
+        "tslib": "^2.4.0"
+      }
+    },
+    "node_modules/@emnapi/wasi-threads": {
+      "version": "2.2.0",
+      "resolved": "https://registry.npmjs.org/@emnapi/wasi-threads/-/wasi-threads-2.2.0.tgz",
+      "integrity": "sha512-JP7OYH38Q7+pyTAe14raZHLQIK7BDKbdwji+Xi3pcd/6QkJYQH3SX4wu6EplGrGJWRepoNzedfm0G3B9Z4e9Rw==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "tslib": "^2.4.0"
+      }
+    },
+    "node_modules/@esbuild/aix-ppc64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/aix-ppc64/-/aix-ppc64-0.28.2.tgz",
+      "integrity": "sha512-XExcO+dvLKvVtNTibSTBej1NCAbaGhWn9Ww1ZPx80qsahhPFe/8jgWP0IchNe0F3HwkU7n8ejhH8bjonqht8mQ==",
+      "cpu": [
+        "ppc64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "aix"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/android-arm": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/android-arm/-/android-arm-0.28.2.tgz",
+      "integrity": "sha512-kXXoiPVVGQcnIYGOeaovwOURpniDBpSq4A03qkQ+BMQqtGG6HYap3xne9C1O1yo4TR3qxlCX5IqqmX6fFo2Lqg==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/android-arm64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/android-arm64/-/android-arm64-0.28.2.tgz",
+      "integrity": "sha512-5YfKeeI8qWfBZIX+u2xZC3Zlb3Os/gLS2sbEKM+I4ZOcsWmHS2WLysCcQZDAFRslDUU5Oiq44gf6PYN1vGwG5A==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/android-x64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/android-x64/-/android-x64-0.28.2.tgz",
+      "integrity": "sha512-O387ite7SzUyCcy3JQX4P4bLtEA7bLLkx+esve5JHnyYfNTxcVpXZo9jhdB0lTKN44gztELTdU7nS8Nr16Fs1Q==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/darwin-arm64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/darwin-arm64/-/darwin-arm64-0.28.2.tgz",
+      "integrity": "sha512-n4KqkOQrraxHJcgjM1RvwbigfQKIKJVpM7xp+KsxiyUSrRdIXnt73VhrPAx0fV44hgfmIVKjxMN9J1t5jySVkw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/darwin-x64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/darwin-x64/-/darwin-x64-0.28.2.tgz",
+      "integrity": "sha512-uq6suIWYP37qzGddBKPw5QEQPi6HiLGsO7UmkpfyaYNQ3D+rN6w6WfwH+nuqcGXWvawGwxOEroO4YGnFh95azw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/freebsd-arm64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/freebsd-arm64/-/freebsd-arm64-0.28.2.tgz",
+      "integrity": "sha512-n+I0BTSRIoy+d6RPKnEVwql5UwBJolytvY4mAOIEJorKlqgPII8ix6slVVrfZ5Tnj7glIZvloylbB/EJPMWEXw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "freebsd"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/freebsd-x64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/freebsd-x64/-/freebsd-x64-0.28.2.tgz",
+      "integrity": "sha512-78XJTJkvPs0kz2w61301PJjXl4g7q3JqiYMZ/M/yVI73EHBrCRTgkhu9oqG7vPqq+a/yadEW8aD+agKlk5xrmg==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "freebsd"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-arm": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-arm/-/linux-arm-0.28.2.tgz",
+      "integrity": "sha512-XlDnu2q5yoqems+xay6wSAcg9DDD7K9RLKZEBOMZm3ckNpJBvOX20tSfby8KfrrhINDyv9V2YVZKY/SpoGJI8w==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-arm64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-arm64/-/linux-arm64-0.28.2.tgz",
+      "integrity": "sha512-pW4AC0P3it8c7do9MVM4p51FzHzdM/TZrerurgRcHJ2WTa1VQ1CIq18xncfpBJw4ojkiZZrKW2yIBWBP92j6Ug==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-ia32": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-ia32/-/linux-ia32-0.28.2.tgz",
+      "integrity": "sha512-CYbnj78HsIeA+DhgUKgFCfvNsTHFhMMrinUrMZpDXJXKN8T3XViTZ/+wtHeVxEWY8ewSzTFN+nRmSwO2tZaLUQ==",
+      "cpu": [
+        "ia32"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-loong64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-loong64/-/linux-loong64-0.28.2.tgz",
+      "integrity": "sha512-buwkd8nsph4R+ajRvw0qM5Hja/TXQow3ptzWO2EbG/cqcIkHloRrdlBtQlshyYGTNFvfkfJ5tpPLVkY4DtsPfQ==",
+      "cpu": [
+        "loong64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-mips64el": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-mips64el/-/linux-mips64el-0.28.2.tgz",
+      "integrity": "sha512-ZVykbDyk7519VwiNb9Lcj9m8XM6v5V9uKPvrEMkkEedVewf+0itkhahp4HDpgERXhwLRpWFypsGbG/J8s0QjJA==",
+      "cpu": [
+        "mips64el"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-ppc64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-ppc64/-/linux-ppc64-0.28.2.tgz",
+      "integrity": "sha512-CAXl+Dtd9UUuJd8pKKdwh6MLm3MUMiqMPmhZ3tTSXPqfyQ3vDl6R5hZdZ/kYojK4ofXtdfSv1tFq8XzWx3heNQ==",
+      "cpu": [
+        "ppc64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-riscv64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-riscv64/-/linux-riscv64-0.28.2.tgz",
+      "integrity": "sha512-GeXCej4IQtU1B+QlDV8W/RRvbzI3O/Stss+/bCXv4lZls5WGRtu2a+3JkA3i4qIUlMXpcHebWpF8AkJhATowuA==",
+      "cpu": [
+        "riscv64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-s390x": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-s390x/-/linux-s390x-0.28.2.tgz",
+      "integrity": "sha512-3H1weTYZPxt/WOhByszQZybS9w5lKzUn1FDMsgEChbHWQwHYQQRfBxgCcZvPhjHfKyJjIievvMmEUawJrdY9Dg==",
+      "cpu": [
+        "s390x"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/linux-x64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/linux-x64/-/linux-x64-0.28.2.tgz",
+      "integrity": "sha512-4xTZr1FUmSoQW4XIWmit3tzQrUTZM+N3P0XV8xROKYF50XfI7xeO90+1bZvNwxIufQ9hDQVRJH5YhgPVF8A/HQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/netbsd-arm64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/netbsd-arm64/-/netbsd-arm64-0.28.2.tgz",
+      "integrity": "sha512-sSATRjPeDBg3pdgHoQfoYBob11Kk1FGa9lui5RIHZCoCkJa9QKlvl3/vKz2usCmYYjs7ymJR/2Nnsqe+Hjt5nw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "netbsd"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/netbsd-x64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/netbsd-x64/-/netbsd-x64-0.28.2.tgz",
+      "integrity": "sha512-lqnzCV+mM0gIADaKihiCg6ifgfU2L3h5E33rNQBN1Y4MaVGnzryzmvvf7UHxprpQdE8hpqLolJ9Rl+SkIRDpyw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "netbsd"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/openbsd-arm64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/openbsd-arm64/-/openbsd-arm64-0.28.2.tgz",
+      "integrity": "sha512-AL2qJILH7lNjrDmCQDvdxMfAUIv8KMNZOvrwAQ8i8//ntL9FflhOyMJ8OZSMBb8/AWXe3/5v5S20y3zCoZWKoQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "openbsd"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/openbsd-x64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/openbsd-x64/-/openbsd-x64-0.28.2.tgz",
+      "integrity": "sha512-QtiuPytchRyC4rwUKhexJdQKvDuZ6hWloi3igqPQNUJCS1/v9EiO3UTOXR6A3FoMo4fnAKbWJdqaIwhOzh8qEw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "openbsd"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/openharmony-arm64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/openharmony-arm64/-/openharmony-arm64-0.28.2.tgz",
+      "integrity": "sha512-WkhYDmpTjLvGlScA1rwjRUmhl4k8oXR3cIbtqWmELgU/dFeHHlEllxDvdWcNJV9rbzCexB5vz8gtNewWLgCT7Q==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "openharmony"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/sunos-x64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/sunos-x64/-/sunos-x64-0.28.2.tgz",
+      "integrity": "sha512-GPMSkTOtMnv2U2F8gxe4Io6qmVs+YKyp832Etqqxr0hFngmXQ3rzwytelm3GIn7T4VviRUlf3sOgBOiTdvaf7g==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "sunos"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/win32-arm64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/win32-arm64/-/win32-arm64-0.28.2.tgz",
+      "integrity": "sha512-PIhhEkE9uPBleRBrQEJpUn7MBnibZzbGzYWPmY3x+YoVg/95zbjB4CxPPOQ8l5tYYM4mMaCthF8/1DIfBQQyWQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/win32-ia32": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/win32-ia32/-/win32-ia32-0.28.2.tgz",
+      "integrity": "sha512-YmJbfTlvU7Sdn9BB+4PRES4oB6pxgS37MAONj+hBr/cpXS1aBPKXxNnDbu+QCWPj0o9dgyxeq79g6c5P8KeuYA==",
+      "cpu": [
+        "ia32"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@esbuild/win32-x64": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/@esbuild/win32-x64/-/win32-x64-0.28.2.tgz",
+      "integrity": "sha512-5ebpxr3nWMzrL/rnUI755Jkuee0bHL/Gq0WTF9lvcpv73wAp5eu8MfBUgWK9bhWvZjj7yX8etf/8tI8Ney695g==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/@eslint-community/eslint-utils": {
+      "version": "4.10.1",
+      "resolved": "https://registry.npmjs.org/@eslint-community/eslint-utils/-/eslint-utils-4.10.1.tgz",
+      "integrity": "sha512-cuadcxVFE8sDK6iWJbs8Sn0av2Nrh2QSGQhVlBW9AaAHqHwjWsZHT8LJ4hFGPh7ASBV2deFdM7H/DPjulmh8rg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "eslint-visitor-keys": "^3.4.3"
+      },
+      "engines": {
+        "node": "^12.22.0 || ^14.17.0 || >=16.0.0"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      },
+      "peerDependencies": {
+        "eslint": "^6.0.0 || ^7.0.0 || >=8.0.0"
+      }
+    },
+    "node_modules/@eslint-community/regexpp": {
+      "version": "4.12.3",
+      "resolved": "https://registry.npmjs.org/@eslint-community/regexpp/-/regexpp-4.12.3.tgz",
+      "integrity": "sha512-R76UKbvsqI68DJJVTVyqFKqU98CN4+B+acxNfEA2IFarSzP0SjtKf/3+fFiXzTyv5Fj3PxLkGHe2wnVWWMxobQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^12.0.0 || ^14.0.0 || >=16.0.0"
+      }
+    },
+    "node_modules/@eslint/config-array": {
+      "version": "0.23.6",
+      "resolved": "https://registry.npmjs.org/@eslint/config-array/-/config-array-0.23.6.tgz",
+      "integrity": "sha512-WrTH7nioI9QPY4NZGnsywmecswJdgeq4BCM76qok9VgjTO29ZgUzUvcuJLVPYVQM4uDbaPBU0M33R9DIxI8X3w==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "@eslint/object-schema": "^3.0.5",
+        "debug": "^4.3.1",
+        "minimatch": "^11.0.5"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      }
+    },
+    "node_modules/@eslint/config-helpers": {
+      "version": "0.7.0",
+      "resolved": "https://registry.npmjs.org/@eslint/config-helpers/-/config-helpers-0.7.0.tgz",
+      "integrity": "sha512-DObd/KKUsU+FaFv4PLxSRenpXfQWmPXXP3pPZ6/K1PCrMu2vQpMDMuQe/BqYeoLcz8ro0bVDF1RxOJgfVEdhUw==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "@eslint/core": "^1.2.1"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      }
+    },
+    "node_modules/@eslint/core": {
+      "version": "1.2.1",
+      "resolved": "https://registry.npmjs.org/@eslint/core/-/core-1.2.1.tgz",
+      "integrity": "sha512-MwcE1P+AZ4C6DWlpin/OmOA54mmIZ/+xZuJiQd4SyB29oAJjN30UW9wkKNptW2ctp4cEsvhlLY/CsQ1uoHDloQ==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "@types/json-schema": "^7.0.15"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      }
+    },
+    "node_modules/@eslint/js": {
+      "version": "10.0.1",
+      "resolved": "https://registry.npmjs.org/@eslint/js/-/js-10.0.1.tgz",
+      "integrity": "sha512-zeR9k5pd4gxjZ0abRoIaxdc7I3nDktoXZk2qOv9gCNWx3mVwEn32VRhyLaRsDiJjTs0xq/T8mfPtyuXu7GWBcA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://eslint.org/donate"
+      },
+      "peerDependencies": {
+        "eslint": "^10.0.0"
+      },
+      "peerDependenciesMeta": {
+        "eslint": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@eslint/object-schema": {
+      "version": "3.0.5",
+      "resolved": "https://registry.npmjs.org/@eslint/object-schema/-/object-schema-3.0.5.tgz",
+      "integrity": "sha512-vqTaUEgxzm+YDSdElad6PiRoX4t8VGDjCtt05zn4nU810UIx/uNEV7/lZJ6KwFThKZOzOxzXy48da+No7HZaMw==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      }
+    },
+    "node_modules/@eslint/plugin-kit": {
+      "version": "0.7.3",
+      "resolved": "https://registry.npmjs.org/@eslint/plugin-kit/-/plugin-kit-0.7.3.tgz",
+      "integrity": "sha512-IkO+/KEUvwbVpiURZg+P7zF74z5Jxe0UgJxVni+RtoHQ6IZieXaO02kmadomap/q+l6bc/jdPGGqTjhuZnuz1Q==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "@eslint/core": "^1.2.1",
+        "levn": "^0.4.1"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      }
+    },
+    "node_modules/@exodus/bytes": {
+      "version": "1.16.0",
+      "resolved": "https://registry.npmjs.org/@exodus/bytes/-/bytes-1.16.0.tgz",
+      "integrity": "sha512-IcpW84uEn3N7ETtNZMlxKhfl6Pec8rUNGOTBtWbK1FKhJxIFAptZyVrvVRVBimAJxJCgc3PxepxkdWWG4DVzfA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^20.19.0 || ^22.12.0 || >=24.0.0"
+      },
+      "peerDependencies": {
+        "@noble/hashes": "^1.8.0 || ^2.0.0"
+      },
+      "peerDependenciesMeta": {
+        "@noble/hashes": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@harperfast/extended-iterable": {
+      "version": "1.0.5",
+      "resolved": "https://registry.npmjs.org/@harperfast/extended-iterable/-/extended-iterable-1.0.5.tgz",
+      "integrity": "sha512-4ScXlphaKEa49RpHmqwATq9QI9aUTdWVYDlJkzxhsD7ShJP+pHCYLznMO9n/wREY8jPjRZ59wLJY6HM5yB5Gkw==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "optional": true
+    },
+    "node_modules/@humanfs/core": {
+      "version": "0.19.2",
+      "resolved": "https://registry.npmjs.org/@humanfs/core/-/core-0.19.2.tgz",
+      "integrity": "sha512-UhXNm+CFMWcbChXywFwkmhqjs3PRCmcSa/hfBgLIb7oQ5HNb1wS0icWsGtSAUNgefHeI+eBrA8I1fxmbHsGdvA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "@humanfs/types": "^0.15.0"
+      },
+      "engines": {
+        "node": ">=18.18.0"
+      }
+    },
+    "node_modules/@humanfs/node": {
+      "version": "0.16.8",
+      "resolved": "https://registry.npmjs.org/@humanfs/node/-/node-0.16.8.tgz",
+      "integrity": "sha512-gE1eQNZ3R++kTzFUpdGlpmy8kDZD/MLyHqDwqjkVQI0JMdI1D51sy1H958PNXYkM2rAac7e5/CnIKZrHtPh3BQ==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "@humanfs/core": "^0.19.2",
+        "@humanfs/types": "^0.15.0",
+        "@humanwhocodes/retry": "^0.4.0"
+      },
+      "engines": {
+        "node": ">=18.18.0"
+      }
+    },
+    "node_modules/@humanfs/types": {
+      "version": "0.15.0",
+      "resolved": "https://registry.npmjs.org/@humanfs/types/-/types-0.15.0.tgz",
+      "integrity": "sha512-ZZ1w0aoQkwuUuC7Yf+7sdeaNfqQiiLcSRbfI08oAxqLtpXQr9AIVX7Ay7HLDuiLYAaFPu8oBYNq/QIi9URHJ3Q==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": ">=18.18.0"
+      }
+    },
+    "node_modules/@humanwhocodes/module-importer": {
+      "version": "1.0.1",
+      "resolved": "https://registry.npmjs.org/@humanwhocodes/module-importer/-/module-importer-1.0.1.tgz",
+      "integrity": "sha512-bxveV4V8v5Yb4ncFTT3rPSgZBOpCkjfK0y4oVVVJwIuDVBRMDXrPyXRL988i5ap9m9bnyEEjWfm5WkBmtffLfA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": ">=12.22"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/nzakas"
+      }
+    },
+    "node_modules/@humanwhocodes/retry": {
+      "version": "0.4.3",
+      "resolved": "https://registry.npmjs.org/@humanwhocodes/retry/-/retry-0.4.3.tgz",
+      "integrity": "sha512-bV0Tgo9K4hfPCek+aMAn81RppFKv2ySDQeMoSZuvTASywNTnVJCArCZE2FWqpvIatKu7VMRLWlR1EazvVhDyhQ==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": ">=18.18"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/nzakas"
+      }
+    },
+    "node_modules/@inquirer/ansi": {
+      "version": "2.0.10",
+      "resolved": "https://registry.npmjs.org/@inquirer/ansi/-/ansi-2.0.10.tgz",
+      "integrity": "sha512-dwrc+1aqVZpHNkNDswXGtn1typ+Pxpo5FHZRyBw1le7onEJUkPUkYOY1FIFC1LvFMYUqqLuWBwElhAmencL7MQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      }
+    },
+    "node_modules/@inquirer/checkbox": {
+      "version": "5.2.8",
+      "resolved": "https://registry.npmjs.org/@inquirer/checkbox/-/checkbox-5.2.8.tgz",
+      "integrity": "sha512-NY/S1EalQhlonqhwwsarrcnkH7s9ByQuvjWYdk1jB2Gb9EPQJjKkhCTWjM3yQ0UpHaLm1XbIL89b+32G8rhO5w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/ansi": "^2.0.10",
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/figures": "^2.0.10",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/checkbox/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/confirm": {
+      "version": "6.3.2",
+      "resolved": "https://registry.npmjs.org/@inquirer/confirm/-/confirm-6.3.2.tgz",
+      "integrity": "sha512-Xvr/0HggjddPtGppuqVmxhTw+Hr8PvsZ/k0HmOEaAqQEt80OITNkFWnsdNmyT0/eM4Ab+iJLx2R8rctlEyfSVg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/core": "^12.0.3",
+        "@inquirer/type": "4.1.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/core": {
+      "version": "12.0.6",
+      "resolved": "https://registry.npmjs.org/@inquirer/core/-/core-12.0.6.tgz",
+      "integrity": "sha512-5yxn2LsJ8Tu4ei2a+yNkmFRhM/cb+JMEsEs/AW6CCOnBnpMy4IjYiPMFyHtYq8weOmlTyqqCx40y0DsD7OsEPw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/ansi": "^2.0.10",
+        "@inquirer/figures": "^2.0.10",
+        "@inquirer/type": "4.2.1",
+        "cli-width": "^4.1.0",
+        "fast-wrap-ansi": "^0.2.0",
+        "mute-stream": "^3.0.0",
+        "signal-exit": "^4.1.0"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/core/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/editor": {
+      "version": "5.3.6",
+      "resolved": "https://registry.npmjs.org/@inquirer/editor/-/editor-5.3.6.tgz",
+      "integrity": "sha512-Z5SOeRC5VNkINfKN4rY8BSaYKb3GYi8iSEqZZRqogsE2GhBBToQ0Xw25SbI+4bcatLzU009mZ5d9EuJNiJuUCg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/external-editor": "^3.0.7",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/editor/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/expand": {
+      "version": "5.1.8",
+      "resolved": "https://registry.npmjs.org/@inquirer/expand/-/expand-5.1.8.tgz",
+      "integrity": "sha512-dMEnTkpLqzM/sbILwL7QJgx9iX5hoEM8+bh6shgwd9mYJamdOnth7y2mMaFd08Glj9AXEFKllWcGYyBqnJsHrA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/expand/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/external-editor": {
+      "version": "3.0.7",
+      "resolved": "https://registry.npmjs.org/@inquirer/external-editor/-/external-editor-3.0.7.tgz",
+      "integrity": "sha512-enNqTJpojgISCG+a5acjnfJ02hcRTFUBVm8uXiCY40PRPZtSzFnNLskOTU+kDUUEODYma90syxuea1rRtUFh0Q==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "chardet": "^2.1.1",
+        "iconv-lite": "^0.7.2"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/figures": {
+      "version": "2.0.10",
+      "resolved": "https://registry.npmjs.org/@inquirer/figures/-/figures-2.0.10.tgz",
+      "integrity": "sha512-51elrUJV3jZpvD0ygz8+U10Kc6+Lzqln+/tYmnbhy6jo5oXpE6hMCcv+OTBC0enwJXsb3JIuT3VtEinRNCSK2A==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      }
+    },
+    "node_modules/@inquirer/input": {
+      "version": "5.1.9",
+      "resolved": "https://registry.npmjs.org/@inquirer/input/-/input-5.1.9.tgz",
+      "integrity": "sha512-2Vd5T7lTxfgJMpAd3aOu6bQpbUnCU7tBgvTQIZkP/7juJzmRmTM2t5XfOCuirFduWLTSJI/WZp32Cq1E01TVeg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/input/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/number": {
+      "version": "4.2.6",
+      "resolved": "https://registry.npmjs.org/@inquirer/number/-/number-4.2.6.tgz",
+      "integrity": "sha512-22LnGGCDm1M/pKXxxF8n6ppr/1IztdsxqeqeBRUMTTNnJTkjIBiAkewiDM4u/gjtazj/FvZS+nk9AbO/vEcBFQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/number/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/password": {
+      "version": "5.2.5",
+      "resolved": "https://registry.npmjs.org/@inquirer/password/-/password-5.2.5.tgz",
+      "integrity": "sha512-0v0wLQA4uhWbybmdH6oPl7ooxCiymNylkvi2gCSc+mA5ZQB6QoJLVhoHq12T82lhozpp9fpMJnJkC1nJrU/A+A==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/ansi": "^2.0.10",
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/password/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/prompts": {
+      "version": "8.7.2",
+      "resolved": "https://registry.npmjs.org/@inquirer/prompts/-/prompts-8.7.2.tgz",
+      "integrity": "sha512-QoRB4wFIjgH5iOhSjoIKMkTvSHDuV+O3OITlIqAYO0oK5x364GJILXiMBvlPiE+klg7Xx9tq5XVqQHcGUDYYPA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/checkbox": "^5.2.5",
+        "@inquirer/confirm": "^6.3.2",
+        "@inquirer/editor": "^5.3.3",
+        "@inquirer/expand": "^5.1.5",
+        "@inquirer/input": "^5.1.6",
+        "@inquirer/number": "^4.2.3",
+        "@inquirer/password": "^5.2.2",
+        "@inquirer/rawlist": "^5.3.5",
+        "@inquirer/search": "^4.3.3",
+        "@inquirer/select": "^5.2.5"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/rawlist": {
+      "version": "5.3.8",
+      "resolved": "https://registry.npmjs.org/@inquirer/rawlist/-/rawlist-5.3.8.tgz",
+      "integrity": "sha512-h+6Y4pPvYvuRbksn1kIBdD9tCYD+E468W5sIcVfLmoLP5IasnY0r33N+r+46ej/P8b2PCREjyKR+MnnfPGdTzg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/rawlist/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/search": {
+      "version": "4.3.6",
+      "resolved": "https://registry.npmjs.org/@inquirer/search/-/search-4.3.6.tgz",
+      "integrity": "sha512-JZj9ttkIvuaFQIc2oxsyqC1ad05WL02ku6W/INVKTCzNaVq1KkhP3AfTRC0m7OWlKZyw+EWwPBFZfYiG9jF6Yw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/figures": "^2.0.10",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/search/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/select": {
+      "version": "5.2.8",
+      "resolved": "https://registry.npmjs.org/@inquirer/select/-/select-5.2.8.tgz",
+      "integrity": "sha512-BklkkAAOpjdCfuQw5fVGcDuhKxA7T1iBpn6b2JUvDDdkIsO3Ftlg+WnWUCVpkUBFagL2o036OFW+xL4lC9wIPw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/ansi": "^2.0.10",
+        "@inquirer/core": "^12.0.6",
+        "@inquirer/figures": "^2.0.10",
+        "@inquirer/type": "4.2.1"
+      },
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/select/node_modules/@inquirer/type": {
+      "version": "4.2.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.2.1.tgz",
+      "integrity": "sha512-lDkPsnv5M5CcYB2T1qTc3dobNTPkVr4DU3Ic2Q6SW8/qVRHgvzdRdmVZ6YqG9Ag1aJTeMsLU0s0WPRh3CZWDQQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@inquirer/type": {
+      "version": "4.1.1",
+      "resolved": "https://registry.npmjs.org/@inquirer/type/-/type-4.1.1.tgz",
+      "integrity": "sha512-yJoHYrMnxIsJZCY+0Vb66Dy3he3kL3e2wOBKhoSwWWAzZAY82emlxwgprCtp6yRixvNRNq9ztfRWQYPNr3Go7A==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=23.5.0 || ^22.13.0 || ^20.17.0"
+      },
+      "peerDependencies": {
+        "@types/node": ">=18"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@isaacs/nonrecursive-glob-match": {
+      "version": "1.1.0",
+      "resolved": "https://registry.npmjs.org/@isaacs/nonrecursive-glob-match/-/nonrecursive-glob-match-1.1.0.tgz",
+      "integrity": "sha512-GPm/Dbvk5RLmhRnxXIa7nTpK0xtl4E0wj0MslsuNiJ1FIROU+2+9lgUC/dgF7Ey4QCWhfEsgxilMRMCdHPfDfw==",
+      "dev": true,
+      "license": "BlueOak-1.0.0"
+    },
+    "node_modules/@jridgewell/gen-mapping": {
+      "version": "0.3.13",
+      "resolved": "https://registry.npmjs.org/@jridgewell/gen-mapping/-/gen-mapping-0.3.13.tgz",
+      "integrity": "sha512-2kkt/7niJ6MgEPxF0bYdQ6etZaA+fQvDcLKckhy1yIQOzaoKjBBjSj63/aLVjYE3qhRt5dvM+uUyfCg6UKCBbA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@jridgewell/sourcemap-codec": "^1.5.0",
+        "@jridgewell/trace-mapping": "^0.3.24"
+      }
+    },
+    "node_modules/@jridgewell/resolve-uri": {
+      "version": "3.1.3",
+      "resolved": "https://registry.npmjs.org/@jridgewell/resolve-uri/-/resolve-uri-3.1.3.tgz",
+      "integrity": "sha512-lhTtjtoEArWBjismtfS761S9Hlyn+nIZqOZVYoZ1Xn82PMNMVnk+jj/NhC4fAXGTs7ydONcJiR5vyQBTMDu27g==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=6.0.0"
+      }
+    },
+    "node_modules/@jridgewell/sourcemap-codec": {
+      "version": "1.6.0",
+      "resolved": "https://registry.npmjs.org/@jridgewell/sourcemap-codec/-/sourcemap-codec-1.6.0.tgz",
+      "integrity": "sha512-T7jf+5zgsZHwNJ4lvQ7/aezbyk0nNX+zJVWpmHA7VYsEx7a7qr5Rg5IbtJFqkgze5Y2sruq1RUY8Q837Od7iFw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@jridgewell/trace-mapping": {
+      "version": "0.3.31",
+      "resolved": "https://registry.npmjs.org/@jridgewell/trace-mapping/-/trace-mapping-0.3.31.tgz",
+      "integrity": "sha512-zzNR+SdQSDJzc8joaeP8QQoCQr8NuYx2dIIytl1QeBEZHJ9uW6hebsrYgbz8hJwUQao3TWCMtmfV8Nu1twOLAw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@jridgewell/resolve-uri": "^3.1.0",
+        "@jridgewell/sourcemap-codec": "^1.4.14"
+      }
+    },
+    "node_modules/@keyv/bigmap": {
+      "version": "1.3.1",
+      "resolved": "https://registry.npmjs.org/@keyv/bigmap/-/bigmap-1.3.1.tgz",
+      "integrity": "sha512-WbzE9sdmQtKy8vrNPa9BRnwZh5UF4s1KTmSK0KUVLo3eff5BlQNNWDnFOouNpKfPKDnms9xynJjsMYjMaT/aFQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "hashery": "^1.4.0",
+        "hookified": "^1.15.0"
+      },
+      "engines": {
+        "node": ">= 18"
+      },
+      "peerDependencies": {
+        "keyv": "^5.6.0"
+      }
+    },
+    "node_modules/@keyv/serialize": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@keyv/serialize/-/serialize-1.1.1.tgz",
+      "integrity": "sha512-dXn3FZhPv0US+7dtJsIi2R+c7qWYiReoEh5zUntWCf4oSpMNib8FDhSoed6m3QyZdx5hK7iLFkYk3rNxwt8vTA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@listr2/prompt-adapter-inquirer": {
+      "version": "4.2.7",
+      "resolved": "https://registry.npmjs.org/@listr2/prompt-adapter-inquirer/-/prompt-adapter-inquirer-4.2.7.tgz",
+      "integrity": "sha512-k180vxSv2KqmnDxoato6pCqEJsov4U5C0EVmldZkAdNeVBxY48A/LM6TCNPGIzDK/iZSfsZP0Mw+gbWc5hXLyA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@inquirer/type": "^4.0.7"
+      },
+      "engines": {
+        "node": ">=22.13.0"
+      },
+      "peerDependencies": {
+        "@inquirer/prompts": ">= 3 < 9",
+        "listr2": "11.1.0"
+      }
+    },
+    "node_modules/@lmdb/lmdb-darwin-arm64": {
+      "version": "3.5.6",
+      "resolved": "https://registry.npmjs.org/@lmdb/lmdb-darwin-arm64/-/lmdb-darwin-arm64-3.5.6.tgz",
+      "integrity": "sha512-mY5FG4TjPAkY4P0w+OhHaUka5mDh2TX2WKYIwuKzJ1zeW3VvRgxdam/lGJTquI+bthTx5CSHDW+BAQCnNAzkEA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ]
+    },
+    "node_modules/@lmdb/lmdb-darwin-x64": {
+      "version": "3.5.6",
+      "resolved": "https://registry.npmjs.org/@lmdb/lmdb-darwin-x64/-/lmdb-darwin-x64-3.5.6.tgz",
+      "integrity": "sha512-foa+pwitysO8k+xhs7psBFfTKnVgR69NlZRRTHaFVDqphh7AdGpLeyRzKw/ofatr/sN6TiHRRW6mmop0ZrrppQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ]
+    },
+    "node_modules/@lmdb/lmdb-linux-arm": {
+      "version": "3.5.6",
+      "resolved": "https://registry.npmjs.org/@lmdb/lmdb-linux-arm/-/lmdb-linux-arm-3.5.6.tgz",
+      "integrity": "sha512-QR4YRyR5h5Z8eGXrNQjiyo2NNDfqi3tCc9dQG5Is1blCt+qWw1ZoBWhlWAr5d+jshkifMIJjVHzHGKbkKzF8Tw==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ]
+    },
+    "node_modules/@lmdb/lmdb-linux-arm64": {
+      "version": "3.5.6",
+      "resolved": "https://registry.npmjs.org/@lmdb/lmdb-linux-arm64/-/lmdb-linux-arm64-3.5.6.tgz",
+      "integrity": "sha512-HmiyFFdJa38s1heCMSooSPaBSFTHJ3C+ERPp28xAPlDX1YiALJVOgbry065nXd8Y7KISWjnw05zpG1RX8IfftA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ]
+    },
+    "node_modules/@lmdb/lmdb-linux-x64": {
+      "version": "3.5.6",
+      "resolved": "https://registry.npmjs.org/@lmdb/lmdb-linux-x64/-/lmdb-linux-x64-3.5.6.tgz",
+      "integrity": "sha512-ADzCuCF2cTNiX9kDScqcz1fjnAkxPpQNneV3KFTdV3wWtVlI2sTGzySoMTgDpinkMMFj1NTJlxA6XR8fwc4hlA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ]
+    },
+    "node_modules/@lmdb/lmdb-win32-arm64": {
+      "version": "3.5.6",
+      "resolved": "https://registry.npmjs.org/@lmdb/lmdb-win32-arm64/-/lmdb-win32-arm64-3.5.6.tgz",
+      "integrity": "sha512-J7A9aEQsQiv0TYtBGL7NDIPp2lOS8nnl+zm4sWZm1xlsTTaQ4PgD096Adzdrk27rw3UxCkDXdCUa4ax41oztBQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ]
+    },
+    "node_modules/@lmdb/lmdb-win32-x64": {
+      "version": "3.5.6",
+      "resolved": "https://registry.npmjs.org/@lmdb/lmdb-win32-x64/-/lmdb-win32-x64-3.5.6.tgz",
+      "integrity": "sha512-1g7G0knRX2iV/voDu54yxrGqw5Dk0w2oIYb7dgJq8IkOi+m7wbD8Q3QpPFjh0C01G58S88dqGn03len6UPCXsg==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ]
+    },
+    "node_modules/@modelcontextprotocol/core": {
+      "version": "2.3.1",
+      "resolved": "https://registry.npmjs.org/@modelcontextprotocol/core/-/core-2.3.1.tgz",
+      "integrity": "sha512-laVmIhPGpWi7rG9q+0UigblRN0Hws/Yjlb6qLFtVqryXVLkc4h+yN8z731POD2LnAGQlFe7/tXhUm7Bi0YB91g==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "zod": "^4.2.0"
+      },
+      "engines": {
+        "node": ">=20"
+      }
+    },
+    "node_modules/@modelcontextprotocol/server": {
+      "version": "2.3.1",
+      "resolved": "https://registry.npmjs.org/@modelcontextprotocol/server/-/server-2.3.1.tgz",
+      "integrity": "sha512-e59MfWuSssj6DoQ96JCTqdW1AXT5/XtnTl0WWd6MU1Ka434fFUGGosCLJbGNySDhHGvxQWoRWK137FXYFkYNWw==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "@modelcontextprotocol/core": "2.3.1",
+        "zod": "^4.2.0"
+      },
+      "engines": {
+        "node": ">=20"
+      }
+    },
+    "node_modules/@msgpackr-extract/msgpackr-extract-darwin-arm64": {
+      "version": "3.0.7",
+      "resolved": "https://registry.npmjs.org/@msgpackr-extract/msgpackr-extract-darwin-arm64/-/msgpackr-extract-darwin-arm64-3.0.7.tgz",
+      "integrity": "sha512-2zPHLn+MuGJ6GP/5jDrwa9Jy0CI+D3Ibpvopf5SFfmc1G9gdofR4uB7YrJAAp4vodn/7iDOciyv8bgkRPLw7cA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ]
+    },
+    "node_modules/@msgpackr-extract/msgpackr-extract-darwin-x64": {
+      "version": "3.0.7",
+      "resolved": "https://registry.npmjs.org/@msgpackr-extract/msgpackr-extract-darwin-x64/-/msgpackr-extract-darwin-x64-3.0.7.tgz",
+      "integrity": "sha512-of1miwFfEdgs5nythewsEoocfpbjzUf8PC996YDe3kAyv0ZJiMJs5NXlYhE6IdjxfNEPqUXj/BYBnpD8kRdfeQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ]
+    },
+    "node_modules/@msgpackr-extract/msgpackr-extract-linux-arm": {
+      "version": "3.0.7",
+      "resolved": "https://registry.npmjs.org/@msgpackr-extract/msgpackr-extract-linux-arm/-/msgpackr-extract-linux-arm-3.0.7.tgz",
+      "integrity": "sha512-aDPbiEkFHs3H68705JKxJ15IT41wFdvDhba1pL8ygfdoshboL5dsXtiu76/CqhLWYneE+9hwBE+0abqNOiQ4Bw==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ]
+    },
+    "node_modules/@msgpackr-extract/msgpackr-extract-linux-arm64": {
+      "version": "3.0.7",
+      "resolved": "https://registry.npmjs.org/@msgpackr-extract/msgpackr-extract-linux-arm64/-/msgpackr-extract-linux-arm64-3.0.7.tgz",
+      "integrity": "sha512-jcRydYARTW0gX5idJhxV7m3KkRUD7KtZLYFF1ZY18HrPqpGY0TCqPUTJCwka2kVfVOwfKs3ZmlPSmQb4S6xj7w==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ]
+    },
+    "node_modules/@msgpackr-extract/msgpackr-extract-linux-x64": {
+      "version": "3.0.7",
+      "resolved": "https://registry.npmjs.org/@msgpackr-extract/msgpackr-extract-linux-x64/-/msgpackr-extract-linux-x64-3.0.7.tgz",
+      "integrity": "sha512-A9xOmARctmUvHrBj5GGzGAigsZFnqE4kld5oprX3PyPbkVALV4jwBc17gPZrhSOvnXQc81hE9K7S2hDUCgialA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ]
+    },
+    "node_modules/@msgpackr-extract/msgpackr-extract-win32-x64": {
+      "version": "3.0.7",
+      "resolved": "https://registry.npmjs.org/@msgpackr-extract/msgpackr-extract-win32-x64/-/msgpackr-extract-win32-x64-3.0.7.tgz",
+      "integrity": "sha512-PRBiOqK4mcR0rvm6nybO7pSOYRR2Zza0+43UK2IvbVGelzMqZViiZJmOWGuWOX678QKESO6YrHx36z43nSS6iQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ]
+    },
+    "node_modules/@napi-rs/nice": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice/-/nice-1.1.1.tgz",
+      "integrity": "sha512-xJIPs+bYuc9ASBl+cvGsKbGrJmS6fAKaSZCnT0lhahT5rhA2VVy9/EcIgd2JhtEuFOJNx7UHNn/qiTPTY4nrQw==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "engines": {
+        "node": ">= 10"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/Brooooooklyn"
+      },
+      "optionalDependencies": {
+        "@napi-rs/nice-android-arm-eabi": "1.1.1",
+        "@napi-rs/nice-android-arm64": "1.1.1",
+        "@napi-rs/nice-darwin-arm64": "1.1.1",
+        "@napi-rs/nice-darwin-x64": "1.1.1",
+        "@napi-rs/nice-freebsd-x64": "1.1.1",
+        "@napi-rs/nice-linux-arm-gnueabihf": "1.1.1",
+        "@napi-rs/nice-linux-arm64-gnu": "1.1.1",
+        "@napi-rs/nice-linux-arm64-musl": "1.1.1",
+        "@napi-rs/nice-linux-ppc64-gnu": "1.1.1",
+        "@napi-rs/nice-linux-riscv64-gnu": "1.1.1",
+        "@napi-rs/nice-linux-s390x-gnu": "1.1.1",
+        "@napi-rs/nice-linux-x64-gnu": "1.1.1",
+        "@napi-rs/nice-linux-x64-musl": "1.1.1",
+        "@napi-rs/nice-openharmony-arm64": "1.1.1",
+        "@napi-rs/nice-win32-arm64-msvc": "1.1.1",
+        "@napi-rs/nice-win32-ia32-msvc": "1.1.1",
+        "@napi-rs/nice-win32-x64-msvc": "1.1.1"
+      }
+    },
+    "node_modules/@napi-rs/nice-android-arm-eabi": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-android-arm-eabi/-/nice-android-arm-eabi-1.1.1.tgz",
+      "integrity": "sha512-kjirL3N6TnRPv5iuHw36wnucNqXAO46dzK9oPb0wj076R5Xm8PfUVA9nAFB5ZNMmfJQJVKACAPd/Z2KYMppthw==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-android-arm64": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-android-arm64/-/nice-android-arm64-1.1.1.tgz",
+      "integrity": "sha512-blG0i7dXgbInN5urONoUCNf+DUEAavRffrO7fZSeoRMJc5qD+BJeNcpr54msPF6qfDD6kzs9AQJogZvT2KD5nw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-darwin-arm64": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-darwin-arm64/-/nice-darwin-arm64-1.1.1.tgz",
+      "integrity": "sha512-s/E7w45NaLqTGuOjC2p96pct4jRfo61xb9bU1unM/MJ/RFkKlJyJDx7OJI/O0ll/hrfpqKopuAFDV8yo0hfT7A==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-darwin-x64": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-darwin-x64/-/nice-darwin-x64-1.1.1.tgz",
+      "integrity": "sha512-dGoEBnVpsdcC+oHHmW1LRK5eiyzLwdgNQq3BmZIav+9/5WTZwBYX7r5ZkQC07Nxd3KHOCkgbHSh4wPkH1N1LiQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-freebsd-x64": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-freebsd-x64/-/nice-freebsd-x64-1.1.1.tgz",
+      "integrity": "sha512-kHv4kEHAylMYmlNwcQcDtXjklYp4FCf0b05E+0h6nDHsZ+F0bDe04U/tXNOqrx5CmIAth4vwfkjjUmp4c4JktQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "freebsd"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-linux-arm-gnueabihf": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-linux-arm-gnueabihf/-/nice-linux-arm-gnueabihf-1.1.1.tgz",
+      "integrity": "sha512-E1t7K0efyKXZDoZg1LzCOLxgolxV58HCkaEkEvIYQx12ht2pa8hoBo+4OB3qh7e+QiBlp1SRf+voWUZFxyhyqg==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-linux-arm64-gnu": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-linux-arm64-gnu/-/nice-linux-arm64-gnu-1.1.1.tgz",
+      "integrity": "sha512-CIKLA12DTIZlmTaaKhQP88R3Xao+gyJxNWEn04wZwC2wmRapNnxCUZkVwggInMJvtVElA+D4ZzOU5sX4jV+SmQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-linux-arm64-musl": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-linux-arm64-musl/-/nice-linux-arm64-musl-1.1.1.tgz",
+      "integrity": "sha512-+2Rzdb3nTIYZ0YJF43qf2twhqOCkiSrHx2Pg6DJaCPYhhaxbLcdlV8hCRMHghQ+EtZQWGNcS2xF4KxBhSGeutg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-linux-ppc64-gnu": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-linux-ppc64-gnu/-/nice-linux-ppc64-gnu-1.1.1.tgz",
+      "integrity": "sha512-4FS8oc0GeHpwvv4tKciKkw3Y4jKsL7FRhaOeiPei0X9T4Jd619wHNe4xCLmN2EMgZoeGg+Q7GY7BsvwKpL22Tg==",
+      "cpu": [
+        "ppc64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-linux-riscv64-gnu": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-linux-riscv64-gnu/-/nice-linux-riscv64-gnu-1.1.1.tgz",
+      "integrity": "sha512-HU0nw9uD4FO/oGCCk409tCi5IzIZpH2agE6nN4fqpwVlCn5BOq0MS1dXGjXaG17JaAvrlpV5ZeyZwSon10XOXw==",
+      "cpu": [
+        "riscv64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-linux-s390x-gnu": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-linux-s390x-gnu/-/nice-linux-s390x-gnu-1.1.1.tgz",
+      "integrity": "sha512-2YqKJWWl24EwrX0DzCQgPLKQBxYDdBxOHot1KWEq7aY2uYeX+Uvtv4I8xFVVygJDgf6/92h9N3Y43WPx8+PAgQ==",
+      "cpu": [
+        "s390x"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-linux-x64-gnu": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-linux-x64-gnu/-/nice-linux-x64-gnu-1.1.1.tgz",
+      "integrity": "sha512-/gaNz3R92t+dcrfCw/96pDopcmec7oCcAQ3l/M+Zxr82KT4DljD37CpgrnXV+pJC263JkW572pdbP3hP+KjcIg==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-linux-x64-musl": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-linux-x64-musl/-/nice-linux-x64-musl-1.1.1.tgz",
+      "integrity": "sha512-xScCGnyj/oppsNPMnevsBe3pvNaoK7FGvMjT35riz9YdhB2WtTG47ZlbxtOLpjeO9SqqQ2J2igCmz6IJOD5JYw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-openharmony-arm64": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-openharmony-arm64/-/nice-openharmony-arm64-1.1.1.tgz",
+      "integrity": "sha512-6uJPRVwVCLDeoOaNyeiW0gp2kFIM4r7PL2MczdZQHkFi9gVlgm+Vn+V6nTWRcu856mJ2WjYJiumEajfSm7arPQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "openharmony"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-win32-arm64-msvc": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-win32-arm64-msvc/-/nice-win32-arm64-msvc-1.1.1.tgz",
+      "integrity": "sha512-uoTb4eAvM5B2aj/z8j+Nv8OttPf2m+HVx3UjA5jcFxASvNhQriyCQF1OB1lHL43ZhW+VwZlgvjmP5qF3+59atA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-win32-ia32-msvc": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-win32-ia32-msvc/-/nice-win32-ia32-msvc-1.1.1.tgz",
+      "integrity": "sha512-CNQqlQT9MwuCsg1Vd/oKXiuH+TcsSPJmlAFc5frFyX/KkOh0UpBLEj7aoY656d5UKZQMQFP7vJNa1DNUNORvug==",
+      "cpu": [
+        "ia32"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/nice-win32-x64-msvc": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@napi-rs/nice-win32-x64-msvc/-/nice-win32-x64-msvc-1.1.1.tgz",
+      "integrity": "sha512-vB+4G/jBQCAh0jelMTY3+kgFy00Hlx2f2/1zjMoH821IbplbWZOkLiTYXQkygNTzQJTq5cvwBDgn2ppHD+bglQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">= 10"
+      }
+    },
+    "node_modules/@napi-rs/wasm-runtime": {
+      "version": "1.2.7",
+      "resolved": "https://registry.npmjs.org/@napi-rs/wasm-runtime/-/wasm-runtime-1.2.7.tgz",
+      "integrity": "sha512-zJccwplOAbgfZju95IUHazLnx9RAPtPN2YGJXI6UbrgeaR9QfPjGrQL6ERkSAtnVCA4Q+83ApGyaX5zdpCaKkQ==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "@tybys/wasm-util": "^0.10.3"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=23.5.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/Brooooooklyn"
+      },
+      "peerDependencies": {
+        "@emnapi/core": "^1.7.1 || 2.0.0-beta.2 || 2.0.0-beta.3",
+        "@emnapi/runtime": "^1.7.1 || 2.0.0-beta.2 || 2.0.0-beta.3"
+      }
+    },
+    "node_modules/@oxc-parser/binding-android-arm-eabi": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-android-arm-eabi/-/binding-android-arm-eabi-0.156.0.tgz",
+      "integrity": "sha512-RMq7DKNzEp1T51QKNLTn0NryNEt2IYfh7mZBlIdi2Ju52ltOEDMeIXv0XBpA6dL7j7ChjlcovtGcc1Jv4qMipg==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-android-arm64": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-android-arm64/-/binding-android-arm64-0.156.0.tgz",
+      "integrity": "sha512-mwkWKhOBpmh8fWc3m4MiLsmEAtx0YuHmvyo9ff557cnb3QZ2kt2eauSz75wCGIpiZG3gUsJ4WwzEjm4R4/BHig==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-darwin-arm64": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-darwin-arm64/-/binding-darwin-arm64-0.156.0.tgz",
+      "integrity": "sha512-6pGR5fUszM9M4eBBapqpGjCRJolFwuCldx8bRQjqXyM09cQysBTWVF2Ttg4UNJVxYSaw5RRINbveCOOCrsuGvA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-darwin-x64": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-darwin-x64/-/binding-darwin-x64-0.156.0.tgz",
+      "integrity": "sha512-M9QghL7uCAqMKjYJv1rDGblfEvkeQu3QzTPd7Uwo16gG3uO7m9ikVQ9OL8FZTnKzU4vbCEby6kTlEkqN+JeEMA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-freebsd-x64": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-freebsd-x64/-/binding-freebsd-x64-0.156.0.tgz",
+      "integrity": "sha512-lX0ANxSwAOrpOT7NHB+YsrBqDJ8sOVon5m7GS9eQtkuUeNzQMMGpFsJLsStawTbrdwOF5KDVxgPWcKmt/DIZUQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "freebsd"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-arm-gnueabihf": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-arm-gnueabihf/-/binding-linux-arm-gnueabihf-0.156.0.tgz",
+      "integrity": "sha512-iPgYpasRcqk7X3TGncQg7B+6RotDvG8weug0UrgF+FXLf4KmaNDyT91BKONlqbHcNgK9Nryp7AEZGuQn32fP6g==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-arm-musleabihf": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-arm-musleabihf/-/binding-linux-arm-musleabihf-0.156.0.tgz",
+      "integrity": "sha512-sJqJDEZevtkEfoxrXfaRTkSt6Itckr549cIfBbs11UgXv8bFyqQsXTQa6iKm8mTiWYmCDDFJf7TLnqxcbqzPOw==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-arm64-gnu": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-arm64-gnu/-/binding-linux-arm64-gnu-0.156.0.tgz",
+      "integrity": "sha512-mrQs5OdRiqKskRuWEORPKT6YGIFhrpVvCvL9hqVaIh60EzgR4qjPvSsV6hWZcOfyWHBTbdEvfnDJPh/eQlxPRQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-arm64-musl": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-arm64-musl/-/binding-linux-arm64-musl-0.156.0.tgz",
+      "integrity": "sha512-ZtPqgCU3+wpU7dvX7YbaEiw71r0UdguzuPhcx4PIEZSs4XFqc6F5wXCtNdb6M7m3DMErlxrwosryoXrzYOY/Gg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-ppc64-gnu": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-ppc64-gnu/-/binding-linux-ppc64-gnu-0.156.0.tgz",
+      "integrity": "sha512-ZuGRT/adReZZJn3PYNneb1HQIOH0iIZ2fzFgC1/XJYpMQ5KsRKmWIEzy3wEFsUwIOTomCmnmTZ/zbFYo9z9VeA==",
+      "cpu": [
+        "ppc64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-riscv64-gnu": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-riscv64-gnu/-/binding-linux-riscv64-gnu-0.156.0.tgz",
+      "integrity": "sha512-T+iWCeAOoEAJpHqr6/pogHIv98g9p8Ctccysm/h962hG4ayX5OL2c0Ih4oYe+JuFndLXy/OASvwMlTPe76sIiw==",
+      "cpu": [
+        "riscv64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-riscv64-musl": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-riscv64-musl/-/binding-linux-riscv64-musl-0.156.0.tgz",
+      "integrity": "sha512-wL55bI2kVKfwdxScbw60zVgzAqbQbmE5zpSPWPZoZ9RSG8egm6ITE/UWE5mDWlglxz1QElJCcUbpaJCtHD11BQ==",
+      "cpu": [
+        "riscv64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-s390x-gnu": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-s390x-gnu/-/binding-linux-s390x-gnu-0.156.0.tgz",
+      "integrity": "sha512-+D+JilhLqwrDLODYEl4qtovVwgxKALb23FkAWBiPvgmUWYgjCV83KKuwwxZJM8GCdKlNA1vt3iKtow8HUFjXtg==",
+      "cpu": [
+        "s390x"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-x64-gnu": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-x64-gnu/-/binding-linux-x64-gnu-0.156.0.tgz",
+      "integrity": "sha512-jRfwpN4xKrsEpC+SgrUPY5k0mINYZn7aLrt22I3uQFoumiSgHgsLYgS9f84ntbkvSydH4HiwGuDa2b1XCHaJzw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-linux-x64-musl": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-linux-x64-musl/-/binding-linux-x64-musl-0.156.0.tgz",
+      "integrity": "sha512-P/ajnypgLmxmuRRyCIZcp2o4lOwmCaXYH5+eqDTcCW+MCTI+csKSw/Zc6GB67jZoVa4ey3q1jXEt7S60adBEMQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-openharmony-arm64": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-openharmony-arm64/-/binding-openharmony-arm64-0.156.0.tgz",
+      "integrity": "sha512-WSN6rQZZc9KqgZ4lMfjVDvqKhVOCjey/YEZIPisGXmwBqwgWOzru207dyiH50LHcf1n9LO2oceGk/id6RL9v0g==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "openharmony"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-wasm32-wasi": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-wasm32-wasi/-/binding-wasm32-wasi-0.156.0.tgz",
+      "integrity": "sha512-FWs20Zd4XCqpVwiTgKhyXWplIliulfwJMCI+POY2z1YF9IFr91qDLa7Jfqu0f1i95GFOy0GUGx8s6C4EtfFM3g==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "@emnapi/core": "2.0.0-alpha.6",
+        "@emnapi/runtime": "2.0.0-alpha.6",
+        "@napi-rs/wasm-runtime": "~1.2.6"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=23.5.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-wasm32-wasi/node_modules/@emnapi/core": {
+      "version": "2.0.0-alpha.6",
+      "resolved": "https://registry.npmjs.org/@emnapi/core/-/core-2.0.0-alpha.6.tgz",
+      "integrity": "sha512-MNVvMV7WtEJMgqaWJMvCyupK7Oi8sZctUIgPRZTsiS3cVvefk8DXPflOU3MSBddtj/rrYHygpYgpHDgwXnI3+w==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "@emnapi/wasi-threads": "2.2.0",
+        "tslib": "^2.4.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-wasm32-wasi/node_modules/@emnapi/runtime": {
+      "version": "2.0.0-alpha.6",
+      "resolved": "https://registry.npmjs.org/@emnapi/runtime/-/runtime-2.0.0-alpha.6.tgz",
+      "integrity": "sha512-5ZR49ZsZ3cLvu5lkrVj6CMpHRgZjYz7XSlqK23GYYpyEqp749RVuIH0bEUKaGNghMh2pXRhIC3cnVrH28Y1j1Q==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "tslib": "^2.4.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-win32-arm64-msvc": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-win32-arm64-msvc/-/binding-win32-arm64-msvc-0.156.0.tgz",
+      "integrity": "sha512-l21Tz6tjraGBC3JefVeJZ9pojD0fCiB62PydAv+i9nrqJX7z/pDmyDNYLamDr/PRcQ4UQbFwkSnz7NKBB9UMLw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-win32-ia32-msvc": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-win32-ia32-msvc/-/binding-win32-ia32-msvc-0.156.0.tgz",
+      "integrity": "sha512-CUq0ZFl/RODqPiIgfNNSamkpTj5x8AjBTkR/y1DNVIQiTGnmWqjHcn3o08ZW3q/LgkI4g9G9g6UirmmQFvuOZw==",
+      "cpu": [
+        "ia32"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-parser/binding-win32-x64-msvc": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-parser/binding-win32-x64-msvc/-/binding-win32-x64-msvc-0.156.0.tgz",
+      "integrity": "sha512-dcpx5Y1x2v/cs7U/q3SZMvmxfyXjVvqC86jMuw2ZZUbHDd7W2cW7uSMQfg3GLVaE68Su3H9xd/Pc4v6QNyeSRg==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@oxc-project/types": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/@oxc-project/types/-/types-0.156.0.tgz",
+      "integrity": "sha512-1Duyg48TdJNdyhEB8Xn1L36bT9Pv6GUtlKjHxOys8xkaF/rQq3XJE+bAurSK/AgIz5mGFsb77cn9Pb20+WCScw==",
+      "dev": true,
+      "license": "MIT",
+      "funding": {
+        "url": "https://github.com/sponsors/oxc-project"
+      }
+    },
+    "node_modules/@parcel/watcher": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher/-/watcher-2.6.0.tgz",
+      "integrity": "sha512-7FNeNl8NCE7aINx7WXiKQrPYZWC/hvrTsmk6zmxbI7LTXE7hVek/n8AfVgpe2y82zl3w0HvCHN0bVKMBoJcC0w==",
+      "dev": true,
+      "hasInstallScript": true,
+      "license": "MIT",
+      "dependencies": {
+        "detect-libc": "^2.0.3",
+        "is-glob": "^4.0.3",
+        "node-addon-api": "^7.0.0",
+        "picomatch": "^4.0.4"
+      },
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      },
+      "optionalDependencies": {
+        "@parcel/watcher-android-arm64": "2.6.0",
+        "@parcel/watcher-darwin-arm64": "2.6.0",
+        "@parcel/watcher-darwin-x64": "2.6.0",
+        "@parcel/watcher-freebsd-x64": "2.6.0",
+        "@parcel/watcher-linux-arm-glibc": "2.6.0",
+        "@parcel/watcher-linux-arm-musl": "2.6.0",
+        "@parcel/watcher-linux-arm64-glibc": "2.6.0",
+        "@parcel/watcher-linux-arm64-musl": "2.6.0",
+        "@parcel/watcher-linux-x64-glibc": "2.6.0",
+        "@parcel/watcher-linux-x64-musl": "2.6.0",
+        "@parcel/watcher-win32-arm64": "2.6.0",
+        "@parcel/watcher-win32-x64": "2.6.0"
+      }
+    },
+    "node_modules/@parcel/watcher-android-arm64": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-android-arm64/-/watcher-android-arm64-2.6.0.tgz",
+      "integrity": "sha512-trgpLSCKRC/huFjXX/Smh+0sWe4+YtKfktIToiMl59ghz7z+qkH6kMvNnUbLyRs9N11t8l4svSCs1+5B3rOAhA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-darwin-arm64": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-darwin-arm64/-/watcher-darwin-arm64-2.6.0.tgz",
+      "integrity": "sha512-Y3QV0gl7Q1zbfueunkWIERICbEojQFCgpyG7YqOGNFLsckXyI1xu9mAIUpKY9QBYzBtSkN8dBPwd3yiAO9ovMw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-darwin-x64": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-darwin-x64/-/watcher-darwin-x64-2.6.0.tgz",
+      "integrity": "sha512-Ohv6OpzhUfKYD7Beb8kDvG0jbIxORCYY1JRdZnaBtnjjkJxgD7ZVL0nw2sCYd0yTMKTvz3nnTnOF3cDifK+kvw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-freebsd-x64": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-freebsd-x64/-/watcher-freebsd-x64-2.6.0.tgz",
+      "integrity": "sha512-5HmXvDgs8VK+74jF9y9/2FE3/OnlcKmc56tjmSrEuZjpSZOGL+fvAu+HKJBdPs9uwoP2hE6TlSUpXZ/C5jUFmQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "freebsd"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-linux-arm-glibc": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-linux-arm-glibc/-/watcher-linux-arm-glibc-2.6.0.tgz",
+      "integrity": "sha512-Ps/hui3A+vMbjdqlqAowK2ZL8+BO8dBjxeWXj6npTBs3jx4wWmbPpaLuqwrQrSqIVMCnpWo238bJ1U37GhQOYg==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-linux-arm-musl": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-linux-arm-musl/-/watcher-linux-arm-musl-2.6.0.tgz",
+      "integrity": "sha512-9c6AUHgHoG+IY88MRIHupztQiQnrbqHYQjkM2btA+Bf/wQnQMuiD0Wfk1EVv3TlNT3x41uU71rn6E4xh/+zvkw==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-linux-arm64-glibc": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-linux-arm64-glibc/-/watcher-linux-arm64-glibc-2.6.0.tgz",
+      "integrity": "sha512-yHRqS2owEXe6Hic9z6Mh1ECsCd+ODVOGvZDyciqRd21+v+o+DnXMOrw50DSpIG2sb8GPEaPPmfeCAWKPJdq46g==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-linux-arm64-musl": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-linux-arm64-musl/-/watcher-linux-arm64-musl-2.6.0.tgz",
+      "integrity": "sha512-WhB2e/V7rqdHHWZusBSPuy5Ei8S6lSz6FE5TKKQz5h3a0O+C+mhY7vxU9b/stqvMb8beLnPY82ZrFTLKs+SrKA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-linux-x64-glibc": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-linux-x64-glibc/-/watcher-linux-x64-glibc-2.6.0.tgz",
+      "integrity": "sha512-ulGE6x6Oz6iAwg75T8YQSoguBWasniIbX+QWpaYPcCnDOpdWX3k+4xbEYPZVLxOuoJI+svJJPD3sEj8G7lrQ3A==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-linux-x64-musl": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-linux-x64-musl/-/watcher-linux-x64-musl-2.6.0.tgz",
+      "integrity": "sha512-tkBYKt7YQrjIJWYDnto2YgO8MRkjlMTSNoRHzsXinBqbLdeOM3L32wPZJvIZxqaLMfSlS/4sUjH/6STVP/XDLw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-win32-arm64": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-win32-arm64/-/watcher-win32-arm64-2.6.0.tgz",
+      "integrity": "sha512-gIZAP23jaHjGWasY/TY6yL7NHFClf0Ga7FN+iINvk+KN94rhm94lYZhFsbYFNcA04/onvGD9kKmiJLJB2HbNwQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@parcel/watcher-win32-x64": {
+      "version": "2.6.0",
+      "resolved": "https://registry.npmjs.org/@parcel/watcher-win32-x64/-/watcher-win32-x64-2.6.0.tgz",
+      "integrity": "sha512-cA+/pXV2YkfxlIcXOQ5fSWqAzzPyD78/x5qbK/I0vUkrlYHA8TIz+MXjAbGouguKVSI4bOmkTSJ1/poVSsgt+A==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">= 10.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/@rolldown/binding-android-arm-eabi": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-android-arm-eabi/-/binding-android-arm-eabi-1.2.16.tgz",
+      "integrity": "sha512-ia3DwAs0OsMGS7+IConptSiyk9pEXkOx/AbJ2n/lAGxH3QkWQus1t8d7gnAT38FCU2sQu8lUbeR6AiZFv4JxaA==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-android-arm64": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-android-arm64/-/binding-android-arm64-1.2.16.tgz",
+      "integrity": "sha512-kx5wBiMB6E7TEvpl2B9gjLU004BkvEm2Dr941BFjx/SontPwSzNuQUIoVKxHHoSjpFIfHMmcguyLOtyn0hObRg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-darwin-arm64": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-darwin-arm64/-/binding-darwin-arm64-1.2.16.tgz",
+      "integrity": "sha512-qslZrXnKJU4cUpjoAmtAo/KQM9e2IRMlmpig6Zpwj+8KWxW8v+nkAf9216Bsek9lOC1jvg2yCjygCFo2f83msQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-darwin-x64": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-darwin-x64/-/binding-darwin-x64-1.2.16.tgz",
+      "integrity": "sha512-FdF+y48ND13eAyM2mQn+85kvAqNlvRWROy2rhgA463X/0Gv4vGtazZtfaF1mRBLscYvtOlh4QnLjOWiFzX69OQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-freebsd-x64": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-freebsd-x64/-/binding-freebsd-x64-1.2.16.tgz",
+      "integrity": "sha512-ddjqFM5e95AgLbUPtKIS7V1KTVlA0RUgCVr5mn+/IEhsdy3pr+Vuj/HZ7nlMN2FyxIwUktOH1LEPIQXO1v9y1Q==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "freebsd"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-linux-arm-gnueabihf": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-arm-gnueabihf/-/binding-linux-arm-gnueabihf-1.2.16.tgz",
+      "integrity": "sha512-tHdKWbFkFBI687iim3LIyIvyL7j66VvQYkDPss5Stn/qyE2tWkR1YD0dXmXPFKKqT/o5ZEJVsaRsWS2meQwGOA==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-linux-arm64-gnu": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-arm64-gnu/-/binding-linux-arm64-gnu-1.2.16.tgz",
+      "integrity": "sha512-FJiLGAblPBMlBEdbOqw6kW6QcXDWAf/oJu7gYs9ZJZwmg+K+/zjFLxPTIY9izJUzxzc24FHvmseyA0IvJSl17w==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-linux-arm64-musl": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-arm64-musl/-/binding-linux-arm64-musl-1.2.16.tgz",
+      "integrity": "sha512-hrJpblMsrQ58U9veWpbXzkhV5zStunds6HWLprqq1qauvgBr1E6P+24kLj6lSLI9vjRn/RYpjprhkHQPKGWpNg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-linux-ppc64-gnu": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-ppc64-gnu/-/binding-linux-ppc64-gnu-1.2.16.tgz",
+      "integrity": "sha512-qJd/dC6j6CwLG9/s/RP2nb1RZ0GIgj7Ioj7x/SYa3RzjVrlzrmH0fhIOpfvqQDeIsdP0loi+kHaMhJzY1PBIaA==",
+      "cpu": [
+        "ppc64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-linux-s390x-gnu": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-s390x-gnu/-/binding-linux-s390x-gnu-1.2.16.tgz",
+      "integrity": "sha512-Vx7Xg5uUJuNcujJjI70OICaH0EYj80BtOLZTSN7uOYg8QOLlyKnaG0IW7Fn/J0IpJsaKzmDKMhOQv1JBM9m9vg==",
+      "cpu": [
+        "s390x"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-linux-x64-gnu": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-x64-gnu/-/binding-linux-x64-gnu-1.2.16.tgz",
+      "integrity": "sha512-TNKhgE3uJTsTzatUSSYt0Kgo+Oa2uSlSjz4r1aEIea7HX6ULBym4fAlYUhG1i6pjNf2njfCUAfKwr6C3E9Xg1w==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-linux-x64-musl": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-x64-musl/-/binding-linux-x64-musl-1.2.16.tgz",
+      "integrity": "sha512-7chXdpjXZ8qG0+mIxECN3cT9kvhZ3/oZhMX6Pp876P7CDrIy8nJswva6Mq357JR7eYXfuskwZxMeV1SzoZdHrA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-openharmony-arm64": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-openharmony-arm64/-/binding-openharmony-arm64-1.2.16.tgz",
+      "integrity": "sha512-Kwjt+7uNTJK5/MDkGWGVO2KQPnj8yAV75dMpfwyHZrJSXWHrniOB0aUEWlVYf3H1hOqFLIStLdM5QXq6bnKmOQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "openharmony"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-wasm32-wasi": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-wasm32-wasi/-/binding-wasm32-wasi-1.2.19.tgz",
+      "integrity": "sha512-7EH+skOsl5qpWnK0vzamgJFhOv1cwxQpsxm8tI883K9fur5c27p8q87fzEO6BbBPabA2/+s/zR63/pLc137iOg==",
+      "cpu": [
+        "wasm32"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "peer": true,
+      "dependencies": {
+        "@emnapi/core": "2.0.0-beta.2",
+        "@emnapi/runtime": "2.0.0-beta.2",
+        "@napi-rs/wasm-runtime": "1.2.6"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=23.5.0"
+      }
+    },
+    "node_modules/@rolldown/binding-wasm32-wasi/node_modules/@napi-rs/wasm-runtime": {
+      "version": "1.2.6",
+      "resolved": "https://registry.npmjs.org/@napi-rs/wasm-runtime/-/wasm-runtime-1.2.6.tgz",
+      "integrity": "sha512-mRyDmEw9/fCDXCGfL1sbgIw/GUK0PVxRW4YwgPN61F3LQ+fSyoBFarJVzgGyhF6kRzEQZ0FejDqm4WLXSeqQmw==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "peer": true,
+      "dependencies": {
+        "@tybys/wasm-util": "^0.10.3"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=23.5.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/Brooooooklyn"
+      },
+      "peerDependencies": {
+        "@emnapi/core": "^1.7.1 || 2.0.0-beta.2",
+        "@emnapi/runtime": "^1.7.1 || 2.0.0-beta.2"
+      }
+    },
+    "node_modules/@rolldown/binding-win32-arm64-msvc": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-win32-arm64-msvc/-/binding-win32-arm64-msvc-1.2.16.tgz",
+      "integrity": "sha512-/LH6WfjDRXXJz/p5xl4TmU+jpcnwcxbKEQBW/GZE0JHfN0lGIyTtsUEGaQ/q/GikkGJ2yLKe6pwm7AnEWO8pdw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/binding-win32-x64-msvc": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-win32-x64-msvc/-/binding-win32-x64-msvc-1.2.16.tgz",
+      "integrity": "sha512-1lv1KvX0Z871zfk7vw+dnXMMnHNyDwMzWG8Kv3HxDXMOhzCX4SHc7HK319fInP0i+0p9D8brkfzL7pJOaGl+tw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/@rolldown/pluginutils": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/@rolldown/pluginutils/-/pluginutils-1.1.1.tgz",
+      "integrity": "sha512-glFIJDvLNDtJhT9qrMFWLPbvS+skxgt4L0K8Ei2YtnhPysAJnsI7nyxSJxKj4ADeKX0OLjC4ntRkwpLOoS3rwA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@schematics/angular": {
+      "version": "22.2.7",
+      "resolved": "https://registry.npmjs.org/@schematics/angular/-/angular-22.2.7.tgz",
+      "integrity": "sha512-cdwLAc0m6mWZ3HA0VHqulUKItviExnENQwDQ01f9lQS9bTAWBEkg7Pgua+3BijMUEE5sf/kamqCdwaKPUn1uXQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-devkit/core": "22.2.7",
+        "@angular-devkit/schematics": "22.2.7",
+        "jsonc-parser": "3.3.1",
+        "oxc-parser": "0.156.0",
+        "typescript": "6.0.3"
+      },
+      "engines": {
+        "node": "^22.22.3 || ^24.15.0 || >=26.0.0",
+        "npm": "^6.11.0 || ^7.5.6 || >=8.0.0",
+        "yarn": ">= 1.13.0"
+      }
+    },
+    "node_modules/@standard-schema/spec": {
+      "version": "1.1.0",
+      "resolved": "https://registry.npmjs.org/@standard-schema/spec/-/spec-1.1.0.tgz",
+      "integrity": "sha512-l2aFy5jALhniG5HgqrD6jXLi/rUWrKvqN/qJx6yoJsgKhblVd+iqqU4RCXavm/jPityDo5TCvKMnpjKnOriy0w==",
+      "license": "MIT"
+    },
+    "node_modules/@tybys/wasm-util": {
+      "version": "0.10.5",
+      "resolved": "https://registry.npmjs.org/@tybys/wasm-util/-/wasm-util-0.10.5.tgz",
+      "integrity": "sha512-dOGOPxlaNV+G046mZzN+9C0dAcQZeSKcXiVaM0TYy/LM4ttTmgSBDxYfovcYI8Em3+eAbiAYpvWLOv8+ZVRJKA==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "tslib": "^2.4.0"
+      }
+    },
+    "node_modules/@types/chai": {
+      "version": "5.2.3",
+      "resolved": "https://registry.npmjs.org/@types/chai/-/chai-5.2.3.tgz",
+      "integrity": "sha512-Mw558oeA9fFbv65/y4mHtXDs9bPnFMZAL/jxdPFUpOHHIXX91mcgEHbS5Lahr+pwZFR8A7GQleRWeI6cGFC2UA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@types/deep-eql": "*",
+        "assertion-error": "^2.0.1"
+      }
+    },
+    "node_modules/@types/deep-eql": {
+      "version": "4.0.2",
+      "resolved": "https://registry.npmjs.org/@types/deep-eql/-/deep-eql-4.0.2.tgz",
+      "integrity": "sha512-c9h9dVVMigMPc4bwTvC5dxqtqJZwQPePsWjPlpSOnojbor6pGqdk541lfA7AqFQr5pB1BRdq0juY9db81BwyFw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@types/esrecurse": {
+      "version": "4.3.1",
+      "resolved": "https://registry.npmjs.org/@types/esrecurse/-/esrecurse-4.3.1.tgz",
+      "integrity": "sha512-xJBAbDifo5hpffDBuHl0Y8ywswbiAp/Wi7Y/GtAgSlZyIABppyurxVueOPE8LUQOxdlgi6Zqce7uoEpqNTeiUw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@types/estree": {
+      "version": "1.0.10",
+      "resolved": "https://registry.npmjs.org/@types/estree/-/estree-1.0.10.tgz",
+      "integrity": "sha512-lTyOMnOcmRBzdCv6/4zUZCrEhV0xrqQiUZBZtVcbmLHBXKLnN8q89v/wKRF/Q0HbwVsqbIG3o5HDoFl9sduM+g==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@types/gensync": {
+      "version": "1.0.5",
+      "resolved": "https://registry.npmjs.org/@types/gensync/-/gensync-1.0.5.tgz",
+      "integrity": "sha512-MbsRCT7mTikHwKZ0X+LVUTLRrZZRLipTuXEO9qOYO+zmjMVk81axyClMROf6uoPD9MRVu46bx8zoR0Ad9q3NAg==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@types/jsesc": {
+      "version": "2.5.1",
+      "resolved": "https://registry.npmjs.org/@types/jsesc/-/jsesc-2.5.1.tgz",
+      "integrity": "sha512-9VN+6yxLOPLOav+7PwjZbxiID2bVaeq0ED4qSQmdQTdjnXJSaCVKTR58t15oqH1H5t8Ng2ZX1SabJVoN9Q34bw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@types/json-schema": {
+      "version": "7.0.15",
+      "resolved": "https://registry.npmjs.org/@types/json-schema/-/json-schema-7.0.15.tgz",
+      "integrity": "sha512-5+fP8P8MFNC+AyZCDxrB2pkZFPGzqQWUzpSeuuVLvm8VMcorNYavBqoFcxK8bQz4Qsbn4oUEEem4wDLfcysGHA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/@typescript-eslint/eslint-plugin": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/eslint-plugin/-/eslint-plugin-8.72.1.tgz",
+      "integrity": "sha512-5CokTWXpmbylfFabsbvHC0CAw3XLaGnoa+nFJX5FR592h/LoZsENUE6p/rg5xvkKrFEXz6pYmgI29AgXc2N3BQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@eslint-community/regexpp": "^4.12.2",
+        "@typescript-eslint/scope-manager": "8.72.1",
+        "@typescript-eslint/type-utils": "8.72.1",
+        "@typescript-eslint/utils": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1",
+        "ignore": "^7.0.5",
+        "natural-compare": "^1.4.0",
+        "ts-api-utils": "^2.5.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "@typescript-eslint/parser": "^8.72.1",
+        "eslint": "^8.57.0 || ^9.0.0 || ^10.0.0",
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/@typescript-eslint/project-service": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/project-service/-/project-service-8.72.1.tgz",
+      "integrity": "sha512-fAuVMkwdO/huI8nyo/WKnNKf6Gag93S56Rh3Ts5mGcavwSdaN8tRg1gCeIGX8PF+nzp1BjGfO4gHhGzW1J6jTg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/tsconfig-utils": "^8.72.1",
+        "@typescript-eslint/types": "^8.72.1",
+        "debug": "^4.4.3"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/@typescript-eslint/scope-manager": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/scope-manager/-/scope-manager-8.72.1.tgz",
+      "integrity": "sha512-lC/t6eMCZZQAAKZEYGL6RDVSuFehpdmMT6h+nJIjIa6oylN/PwDgDVtEIbB7O9xFfZYtZAYLoLlDNWKJhtF+uQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/@typescript-eslint/tsconfig-utils": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/tsconfig-utils/-/tsconfig-utils-8.72.1.tgz",
+      "integrity": "sha512-e4D5R5vpeAEPBxT2BAzsFQL3sbwyeeeo5+aczgNSRK1V734jE7pTqaGFU+fXapWEQwnZbpFaTn32+Z8DwS6OTg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/@typescript-eslint/types": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/types/-/types-8.72.1.tgz",
+      "integrity": "sha512-LmE5IhQet1BWOWEXqBrVtBPsMAOQ6Nzk35d+WLh3mk4EUF33sqlfxjio1MdYeSvKSG5skactKKuixBIKXhL4Rw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/@typescript-eslint/typescript-estree": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/typescript-estree/-/typescript-estree-8.72.1.tgz",
+      "integrity": "sha512-DAlUoUV93hIvrtIQLwCbmZQYVZwOMhiHJrOVUUIWicFZaIYjTRqlY3I/NZevfkLmSqkNHRu2qYDcq9lrn16oOQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/project-service": "8.72.1",
+        "@typescript-eslint/tsconfig-utils": "8.72.1",
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1",
+        "debug": "^4.4.3",
+        "minimatch": "^10.2.2",
+        "semver": "^7.7.3",
+        "tinyglobby": "^0.2.15",
+        "ts-api-utils": "^2.5.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/@typescript-eslint/utils": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/utils/-/utils-8.72.1.tgz",
+      "integrity": "sha512-5v5liypurJBFHCBNqh/RjsymAD+VWcE0djuGY/BUqp5fC3Qn+luWDEksjuTtWjPn6i5zQlUtkZCRG/CYG0yCkA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@eslint-community/eslint-utils": "^4.9.1",
+        "@typescript-eslint/scope-manager": "8.72.1",
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/typescript-estree": "8.72.1"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "eslint": "^8.57.0 || ^9.0.0 || ^10.0.0",
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/@typescript-eslint/visitor-keys": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/visitor-keys/-/visitor-keys-8.72.1.tgz",
+      "integrity": "sha512-SB8xqipSzZHUePCCLNeYxqnxq83X61/qzNhjQGbTfjxGZIeOEP7tBgWYX05Tcd6CgE02WdTJnh5b8kMZJ/+bnQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "eslint-visitor-keys": "^5.0.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/eslint-visitor-keys": {
+      "version": "5.0.1",
+      "resolved": "https://registry.npmjs.org/eslint-visitor-keys/-/eslint-visitor-keys-5.0.1.tgz",
+      "integrity": "sha512-tD40eHxA35h0PEIZNeIjkHoDR4YjjJp34biM0mDvplBe//mB+IHCqHDGV7pxF+7MklTvighcCPPZC7ynWyjdTA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/eslint-plugin/node_modules/minimatch": {
+      "version": "10.2.6",
+      "resolved": "https://registry.npmjs.org/minimatch/-/minimatch-10.2.6.tgz",
+      "integrity": "sha512-vpLQEs+VLCr1nU0BXS07maYoFwlDAH0gngQuuttxIwutDFEMHq2blX+8vpgxDdK3J1PwjCJiep77OitTZ4Ll1A==",
+      "dev": true,
+      "license": "BlueOak-1.0.0",
+      "dependencies": {
+        "brace-expansion": "^5.0.8"
+      },
+      "engines": {
+        "node": "18 || 20 || >=22"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/isaacs"
+      }
+    },
+    "node_modules/@typescript-eslint/parser": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/parser/-/parser-8.72.1.tgz",
+      "integrity": "sha512-ZGwZP4OCfyA0AQTpEAMWz+rtX01DRhQWW5hB0ucKDEIX5U7jdmPSaMx94rQfaPAQzIYz2BimOgKOJtjfpRFQ9g==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/scope-manager": "8.72.1",
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/typescript-estree": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1",
+        "debug": "^4.4.3"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "eslint": "^8.57.0 || ^9.0.0 || ^10.0.0",
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/parser/node_modules/@typescript-eslint/project-service": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/project-service/-/project-service-8.72.1.tgz",
+      "integrity": "sha512-fAuVMkwdO/huI8nyo/WKnNKf6Gag93S56Rh3Ts5mGcavwSdaN8tRg1gCeIGX8PF+nzp1BjGfO4gHhGzW1J6jTg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/tsconfig-utils": "^8.72.1",
+        "@typescript-eslint/types": "^8.72.1",
+        "debug": "^4.4.3"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/parser/node_modules/@typescript-eslint/scope-manager": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/scope-manager/-/scope-manager-8.72.1.tgz",
+      "integrity": "sha512-lC/t6eMCZZQAAKZEYGL6RDVSuFehpdmMT6h+nJIjIa6oylN/PwDgDVtEIbB7O9xFfZYtZAYLoLlDNWKJhtF+uQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/parser/node_modules/@typescript-eslint/tsconfig-utils": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/tsconfig-utils/-/tsconfig-utils-8.72.1.tgz",
+      "integrity": "sha512-e4D5R5vpeAEPBxT2BAzsFQL3sbwyeeeo5+aczgNSRK1V734jE7pTqaGFU+fXapWEQwnZbpFaTn32+Z8DwS6OTg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/parser/node_modules/@typescript-eslint/types": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/types/-/types-8.72.1.tgz",
+      "integrity": "sha512-LmE5IhQet1BWOWEXqBrVtBPsMAOQ6Nzk35d+WLh3mk4EUF33sqlfxjio1MdYeSvKSG5skactKKuixBIKXhL4Rw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/parser/node_modules/@typescript-eslint/typescript-estree": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/typescript-estree/-/typescript-estree-8.72.1.tgz",
+      "integrity": "sha512-DAlUoUV93hIvrtIQLwCbmZQYVZwOMhiHJrOVUUIWicFZaIYjTRqlY3I/NZevfkLmSqkNHRu2qYDcq9lrn16oOQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/project-service": "8.72.1",
+        "@typescript-eslint/tsconfig-utils": "8.72.1",
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1",
+        "debug": "^4.4.3",
+        "minimatch": "^10.2.2",
+        "semver": "^7.7.3",
+        "tinyglobby": "^0.2.15",
+        "ts-api-utils": "^2.5.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/parser/node_modules/@typescript-eslint/visitor-keys": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/visitor-keys/-/visitor-keys-8.72.1.tgz",
+      "integrity": "sha512-SB8xqipSzZHUePCCLNeYxqnxq83X61/qzNhjQGbTfjxGZIeOEP7tBgWYX05Tcd6CgE02WdTJnh5b8kMZJ/+bnQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "eslint-visitor-keys": "^5.0.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/parser/node_modules/eslint-visitor-keys": {
+      "version": "5.0.1",
+      "resolved": "https://registry.npmjs.org/eslint-visitor-keys/-/eslint-visitor-keys-5.0.1.tgz",
+      "integrity": "sha512-tD40eHxA35h0PEIZNeIjkHoDR4YjjJp34biM0mDvplBe//mB+IHCqHDGV7pxF+7MklTvighcCPPZC7ynWyjdTA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/parser/node_modules/minimatch": {
+      "version": "10.2.6",
+      "resolved": "https://registry.npmjs.org/minimatch/-/minimatch-10.2.6.tgz",
+      "integrity": "sha512-vpLQEs+VLCr1nU0BXS07maYoFwlDAH0gngQuuttxIwutDFEMHq2blX+8vpgxDdK3J1PwjCJiep77OitTZ4Ll1A==",
+      "dev": true,
+      "license": "BlueOak-1.0.0",
+      "dependencies": {
+        "brace-expansion": "^5.0.8"
+      },
+      "engines": {
+        "node": "18 || 20 || >=22"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/isaacs"
+      }
+    },
+    "node_modules/@typescript-eslint/project-service": {
+      "version": "8.73.0",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/project-service/-/project-service-8.73.0.tgz",
+      "integrity": "sha512-/pEf8Rc4Mjk+qJnY0uO1+Gadeal8uv50xpuic+srG2vIVatA0XxvWMUeMtFvs6OCHqftiQ7/+qH4aehG5stzIA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/tsconfig-utils": "^8.73.0",
+        "@typescript-eslint/types": "^8.73.0",
+        "debug": "^4.4.3"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/scope-manager": {
+      "version": "8.73.0",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/scope-manager/-/scope-manager-8.73.0.tgz",
+      "integrity": "sha512-/TjD738Iq2rzj5z0ixVOi+TsvgjAzZPLPaH1yWdDBytR/HTR5gMpyYWZeCe5WTQZLwk3ho8AV7U3muoQCRtXBQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.73.0",
+        "@typescript-eslint/visitor-keys": "8.73.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/tsconfig-utils": {
+      "version": "8.73.0",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/tsconfig-utils/-/tsconfig-utils-8.73.0.tgz",
+      "integrity": "sha512-lmtCFOfYaJfpqZywGuXi4FpNtE+NQ+YLe3T0K9rtEDcW8ZuGWvfI++pj8r05sYMI8vWT2CYK4rWyedmD6Rp4og==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/type-utils/-/type-utils-8.72.1.tgz",
+      "integrity": "sha512-iY2wlmyrXJmx4yxUGP3aYCFF3cA/6ShddOKmLU2dx7LnEykbAM8WThlxZEfd1NddqceF6eJmZUayxx9oKIYNlg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/typescript-estree": "8.72.1",
+        "@typescript-eslint/utils": "8.72.1",
+        "debug": "^4.4.3",
+        "ts-api-utils": "^2.5.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "eslint": "^8.57.0 || ^9.0.0 || ^10.0.0",
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/@typescript-eslint/project-service": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/project-service/-/project-service-8.72.1.tgz",
+      "integrity": "sha512-fAuVMkwdO/huI8nyo/WKnNKf6Gag93S56Rh3Ts5mGcavwSdaN8tRg1gCeIGX8PF+nzp1BjGfO4gHhGzW1J6jTg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/tsconfig-utils": "^8.72.1",
+        "@typescript-eslint/types": "^8.72.1",
+        "debug": "^4.4.3"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/@typescript-eslint/scope-manager": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/scope-manager/-/scope-manager-8.72.1.tgz",
+      "integrity": "sha512-lC/t6eMCZZQAAKZEYGL6RDVSuFehpdmMT6h+nJIjIa6oylN/PwDgDVtEIbB7O9xFfZYtZAYLoLlDNWKJhtF+uQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/@typescript-eslint/tsconfig-utils": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/tsconfig-utils/-/tsconfig-utils-8.72.1.tgz",
+      "integrity": "sha512-e4D5R5vpeAEPBxT2BAzsFQL3sbwyeeeo5+aczgNSRK1V734jE7pTqaGFU+fXapWEQwnZbpFaTn32+Z8DwS6OTg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/@typescript-eslint/types": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/types/-/types-8.72.1.tgz",
+      "integrity": "sha512-LmE5IhQet1BWOWEXqBrVtBPsMAOQ6Nzk35d+WLh3mk4EUF33sqlfxjio1MdYeSvKSG5skactKKuixBIKXhL4Rw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/@typescript-eslint/typescript-estree": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/typescript-estree/-/typescript-estree-8.72.1.tgz",
+      "integrity": "sha512-DAlUoUV93hIvrtIQLwCbmZQYVZwOMhiHJrOVUUIWicFZaIYjTRqlY3I/NZevfkLmSqkNHRu2qYDcq9lrn16oOQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/project-service": "8.72.1",
+        "@typescript-eslint/tsconfig-utils": "8.72.1",
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1",
+        "debug": "^4.4.3",
+        "minimatch": "^10.2.2",
+        "semver": "^7.7.3",
+        "tinyglobby": "^0.2.15",
+        "ts-api-utils": "^2.5.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/@typescript-eslint/utils": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/utils/-/utils-8.72.1.tgz",
+      "integrity": "sha512-5v5liypurJBFHCBNqh/RjsymAD+VWcE0djuGY/BUqp5fC3Qn+luWDEksjuTtWjPn6i5zQlUtkZCRG/CYG0yCkA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@eslint-community/eslint-utils": "^4.9.1",
+        "@typescript-eslint/scope-manager": "8.72.1",
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/typescript-estree": "8.72.1"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "eslint": "^8.57.0 || ^9.0.0 || ^10.0.0",
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/@typescript-eslint/visitor-keys": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/visitor-keys/-/visitor-keys-8.72.1.tgz",
+      "integrity": "sha512-SB8xqipSzZHUePCCLNeYxqnxq83X61/qzNhjQGbTfjxGZIeOEP7tBgWYX05Tcd6CgE02WdTJnh5b8kMZJ/+bnQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "eslint-visitor-keys": "^5.0.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/eslint-visitor-keys": {
+      "version": "5.0.1",
+      "resolved": "https://registry.npmjs.org/eslint-visitor-keys/-/eslint-visitor-keys-5.0.1.tgz",
+      "integrity": "sha512-tD40eHxA35h0PEIZNeIjkHoDR4YjjJp34biM0mDvplBe//mB+IHCqHDGV7pxF+7MklTvighcCPPZC7ynWyjdTA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/type-utils/node_modules/minimatch": {
+      "version": "10.2.6",
+      "resolved": "https://registry.npmjs.org/minimatch/-/minimatch-10.2.6.tgz",
+      "integrity": "sha512-vpLQEs+VLCr1nU0BXS07maYoFwlDAH0gngQuuttxIwutDFEMHq2blX+8vpgxDdK3J1PwjCJiep77OitTZ4Ll1A==",
+      "dev": true,
+      "license": "BlueOak-1.0.0",
+      "dependencies": {
+        "brace-expansion": "^5.0.8"
+      },
+      "engines": {
+        "node": "18 || 20 || >=22"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/isaacs"
+      }
+    },
+    "node_modules/@typescript-eslint/types": {
+      "version": "8.73.0",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/types/-/types-8.73.0.tgz",
+      "integrity": "sha512-O/1ytYzflF16QDKXx4/qOXg1IuZp+n7hr9t+S0nv7N/2Tl8rJiNCshztV1gcSUvHbPtoX3+zmNbtSAyVbzxVfw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/typescript-estree": {
+      "version": "8.73.0",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/typescript-estree/-/typescript-estree-8.73.0.tgz",
+      "integrity": "sha512-InjlBkSdWceIwIBWSwS3ENUp+i0O02PGX3Zv2wnihWJC1WDVGvG7mTHuf8b57uAaITj94d6tRPDH+sUEtXdRQQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/project-service": "8.73.0",
+        "@typescript-eslint/tsconfig-utils": "8.73.0",
+        "@typescript-eslint/types": "8.73.0",
+        "@typescript-eslint/visitor-keys": "8.73.0",
+        "debug": "^4.4.3",
+        "minimatch": "^11.0.1",
+        "semver": "^7.7.3",
+        "tinyglobby": "^0.2.15",
+        "ts-api-utils": "^2.5.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "@typescript/native": "npm:typescript@>=7.1.0-dev.20261009.1 || >=7.1.0-beta <7.1.0-dev",
+        "typescript": ">=4.8.4 <6.1.0"
+      },
+      "peerDependenciesMeta": {
+        "@typescript/native": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@typescript-eslint/utils": {
+      "version": "8.73.0",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/utils/-/utils-8.73.0.tgz",
+      "integrity": "sha512-j2SVJJvVkXdUL0WcEzo4vEH1mO1vIi8KlVukcYA2MgMZvYN2LlZR4PmsW+GTSxSW24j6Q/EP7+MOifLtg5hmsA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@eslint-community/eslint-utils": "^4.9.1",
+        "@typescript-eslint/scope-manager": "8.73.0",
+        "@typescript-eslint/types": "8.73.0",
+        "@typescript-eslint/typescript-estree": "8.73.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "eslint": "^8.57.0 || ^9.0.0 || ^10.0.0",
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/@typescript-eslint/visitor-keys": {
+      "version": "8.73.0",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/visitor-keys/-/visitor-keys-8.73.0.tgz",
+      "integrity": "sha512-k4lsFVpRZICbltkIEEH4hZRkwXkqDF1GHBpClKQOHQY+RkoZAAuyc1ci3I6p+CB6v3U4jaHIUshc4RzzQXZWLg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.73.0",
+        "eslint-visitor-keys": "^5.0.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/@typescript-eslint/visitor-keys/node_modules/eslint-visitor-keys": {
+      "version": "5.0.1",
+      "resolved": "https://registry.npmjs.org/eslint-visitor-keys/-/eslint-visitor-keys-5.0.1.tgz",
+      "integrity": "sha512-tD40eHxA35h0PEIZNeIjkHoDR4YjjJp34biM0mDvplBe//mB+IHCqHDGV7pxF+7MklTvighcCPPZC7ynWyjdTA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/@vitejs/plugin-basic-ssl": {
+      "version": "2.3.0",
+      "resolved": "https://registry.npmjs.org/@vitejs/plugin-basic-ssl/-/plugin-basic-ssl-2.3.0.tgz",
+      "integrity": "sha512-bdyo8rB3NnQbikdMpHaML9Z1OZPBu6fFOBo+OtxsBlvMJtysWskmBcnbIDhUqgC8tcxNv/a+BcV5U+2nQMm1OQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.0.0 || ^20.0.0 || >=22.0.0"
+      },
+      "peerDependencies": {
+        "vite": "^6.0.0 || ^7.0.0 || ^8.0.0"
+      }
+    },
+    "node_modules/@vitest/mocker": {
+      "version": "5.1.0",
+      "resolved": "https://registry.npmjs.org/@vitest/mocker/-/mocker-5.1.0.tgz",
+      "integrity": "sha512-5umB9/jlWcqVS6fsrFmv5Gdnpu6wAUio/lEOwAmvB7v+lFo/IW2B9FhAD0p19GCULTgMzLCdUmuCDCnAzWgppQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@jridgewell/trace-mapping": "0.3.31",
+        "@vitest/spy": "5.1.0",
+        "estree-walker": "^3.0.3",
+        "magic-string": "^1.4.3"
+      },
+      "funding": {
+        "url": "https://opencollective.com/vitest"
+      },
+      "peerDependencies": {
+        "msw": "^2.4.9 || ^3.0.0",
+        "vite": "^6.0.0 || ^7.0.0 || ^8.0.0"
+      },
+      "peerDependenciesMeta": {
+        "msw": {
+          "optional": true
+        },
+        "vite": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/@vitest/mocker/node_modules/magic-string": {
+      "version": "1.4.5",
+      "resolved": "https://registry.npmjs.org/magic-string/-/magic-string-1.4.5.tgz",
+      "integrity": "sha512-oLLC2+YvQUfAa+vxoufE/yc1icb87M9iXIRqAoR/2EhE/8cb3SF/+Gi0c2By1B+5Vz2e2vQtUvHiu1+63Znh+w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@jridgewell/sourcemap-codec": "^1.6.0"
+      }
+    },
+    "node_modules/@vitest/spy": {
+      "version": "5.1.0",
+      "resolved": "https://registry.npmjs.org/@vitest/spy/-/spy-5.1.0.tgz",
+      "integrity": "sha512-2DPO5OMHWKrBngC+fCmTQqemNF0gidRhp3lxbBmRhW+M1XJrfgPpqNqWVevXtn2f2ufD5ZaR1B6B641aAlcX5A==",
+      "dev": true,
+      "license": "MIT",
+      "funding": {
+        "url": "https://opencollective.com/vitest"
+      }
+    },
+    "node_modules/acorn": {
+      "version": "8.19.0",
+      "resolved": "https://registry.npmjs.org/acorn/-/acorn-8.19.0.tgz",
+      "integrity": "sha512-oJlA3XiRm7Cyk6qFD2Jn8ak9B7jSy0qy00ADO3+8dpT0LSjFihQYv4C02LFCSYJV3Q37xYwwRy5m+IpIiUzqWw==",
+      "dev": true,
+      "license": "MIT",
+      "bin": {
+        "acorn": "bin/acorn"
+      },
+      "engines": {
+        "node": ">=0.4.0"
+      }
+    },
+    "node_modules/acorn-jsx": {
+      "version": "5.3.2",
+      "resolved": "https://registry.npmjs.org/acorn-jsx/-/acorn-jsx-5.3.2.tgz",
+      "integrity": "sha512-rq9s+JNhf0IChjtDXxllJ7g41oZk5SlXtp0LHwyA5cejwn7vKmKp4pPri6YEePv2PU65sAsegbXtIinmDFDXgQ==",
+      "dev": true,
+      "license": "MIT",
+      "peerDependencies": {
+        "acorn": "^6.0.0 || ^7.0.0 || ^8.0.0"
+      }
+    },
+    "node_modules/agent-base": {
+      "version": "9.0.0",
+      "resolved": "https://registry.npmjs.org/agent-base/-/agent-base-9.0.0.tgz",
+      "integrity": "sha512-TQf59BsZnytt8GdJKLPfUZ54g/iaUL2OWDSFCCvMOhsHduDQxO8xC4PNeyIkVcA5KwL2phPSv0douC0fgWzmnA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">= 20"
+      }
+    },
+    "node_modules/ajv": {
+      "version": "8.20.0",
+      "resolved": "https://registry.npmjs.org/ajv/-/ajv-8.20.0.tgz",
+      "integrity": "sha512-Thbli+OlOj+iMPYFBVBfJ3OmCAnaSyNn4M1vz9T6Gka5Jt9ba/HIR56joy65tY6kx/FCF5VXNB819Y7/GUrBGA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "fast-deep-equal": "^3.1.3",
+        "fast-uri": "^3.0.1",
+        "json-schema-traverse": "^1.0.0",
+        "require-from-string": "^2.0.2"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/epoberezkin"
+      }
+    },
+    "node_modules/ajv-formats": {
+      "version": "3.0.1",
+      "resolved": "https://registry.npmjs.org/ajv-formats/-/ajv-formats-3.0.1.tgz",
+      "integrity": "sha512-8iUql50EUR+uUcdRQ3HDqa6EVyo3docL8g5WJ3FNcWmu62IbkGUue/pEyLBW8VGKKucTPgqeks4fIU1DA4yowQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ajv": "^8.0.0"
+      },
+      "peerDependencies": {
+        "ajv": "^8.0.0"
+      },
+      "peerDependenciesMeta": {
+        "ajv": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/angular-eslint": {
+      "version": "22.7.0",
+      "resolved": "https://registry.npmjs.org/angular-eslint/-/angular-eslint-22.7.0.tgz",
+      "integrity": "sha512-QuD/AAShn63QfVLF1nSFl/EgHpGgvB3S5/uD0BFflCI2H1Gayef5nKkLIBrnL6YngwdcemER+7H7tLDyPzUJEw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@angular-devkit/core": ">= 22.0.0 < 23.0.0",
+        "@angular-devkit/schematics": ">= 22.0.0 < 23.0.0",
+        "@angular-eslint/builder": "22.7.0",
+        "@angular-eslint/eslint-plugin": "22.7.0",
+        "@angular-eslint/eslint-plugin-template": "22.7.0",
+        "@angular-eslint/schematics": "22.7.0",
+        "@angular-eslint/template-parser": "22.7.0",
+        "@typescript-eslint/types": "^8.0.0",
+        "@typescript-eslint/utils": "^8.0.0"
+      },
+      "peerDependencies": {
+        "eslint": "^9.0.0 || ^10.0.0",
+        "typescript": "*",
+        "typescript-eslint": "^8.0.0"
+      }
+    },
+    "node_modules/ansi-escapes": {
+      "version": "7.3.0",
+      "resolved": "https://registry.npmjs.org/ansi-escapes/-/ansi-escapes-7.3.0.tgz",
+      "integrity": "sha512-BvU8nYgGQBxcmMuEeUEmNTvrMVjJNSH7RgW24vXexN4Ven6qCvy4TntnvlnwnMLTVlcRQQdbRY8NKnaIoeWDNg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "environment": "^1.0.0"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/ansi-regex": {
+      "version": "6.6.0",
+      "resolved": "https://registry.npmjs.org/ansi-regex/-/ansi-regex-6.6.0.tgz",
+      "integrity": "sha512-XZ5apbzreCbXSKwPjJstu8R0zOi247w3XYwWxtwBXgpZrCyc1Ka7p9/xY0A9/diMewmHbEKz+FIraWaEWjlN5g==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=12"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/ansi-regex?sponsor=1"
+      }
+    },
+    "node_modules/ansi-styles": {
+      "version": "7.0.0",
+      "resolved": "https://registry.npmjs.org/ansi-styles/-/ansi-styles-7.0.0.tgz",
+      "integrity": "sha512-kKvt3m4uwzqL0wlkPd09CmljPJGOZZ4D0fP65sqFSvPkMRKhNi+74MgIJ5QxE6SxqB4t4KyUFGg8+n5zjo6hew==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=22"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/ansi-styles?sponsor=1"
+      }
+    },
+    "node_modules/aria-query": {
+      "version": "5.3.2",
+      "resolved": "https://registry.npmjs.org/aria-query/-/aria-query-5.3.2.tgz",
+      "integrity": "sha512-COROpnaoap1E2F000S62r6A60uHZnmlvomhfyT2DlTcrY1OrBKn2UhH7qn5wTC9zMvD0AY7csdPSNwKP+7WiQw==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": ">= 0.4"
+      }
+    },
+    "node_modules/assertion-error": {
+      "version": "2.0.1",
+      "resolved": "https://registry.npmjs.org/assertion-error/-/assertion-error-2.0.1.tgz",
+      "integrity": "sha512-Izi8RQcffqCeNVgFigKli1ssklIbpHnCYc6AknXGYoB6grJqyeby7jv12JUQgmTAnIDnbck1uxksT4dzN3PWBA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=12"
+      }
+    },
+    "node_modules/axobject-query": {
+      "version": "4.1.0",
+      "resolved": "https://registry.npmjs.org/axobject-query/-/axobject-query-4.1.0.tgz",
+      "integrity": "sha512-qIj0G9wZbMGNLjLmg1PT6v2mE9AH2zlnADJD/2tC6E00hgmhUOfEB6greHPAfLRSufHqROIUTkw6E+M3lH0PTQ==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": ">= 0.4"
+      }
+    },
+    "node_modules/balanced-match": {
+      "version": "4.0.4",
+      "resolved": "https://registry.npmjs.org/balanced-match/-/balanced-match-4.0.4.tgz",
+      "integrity": "sha512-BLrgEcRTwX2o6gGxGOCNyMvGSp35YofuYzw9h1IMTRmKqttAZZVU67bdb9Pr2vUHA8+j3i2tJfjO6C6+4myGTA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "18 || 20 || >=22"
+      }
+    },
+    "node_modules/baseline-browser-mapping": {
+      "version": "2.11.38",
+      "resolved": "https://registry.npmjs.org/baseline-browser-mapping/-/baseline-browser-mapping-2.11.38.tgz",
+      "integrity": "sha512-rMgy5YW7x28SMfXHLlVZDBqlWzYZ0x2rVR/6FWrNBF0chjigARK1H6nM0hKA1Um3kPOlkQFVtjJs00d2N1ezuw==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "bin": {
+        "baseline-browser-mapping": "dist/cli.cjs"
+      },
+      "engines": {
+        "node": ">=6.0.0"
+      }
+    },
+    "node_modules/bcp-47": {
+      "version": "2.1.2",
+      "resolved": "https://registry.npmjs.org/bcp-47/-/bcp-47-2.1.2.tgz",
+      "integrity": "sha512-wsv86UuNFuPnVieKLyECTT+CP1WSAHeoIg5P3xu2kA9Z+7fVPoKt7dxzSeEhtJel0AI+NW3fIW3KtTKQKUCngg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "is-alphabetical": "^2.0.0",
+        "is-alphanumerical": "^2.0.0",
+        "is-decimal": "^2.0.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/wooorm"
+      }
+    },
+    "node_modules/bcp-47-match": {
+      "version": "2.0.3",
+      "resolved": "https://registry.npmjs.org/bcp-47-match/-/bcp-47-match-2.0.3.tgz",
+      "integrity": "sha512-JtTezzbAibu8G0R9op9zb3vcWZd9JF6M0xOYGPn0fNCd7wOpRB1mU2mH9T8gaBGbAAyIIVgB2G7xG0GP98zMAQ==",
+      "dev": true,
+      "license": "MIT",
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/wooorm"
+      }
+    },
+    "node_modules/beasties": {
+      "version": "0.5.4",
+      "resolved": "https://registry.npmjs.org/beasties/-/beasties-0.5.4.tgz",
+      "integrity": "sha512-8/lOOjT+PElYCnaUbmhgd3Uad5R1VTQ4Wg0k4rK8bX04m5WEqHNmnlLy3Q/lJ7dk25XA+72gayzc/skTfKKpcA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "dependencies": {
+        "css-select": "^7.0.0",
+        "css-what": "^8.0.0",
+        "dom-serializer": "^3.0.0",
+        "domhandler": "^6.0.0",
+        "htmlparser2": "^12.0.0",
+        "picocolors": "^1.1.1",
+        "postcss": "^8.4.49",
+        "postcss-media-query-parser": "^0.2.3",
+        "postcss-safe-parser": "^7.0.1"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      }
+    },
+    "node_modules/boolbase": {
+      "version": "2.0.0",
+      "resolved": "https://registry.npmjs.org/boolbase/-/boolbase-2.0.0.tgz",
+      "integrity": "sha512-DkVaaQHymRhpYEYo9x1oo7Q7B0Y6KJUsjm3c9eTyFDby4MHLBTwZ6ZDWBel5zrYxj1WsZgC5oLpiz+93MluXeA==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/fb55"
+      }
+    },
+    "node_modules/brace-expansion": {
+      "version": "5.0.13",
+      "resolved": "https://registry.npmjs.org/brace-expansion/-/brace-expansion-5.0.13.tgz",
+      "integrity": "sha512-Vh3dmFbc4wZeox7M9I/0L9GfFd83Su4+yCck/OF9Gi/P/dAHn0RT7X4K9R7gMNMhDck3DvhR6QXsnQdjjgwNvQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "balanced-match": "^4.0.2"
+      },
+      "engines": {
+        "node": "20 || >=22"
+      }
+    },
+    "node_modules/browserslist": {
+      "version": "4.29.6",
+      "resolved": "https://registry.npmjs.org/browserslist/-/browserslist-4.29.6.tgz",
+      "integrity": "sha512-CmVVIQ3RVc5HxYEc9X84GvxK/C8C1wH8TlKAiO7uTxF8PDwt7r8t9Qk3J9NkMOVzX5O/HbLv3yzxZg9HPrnI9w==",
+      "dev": true,
+      "funding": [
+        {
+          "type": "opencollective",
+          "url": "https://opencollective.com/browserslist"
+        },
+        {
+          "type": "tidelift",
+          "url": "https://tidelift.com/funding/github/npm/browserslist"
+        },
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/ai"
+        }
+      ],
+      "license": "MIT",
+      "dependencies": {
+        "baseline-browser-mapping": "^2.11.37",
+        "caniuse-lite": "^1.0.30001826",
+        "electron-to-chromium": "^1.5.486",
+        "node-releases": "^2.0.64",
+        "update-browserslist-db": "^1.4.0"
+      },
+      "bin": {
+        "browserslist": "cli.js"
+      },
+      "engines": {
+        "node": "^6 || ^7 || ^8 || ^9 || ^10 || ^11 || ^12 || >=13.7"
+      }
+    },
+    "node_modules/buffer-from": {
+      "version": "1.1.2",
+      "resolved": "https://registry.npmjs.org/buffer-from/-/buffer-from-1.1.2.tgz",
+      "integrity": "sha512-E+XQCRwSbaaiChtv6k6Dwgc+bx+Bs6vuKJHHl5kox/BaKbhiXzqQOwK4cO22yElGp2OCmjwVhT3HmxgyPGnJfQ==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/cacheable": {
+      "version": "2.5.0",
+      "resolved": "https://registry.npmjs.org/cacheable/-/cacheable-2.5.0.tgz",
+      "integrity": "sha512-60cyAOytib/OzBw1JNSoSV/boK1AtHryDIjvVBk7XbN4ugfkM3+Sry7fEjNgPMGgOjuaZPAp8ruZ0Cxafwyq9g==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@cacheable/memory": "^2.2.0",
+        "@cacheable/utils": "^2.5.0",
+        "hookified": "^1.15.0",
+        "keyv": "^5.6.0",
+        "qified": "^0.10.1"
+      }
+    },
+    "node_modules/caniuse-lite": {
+      "version": "1.0.30001826",
+      "resolved": "https://registry.npmjs.org/caniuse-lite/-/caniuse-lite-1.0.30001826.tgz",
+      "integrity": "sha512-wTB+9tIbLro/BCXwLuNV1meHE4L9dS6dArMDwgYfNBPMYScqClHyGunhkCSDtHhe/69Xl0sHlKgBVZ+fNsYtWA==",
+      "dev": true,
+      "funding": [
+        {
+          "type": "opencollective",
+          "url": "https://opencollective.com/browserslist"
+        },
+        {
+          "type": "tidelift",
+          "url": "https://tidelift.com/funding/github/npm/caniuse-lite"
+        },
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/ai"
+        }
+      ],
+      "license": "CC-BY-4.0"
+    },
+    "node_modules/chai": {
+      "version": "6.3.0",
+      "resolved": "https://registry.npmjs.org/chai/-/chai-6.3.0.tgz",
+      "integrity": "sha512-XWAtwJ6OHO+tj0EKCs0Y2UamnyOxseZWltU4x2U2wh8g4AigdjwvtUjvLP2tqkA/avxHEtzxNaqGq/YGNwckKg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/chalk": {
+      "version": "5.6.2",
+      "resolved": "https://registry.npmjs.org/chalk/-/chalk-5.6.2.tgz",
+      "integrity": "sha512-7NzBL0rN6fMUW+f7A6Io4h40qQlG+xGmtMxfbnH/K7TAtt8JQWVQK+6g0UXKMeVJoyV5EkkNsErQ8pVD3bLHbA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^12.17.0 || ^14.13 || >=16.0.0"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/chalk?sponsor=1"
+      }
+    },
+    "node_modules/chardet": {
+      "version": "2.2.0",
+      "resolved": "https://registry.npmjs.org/chardet/-/chardet-2.2.0.tgz",
+      "integrity": "sha512-rddelWYNPRrXq6PtNEN2S3f6t9ILzvqaN5pVgi4kqt9jHQaXIial9PznB5iSPVlQSLNaaH22ItWz3EJtQ10+OA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/chokidar": {
+      "version": "5.0.0",
+      "resolved": "https://registry.npmjs.org/chokidar/-/chokidar-5.0.0.tgz",
+      "integrity": "sha512-TQMmc3w+5AxjpL8iIiwebF73dRDF4fBIieAqGn9RGCWaEVwQ6Fb2cGe31Yns0RRIzii5goJ1Y7xbMwo1TxMplw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "readdirp": "^5.0.0"
+      },
+      "engines": {
+        "node": ">= 20.19.0"
+      },
+      "funding": {
+        "url": "https://paulmillr.com/funding/"
+      }
+    },
+    "node_modules/cli-cursor": {
+      "version": "5.0.0",
+      "resolved": "https://registry.npmjs.org/cli-cursor/-/cli-cursor-5.0.0.tgz",
+      "integrity": "sha512-aCj4O5wKyszjMmDT4tZj93kxyydN/K5zPWSCe6/0AV/AA1pqe5ZBIw0a2ZfPQV7lL5/yb5HsUreJ6UFAF1tEQw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "restore-cursor": "^5.0.0"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/cli-spinners": {
+      "version": "3.4.0",
+      "resolved": "https://registry.npmjs.org/cli-spinners/-/cli-spinners-3.4.0.tgz",
+      "integrity": "sha512-bXfOC4QcT1tKXGorxL3wbJm6XJPDqEnij2gQ2m7ESQuE+/z9YFIWnl/5RpTiKWbMq3EVKR4fRLJGn6DVfu0mpw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18.20"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/cli-truncate": {
+      "version": "6.2.0",
+      "resolved": "https://registry.npmjs.org/cli-truncate/-/cli-truncate-6.2.0.tgz",
+      "integrity": "sha512-5uyZew3nYoDgyltqSI8OER6DuyecorYOSVDAXl9wQ9Y8Re/HaQ/5qP0HmTUOUQqmvtpB+mlsf1gG/FUS3U1gLQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "slice-ansi": "^10.0.0",
+        "string-width": "^8.3.0"
+      },
+      "engines": {
+        "node": ">=22"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/cli-width": {
+      "version": "4.1.0",
+      "resolved": "https://registry.npmjs.org/cli-width/-/cli-width-4.1.0.tgz",
+      "integrity": "sha512-ouuZd4/dm2Sw5Gmqy6bGyNNNe1qt9RpmxveLSO7KcgsTnU7RXfsw+/bukWGo1abgBiMAic068rclZsO4IWmmxQ==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": ">= 12"
+      }
+    },
+    "node_modules/cliui": {
+      "version": "9.0.1",
+      "resolved": "https://registry.npmjs.org/cliui/-/cliui-9.0.1.tgz",
+      "integrity": "sha512-k7ndgKhwoQveBL+/1tqGJYNz097I7WOvwbmmU2AR5+magtbjPWQTS1C5vzGkBC8Ym8UWRzfKUzUUqFLypY4Q+w==",
+      "dev": true,
+      "license": "ISC",
+      "dependencies": {
+        "string-width": "^7.2.0",
+        "strip-ansi": "^7.1.0",
+        "wrap-ansi": "^9.0.0"
+      },
+      "engines": {
+        "node": ">=20"
+      }
+    },
+    "node_modules/cliui/node_modules/ansi-styles": {
+      "version": "6.2.3",
+      "resolved": "https://registry.npmjs.org/ansi-styles/-/ansi-styles-6.2.3.tgz",
+      "integrity": "sha512-4Dj6M28JB+oAH8kFkTLUo+a2jwOFkuqb3yucU0CANcRRUbxS0cP0nZYCGjcc3BNXwRIsUVmDGgzawme7zvJHvg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=12"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/ansi-styles?sponsor=1"
+      }
+    },
+    "node_modules/cliui/node_modules/string-width": {
+      "version": "7.2.0",
+      "resolved": "https://registry.npmjs.org/string-width/-/string-width-7.2.0.tgz",
+      "integrity": "sha512-tsaTIkKW9b4N+AEj+SVA+WhJzV7/zMhcSu78mLKWSk7cXMOSHsBKFWUs0fWwq8QyK3MgJBQRX6Gbi4kYbdvGkQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "emoji-regex": "^10.3.0",
+        "get-east-asian-width": "^1.0.0",
+        "strip-ansi": "^7.1.0"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/cliui/node_modules/wrap-ansi": {
+      "version": "9.0.2",
+      "resolved": "https://registry.npmjs.org/wrap-ansi/-/wrap-ansi-9.0.2.tgz",
+      "integrity": "sha512-42AtmgqjV+X1VpdOfyTGOYRi0/zsoLqtXQckTmqTeybT+BDIbM/Guxo7x3pE2vtpr1ok6xRqM9OpBe+Jyoqyww==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ansi-styles": "^6.2.1",
+        "string-width": "^7.0.0",
+        "strip-ansi": "^7.1.0"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/wrap-ansi?sponsor=1"
+      }
+    },
+    "node_modules/colorjs.io": {
+      "version": "0.7.1",
+      "resolved": "https://registry.npmjs.org/colorjs.io/-/colorjs.io-0.7.1.tgz",
+      "integrity": "sha512-LY7OHnJZxHwT5UlzNa9bbhHHDbzB6yE5+3MIPwJEQKRvSCt/T4G7epsj+9j2BExUIIfXFIJGsIXUKdfrK9Q5tA==",
+      "dev": true,
+      "license": "MIT",
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/color"
+      }
+    },
+    "node_modules/convert-source-map": {
+      "version": "1.9.0",
+      "resolved": "https://registry.npmjs.org/convert-source-map/-/convert-source-map-1.9.0.tgz",
+      "integrity": "sha512-ASFBup0Mz1uyiIjANan1jzLQami9z1PoYSZCiiYW2FczPbenXc45FZdBZLzOT+r6+iciuEModtmCti+hjaAk0A==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/cross-spawn": {
+      "version": "7.0.6",
+      "resolved": "https://registry.npmjs.org/cross-spawn/-/cross-spawn-7.0.6.tgz",
+      "integrity": "sha512-uV2QOWP2nWzsy2aMp8aRibhi9dlzF5Hgh5SHaB9OiTGEyDTiJJyx0uy51QXdyWbtAHNua4XJzUKca3OzKUd3vA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "path-key": "^3.1.0",
+        "shebang-command": "^2.0.0",
+        "which": "^2.0.1"
+      },
+      "engines": {
+        "node": ">= 8"
+      }
+    },
+    "node_modules/css-select": {
+      "version": "7.0.0",
+      "resolved": "https://registry.npmjs.org/css-select/-/css-select-7.0.0.tgz",
+      "integrity": "sha512-snmjEVXy+1LnwXdxhYvTMj1d9tOh4HxkA1YmoayVBeeyR2C14Pum7fcxJIm4SswYspVy866eYNwlH6xC3/VH5g==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "dependencies": {
+        "boolbase": "^2.0.0",
+        "css-what": "^8.0.0",
+        "domhandler": "^6.0.1",
+        "domutils": "^4.0.2",
+        "nth-check": "^3.0.1"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/fb55"
+      }
+    },
+    "node_modules/css-what": {
+      "version": "8.0.0",
+      "resolved": "https://registry.npmjs.org/css-what/-/css-what-8.0.0.tgz",
+      "integrity": "sha512-DH0Bqq3DNp5tdOReuNyAA+Ev4Y2GS5FMbZpeTLP6C4CDi0h5nL0BmUPChXw3o/qbHLDWHl49sbNqQVY7bMSDdw==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/fb55"
+      }
+    },
+    "node_modules/data-urls": {
+      "version": "8.0.0",
+      "resolved": "https://registry.npmjs.org/data-urls/-/data-urls-8.0.0.tgz",
+      "integrity": "sha512-JQUCCK+/CAGbGGx618PlFZMXH81Jtj7t73CHv9dd/zVWvxgGT2zLFRjnKb+Ng46GIwcy+f7f88qd4duqllK+WQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "whatwg-mimetype": "^5.0.0",
+        "whatwg-url": "^17.1.2"
+      },
+      "engines": {
+        "node": "^22.14.0 || >=24.0.0"
+      }
+    },
+    "node_modules/debug": {
+      "version": "4.4.3",
+      "resolved": "https://registry.npmjs.org/debug/-/debug-4.4.3.tgz",
+      "integrity": "sha512-RGwwWnwQvkVfavKVt22FGLw+xYSdzARwm0ru6DhTVA3umU5hZc28V3kO4stgYryrTlLpuvgI9GiijltAjNbcqA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ms": "^2.1.3"
+      },
+      "engines": {
+        "node": ">=6.0"
+      },
+      "peerDependenciesMeta": {
+        "supports-color": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/decimal.js": {
+      "version": "10.6.0",
+      "resolved": "https://registry.npmjs.org/decimal.js/-/decimal.js-10.6.0.tgz",
+      "integrity": "sha512-YpgQiITW3JXGntzdUmyUR1V812Hn8T1YVXhCu+wO3OpS4eU9l4YdD3qjyiKdV6mvV29zapkMeD390UVEf2lkUg==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/deep-is": {
+      "version": "0.1.4",
+      "resolved": "https://registry.npmjs.org/deep-is/-/deep-is-0.1.4.tgz",
+      "integrity": "sha512-oIPzksmTg4/MriiaYGO+okXDT7ztn/w3Eptv/+gSIdMdKsJo0u4CfYNFJPy+4SKMuCqGw2wxnA+URMg3t8a/bQ==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/detect-libc": {
+      "version": "2.1.2",
+      "resolved": "https://registry.npmjs.org/detect-libc/-/detect-libc-2.1.2.tgz",
+      "integrity": "sha512-Btj2BOOO83o3WyH59e8MgXsxEQVcarkUOpEYrubB0urwnN10yQ364rsiByU11nZlqWYZm05i/of7io4mzihBtQ==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": ">=8"
+      }
+    },
+    "node_modules/dom-serializer": {
+      "version": "3.1.1",
+      "resolved": "https://registry.npmjs.org/dom-serializer/-/dom-serializer-3.1.1.tgz",
+      "integrity": "sha512-4MEa38/QexBob6gFNwu+EGdWvhJ1OKuNwdYY3Y3NyeWDQfnGeDYQUDfIRzWu5B5gsv03so2Uxd28YC6zrsx3Lw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "domelementtype": "^3.0.0",
+        "domhandler": "^6.0.0",
+        "entities": "^8.0.0"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/cheeriojs/dom-serializer?sponsor=1"
+      }
+    },
+    "node_modules/domelementtype": {
+      "version": "3.0.0",
+      "resolved": "https://registry.npmjs.org/domelementtype/-/domelementtype-3.0.0.tgz",
+      "integrity": "sha512-umCQid3jKbDmVjx8jGaW7uUykm4DEUeyV21hPxNMo2nV955DhUThwqyOIDtreepP31hl84X7G5U9ZfsWvIB3Pg==",
+      "dev": true,
+      "funding": [
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/fb55"
+        }
+      ],
+      "license": "BSD-2-Clause",
+      "engines": {
+        "node": ">=20.19.0"
+      }
+    },
+    "node_modules/domhandler": {
+      "version": "6.0.1",
+      "resolved": "https://registry.npmjs.org/domhandler/-/domhandler-6.0.1.tgz",
+      "integrity": "sha512-gYzvtM72ZtxQO0T048kd6HWSbbGCNOUwcnfQ01cqIJ4X2IYKFFHZ5mKvrQETcFXxsRObZulDaKmy//R7TPtsBg==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "dependencies": {
+        "domelementtype": "^3.0.0"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/fb55/domhandler?sponsor=1"
+      }
+    },
+    "node_modules/domutils": {
+      "version": "4.0.2",
+      "resolved": "https://registry.npmjs.org/domutils/-/domutils-4.0.2.tgz",
+      "integrity": "sha512-qI4JLRKnSzqFqr7hAlS5xQDusBCjKSEG4t4+7aNrIQMHBcsC2TGEhuyABJdYkgSewL57PNLYEiibY2iPKhKpaA==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "dependencies": {
+        "dom-serializer": "^3.0.0",
+        "domelementtype": "^3.0.0",
+        "domhandler": "^6.0.0"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/fb55/domutils?sponsor=1"
+      }
+    },
+    "node_modules/electron-to-chromium": {
+      "version": "1.5.488",
+      "resolved": "https://registry.npmjs.org/electron-to-chromium/-/electron-to-chromium-1.5.488.tgz",
+      "integrity": "sha512-Uox8y5IeRGB/uXNMNSPfWaiI5/8d/2XG125oc+f2C5JniHcoMxsbCXcVFRZnIsdrgPwZQ6/k5SbSxhBirqQPuA==",
+      "dev": true,
+      "license": "ISC"
+    },
+    "node_modules/emoji-regex": {
+      "version": "10.6.0",
+      "resolved": "https://registry.npmjs.org/emoji-regex/-/emoji-regex-10.6.0.tgz",
+      "integrity": "sha512-toUI84YS5YmxW219erniWD0CIVOo46xGKColeNQRgOzDorgBi1v4D71/OFzgD9GO2UGKIv1C3Sp8DAn0+j5w7A==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/empathic": {
+      "version": "2.1.0",
+      "resolved": "https://registry.npmjs.org/empathic/-/empathic-2.1.0.tgz",
+      "integrity": "sha512-AnfC1ATldl49/cvZdLPDjBfrRNwbDO05aibiOtzQu3qtlbJtomNLhF30HEtn/7iBz50dlMECqATo3fG0LrdEgw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=14"
+      }
+    },
+    "node_modules/entities": {
+      "version": "8.1.0",
+      "resolved": "https://registry.npmjs.org/entities/-/entities-8.1.0.tgz",
+      "integrity": "sha512-kxL7msIffSuh9aaFAMD7rxAIuTRMAHMeBtgHW2yUdWw732ZNh4MehkF2gdjvtdmikkaIP9bFDDJOPlsvm7avrA==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "url": "https://github.com/fb55/entities?sponsor=1"
+      }
+    },
+    "node_modules/environment": {
+      "version": "1.1.0",
+      "resolved": "https://registry.npmjs.org/environment/-/environment-1.1.0.tgz",
+      "integrity": "sha512-xUtoPkMggbz0MPyPiIWr1Kp4aeWJjDZ6SMvURhimjdZgsRuDplF5/s9hcgGhyXMhs+6vpnuoiZ2kFiu3FMnS8Q==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/es-module-lexer": {
+      "version": "2.3.2",
+      "resolved": "https://registry.npmjs.org/es-module-lexer/-/es-module-lexer-2.3.2.tgz",
+      "integrity": "sha512-poHGpORABojJJucnV9KbOavETW8lBVnphkW77ER5/BQ5Fz7oXSoCNek7IH3vR5nRjdsEz926ibFYX8KtLQmdyw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/esbuild": {
+      "version": "0.28.2",
+      "resolved": "https://registry.npmjs.org/esbuild/-/esbuild-0.28.2.tgz",
+      "integrity": "sha512-HKVLS8dvII+xoKW9kmqxbRKrnWEXfJJr/FZhhJmiqIB0e053QNYFqOBouTMO/k5sID4MvCiUCvv8b9M4h32wIA==",
+      "dev": true,
+      "hasInstallScript": true,
+      "license": "MIT",
+      "bin": {
+        "esbuild": "bin/esbuild"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "optionalDependencies": {
+        "@esbuild/aix-ppc64": "0.28.2",
+        "@esbuild/android-arm": "0.28.2",
+        "@esbuild/android-arm64": "0.28.2",
+        "@esbuild/android-x64": "0.28.2",
+        "@esbuild/darwin-arm64": "0.28.2",
+        "@esbuild/darwin-x64": "0.28.2",
+        "@esbuild/freebsd-arm64": "0.28.2",
+        "@esbuild/freebsd-x64": "0.28.2",
+        "@esbuild/linux-arm": "0.28.2",
+        "@esbuild/linux-arm64": "0.28.2",
+        "@esbuild/linux-ia32": "0.28.2",
+        "@esbuild/linux-loong64": "0.28.2",
+        "@esbuild/linux-mips64el": "0.28.2",
+        "@esbuild/linux-ppc64": "0.28.2",
+        "@esbuild/linux-riscv64": "0.28.2",
+        "@esbuild/linux-s390x": "0.28.2",
+        "@esbuild/linux-x64": "0.28.2",
+        "@esbuild/netbsd-arm64": "0.28.2",
+        "@esbuild/netbsd-x64": "0.28.2",
+        "@esbuild/openbsd-arm64": "0.28.2",
+        "@esbuild/openbsd-x64": "0.28.2",
+        "@esbuild/openharmony-arm64": "0.28.2",
+        "@esbuild/sunos-x64": "0.28.2",
+        "@esbuild/win32-arm64": "0.28.2",
+        "@esbuild/win32-ia32": "0.28.2",
+        "@esbuild/win32-x64": "0.28.2"
+      }
+    },
+    "node_modules/escalade": {
+      "version": "3.2.0",
+      "resolved": "https://registry.npmjs.org/escalade/-/escalade-3.2.0.tgz",
+      "integrity": "sha512-WUj2qlxaQtO4g6Pq5c29GTcWGDyd8itL8zTlipgECz3JesAiiOKotd8JU6otB3PACgG6xkJUyVhboMS+bje/jA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=6"
+      }
+    },
+    "node_modules/escape-string-regexp": {
+      "version": "4.0.0",
+      "resolved": "https://registry.npmjs.org/escape-string-regexp/-/escape-string-regexp-4.0.0.tgz",
+      "integrity": "sha512-TtpcNJ3XAzx3Gq8sWRzJaVajRs0uVxA2YAkdb1jm2YkPz4G6egUFAyA3n5vtEIZefPk5Wa4UXbKuS5fKkJWdgA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=10"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/eslint": {
+      "version": "10.15.0",
+      "resolved": "https://registry.npmjs.org/eslint/-/eslint-10.15.0.tgz",
+      "integrity": "sha512-+5Wg4p+ze3sG1WErYgUO/3H1IQIfFBymVUA0Fo/XTeBOLS6UQIUekpSJ8sdRkn7O7wjh84b55w/roqavH2aScg==",
+      "dev": true,
+      "license": "MIT",
+      "workspaces": [
+        "packages/*"
+      ],
+      "dependencies": {
+        "@eslint-community/eslint-utils": "^4.8.0",
+        "@eslint-community/regexpp": "^4.12.2",
+        "@eslint/config-array": "^0.23.6",
+        "@eslint/config-helpers": "^0.7.0",
+        "@eslint/core": "^1.2.1",
+        "@eslint/plugin-kit": "^0.7.3",
+        "@humanfs/node": "^0.16.8",
+        "@humanwhocodes/module-importer": "^1.0.1",
+        "@humanwhocodes/retry": "^0.4.2",
+        "@types/estree": "^1.0.6",
+        "ajv": "^6.14.0",
+        "cross-spawn": "^7.0.6",
+        "debug": "^4.3.2",
+        "escape-string-regexp": "^4.0.0",
+        "eslint-scope": "^9.1.2",
+        "eslint-visitor-keys": "^5.0.1",
+        "espree": "^11.2.0",
+        "esquery": "^1.7.0",
+        "esutils": "^2.0.2",
+        "fast-deep-equal": "^3.1.3",
+        "file-entry-cache": "11.1.5 || >11.1.6 <12",
+        "find-up": "^5.0.0",
+        "glob-parent": "^6.0.2",
+        "ignore": "^5.2.0",
+        "imurmurhash": "^0.1.4",
+        "is-glob": "^4.0.0",
+        "json-stable-stringify-without-jsonify": "^1.0.1",
+        "minimatch": "^11.0.5",
+        "natural-compare": "^1.4.0",
+        "optionator": "^0.9.3"
+      },
+      "bin": {
+        "eslint": "bin/eslint.js"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://eslint.org/donate"
+      },
+      "peerDependencies": {
+        "jiti": "*"
+      },
+      "peerDependenciesMeta": {
+        "jiti": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/eslint-scope": {
+      "version": "9.1.2",
+      "resolved": "https://registry.npmjs.org/eslint-scope/-/eslint-scope-9.1.2.tgz",
+      "integrity": "sha512-xS90H51cKw0jltxmvmHy2Iai1LIqrfbw57b79w/J7MfvDfkIkFZ+kj6zC3BjtUwh150HsSSdxXZcsuv72miDFQ==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "dependencies": {
+        "@types/esrecurse": "^4.3.1",
+        "@types/estree": "^1.0.8",
+        "esrecurse": "^4.3.0",
+        "estraverse": "^5.2.0"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/eslint-visitor-keys": {
+      "version": "3.4.3",
+      "resolved": "https://registry.npmjs.org/eslint-visitor-keys/-/eslint-visitor-keys-3.4.3.tgz",
+      "integrity": "sha512-wpc+LXeiyiisxPlEkUzU6svyS1frIO3Mgxj1fdy7Pm8Ygzguax2N3Fa/D/ag1WqbOprdI+uY6wMUl8/a2G+iag==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^12.22.0 || ^14.17.0 || >=16.0.0"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/eslint/node_modules/ajv": {
+      "version": "6.15.0",
+      "resolved": "https://registry.npmjs.org/ajv/-/ajv-6.15.0.tgz",
+      "integrity": "sha512-fgFx7Hfoq60ytK2c7DhnF8jIvzYgOMxfugjLOSMHjLIPgenqa7S7oaagATUq99mV6IYvN2tRmC0wnTYX6iPbMw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "fast-deep-equal": "^3.1.1",
+        "fast-json-stable-stringify": "^2.0.0",
+        "json-schema-traverse": "^0.4.1",
+        "uri-js": "^4.2.2"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/epoberezkin"
+      }
+    },
+    "node_modules/eslint/node_modules/eslint-visitor-keys": {
+      "version": "5.0.1",
+      "resolved": "https://registry.npmjs.org/eslint-visitor-keys/-/eslint-visitor-keys-5.0.1.tgz",
+      "integrity": "sha512-tD40eHxA35h0PEIZNeIjkHoDR4YjjJp34biM0mDvplBe//mB+IHCqHDGV7pxF+7MklTvighcCPPZC7ynWyjdTA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/eslint/node_modules/ignore": {
+      "version": "5.3.2",
+      "resolved": "https://registry.npmjs.org/ignore/-/ignore-5.3.2.tgz",
+      "integrity": "sha512-hsBTNUqQTDwkWtcdYI2i06Y/nUBEsNEDJKjWdigLvegy8kDuJAS8uRlpkkcQpyEXL0Z/pjDy5HBmMjRCJ2gq+g==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">= 4"
+      }
+    },
+    "node_modules/eslint/node_modules/json-schema-traverse": {
+      "version": "0.4.1",
+      "resolved": "https://registry.npmjs.org/json-schema-traverse/-/json-schema-traverse-0.4.1.tgz",
+      "integrity": "sha512-xbbCH5dCYU5T8LcEhhuh7HJ88HXuW3qsI3Y0zOZFKfZEHcpWiHU/Jxzk629Brsab/mMiHQti9wMP+845RPe3Vg==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/espree": {
+      "version": "11.2.0",
+      "resolved": "https://registry.npmjs.org/espree/-/espree-11.2.0.tgz",
+      "integrity": "sha512-7p3DrVEIopW1B1avAGLuCSh1jubc01H2JHc8B4qqGblmg5gI9yumBgACjWo4JlIc04ufug4xJ3SQI8HkS/Rgzw==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "dependencies": {
+        "acorn": "^8.16.0",
+        "acorn-jsx": "^5.3.2",
+        "eslint-visitor-keys": "^5.0.1"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/espree/node_modules/eslint-visitor-keys": {
+      "version": "5.0.1",
+      "resolved": "https://registry.npmjs.org/eslint-visitor-keys/-/eslint-visitor-keys-5.0.1.tgz",
+      "integrity": "sha512-tD40eHxA35h0PEIZNeIjkHoDR4YjjJp34biM0mDvplBe//mB+IHCqHDGV7pxF+7MklTvighcCPPZC7ynWyjdTA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/esquery": {
+      "version": "1.7.0",
+      "resolved": "https://registry.npmjs.org/esquery/-/esquery-1.7.0.tgz",
+      "integrity": "sha512-Ap6G0WQwcU/LHsvLwON1fAQX9Zp0A2Y6Y/cJBl9r/JbW90Zyg4/zbG6zzKa2OTALELarYHmKu0GhpM5EO+7T0g==",
+      "dev": true,
+      "license": "BSD-3-Clause",
+      "dependencies": {
+        "estraverse": "^5.1.0"
+      },
+      "engines": {
+        "node": ">=0.10"
+      }
+    },
+    "node_modules/esrecurse": {
+      "version": "4.3.0",
+      "resolved": "https://registry.npmjs.org/esrecurse/-/esrecurse-4.3.0.tgz",
+      "integrity": "sha512-KmfKL3b6G+RXvP8N1vr3Tq1kL/oCFgn2NYXEtqP8/L3pKapUA4G8cFVaoF3SU323CD4XypR/ffioHmkti6/Tag==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "dependencies": {
+        "estraverse": "^5.2.0"
+      },
+      "engines": {
+        "node": ">=4.0"
+      }
+    },
+    "node_modules/estraverse": {
+      "version": "5.3.0",
+      "resolved": "https://registry.npmjs.org/estraverse/-/estraverse-5.3.0.tgz",
+      "integrity": "sha512-MMdARuVEQziNTeJD8DgMqmhwR11BRQ/cBP+pLtYdSTnf3MIO8fFeiINEbX36ZdNlfU/7A9f3gUw49B3oQsvwBA==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "engines": {
+        "node": ">=4.0"
+      }
+    },
+    "node_modules/estree-walker": {
+      "version": "3.0.3",
+      "resolved": "https://registry.npmjs.org/estree-walker/-/estree-walker-3.0.3.tgz",
+      "integrity": "sha512-7RUKfXgSMMkzt6ZuXmqapOurLGPPfgj6l9uRZ7lRGolvk0y2yocc35LdcxKC5PQZdn2DMqioAQ2NoWcrTKmm6g==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@types/estree": "^1.0.0"
+      }
+    },
+    "node_modules/esutils": {
+      "version": "2.0.3",
+      "resolved": "https://registry.npmjs.org/esutils/-/esutils-2.0.3.tgz",
+      "integrity": "sha512-kVscqXk4OCp68SZ0dkgEKVi6/8ij300KBWTJq32P/dYeWTSwK41WyTxalN1eRmA5Z9UU/LX9D7FWSmV9SAYx6g==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "engines": {
+        "node": ">=0.10.0"
+      }
+    },
+    "node_modules/expect-type": {
+      "version": "1.4.0",
+      "resolved": "https://registry.npmjs.org/expect-type/-/expect-type-1.4.0.tgz",
+      "integrity": "sha512-KfYbmpRm0VbLjEvVa9yGwCi9GI34xvi7A/HXYWQO65CSD2u3MczUJSuwXKFIxlGsgBQizV9q5J9NHj4VG0n+pA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": ">=12.0.0"
+      }
+    },
+    "node_modules/fast-deep-equal": {
+      "version": "3.1.3",
+      "resolved": "https://registry.npmjs.org/fast-deep-equal/-/fast-deep-equal-3.1.3.tgz",
+      "integrity": "sha512-f3qQ9oQy9j2AhBe/H9VC91wLmKBCCU/gDOnKNAYG5hswO7BLKj09Hc5HYNz9cGI++xlpDCIgDaitVs03ATR84Q==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/fast-json-stable-stringify": {
+      "version": "2.1.0",
+      "resolved": "https://registry.npmjs.org/fast-json-stable-stringify/-/fast-json-stable-stringify-2.1.0.tgz",
+      "integrity": "sha512-lhd/wF+Lk98HZoTCtlVraHtfh5XYijIjalXck7saUtuanSDyLMxnHhSXEDJqHxD7msR8D0uCmqlkwjCV8xvwHw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/fast-levenshtein": {
+      "version": "2.0.6",
+      "resolved": "https://registry.npmjs.org/fast-levenshtein/-/fast-levenshtein-2.0.6.tgz",
+      "integrity": "sha512-DCXu6Ifhqcks7TZKY3Hxp3y6qphY5SJZmrWMDrKcERSOXWQdMhU9Ig/PYrzyw/ul9jOIyh0N4M0tbC5hodg8dw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/fast-string-truncated-width": {
+      "version": "3.0.3",
+      "resolved": "https://registry.npmjs.org/fast-string-truncated-width/-/fast-string-truncated-width-3.0.3.tgz",
+      "integrity": "sha512-0jjjIEL6+0jag3l2XWWizO64/aZVtpiGE3t0Zgqxv0DPuxiMjvB3M24fCyhZUO4KomJQPj3LTSUnDP3GpdwC0g==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/fast-string-width": {
+      "version": "3.0.2",
+      "resolved": "https://registry.npmjs.org/fast-string-width/-/fast-string-width-3.0.2.tgz",
+      "integrity": "sha512-gX8LrtNEI5hq8DVUfRQMbr5lpaS4nMIWV+7XEbXk2b8kiQIizgnlr12B4dA3ZEx3308ze0O4Q1R+cHts8kyUJg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "fast-string-truncated-width": "^3.0.2"
+      }
+    },
+    "node_modules/fast-uri": {
+      "version": "3.1.9",
+      "resolved": "https://registry.npmjs.org/fast-uri/-/fast-uri-3.1.9.tgz",
+      "integrity": "sha512-hS/0Wt3Ya043oKXs0sIxrMpKQITXhMLIrVAKKXi4gozGC9v7YRWVnXIZzjNPTO02M9BdxLCWqK1yRXgNziVyJQ==",
+      "dev": true,
+      "funding": [
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/fastify"
+        },
+        {
+          "type": "opencollective",
+          "url": "https://opencollective.com/fastify"
+        }
+      ],
+      "license": "BSD-3-Clause"
+    },
+    "node_modules/fast-wrap-ansi": {
+      "version": "0.2.2",
+      "resolved": "https://registry.npmjs.org/fast-wrap-ansi/-/fast-wrap-ansi-0.2.2.tgz",
+      "integrity": "sha512-7F2Fl+TjRSenLqlU3UjSH0iyqopqoZIu7eZVpEirP2g1GtWa2G/ecEmBdgz31+Mxr+ELclgg6sokpSFIQiZ02Q==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "fast-string-width": "^3.0.2"
+      }
+    },
+    "node_modules/fdir": {
+      "version": "6.5.0",
+      "resolved": "https://registry.npmjs.org/fdir/-/fdir-6.5.0.tgz",
+      "integrity": "sha512-tIbYtZbucOs0BRGqPJkshJUYdL+SDH7dVM8gjy+ERp3WAUjLEFJE+02kanyHtwjWOnwrKYBiwAmM0p4kLJAnXg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=12.0.0"
+      },
+      "peerDependencies": {
+        "picomatch": "^3 || ^4"
+      },
+      "peerDependenciesMeta": {
+        "picomatch": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/file-entry-cache": {
+      "version": "11.1.5",
+      "resolved": "https://registry.npmjs.org/file-entry-cache/-/file-entry-cache-11.1.5.tgz",
+      "integrity": "sha512-+PFTHITI08JIGhnNpGNI8T8inUpgZfk3GNEqfT9R2zZV2iFXg3CvqzSl/uEhs7TSGujYRELEANyDvS8Fj7+S7Q==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "flat-cache": "^6.1.23"
+      }
+    },
+    "node_modules/find-up": {
+      "version": "5.0.0",
+      "resolved": "https://registry.npmjs.org/find-up/-/find-up-5.0.0.tgz",
+      "integrity": "sha512-78/PXT1wlLLDgTzDs7sjq9hzz0vXD+zn+7wypEe4fXQxCmdmqfGsEPQxmiCSQI3ajFV91bVSsvNtrJRiW6nGng==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "locate-path": "^6.0.0",
+        "path-exists": "^4.0.0"
+      },
+      "engines": {
+        "node": ">=10"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/flat-cache": {
+      "version": "6.1.23",
+      "resolved": "https://registry.npmjs.org/flat-cache/-/flat-cache-6.1.23.tgz",
+      "integrity": "sha512-f++BY9pTk+983xK1FLzlLpmM0i0z+jHmx3QESGkURMXujQZz1k5wzwX6hjnQ8goaD0B+sYnDK1yZ6MTyZfUaqA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "cacheable": "^2.5.0",
+        "flatted": "^3.4.2",
+        "hookified": "^1.15.0"
+      }
+    },
+    "node_modules/flatted": {
+      "version": "3.4.4",
+      "resolved": "https://registry.npmjs.org/flatted/-/flatted-3.4.4.tgz",
+      "integrity": "sha512-5+ybhBZANEJxaH3X5evAFatUxLfEHSr7n6kYJ+1Qd0mUqr4eu9gIf6GDbWHf8RJijHrjjO8G+la14SlL2SeS1Q==",
+      "dev": true,
+      "license": "ISC"
+    },
+    "node_modules/flru": {
+      "version": "1.0.2",
+      "resolved": "https://registry.npmjs.org/flru/-/flru-1.0.2.tgz",
+      "integrity": "sha512-kWyh8ADvHBFz6ua5xYOPnUroZTT/bwWfrCeL0Wj1dzG4/YOmOcfJ99W8dOVyyynJN35rZ9aCOtHChqQovV7yog==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=6"
+      }
+    },
+    "node_modules/fsevents": {
+      "version": "2.3.3",
+      "resolved": "https://registry.npmjs.org/fsevents/-/fsevents-2.3.3.tgz",
+      "integrity": "sha512-5xoDfX+fL7faATnagmWPpbFtwh/R77WmMMqqHGS65C3vvB0YHrgF+B1YmZ3441tMj5n63k0212XNoJwzlhffQw==",
+      "dev": true,
+      "hasInstallScript": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": "^8.16.0 || ^10.6.0 || >=11.0.0"
+      }
+    },
+    "node_modules/gensync": {
+      "version": "1.0.0-beta.2",
+      "resolved": "https://registry.npmjs.org/gensync/-/gensync-1.0.0-beta.2.tgz",
+      "integrity": "sha512-3hN7NaskYvMDLQY55gnW3NQ+mesEAepTqlg+VEbj7zzqEMBVNhzcGYYeqFo/TlYz6eQiFcp1HcsCZO+nGgS8zg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=6.9.0"
+      }
+    },
+    "node_modules/get-caller-file": {
+      "version": "2.0.5",
+      "resolved": "https://registry.npmjs.org/get-caller-file/-/get-caller-file-2.0.5.tgz",
+      "integrity": "sha512-DyFP3BM/3YHTQOCUL/w0OZHR0lpKeGrxotcHWcqNEdnltqFwXVfhEBQ94eIo34AfQpo0rGki4cyIiftY06h2Fg==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": "6.* || 8.* || >= 10.*"
+      }
+    },
+    "node_modules/get-east-asian-width": {
+      "version": "1.7.0",
+      "resolved": "https://registry.npmjs.org/get-east-asian-width/-/get-east-asian-width-1.7.0.tgz",
+      "integrity": "sha512-XjH1AECxf0giL2V1aU8vKyRR2ppRUb5c0EvT7zuJTokQ74bNo52zOtghqdWIqrhUD79fo3x0WfKZdOqxF6LG1Q==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/glob-parent": {
+      "version": "6.0.2",
+      "resolved": "https://registry.npmjs.org/glob-parent/-/glob-parent-6.0.2.tgz",
+      "integrity": "sha512-XxwI8EOhVQgWp6iDL+3b0r86f4d6AX6zSU55HfB4ydCEuXLXc5FcYeOu+nnGftS4TEju/11rt4KJPTMgbfmv4A==",
+      "dev": true,
+      "license": "ISC",
+      "dependencies": {
+        "is-glob": "^4.0.3"
+      },
+      "engines": {
+        "node": ">=10.13.0"
+      }
+    },
+    "node_modules/has-flag": {
+      "version": "4.0.0",
+      "resolved": "https://registry.npmjs.org/has-flag/-/has-flag-4.0.0.tgz",
+      "integrity": "sha512-EykJT/Q1KjTWctppgIAgfSO0tKVuZUjhgMr17kqTumMl6Afv3EISleU7qZUzoXDFTAHTDC4NOoG/ZxU3EvlMPQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=8"
+      }
+    },
+    "node_modules/hashery": {
+      "version": "1.5.1",
+      "resolved": "https://registry.npmjs.org/hashery/-/hashery-1.5.1.tgz",
+      "integrity": "sha512-iZyKG96/JwPz1N55vj2Ie2vXbhu440zfUfJvSwEqEbeLluk7NnapfGqa7LH0mOsnDxTF85Mx8/dyR6HfqcbmbQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "hookified": "^1.15.0"
+      },
+      "engines": {
+        "node": ">=20"
+      }
+    },
+    "node_modules/hookified": {
+      "version": "1.15.1",
+      "resolved": "https://registry.npmjs.org/hookified/-/hookified-1.15.1.tgz",
+      "integrity": "sha512-MvG/clsADq1GPM2KGo2nyfaWVyn9naPiXrqIe4jYjXNZQt238kWyOGrsyc/DmRAQ+Re6yeo6yX/yoNCG5KAEVg==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/hosted-git-info": {
+      "version": "10.1.1",
+      "resolved": "https://registry.npmjs.org/hosted-git-info/-/hosted-git-info-10.1.1.tgz",
+      "integrity": "sha512-DeOnSPAvOndYKfw075gt8yZzQ7S2hNztw34zBTfhIzLhmBTswIBg5/y+pqu/VD5cYWm5goAFTusDmUEmKZ0PEQ==",
+      "dev": true,
+      "license": "ISC",
+      "dependencies": {
+        "lru-cache": "^11.1.0"
+      },
+      "engines": {
+        "node": "^22.22.2 || ^24.15.0 || >=26.0.0"
+      }
+    },
+    "node_modules/html-encoding-sniffer": {
+      "version": "7.0.0",
+      "resolved": "https://registry.npmjs.org/html-encoding-sniffer/-/html-encoding-sniffer-7.0.0.tgz",
+      "integrity": "sha512-UikN5yr7xsCDAq87Or5or0PAlD3HJJOKVzM05az588WnpDJ4Ux7a2A53Qi6gofGg2/EtvF/H4hCi/TXfCW4Y6w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@exodus/bytes": "^1.15.1"
+      },
+      "engines": {
+        "node": "^22.13.0 || >=24.0.0"
+      }
+    },
+    "node_modules/htmlparser2": {
+      "version": "12.0.0",
+      "resolved": "https://registry.npmjs.org/htmlparser2/-/htmlparser2-12.0.0.tgz",
+      "integrity": "sha512-Tz7u1i95/g2x2jz81+x0FBVhBhY5aRTvD3tXXdFaljuNdzDLJ8UGNRrTcj2cgQvAg3iW/h77Fz15nLW0L0CrZw==",
+      "dev": true,
+      "funding": [
+        "https://github.com/fb55/htmlparser2?sponsor=1",
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/fb55"
+        }
+      ],
+      "license": "MIT",
+      "dependencies": {
+        "domelementtype": "^3.0.0",
+        "domhandler": "^6.0.0",
+        "domutils": "^4.0.2",
+        "entities": "^8.0.0"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      }
+    },
+    "node_modules/https-proxy-agent": {
+      "version": "9.1.0",
+      "resolved": "https://registry.npmjs.org/https-proxy-agent/-/https-proxy-agent-9.1.0.tgz",
+      "integrity": "sha512-ag87y7cJJ9/3+GxFr8Oy4O5faDsGRGnBGsJj/YjOSsSx/5eadKLYTMPlzuR6obgoCDDm0abAAZitXXQkMOPSpA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "agent-base": "9.0.0",
+        "debug": "^4.3.4",
+        "proxy-agent-negotiate": "1.1.0"
+      },
+      "engines": {
+        "node": ">= 20"
+      }
+    },
+    "node_modules/iconv-lite": {
+      "version": "0.7.3",
+      "resolved": "https://registry.npmjs.org/iconv-lite/-/iconv-lite-0.7.3.tgz",
+      "integrity": "sha512-IKXpvIzjnC9XTAUbVBcMfGS0EPaIXtW6v+zr+RRp+hqULEpo0owZax6wyRwPOJbWbzjYspQwusTsfVr0ifh4uQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "safer-buffer": ">= 2.1.2 < 3.0.0"
+      },
+      "engines": {
+        "node": ">=0.10.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/express"
+      }
+    },
+    "node_modules/ignore": {
+      "version": "7.0.14",
+      "resolved": "https://registry.npmjs.org/ignore/-/ignore-7.0.14.tgz",
+      "integrity": "sha512-wCBiZ77u1tuWde6G/nfOtLaCTYcFDU5yCzARzK10y+rLhzYoL7a7yEemcopcc2Mzow7gZOIjnV2ym1NYmdiJOQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">= 4"
+      }
+    },
+    "node_modules/immutable": {
+      "version": "5.2.1",
+      "resolved": "https://registry.npmjs.org/immutable/-/immutable-5.2.1.tgz",
+      "integrity": "sha512-CgXNM1BhKqpMjFHTyqQSk09OWqzHNJ/U4BdeBgXoBdR2DdgBdOSv131cO1/YMgzopqnka3B/i949UaMLEKUxOA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/import-meta-resolve": {
+      "version": "4.2.0",
+      "resolved": "https://registry.npmjs.org/import-meta-resolve/-/import-meta-resolve-4.2.0.tgz",
+      "integrity": "sha512-Iqv2fzaTQN28s/FwZAoFq0ZSs/7hMAHJVX+w8PZl3cY19Pxk6jFFalxQoIfW2826i/fDLXv8IiEZRIT0lDuWcg==",
+      "dev": true,
+      "license": "MIT",
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/wooorm"
+      }
+    },
+    "node_modules/imurmurhash": {
+      "version": "0.1.4",
+      "resolved": "https://registry.npmjs.org/imurmurhash/-/imurmurhash-0.1.4.tgz",
+      "integrity": "sha512-JmXMZ6wuvDmLiHEml9ykzqO6lwFbof0GG4IkcGaENdCRDDmMVnny7s5HsIgHCbaq0w2MyPhDqkhTUgS2LU2PHA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=0.8.19"
+      }
+    },
+    "node_modules/is-alphabetical": {
+      "version": "2.0.1",
+      "resolved": "https://registry.npmjs.org/is-alphabetical/-/is-alphabetical-2.0.1.tgz",
+      "integrity": "sha512-FWyyY60MeTNyeSRpkM2Iry0G9hpr7/9kD40mD/cGQEuilcZYS4okz8SN2Q6rLCJ8gbCt6fN+rC+6tMGS99LaxQ==",
+      "dev": true,
+      "license": "MIT",
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/wooorm"
+      }
+    },
+    "node_modules/is-alphanumerical": {
+      "version": "2.0.1",
+      "resolved": "https://registry.npmjs.org/is-alphanumerical/-/is-alphanumerical-2.0.1.tgz",
+      "integrity": "sha512-hmbYhX/9MUMF5uh7tOXyK/n0ZvWpad5caBA17GsC6vyuCqaWliRG5K1qS9inmUhEMaOBIW7/whAnSwveW/LtZw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "is-alphabetical": "^2.0.0",
+        "is-decimal": "^2.0.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/wooorm"
+      }
+    },
+    "node_modules/is-decimal": {
+      "version": "2.0.1",
+      "resolved": "https://registry.npmjs.org/is-decimal/-/is-decimal-2.0.1.tgz",
+      "integrity": "sha512-AAB9hiomQs5DXWcRB1rqsxGUstbRroFOPPVAomNk/3XHR5JyEZChOyTWe2oayKnsSsr/kcGqF+z6yuH6HHpN0A==",
+      "dev": true,
+      "license": "MIT",
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/sponsors/wooorm"
+      }
+    },
+    "node_modules/is-extglob": {
+      "version": "2.1.1",
+      "resolved": "https://registry.npmjs.org/is-extglob/-/is-extglob-2.1.1.tgz",
+      "integrity": "sha512-SbKbANkN603Vi4jEZv49LeVJMn4yGwsbzZworEoyEiutsN3nJYdbO36zfhGJ6QEDpOZIFkDtnq5JRxmvl3jsoQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=0.10.0"
+      }
+    },
+    "node_modules/is-fullwidth-code-point": {
+      "version": "5.1.0",
+      "resolved": "https://registry.npmjs.org/is-fullwidth-code-point/-/is-fullwidth-code-point-5.1.0.tgz",
+      "integrity": "sha512-5XHYaSyiqADb4RnZ1Bdad6cPp8Toise4TzEjcOYDHZkTCbKgiUl7WTUCpNWHuxmDt91wnsZBc9xinNzopv3JMQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "get-east-asian-width": "^1.3.1"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/is-glob": {
+      "version": "4.0.3",
+      "resolved": "https://registry.npmjs.org/is-glob/-/is-glob-4.0.3.tgz",
+      "integrity": "sha512-xelSayHH36ZgE7ZWhli7pW34hNbNl8Ojv5KVmkJD4hBdD3th8Tfk9vYasLM+mXWOZhFkgZfxhLSnrwRr4elSSg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "is-extglob": "^2.1.1"
+      },
+      "engines": {
+        "node": ">=0.10.0"
+      }
+    },
+    "node_modules/is-interactive": {
+      "version": "2.0.0",
+      "resolved": "https://registry.npmjs.org/is-interactive/-/is-interactive-2.0.0.tgz",
+      "integrity": "sha512-qP1vozQRI+BMOPcjFzrjXuQvdak2pHNUMZoeG2eRbiSqyvbEf/wQtEOTOX1guk6E3t36RkaqiSt8A/6YElNxLQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=12"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/is-potential-custom-element-name": {
+      "version": "1.0.1",
+      "resolved": "https://registry.npmjs.org/is-potential-custom-element-name/-/is-potential-custom-element-name-1.0.1.tgz",
+      "integrity": "sha512-bCYeRA2rVibKZd+s2625gGnGF/t7DSqDs4dP7CrLA1m7jKWz6pps0LpYLJN8Q64HtmPKJ1hrN3nzPNKFEKOUiQ==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/is-unicode-supported": {
+      "version": "2.1.0",
+      "resolved": "https://registry.npmjs.org/is-unicode-supported/-/is-unicode-supported-2.1.0.tgz",
+      "integrity": "sha512-mE00Gnza5EEB3Ds0HfMyllZzbBrmLOX3vfWoj9A9PEnTfratQ/BcaJOuMhnkhjXvb2+FkY3VuHqtAGpTPmglFQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/isexe": {
+      "version": "2.0.0",
+      "resolved": "https://registry.npmjs.org/isexe/-/isexe-2.0.0.tgz",
+      "integrity": "sha512-RHxMLp9lnKHGHRng9QFhRCMbYAcVpn69smSGcq3f36xjgVVWThj4qqLbTLlq7Ssj8B+fIQ1EuCEGI2lKsyQeIw==",
+      "dev": true,
+      "license": "ISC"
+    },
+    "node_modules/js-tokens": {
+      "version": "10.0.0",
+      "resolved": "https://registry.npmjs.org/js-tokens/-/js-tokens-10.0.0.tgz",
+      "integrity": "sha512-lM/UBzQmfJRo9ABXbPWemivdCW8V2G8FHaHdypQaIy523snUjog0W71ayWXTjiR+ixeMyVHN2XcpnTd/liPg/Q==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/jsdom": {
+      "version": "31.0.1",
+      "resolved": "https://registry.npmjs.org/jsdom/-/jsdom-31.0.1.tgz",
+      "integrity": "sha512-CbhJL8ZQg3eKswxSZth4QO9tW0jPIhmR0vtSXQSbKSfWbwIT6hoRc17wdHIVTQ43KI0mdV5iTJr3281IDgVZ5g==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@exodus/bytes": "^1.16.0",
+        "bcp-47": "^2.1.2",
+        "bcp-47-match": "^2.0.3",
+        "data-urls": "^8.0.0",
+        "decimal.js": "^10.6.0",
+        "html-encoding-sniffer": "^7.0.0",
+        "is-potential-custom-element-name": "^1.0.1",
+        "lru-cache": "^11.5.3",
+        "parse5": "^8.1.0",
+        "parse5-parser-stream": "^8.1.0",
+        "saxes": "^6.0.0",
+        "tough-cookie": "^6.0.2",
+        "undici": "^8.12.3",
+        "w3c-xmlserializer": "^6.0.0",
+        "webidl-conversions": "^8.0.1",
+        "whatwg-mimetype": "^5.0.0",
+        "whatwg-url": "^17.3.0",
+        "xml-name-validator": "^5.0.0"
+      },
+      "engines": {
+        "node": "^22.22.2 || ^24.15.0 || >=26.0.0"
+      },
+      "peerDependencies": {
+        "@napi-rs/canvas": "^1.0.13"
+      },
+      "peerDependenciesMeta": {
+        "@napi-rs/canvas": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/jsesc": {
+      "version": "3.1.0",
+      "resolved": "https://registry.npmjs.org/jsesc/-/jsesc-3.1.0.tgz",
+      "integrity": "sha512-/sM3dO2FOzXjKQhJuo0Q173wf2KOo8t4I8vHy6lF9poUp7bKT0/NHE8fPX23PwfhnykfqnC2xRxOnVw5XuGIaA==",
+      "dev": true,
+      "license": "MIT",
+      "bin": {
+        "jsesc": "bin/jsesc"
+      },
+      "engines": {
+        "node": ">=6"
+      }
+    },
+    "node_modules/json-schema-traverse": {
+      "version": "1.0.0",
+      "resolved": "https://registry.npmjs.org/json-schema-traverse/-/json-schema-traverse-1.0.0.tgz",
+      "integrity": "sha512-NM8/P9n3XjXhIZn1lLhkFaACTOURQXjWhV4BA/RnOv8xvgqtqpAX9IO4mRQxSx1Rlo4tqzeqb0sOlruaOy3dug==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/json-stable-stringify-without-jsonify": {
+      "version": "1.0.1",
+      "resolved": "https://registry.npmjs.org/json-stable-stringify-without-jsonify/-/json-stable-stringify-without-jsonify-1.0.1.tgz",
+      "integrity": "sha512-Bdboy+l7tA3OGW6FjyFHWkP5LuByj1Tk33Ljyq0axyzdk9//JSi2u3fP1QSmd1KNwq6VOKYGlAu87CisVir6Pw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/json5": {
+      "version": "2.2.3",
+      "resolved": "https://registry.npmjs.org/json5/-/json5-2.2.3.tgz",
+      "integrity": "sha512-XmOWe7eyHYH14cLdVPoyg+GOH3rYX++KpzrylJwSW98t3Nk+U8XOl8FWKOgwtzdb8lXGf6zYwDUzeHMWfxasyg==",
+      "dev": true,
+      "license": "MIT",
+      "bin": {
+        "json5": "lib/cli.js"
+      },
+      "engines": {
+        "node": ">=6"
+      }
+    },
+    "node_modules/jsonc-parser": {
+      "version": "3.3.1",
+      "resolved": "https://registry.npmjs.org/jsonc-parser/-/jsonc-parser-3.3.1.tgz",
+      "integrity": "sha512-HUgH65KyejrUFPvHFPbqOY0rsFip3Bo5wb4ngvdi1EpCYWUQDC5V+Y7mZws+DLkr4M//zQJoanu1SP+87Dv1oQ==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/keyv": {
+      "version": "5.6.0",
+      "resolved": "https://registry.npmjs.org/keyv/-/keyv-5.6.0.tgz",
+      "integrity": "sha512-CYDD3SOtsHtyXeEORYRx2qBtpDJFjRTGXUtmNEMGyzYOKj1TE3tycdlho7kA1Ufx9OYWZzg52QFBGALTirzDSw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@keyv/serialize": "^1.1.1"
+      }
+    },
+    "node_modules/levn": {
+      "version": "0.4.1",
+      "resolved": "https://registry.npmjs.org/levn/-/levn-0.4.1.tgz",
+      "integrity": "sha512-+bT2uH4E5LGE7h/n3evcS/sQlJXCpIp6ym8OWJ5eV6+67Dsql/LaaT7qJBAt2rzfoa/5QBGBhxDix1dMt2kQKQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "prelude-ls": "^1.2.1",
+        "type-check": "~0.4.0"
+      },
+      "engines": {
+        "node": ">= 0.8.0"
+      }
+    },
+    "node_modules/lightningcss": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss/-/lightningcss-1.33.0.tgz",
+      "integrity": "sha512-WkUDrojuJs0xkgGf2udWxa3yGBRxPtxUkB79i6aCZLRgc7PM8fZe9TosfPDcvEpQZbuFASnHYmRLBLUbmLOIIA==",
+      "dev": true,
+      "license": "MPL-2.0",
+      "dependencies": {
+        "detect-libc": "^2.0.3"
+      },
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      },
+      "optionalDependencies": {
+        "lightningcss-android-arm64": "1.33.0",
+        "lightningcss-darwin-arm64": "1.33.0",
+        "lightningcss-darwin-x64": "1.33.0",
+        "lightningcss-freebsd-x64": "1.33.0",
+        "lightningcss-linux-arm-gnueabihf": "1.33.0",
+        "lightningcss-linux-arm64-gnu": "1.33.0",
+        "lightningcss-linux-arm64-musl": "1.33.0",
+        "lightningcss-linux-x64-gnu": "1.33.0",
+        "lightningcss-linux-x64-musl": "1.33.0",
+        "lightningcss-win32-arm64-msvc": "1.33.0",
+        "lightningcss-win32-x64-msvc": "1.33.0"
+      }
+    },
+    "node_modules/lightningcss-android-arm64": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-android-arm64/-/lightningcss-android-arm64-1.33.0.tgz",
+      "integrity": "sha512-gEpRTalKdosp4Bb8qWtc2iOgE5SeIHlpS1up9bFq2wAyYhl1UdTObYiHe98zEM9SQvSoqQZ1IQD0JNpg3Ml5pg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-darwin-arm64": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-darwin-arm64/-/lightningcss-darwin-arm64-1.33.0.tgz",
+      "integrity": "sha512-Sciaz8eenNTKn9b3t7+xr0ipTp9YxKQY4npwQ3mrRuL0BAVHBLyZxofhaKBAVtzmtRZ/zTyo0/to4B1uWG/Djg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-darwin-x64": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-darwin-x64/-/lightningcss-darwin-x64-1.33.0.tgz",
+      "integrity": "sha512-Z5UPAxzrjlWNNyGy6i65cJzzvgJ5D3T6wMvs+gWpY9d7qRhANrxqAp6LhxIgZhWEw18RfJTGcRxjuLIBr+m8XQ==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-freebsd-x64": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-freebsd-x64/-/lightningcss-freebsd-x64-1.33.0.tgz",
+      "integrity": "sha512-QQM/Ti/hQajJwCY+RiWuCZ9sdtI/XQk7nDK5vC8kkdwixezOlDgvDx7+RT+QjK6FcFT4MpsuoBnHIo/O3StRRg==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "freebsd"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-linux-arm-gnueabihf": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-linux-arm-gnueabihf/-/lightningcss-linux-arm-gnueabihf-1.33.0.tgz",
+      "integrity": "sha512-N7FVBe6iS24MlM6R/4RBTxGhQheZGs7tiQ9U32UtF75NzP5Q7xWPRqLBCKxlRQRk3rY1jCIPLzx7WzOhuUIRLQ==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-linux-arm64-gnu": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-linux-arm64-gnu/-/lightningcss-linux-arm64-gnu-1.33.0.tgz",
+      "integrity": "sha512-j2v/itmy4HlNxlc6voKXYgBqNi0Ng2LShg4z7GufpEgs05P+2suBVyi9I6YHq5uoVFx9ETin3eCEhLVyXGQnKg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-linux-arm64-musl": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-linux-arm64-musl/-/lightningcss-linux-arm64-musl-1.33.0.tgz",
+      "integrity": "sha512-yiO5ROMuYQgXbC60yjZU5CYSFZGKXL0HFATXt9mHJn1+zW55oCtMI9NfcVhYLMFDL7gV7oBPon/EmMMGg2OvtQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-linux-x64-gnu": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-linux-x64-gnu/-/lightningcss-linux-x64-gnu-1.33.0.tgz",
+      "integrity": "sha512-ar+Ju7LmcN0Jo4FpL4hpFybwNG9/3A/Br5KW2n2jyODg3MEZXaDYADdemoNS+BDNfMgKvylJLj4S5tyRActuAg==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-linux-x64-musl": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-linux-x64-musl/-/lightningcss-linux-x64-musl-1.33.0.tgz",
+      "integrity": "sha512-RYiYbkokw0trfKqqzfF55lginwEPrD3OJDfTuJzFs1MK6iFnDenaz1fqLLtX4ITG3OktJQXOeTaw1awrBAlZPw==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-win32-arm64-msvc": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-win32-arm64-msvc/-/lightningcss-win32-arm64-msvc-1.33.0.tgz",
+      "integrity": "sha512-1K+MPfLSFVpphzpdbfkhlWk6wBrTObBzS2T6db10PNOZgR9GoVsAWzwNyuhUYYbTp23j+4RrncfujZ4uAzXvwA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/lightningcss-win32-x64-msvc": {
+      "version": "1.33.0",
+      "resolved": "https://registry.npmjs.org/lightningcss-win32-x64-msvc/-/lightningcss-win32-x64-msvc-1.33.0.tgz",
+      "integrity": "sha512-OlEICDx/Xl0FqSp4bry8zFnCvGpig3Gl4gCquvYwHuqJKEC1+n9NgDniFvqHGmMv1ZkqDJrDqKKSykTDX+ehuA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MPL-2.0",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">= 12.0.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/parcel"
+      }
+    },
+    "node_modules/listr2": {
+      "version": "11.1.0",
+      "resolved": "https://registry.npmjs.org/listr2/-/listr2-11.1.0.tgz",
+      "integrity": "sha512-xsuczF6mWkEo/E80QHaEokQzKmTy7m80KcLRnkUt9wrcePres2w7dbQi5zOsWtDUg8Dac4gPFyu4EJ/IvKwTOg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "cli-truncate": "^6.1.1",
+        "log-update": "^8.0.0",
+        "wrap-ansi": "^10.0.1"
+      },
+      "engines": {
+        "node": ">=22.13.0"
+      }
+    },
+    "node_modules/lmdb": {
+      "version": "3.5.6",
+      "resolved": "https://registry.npmjs.org/lmdb/-/lmdb-3.5.6.tgz",
+      "integrity": "sha512-j3uE8ReKNyUWDjhfEFSJqE/1DLtfTR5Z8yFzVHvBjAk37wNg7HdScjcv8ttPHRvrdgPQMPWxFFI0SsdBzI5lBw==",
+      "dev": true,
+      "hasInstallScript": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "@harperfast/extended-iterable": "^1.0.3",
+        "msgpackr": "^1.11.2",
+        "node-addon-api": "^6.1.0",
+        "node-gyp-build-optional-packages": "5.2.2",
+        "ordered-binary": "^1.5.3",
+        "weak-lru-cache": "^1.2.2"
+      },
+      "bin": {
+        "download-lmdb-prebuilds": "bin/download-prebuilds.js"
+      },
+      "optionalDependencies": {
+        "@lmdb/lmdb-darwin-arm64": "3.5.6",
+        "@lmdb/lmdb-darwin-x64": "3.5.6",
+        "@lmdb/lmdb-linux-arm": "3.5.6",
+        "@lmdb/lmdb-linux-arm64": "3.5.6",
+        "@lmdb/lmdb-linux-x64": "3.5.6",
+        "@lmdb/lmdb-win32-arm64": "3.5.6",
+        "@lmdb/lmdb-win32-x64": "3.5.6"
+      }
+    },
+    "node_modules/lmdb/node_modules/node-addon-api": {
+      "version": "6.1.0",
+      "resolved": "https://registry.npmjs.org/node-addon-api/-/node-addon-api-6.1.0.tgz",
+      "integrity": "sha512-+eawOlIgy680F0kBzPUNFhMZGtJ1YmqM6l4+Crf4IkImjYrO/mqPwRMh352g23uIaQKFItcQ64I7KMaJxHgAVA==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true
+    },
+    "node_modules/locate-path": {
+      "version": "6.0.0",
+      "resolved": "https://registry.npmjs.org/locate-path/-/locate-path-6.0.0.tgz",
+      "integrity": "sha512-iPZK6eYjbxRu3uB4/WZ3EsEIMJFMqAoopl3R+zuq0UjcAm/MO6KCweDgPfP3elTztoKP3KtnVHxTn2NHBSDVUw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "p-locate": "^5.0.0"
+      },
+      "engines": {
+        "node": ">=10"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/log-symbols": {
+      "version": "7.0.1",
+      "resolved": "https://registry.npmjs.org/log-symbols/-/log-symbols-7.0.1.tgz",
+      "integrity": "sha512-ja1E3yCr9i/0hmBVaM0bfwDjnGy8I/s6PP4DFp+yP+a+mrHO4Rm7DtmnqROTUkHIkqffC84YY7AeqX6oFk0WFg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "is-unicode-supported": "^2.0.0",
+        "yoctocolors": "^2.1.1"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/log-update": {
+      "version": "8.0.0",
+      "resolved": "https://registry.npmjs.org/log-update/-/log-update-8.0.0.tgz",
+      "integrity": "sha512-lddSgOt3bPASrylL54ZSpy8nBHns+vBVSoILlVOx+dei300pnLRN958rj/EdlVLKuWlSESU3qdnDZdAI7FXYGg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ansi-escapes": "^7.3.0",
+        "cli-cursor": "^5.0.0",
+        "slice-ansi": "^9.0.0",
+        "string-width": "^8.2.0",
+        "strip-ansi": "^7.2.0",
+        "wrap-ansi": "^10.0.0"
+      },
+      "engines": {
+        "node": ">=22"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/log-update/node_modules/ansi-styles": {
+      "version": "6.2.3",
+      "resolved": "https://registry.npmjs.org/ansi-styles/-/ansi-styles-6.2.3.tgz",
+      "integrity": "sha512-4Dj6M28JB+oAH8kFkTLUo+a2jwOFkuqb3yucU0CANcRRUbxS0cP0nZYCGjcc3BNXwRIsUVmDGgzawme7zvJHvg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=12"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/ansi-styles?sponsor=1"
+      }
+    },
+    "node_modules/log-update/node_modules/slice-ansi": {
+      "version": "9.0.1",
+      "resolved": "https://registry.npmjs.org/slice-ansi/-/slice-ansi-9.0.1.tgz",
+      "integrity": "sha512-aBY19bn/XA+hKOKX0qL7Z0UfdBsbQvc9hn993U8ALUjzxCvDcuZqLoRXjGJrUARWAlwMnsRVD9sw2AFNOYvalA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ansi-styles": "^6.2.3",
+        "is-fullwidth-code-point": "^5.1.0"
+      },
+      "engines": {
+        "node": ">=22"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/slice-ansi?sponsor=1"
+      }
+    },
+    "node_modules/lru-cache": {
+      "version": "11.5.3",
+      "resolved": "https://registry.npmjs.org/lru-cache/-/lru-cache-11.5.3.tgz",
+      "integrity": "sha512-U4N8FgzmWxc8k1VH8Kr6lQg18U7Fjvby6wXHVRX/ZZ7IwWbRMgrRbP0Wrb5q5NVinryp4SQampHKdvtecItxUg==",
+      "dev": true,
+      "license": "BlueOak-1.0.0",
+      "engines": {
+        "node": "20 || >=22"
+      }
+    },
+    "node_modules/magic-string": {
+      "version": "1.4.1",
+      "resolved": "https://registry.npmjs.org/magic-string/-/magic-string-1.4.1.tgz",
+      "integrity": "sha512-8lyCu36ErXR0J9uaGKlKQoiLZKmtI63YGLE8G2o9jyRPdr4X47LusSOwgOJOzcVtp81fTAAjxR7BwKz682Jhow==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@jridgewell/sourcemap-codec": "^1.6.0"
+      }
+    },
+    "node_modules/mimic-function": {
+      "version": "5.0.1",
+      "resolved": "https://registry.npmjs.org/mimic-function/-/mimic-function-5.0.1.tgz",
+      "integrity": "sha512-VP79XUPxV2CigYP3jWwAUFSku2aKqBH7uTAapFWCBqutsbmDo96KY5o8uh6U+/YSIn5OxJnXp73beVkpqMIGhA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/minimatch": {
+      "version": "11.0.9",
+      "resolved": "https://registry.npmjs.org/minimatch/-/minimatch-11.0.9.tgz",
+      "integrity": "sha512-KCFkfyjqerNlSstjlhIGNXIKZGA/6O4V4RlhZ+Dsr621SPPw0mzlypE9D9ZOoPiVefHID+j7/XuMMlqfD/F60Q==",
+      "dev": true,
+      "license": "BlueOak-1.0.0",
+      "dependencies": {
+        "@isaacs/nonrecursive-glob-match": "^1.1.0",
+        "brace-expansion": "^5.0.12"
+      },
+      "engines": {
+        "node": "20 || >=22"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/isaacs"
+      }
+    },
+    "node_modules/mrmime": {
+      "version": "2.0.1",
+      "resolved": "https://registry.npmjs.org/mrmime/-/mrmime-2.0.1.tgz",
+      "integrity": "sha512-Y3wQdFg2Va6etvQ5I82yUhGdsKrcYox6p7FfL1LbK2J4V01F9TGlepTIhnK24t7koZibmg82KGglhA1XK5IsLQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=10"
+      }
+    },
+    "node_modules/ms": {
+      "version": "2.1.3",
+      "resolved": "https://registry.npmjs.org/ms/-/ms-2.1.3.tgz",
+      "integrity": "sha512-6FlzubTLZG3J2a/NVCAleEhjzq5oxgHyaCU9yYXvcLsvoVaHJq/s5xXI6/XXP6tz7R9xAOtHnSO/tXtF3WRTlA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/msgpackr": {
+      "version": "1.12.1",
+      "resolved": "https://registry.npmjs.org/msgpackr/-/msgpackr-1.12.1.tgz",
+      "integrity": "sha512-4EUH9tQHnMmEgzW/MdAP0KIfa1T9AF+htl0ffe2n5vb2EKn9y2co8ccpgWko6S52Jy1PQZKwRnx5/KkYjtd9MQ==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "optionalDependencies": {
+        "msgpackr-extract": "^3.0.2"
+      }
+    },
+    "node_modules/msgpackr-extract": {
+      "version": "3.0.7",
+      "resolved": "https://registry.npmjs.org/msgpackr-extract/-/msgpackr-extract-3.0.7.tgz",
+      "integrity": "sha512-/dOQboWnkR1cjm88XyH/cGSivECGgyQu3814+bNUAq5wACQC8Ya/CViB9WApvWJ5Hya/JJQQmUeBFOZj8MLjGA==",
+      "dev": true,
+      "hasInstallScript": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "node-gyp-build-optional-packages": "5.2.2"
+      },
+      "bin": {
+        "download-msgpackr-prebuilds": "bin/download-prebuilds.js"
+      },
+      "optionalDependencies": {
+        "@msgpackr-extract/msgpackr-extract-darwin-arm64": "3.0.7",
+        "@msgpackr-extract/msgpackr-extract-darwin-x64": "3.0.7",
+        "@msgpackr-extract/msgpackr-extract-linux-arm": "3.0.7",
+        "@msgpackr-extract/msgpackr-extract-linux-arm64": "3.0.7",
+        "@msgpackr-extract/msgpackr-extract-linux-x64": "3.0.7",
+        "@msgpackr-extract/msgpackr-extract-win32-x64": "3.0.7"
+      }
+    },
+    "node_modules/mute-stream": {
+      "version": "3.0.0",
+      "resolved": "https://registry.npmjs.org/mute-stream/-/mute-stream-3.0.0.tgz",
+      "integrity": "sha512-dkEJPVvun4FryqBmZ5KhDo0K9iDXAwn08tMLDinNdRBNPcYEDiWYysLcc6k3mjTMlbP9KyylvRpd4wFtwrT9rw==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": "^20.17.0 || >=22.9.0"
+      }
+    },
+    "node_modules/nanoid": {
+      "version": "3.3.20",
+      "resolved": "https://registry.npmjs.org/nanoid/-/nanoid-3.3.20.tgz",
+      "integrity": "sha512-uKdg2G3GNCKQn9byYOpxbGqrT2fGO5KRt5J/8b3pok8rT6qxGWF6hxMyJiEYtAf+FVyYuD9hRaDqX5uPFYJ4ZQ==",
+      "dev": true,
+      "funding": [
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/ai"
+        }
+      ],
+      "license": "MIT",
+      "bin": {
+        "nanoid": "bin/nanoid.cjs"
+      },
+      "engines": {
+        "node": "^10 || ^12 || ^13.7 || ^14 || >=15.0.1"
+      }
+    },
+    "node_modules/natural-compare": {
+      "version": "1.4.0",
+      "resolved": "https://registry.npmjs.org/natural-compare/-/natural-compare-1.4.0.tgz",
+      "integrity": "sha512-OWND8ei3VtNC9h7V60qff3SVobHr996CTwgxubgyQYEpg290h9J0buyECNNJexkFm5sOajh5G116RYA1c8ZMSw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/node-addon-api": {
+      "version": "7.1.1",
+      "resolved": "https://registry.npmjs.org/node-addon-api/-/node-addon-api-7.1.1.tgz",
+      "integrity": "sha512-5m3bsyrjFWE1xf7nz7YXdN4udnVtXK6/Yfgn5qnahL6bCkf2yKt4k3nuTKAtT4r3IG8JNR2ncsIMdZuAzJjHQQ==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/node-gyp-build-optional-packages": {
+      "version": "5.2.2",
+      "resolved": "https://registry.npmjs.org/node-gyp-build-optional-packages/-/node-gyp-build-optional-packages-5.2.2.tgz",
+      "integrity": "sha512-s+w+rBWnpTMwSFbaE0UXsRlg7hU4FjekKU4eyAih5T8nJuNZT1nNsskXpxmeqSK9UzkBl6UgRlnKc8hz8IEqOw==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "detect-libc": "^2.0.1"
+      },
+      "bin": {
+        "node-gyp-build-optional-packages": "bin.js",
+        "node-gyp-build-optional-packages-optional": "optional.js",
+        "node-gyp-build-optional-packages-test": "build-test.js"
+      }
+    },
+    "node_modules/node-releases": {
+      "version": "2.0.65",
+      "resolved": "https://registry.npmjs.org/node-releases/-/node-releases-2.0.65.tgz",
+      "integrity": "sha512-PfvofsGQ+MiOQIPkX9fU8ELUWmy5zL74CdQaph/ismKszfFkfwXaw0cGiwbwym2hT9k5+mdyl8O5WQ1MD8EHmA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/npm-package-arg": {
+      "version": "14.0.0",
+      "resolved": "https://registry.npmjs.org/npm-package-arg/-/npm-package-arg-14.0.0.tgz",
+      "integrity": "sha512-69XQh3k+dtGa1p+7RaR57IuG3rCko96xr/nUfN4yDYBXbTYICiWcOpsFKLN2GtGE9cyIljE+f1exnaYt9MvM+Q==",
+      "dev": true,
+      "license": "ISC",
+      "dependencies": {
+        "hosted-git-info": "^10.1.0",
+        "proc-log": "^7.0.0",
+        "semver": "^7.3.5",
+        "validate-npm-package-name": "^8.0.0"
+      },
+      "engines": {
+        "node": "^22.22.2 || ^24.15.0 || >=26.0.0"
+      }
+    },
+    "node_modules/nth-check": {
+      "version": "3.0.1",
+      "resolved": "https://registry.npmjs.org/nth-check/-/nth-check-3.0.1.tgz",
+      "integrity": "sha512-GX0gsdbGVCgnRgbeGaubfjpBXyYRWOOCVeYh08bSQvDZqxz5ndXs1OTfAt/h36G1xvI94YIspsI0sVFqAV9+RQ==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "dependencies": {
+        "boolbase": "^2.0.0"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "type": "github",
+        "url": "https://github.com/fb55/nth-check?sponsor=1"
+      }
+    },
+    "node_modules/obug": {
+      "version": "2.2.1",
+      "resolved": "https://registry.npmjs.org/obug/-/obug-2.2.1.tgz",
+      "integrity": "sha512-XrsrhT5sybtKI6wakr2SPOlGZWWYbUXZ7a0jT8/QOeAPau+1X/bSegNe5YR75oJmEZQbKningirmGOEJCIk61Q==",
+      "dev": true,
+      "funding": [
+        "https://github.com/sponsors/sxzz",
+        "https://opencollective.com/debug"
+      ],
+      "license": "MIT",
+      "engines": {
+        "node": ">=12.20.0"
+      }
+    },
+    "node_modules/onetime": {
+      "version": "7.0.0",
+      "resolved": "https://registry.npmjs.org/onetime/-/onetime-7.0.0.tgz",
+      "integrity": "sha512-VXJjc87FScF88uafS3JllDgvAm+c/Slfz06lorj2uAY34rlUu0Nt+v8wreiImcrgAjjIHp1rXpTDlLOGw29WwQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "mimic-function": "^5.0.0"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/optionator": {
+      "version": "0.9.4",
+      "resolved": "https://registry.npmjs.org/optionator/-/optionator-0.9.4.tgz",
+      "integrity": "sha512-6IpQ7mKUxRcZNLIObR0hz7lxsapSSIYNZJwXPGeF0mTVqGKFIXj1DQcMoT22S3ROcLyY/rz0PWaWZ9ayWmad9g==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "deep-is": "^0.1.3",
+        "fast-levenshtein": "^2.0.6",
+        "levn": "^0.4.1",
+        "prelude-ls": "^1.2.1",
+        "type-check": "^0.4.0",
+        "word-wrap": "^1.2.5"
+      },
+      "engines": {
+        "node": ">= 0.8.0"
+      }
+    },
+    "node_modules/ora": {
+      "version": "9.4.1",
+      "resolved": "https://registry.npmjs.org/ora/-/ora-9.4.1.tgz",
+      "integrity": "sha512-6VlU9MLXbjVQD04AZCMX28hVtA5bUoadvUqO76MUCVA0ilwJbMiHsITRPfyVm6p/BC0Av/BXMujx39WCe1LEqw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "chalk": "^5.6.2",
+        "cli-cursor": "^5.0.0",
+        "cli-spinners": "^3.2.0",
+        "is-interactive": "^2.0.0",
+        "is-unicode-supported": "^2.1.0",
+        "log-symbols": "^7.0.1",
+        "stdin-discarder": "^0.3.2",
+        "string-width": "^8.1.0"
+      },
+      "engines": {
+        "node": ">=20"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/ordered-binary": {
+      "version": "1.6.3",
+      "resolved": "https://registry.npmjs.org/ordered-binary/-/ordered-binary-1.6.3.tgz",
+      "integrity": "sha512-Bc8LnA2x4ZHRQ9LjCm/NOdD3+CTQPhGNu8m7/6+ERtiB6Bb/fn7nCySwcmAC+5WCqwelpSAQgo1VX9BGpsC0tQ==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true
+    },
+    "node_modules/oxc-parser": {
+      "version": "0.156.0",
+      "resolved": "https://registry.npmjs.org/oxc-parser/-/oxc-parser-0.156.0.tgz",
+      "integrity": "sha512-7JhjgOfZjrIFJH5TlHrpRua864Si5GvwrPr5+eIRCY2sszhKXo6pyhP0HQKOGTtfO4UowwZ72XTGba0+lZphOQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@oxc-project/types": "^0.156.0"
+      },
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/oxc-project"
+      },
+      "optionalDependencies": {
+        "@oxc-parser/binding-android-arm-eabi": "0.156.0",
+        "@oxc-parser/binding-android-arm64": "0.156.0",
+        "@oxc-parser/binding-darwin-arm64": "0.156.0",
+        "@oxc-parser/binding-darwin-x64": "0.156.0",
+        "@oxc-parser/binding-freebsd-x64": "0.156.0",
+        "@oxc-parser/binding-linux-arm-gnueabihf": "0.156.0",
+        "@oxc-parser/binding-linux-arm-musleabihf": "0.156.0",
+        "@oxc-parser/binding-linux-arm64-gnu": "0.156.0",
+        "@oxc-parser/binding-linux-arm64-musl": "0.156.0",
+        "@oxc-parser/binding-linux-ppc64-gnu": "0.156.0",
+        "@oxc-parser/binding-linux-riscv64-gnu": "0.156.0",
+        "@oxc-parser/binding-linux-riscv64-musl": "0.156.0",
+        "@oxc-parser/binding-linux-s390x-gnu": "0.156.0",
+        "@oxc-parser/binding-linux-x64-gnu": "0.156.0",
+        "@oxc-parser/binding-linux-x64-musl": "0.156.0",
+        "@oxc-parser/binding-openharmony-arm64": "0.156.0",
+        "@oxc-parser/binding-win32-arm64-msvc": "0.156.0",
+        "@oxc-parser/binding-win32-ia32-msvc": "0.156.0",
+        "@oxc-parser/binding-win32-x64-msvc": "0.156.0"
+      }
+    },
+    "node_modules/p-limit": {
+      "version": "3.1.0",
+      "resolved": "https://registry.npmjs.org/p-limit/-/p-limit-3.1.0.tgz",
+      "integrity": "sha512-TYOanM3wGwNGsZN2cVTYPArw454xnXj5qmWF1bEoAc4+cU/ol7GVh7odevjp1FNHduHc3KZMcFduxU5Xc6uJRQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "yocto-queue": "^0.1.0"
+      },
+      "engines": {
+        "node": ">=10"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/p-locate": {
+      "version": "5.0.0",
+      "resolved": "https://registry.npmjs.org/p-locate/-/p-locate-5.0.0.tgz",
+      "integrity": "sha512-LaNjtRWUBY++zB5nE/NwcaoMylSPk+S+ZHNB1TzdbMJMny6dynpAGt7X/tl/QYq3TIeE6nxHppbo2LGymrG5Pw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "p-limit": "^3.0.2"
+      },
+      "engines": {
+        "node": ">=10"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/parse5": {
+      "version": "8.1.1",
+      "resolved": "https://registry.npmjs.org/parse5/-/parse5-8.1.1.tgz",
+      "integrity": "sha512-EcR/6WDcU7b2N3vQSxKALCk9lXGtUMQxXio008OEMBE0kavu/7JLfBEeFPzi43nMqVDSbEn3QCK+BMCc9zO//w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "entities": "^9.0.0"
+      },
+      "funding": {
+        "url": "https://github.com/inikulin/parse5?sponsor=1"
+      }
+    },
+    "node_modules/parse5-html-rewriting-stream": {
+      "version": "8.0.1",
+      "resolved": "https://registry.npmjs.org/parse5-html-rewriting-stream/-/parse5-html-rewriting-stream-8.0.1.tgz",
+      "integrity": "sha512-NaRku2aMpUN1Sh1Gyk1KWUh2A7EJx2c6qYzvwsPtqhoHoaURshdrceYK3LunVCm3WHhm6FS7Vcczbvdh3/UIVw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "entities": "^8.0.0",
+        "parse5": "^8.0.0",
+        "parse5-sax-parser": "^8.0.0"
+      },
+      "funding": {
+        "url": "https://github.com/inikulin/parse5?sponsor=1"
+      }
+    },
+    "node_modules/parse5-parser-stream": {
+      "version": "8.1.1",
+      "resolved": "https://registry.npmjs.org/parse5-parser-stream/-/parse5-parser-stream-8.1.1.tgz",
+      "integrity": "sha512-hMcVbbUJcQmP8rURWUdYrT1flRiBiBVjq/RYGguJpDUgIXSqdYKlE0CxthmdMWoSlBAuL5bUBa73g0pttSy7Hw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "parse5": "^8.1.1"
+      },
+      "funding": {
+        "url": "https://github.com/inikulin/parse5?sponsor=1"
+      }
+    },
+    "node_modules/parse5-sax-parser": {
+      "version": "8.0.1",
+      "resolved": "https://registry.npmjs.org/parse5-sax-parser/-/parse5-sax-parser-8.0.1.tgz",
+      "integrity": "sha512-6eHc4FeWwv8uBX1yMZ8Vl5zcT61k8EpK/rgRwNl/BLY4pOkUqXI1RIwGSIvxyBXzl5TGj4TvIQBJGwTU4P+ddg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "parse5": "^8.1.1"
+      },
+      "funding": {
+        "url": "https://github.com/inikulin/parse5?sponsor=1"
+      }
+    },
+    "node_modules/parse5/node_modules/entities": {
+      "version": "9.0.0",
+      "resolved": "https://registry.npmjs.org/entities/-/entities-9.0.0.tgz",
+      "integrity": "sha512-oJFNDJg3kTPwAD1cNn2+WmUq4wFoo09npc3Ydf1D7ED4smRiWrsKnaLxykrTWgyGEcusc87P5dxlAleol9kpkg==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "funding": {
+        "url": "https://github.com/fb55/entities?sponsor=1"
+      }
+    },
+    "node_modules/path-exists": {
+      "version": "4.0.0",
+      "resolved": "https://registry.npmjs.org/path-exists/-/path-exists-4.0.0.tgz",
+      "integrity": "sha512-ak9Qy5Q7jYb2Wwcey5Fpvg2KoAc/ZIhLSLOSBmRmygPsGwkVVt0fZa0qrtMz+m6tJTAHfZQ8FnmB4MG4LWy7/w==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=8"
+      }
+    },
+    "node_modules/path-key": {
+      "version": "3.1.1",
+      "resolved": "https://registry.npmjs.org/path-key/-/path-key-3.1.1.tgz",
+      "integrity": "sha512-ojmeN0qd+y0jszEtoY48r0Peq5dwMEkIlCOu6Q5f41lfkswXuKtYrhgoTpLnyIcHm24Uhqx+5Tqm2InSwLhE6Q==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=8"
+      }
+    },
+    "node_modules/picocolors": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/picocolors/-/picocolors-1.1.1.tgz",
+      "integrity": "sha512-xceH2snhtb5M9liqDsmEw56le376mTZkEX/jEb/RxNFyegNul7eNslCXP9FDj/Lcu0X8KEyMceP2ntpaHrDEVA==",
+      "dev": true,
+      "license": "ISC"
+    },
+    "node_modules/picomatch": {
+      "version": "4.0.7",
+      "resolved": "https://registry.npmjs.org/picomatch/-/picomatch-4.0.7.tgz",
+      "integrity": "sha512-qcJu88Q2IWqJsDD529JKMdwGm/dvInW4HvQnRwiH9JtihJvzGOscDtHE3x1pBKeUOTysQ8kVmLnJ2kJu7yhcGA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=12"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/jonschlinkert"
+      }
+    },
+    "node_modules/piscina": {
+      "version": "5.3.2",
+      "resolved": "https://registry.npmjs.org/piscina/-/piscina-5.3.2.tgz",
+      "integrity": "sha512-vv7l/mM7B9WgrhDaudIqv1x6v4LOBRYYmpWGdWushhpbCmVHp11sUB2v4hj1CAeTGXVxuZFz6xOU1RalAiPKfQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=20.x"
+      },
+      "optionalDependencies": {
+        "@napi-rs/nice": "^1.0.4"
+      }
+    },
+    "node_modules/postcss": {
+      "version": "8.5.33",
+      "resolved": "https://registry.npmjs.org/postcss/-/postcss-8.5.33.tgz",
+      "integrity": "sha512-RVHEU9/Pp1Fnjr/MpAJsZoADukCKhfIi15OunEYiGktIkYLkPVvC1sioWolGDS7XByMTx9m/IGbro0Js13zhnQ==",
+      "dev": true,
+      "funding": [
+        {
+          "type": "opencollective",
+          "url": "https://opencollective.com/postcss/"
+        },
+        {
+          "type": "tidelift",
+          "url": "https://tidelift.com/funding/github/npm/postcss"
+        },
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/ai"
+        }
+      ],
+      "license": "MIT",
+      "dependencies": {
+        "nanoid": "^3.3.20",
+        "picocolors": "^1.1.1",
+        "source-map-js": "^1.2.2"
+      },
+      "engines": {
+        "node": "^10 || ^12 || >=14"
+      }
+    },
+    "node_modules/postcss-media-query-parser": {
+      "version": "0.2.3",
+      "resolved": "https://registry.npmjs.org/postcss-media-query-parser/-/postcss-media-query-parser-0.2.3.tgz",
+      "integrity": "sha512-3sOlxmbKcSHMjlUXQZKQ06jOswE7oVkXPxmZdoB1r5l0q6gTFTQSHxNxOrCccElbW7dxNytifNEo8qidX2Vsig==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/postcss-safe-parser": {
+      "version": "7.1.0",
+      "resolved": "https://registry.npmjs.org/postcss-safe-parser/-/postcss-safe-parser-7.1.0.tgz",
+      "integrity": "sha512-1WzZxRLaAFwEh6Do+zyGpjWV3nGJNxxhuh7Ubu/q1ICImMgZJnLwhoaEpRbG4pJppp2Y1ncL9ffA2f+LhrefQg==",
+      "dev": true,
+      "funding": [
+        {
+          "type": "opencollective",
+          "url": "https://opencollective.com/postcss/"
+        },
+        {
+          "type": "tidelift",
+          "url": "https://tidelift.com/funding/github/npm/postcss-safe-parser"
+        },
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/ai"
+        }
+      ],
+      "license": "MIT",
+      "engines": {
+        "node": ">=18.0"
+      },
+      "peerDependencies": {
+        "postcss": "^8.4.31"
+      }
+    },
+    "node_modules/prelude-ls": {
+      "version": "1.2.1",
+      "resolved": "https://registry.npmjs.org/prelude-ls/-/prelude-ls-1.2.1.tgz",
+      "integrity": "sha512-vkcDPrRZo1QZLbn5RLGPpg/WmIQ65qoWWhcGKf/b5eplkkarX0m9z8ppCat4mlOqUsWpyNuYgO3VRyrYHSzX5g==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">= 0.8.0"
+      }
+    },
+    "node_modules/proc-log": {
+      "version": "7.0.0",
+      "resolved": "https://registry.npmjs.org/proc-log/-/proc-log-7.0.0.tgz",
+      "integrity": "sha512-FYgfaA69XZ93zaXLoMNQ+ViDXGGBgR8aLh03txzcFhV+9xOXx7+8DLCULrKKpR9+GsH9ZfHm82aSUPpozX0Ztg==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": "^22.22.2 || ^24.15.0 || >=26.0.0"
+      }
+    },
+    "node_modules/proxy-agent-negotiate": {
+      "version": "1.1.0",
+      "resolved": "https://registry.npmjs.org/proxy-agent-negotiate/-/proxy-agent-negotiate-1.1.0.tgz",
+      "integrity": "sha512-N8IBcM3UgCVzz2L2Lqv8DVntDnnC8/hiV4nEDUPkqq72TPUgYWjQc+bdZlBPZK9LzPAvOY//gAt0S0DApoOXWQ==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">= 20"
+      },
+      "peerDependencies": {
+        "kerberos": "^2.0.0"
+      },
+      "peerDependenciesMeta": {
+        "kerberos": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/punycode": {
+      "version": "2.3.1",
+      "resolved": "https://registry.npmjs.org/punycode/-/punycode-2.3.1.tgz",
+      "integrity": "sha512-vYt7UD1U9Wg6138shLtLOvdAu+8DsC/ilFtEVHcH+wydcSpNE20AfSOduf6MkRFahL5FY7X1oU7nKVZFtfq8Fg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=6"
+      }
+    },
+    "node_modules/qified": {
+      "version": "0.10.1",
+      "resolved": "https://registry.npmjs.org/qified/-/qified-0.10.1.tgz",
+      "integrity": "sha512-+Owyggi9IxT1ePKGafcI87ubSmxol6smwJ+RAHDQlx9+9cPwFWDiKFFCPuWhr9ignlGpZ9vDQLw67N4dcTVFEA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "hookified": "^2.1.1"
+      },
+      "engines": {
+        "node": ">=20"
+      }
+    },
+    "node_modules/qified/node_modules/hookified": {
+      "version": "2.2.0",
+      "resolved": "https://registry.npmjs.org/hookified/-/hookified-2.2.0.tgz",
+      "integrity": "sha512-p/LgFzRN5FeoD3DLS6bkUapeye6E4SI6yJs6KetENd18S+FBthqYq2amJUWpt5z0EQwwHemidjY5OqJGEKm5uA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/readdirp": {
+      "version": "5.1.1",
+      "resolved": "https://registry.npmjs.org/readdirp/-/readdirp-5.1.1.tgz",
+      "integrity": "sha512-Kko+Y5XQ6fM+Ce3dq3m9YGxnacYZYl9cA1wZjaF3Vbry2L3i1qVg8+CAgNPsXRArPMUMCaOR7oa9Nqntc43JKA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">= 20.19.0"
+      },
+      "funding": {
+        "type": "individual",
+        "url": "https://paulmillr.com/funding/"
+      }
+    },
+    "node_modules/reflect-metadata": {
+      "version": "0.2.2",
+      "resolved": "https://registry.npmjs.org/reflect-metadata/-/reflect-metadata-0.2.2.tgz",
+      "integrity": "sha512-urBwgfrvVP/eAyXx4hluJivBKzuEbSQs9rKWCrCkbSxNv8mxPcUZKeuoF3Uy4mJl3Lwprp6yy5/39VWigZ4K6Q==",
+      "dev": true,
+      "license": "Apache-2.0"
+    },
+    "node_modules/require-from-string": {
+      "version": "2.0.2",
+      "resolved": "https://registry.npmjs.org/require-from-string/-/require-from-string-2.0.2.tgz",
+      "integrity": "sha512-Xf0nWe6RseziFMu+Ap9biiUbmplq6S9/p+7w7YXP/JBHhrUDDUhwa+vANyubuqfZWTveU//DYVGsDG7RKL/vEw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=0.10.0"
+      }
+    },
+    "node_modules/restore-cursor": {
+      "version": "5.1.0",
+      "resolved": "https://registry.npmjs.org/restore-cursor/-/restore-cursor-5.1.0.tgz",
+      "integrity": "sha512-oMA2dcrw6u0YfxJQXm342bFKX/E4sG9rbTzO9ptUcR/e8A33cHuvStiYOwH7fszkZlZ1z/ta9AAoPk2F4qIOHA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "onetime": "^7.0.0",
+        "signal-exit": "^4.1.0"
+      },
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/rolldown": {
+      "version": "1.2.16",
+      "resolved": "https://registry.npmjs.org/rolldown/-/rolldown-1.2.16.tgz",
+      "integrity": "sha512-bWvlMpFKiTfDKfnK7FC2MPgPeWCf/Kpwsq49ApdW+FQaBZb6O6dZ4MAPbPUjp7hYQrw/RobqCzn64BRrQecGHw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@oxc-project/types": "=0.156.0",
+        "@rolldown/pluginutils": "^1.0.0"
+      },
+      "bin": {
+        "rolldown": "bin/cli.mjs"
+      },
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      },
+      "optionalDependencies": {
+        "@rolldown/binding-android-arm-eabi": "1.2.16",
+        "@rolldown/binding-android-arm64": "1.2.16",
+        "@rolldown/binding-darwin-arm64": "1.2.16",
+        "@rolldown/binding-darwin-x64": "1.2.16",
+        "@rolldown/binding-freebsd-x64": "1.2.16",
+        "@rolldown/binding-linux-arm-gnueabihf": "1.2.16",
+        "@rolldown/binding-linux-arm64-gnu": "1.2.16",
+        "@rolldown/binding-linux-arm64-musl": "1.2.16",
+        "@rolldown/binding-linux-ppc64-gnu": "1.2.16",
+        "@rolldown/binding-linux-s390x-gnu": "1.2.16",
+        "@rolldown/binding-linux-x64-gnu": "1.2.16",
+        "@rolldown/binding-linux-x64-musl": "1.2.16",
+        "@rolldown/binding-openharmony-arm64": "1.2.16",
+        "@rolldown/binding-win32-arm64-msvc": "1.2.16",
+        "@rolldown/binding-win32-x64-msvc": "1.2.16"
+      }
+    },
+    "node_modules/rxjs": {
+      "version": "7.8.2",
+      "resolved": "https://registry.npmjs.org/rxjs/-/rxjs-7.8.2.tgz",
+      "integrity": "sha512-dhKf903U/PQZY6boNNtAGdWbG85WAbjT/1xYoZIC7FAY0yWapOBQVsVrDl58W86//e1VpMNBtRV4MaXfdMySFA==",
+      "license": "Apache-2.0",
+      "dependencies": {
+        "tslib": "^2.1.0"
+      }
+    },
+    "node_modules/safer-buffer": {
+      "version": "2.1.2",
+      "resolved": "https://registry.npmjs.org/safer-buffer/-/safer-buffer-2.1.2.tgz",
+      "integrity": "sha512-YZo3K82SD7Riyi0E1EQPojLz7kpepnSQI9IyPbHHg1XXXevb5dJI7tpyN2ADxGcQbHG7vcyRHk0cbwqcQriUtg==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/sass": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass/-/sass-1.104.1.tgz",
+      "integrity": "sha512-yDA+1aIG3EHgN4V/BvuhCvu61FF6hEd4e+9DxikUm9U0CAGuvdIZ/UYy7qbOxjhbbWQraoyLlMuzdRGOSV5Bmw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "chokidar": "^5.0.0",
+        "immutable": "^5.1.5",
+        "source-map-js": ">=0.6.2 <2.0.0"
+      },
+      "bin": {
+        "sass": "sass.js"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "optionalDependencies": {
+        "@parcel/watcher": "^2.4.1"
+      }
+    },
+    "node_modules/sass-embedded": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded/-/sass-embedded-1.104.1.tgz",
+      "integrity": "sha512-7LxbtPJ1MWKVbhzOnGx1sHTkHTcHVJ9hbgVsU29p/8gY1VeXt19fcJFr5xsx2f6zfrrR3FeOcYMt0uYDLAxpgw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@bufbuild/protobuf": "^2.5.0",
+        "colorjs.io": "^0.7.0",
+        "immutable": "^5.1.5",
+        "rxjs": "^7.4.0",
+        "supports-color": "^8.1.1",
+        "sync-child-process": "^1.0.2",
+        "varint": "^6.0.0"
+      },
+      "bin": {
+        "sass": "dist/bin/sass.js"
+      },
+      "engines": {
+        "node": ">=20.19.0"
+      },
+      "optionalDependencies": {
+        "sass-embedded-all-unknown": "1.104.1",
+        "sass-embedded-android-arm": "1.104.1",
+        "sass-embedded-android-arm64": "1.104.1",
+        "sass-embedded-android-riscv64": "1.104.1",
+        "sass-embedded-android-x64": "1.104.1",
+        "sass-embedded-darwin-arm64": "1.104.1",
+        "sass-embedded-darwin-x64": "1.104.1",
+        "sass-embedded-linux-arm": "1.104.1",
+        "sass-embedded-linux-arm64": "1.104.1",
+        "sass-embedded-linux-musl-arm": "1.104.1",
+        "sass-embedded-linux-musl-arm64": "1.104.1",
+        "sass-embedded-linux-musl-riscv64": "1.104.1",
+        "sass-embedded-linux-musl-x64": "1.104.1",
+        "sass-embedded-linux-riscv64": "1.104.1",
+        "sass-embedded-linux-x64": "1.104.1",
+        "sass-embedded-unknown-all": "1.104.1",
+        "sass-embedded-win32-arm64": "1.104.1",
+        "sass-embedded-win32-x64": "1.104.1"
+      }
+    },
+    "node_modules/sass-embedded-all-unknown": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-all-unknown/-/sass-embedded-all-unknown-1.104.1.tgz",
+      "integrity": "sha512-toyMCyUKkT6DsYlHuKZGjd8T6WltaW4TGX07F7HnF4tNJM5m/8VaVsd74zrq3QSPqGE9JjxIDK4NrNc/QY9pkA==",
+      "cpu": [
+        "!arm",
+        "!arm64",
+        "!riscv64",
+        "!x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "dependencies": {
+        "sass": "1.104.1"
+      }
+    },
+    "node_modules/sass-embedded-android-arm": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-android-arm/-/sass-embedded-android-arm-1.104.1.tgz",
+      "integrity": "sha512-g/XPAJYAzSSQZFP4xCdGD0HLKB4mf24cJ/+5Nls8rMool3jNkBv9+AFO4EV0b+RxN8rLcEsMccH1CR64yIFYcQ==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-android-arm64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-android-arm64/-/sass-embedded-android-arm64-1.104.1.tgz",
+      "integrity": "sha512-yW3BVW4YFpN2vu2cVQ+Pz5JrRTvoIz36aCdo+J/Mo1A9gEN8eVPV/AL7aeZ803YdKgIitd3qw3pY4wpmT6TXNg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-android-riscv64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-android-riscv64/-/sass-embedded-android-riscv64-1.104.1.tgz",
+      "integrity": "sha512-ZYY8oMKQS7Q/6FBoC8w3T16O3MucDe3xv8iKym41Nht5uvLCGGpm4fC4OF5nlv7wQkJv8oactYddGG3Wd0Rqkg==",
+      "cpu": [
+        "riscv64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-android-x64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-android-x64/-/sass-embedded-android-x64-1.104.1.tgz",
+      "integrity": "sha512-5WZKC4lSfjMIjzZdQUlYQUAV+UiatBhD8w28U7cYLLj4/dMgEPOBd4g3VMv0BwpgH2JOaycMS42dXq29W2bcDg==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-darwin-arm64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-darwin-arm64/-/sass-embedded-darwin-arm64-1.104.1.tgz",
+      "integrity": "sha512-oatuHzn0NsEg0d9Dcze6CuWUPvuETtMxRK4cv0eRAg7p6R0vHnv5GZRyWG6gEy3nc/ha/L+GtTasWVU82f4jrQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-darwin-x64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-darwin-x64/-/sass-embedded-darwin-x64-1.104.1.tgz",
+      "integrity": "sha512-gql/5sHGzUTVwuHfM3QLCDeb6NYwen+LLj22gz81C2NKHF/4nUtDyh4N+fURWdT7J0/EhtMOd0+FLML3sGNP7g==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-linux-arm": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-linux-arm/-/sass-embedded-linux-arm-1.104.1.tgz",
+      "integrity": "sha512-WfmshPJOp9vUKxgp8wZ2ncaKBbyrlW9J51M2aUQHWECjMNxTULnGOHWSmD7FViXv4zwn1Co5FIFQUipW7RCxtA==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-linux-arm64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-linux-arm64/-/sass-embedded-linux-arm64-1.104.1.tgz",
+      "integrity": "sha512-sVWUKXNTu8sP3X95Df0xo/t49Ce5IseTIMqXHxhFBKVmx7gf7kBWNLK0wH5ym+4khc+B5nNJPgq4IxpelG8tMQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-linux-musl-arm": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-linux-musl-arm/-/sass-embedded-linux-musl-arm-1.104.1.tgz",
+      "integrity": "sha512-k0cQ/CxBzFVYiQEObg6CpF6CUglkdEhi/DZgZXQbwC27kbGGY+fatmIs/cFPJL2z1ulACwoAr86RQUFzYvw5eg==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-linux-musl-arm64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-linux-musl-arm64/-/sass-embedded-linux-musl-arm64-1.104.1.tgz",
+      "integrity": "sha512-H7b+LzZ/w8pwNExInM8HDHraqvxCMdUc5ZRGU/aSJJhZ9HjeRKBjF3GxaisVHnx7o18j1l4VQ5cLBL9tTmNzZw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-linux-musl-riscv64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-linux-musl-riscv64/-/sass-embedded-linux-musl-riscv64-1.104.1.tgz",
+      "integrity": "sha512-9DYdn4wfrkidjxJVtEd2iCx8HKdZe+uF82GDmrYEZhgu4NjVE6a4fQyW7OLwzn3erZMHKBaObBOH1d37DnXI1A==",
+      "cpu": [
+        "riscv64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-linux-musl-x64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-linux-musl-x64/-/sass-embedded-linux-musl-x64-1.104.1.tgz",
+      "integrity": "sha512-5xz+nAr01b6yaRdrGVgE7lNvm1lGFjwNdUvnz+teidvHCbD5oTcbhrRVrnDoLHHvq5n3Jve9TzWaaHhezaEfHA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-linux-riscv64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-linux-riscv64/-/sass-embedded-linux-riscv64-1.104.1.tgz",
+      "integrity": "sha512-oWryPJWTXK5adtlz/FD7wd2kS4I0CEgp6mWLUVb4oMFURMLz9bA9fO87D7lc4SV++lds7T51PU1kykCbOvNHMg==",
+      "cpu": [
+        "riscv64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-linux-x64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-linux-x64/-/sass-embedded-linux-x64-1.104.1.tgz",
+      "integrity": "sha512-j/sX/yKTx/wJKepC5/ISlR6kPeSuHKThf76D2za5i2VnbHg0MN19jQq3WMorowR3kRghqt6azs3awogG+e7IRA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-unknown-all": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-unknown-all/-/sass-embedded-unknown-all-1.104.1.tgz",
+      "integrity": "sha512-RaMsYZB5mRioL4qhoI7T5mmNb2OunakbPTJW2cuu3MeIULnGoxo7Wd5QKFxeQvF7sSQL57RuaQ+q9pH+/pQ9Fg==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "!android",
+        "!darwin",
+        "!linux",
+        "!win32"
+      ],
+      "dependencies": {
+        "sass": "1.104.1"
+      }
+    },
+    "node_modules/sass-embedded-win32-arm64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-win32-arm64/-/sass-embedded-win32-arm64-1.104.1.tgz",
+      "integrity": "sha512-fS6DL7lcnTPclqGLF4xRt8egZlFY9cU23d57ufbWqaUbCFu9JTu0+8qB4jMxfx1la6byi3GoSTfbnNOLfWv8sw==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/sass-embedded-win32-x64": {
+      "version": "1.104.1",
+      "resolved": "https://registry.npmjs.org/sass-embedded-win32-x64/-/sass-embedded-win32-x64-1.104.1.tgz",
+      "integrity": "sha512-/c4N2A93Ckms6DuRFVftKYISuI1tyC8gmlVJ8WaWFzgCBN/Swq2rARJIBUNeuxlmxjmYXfd3+2f/u887K63wbA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "engines": {
+        "node": ">=14.0.0"
+      }
+    },
+    "node_modules/saxes": {
+      "version": "6.0.0",
+      "resolved": "https://registry.npmjs.org/saxes/-/saxes-6.0.0.tgz",
+      "integrity": "sha512-xAg7SOnEhrm5zI3puOOKyy1OMcMlIJZYNJY7xLBwSze0UjhPLnWfj2GF2EpT0jmzaJKIWKHLsaSSajf35bcYnA==",
+      "dev": true,
+      "license": "ISC",
+      "dependencies": {
+        "xmlchars": "^2.2.0"
+      },
+      "engines": {
+        "node": ">=v12.22.7"
+      }
+    },
+    "node_modules/semver": {
+      "version": "7.8.5",
+      "resolved": "https://registry.npmjs.org/semver/-/semver-7.8.5.tgz",
+      "integrity": "sha512-Y7/KDsb8LjooZpwaqGyulO6DQlksgCncchHGk+sZIY4SBvUocMBEFH5Ur1fI4dV+Jvl0w6cjvucaIi40puRioA==",
+      "dev": true,
+      "license": "ISC",
+      "bin": {
+        "semver": "bin/semver.js"
+      },
+      "engines": {
+        "node": ">=10"
+      }
+    },
+    "node_modules/shebang-command": {
+      "version": "2.0.0",
+      "resolved": "https://registry.npmjs.org/shebang-command/-/shebang-command-2.0.0.tgz",
+      "integrity": "sha512-kHxr2zZpYtdmrN1qDjrrX/Z1rR1kG8Dx+gkpK1G4eXmvXswmcE1hTWBWYUzlraYw1/yZp6YuDY77YtvbN0dmDA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "shebang-regex": "^3.0.0"
+      },
+      "engines": {
+        "node": ">=8"
+      }
+    },
+    "node_modules/shebang-regex": {
+      "version": "3.0.0",
+      "resolved": "https://registry.npmjs.org/shebang-regex/-/shebang-regex-3.0.0.tgz",
+      "integrity": "sha512-7++dFhtcx3353uBaq8DDR4NuxBetBzC7ZQOhmTQInHEd6bSrXdiEyzCvG07Z44UYdLShWUyXt5M/yhz8ekcb1A==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=8"
+      }
+    },
+    "node_modules/signal-exit": {
+      "version": "4.1.0",
+      "resolved": "https://registry.npmjs.org/signal-exit/-/signal-exit-4.1.0.tgz",
+      "integrity": "sha512-bzyZ1e88w9O1iNJbKnOlvYTrWPDl46O1bG0D3XInv+9tkPrxrN8jUUTiFlDkkmKWgn1M6CfIA13SuGqOa9Korw==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": ">=14"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/isaacs"
+      }
+    },
+    "node_modules/slice-ansi": {
+      "version": "10.0.1",
+      "resolved": "https://registry.npmjs.org/slice-ansi/-/slice-ansi-10.0.1.tgz",
+      "integrity": "sha512-CJKEH3zwVX4bOnE+bFbmh+JK/YMT9VAazqBsVBTesnYKXlNtz6oVmrhNp1jHrxHzscuUkWiKZpzNzFraZcrorg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ansi-styles": "^7.0.0",
+        "string-width": "^8.3.0"
+      },
+      "engines": {
+        "node": ">=22"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/slice-ansi?sponsor=1"
+      }
+    },
+    "node_modules/source-map": {
+      "version": "0.8.0",
+      "resolved": "https://registry.npmjs.org/source-map/-/source-map-0.8.0.tgz",
+      "integrity": "sha512-d8EqvL+k/SOXCreS/SUzg2ciyHqBBLcN/yuRjFsbvVhHTE2pgei7oAhmPM7kWFbkX6OSMQfUq4KbkF3au9lhYQ==",
+      "dev": true,
+      "license": "BSD-3-Clause",
+      "engines": {
+        "node": ">= 12"
+      }
+    },
+    "node_modules/source-map-js": {
+      "version": "1.2.2",
+      "resolved": "https://registry.npmjs.org/source-map-js/-/source-map-js-1.2.2.tgz",
+      "integrity": "sha512-KGj/8Y43x35aZVDtt+J4mK1hoLGHULMYfSkODJNQjNDC3oW1PqPoxMwo0pLUsWM/UEGzON/NxeHywEfNXNP3Vw==",
+      "dev": true,
+      "license": "BSD-3-Clause",
+      "engines": {
+        "node": ">=0.10.0"
+      }
+    },
+    "node_modules/source-map-support": {
+      "version": "0.5.21",
+      "resolved": "https://registry.npmjs.org/source-map-support/-/source-map-support-0.5.21.tgz",
+      "integrity": "sha512-uBHU3L3czsIyYXKX88fdrGovxdSCoTGDRZ6SYXtSRxLZUzHg5P/66Ht6uoUlHu9EZod+inXhKo3qQgwXUT/y1w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "buffer-from": "^1.0.0",
+        "source-map": "^0.6.0"
+      }
+    },
+    "node_modules/source-map-support/node_modules/source-map": {
+      "version": "0.6.1",
+      "resolved": "https://registry.npmjs.org/source-map/-/source-map-0.6.1.tgz",
+      "integrity": "sha512-UjgapumWlbMhkBgzT7Ykc5YXUT46F0iKu8SGXq0bcwP5dz/h0Plj6enJqjz1Zbq2l5WaqYnrVbwWOWMyF3F47g==",
+      "dev": true,
+      "license": "BSD-3-Clause",
+      "engines": {
+        "node": ">=0.10.0"
+      }
+    },
+    "node_modules/std-env": {
+      "version": "4.3.0",
+      "resolved": "https://registry.npmjs.org/std-env/-/std-env-4.3.0.tgz",
+      "integrity": "sha512-OtU/EgQ1kIm5KwqQpBC6ZEMXrZRui11w8zgfTWp8cdO9B8OaPsbA8bTHO2P+HNo1VlUTGMVBwPhydu6poeXiag==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/stdin-discarder": {
+      "version": "0.3.2",
+      "resolved": "https://registry.npmjs.org/stdin-discarder/-/stdin-discarder-0.3.2.tgz",
+      "integrity": "sha512-eCPu1qRxPVkl5605OTWF8Wz40b4Mf45NY5LQmVPQ599knfs5QhASUm9GbJ5BDMDOXgrnh0wyEdvzmL//YMlw0A==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/string-width": {
+      "version": "8.3.0",
+      "resolved": "https://registry.npmjs.org/string-width/-/string-width-8.3.0.tgz",
+      "integrity": "sha512-ZbmZM0JCihQN91dWnxoipT2KOEyHqEyfRXUyjuRhW8b/xnqPDoq4gWEVApTVa9db2wN8mmoikgFBbjh71+cGeQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "get-east-asian-width": "^1.5.0",
+        "strip-ansi": "^7.1.2"
+      },
+      "engines": {
+        "node": ">=20"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/strip-ansi": {
+      "version": "7.2.0",
+      "resolved": "https://registry.npmjs.org/strip-ansi/-/strip-ansi-7.2.0.tgz",
+      "integrity": "sha512-yDPMNjp4WyfYBkHnjIRLfca1i6KMyGCtsVgoKe/z1+6vukgaENdgGBZt+ZmKPc4gavvEZ5OgHfHdrazhgNyG7w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ansi-regex": "^6.2.2"
+      },
+      "engines": {
+        "node": ">=12"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/strip-ansi?sponsor=1"
+      }
+    },
+    "node_modules/strip-json-comments": {
+      "version": "3.1.1",
+      "resolved": "https://registry.npmjs.org/strip-json-comments/-/strip-json-comments-3.1.1.tgz",
+      "integrity": "sha512-6fPc+R4ihwqP6N/aIv2f1gMH8lOVtWQHoqC4yK6oSDVVocumAsfCqjkXnqiYMhmMwS/mEHLp7Vehlt3ql6lEig==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=8"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/supports-color": {
+      "version": "8.1.1",
+      "resolved": "https://registry.npmjs.org/supports-color/-/supports-color-8.1.1.tgz",
+      "integrity": "sha512-MpUEN2OodtUzxvKQl72cUF7RQ5EiHsGvSsVG0ia9c5RbWGL2CI4C7EpPS8UTBIplnlzZiNuV56w+FuNxy3ty2Q==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "has-flag": "^4.0.0"
+      },
+      "engines": {
+        "node": ">=10"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/supports-color?sponsor=1"
+      }
+    },
+    "node_modules/sync-child-process": {
+      "version": "1.1.1",
+      "resolved": "https://registry.npmjs.org/sync-child-process/-/sync-child-process-1.1.1.tgz",
+      "integrity": "sha512-54zMOnH5qgjdKW8SGpCx3daSP+v+TtTfOxgPdhUE3P0hytMMpknZfP67S4JeRcx5IQRWJERz6890yO4dkTywww==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "sync-message-port": "^1.0.0"
+      },
+      "engines": {
+        "node": ">=16.0.0"
+      }
+    },
+    "node_modules/sync-message-port": {
+      "version": "1.2.0",
+      "resolved": "https://registry.npmjs.org/sync-message-port/-/sync-message-port-1.2.0.tgz",
+      "integrity": "sha512-gAQ9qrUN/UCypHtGFbbe7Rc/f9bzO88IwrG8TDo/aMKAApKyD6E3W4Cm0EfhfBb6Z6SKt59tTCTfD+n1xmAvMg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=16.0.0"
+      }
+    },
+    "node_modules/tinybench": {
+      "version": "6.2.3",
+      "resolved": "https://registry.npmjs.org/tinybench/-/tinybench-6.2.3.tgz",
+      "integrity": "sha512-Al01C2JIBnO2CXCAPbpAl6sUiOZHeThGtHYNTa51JRw9PyWOCdr+9Ong05R4qg/Sk3+H645E8ov1h2c58ityNw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=20.0.0"
+      }
+    },
+    "node_modules/tinyexec": {
+      "version": "1.3.1",
+      "resolved": "https://registry.npmjs.org/tinyexec/-/tinyexec-1.3.1.tgz",
+      "integrity": "sha512-GCvB3aoys96IuDFBMcTB46JOR6mdMtAToqwiW8JlWhsoh1mhHi/xn9ss/Dg7N555GiJyEt2qzoG/NHCwM6h1EA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/tinyglobby": {
+      "version": "0.2.17",
+      "resolved": "https://registry.npmjs.org/tinyglobby/-/tinyglobby-0.2.17.tgz",
+      "integrity": "sha512-wXR/dYpcqKmfWpEdZjiKJOwCNFndD0DMnrW/cYjVGttEkBfVgcLFHoNrlj47mjOVic9yyNu65alsgF4NQyTa2g==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "fdir": "^6.5.0",
+        "picomatch": "^4.0.4"
+      },
+      "engines": {
+        "node": ">=12.0.0"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/SuperchupuDev"
+      }
+    },
+    "node_modules/tldts": {
+      "version": "7.5.4",
+      "resolved": "https://registry.npmjs.org/tldts/-/tldts-7.5.4.tgz",
+      "integrity": "sha512-Rn2ABgjHZrA+jzqom5zhxA0hLohzYrIgfCPyhpTUxqsUrcsBYuab49LseR9waB9Jr8/MxdodvMHA91oRiGLO3Q==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "tldts-core": "^7.5.4"
+      },
+      "bin": {
+        "tldts": "bin/cli.js"
+      }
+    },
+    "node_modules/tldts-core": {
+      "version": "7.5.4",
+      "resolved": "https://registry.npmjs.org/tldts-core/-/tldts-core-7.5.4.tgz",
+      "integrity": "sha512-9+4zWtKEDZ3V3FoZ1B97rv+5z5oqp7yeXGVze3CxgQ+CJro9do9DCPD00wxstYZDXDMXsurkBerFfiB6GYtPbA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/tough-cookie": {
+      "version": "6.1.0",
+      "resolved": "https://registry.npmjs.org/tough-cookie/-/tough-cookie-6.1.0.tgz",
+      "integrity": "sha512-FTxc8u8Kl2tz0Lat1u8ksvcy8bwHRyEMawwTWybo51JqaC6O7SvfuhAKg+Ld6VqyIe2QRJBzY9HA7y2WyFRT2w==",
+      "dev": true,
+      "license": "BSD-3-Clause",
+      "dependencies": {
+        "tldts": "^7.0.5"
+      },
+      "engines": {
+        "node": ">=16"
+      }
+    },
+    "node_modules/tr46": {
+      "version": "7.0.0",
+      "resolved": "https://registry.npmjs.org/tr46/-/tr46-7.0.0.tgz",
+      "integrity": "sha512-BcDSDW+SIGWVOns1Zm6Yg91q9AEj7eaID0QDY9oIqJD1A8dscNwMcl9Sms2DeuWCNov1X0/oXanHGYQBSLwZsg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "punycode": "^2.3.1"
+      },
+      "engines": {
+        "node": "^22.14.0 || >=24.0.0"
+      }
+    },
+    "node_modules/ts-api-utils": {
+      "version": "2.5.0",
+      "resolved": "https://registry.npmjs.org/ts-api-utils/-/ts-api-utils-2.5.0.tgz",
+      "integrity": "sha512-OJ/ibxhPlqrMM0UiNHJ/0CKQkoKF243/AEmplt3qpRgkW8VG7IfOS41h7V8TjITqdByHzrjcS/2si+y4lIh8NA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18.12"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4"
+      }
+    },
+    "node_modules/tslib": {
+      "version": "2.8.1",
+      "resolved": "https://registry.npmjs.org/tslib/-/tslib-2.8.1.tgz",
+      "integrity": "sha512-oJFu94HQb+KVduSUQL7wnpmqnfmLsOA/nAh6b6EH0wCEoK0/mPeXU6c3wKDV83MkOuHPRHtSXKKU99IBazS/2w==",
+      "license": "0BSD"
+    },
+    "node_modules/type-check": {
+      "version": "0.4.0",
+      "resolved": "https://registry.npmjs.org/type-check/-/type-check-0.4.0.tgz",
+      "integrity": "sha512-XleUoc9uwGXqjWwXaUTZAmzMcFZ5858QA2vvx1Ur5xIcixXIP+8LnFDgRplU30us6teqdlskFfu+ae4K79Ooew==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "prelude-ls": "^1.2.1"
+      },
+      "engines": {
+        "node": ">= 0.8.0"
+      }
+    },
+    "node_modules/typescript": {
+      "version": "6.0.3",
+      "resolved": "https://registry.npmjs.org/typescript/-/typescript-6.0.3.tgz",
+      "integrity": "sha512-y2TvuxSZPDyQakkFRPZHKFm+KKVqIisdg9/CZwm9ftvKXLP8NRWj38/ODjNbr43SsoXqNuAisEf1GdCxqWcdBw==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "bin": {
+        "tsc": "bin/tsc",
+        "tsserver": "bin/tsserver"
+      },
+      "engines": {
+        "node": ">=14.17"
+      }
+    },
+    "node_modules/typescript-eslint": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/typescript-eslint/-/typescript-eslint-8.72.1.tgz",
+      "integrity": "sha512-3Li9FfPmQp45nxEtFD1ZCrYFI3cYK5kpyNtmm1H7lMagm8u9sy6PTjy3ytwQZs7KNukOyKFHAZ6z6GjYFeaeXw==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/eslint-plugin": "8.72.1",
+        "@typescript-eslint/parser": "8.72.1",
+        "@typescript-eslint/typescript-estree": "8.72.1",
+        "@typescript-eslint/utils": "8.72.1"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "eslint": "^8.57.0 || ^9.0.0 || ^10.0.0",
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/@typescript-eslint/project-service": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/project-service/-/project-service-8.72.1.tgz",
+      "integrity": "sha512-fAuVMkwdO/huI8nyo/WKnNKf6Gag93S56Rh3Ts5mGcavwSdaN8tRg1gCeIGX8PF+nzp1BjGfO4gHhGzW1J6jTg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/tsconfig-utils": "^8.72.1",
+        "@typescript-eslint/types": "^8.72.1",
+        "debug": "^4.4.3"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/@typescript-eslint/scope-manager": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/scope-manager/-/scope-manager-8.72.1.tgz",
+      "integrity": "sha512-lC/t6eMCZZQAAKZEYGL6RDVSuFehpdmMT6h+nJIjIa6oylN/PwDgDVtEIbB7O9xFfZYtZAYLoLlDNWKJhtF+uQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/@typescript-eslint/tsconfig-utils": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/tsconfig-utils/-/tsconfig-utils-8.72.1.tgz",
+      "integrity": "sha512-e4D5R5vpeAEPBxT2BAzsFQL3sbwyeeeo5+aczgNSRK1V734jE7pTqaGFU+fXapWEQwnZbpFaTn32+Z8DwS6OTg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/@typescript-eslint/types": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/types/-/types-8.72.1.tgz",
+      "integrity": "sha512-LmE5IhQet1BWOWEXqBrVtBPsMAOQ6Nzk35d+WLh3mk4EUF33sqlfxjio1MdYeSvKSG5skactKKuixBIKXhL4Rw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/@typescript-eslint/typescript-estree": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/typescript-estree/-/typescript-estree-8.72.1.tgz",
+      "integrity": "sha512-DAlUoUV93hIvrtIQLwCbmZQYVZwOMhiHJrOVUUIWicFZaIYjTRqlY3I/NZevfkLmSqkNHRu2qYDcq9lrn16oOQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/project-service": "8.72.1",
+        "@typescript-eslint/tsconfig-utils": "8.72.1",
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/visitor-keys": "8.72.1",
+        "debug": "^4.4.3",
+        "minimatch": "^10.2.2",
+        "semver": "^7.7.3",
+        "tinyglobby": "^0.2.15",
+        "ts-api-utils": "^2.5.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/@typescript-eslint/utils": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/utils/-/utils-8.72.1.tgz",
+      "integrity": "sha512-5v5liypurJBFHCBNqh/RjsymAD+VWcE0djuGY/BUqp5fC3Qn+luWDEksjuTtWjPn6i5zQlUtkZCRG/CYG0yCkA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@eslint-community/eslint-utils": "^4.9.1",
+        "@typescript-eslint/scope-manager": "8.72.1",
+        "@typescript-eslint/types": "8.72.1",
+        "@typescript-eslint/typescript-estree": "8.72.1"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      },
+      "peerDependencies": {
+        "eslint": "^8.57.0 || ^9.0.0 || ^10.0.0",
+        "typescript": ">=4.8.4 <6.1.0"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/@typescript-eslint/visitor-keys": {
+      "version": "8.72.1",
+      "resolved": "https://registry.npmjs.org/@typescript-eslint/visitor-keys/-/visitor-keys-8.72.1.tgz",
+      "integrity": "sha512-SB8xqipSzZHUePCCLNeYxqnxq83X61/qzNhjQGbTfjxGZIeOEP7tBgWYX05Tcd6CgE02WdTJnh5b8kMZJ/+bnQ==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@typescript-eslint/types": "8.72.1",
+        "eslint-visitor-keys": "^5.0.0"
+      },
+      "engines": {
+        "node": "^18.18.0 || ^20.9.0 || >=21.1.0"
+      },
+      "funding": {
+        "type": "opencollective",
+        "url": "https://opencollective.com/typescript-eslint"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/eslint-visitor-keys": {
+      "version": "5.0.1",
+      "resolved": "https://registry.npmjs.org/eslint-visitor-keys/-/eslint-visitor-keys-5.0.1.tgz",
+      "integrity": "sha512-tD40eHxA35h0PEIZNeIjkHoDR4YjjJp34biM0mDvplBe//mB+IHCqHDGV7pxF+7MklTvighcCPPZC7ynWyjdTA==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": "^20.19.0 || ^22.13.0 || >=24"
+      },
+      "funding": {
+        "url": "https://opencollective.com/eslint"
+      }
+    },
+    "node_modules/typescript-eslint/node_modules/minimatch": {
+      "version": "10.2.6",
+      "resolved": "https://registry.npmjs.org/minimatch/-/minimatch-10.2.6.tgz",
+      "integrity": "sha512-vpLQEs+VLCr1nU0BXS07maYoFwlDAH0gngQuuttxIwutDFEMHq2blX+8vpgxDdK3J1PwjCJiep77OitTZ4Ll1A==",
+      "dev": true,
+      "license": "BlueOak-1.0.0",
+      "dependencies": {
+        "brace-expansion": "^5.0.8"
+      },
+      "engines": {
+        "node": "18 || 20 || >=22"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/isaacs"
+      }
+    },
+    "node_modules/undici": {
+      "version": "8.12.4",
+      "resolved": "https://registry.npmjs.org/undici/-/undici-8.12.4.tgz",
+      "integrity": "sha512-8Mx+uNKKER2bA4AdtedkqRbwUCIJFr2nJckXRe5yrDqzePqwLP7VNcctN8/XdmDSbF7mS+jJKIszlL+vbam1VA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=22.19.0"
+      }
+    },
+    "node_modules/update-browserslist-db": {
+      "version": "1.4.0",
+      "resolved": "https://registry.npmjs.org/update-browserslist-db/-/update-browserslist-db-1.4.0.tgz",
+      "integrity": "sha512-WPJuOnjI9FWDct4fB+ej4Mz8opLaw5CDcZ2t44tFZ0vIQVYWzBhWR3mkixuUj/A7+vY4V9+ApOZ2YYLwdgq46w==",
+      "dev": true,
+      "funding": [
+        {
+          "type": "opencollective",
+          "url": "https://opencollective.com/browserslist"
+        },
+        {
+          "type": "tidelift",
+          "url": "https://tidelift.com/funding/github/npm/browserslist"
+        },
+        {
+          "type": "github",
+          "url": "https://github.com/sponsors/ai"
+        }
+      ],
+      "license": "MIT",
+      "dependencies": {
+        "escalade": "^3.2.0",
+        "picocolors": "^1.1.1"
+      },
+      "bin": {
+        "update-browserslist-db": "cli.js"
+      },
+      "peerDependencies": {
+        "browserslist": ">= 4.21.0"
+      }
+    },
+    "node_modules/uri-js": {
+      "version": "4.4.1",
+      "resolved": "https://registry.npmjs.org/uri-js/-/uri-js-4.4.1.tgz",
+      "integrity": "sha512-7rKUyy33Q1yc98pQ1DAmLtwX109F7TIfWlW1Ydo8Wl1ii1SeHieeh0HHfPeL2fMXK6z0s8ecKs9frCuLJvndBg==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "dependencies": {
+        "punycode": "^2.1.0"
+      }
+    },
+    "node_modules/validate-npm-package-name": {
+      "version": "8.0.0",
+      "resolved": "https://registry.npmjs.org/validate-npm-package-name/-/validate-npm-package-name-8.0.0.tgz",
+      "integrity": "sha512-SCv6OOV6Xj2/3cXy3dGmADluJTNcL3o7hZAglNPTe+WYuEuvxgJzxPrSDLZhF+CwyQOubqgecjMmTJGMVLWjYQ==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": "^22.22.2 || ^24.15.0 || >=26.0.0"
+      }
+    },
+    "node_modules/varint": {
+      "version": "6.0.0",
+      "resolved": "https://registry.npmjs.org/varint/-/varint-6.0.0.tgz",
+      "integrity": "sha512-cXEIW6cfr15lFv563k4GuVuW/fiwjknytD37jIOLSdSWuOI6WnO/oKwmP2FQTU2l01LP8/M5TSAJpzUaGe3uWg==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/verkit": {
+      "version": "0.3.2",
+      "resolved": "https://registry.npmjs.org/verkit/-/verkit-0.3.2.tgz",
+      "integrity": "sha512-zj/ob3UsvJGN0whEAKFp53REA5X66hvffVqoCtVQAakJKnKlH+/PcOfMoFwIG/o4rElqLv/ycAFlx8ZlXUorCg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18.12.0"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sxzz"
+      }
+    },
+    "node_modules/vite": {
+      "version": "8.3.8",
+      "resolved": "https://registry.npmjs.org/vite/-/vite-8.3.8.tgz",
+      "integrity": "sha512-LzOn3h9rG/0vhLdXrV4yJ4QFA9eEoqCl+Yx+kGJd7aB9w6nfNgVHKSYwLPZUHrz4ZGa+t+kXjV9itvcHDLQouA==",
+      "dev": true,
+      "license": "MIT",
+      "peer": true,
+      "dependencies": {
+        "lightningcss": "^1.33.0",
+        "picomatch": "^4.0.7",
+        "postcss": "^8.5.32",
+        "rolldown": "~1.2.18",
+        "tinyglobby": "^0.2.17"
+      },
+      "bin": {
+        "vite": "bin/vite.js"
+      },
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      },
+      "funding": {
+        "url": "https://github.com/vitejs/vite?sponsor=1"
+      },
+      "optionalDependencies": {
+        "fsevents": "~2.3.3"
+      },
+      "peerDependencies": {
+        "@types/node": "^20.19.0 || >=22.12.0",
+        "@vitejs/devtools": "^0.7.1 || ^0.8.0",
+        "esbuild": "^0.27.0 || ^0.28.0",
+        "jiti": ">=1.21.0",
+        "less": "^4.0.0",
+        "sass": "^1.70.0",
+        "sass-embedded": "^1.70.0",
+        "stylus": ">=0.54.8",
+        "sugarss": "^5.0.0",
+        "terser": "^5.16.0",
+        "tsx": "^4.8.1",
+        "yaml": "^2.4.2"
+      },
+      "peerDependenciesMeta": {
+        "@types/node": {
+          "optional": true
+        },
+        "@vitejs/devtools": {
+          "optional": true
+        },
+        "esbuild": {
+          "optional": true
+        },
+        "jiti": {
+          "optional": true
+        },
+        "less": {
+          "optional": true
+        },
+        "sass": {
+          "optional": true
+        },
+        "sass-embedded": {
+          "optional": true
+        },
+        "stylus": {
+          "optional": true
+        },
+        "sugarss": {
+          "optional": true
+        },
+        "terser": {
+          "optional": true
+        },
+        "tsx": {
+          "optional": true
+        },
+        "yaml": {
+          "optional": true
+        }
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-android-arm-eabi": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-android-arm-eabi/-/binding-android-arm-eabi-1.2.19.tgz",
+      "integrity": "sha512-e+Ebe0WT+9tbXmNKPIiC8YrWAHYwug3m6i4p3rZGGulfZri1jtI4HslT+OZnFf/OIHowWF71DTlHwXBP2SiA7A==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-android-arm64": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-android-arm64/-/binding-android-arm64-1.2.19.tgz",
+      "integrity": "sha512-hOombrTJ+szt2ciEzS7oCA78lMPBgF5UMQWCJIyNfnrI7GLl8HYoFqCnpL2gcPOaXMqryGCU5ExdQKyDDcC+yA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "android"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-darwin-arm64": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-darwin-arm64/-/binding-darwin-arm64-1.2.19.tgz",
+      "integrity": "sha512-XoMA2pwCKGTQzUjPgtRwkedH4WmXhdIPKT6l6oOxd1PUbNodGI6DcBekgN7EC//+x3pfBYX/qL1gNmZAqivw5g==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-darwin-x64": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-darwin-x64/-/binding-darwin-x64-1.2.19.tgz",
+      "integrity": "sha512-zo8EsSSwMZCY/e+fRnGaX02YGgvJD0yvhNi/9hpGPA2MJ9ZF8dPCw75UGfpI6OpQ/myR/dIYmogRvqiZD0TrXg==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "darwin"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-freebsd-x64": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-freebsd-x64/-/binding-freebsd-x64-1.2.19.tgz",
+      "integrity": "sha512-O8ISAOfI1nj7AuBPd30FSF47z7f7lzlk5poQVGgiikvQuGEBFYvW8ki+UEnT+YJPnNGjQzn304klt4O9FUE7mA==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "freebsd"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-linux-arm-gnueabihf": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-arm-gnueabihf/-/binding-linux-arm-gnueabihf-1.2.19.tgz",
+      "integrity": "sha512-/lYCba5NO0yq4S0jGMH8QTBtkvQxoXjoQWzF5BcWp9MjB9jxVRD1GQDNofkVjcOj30DWyhLIN/4Oe60JKzaONw==",
+      "cpu": [
+        "arm"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-linux-arm64-gnu": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-arm64-gnu/-/binding-linux-arm64-gnu-1.2.19.tgz",
+      "integrity": "sha512-pm/apFMBnSbFb3O6nG5pHO1iqHhZrjGDFEjSm+ot9J17XXPvH9L90y5h+jgfHCE+Qdlsvy8qKEcU4VKxgjD+vA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "libc": [
+        "glibc"
+      ],
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-linux-arm64-musl": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-arm64-musl/-/binding-linux-arm64-musl-1.2.19.tgz",
+      "integrity": "sha512-K1SmQp3FFichn8oqrNIwvFoZ5wcvjC7goBzpaMNvLf9FZc+QB/QvLmnpJZgAAGHiD980tP8FZZnXk2K94rvlxg==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "libc": [
+        "musl"
+      ],
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-linux-ppc64-gnu": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-ppc64-gnu/-/binding-linux-ppc64-gnu-1.2.19.tgz",
+      "integrity": "sha512-I0xwD57jP/3A7+5UPZin2w8Y7XHEmEM5zqpYZOcQ45MlNW6tUJUziymV3yRr7rL4vwyfEcRsRksC4a7Kc08p5Q==",
+      "cpu": [
+        "ppc64"
+      ],
+      "dev": true,
+      "libc": [
+        "glibc"
+      ],
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-linux-s390x-gnu": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-s390x-gnu/-/binding-linux-s390x-gnu-1.2.19.tgz",
+      "integrity": "sha512-BrtEHT24SNXj9HiXqy+s/kXiSiQGt6EKCPUlRirAoIioVxKGnbXBUEkbZASAei7iZJB0/Ynm+0JP00Ipx7AnSw==",
+      "cpu": [
+        "s390x"
+      ],
+      "dev": true,
+      "libc": [
+        "glibc"
+      ],
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-linux-x64-gnu": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-x64-gnu/-/binding-linux-x64-gnu-1.2.19.tgz",
+      "integrity": "sha512-rm75/9DkHKeU2WnA8w4X94WGYgLlDCFCfkQC+4bguVJmC/jvDRv2B+2wLOYhyE0fVuv7//Ckk39OoOufyCu76Q==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "libc": [
+        "glibc"
+      ],
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-linux-x64-musl": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-linux-x64-musl/-/binding-linux-x64-musl-1.2.19.tgz",
+      "integrity": "sha512-irh/4+iYFM4GAzpluDErgjz89bj6NDtqqMAG/6O1LG38Ed3NpyebzCpcVNkFW8uhy+/3/BocUvnXDR33CXWe9A==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "libc": [
+        "musl"
+      ],
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "linux"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-openharmony-arm64": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-openharmony-arm64/-/binding-openharmony-arm64-1.2.19.tgz",
+      "integrity": "sha512-+KWTWNoPt+CfSq94CiceWu3yPE+QzkaG+phPyz9G60tmZLwfQkcA4AeksafzvJAw4pvg1mcd5a1TkUqVv0s4JA==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "openharmony"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-win32-arm64-msvc": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-win32-arm64-msvc/-/binding-win32-arm64-msvc-1.2.19.tgz",
+      "integrity": "sha512-3Q1Yg1Q7tEvBWoZf5rFvG/GKZQPgwfru+p4wBajDfJFBs0SHCpL++dfTjW9gyAKd1T7ZpIYvdaUax7Pa/IhFVQ==",
+      "cpu": [
+        "arm64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/@rolldown/binding-win32-x64-msvc": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/@rolldown/binding-win32-x64-msvc/-/binding-win32-x64-msvc-1.2.19.tgz",
+      "integrity": "sha512-y/sqRRc6d7hECzOFc5n3LSeqctmIp9mMjY1Kq4s14uLPd/LZ4z7i1zrW6fMtp2mPeuQIC4e6ULMcwQzMomqQag==",
+      "cpu": [
+        "x64"
+      ],
+      "dev": true,
+      "license": "MIT",
+      "optional": true,
+      "os": [
+        "win32"
+      ],
+      "peer": true,
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      }
+    },
+    "node_modules/vite/node_modules/rolldown": {
+      "version": "1.2.19",
+      "resolved": "https://registry.npmjs.org/rolldown/-/rolldown-1.2.19.tgz",
+      "integrity": "sha512-QIiV1J9d0pzN4jeeTH4sjPy0AZ6cAy2cG0ExeoE1+U8Rvj+hR3gYkokx0YbeUNGlZqiQJJ2utcETe0oKXwzsuA==",
+      "dev": true,
+      "license": "MIT",
+      "peer": true,
+      "dependencies": {
+        "@oxc-project/types": "=0.156.0",
+        "@rolldown/pluginutils": "^1.0.0"
+      },
+      "bin": {
+        "rolldown": "bin/cli.mjs"
+      },
+      "engines": {
+        "node": "^20.19.0 || >=22.12.0"
+      },
+      "optionalDependencies": {
+        "@rolldown/binding-android-arm-eabi": "1.2.19",
+        "@rolldown/binding-android-arm64": "1.2.19",
+        "@rolldown/binding-darwin-arm64": "1.2.19",
+        "@rolldown/binding-darwin-x64": "1.2.19",
+        "@rolldown/binding-freebsd-x64": "1.2.19",
+        "@rolldown/binding-linux-arm-gnueabihf": "1.2.19",
+        "@rolldown/binding-linux-arm64-gnu": "1.2.19",
+        "@rolldown/binding-linux-arm64-musl": "1.2.19",
+        "@rolldown/binding-linux-ppc64-gnu": "1.2.19",
+        "@rolldown/binding-linux-s390x-gnu": "1.2.19",
+        "@rolldown/binding-linux-x64-gnu": "1.2.19",
+        "@rolldown/binding-linux-x64-musl": "1.2.19",
+        "@rolldown/binding-openharmony-arm64": "1.2.19",
+        "@rolldown/binding-wasm32-wasi": "1.2.19",
+        "@rolldown/binding-win32-arm64-msvc": "1.2.19",
+        "@rolldown/binding-win32-x64-msvc": "1.2.19"
+      }
+    },
+    "node_modules/vitest": {
+      "version": "5.1.0",
+      "resolved": "https://registry.npmjs.org/vitest/-/vitest-5.1.0.tgz",
+      "integrity": "sha512-MzmNFnrwa8v8lF1bLxw3UJ4EREwVOVb75VqJZmUDRjJ6EluK/x9th7qTbaeDk41WxE1GxWqmTXcdsfobfH5sOA==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@types/chai": "^5.2.2",
+        "@vitest/mocker": "5.1.0",
+        "chai": "^6.3.0",
+        "es-module-lexer": "^2.3.2",
+        "expect-type": "^1.4.0",
+        "magic-string": "^1.4.3",
+        "obug": "^3.0.0",
+        "picomatch": "^4.0.7",
+        "std-env": "^4.3.0",
+        "tinybench": "^6.2.2",
+        "tinyexec": "^1.3.1",
+        "tinyglobby": "^0.2.17",
+        "why-is-node-running": "3.2.1"
+      },
+      "bin": {
+        "vitest": "vitest.mjs"
+      },
+      "engines": {
+        "node": "^22.12.0 || ^24.0.0 || >=26.0.0"
+      },
+      "funding": {
+        "url": "https://opencollective.com/vitest"
+      },
+      "peerDependencies": {
+        "@edge-runtime/vm": "*",
+        "@opentelemetry/api": "^1.9.0",
+        "@types/node": "^22.0.0 || >=24.0.0",
+        "@vitest/browser-playwright": "5.1.0",
+        "@vitest/browser-preview": "5.1.0",
+        "@vitest/browser-webdriverio": "^5.0.0-beta.5 || >=5.0.0",
+        "@vitest/coverage-istanbul": "5.1.0",
+        "@vitest/coverage-v8": "5.1.0",
+        "@vitest/ui": "5.1.0",
+        "happy-dom": "*",
+        "jsdom": "*",
+        "vite": "^6.4.0 || ^7.0.0 || ^8.0.0"
+      },
+      "peerDependenciesMeta": {
+        "@edge-runtime/vm": {
+          "optional": true
+        },
+        "@opentelemetry/api": {
+          "optional": true
+        },
+        "@types/node": {
+          "optional": true
+        },
+        "@vitest/browser-playwright": {
+          "optional": true
+        },
+        "@vitest/browser-preview": {
+          "optional": true
+        },
+        "@vitest/browser-webdriverio": {
+          "optional": true
+        },
+        "@vitest/coverage-istanbul": {
+          "optional": true
+        },
+        "@vitest/coverage-v8": {
+          "optional": true
+        },
+        "@vitest/ui": {
+          "optional": true
+        },
+        "happy-dom": {
+          "optional": true
+        },
+        "jsdom": {
+          "optional": true
+        },
+        "vite": {
+          "optional": false
+        }
+      }
+    },
+    "node_modules/vitest/node_modules/magic-string": {
+      "version": "1.4.5",
+      "resolved": "https://registry.npmjs.org/magic-string/-/magic-string-1.4.5.tgz",
+      "integrity": "sha512-oLLC2+YvQUfAa+vxoufE/yc1icb87M9iXIRqAoR/2EhE/8cb3SF/+Gi0c2By1B+5Vz2e2vQtUvHiu1+63Znh+w==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@jridgewell/sourcemap-codec": "^1.6.0"
+      }
+    },
+    "node_modules/vitest/node_modules/obug": {
+      "version": "3.0.0",
+      "resolved": "https://registry.npmjs.org/obug/-/obug-3.0.0.tgz",
+      "integrity": "sha512-5vvB5+W7ePv+p3uqxi+RcW1XAzLW0/hxt3/4X4Lc4qHudzOhmBiBwOY6DRob4WnanAEGvNcLjF+KNOufrUoEQw==",
+      "dev": true,
+      "funding": [
+        "https://github.com/sponsors/sxzz",
+        "https://opencollective.com/debug"
+      ],
+      "license": "MIT",
+      "engines": {
+        "node": ">=12.20.0"
+      }
+    },
+    "node_modules/w3c-xmlserializer": {
+      "version": "6.0.0",
+      "resolved": "https://registry.npmjs.org/w3c-xmlserializer/-/w3c-xmlserializer-6.0.0.tgz",
+      "integrity": "sha512-4Nsy8K5Tr6SPDH9jhKJOHf7ChDrc1zufZTVSF7x72hwuEXBqxqk9G6cK+K2NRUtB3iELRJqjXb4JPDMBjMTl2Q==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "xml-name-validator": "^5.0.0"
+      },
+      "engines": {
+        "node": "^22.22.2 || ^24.15.0 || >=26.0.0"
+      }
+    },
+    "node_modules/weak-lru-cache": {
+      "version": "1.2.3",
+      "resolved": "https://registry.npmjs.org/weak-lru-cache/-/weak-lru-cache-1.2.3.tgz",
+      "integrity": "sha512-pF0uTATIDYJFeEX4GDD5zjOe2jU9EJbBRcpcGPonUcao7eSp2hl6VA0b2Ims9jisMX33x6zgnozvaBCEsXNGPw==",
+      "dev": true,
+      "license": "MIT",
+      "optional": true
+    },
+    "node_modules/webidl-conversions": {
+      "version": "8.0.1",
+      "resolved": "https://registry.npmjs.org/webidl-conversions/-/webidl-conversions-8.0.1.tgz",
+      "integrity": "sha512-BMhLD/Sw+GbJC21C/UgyaZX41nPt8bUTg+jWyDeg7e7YN4xOM05YPSIXceACnXVtqyEw/LMClUQMtMZ+PGGpqQ==",
+      "dev": true,
+      "license": "BSD-2-Clause",
+      "engines": {
+        "node": ">=20"
+      }
+    },
+    "node_modules/whatwg-mimetype": {
+      "version": "5.0.0",
+      "resolved": "https://registry.npmjs.org/whatwg-mimetype/-/whatwg-mimetype-5.0.0.tgz",
+      "integrity": "sha512-sXcNcHOC51uPGF0P/D4NVtrkjSU2fNsm9iog4ZvZJsL3rjoDAzXZhkm2MWt1y+PUdggKAYVoMAIYcs78wJ51Cw==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=20"
+      }
+    },
+    "node_modules/whatwg-url": {
+      "version": "17.3.0",
+      "resolved": "https://registry.npmjs.org/whatwg-url/-/whatwg-url-17.3.0.tgz",
+      "integrity": "sha512-KwOAJrpf+GTgBvcBQJcP38sMF0DsQKdwtG+TxM2pW44P6E5k0hDbWrDmyuJDIF0Uef0aQq0ZoJs+5oI+k8ddhg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "@exodus/bytes": "^1.16.0",
+        "tr46": "^7.0.0",
+        "webidl-conversions": "^8.0.1"
+      },
+      "engines": {
+        "node": "^22.14.0 || >=24.0.0"
+      }
+    },
+    "node_modules/which": {
+      "version": "2.0.2",
+      "resolved": "https://registry.npmjs.org/which/-/which-2.0.2.tgz",
+      "integrity": "sha512-BLI3Tl1TW3Pvl70l3yq3Y64i+awpwXqsGBYWkkqMtnbXgrMD+yj7rhW0kuEDxzJaYXGjEW5ogapKNMEKNMjibA==",
+      "dev": true,
+      "license": "ISC",
+      "dependencies": {
+        "isexe": "^2.0.0"
+      },
+      "bin": {
+        "node-which": "bin/node-which"
+      },
+      "engines": {
+        "node": ">= 8"
+      }
+    },
+    "node_modules/why-is-node-running": {
+      "version": "3.2.1",
+      "resolved": "https://registry.npmjs.org/why-is-node-running/-/why-is-node-running-3.2.1.tgz",
+      "integrity": "sha512-Tb2FUhB4vUsGQlfSquQLYkApkuPAFQXGFzxWKHHumVz2dK+X1RUm/HnID4+TfIGYJ1kTcwOaCk/buYCEJr6YjQ==",
+      "dev": true,
+      "license": "MIT",
+      "bin": {
+        "why-is-node-running": "cli.js"
+      },
+      "engines": {
+        "node": ">=20.11"
+      }
+    },
+    "node_modules/word-wrap": {
+      "version": "1.2.5",
+      "resolved": "https://registry.npmjs.org/word-wrap/-/word-wrap-1.2.5.tgz",
+      "integrity": "sha512-BN22B5eaMMI9UMtjrGd5g5eCYPpCPDUy0FJXbYsaT5zYxjFOckS53SQDE3pWkVoWpHXVb3BrYcEN4Twa55B5cA==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=0.10.0"
+      }
+    },
+    "node_modules/wrap-ansi": {
+      "version": "10.0.2",
+      "resolved": "https://registry.npmjs.org/wrap-ansi/-/wrap-ansi-10.0.2.tgz",
+      "integrity": "sha512-6OLRNZqRntVGBm26ghZ5eZhCuWWyOkRCSn8XsOIuq5stpCE/tjLbdozd93naILZig0lmD8ANfRwnhn0DLeXGlg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "ansi-styles": "^6.2.3",
+        "string-width": "^8.2.0"
+      },
+      "engines": {
+        "node": ">=20"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/wrap-ansi?sponsor=1"
+      }
+    },
+    "node_modules/wrap-ansi/node_modules/ansi-styles": {
+      "version": "6.2.3",
+      "resolved": "https://registry.npmjs.org/ansi-styles/-/ansi-styles-6.2.3.tgz",
+      "integrity": "sha512-4Dj6M28JB+oAH8kFkTLUo+a2jwOFkuqb3yucU0CANcRRUbxS0cP0nZYCGjcc3BNXwRIsUVmDGgzawme7zvJHvg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=12"
+      },
+      "funding": {
+        "url": "https://github.com/chalk/ansi-styles?sponsor=1"
+      }
+    },
+    "node_modules/xml-name-validator": {
+      "version": "5.0.0",
+      "resolved": "https://registry.npmjs.org/xml-name-validator/-/xml-name-validator-5.0.0.tgz",
+      "integrity": "sha512-EvGK8EJ3DhaHfbRlETOWAS5pO9MZITeauHKJyb8wyajUfQUenkIg2MvLDTZ4T/TgIcm3HU0TFBgWWboAZ30UHg==",
+      "dev": true,
+      "license": "Apache-2.0",
+      "engines": {
+        "node": ">=18"
+      }
+    },
+    "node_modules/xmlchars": {
+      "version": "2.2.0",
+      "resolved": "https://registry.npmjs.org/xmlchars/-/xmlchars-2.2.0.tgz",
+      "integrity": "sha512-JZnDKK8B0RCDw84FNdDAIpZK+JuJw+s7Lz8nksI7SIuU3UXJJslUthsi+uWBUYOwPFwW7W7PRLRfUKpxjtjFCw==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/xxhash-wasm": {
+      "version": "1.1.0",
+      "resolved": "https://registry.npmjs.org/xxhash-wasm/-/xxhash-wasm-1.1.0.tgz",
+      "integrity": "sha512-147y/6YNh+tlp6nd/2pWq38i9h6mz/EuQ6njIrmW8D1BS5nCqs0P6DG+m6zTGnNz5I+uhZ0SHxBs9BsPrwcKDA==",
+      "dev": true,
+      "license": "MIT"
+    },
+    "node_modules/y18n": {
+      "version": "5.0.8",
+      "resolved": "https://registry.npmjs.org/y18n/-/y18n-5.0.8.tgz",
+      "integrity": "sha512-0pfFzegeDWJHJIAmTLRP2DwHjdF5s7jo9tuztdQxAhINCdvS+3nGINqPd00AphqJR/0LhANUS6/+7SCb98YOfA==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": ">=10"
+      }
+    },
+    "node_modules/yargs": {
+      "version": "18.1.0",
+      "resolved": "https://registry.npmjs.org/yargs/-/yargs-18.1.0.tgz",
+      "integrity": "sha512-2rAgRKu54VsHkqI0/tYkmluGXHD4KW7yZoycuqDQ15QOTnc2VVfy0nN/1eMhnQLO00A+dwtK20xuCnc1YGeUyg==",
+      "dev": true,
+      "license": "MIT",
+      "dependencies": {
+        "cliui": "^9.0.1",
+        "escalade": "^3.1.1",
+        "get-caller-file": "^2.0.5",
+        "string-width": "^8.2.1",
+        "y18n": "^5.0.5",
+        "yargs-parser": "^22.0.0"
+      },
+      "engines": {
+        "node": "^20.19.0 || ^22.12.0 || >=23"
+      }
+    },
+    "node_modules/yargs-parser": {
+      "version": "22.0.0",
+      "resolved": "https://registry.npmjs.org/yargs-parser/-/yargs-parser-22.0.0.tgz",
+      "integrity": "sha512-rwu/ClNdSMpkSrUb+d6BRsSkLUq1fmfsY6TOpYzTwvwkg1/NRG85KBy3kq++A8LKQwX6lsu+aWad+2khvuXrqw==",
+      "dev": true,
+      "license": "ISC",
+      "engines": {
+        "node": "^20.19.0 || ^22.12.0 || >=23"
+      }
+    },
+    "node_modules/yocto-queue": {
+      "version": "0.1.0",
+      "resolved": "https://registry.npmjs.org/yocto-queue/-/yocto-queue-0.1.0.tgz",
+      "integrity": "sha512-rVksvsnNCdJ/ohGc6xgPwyN8eheCxsiLM8mxuE/t/mOVqJewPuO1miLpTHQiRgTKCLexL4MeAFVagts7HmNZ2Q==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=10"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/yoctocolors": {
+      "version": "2.2.0",
+      "resolved": "https://registry.npmjs.org/yoctocolors/-/yoctocolors-2.2.0.tgz",
+      "integrity": "sha512-xYqdZFUK/VYazNl/oCDYN+3WloWQwMfZxBoiNt6qNyk+xfOdi598muWE42rNZFp1kNOiqW936q5RhUdnpqElSg==",
+      "dev": true,
+      "license": "MIT",
+      "engines": {
+        "node": ">=18"
+      },
+      "funding": {
+        "url": "https://github.com/sponsors/sindresorhus"
+      }
+    },
+    "node_modules/zod": {
+      "version": "4.6.6",
+      "resolved": "https://registry.npmjs.org/zod/-/zod-4.6.6.tgz",
+      "integrity": "sha512-4UmzQUF5fxvfcYHlbjBmejU+w+hbDnWFx4aS8kBx7nPBHcO2SqPbpAG8snbdg+Xse4pRefR98hgjFgIMCI/UhA==",
+      "license": "MIT",
+      "funding": {
+        "url": "https://github.com/sponsors/colinhacks"
+      }
+    }
+  }
+}
diff --git a/src/Aries.Bookings.Web/package.json b/src/Aries.Bookings.Web/package.json
new file mode 100644
index 0000000..715f844
--- /dev/null
+++ b/src/Aries.Bookings.Web/package.json
@@ -0,0 +1,34 @@
+{
+  "name": "aries-bookings-web",
+  "version": "0.0.0",
+  "scripts": {
+    "ng": "ng",
+    "start": "ng serve --proxy-config proxy.conf.json",
+    "build": "ng build",
+    "test": "ng test --watch=false",
+    "lint": "ng lint"
+  },
+  "private": true,
+  "dependencies": {
+    "@angular/common": "22.2.6",
+    "@angular/compiler": "22.2.6",
+    "@angular/core": "22.2.6",
+    "@angular/forms": "22.2.6",
+    "@angular/platform-browser": "22.2.6",
+    "@angular/router": "22.2.6",
+    "rxjs": "7.8.2",
+    "tslib": "2.8.1"
+  },
+  "devDependencies": {
+    "@angular/build": "22.2.7",
+    "@angular/cli": "22.2.7",
+    "@angular/compiler-cli": "22.2.6",
+    "@eslint/js": "10.0.1",
+    "angular-eslint": "22.7.0",
+    "eslint": "10.15.0",
+    "jsdom": "31.0.1",
+    "typescript": "6.0.3",
+    "typescript-eslint": "8.72.1",
+    "vitest": "5.1.0"
+  }
+}
diff --git a/src/Aries.Bookings.Web/proxy.conf.json b/src/Aries.Bookings.Web/proxy.conf.json
new file mode 100644
index 0000000..e0a3dbc
--- /dev/null
+++ b/src/Aries.Bookings.Web/proxy.conf.json
@@ -0,0 +1,4 @@
+{
+  "/api": { "target": "http://localhost:5000", "secure": false },
+  "/health": { "target": "http://localhost:5000", "secure": false }
+}
diff --git a/src/Aries.Bookings.Web/public/favicon.ico b/src/Aries.Bookings.Web/public/favicon.ico
new file mode 100644
index 0000000..57614f9
Binary files /dev/null and b/src/Aries.Bookings.Web/public/favicon.ico differ
diff --git a/src/Aries.Bookings.Web/src/app/app.config.ts b/src/Aries.Bookings.Web/src/app/app.config.ts
new file mode 100644
index 0000000..e60fc79
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/app.config.ts
@@ -0,0 +1,10 @@
+import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
+import { provideRouter } from '@angular/router';
+import { routes } from './app.routes';
+
+export const appConfig: ApplicationConfig = {
+  providers: [
+    provideBrowserGlobalErrorListeners(),
+    provideRouter(routes)
+  ]
+};
diff --git a/src/Aries.Bookings.Web/src/app/app.html b/src/Aries.Bookings.Web/src/app/app.html
new file mode 100644
index 0000000..67e7bd4
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/app.html
@@ -0,0 +1 @@
+<router-outlet />
diff --git a/src/Aries.Bookings.Web/src/app/app.routes.ts b/src/Aries.Bookings.Web/src/app/app.routes.ts
new file mode 100644
index 0000000..dc39edb
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/app.routes.ts
@@ -0,0 +1,3 @@
+import { Routes } from '@angular/router';
+
+export const routes: Routes = [];
diff --git a/src/Aries.Bookings.Web/src/app/app.spec.ts b/src/Aries.Bookings.Web/src/app/app.spec.ts
new file mode 100644
index 0000000..ffb5a27
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/app.spec.ts
@@ -0,0 +1,10 @@
+import { TestBed } from '@angular/core/testing';
+import { App } from './app';
+
+describe('App', () => {
+  it('creates the shell with its router outlet', async () => {
+    await TestBed.configureTestingModule({ imports: [App] }).compileComponents();
+    const fixture = TestBed.createComponent(App);
+    expect(fixture.nativeElement.querySelector('router-outlet')).not.toBeNull();
+  });
+});
diff --git a/src/Aries.Bookings.Web/src/app/app.ts b/src/Aries.Bookings.Web/src/app/app.ts
new file mode 100644
index 0000000..5a00f8b
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/app.ts
@@ -0,0 +1,9 @@
+import { Component } from '@angular/core';
+import { RouterOutlet } from '@angular/router';
+
+@Component({
+  imports: [RouterOutlet],
+  selector: 'app-root',
+  templateUrl: './app.html',
+})
+export class App {}
diff --git a/src/Aries.Bookings.Web/src/index.html b/src/Aries.Bookings.Web/src/index.html
new file mode 100644
index 0000000..b81de58
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/index.html
@@ -0,0 +1,13 @@
+<!doctype html>
+<html lang="en">
+<head>
+  <meta charset="utf-8">
+  <title>AriesBookingsWeb</title>
+  <base href="/">
+  <meta name="viewport" content="width=device-width, initial-scale=1">
+  <link rel="icon" type="image/x-icon" href="favicon.ico">
+</head>
+<body>
+  <app-root></app-root>
+</body>
+</html>
diff --git a/src/Aries.Bookings.Web/src/main.ts b/src/Aries.Bookings.Web/src/main.ts
new file mode 100644
index 0000000..5df75f9
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/main.ts
@@ -0,0 +1,6 @@
+import { bootstrapApplication } from '@angular/platform-browser';
+import { appConfig } from './app/app.config';
+import { App } from './app/app';
+
+bootstrapApplication(App, appConfig)
+  .catch((err) => console.error(err));
diff --git a/src/Aries.Bookings.Web/src/styles.css b/src/Aries.Bookings.Web/src/styles.css
new file mode 100644
index 0000000..dd8dc2c
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/styles.css
@@ -0,0 +1,2 @@
+@import './app/kit/tokens.css';
+@import './app/kit/kit.css';
diff --git a/src/Aries.Bookings.Web/tsconfig.app.json b/src/Aries.Bookings.Web/tsconfig.app.json
new file mode 100644
index 0000000..cb151e1
--- /dev/null
+++ b/src/Aries.Bookings.Web/tsconfig.app.json
@@ -0,0 +1,14 @@
+/* To learn more about Typescript configuration file: https://www.typescriptlang.org/docs/handbook/tsconfig-json.html. */
+/* To learn more about Angular compiler options: https://angular.dev/reference/configs/angular-compiler-options. */
+{
+  "extends": "./tsconfig.json",
+  "compilerOptions": {
+    "types": []
+  },
+  "include": [
+    "src/**/*.ts"
+  ],
+  "exclude": [
+    "src/**/*.spec.ts"
+  ]
+}
diff --git a/src/Aries.Bookings.Web/tsconfig.json b/src/Aries.Bookings.Web/tsconfig.json
new file mode 100644
index 0000000..d2fbb9c
--- /dev/null
+++ b/src/Aries.Bookings.Web/tsconfig.json
@@ -0,0 +1,31 @@
+/* To learn more about Typescript configuration file: https://www.typescriptlang.org/docs/handbook/tsconfig-json.html. */
+/* To learn more about Angular compiler options: https://angular.dev/reference/configs/angular-compiler-options. */
+{
+  "compileOnSave": false,
+  "compilerOptions": {
+    "noImplicitOverride": true,
+    "noPropertyAccessFromIndexSignature": true,
+    "noImplicitReturns": true,
+    "noFallthroughCasesInSwitch": true,
+    "skipLibCheck": true,
+    "isolatedModules": true,
+    "experimentalDecorators": true,
+    "importHelpers": true,
+    "target": "ES2022",
+    "module": "preserve"
+  },
+  "angularCompilerOptions": {
+    "enableI18nLegacyMessageIdFormat": false,
+    "strictInjectionParameters": true,
+    "strictInputAccessModifiers": true
+  },
+  "files": [],
+  "references": [
+    {
+      "path": "./tsconfig.app.json"
+    },
+    {
+      "path": "./tsconfig.spec.json"
+    }
+  ]
+}
diff --git a/src/Aries.Bookings.Web/tsconfig.spec.json b/src/Aries.Bookings.Web/tsconfig.spec.json
new file mode 100644
index 0000000..9c8efb9
--- /dev/null
+++ b/src/Aries.Bookings.Web/tsconfig.spec.json
@@ -0,0 +1,14 @@
+/* To learn more about Typescript configuration file: https://www.typescriptlang.org/docs/handbook/tsconfig-json.html. */
+/* To learn more about Angular compiler options: https://angular.dev/reference/configs/angular-compiler-options. */
+{
+  "extends": "./tsconfig.json",
+  "compilerOptions": {
+    "types": [
+      "vitest/globals"
+    ]
+  },
+  "include": [
+    "src/**/*.d.ts",
+    "src/**/*.spec.ts"
+  ]
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Aries.Bookings.Api.Tests.csproj b/tests/Aries.Bookings.Api.Tests/Aries.Bookings.Api.Tests.csproj
new file mode 100644
index 0000000..6e1f8a3
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Aries.Bookings.Api.Tests.csproj
@@ -0,0 +1,17 @@
+<Project Sdk="Microsoft.NET.Sdk">
+  <PropertyGroup>
+    <IsPackable>false</IsPackable>
+    <OutputType>Exe</OutputType>
+    <UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>
+  </PropertyGroup>
+  <ItemGroup>
+    <ProjectReference Include="..\..\src\Aries.Bookings.Api\Aries.Bookings.Api.csproj" />
+    <ProjectReference Include="..\..\src\Aries.Bookings.Persistence\Aries.Bookings.Persistence.csproj" />
+  </ItemGroup>
+  <ItemGroup>
+    <PackageReference Include="xunit.v3" />
+    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" />
+    <PackageReference Include="Testcontainers.PostgreSql" />
+    <PackageReference Include="Microsoft.Extensions.TimeProvider.Testing" />
+  </ItemGroup>
+</Project>
diff --git a/tests/Aries.Bookings.Api.Tests/Builders/TestResourceBuilder.cs b/tests/Aries.Bookings.Api.Tests/Builders/TestResourceBuilder.cs
new file mode 100644
index 0000000..2a32840
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Builders/TestResourceBuilder.cs
@@ -0,0 +1,82 @@
+namespace Aries.Bookings.Api.Tests.Builders;
+
+public sealed record TestResource(
+    Guid Id,
+    string Type,
+    string Name,
+    string Location,
+    string Description,
+    int? Seats,
+    IReadOnlyList<string> Features,
+    string? Plate,
+    bool IsRetired,
+    DateTimeOffset? RetiredAt);
+
+/// <summary>An active room by default (names distinct from the seed's and api-contract's examples).</summary>
+public sealed class TestResourceBuilder
+{
+    private Guid id = new("0193b2c0-0000-7000-8000-000000000401");
+    private string type = "Room";
+    private string name = "Larch";
+    private string location = "Test floor 2";
+    private string description = "Corner room by the lifts";
+    private int? seats = 6;
+    private string[] features = ["Screen", "Whiteboard"];
+    private string? plate;
+    private bool isRetired;
+    private DateTimeOffset? retiredAt;
+
+    public TestResourceBuilder WithId(Guid value)
+    {
+        id = value;
+        return this;
+    }
+
+    public TestResourceBuilder WithName(string value)
+    {
+        name = value;
+        return this;
+    }
+
+    public TestResourceBuilder WithLocation(string value)
+    {
+        location = value;
+        return this;
+    }
+
+    public TestResourceBuilder WithDescription(string value)
+    {
+        description = value;
+        return this;
+    }
+
+    public TestResourceBuilder WithSeats(int value)
+    {
+        seats = value;
+        return this;
+    }
+
+    public TestResourceBuilder WithFeatures(params string[] values)
+    {
+        features = values;
+        return this;
+    }
+
+    public TestResourceBuilder AsCar(string carPlate, int carSeats)
+    {
+        type = "Car";
+        seats = carSeats;
+        features = [];
+        plate = carPlate;
+        return this;
+    }
+
+    public TestResourceBuilder Retired(DateTimeOffset at)
+    {
+        isRetired = true;
+        retiredAt = at;
+        return this;
+    }
+
+    public TestResource Build() => new(id, type, name, location, description, seats, features, plate, isRetired, retiredAt);
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Builders/TestUserBuilder.cs b/tests/Aries.Bookings.Api.Tests/Builders/TestUserBuilder.cs
new file mode 100644
index 0000000..a7452b3
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Builders/TestUserBuilder.cs
@@ -0,0 +1,74 @@
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Api.Tests.Builders;
+
+public sealed record TestUser(
+    Guid Id,
+    string Name,
+    string Email,
+    string Password,
+    Role Role,
+    IReadOnlyList<string> Flags,
+    bool IsActive)
+{
+    public bool IsDriver => Flags.Contains("driver");
+}
+
+/// <summary>
+/// An active Member with no flags by default. Emails are already normalised (data-model C1) and use
+/// example.org, distinct from the seed's example.com accounts. Tests in one class override Id and Email.
+/// </summary>
+public sealed class TestUserBuilder
+{
+    private Guid id = new("0193b2c0-0000-7000-8000-000000000301");
+    private string name = "Rowan Pike";
+    private string email = "rowan.pike@example.org";
+    private string password = "Rowan-Test-Pass-41";
+    private Role role = Role.Member;
+    private string[] flags = [];
+    private bool isActive = true;
+
+    public TestUserBuilder WithId(Guid value)
+    {
+        id = value;
+        return this;
+    }
+
+    public TestUserBuilder WithName(string value)
+    {
+        name = value;
+        return this;
+    }
+
+    public TestUserBuilder WithEmail(string normalisedValue)
+    {
+        email = normalisedValue;
+        return this;
+    }
+
+    public TestUserBuilder WithPassword(string value)
+    {
+        password = value;
+        return this;
+    }
+
+    public TestUserBuilder WithRole(Role value)
+    {
+        role = value;
+        return this;
+    }
+
+    public TestUserBuilder WithFlags(params string[] values)
+    {
+        flags = values;
+        return this;
+    }
+
+    public TestUserBuilder Inactive()
+    {
+        isActive = false;
+        return this;
+    }
+
+    public TestUser Build() => new(id, name, email, password, role, flags, isActive);
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Demo/DemoAccountsEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Demo/DemoAccountsEndpointTests.cs
new file mode 100644
index 0000000..dcf6146
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Demo/DemoAccountsEndpointTests.cs
@@ -0,0 +1,148 @@
+using System.Net;
+using System.Net.Http.Json;
+using System.Text;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Domain.Users;
+using Npgsql;
+
+namespace Aries.Bookings.Api.Tests.Demo;
+
+/// <summary>
+/// The demo picker with <c>Demo:PickerEnabled=true</c> (architecture C9, api-contract C8.1): <c>GET /api/demo-accounts</c>
+/// and <c>POST /api/demo-sessions</c>, both anonymous. Seeding is off in tests, so each test inserts its users;
+/// a demo user is one flagged <c>demo</c>. At most 6 demo sign-in requests in this class (rate limit 10 a minute).
+/// </summary>
+public sealed class DemoAccountsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private static StringContent RawJson(string json) => new(json, Encoding.UTF8, "application/json");
+
+    private async Task<HashSet<Guid>> DemoUserIdsInTheDatabaseAsync(CancellationToken ct)
+    {
+        await using var connection = await factory.OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand("SELECT id FROM users WHERE 'demo' = ANY(flags)", connection);
+        await using var reader = await command.ExecuteReaderAsync(ct);
+        var ids = new HashSet<Guid>();
+        while (await reader.ReadAsync(ct))
+        {
+            ids.Add(reader.GetGuid(0));
+        }
+
+        return ids;
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_accounts_list_exactly_the_demo_flagged_users_without_a_token()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var demoAdmin = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000601"))
+            .WithName("Greta Vale").WithEmail("greta.vale@example.org").WithRole(Role.Admin).WithFlags("demo").Build();
+        var demoMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000602"))
+            .WithName("Theo Marsh").WithEmail("theo.marsh@example.org").WithFlags("driver", "demo").Build();
+        var plainMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000603"))
+            .WithName("Wren Adler").WithEmail("wren.adler@example.org").WithFlags("driver").Build();
+        await factory.InsertUserAsync(demoAdmin, ct);
+        await factory.InsertUserAsync(demoMember, ct);
+        await factory.InsertUserAsync(plainMember, ct);
+
+        var response = await factory.CreateClient().GetAsync("/api/demo-accounts", ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var accounts = (await Json.ReadAsync(response, ct)).EnumerateArray().ToList();
+        var listed = accounts.ToDictionary(account => Json.Property(account, "userId").GetGuid());
+        Assert.Equal(await DemoUserIdsInTheDatabaseAsync(ct), listed.Keys.ToHashSet());
+        Assert.DoesNotContain(plainMember.Id, listed.Keys);
+        Assert.Equal("Greta Vale", Json.String(listed[demoAdmin.Id], "name"));
+        Assert.Equal("Admin", Json.String(listed[demoAdmin.Id], "role"));
+        Assert.Equal("Theo Marsh", Json.String(listed[demoMember.Id], "name"));
+        Assert.Equal("Member", Json.String(listed[demoMember.Id], "role"));
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_as_the_demo_member_is_201_with_a_member_session()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var demoMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000611"))
+            .WithName("Odile Frey").WithEmail("odile.frey@example.org").WithFlags("demo").Build();
+        await factory.InsertUserAsync(demoMember, ct);
+
+        var response = await factory.CreateClient().PostAsJsonAsync("/api/demo-sessions", new { userId = demoMember.Id }, ct);
+
+        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
+        var session = await Json.ReadAsync(response, ct);
+        Assert.Equal("2026-11-24T17:00:00Z", Json.String(session, "expiresAt"));
+        ReadBack.AssertUser(Json.Property(session, "user"), demoMember);
+        await ReadBack.AssertMeAsync(factory.CreateClientWithToken(Json.String(session, "accessToken")!), demoMember, ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_as_the_demo_admin_is_201_with_an_admin_session()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var demoAdmin = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000612"))
+            .WithName("Pell Garner").WithEmail("pell.garner@example.org").WithRole(Role.Admin).WithFlags("demo").Build();
+        await factory.InsertUserAsync(demoAdmin, ct);
+
+        var response = await factory.CreateClient().PostAsJsonAsync("/api/demo-sessions", new { userId = demoAdmin.Id }, ct);
+
+        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
+        var session = await Json.ReadAsync(response, ct);
+        Assert.Equal("Admin", Json.String(Json.Property(session, "user"), "role"));
+        await ReadBack.AssertMeAsync(factory.CreateClientWithToken(Json.String(session, "accessToken")!), demoAdmin, ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_for_a_user_without_the_demo_flag_is_404()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var plainMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000613"))
+            .WithEmail("ula.brandt@example.org").WithFlags("driver").Build();
+        await factory.InsertUserAsync(plainMember, ct);
+
+        var response = await factory.CreateClient().PostAsJsonAsync("/api/demo-sessions", new { userId = plainMember.Id }, ct);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-2", ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_for_an_unknown_user_is_404()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        await factory.AssertTableExistsAsync("users", ct);
+
+        var response = await factory.CreateClient().PostAsJsonAsync(
+            "/api/demo-sessions", new { userId = new Guid("0193b2c0-0000-7000-8000-0000000006ff") }, ct);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-2", ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Demo_sign_in_with_a_userId_that_is_not_a_guid_is_400()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().PostAsync("/api/demo-sessions", RawJson("""{"userId":"theo"}"""), ct);
+
+        var errors = await Problem.AssertValidationAsync(response, ct);
+        Assert.True(Problem.NamesField(errors, "userId"), $"errors{{}} should name userId: {errors}");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Demo_sign_in_with_an_unknown_field_is_400()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().PostAsync(
+            "/api/demo-sessions", RawJson("""{"userId":"0193b2c0-0000-7000-8000-000000000611","role":"Admin"}"""), ct);
+
+        var errors = await Problem.AssertValidationAsync(response, ct);
+        Assert.True(Problem.NamesField(errors, "role"), $"errors{{}} should name role: {errors}");
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Demo/DemoPickerOffTests.cs b/tests/Aries.Bookings.Api.Tests/Demo/DemoPickerOffTests.cs
new file mode 100644
index 0000000..e6feab6
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Demo/DemoPickerOffTests.cs
@@ -0,0 +1,38 @@
+using System.Net;
+using System.Net.Http.Json;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Api.Tests.Support;
+
+namespace Aries.Bookings.Api.Tests.Demo;
+
+/// <summary>Api-contract C3.7: with <c>Demo:PickerEnabled=false</c> the two demo routes return 404.</summary>
+public sealed class DemoPickerOffTests(DemoPickerOffApiFactory factory) : IClassFixture<DemoPickerOffApiFactory>
+{
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_accounts_are_404_when_the_picker_is_off()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var demoMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000621"))
+            .WithEmail("theo.marsh@example.org").WithFlags("demo").Build();
+        await factory.InsertUserAsync(demoMember, ct);
+
+        var response = await factory.CreateClient().GetAsync("/api/demo-accounts", ct);
+
+        await Problem.AssertAsync(response, HttpStatusCode.NotFound, ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_is_404_when_the_picker_is_off_even_for_a_demo_user()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var demoMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000622"))
+            .WithEmail("odile.frey@example.org").WithFlags("demo").Build();
+        await factory.InsertUserAsync(demoMember, ct);
+
+        var response = await factory.CreateClient().PostAsJsonAsync("/api/demo-sessions", new { userId = demoMember.Id }, ct);
+
+        await Problem.AssertAsync(response, HttpStatusCode.NotFound, ct);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Demo/DemoSessionsRateLimitTests.cs b/tests/Aries.Bookings.Api.Tests/Demo/DemoSessionsRateLimitTests.cs
new file mode 100644
index 0000000..501d018
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Demo/DemoSessionsRateLimitTests.cs
@@ -0,0 +1,30 @@
+using System.Net;
+using System.Net.Http.Json;
+using Aries.Bookings.Api.Tests.Support;
+
+namespace Aries.Bookings.Api.Tests.Demo;
+
+/// <summary>Api-contract C3.8: <c>POST /api/demo-sessions</c> allows 10 a minute per client IP, then 429.</summary>
+public sealed class DemoSessionsRateLimitTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Eleventh_demo_sign_in_within_a_minute_is_429_rate_limited_with_Retry_After()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var client = factory.CreateClient();
+        var attempt = new { userId = new Guid("0193b2c0-0000-7000-8000-0000000007ff") };
+
+        for (var i = 1; i <= 10; i++)
+        {
+            var allowed = await client.PostAsJsonAsync("/api/demo-sessions", attempt, ct);
+            Assert.Equal(HttpStatusCode.NotFound, allowed.StatusCode);
+        }
+
+        var limited = await client.PostAsJsonAsync("/api/demo-sessions", attempt, ct);
+
+        var body = await Problem.AssertAsync(limited, HttpStatusCode.TooManyRequests, ct);
+        Assert.Equal("/problems/rate-limited", Json.String(body, "type"));
+        Assert.NotNull(limited.Headers.RetryAfter);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Errors/ProblemDetailsTests.cs b/tests/Aries.Bookings.Api.Tests/Errors/ProblemDetailsTests.cs
new file mode 100644
index 0000000..17b061e
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Errors/ProblemDetailsTests.cs
@@ -0,0 +1,180 @@
+using System.Net;
+using System.Text.Json;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Api.Tests.Errors;
+
+/// <summary>
+/// API-2 through the real pipeline (api-contract C2, C3.4; architecture C5): ToProblem and ProblemCatalog map each
+/// <c>ViolationKind</c> to its status, the 422 lists every violation, the auth handler writes 401/403 as problems,
+/// and unexpected errors are generic. Driven by <see cref="ProbeController"/>, as F2 has no route of its own that
+/// returns these.
+/// </summary>
+public sealed class ProblemDetailsTests(ProbeApiFactory factory) : IClassFixture<ProbeApiFactory>
+{
+    private Task<HttpResponseMessage> GetAnonymousAsync(string path) =>
+        factory.CreateClient().GetAsync(path, TestContext.Current.CancellationToken);
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    [Trait("Rule", "API-2")]
+    public async Task Member_on_an_admin_route_is_403_naming_USER_2()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var member = await factory.SignInAs(Role.Member);
+
+        var response = await member.Client.GetAsync("/api/test-probe/admin-only", ct);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Admin_on_an_admin_route_is_200()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var admin = await factory.SignInAs(Role.Admin);
+
+        var response = await admin.Client.GetAsync("/api/test-probe/admin-only", ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Admin_route_without_a_token_is_401_naming_USER_2()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/admin-only");
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-2")]
+    public async Task NotFound_violation_is_404_with_its_rule_and_message()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/violations/not-found");
+
+        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-2", ct);
+        Assert.Equal("No user 0193b2c0 exists. Check the id and try again.", Json.String(body, "detail"));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-2")]
+    public async Task Forbidden_violation_is_403_with_its_rule()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/violations/forbidden");
+
+        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
+        Assert.Equal("Members can't do this. Ask an Admin.", Json.String(body, "detail"));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-2")]
+    public async Task Conflict_violation_is_409_with_its_extensions_on_the_body_and_no_violations_list()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/violations/conflict");
+
+        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", ct);
+        Assert.Equal("Larch is booked 10:00-11:00 on Tue 24 Nov. Pick another time or another room.", Json.String(body, "detail"));
+        var conflict = Json.Property(body, "conflict");
+        Assert.Equal("2026-11-24T10:00:00Z", Json.String(conflict, "start"));
+        Assert.Equal("2026-11-24T11:00:00Z", Json.String(conflict, "end"));
+        Assert.False(Json.Has(body, "violations"), "Only a 422 carries violations[] (architecture C5.3).");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-2")]
+    public async Task One_business_rule_violation_is_422_with_its_message_and_a_one_entry_violations_list()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/violations/one-business-rule");
+
+        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", ct);
+        Assert.Equal("5 h asked; Larch allows at most 4 h. Shorten the booking.", Json.String(body, "detail"));
+        var violation = Assert.Single(Json.Array(body, "violations"));
+        Assert.Equal("CON-1", Json.String(violation, "ruleId"));
+        Assert.Equal("5 h asked; Larch allows at most 4 h. Shorten the booking.", Json.String(violation, "detail"));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-2")]
+    public async Task Two_business_rule_violations_are_one_422_listing_both_in_rule_order()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/violations/two-business-rules");
+
+        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", ct);
+        Assert.Equal("2 rules failed.", Json.String(body, "detail"));
+        var violations = Json.Array(body, "violations");
+        Assert.Equal(["CON-1", "CON-4"], violations.Select(violation => Json.String(violation, "ruleId")));
+        Assert.Equal("Larch opens Mon-Fri 08:00-19:00; 18:00-23:00 ends outside it.", Json.String(violations[1], "detail"));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-2")]
+    public async Task Concurrency_conflict_is_409_problems_concurrency_without_a_ruleId()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/exceptions/concurrency");
+
+        var body = await Problem.AssertAsync(response, HttpStatusCode.Conflict, ct);
+        Assert.Equal("/problems/concurrency", Json.String(body, "type"));
+        Assert.False(Json.Has(body, "ruleId"), "A stale-xmin conflict names no rule (architecture C5.4).");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-2")]
+    public async Task Unexpected_exception_is_500_with_a_generic_body_that_hides_the_exception()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/exceptions/unexpected");
+
+        var body = await Problem.AssertAsync(response, HttpStatusCode.InternalServerError, ct);
+        var text = body.GetRawText();
+        Assert.DoesNotContain(ProbeController.ExceptionText, text, StringComparison.Ordinal);
+        Assert.DoesNotContain(ProbeController.SecretInException, text, StringComparison.Ordinal);
+        Assert.DoesNotContain(nameof(InvalidOperationException), text, StringComparison.Ordinal);
+    }
+
+    [Fact]
+    public async Task Unexpected_exception_is_logged_with_secrets_redacted()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAnonymousAsync("/api/test-probe/exceptions/unexpected");
+
+        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
+        var lines = factory.Logs.Lines;
+        Assert.Contains(lines, line => line.Contains(ProbeController.ExceptionText, StringComparison.Ordinal)
+            && line.Contains("[redacted]", StringComparison.Ordinal));
+        Assert.DoesNotContain(lines, line => line.Contains(ProbeController.SecretInException, StringComparison.Ordinal));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-2")]
+    [Trait("Rule", "API-3")]
+    public async Task Unknown_api_path_is_a_404_problem_not_the_web_app()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var member = await factory.SignInAs(Role.Member);
+
+        var response = await member.Client.GetAsync("/api/no-such-collection", ct);
+
+        var body = await Problem.AssertAsync(response, HttpStatusCode.NotFound, ct);
+        Assert.Equal(JsonValueKind.Object, body.ValueKind);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/GlobalUsings.cs b/tests/Aries.Bookings.Api.Tests/GlobalUsings.cs
new file mode 100644
index 0000000..c802f44
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/GlobalUsings.cs
@@ -0,0 +1 @@
+global using Xunit;
diff --git a/tests/Aries.Bookings.Api.Tests/Me/MeEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Me/MeEndpointTests.cs
new file mode 100644
index 0000000..48700f0
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Me/MeEndpointTests.cs
@@ -0,0 +1,60 @@
+using System.Net;
+using System.Net.Http.Headers;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Api.Tests.Me;
+
+/// <summary><c>GET /api/me</c> (api-contract C8.1): any signed-in user; 401 without a valid token (C3.4).</summary>
+public sealed class MeEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    [Trait("Rule", "API-2")]
+    public async Task Me_without_a_token_is_401_unauthenticated_naming_USER_2()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().GetAsync("/api/me", ct);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Me_with_a_malformed_token_is_401_unauthenticated_naming_USER_2()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var client = factory.CreateClient();
+        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not-a-jwt");
+
+        var response = await client.GetAsync("/api/me", ct);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Me_returns_the_signed_in_member_with_the_driver_flag_as_isDriver()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var member = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000801"))
+            .WithName("Ula Brandt").WithEmail("ula.brandt@example.org").WithFlags("driver").Build();
+        var signedIn = await factory.SignInAs(member);
+
+        await ReadBack.AssertMeAsync(signedIn.Client, member, ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Me_returns_the_signed_in_admin_with_role_Admin()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var admin = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000802"))
+            .WithName("Greta Vale").WithEmail("greta.vale@example.org").WithRole(Role.Admin).Build();
+        var signedIn = await factory.SignInAs(admin);
+
+        await ReadBack.AssertMeAsync(signedIn.Client, admin, ct);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Platform/CacheControlTests.cs b/tests/Aries.Bookings.Api.Tests/Platform/CacheControlTests.cs
new file mode 100644
index 0000000..f9ff1d6
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Platform/CacheControlTests.cs
@@ -0,0 +1,74 @@
+using System.Net;
+using System.Net.Http.Json;
+using System.Text;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Api.Tests.Platform;
+
+/// <summary>Every <c>/api/...</c> response, success or problem, carries <c>Cache-Control: no-store</c>.</summary>
+public sealed class CacheControlTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private static void AssertNoStore(HttpResponseMessage response, HttpStatusCode expectedStatus)
+    {
+        Assert.Equal(expectedStatus, response.StatusCode);
+        Assert.True(response.Headers.CacheControl?.NoStore == true, $"Expected Cache-Control: no-store on {(int)response.StatusCode}.");
+    }
+
+    [Fact]
+    public async Task Sign_in_201_and_me_200_are_no_store()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var user = factory.NewUser(Role.Member);
+        await factory.InsertUserAsync(user, ct);
+
+        var signIn = await factory.CreateClient().PostAsJsonAsync("/api/sessions", new { email = user.Email, password = user.Password }, ct);
+        AssertNoStore(signIn, HttpStatusCode.Created);
+        var token = Json.String(await Json.ReadAsync(signIn, ct), "accessToken")!;
+        var me = await factory.CreateClientWithToken(token).GetAsync("/api/me", ct);
+
+        AssertNoStore(me, HttpStatusCode.OK);
+    }
+
+    [Fact]
+    public async Task Unauthenticated_401_is_no_store()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().GetAsync("/api/me", ct);
+
+        AssertNoStore(response, HttpStatusCode.Unauthorized);
+    }
+
+    [Fact]
+    public async Task Shape_error_400_is_no_store()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().PostAsync(
+            "/api/sessions", new StringContent("""{"email":"a@example.org","password":"x","extra":1}""", Encoding.UTF8, "application/json"), ct);
+
+        AssertNoStore(response, HttpStatusCode.BadRequest);
+    }
+
+    [Fact]
+    public async Task Demo_accounts_200_is_no_store()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().GetAsync("/api/demo-accounts", ct);
+
+        AssertNoStore(response, HttpStatusCode.OK);
+    }
+
+    [Fact]
+    public async Task Unknown_api_path_404_is_no_store()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var member = await factory.SignInAs(Role.Member);
+
+        var response = await member.Client.GetAsync("/api/no-such-collection", ct);
+
+        AssertNoStore(response, HttpStatusCode.NotFound);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Platform/HealthEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Platform/HealthEndpointTests.cs
new file mode 100644
index 0000000..e041856
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Platform/HealthEndpointTests.cs
@@ -0,0 +1,33 @@
+using System.Net;
+using Aries.Bookings.Api.Tests.Support;
+
+namespace Aries.Bookings.Api.Tests.Platform;
+
+/// <summary>
+/// Api-contract C6, deployment C13: <c>/health</c> proves the process is up and touches no database, so it answers
+/// with app traffic pointed at a closed port; <c>/health/ready</c> does check the database (architecture C11).
+/// </summary>
+public sealed class HealthEndpointTests(UnreachableAppDatabaseApiFactory factory) : IClassFixture<UnreachableAppDatabaseApiFactory>
+{
+    [Fact]
+    public async Task Health_answers_200_ok_without_a_token_while_the_app_database_is_unreachable()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().GetAsync("/health", ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var body = await Json.ReadAsync(response, ct);
+        Assert.Equal("ok", Json.String(body, "status"));
+    }
+
+    [Fact]
+    public async Task Health_ready_reports_unhealthy_while_the_app_database_is_unreachable()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().GetAsync("/health/ready", ct);
+
+        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Platform/MigrationTests.cs b/tests/Aries.Bookings.Api.Tests/Platform/MigrationTests.cs
new file mode 100644
index 0000000..ebecb88
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Platform/MigrationTests.cs
@@ -0,0 +1,153 @@
+using Aries.Bookings.Api.Tests.Support;
+using Npgsql;
+
+namespace Aries.Bookings.Api.Tests.Platform;
+
+/// <summary>
+/// DATA-1 (architecture C11, data-model C4, C6, C11, C12): starting the app applies the real EF migrations to an
+/// empty Postgres database; the F2 migration creates btree_gist and the first tables as data-model defines them.
+/// </summary>
+public sealed class MigrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private async Task<T> ScalarAsync<T>(string sql, CancellationToken ct)
+    {
+        _ = factory.Services; // start the app: migrations run before it listens
+        await using var connection = await factory.OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand(sql, connection);
+        return (T)(await command.ExecuteScalarAsync(ct))!;
+    }
+
+    private async Task<Dictionary<string, (string Type, bool Nullable)>> ColumnsAsync(string table, CancellationToken ct)
+    {
+        _ = factory.Services;
+        await using var connection = await factory.OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand(
+            "SELECT column_name, data_type, is_nullable FROM information_schema.columns WHERE table_schema = 'public' AND table_name = @table",
+            connection);
+        command.Parameters.AddWithValue("table", table);
+        await using var reader = await command.ExecuteReaderAsync(ct);
+        var columns = new Dictionary<string, (string, bool)>(StringComparer.Ordinal);
+        while (await reader.ReadAsync(ct))
+        {
+            columns[reader.GetString(0)] = (reader.GetString(1), reader.GetString(2) == "YES");
+        }
+
+        return columns;
+    }
+
+    private static void AssertColumn(Dictionary<string, (string Type, bool Nullable)> columns, string name, string type, bool nullable)
+    {
+        Assert.True(columns.ContainsKey(name), $"Missing column {name}; found: {string.Join(", ", columns.Keys)}.");
+        Assert.Equal((type, nullable), columns[name]);
+    }
+
+    private async Task<bool> UniqueIndexExistsAsync(string table, string index, CancellationToken ct) =>
+        await ScalarAsync<bool>(
+            $"SELECT EXISTS (SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND tablename = '{table}' AND indexname = '{index}' AND indexdef LIKE 'CREATE UNIQUE INDEX%')",
+            ct);
+
+    [Fact]
+    [Trait("Rule", "DATA-1")]
+    public async Task App_start_applies_the_migrations_and_records_them()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var historyExists = await ScalarAsync<bool>("SELECT to_regclass('public.\"__EFMigrationsHistory\"') IS NOT NULL", ct);
+
+        Assert.True(historyExists, "No __EFMigrationsHistory table: the app did not run MigrateAsync at start (DATA-1).");
+        var applied = await ScalarAsync<long>("SELECT count(*) FROM \"__EFMigrationsHistory\"", ct);
+        Assert.True(applied >= 1, "No migration was recorded as applied.");
+    }
+
+    [Fact]
+    [Trait("Rule", "DATA-1")]
+    public async Task First_migration_installs_btree_gist()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var installed = await ScalarAsync<long>("SELECT count(*) FROM pg_extension WHERE extname = 'btree_gist'", ct);
+
+        Assert.Equal(1, installed);
+    }
+
+    [Fact]
+    [Trait("Rule", "DATA-1")]
+    public async Task Users_table_has_the_data_model_columns()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var columns = await ColumnsAsync("users", ct);
+
+        AssertColumn(columns, "id", "uuid", false);
+        AssertColumn(columns, "name", "text", false);
+        AssertColumn(columns, "email", "text", false);
+        AssertColumn(columns, "password_hash", "text", false);
+        AssertColumn(columns, "role", "text", false);
+        AssertColumn(columns, "flags", "ARRAY", false);
+        AssertColumn(columns, "is_active", "boolean", false);
+        AssertColumn(columns, "created_at", "timestamp with time zone", false);
+        Assert.True(await UniqueIndexExistsAsync("users", "ux_users_email", ct), "Missing unique index ux_users_email.");
+    }
+
+    [Fact]
+    [Trait("Rule", "DATA-1")]
+    public async Task Resources_table_has_the_data_model_columns()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var columns = await ColumnsAsync("resources", ct);
+
+        AssertColumn(columns, "id", "uuid", false);
+        AssertColumn(columns, "type_code", "text", false);
+        AssertColumn(columns, "name", "text", false);
+        AssertColumn(columns, "name_key", "text", false);
+        AssertColumn(columns, "location", "text", false);
+        AssertColumn(columns, "description", "text", false);
+        AssertColumn(columns, "seats", "integer", true);
+        AssertColumn(columns, "features", "ARRAY", false);
+        AssertColumn(columns, "plate", "text", true);
+        AssertColumn(columns, "is_retired", "boolean", false);
+        AssertColumn(columns, "retired_at", "timestamp with time zone", true);
+        AssertColumn(columns, "created_at", "timestamp with time zone", false);
+        Assert.True(
+            await UniqueIndexExistsAsync("resources", "ux_resources_type_name", ct),
+            "Missing unique index ux_resources_type_name.");
+    }
+
+    [Fact]
+    [Trait("Rule", "DATA-1")]
+    public async Task Migration_inserts_the_room_car_and_catering_resource_types()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        await factory.AssertTableExistsAsync("resource_types", ct);
+
+        var rows = await ScalarAsync<string>(
+            "SELECT string_agg(code || ':' || is_time_exclusive, ',' ORDER BY code) FROM resource_types", ct);
+
+        Assert.Equal("Car:true,Catering:false,Room:true", rows);
+    }
+
+    [Fact]
+    [Trait("Rule", "DATA-1")]
+    public async Task Idempotency_keys_table_has_its_user_and_key_primary_key()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var columns = await ColumnsAsync("idempotency_keys", ct);
+
+        AssertColumn(columns, "user_id", "uuid", false);
+        AssertColumn(columns, "key", "text", false);
+        AssertColumn(columns, "request_hash", "text", false);
+        AssertColumn(columns, "status_code", "integer", true);
+        AssertColumn(columns, "response_body", "text", true);
+        AssertColumn(columns, "expires_at", "timestamp with time zone", false);
+        var primaryKey = await ScalarAsync<string>(
+            """
+            SELECT string_agg(a.attname, ',' ORDER BY array_position(i.indkey, a.attnum))
+            FROM pg_index i JOIN pg_attribute a ON a.attrelid = i.indrelid AND a.attnum = ANY(i.indkey)
+            WHERE i.indrelid = 'public.idempotency_keys'::regclass AND i.indisprimary
+            """,
+            ct);
+        Assert.Equal("user_id,key", primaryKey);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Platform/OpenApiDocumentTests.cs b/tests/Aries.Bookings.Api.Tests/Platform/OpenApiDocumentTests.cs
new file mode 100644
index 0000000..94ba610
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Platform/OpenApiDocumentTests.cs
@@ -0,0 +1,95 @@
+using System.Net;
+using System.Text.Json;
+using Aries.Bookings.Api.Tests.Support;
+
+namespace Aries.Bookings.Api.Tests.Platform;
+
+/// <summary>
+/// API-1 (api-contract C7, C10.2; testing C6): the OpenAPI document and the Scalar page are public, and the document
+/// lists every [F2] route with each status it returns.
+/// </summary>
+public sealed class OpenApiDocumentTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private async Task<JsonElement> DocumentAsync(CancellationToken ct)
+    {
+        var response = await factory.CreateClient().GetAsync("/openapi/v1.json", ct);
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        return await Json.ReadAsync(response, ct);
+    }
+
+    private static void AssertOperation(JsonElement document, string path, string method, params string[] statuses)
+    {
+        var paths = Json.Property(document, "paths");
+        Assert.True(Json.Has(paths, path), $"OpenAPI has no path {path}.");
+        var item = Json.Property(paths, path);
+        Assert.True(Json.Has(item, method), $"OpenAPI has no {method.ToUpperInvariant()} {path}.");
+        var responses = Json.Property(Json.Property(item, method), "responses");
+        var declared = responses.EnumerateObject().Select(response => response.Name).ToHashSet();
+        Assert.All(statuses, status => Assert.Contains(status, declared));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    public async Task OpenApi_document_is_200_without_a_token()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var document = await DocumentAsync(ct);
+
+        Assert.StartsWith("3.", Json.String(document, "openapi"));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    public async Task Scalar_reference_at_docs_is_200_without_a_token()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().GetAsync("/docs", ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    public async Task OpenApi_lists_each_F2_route_with_its_statuses()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var document = await DocumentAsync(ct);
+
+        AssertOperation(document, "/api/sessions", "post", "201", "400", "401", "429");
+        AssertOperation(document, "/api/demo-accounts", "get", "200", "404");
+        AssertOperation(document, "/api/demo-sessions", "post", "201", "400", "404", "429");
+        AssertOperation(document, "/api/me", "get", "200", "401");
+        AssertOperation(document, "/api/resources", "get", "200", "400", "401");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    public async Task OpenApi_declares_a_bearer_security_scheme()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var document = await DocumentAsync(ct);
+
+        var schemes = Json.Property(Json.Property(document, "components"), "securitySchemes");
+        Assert.Contains(schemes.EnumerateObject(), scheme =>
+            string.Equals(Json.String(scheme.Value, "type"), "http", StringComparison.OrdinalIgnoreCase)
+            && string.Equals(Json.String(scheme.Value, "scheme"), "bearer", StringComparison.OrdinalIgnoreCase));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    public async Task OpenApi_leaves_out_health()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var document = await DocumentAsync(ct);
+
+        var paths = Json.Property(document, "paths").EnumerateObject().Select(path => path.Name).ToList();
+        Assert.NotEmpty(paths);
+        Assert.DoesNotContain(paths, path => path.StartsWith("/health", StringComparison.Ordinal));
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Resources/ListResourcesEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Resources/ListResourcesEndpointTests.cs
new file mode 100644
index 0000000..bc376d4
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Resources/ListResourcesEndpointTests.cs
@@ -0,0 +1,164 @@
+using System.Net;
+using System.Text.Json;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Api.Tests.Resources;
+
+/// <summary>
+/// <c>GET /api/resources</c> (api-contract C8.3): any signed-in user; members never see retired resources. Each test
+/// inserts its own rows and asserts only on them, so the shared class database doesn't couple the tests.
+/// </summary>
+public sealed class ListResourcesEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private static readonly DateTimeOffset RetiredAt = TestClock.Now.AddDays(-10);
+
+    private async Task<IReadOnlyList<JsonElement>> ListAsync(HttpClient client, string query, CancellationToken ct)
+    {
+        var response = await client.GetAsync("/api/resources" + query, ct);
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        return Json.Array(await Json.ReadAsync(response, ct), "items");
+    }
+
+    private static bool Lists(IReadOnlyList<JsonElement> items, Guid id) =>
+        items.Any(item => Json.Property(item, "id").GetGuid() == id);
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Resources_without_a_token_are_401_naming_USER_2()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().GetAsync("/api/resources", ct);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Member_lists_active_rooms_and_cars_with_their_fields_on_a_first_page_of_25()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var room = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000901"))
+            .WithName("Larch").WithLocation("Test floor 2").WithDescription("Corner room by the lifts")
+            .WithSeats(6).WithFeatures("Screen", "Whiteboard").Build();
+        var car = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000902"))
+            .WithName("Test Car 9").WithLocation("Test car park").WithDescription("Hybrid estate")
+            .AsCar("TE57 CAR", 4).Build();
+        await factory.InsertResourceAsync(room, ct);
+        await factory.InsertResourceAsync(car, ct);
+        var member = await factory.SignInAs(Role.Member);
+
+        var response = await member.Client.GetAsync("/api/resources", ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var page = await Json.ReadAsync(response, ct);
+        Assert.Equal(1, Json.Property(page, "page").GetInt32());
+        Assert.Equal(25, Json.Property(page, "pageSize").GetInt32());
+        var items = Json.Array(page, "items");
+        Assert.Equal(items.Count, Json.Property(page, "totalCount").GetInt32());
+        ReadBack.AssertListed(items, room);
+        ReadBack.AssertListed(items, car);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Member_never_sees_a_retired_resource()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var retired = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000911"))
+            .WithName("Old Annexe").Retired(RetiredAt).Build();
+        await factory.InsertResourceAsync(retired, ct);
+        var member = await factory.SignInAs(Role.Member);
+
+        var items = await ListAsync(member.Client, string.Empty, ct);
+
+        Assert.False(Lists(items, retired.Id));
+        Assert.All(items, item => Assert.False(Json.Property(item, "retired").GetBoolean()));
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Member_asking_for_retired_resources_still_never_sees_them()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var retired = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000921"))
+            .WithName("Disused Loft").Retired(RetiredAt).Build();
+        await factory.InsertResourceAsync(retired, ct);
+        var member = await factory.SignInAs(Role.Member);
+
+        var items = await ListAsync(member.Client, "?includeRetired=true", ct);
+
+        Assert.False(Lists(items, retired.Id));
+        Assert.All(items, item => Assert.False(Json.Property(item, "retired").GetBoolean()));
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Admin_asking_for_retired_resources_sees_them_marked_retired()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var retired = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000931"))
+            .WithName("Former Studio").WithSeats(10).WithFeatures("VideoConference").Retired(RetiredAt).Build();
+        await factory.InsertResourceAsync(retired, ct);
+        var admin = await factory.SignInAs(Role.Admin);
+
+        var items = await ListAsync(admin.Client, "?includeRetired=true", ct);
+
+        ReadBack.AssertListed(items, retired);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Admin_not_asking_for_retired_resources_does_not_see_them()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var retired = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000941"))
+            .WithName("Closed Booth").Retired(RetiredAt).Build();
+        await factory.InsertResourceAsync(retired, ct);
+        var admin = await factory.SignInAs(Role.Admin);
+
+        var items = await ListAsync(admin.Client, string.Empty, ct);
+
+        Assert.False(Lists(items, retired.Id));
+    }
+
+    [Fact]
+    public async Task Type_filter_lists_only_resources_of_that_type()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var car = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000951"))
+            .WithName("Test Van 3").AsCar("TE57 VAN", 3).Build();
+        var room = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000952"))
+            .WithName("Rowan").Build();
+        await factory.InsertResourceAsync(car, ct);
+        await factory.InsertResourceAsync(room, ct);
+        var member = await factory.SignInAs(Role.Member);
+
+        var items = await ListAsync(member.Client, "?type=Car", ct);
+
+        ReadBack.AssertListed(items, car);
+        Assert.False(Lists(items, room.Id));
+        Assert.All(items, item => Assert.Equal("Car", Json.String(item, "type")));
+    }
+
+    [Fact]
+    public async Task Page_size_1_returns_one_item_and_the_full_total()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        await factory.InsertResourceAsync(new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000961")).WithName("Birch").Build(), ct);
+        await factory.InsertResourceAsync(new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000962")).WithName("Cedar").Build(), ct);
+        var admin = await factory.SignInAs(Role.Admin);
+        var all = await ListAsync(admin.Client, "?pageSize=100", ct);
+
+        var response = await admin.Client.GetAsync("/api/resources?page=2&pageSize=1", ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var page = await Json.ReadAsync(response, ct);
+        Assert.Single(Json.Array(page, "items"));
+        Assert.Equal(2, Json.Property(page, "page").GetInt32());
+        Assert.Equal(1, Json.Property(page, "pageSize").GetInt32());
+        Assert.Equal(all.Count, Json.Property(page, "totalCount").GetInt32());
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Resources/ListResourcesQueryValidationTests.cs b/tests/Aries.Bookings.Api.Tests/Resources/ListResourcesQueryValidationTests.cs
new file mode 100644
index 0000000..7089ae9
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Resources/ListResourcesQueryValidationTests.cs
@@ -0,0 +1,97 @@
+using System.Net;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Api.Tests.Resources;
+
+/// <summary>
+/// API-3 on <c>GET /api/resources</c>: bad enums, integer enums, unknown query parameters and an out-of-range page
+/// are 400 shape errors (api-contract C2.6); <c>pageSize</c> runs 1..100 and <c>page</c> starts at 1 (C9).
+/// </summary>
+public sealed class ListResourcesQueryValidationTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private async Task<HttpResponseMessage> GetAsMemberAsync(string query)
+    {
+        var member = await factory.SignInAs(Role.Member);
+        return await member.Client.GetAsync("/api/resources" + query, TestContext.Current.CancellationToken);
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Unknown_type_name_is_400_naming_type()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAsMemberAsync("?type=Boat");
+
+        var errors = await Problem.AssertValidationAsync(response, ct);
+        Assert.True(Problem.NamesField(errors, "type"), $"errors{{}} should name type: {errors}");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Integer_type_value_is_400()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAsMemberAsync("?type=1");
+
+        await Problem.AssertValidationAsync(response, ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Unknown_query_parameter_is_400_naming_it()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAsMemberAsync("?colour=red");
+
+        var errors = await Problem.AssertValidationAsync(response, ct);
+        Assert.True(Problem.NamesField(errors, "colour"), $"errors{{}} should name colour: {errors}");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Page_size_101_is_400()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAsMemberAsync("?pageSize=101");
+
+        var errors = await Problem.AssertValidationAsync(response, ct);
+        Assert.True(Problem.NamesField(errors, "pageSize"), $"errors{{}} should name pageSize: {errors}");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Page_size_100_is_allowed()
+    {
+        var response = await GetAsMemberAsync("?pageSize=100");
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Page_size_0_is_400()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAsMemberAsync("?pageSize=0");
+
+        await Problem.AssertValidationAsync(response, ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Page_0_is_400()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await GetAsMemberAsync("?page=0");
+
+        var errors = await Problem.AssertValidationAsync(response, ct);
+        Assert.True(Problem.NamesField(errors, "page"), $"errors{{}} should name page: {errors}");
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Sessions/SessionsEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Sessions/SessionsEndpointTests.cs
new file mode 100644
index 0000000..a5a8f4f
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Sessions/SessionsEndpointTests.cs
@@ -0,0 +1,142 @@
+using System.Net;
+using System.Net.Http.Json;
+using System.Text;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Api.Tests.Sessions;
+
+/// <summary>
+/// <c>POST /api/sessions</c> (api-contract C8.1, architecture C9). The route is rate-limited to 10 a minute per
+/// client, so this class sends at most 9 sign-in requests in total.
+/// </summary>
+public sealed class SessionsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private static StringContent RawJson(string json) => new(json, Encoding.UTF8, "application/json");
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_with_the_right_password_is_201_with_a_session_for_that_user()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000501"))
+            .WithName("Ines Okoro").WithEmail("ines.okoro@example.org").WithPassword("Ines-Pass-77")
+            .WithRole(Role.Admin).WithFlags("driver").Build();
+        await factory.InsertUserAsync(user, ct);
+
+        var response = await factory.CreateClient().PostAsJsonAsync(
+            "/api/sessions", new { email = "ines.okoro@example.org", password = "Ines-Pass-77" }, ct);
+
+        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
+        var session = await Json.ReadAsync(response, ct);
+        var token = Json.String(session, "accessToken");
+        Assert.NotNull(token);
+        Assert.Equal(3, token.Split('.').Length);
+        Assert.Equal("2026-11-24T17:00:00Z", Json.String(session, "expiresAt"));
+        ReadBack.AssertUser(Json.Property(session, "user"), user);
+        await ReadBack.AssertMeAsync(factory.CreateClientWithToken(token), user, ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_matches_the_email_ignoring_case_and_surrounding_spaces()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000502"))
+            .WithName("Theo Marsh").WithEmail("theo.marsh@example.org").WithPassword("Theo-Pass-12").Build();
+        await factory.InsertUserAsync(user, ct);
+
+        var response = await factory.CreateClient().PostAsJsonAsync(
+            "/api/sessions", new { email = "  Theo.Marsh@Example.ORG ", password = "Theo-Pass-12" }, ct);
+
+        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
+        ReadBack.AssertUser(Json.Property(await Json.ReadAsync(response, ct), "user"), user);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    [Trait("Rule", "API-2")]
+    public async Task Sign_in_with_a_wrong_password_is_401_naming_USER_2()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000503"))
+            .WithEmail("wren.adler@example.org").WithPassword("Wren-Pass-30").Build();
+        await factory.InsertUserAsync(user, ct);
+
+        var response = await factory.CreateClient().PostAsJsonAsync(
+            "/api/sessions", new { email = "wren.adler@example.org", password = "wren-pass-30" }, ct);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_with_an_unknown_email_gets_the_same_401_body_as_a_wrong_password()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000504"))
+            .WithEmail("odile.frey@example.org").WithPassword("Odile-Pass-58").Build();
+        await factory.InsertUserAsync(user, ct);
+        var client = factory.CreateClient();
+
+        var wrongPassword = await client.PostAsJsonAsync(
+            "/api/sessions", new { email = "odile.frey@example.org", password = "Not-Her-Pass-1" }, ct);
+        var unknownEmail = await client.PostAsJsonAsync(
+            "/api/sessions", new { email = "nobody.here@example.org", password = "Not-Her-Pass-1" }, ct);
+
+        var wrongBody = await Problem.AssertRuleAsync(wrongPassword, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+        var unknownBody = await Problem.AssertRuleAsync(unknownEmail, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+        Assert.Equal(Json.String(wrongBody, "title"), Json.String(unknownBody, "title"));
+        Assert.Equal(Json.String(wrongBody, "detail"), Json.String(unknownBody, "detail"));
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_of_a_deactivated_user_gets_the_same_401_body_as_a_wrong_password()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000505"))
+            .WithEmail("pell.garner@example.org").WithPassword("Pell-Pass-64").Inactive().Build();
+        await factory.InsertUserAsync(user, ct);
+        var client = factory.CreateClient();
+
+        var wrongPassword = await client.PostAsJsonAsync(
+            "/api/sessions", new { email = "pell.garner@example.org", password = "Not-His-Pass-2" }, ct);
+        var deactivated = await client.PostAsJsonAsync(
+            "/api/sessions", new { email = "pell.garner@example.org", password = "Pell-Pass-64" }, ct);
+
+        var wrongBody = await Problem.AssertRuleAsync(wrongPassword, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+        var deactivatedBody = await Problem.AssertRuleAsync(deactivated, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+        Assert.Equal(Json.String(wrongBody, "title"), Json.String(deactivatedBody, "title"));
+        Assert.Equal(Json.String(wrongBody, "detail"), Json.String(deactivatedBody, "detail"));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Sign_in_with_an_unknown_field_is_400_without_a_ruleId()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().PostAsync(
+            "/api/sessions",
+            RawJson("""{"email":"ines.okoro@example.org","password":"Ines-Pass-77","rememberMe":true}"""),
+            ct);
+
+        var errors = await Problem.AssertValidationAsync(response, ct);
+        Assert.True(Problem.NamesField(errors, "rememberMe"), $"errors{{}} should name rememberMe: {errors}");
+    }
+
+    [Fact]
+    [Trait("Rule", "API-3")]
+    public async Task Sign_in_without_a_password_is_400_naming_the_password()
+    {
+        var ct = TestContext.Current.CancellationToken;
+
+        var response = await factory.CreateClient().PostAsync(
+            "/api/sessions", RawJson("""{"email":"ines.okoro@example.org"}"""), ct);
+
+        var errors = await Problem.AssertValidationAsync(response, ct);
+        Assert.True(Problem.NamesField(errors, "password"), $"errors{{}} should name password: {errors}");
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Sessions/SessionsRateLimitTests.cs b/tests/Aries.Bookings.Api.Tests/Sessions/SessionsRateLimitTests.cs
new file mode 100644
index 0000000..ed42cb1
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Sessions/SessionsRateLimitTests.cs
@@ -0,0 +1,30 @@
+using System.Net;
+using System.Net.Http.Json;
+using Aries.Bookings.Api.Tests.Support;
+
+namespace Aries.Bookings.Api.Tests.Sessions;
+
+/// <summary>Api-contract C3.8: <c>POST /api/sessions</c> allows 10 a minute per client IP, then 429.</summary>
+public sealed class SessionsRateLimitTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Eleventh_sign_in_within_a_minute_is_429_rate_limited_with_Retry_After()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var client = factory.CreateClient();
+        var attempt = new { email = "nobody.here@example.org", password = "Not-A-Pass-9" };
+
+        for (var i = 1; i <= 10; i++)
+        {
+            var allowed = await client.PostAsJsonAsync("/api/sessions", attempt, ct);
+            Assert.Equal(HttpStatusCode.Unauthorized, allowed.StatusCode);
+        }
+
+        var limited = await client.PostAsJsonAsync("/api/sessions", attempt, ct);
+
+        var body = await Problem.AssertAsync(limited, HttpStatusCode.TooManyRequests, ct);
+        Assert.Equal("/problems/rate-limited", Json.String(body, "type"));
+        Assert.NotNull(limited.Headers.RetryAfter);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Sessions/TokenLifetimeTests.cs b/tests/Aries.Bookings.Api.Tests/Sessions/TokenLifetimeTests.cs
new file mode 100644
index 0000000..4e1f972
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Sessions/TokenLifetimeTests.cs
@@ -0,0 +1,38 @@
+using System.Net;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Api.Tests.Sessions;
+
+/// <summary>
+/// Architecture C9: tokens last <c>Auth:TokenHours</c> (8) with 1 minute of clock skew, read on the injected clock.
+/// These tests advance <c>factory.Clock</c>, so they have their own class; each measures from the clock it reads.
+/// </summary>
+public sealed class TokenLifetimeTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Token_still_works_7_hours_59_minutes_after_sign_in()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var signedIn = await factory.SignInAs(Role.Member);
+
+        factory.Clock.Advance(TimeSpan.FromHours(8) - TimeSpan.FromMinutes(1));
+        var response = await signedIn.Client.GetAsync("/api/me", ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Token_is_refused_8_hours_2_minutes_after_sign_in()
+    {
+        var ct = TestContext.Current.CancellationToken;
+        var signedIn = await factory.SignInAs(Role.Member);
+
+        factory.Clock.Advance(TimeSpan.FromHours(8) + TimeSpan.FromMinutes(2));
+        var response = await signedIn.Client.GetAsync("/api/me", ct);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/ApiFactory.cs b/tests/Aries.Bookings.Api.Tests/Support/ApiFactory.cs
new file mode 100644
index 0000000..b1fd1a5
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/ApiFactory.cs
@@ -0,0 +1,186 @@
+using System.Net;
+using System.Net.Http.Headers;
+using System.Net.Http.Json;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Ports;
+using Microsoft.AspNetCore.Hosting;
+using Microsoft.AspNetCore.Mvc.Testing;
+using Microsoft.AspNetCore.TestHost;
+using Microsoft.Extensions.DependencyInjection;
+using Microsoft.Extensions.DependencyInjection.Extensions;
+using Microsoft.Extensions.Time.Testing;
+using Npgsql;
+
+namespace Aries.Bookings.Api.Tests.Support;
+
+public sealed record SignedInUser(HttpClient Client, TestUser User, string AccessToken);
+
+/// <summary>
+/// Testing C5: one factory (and one database, <c>t_&lt;class&gt;_&lt;8 hex&gt;</c>) per test class. App start runs the
+/// real migrations against it. The clock is a <see cref="FakeTimeProvider"/> at <see cref="TestClock.Now"/>.
+/// </summary>
+public class ApiFactory(PostgresFixture postgres) : WebApplicationFactory<Program>, IAsyncLifetime
+{
+    /// <summary>A test-only HS256 key (≥ 32 bytes). Not a secret: it signs nothing outside this test run.</summary>
+    public const string TestSigningKey = "aries-bookings-api-tests-only-signing-key-0123456789";
+
+    private int sequence;
+
+    public FakeTimeProvider Clock { get; } = new(TestClock.Now);
+
+    /// <summary>The class's own database; also <c>ConnectionStrings:Migrations</c>.</summary>
+    public string DatabaseConnectionString { get; private set; } = string.Empty;
+
+    protected virtual bool DemoPickerEnabled => true;
+
+    /// <summary><c>ConnectionStrings:Bookings</c> (app traffic). The health tests point it at a closed port.</summary>
+    protected virtual string AppConnectionString => DatabaseConnectionString;
+
+    public async ValueTask InitializeAsync()
+    {
+        var className = TestContext.Current.TestClass?.TestClassSimpleName ?? "class";
+        var safe = new string(className.ToLowerInvariant().Where(char.IsAsciiLetterOrDigit).ToArray());
+        var name = $"t_{safe[..Math.Min(safe.Length, 40)]}_{Guid.NewGuid().ToString("N")[..8]}";
+        DatabaseConnectionString = await postgres.CreateDatabaseAsync(name, TestContext.Current.CancellationToken);
+    }
+
+    protected virtual void ConfigureExtraTestServices(IServiceCollection services)
+    {
+    }
+
+    protected override void ConfigureWebHost(IWebHostBuilder builder)
+    {
+        builder.UseEnvironment("Testing");
+        builder.UseSetting("ConnectionStrings:Bookings", AppConnectionString);
+        builder.UseSetting("ConnectionStrings:Migrations", DatabaseConnectionString);
+        builder.UseSetting("Auth:SigningKey", TestSigningKey);
+        builder.UseSetting("Seed:Enabled", "false");
+        builder.UseSetting("Demo:PickerEnabled", DemoPickerEnabled ? "true" : "false");
+        builder.ConfigureTestServices(services =>
+        {
+            services.RemoveAll<TimeProvider>();
+            services.AddSingleton<TimeProvider>(Clock);
+            ConfigureExtraTestServices(services);
+        });
+    }
+
+    public int NextNumber() => Interlocked.Increment(ref sequence);
+
+    public async Task<NpgsqlConnection> OpenDatabaseAsync(CancellationToken ct)
+    {
+        var connection = new NpgsqlConnection(DatabaseConnectionString);
+        await connection.OpenAsync(ct);
+        return connection;
+    }
+
+    /// <summary>Fails on an assertion (not an SQL error) when the F2 migration has not created the table.</summary>
+    public async Task AssertTableExistsAsync(string table, CancellationToken ct)
+    {
+        _ = Services; // start the host, so its start-up migrations have run
+        await using var connection = await OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand("SELECT to_regclass(@name) IS NOT NULL", connection);
+        command.Parameters.AddWithValue("name", "public." + table);
+        var exists = (bool)(await command.ExecuteScalarAsync(ct))!;
+        Assert.True(exists, $"Table '{table}' does not exist: the migrations did not run at app start (DATA-1).");
+    }
+
+    /// <summary>A user unique within this factory (id, name and email from a counter, never random).</summary>
+    public TestUser NewUser(Role role, params string[] flags)
+    {
+        var n = NextNumber();
+        return new TestUserBuilder()
+            .WithId(new Guid($"0193b2c1-0000-7000-8000-{n:x12}"))
+            .WithName($"Test {role} {n}")
+            .WithEmail($"test.{role.ToString().ToLowerInvariant()}.{n}@example.org")
+            .WithPassword($"Test-{role}-Pass-{n}")
+            .WithRole(role)
+            .WithFlags(flags)
+            .Build();
+    }
+
+    /// <summary>Inserts a user row as data-model C6 defines it, its password hashed by the app's own hasher.</summary>
+    public async Task InsertUserAsync(TestUser user, CancellationToken ct)
+    {
+        await AssertTableExistsAsync("users", ct);
+        string hash;
+        using (var scope = Services.CreateScope())
+        {
+            var hasher = scope.ServiceProvider.GetService<IPasswordHasher>();
+            Assert.NotNull(hasher);
+            hash = hasher.Hash(user.Password);
+        }
+
+        await using var connection = await OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand(
+            """
+            INSERT INTO users (id, name, email, password_hash, role, flags, is_active, created_at)
+            VALUES (@id, @name, @email, @hash, @role, @flags, @active, @created)
+            """,
+            connection);
+        command.Parameters.AddWithValue("id", user.Id);
+        command.Parameters.AddWithValue("name", user.Name);
+        command.Parameters.AddWithValue("email", user.Email);
+        command.Parameters.AddWithValue("hash", hash);
+        command.Parameters.AddWithValue("role", user.Role.ToString());
+        command.Parameters.AddWithValue("flags", user.Flags.ToArray());
+        command.Parameters.AddWithValue("active", user.IsActive);
+        command.Parameters.AddWithValue("created", TestClock.Now);
+        await command.ExecuteNonQueryAsync(ct);
+    }
+
+    /// <summary>Inserts a resource row as data-model C6 defines it (the type rows come from the migration).</summary>
+    public async Task InsertResourceAsync(TestResource resource, CancellationToken ct)
+    {
+        await AssertTableExistsAsync("resources", ct);
+        await using var connection = await OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand(
+            """
+            INSERT INTO resources (id, type_code, name, name_key, location, description, seats, features, plate,
+                                   is_retired, retired_at, created_at)
+            VALUES (@id, @type, @name, @nameKey, @location, @description, @seats, @features, @plate,
+                    @retired, @retiredAt, @created)
+            """,
+            connection);
+        command.Parameters.AddWithValue("id", resource.Id);
+        command.Parameters.AddWithValue("type", resource.Type);
+        command.Parameters.AddWithValue("name", resource.Name);
+        command.Parameters.AddWithValue("nameKey", resource.Name.Trim().ToLowerInvariant());
+        command.Parameters.AddWithValue("location", resource.Location);
+        command.Parameters.AddWithValue("description", resource.Description);
+        command.Parameters.Add(new NpgsqlParameter<int?>("seats", resource.Seats));
+        command.Parameters.AddWithValue("features", resource.Features.ToArray());
+        command.Parameters.Add(new NpgsqlParameter<string?>("plate", resource.Plate));
+        command.Parameters.AddWithValue("retired", resource.IsRetired);
+        command.Parameters.Add(new NpgsqlParameter<DateTimeOffset?>("retiredAt", resource.RetiredAt));
+        command.Parameters.AddWithValue("created", TestClock.Now);
+        await command.ExecuteNonQueryAsync(ct);
+    }
+
+    /// <summary>Testing C5: inserts a user and signs in through the real <c>POST /api/sessions</c>.</summary>
+    public async Task<SignedInUser> SignInAs(Role role, params string[] flags)
+    {
+        var user = NewUser(role, flags);
+        return await SignInAs(user);
+    }
+
+    public async Task<SignedInUser> SignInAs(TestUser user)
+    {
+        var ct = TestContext.Current.CancellationToken;
+        await InsertUserAsync(user, ct);
+        var response = await CreateClient().PostAsJsonAsync(
+            "/api/sessions", new { email = user.Email, password = user.Password }, ct);
+        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
+        var session = await Json.ReadAsync(response, ct);
+        var token = Json.String(session, "accessToken");
+        Assert.False(string.IsNullOrWhiteSpace(token));
+        return new SignedInUser(CreateClientWithToken(token!), user, token!);
+    }
+
+    public HttpClient CreateClientWithToken(string token)
+    {
+        var client = CreateClient();
+        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
+        return client;
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/CapturingLoggerProvider.cs b/tests/Aries.Bookings.Api.Tests/Support/CapturingLoggerProvider.cs
new file mode 100644
index 0000000..4e0c715
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/CapturingLoggerProvider.cs
@@ -0,0 +1,29 @@
+using System.Collections.Concurrent;
+using Microsoft.Extensions.Logging;
+
+namespace Aries.Bookings.Api.Tests.Support;
+
+/// <summary>Captures every log line the app writes (message and exception text), as a real sink would print it.</summary>
+public sealed class CapturingLoggerProvider : ILoggerProvider
+{
+    private readonly ConcurrentQueue<string> lines = new();
+
+    public IReadOnlyList<string> Lines => [.. lines];
+
+    public ILogger CreateLogger(string categoryName) => new CapturingLogger(categoryName, lines);
+
+    public void Dispose()
+    {
+    }
+
+    private sealed class CapturingLogger(string category, ConcurrentQueue<string> lines) : ILogger
+    {
+        public IDisposable? BeginScope<TState>(TState state)
+            where TState : notnull => null;
+
+        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;
+
+        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
+            lines.Enqueue($"{logLevel} {category}: {formatter(state, exception)} {exception}");
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/Factories.cs b/tests/Aries.Bookings.Api.Tests/Support/Factories.cs
new file mode 100644
index 0000000..7d81b19
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/Factories.cs
@@ -0,0 +1,31 @@
+using Microsoft.Extensions.DependencyInjection;
+using Microsoft.Extensions.Logging;
+
+namespace Aries.Bookings.Api.Tests.Support;
+
+/// <summary><c>Demo:PickerEnabled=false</c>: the two demo routes answer 404 (api-contract C3.7).</summary>
+public sealed class DemoPickerOffApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
+{
+    protected override bool DemoPickerEnabled => false;
+}
+
+/// <summary>
+/// App traffic (<c>ConnectionStrings:Bookings</c>) points at a closed port; migrations still run on the class's
+/// database, so the app starts. <c>/health</c> must answer anyway (api-contract C6).
+/// </summary>
+public sealed class UnreachableAppDatabaseApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
+{
+    protected override string AppConnectionString => "Host=127.0.0.1;Port=1;Database=unreachable;Username=unreachable;Timeout=2";
+}
+
+/// <summary>Adds <see cref="ProbeController"/> and captures the app's log lines.</summary>
+public sealed class ProbeApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
+{
+    public CapturingLoggerProvider Logs { get; } = new();
+
+    protected override void ConfigureExtraTestServices(IServiceCollection services)
+    {
+        services.AddControllers().AddApplicationPart(typeof(ProbeController).Assembly);
+        services.AddSingleton<ILoggerProvider>(Logs);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/Json.cs b/tests/Aries.Bookings.Api.Tests/Support/Json.cs
new file mode 100644
index 0000000..bea7e9b
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/Json.cs
@@ -0,0 +1,38 @@
+using System.Text.Json;
+
+namespace Aries.Bookings.Api.Tests.Support;
+
+/// <summary>Reads response bodies as raw JSON, so the tests check the wire contract and not the Api's DTO types.</summary>
+public static class Json
+{
+    public static async Task<JsonElement> ReadAsync(HttpResponseMessage response, CancellationToken ct)
+    {
+        var text = await response.Content.ReadAsStringAsync(ct);
+        Assert.False(string.IsNullOrWhiteSpace(text), $"Expected a JSON body, got an empty one ({(int)response.StatusCode}).");
+        using var document = JsonDocument.Parse(text);
+        return document.RootElement.Clone();
+    }
+
+    public static JsonElement Property(JsonElement element, string name)
+    {
+        Assert.Equal(JsonValueKind.Object, element.ValueKind);
+        Assert.True(element.TryGetProperty(name, out var value), $"Expected property '{name}' in {element}.");
+        return value;
+    }
+
+    public static bool Has(JsonElement element, string name) =>
+        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out _);
+
+    public static string? String(JsonElement element, string name)
+    {
+        var value = Property(element, name);
+        return value.ValueKind == JsonValueKind.Null ? null : value.GetString();
+    }
+
+    public static IReadOnlyList<JsonElement> Array(JsonElement element, string name)
+    {
+        var value = Property(element, name);
+        Assert.Equal(JsonValueKind.Array, value.ValueKind);
+        return [.. value.EnumerateArray()];
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/PostgresFixture.cs b/tests/Aries.Bookings.Api.Tests/Support/PostgresFixture.cs
new file mode 100644
index 0000000..501d273
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/PostgresFixture.cs
@@ -0,0 +1,30 @@
+using Aries.Bookings.Api.Tests.Support;
+using Npgsql;
+using Testcontainers.PostgreSql;
+
+[assembly: AssemblyFixture(typeof(PostgresFixture))]
+
+namespace Aries.Bookings.Api.Tests.Support;
+
+/// <summary>Testing C5: one postgres:17 container per test run; each test class gets its own database in it.</summary>
+public sealed class PostgresFixture : IAsyncLifetime
+{
+    private readonly PostgreSqlContainer container = new PostgreSqlBuilder("postgres:17").Build();
+
+    public async ValueTask InitializeAsync() => await container.StartAsync(TestContext.Current.CancellationToken);
+
+    public async ValueTask DisposeAsync() => await container.DisposeAsync();
+
+    /// <summary>Creates an empty database and returns a connection string pointing at it.</summary>
+    public async Task<string> CreateDatabaseAsync(string name, CancellationToken ct)
+    {
+        await using (var connection = new NpgsqlConnection(container.GetConnectionString()))
+        {
+            await connection.OpenAsync(ct);
+            await using var create = new NpgsqlCommand($"CREATE DATABASE \"{name}\"", connection);
+            await create.ExecuteNonQueryAsync(ct);
+        }
+
+        return new NpgsqlConnectionStringBuilder(container.GetConnectionString()) { Database = name }.ConnectionString;
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/ProbeController.cs b/tests/Aries.Bookings.Api.Tests/Support/ProbeController.cs
new file mode 100644
index 0000000..0d4d86c
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/ProbeController.cs
@@ -0,0 +1,69 @@
+using Aries.Bookings.Api.Errors;
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Services;
+using Microsoft.AspNetCore.Authorization;
+using Microsoft.AspNetCore.Mvc;
+
+namespace Aries.Bookings.Api.Tests.Support;
+
+/// <summary>
+/// A test-only controller, added to the app only by <see cref="ProbeApiFactory"/>. F2 has no Admin-only route and
+/// no route that returns each violation kind, so this drives the real pipeline (auth handler, ToProblem,
+/// ProblemCatalog, exception handler, JSON options) with fixed inputs.
+/// </summary>
+[ApiController]
+[Route("api/test-probe")]
+public sealed class ProbeController : ControllerBase
+{
+    public const string SecretInException = "sk-probe12345678";
+    public const string ExceptionText = "Probe failure with database password text";
+
+    [HttpGet("admin-only")]
+    [Authorize(Roles = "Admin")]
+    public IActionResult AdminOnly() => Ok(new { reached = "admin-only" });
+
+    [HttpGet("violations/not-found")]
+    [AllowAnonymous]
+    public IActionResult NotFoundViolation() => this.ToProblem(
+        [new RuleViolation("USER-2", ViolationKind.NotFound, "No user 0193b2c0 exists. Check the id and try again.")]);
+
+    [HttpGet("violations/forbidden")]
+    [AllowAnonymous]
+    public IActionResult ForbiddenViolation() => this.ToProblem(
+        [new RuleViolation("USER-2", ViolationKind.Forbidden, "Members can't do this. Ask an Admin.")]);
+
+    [HttpGet("violations/conflict")]
+    [AllowAnonymous]
+    public IActionResult ConflictViolation() => this.ToProblem(
+    [
+        new RuleViolation(
+            "BOOK-1",
+            ViolationKind.Conflict,
+            "Larch is booked 10:00-11:00 on Tue 24 Nov. Pick another time or another room.",
+            new Dictionary<string, object?>
+            {
+                ["conflict"] = new Dictionary<string, object?> { ["start"] = "2026-11-24T10:00:00Z", ["end"] = "2026-11-24T11:00:00Z" },
+            }),
+    ]);
+
+    [HttpGet("violations/one-business-rule")]
+    [AllowAnonymous]
+    public IActionResult OneBusinessRuleViolation() => this.ToProblem(
+        [new RuleViolation("CON-1", ViolationKind.BusinessRule, "5 h asked; Larch allows at most 4 h. Shorten the booking.")]);
+
+    [HttpGet("violations/two-business-rules")]
+    [AllowAnonymous]
+    public IActionResult TwoBusinessRuleViolations() => this.ToProblem(
+    [
+        new RuleViolation("CON-1", ViolationKind.BusinessRule, "5 h asked; Larch allows at most 4 h. Shorten the booking."),
+        new RuleViolation("CON-4", ViolationKind.BusinessRule, "Larch opens Mon-Fri 08:00-19:00; 18:00-23:00 ends outside it."),
+    ]);
+
+    [HttpGet("exceptions/unexpected")]
+    [AllowAnonymous]
+    public IActionResult Unexpected() => throw new InvalidOperationException($"{ExceptionText} {SecretInException}");
+
+    [HttpGet("exceptions/concurrency")]
+    [AllowAnonymous]
+    public IActionResult Concurrency() => throw new PersistenceConflictException(ConflictReason.Concurrency);
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/Problem.cs b/tests/Aries.Bookings.Api.Tests/Support/Problem.cs
new file mode 100644
index 0000000..936b8e8
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/Problem.cs
@@ -0,0 +1,48 @@
+using System.Net;
+using System.Text.Json;
+
+namespace Aries.Bookings.Api.Tests.Support;
+
+/// <summary>API-2 assertions: status first, then the problem body (testing C2).</summary>
+public static class Problem
+{
+    public const string MediaType = "application/problem+json";
+
+    /// <summary>Status, media type, <c>status</c>, <c>traceId</c> and <c>instance</c> (= the request path).</summary>
+    public static async Task<JsonElement> AssertAsync(HttpResponseMessage response, HttpStatusCode status, CancellationToken ct)
+    {
+        Assert.Equal(status, response.StatusCode);
+        Assert.Equal(MediaType, response.Content.Headers.ContentType?.MediaType);
+        var body = await Json.ReadAsync(response, ct);
+        Assert.Equal((int)status, Json.Property(body, "status").GetInt32());
+        Assert.False(string.IsNullOrWhiteSpace(Json.String(body, "traceId")), "Every problem carries a traceId (API-2).");
+        Assert.Equal(response.RequestMessage!.RequestUri!.AbsolutePath, Json.String(body, "instance"));
+        return body;
+    }
+
+    /// <summary>A rule problem: also <c>ruleId</c> and <c>type</c> = <c>/problems/{rule-id-lowercase}</c> unless given.</summary>
+    public static async Task<JsonElement> AssertRuleAsync(
+        HttpResponseMessage response, HttpStatusCode status, string ruleId, CancellationToken ct, string? type = null)
+    {
+        var body = await AssertAsync(response, status, ct);
+        Assert.Equal(ruleId, Json.String(body, "ruleId"));
+        Assert.Equal(type ?? "/problems/" + ruleId.ToLowerInvariant(), Json.String(body, "type"));
+        Assert.False(string.IsNullOrWhiteSpace(Json.String(body, "title")));
+        return body;
+    }
+
+    /// <summary>API-3: a 400 shape error is a ValidationProblemDetails with <c>errors{}</c> and no <c>ruleId</c>.</summary>
+    public static async Task<JsonElement> AssertValidationAsync(HttpResponseMessage response, CancellationToken ct)
+    {
+        var body = await AssertAsync(response, HttpStatusCode.BadRequest, ct);
+        Assert.False(Json.Has(body, "ruleId"), "A 400 shape error carries no ruleId (api-contract C2.6).");
+        var errors = Json.Property(body, "errors");
+        Assert.Equal(JsonValueKind.Object, errors.ValueKind);
+        Assert.NotEmpty(errors.EnumerateObject());
+        return errors;
+    }
+
+    /// <summary>True when some key of <c>errors{}</c> names the field (keys are JSON paths, e.g. <c>$.rememberMe</c>).</summary>
+    public static bool NamesField(JsonElement errors, string field) =>
+        errors.EnumerateObject().Any(error => error.Name.Contains(field, StringComparison.OrdinalIgnoreCase));
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/ReadBack.cs b/tests/Aries.Bookings.Api.Tests/Support/ReadBack.cs
new file mode 100644
index 0000000..c09d18d
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/ReadBack.cs
@@ -0,0 +1,59 @@
+using System.Net;
+using System.Text.Json;
+using Aries.Bookings.Api.Tests.Builders;
+
+namespace Aries.Bookings.Api.Tests.Support;
+
+/// <summary>Testing C2's shared read-back helpers: one per resource.</summary>
+public static class ReadBack
+{
+    /// <summary>The api-contract C9 <c>User</c> shape: {id, name, email, role, isDriver, active}.</summary>
+    public static void AssertUser(JsonElement user, TestUser expected)
+    {
+        Assert.Equal(expected.Id, Json.Property(user, "id").GetGuid());
+        Assert.Equal(expected.Name, Json.String(user, "name"));
+        Assert.Equal(expected.Email, Json.String(user, "email"));
+        Assert.Equal(expected.Role.ToString(), Json.String(user, "role"));
+        Assert.Equal(expected.IsDriver, Json.Property(user, "isDriver").GetBoolean());
+        Assert.Equal(expected.IsActive, Json.Property(user, "active").GetBoolean());
+    }
+
+    /// <summary>Reads <c>GET /api/me</c> with the client's token and compares it to the expected user.</summary>
+    public static async Task AssertMeAsync(HttpClient client, TestUser expected, CancellationToken ct)
+    {
+        var response = await client.GetAsync("/api/me", ct);
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        AssertUser(await Json.ReadAsync(response, ct), expected);
+    }
+
+    /// <summary>The api-contract C9 <c>Resource</c> shape: features rooms only, plate cars only, else null.</summary>
+    public static void AssertResource(JsonElement resource, TestResource expected)
+    {
+        Assert.Equal(expected.Id, Json.Property(resource, "id").GetGuid());
+        Assert.Equal(expected.Name, Json.String(resource, "name"));
+        Assert.Equal(expected.Type, Json.String(resource, "type"));
+        Assert.Equal(expected.Location, Json.String(resource, "location"));
+        Assert.Equal(expected.Description, Json.String(resource, "description"));
+        Assert.Equal(expected.Seats, Json.Property(resource, "seats").GetInt32());
+        Assert.Equal(expected.Plate, Json.String(resource, "plate"));
+        Assert.Equal(expected.IsRetired, Json.Property(resource, "retired").GetBoolean());
+        var features = Json.Property(resource, "features");
+        if (expected.Type == "Room")
+        {
+            Assert.Equal(
+                expected.Features.Order(StringComparer.Ordinal),
+                features.EnumerateArray().Select(feature => feature.GetString()!).Order(StringComparer.Ordinal));
+        }
+        else
+        {
+            Assert.Equal(JsonValueKind.Null, features.ValueKind);
+        }
+    }
+
+    /// <summary>Finds the resource by id on one <c>GET /api/resources</c> page and compares it.</summary>
+    public static void AssertListed(IReadOnlyList<JsonElement> items, TestResource expected)
+    {
+        var item = Assert.Single(items, candidate => Json.Property(candidate, "id").GetGuid() == expected.Id);
+        AssertResource(item, expected);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/TestClock.cs b/tests/Aries.Bookings.Api.Tests/Support/TestClock.cs
new file mode 100644
index 0000000..e6f2a38
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Support/TestClock.cs
@@ -0,0 +1,7 @@
+namespace Aries.Bookings.Api.Tests.Support;
+
+/// <summary>Testing C2: a Tuesday in GMT, so UTC equals London time. Every boundary is arithmetic from it.</summary>
+public static class TestClock
+{
+    public static readonly DateTimeOffset Now = new(2026, 11, 24, 9, 0, 0, TimeSpan.Zero);
+}
diff --git a/tests/Aries.Bookings.Architecture.Tests/Aries.Bookings.Architecture.Tests.csproj b/tests/Aries.Bookings.Architecture.Tests/Aries.Bookings.Architecture.Tests.csproj
new file mode 100644
index 0000000..1f330cb
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/Aries.Bookings.Architecture.Tests.csproj
@@ -0,0 +1,17 @@
+<Project Sdk="Microsoft.NET.Sdk">
+  <PropertyGroup>
+    <IsPackable>false</IsPackable>
+    <OutputType>Exe</OutputType>
+    <UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>
+  </PropertyGroup>
+  <ItemGroup>
+    <ProjectReference Include="..\..\src\Aries.Bookings.Domain\Aries.Bookings.Domain.csproj" />
+    <ProjectReference Include="..\..\src\Aries.Bookings.Services\Aries.Bookings.Services.csproj" />
+    <ProjectReference Include="..\..\src\Aries.Bookings.Persistence\Aries.Bookings.Persistence.csproj" />
+    <ProjectReference Include="..\..\src\Aries.Bookings.Api\Aries.Bookings.Api.csproj" />
+  </ItemGroup>
+  <ItemGroup>
+    <PackageReference Include="xunit.v3" />
+    <PackageReference Include="NetArchTest.eNhancedEdition" />
+  </ItemGroup>
+</Project>
diff --git a/tests/Aries.Bookings.Architecture.Tests/GlobalUsings.cs b/tests/Aries.Bookings.Architecture.Tests/GlobalUsings.cs
new file mode 100644
index 0000000..c802f44
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/GlobalUsings.cs
@@ -0,0 +1 @@
+global using Xunit;
diff --git a/tests/Aries.Bookings.Architecture.Tests/LayerTests.cs b/tests/Aries.Bookings.Architecture.Tests/LayerTests.cs
new file mode 100644
index 0000000..4b20d1f
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/LayerTests.cs
@@ -0,0 +1,360 @@
+using System.Reflection;
+using System.Text.RegularExpressions;
+using Aries.Bookings.Architecture.Tests.Support;
+using NetArchTest.Rules;
+
+namespace Aries.Bookings.Architecture.Tests;
+
+/// <summary>
+/// Architecture C14's rules A1..A12, one test each (testing C7), traited <c>Arch</c> so rule coverage ignores them.
+/// Each test that inspects a set of types first asserts the set is not empty, so no rule passes vacuously.
+/// </summary>
+public sealed partial class LayerTests
+{
+    private const string PortsNamespace = "Aries.Bookings.Services.Ports";
+
+    /// <summary>Every Api type except the global-namespace <c>Program</c> (the composition root) and its nested types.</summary>
+    private const string ApiNamespacePattern = @"^Aries\.Bookings\.Api(\..+)?$";
+
+    private static void AssertNoReferenceStartingWith(Assembly assembly, params string[] prefixes)
+    {
+        var offending = Solution.ReferencedAssemblyNames(assembly)
+            .Where(name => prefixes.Any(prefix => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
+            .ToList();
+        Assert.True(offending.Count == 0, $"{assembly.GetName().Name} references {string.Join(", ", offending)}.");
+    }
+
+    /// <summary>
+    /// The compiler drops references an assembly never uses, so an assembly with no code of its own passes every
+    /// reference and dependency check vacuously. Assert it declares at least one type in its own namespace first.
+    /// </summary>
+    private static void AssertDeclaresOwnTypes(Assembly assembly)
+    {
+        var name = assembly.GetName().Name!;
+        var own = Solution.LoadableTypes(assembly)
+            .Where(type => type.Namespace is not null
+                && (type.Namespace == name || type.Namespace.StartsWith(name + ".", StringComparison.Ordinal)))
+            .ToList();
+        Assert.True(own.Count > 0, $"{name} declares no type of its own, so its dependency checks would pass vacuously.");
+    }
+
+    private static void AssertPasses(NetArchTest.Rules.TestResult result, string rule)
+    {
+        var failing = result.FailingTypes?.Select(type => type.FullName) ?? [];
+        Assert.True(result.IsSuccessful, $"{rule} broken by: {string.Join(", ", failing)}");
+    }
+
+    private static Type? BaseTypeNamed(Type type, string fullName)
+    {
+        for (var current = type.BaseType; current is not null; current = current.BaseType)
+        {
+            if (current.FullName == fullName)
+            {
+                return current;
+            }
+        }
+
+        return null;
+    }
+
+    private static IEnumerable<Type> TypesIn(Type type)
+    {
+        if (type.IsByRef || type.IsArray || type.IsPointer)
+        {
+            foreach (var inner in TypesIn(type.GetElementType()!))
+            {
+                yield return inner;
+            }
+
+            yield break;
+        }
+
+        yield return type;
+        if (type.IsGenericType)
+        {
+            foreach (var argument in type.GetGenericArguments().SelectMany(TypesIn))
+            {
+                yield return argument;
+            }
+        }
+    }
+
+    [Fact]
+    [Trait("Arch", "A1")]
+    public void A1_Domain_depends_on_no_framework_or_other_Aries_assembly()
+    {
+        AssertDeclaresOwnTypes(Solution.Domain);
+        AssertNoReferenceStartingWith(Solution.Domain, "Microsoft.", "Npgsql", "Aries.");
+        AssertPasses(
+            Types.InAssembly(Solution.Domain).Should().NotHaveDependencyOnAny("System.TimeProvider").GetResult(),
+            "A1 (System.TimeProvider)");
+    }
+
+    [Fact]
+    [Trait("Arch", "A2")]
+    public void A2_Services_depends_on_no_EF_Core_AspNetCore_Npgsql_OpenAI_Persistence_or_Api()
+    {
+        AssertDeclaresOwnTypes(Solution.Services);
+        AssertNoReferenceStartingWith(
+            Solution.Services,
+            "Microsoft.EntityFrameworkCore",
+            "Microsoft.AspNetCore",
+            "Npgsql",
+            "OpenAI",
+            "Aries.Bookings.Persistence",
+            "Aries.Bookings.Api");
+        AssertPasses(
+            Types.InAssembly(Solution.Services).Should().NotHaveDependencyOnAny(
+                "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Npgsql", "OpenAI",
+                "Aries.Bookings.Persistence", "Aries.Bookings.Api").GetResult(),
+            "A2");
+    }
+
+    [Fact]
+    [Trait("Arch", "A3")]
+    public void A3_Persistence_depends_on_no_AspNetCore_or_Api()
+    {
+        AssertDeclaresOwnTypes(Solution.Persistence);
+        AssertNoReferenceStartingWith(Solution.Persistence, "Microsoft.AspNetCore", "Aries.Bookings.Api");
+        AssertPasses(
+            Types.InAssembly(Solution.Persistence).Should().NotHaveDependencyOnAny("Microsoft.AspNetCore", "Aries.Bookings.Api").GetResult(),
+            "A3");
+    }
+
+    [Fact]
+    [Trait("Arch", "A4")]
+    public void A4_No_src_assembly_references_a_test_package()
+    {
+        foreach (var assembly in Solution.All)
+        {
+            AssertDeclaresOwnTypes(assembly);
+            AssertNoReferenceStartingWith(
+                assembly,
+                "xunit",
+                "Microsoft.Extensions.TimeProvider.Testing",
+                "Microsoft.AspNetCore.Mvc.Testing",
+                "Testcontainers");
+        }
+    }
+
+    [Fact]
+    [Trait("Arch", "A5")]
+    public void A5_No_Api_type_except_Program_depends_on_Persistence_or_EF_Core()
+    {
+        var apiTypes = Types.InAssembly(Solution.Api).That().ResideInNamespaceMatching(ApiNamespacePattern);
+        Assert.NotEmpty(apiTypes.GetTypes());
+
+        // Architecture C2 and C11: Program, the composition root, wires Persistence in. If the Api never references
+        // Persistence, no type can depend on it and the rule below passes vacuously.
+        Assert.True(
+            Solution.ReferencedAssemblyNames(Solution.Api).Contains("Aries.Bookings.Persistence"),
+            "The Api does not reference Aries.Bookings.Persistence, so A5 has nothing to guard: Program must wire Persistence in.");
+
+        AssertPasses(
+            Types.InAssembly(Solution.Api).That().ResideInNamespaceMatching(ApiNamespacePattern)
+                .ShouldNot().HaveDependencyOnAny("Aries.Bookings.Persistence", "Microsoft.EntityFrameworkCore").GetResult(),
+            "A5");
+    }
+
+    /// <summary>
+    /// Architecture C1 places <c>AspNetPasswordHasher</c> (an <c>IPasswordHasher</c> adapter) in the Api, so a type that
+    /// implements a port is the adapter itself and is exempt; every other Api type reaches data only through I*Service.
+    /// </summary>
+    [Fact]
+    [Trait("Arch", "A6")]
+    public void A6_No_Api_type_depends_on_a_Services_port()
+    {
+        var ports = Solution.LoadableTypes(Solution.Services)
+            .Where(type => type.IsInterface && type.Namespace == PortsNamespace)
+            .ToList();
+        Assert.NotEmpty(ports);
+
+        // The positive half of A6: the Api reaches data through I*Service. With no Api type calling one, the
+        // negative check below inspects nothing that reaches data and passes vacuously.
+        var services = Solution.LoadableTypes(Solution.Services)
+            .Where(type => type.IsInterface && type.IsPublic && type.Namespace == "Aries.Bookings.Services"
+                && type.Name.StartsWith('I') && type.Name.EndsWith("Service", StringComparison.Ordinal))
+            .Select(type => type.FullName!)
+            .ToArray();
+        Assert.NotEmpty(services);
+        var callers = Types.InAssembly(Solution.Api).That().ResideInNamespaceMatching(ApiNamespacePattern)
+            .And().HaveDependencyOnAny(services).GetTypes();
+        Assert.True(callers.Any(), $"No Api type depends on an I*Service ({string.Join(", ", services)}).");
+
+        var predicate = Types.InAssembly(Solution.Api).That().ResideInNamespaceMatching(ApiNamespacePattern);
+        foreach (var port in ports)
+        {
+            predicate = predicate.And().DoNotImplementInterface(port);
+        }
+
+        AssertPasses(predicate.ShouldNot().HaveDependencyOnAny(PortsNamespace).GetResult(), "A6");
+    }
+
+    [Fact]
+    [Trait("Arch", "A7")]
+    public void A7_Controllers_are_sealed_ControllerBase_named_Controller_with_no_Domain_type_in_public_signatures()
+    {
+        var controllers = Solution.LoadableTypes(Solution.Api)
+            .Where(type => type.IsClass && BaseTypeNamed(type, "Microsoft.AspNetCore.Mvc.ControllerBase") is not null)
+            .ToList();
+        Assert.NotEmpty(controllers);
+
+        var offences = new List<string>();
+        foreach (var controller in controllers)
+        {
+            if (!controller.IsSealed)
+            {
+                offences.Add($"{controller.Name} is not sealed");
+            }
+
+            if (!controller.Name.EndsWith("Controller", StringComparison.Ordinal))
+            {
+                offences.Add($"{controller.Name} does not end in Controller");
+            }
+
+            var methods = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
+            foreach (var method in methods)
+            {
+                var signature = method.GetParameters().Select(parameter => parameter.ParameterType).Append(method.ReturnType);
+                var domainTypes = signature.SelectMany(TypesIn).Where(type => type.Assembly == Solution.Domain).Distinct();
+                offences.AddRange(domainTypes.Select(type => $"{controller.Name}.{method.Name} uses Domain type {type.Name}"));
+            }
+        }
+
+        Assert.True(offences.Count == 0, string.Join("; ", offences));
+    }
+
+    [Fact]
+    [Trait("Arch", "A8")]
+    public void A8_Domain_entities_have_no_public_setters_and_no_hidden_parameterless_constructor()
+    {
+        var entities = Solution.LoadableTypes(Solution.Domain)
+            .Where(type => type.IsClass && type.GetMethod("Restore", BindingFlags.Public | BindingFlags.Static) is not null)
+            .ToList();
+        Assert.NotEmpty(entities);
+
+        var offences = new List<string>();
+        foreach (var entity in entities)
+        {
+            var publicSetters = entity.GetProperties(BindingFlags.Public | BindingFlags.Instance)
+                .Where(property => property.SetMethod?.IsPublic == true)
+                .Select(property => $"{entity.Name}.{property.Name} has a public setter");
+            offences.AddRange(publicSetters);
+
+            var hiddenParameterless = entity.GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)
+                .Any(constructor => constructor.GetParameters().Length == 0);
+            if (hiddenParameterless)
+            {
+                offences.Add($"{entity.Name} has a non-public parameterless constructor");
+            }
+        }
+
+        Assert.True(offences.Count == 0, string.Join("; ", offences));
+    }
+
+    [Fact]
+    [Trait("Arch", "A9")]
+    public void A9_Persistence_records_and_repositories_are_internal_and_configurations_target_no_Domain_type()
+    {
+        var recordsAndRepositories = Solution.LoadableTypes(Solution.Persistence)
+            .Where(type => type.Namespace is "Aries.Bookings.Persistence.Records" or "Aries.Bookings.Persistence.Repositories")
+            .Where(type => !type.IsNested)
+            .ToList();
+        Assert.NotEmpty(recordsAndRepositories);
+
+        var publicTypes = recordsAndRepositories.Where(type => type.IsPublic).Select(type => type.FullName).ToList();
+        Assert.True(publicTypes.Count == 0, $"Public: {string.Join(", ", publicTypes)}");
+
+        var domainTargets = Solution.LoadableTypes(Solution.Persistence)
+            .SelectMany(type => type.GetInterfaces()
+                .Where(contract => contract.IsGenericType
+                    && contract.GetGenericTypeDefinition().FullName == "Microsoft.EntityFrameworkCore.IEntityTypeConfiguration`1"
+                    && contract.GetGenericArguments()[0].Assembly == Solution.Domain)
+                .Select(_ => type.FullName))
+            .ToList();
+        Assert.True(domainTargets.Count == 0, $"Configurations of Domain types: {string.Join(", ", domainTargets)}");
+    }
+
+    [GeneratedRegex(@"\bRestore\s*\(")]
+    private static partial Regex RestoreCall();
+
+    [GeneratedRegex(@"\bstatic\b[^=;]*\bRestore\s*\(")]
+    private static partial Regex RestoreDeclaration();
+
+    [Fact]
+    [Trait("Arch", "A10")]
+    public void A10_Domain_Restore_factories_are_called_only_from_Persistence()
+    {
+        var files = Solution.SourceFiles("src", "*.cs").ToList();
+        var declarations = files
+            .Where(path => Solution.Relative(path).StartsWith("src/Aries.Bookings.Domain/", StringComparison.Ordinal))
+            .Count(path => File.ReadLines(path).Any(line => RestoreDeclaration().IsMatch(line)));
+        Assert.True(declarations > 0, "No Domain Restore(...) factory found.");
+
+        // Architecture C15: Persistence turns records into domain objects by hand, through Restore(...). With no call
+        // there, "called only from Persistence" holds vacuously.
+        var persistenceCalls = files
+            .Where(path => Solution.Relative(path).StartsWith("src/Aries.Bookings.Persistence/", StringComparison.Ordinal))
+            .Sum(path => File.ReadLines(path).Count(line =>
+                !line.TrimStart().StartsWith("//", StringComparison.Ordinal)
+                && !RestoreDeclaration().IsMatch(line)
+                && RestoreCall().IsMatch(line)));
+        Assert.True(persistenceCalls > 0, "Persistence calls no Domain Restore(...) factory.");
+
+        var offences = new List<string>();
+        foreach (var path in files.Where(path => !Solution.Relative(path).StartsWith("src/Aries.Bookings.Persistence/", StringComparison.Ordinal)))
+        {
+            var number = 0;
+            foreach (var line in File.ReadLines(path))
+            {
+                number++;
+                var code = line.TrimStart();
+                if (code.StartsWith("//", StringComparison.Ordinal) || RestoreDeclaration().IsMatch(line))
+                {
+                    continue;
+                }
+
+                if (RestoreCall().IsMatch(line))
+                {
+                    offences.Add($"{Solution.Relative(path)}:{number}");
+                }
+            }
+        }
+
+        Assert.True(offences.Count == 0, $"Restore(...) called outside Persistence at {string.Join(", ", offences)}");
+    }
+
+    [Fact]
+    [Trait("Arch", "A11")]
+    public void A11_IAuditLog_declares_exactly_one_method_Add()
+    {
+        var auditLog = Solution.Services.GetType(PortsNamespace + ".IAuditLog");
+        Assert.NotNull(auditLog);
+
+        var methods = auditLog.GetMethods().Select(method => method.Name).ToList();
+
+        Assert.Equal(["Add"], methods);
+    }
+
+    [Fact]
+    [Trait("Arch", "A12")]
+    public void A12_Every_IService_method_that_is_not_a_read_or_sign_in_takes_Actor_first()
+    {
+        var actor = Solution.Services.GetType("Aries.Bookings.Services.Actor");
+        Assert.NotNull(actor);
+        var services = Solution.LoadableTypes(Solution.Services)
+            .Where(type => type.IsInterface && type.IsPublic && type.Name.StartsWith('I') && type.Name.EndsWith("Service", StringComparison.Ordinal))
+            .ToList();
+        Assert.NotEmpty(services);
+        string[] exempt = ["Get", "List", "Find", "Search", "Preview", "SignIn"];
+
+        var offences = services
+            .SelectMany(service => service.GetMethods().Select(method => (service, method)))
+            .Where(pair => !exempt.Any(prefix => pair.method.Name.StartsWith(prefix, StringComparison.Ordinal)))
+            .Where(pair => pair.method.GetParameters().FirstOrDefault()?.ParameterType != actor)
+            .Select(pair => $"{pair.service.Name}.{pair.method.Name}")
+            .ToList();
+
+        Assert.True(offences.Count == 0, $"No Actor first: {string.Join(", ", offences)}");
+    }
+}
diff --git a/tests/Aries.Bookings.Architecture.Tests/RuleCoverageTests.cs b/tests/Aries.Bookings.Architecture.Tests/RuleCoverageTests.cs
new file mode 100644
index 0000000..048a16b
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/RuleCoverageTests.cs
@@ -0,0 +1,100 @@
+using System.Text.RegularExpressions;
+using Aries.Bookings.Architecture.Tests.Support;
+
+namespace Aries.Bookings.Architecture.Tests;
+
+/// <summary>
+/// Testing C8: reads source text only. U = MUST and SHOULD rule IDs in requirements.md; T = rule traits in
+/// tests/**/*.cs and "ID · " titles in the web specs; P = tests/rule-coverage.pending.txt; E = tests/rule-coverage.exempt.txt.
+/// </summary>
+public sealed partial class RuleCoverageTests
+{
+    [GeneratedRegex(@"^\|\s*([A-Z][A-Z0-9]*-\d+)\s*\|\s*(MUST|SHOULD)\s*\|", RegexOptions.Multiline)]
+    private static partial Regex MustOrShouldRow();
+
+    [GeneratedRegex(@"^\|\s*([A-Z][A-Z0-9]*-\d+)\s*\|", RegexOptions.Multiline)]
+    private static partial Regex AnyRuleRow();
+
+    [GeneratedRegex(@"\[\s*Trait\s*\(\s*""Rule""\s*,\s*""([^""]+)""\s*\)\s*\]")]
+    private static partial Regex RuleTrait();
+
+    [GeneratedRegex(@"\b(?:test|it|describe)(?:\.\w+)?\s*\(\s*['""`]([A-Z][A-Z0-9]*-\d+) · ")]
+    private static partial Regex SpecTitle();
+
+    private static string Requirements() => File.ReadAllText(Path.Combine(Solution.Root, "requirements.md"));
+
+    private static HashSet<string> Universe() =>
+        [.. MustOrShouldRow().Matches(Requirements()).Select(match => match.Groups[1].Value)];
+
+    private static HashSet<string> EveryRequirementId() =>
+        [.. AnyRuleRow().Matches(Requirements()).Select(match => match.Groups[1].Value)];
+
+    private static HashSet<string> Tested()
+    {
+        var tested = new HashSet<string>(StringComparer.Ordinal);
+        foreach (var path in Solution.SourceFiles("tests", "*.cs"))
+        {
+            tested.UnionWith(RuleTrait().Matches(File.ReadAllText(path)).Select(match => match.Groups[1].Value));
+        }
+
+        foreach (var folder in new[] { "src/Aries.Bookings.Web", "tests/Aries.Bookings.Web.UiCheck" })
+        {
+            if (!Directory.Exists(Path.Combine(Solution.Root, folder)))
+            {
+                continue;
+            }
+
+            foreach (var path in Solution.SourceFiles(folder, "*.spec.ts"))
+            {
+                tested.UnionWith(SpecTitle().Matches(File.ReadAllText(path)).Select(match => match.Groups[1].Value));
+            }
+        }
+
+        return tested;
+    }
+
+    private static HashSet<string> ListFile(string name)
+    {
+        var path = Path.Combine(Solution.Root, "tests", name);
+        Assert.True(File.Exists(path), $"tests/{name} is missing (testing C8).");
+        return
+        [
+            .. File.ReadAllLines(path)
+                .Select(line => line.Split(" · ", 2)[0].Trim())
+                .Where(id => id.Length > 0 && !id.StartsWith('#')),
+        ];
+    }
+
+    [Fact]
+    public void Every_MUST_and_SHOULD_rule_has_a_test_unless_pending_or_exempt()
+    {
+        var pending = ListFile("rule-coverage.pending.txt");
+        var exempt = ListFile("rule-coverage.exempt.txt");
+        var universe = Universe();
+        Assert.NotEmpty(universe);
+
+        var untested = universe.Except(pending).Except(exempt).Except(Tested()).Order(StringComparer.Ordinal).ToList();
+
+        Assert.True(untested.Count == 0, $"Rules with no test: {string.Join(", ", untested)}");
+    }
+
+    [Fact]
+    public void Every_tested_rule_id_exists_in_requirements()
+    {
+        var known = EveryRequirementId();
+
+        var unknown = Tested().Except(known).Order(StringComparer.Ordinal).ToList();
+
+        Assert.True(unknown.Count == 0, $"Rule IDs in tests but not in requirements.md: {string.Join(", ", unknown)}");
+    }
+
+    [Fact]
+    public void No_pending_rule_already_has_a_test()
+    {
+        var pending = ListFile("rule-coverage.pending.txt");
+
+        var stale = pending.Intersect(Tested()).Order(StringComparer.Ordinal).ToList();
+
+        Assert.True(stale.Count == 0, $"Pending rules that already have tests (remove them from pending): {string.Join(", ", stale)}");
+    }
+}
diff --git a/tests/Aries.Bookings.Architecture.Tests/RuleIdsTests.cs b/tests/Aries.Bookings.Architecture.Tests/RuleIdsTests.cs
new file mode 100644
index 0000000..ede0955
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/RuleIdsTests.cs
@@ -0,0 +1,22 @@
+using System.Text.RegularExpressions;
+using Aries.Bookings.Architecture.Tests.Support;
+using Aries.Bookings.Domain.Common;
+
+namespace Aries.Bookings.Architecture.Tests;
+
+/// <summary>Architecture C3: <c>RuleIds.Order</c> is every rule ID in requirements.md, in document order.</summary>
+public sealed partial class RuleIdsTests
+{
+    [GeneratedRegex(@"^\|\s*([A-Z][A-Z0-9]*-\d+)\s*\|", RegexOptions.Multiline)]
+    private static partial Regex RuleRow();
+
+    [Fact]
+    public void RuleIds_Order_is_every_requirements_rule_id_in_document_order()
+    {
+        var text = File.ReadAllText(Path.Combine(Solution.Root, "requirements.md"));
+        var expected = RuleRow().Matches(text).Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal).ToList();
+        Assert.NotEmpty(expected);
+
+        Assert.Equal(expected, RuleIds.Order);
+    }
+}
diff --git a/tests/Aries.Bookings.Architecture.Tests/Support/Solution.cs b/tests/Aries.Bookings.Architecture.Tests/Support/Solution.cs
new file mode 100644
index 0000000..a48bbf3
--- /dev/null
+++ b/tests/Aries.Bookings.Architecture.Tests/Support/Solution.cs
@@ -0,0 +1,58 @@
+using System.Reflection;
+
+namespace Aries.Bookings.Architecture.Tests.Support;
+
+/// <summary>The four src assemblies and the repository root (for source-text checks).</summary>
+public static class Solution
+{
+    public static Assembly Domain { get; } = Assembly.Load("Aries.Bookings.Domain");
+
+    public static Assembly Services { get; } = Assembly.Load("Aries.Bookings.Services");
+
+    public static Assembly Persistence { get; } = Assembly.Load("Aries.Bookings.Persistence");
+
+    public static Assembly Api { get; } = Assembly.Load("Aries.Bookings.Api");
+
+    public static IReadOnlyList<Assembly> All { get; } = [Domain, Services, Persistence, Api];
+
+    public static string Root { get; } = FindRoot();
+
+    public static IEnumerable<Type> LoadableTypes(Assembly assembly)
+    {
+        try
+        {
+            return assembly.GetTypes();
+        }
+        catch (ReflectionTypeLoadException exception)
+        {
+            return exception.Types.Where(type => type is not null)!;
+        }
+    }
+
+    public static IReadOnlyList<string> ReferencedAssemblyNames(Assembly assembly) =>
+        [.. assembly.GetReferencedAssemblies().Select(reference => reference.Name ?? string.Empty)];
+
+    /// <summary>C# files under <c>src/</c> or <c>tests/</c>, without bin, obj and node_modules.</summary>
+    public static IEnumerable<string> SourceFiles(string folder, string pattern) =>
+        Directory.EnumerateFiles(Path.Combine(Root, folder), pattern, SearchOption.AllDirectories)
+            .Where(path => !IsBuildOutput(path));
+
+    public static string Relative(string path) => Path.GetRelativePath(Root, path).Replace('\\', '/');
+
+    private static bool IsBuildOutput(string path)
+    {
+        var parts = Relative(path).Split('/');
+        return parts.Any(part => part is "bin" or "obj" or "node_modules" or "dist" or ".angular");
+    }
+
+    private static string FindRoot()
+    {
+        var directory = new DirectoryInfo(AppContext.BaseDirectory);
+        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Aries.Bookings.sln")))
+        {
+            directory = directory.Parent;
+        }
+
+        return directory?.FullName ?? throw new InvalidOperationException("Aries.Bookings.sln not found above the test output.");
+    }
+}
diff --git a/tests/Aries.Bookings.Domain.Tests/Aries.Bookings.Domain.Tests.csproj b/tests/Aries.Bookings.Domain.Tests/Aries.Bookings.Domain.Tests.csproj
new file mode 100644
index 0000000..7984d12
--- /dev/null
+++ b/tests/Aries.Bookings.Domain.Tests/Aries.Bookings.Domain.Tests.csproj
@@ -0,0 +1,14 @@
+<Project Sdk="Microsoft.NET.Sdk">
+  <PropertyGroup>
+    <IsPackable>false</IsPackable>
+    <OutputType>Exe</OutputType>
+    <UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>
+  </PropertyGroup>
+  <ItemGroup>
+    <ProjectReference Include="..\..\src\Aries.Bookings.Domain\Aries.Bookings.Domain.csproj" />
+  </ItemGroup>
+  <ItemGroup>
+    <PackageReference Include="xunit.v3" />
+    <PackageReference Include="Microsoft.Extensions.TimeProvider.Testing" />
+  </ItemGroup>
+</Project>
diff --git a/tests/Aries.Bookings.Domain.Tests/Builders/RuleViolationBuilder.cs b/tests/Aries.Bookings.Domain.Tests/Builders/RuleViolationBuilder.cs
new file mode 100644
index 0000000..c77d985
--- /dev/null
+++ b/tests/Aries.Bookings.Domain.Tests/Builders/RuleViolationBuilder.cs
@@ -0,0 +1,38 @@
+using Aries.Bookings.Domain.Common;
+
+namespace Aries.Bookings.Domain.Tests.Builders;
+
+/// <summary>A valid violation by default; a test overrides only the field under test.</summary>
+public sealed class RuleViolationBuilder
+{
+    private string ruleId = "USER-2";
+    private ViolationKind kind = ViolationKind.Forbidden;
+    private string message = "Rowan Pike is a Member; this needs an Admin. Ask an Admin to do it.";
+    private IReadOnlyDictionary<string, object?>? extensions;
+
+    public RuleViolationBuilder WithRuleId(string value)
+    {
+        ruleId = value;
+        return this;
+    }
+
+    public RuleViolationBuilder WithKind(ViolationKind value)
+    {
+        kind = value;
+        return this;
+    }
+
+    public RuleViolationBuilder WithMessage(string value)
+    {
+        message = value;
+        return this;
+    }
+
+    public RuleViolationBuilder WithExtensions(IReadOnlyDictionary<string, object?> value)
+    {
+        extensions = value;
+        return this;
+    }
+
+    public RuleViolation Build() => new(ruleId, kind, message, extensions);
+}
diff --git a/tests/Aries.Bookings.Domain.Tests/Common/ResultTests.cs b/tests/Aries.Bookings.Domain.Tests/Common/ResultTests.cs
new file mode 100644
index 0000000..c47dbe1
--- /dev/null
+++ b/tests/Aries.Bookings.Domain.Tests/Common/ResultTests.cs
@@ -0,0 +1,105 @@
+using System.Reflection;
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Tests.Builders;
+
+namespace Aries.Bookings.Domain.Tests.Common;
+
+/// <summary>Architecture C3: Result, RuleViolation and RuleIds, ported from uInsure. Plumbing (no rule trait).</summary>
+public sealed class ResultTests
+{
+    [Fact]
+    public void Success_is_success_and_carries_its_value()
+    {
+        var result = Result<string>.Success("Larch room");
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal("Larch room", result.Value);
+    }
+
+    [Fact]
+    public void Success_has_no_violations()
+    {
+        var result = Result<int>.Success(41);
+
+        Assert.Empty(result.Violations);
+    }
+
+    [Fact]
+    public void Failure_with_one_violation_is_not_success()
+    {
+        var violation = new RuleViolationBuilder().Build();
+
+        var result = Result<int>.Failure(violation);
+
+        Assert.False(result.IsSuccess);
+        Assert.Equal([violation], result.Violations);
+    }
+
+    [Fact]
+    public void Failure_keeps_every_violation_it_is_given()
+    {
+        var order = RuleIds.Order;
+        var first = new RuleViolationBuilder().WithRuleId(order[0]).WithKind(ViolationKind.BusinessRule).Build();
+        var middle = new RuleViolationBuilder().WithRuleId(order[order.Count / 2]).WithKind(ViolationKind.BusinessRule).Build();
+        var last = new RuleViolationBuilder().WithRuleId(order[^1]).WithKind(ViolationKind.BusinessRule).Build();
+
+        var result = Result<int>.Failure(first, middle, last);
+
+        Assert.Equal(3, result.Violations.Count);
+    }
+
+    [Fact]
+    public void Failure_sorts_violations_by_RuleIds_Order()
+    {
+        var order = RuleIds.Order;
+        var first = new RuleViolationBuilder().WithRuleId(order[0]).WithKind(ViolationKind.BusinessRule).Build();
+        var middle = new RuleViolationBuilder().WithRuleId(order[order.Count / 2]).WithKind(ViolationKind.BusinessRule).Build();
+        var last = new RuleViolationBuilder().WithRuleId(order[^1]).WithKind(ViolationKind.BusinessRule).Build();
+
+        var result = Result<int>.Failure(last, first, middle);
+
+        Assert.Equal([first, middle, last], result.Violations);
+    }
+
+    [Fact]
+    public void Failure_with_no_violations_throws_ArgumentException()
+    {
+        Assert.Throws<ArgumentException>(() => Result<int>.Failure());
+    }
+
+    [Fact]
+    public void Value_of_a_failure_throws_InvalidOperationException()
+    {
+        var violation = new RuleViolationBuilder().Build();
+
+        Assert.Throws<InvalidOperationException>(() => Result<int>.Failure(violation).Value);
+    }
+
+    [Fact]
+    public void Violation_keeps_its_extensions_for_the_problem_body()
+    {
+        var extensions = new Dictionary<string, object?> { ["conflictingSlot"] = "10:00-11:00" };
+        var violation = new RuleViolationBuilder().WithKind(ViolationKind.Conflict).WithExtensions(extensions).Build();
+
+        var result = Result<int>.Failure(violation);
+
+        Assert.Equal("10:00-11:00", result.Violations[0].Extensions!["conflictingSlot"]);
+    }
+
+    [Fact]
+    public void RuleIds_Order_lists_every_RuleIds_constant_once()
+    {
+        var constants = typeof(RuleIds)
+            .GetFields(BindingFlags.Public | BindingFlags.Static)
+            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
+            .Select(field => (string)field.GetRawConstantValue()!)
+            .Order(StringComparer.Ordinal)
+            .ToList();
+        Assert.NotEmpty(constants);
+
+        var order = RuleIds.Order;
+
+        Assert.Equal(order.Count, order.Distinct(StringComparer.Ordinal).Count());
+        Assert.Equal(constants, order.Order(StringComparer.Ordinal).ToList());
+    }
+}
diff --git a/tests/Aries.Bookings.Domain.Tests/GlobalUsings.cs b/tests/Aries.Bookings.Domain.Tests/GlobalUsings.cs
new file mode 100644
index 0000000..c802f44
--- /dev/null
+++ b/tests/Aries.Bookings.Domain.Tests/GlobalUsings.cs
@@ -0,0 +1 @@
+global using Xunit;
diff --git a/tests/Aries.Bookings.Domain.Tests/TestClock.cs b/tests/Aries.Bookings.Domain.Tests/TestClock.cs
new file mode 100644
index 0000000..f195f9d
--- /dev/null
+++ b/tests/Aries.Bookings.Domain.Tests/TestClock.cs
@@ -0,0 +1,7 @@
+namespace Aries.Bookings.Domain.Tests;
+
+/// <summary>Testing C2: a Tuesday in GMT, so UTC equals London time. Every boundary is arithmetic from it.</summary>
+public static class TestClock
+{
+    public static readonly DateTimeOffset Now = new(2026, 11, 24, 9, 0, 0, TimeSpan.Zero);
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Aries.Bookings.Services.Tests.csproj b/tests/Aries.Bookings.Services.Tests/Aries.Bookings.Services.Tests.csproj
new file mode 100644
index 0000000..db4e53b
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Aries.Bookings.Services.Tests.csproj
@@ -0,0 +1,15 @@
+<Project Sdk="Microsoft.NET.Sdk">
+  <PropertyGroup>
+    <IsPackable>false</IsPackable>
+    <OutputType>Exe</OutputType>
+    <UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>
+  </PropertyGroup>
+  <ItemGroup>
+    <ProjectReference Include="..\..\src\Aries.Bookings.Services\Aries.Bookings.Services.csproj" />
+    <ProjectReference Include="..\..\src\Aries.Bookings.Domain\Aries.Bookings.Domain.csproj" />
+  </ItemGroup>
+  <ItemGroup>
+    <PackageReference Include="xunit.v3" />
+    <PackageReference Include="Microsoft.Extensions.TimeProvider.Testing" />
+  </ItemGroup>
+</Project>
diff --git a/tests/Aries.Bookings.Services.Tests/Auth/AuthServiceTests.cs b/tests/Aries.Bookings.Services.Tests/Auth/AuthServiceTests.cs
new file mode 100644
index 0000000..355860a
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Auth/AuthServiceTests.cs
@@ -0,0 +1,143 @@
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Tests.Builders;
+using Aries.Bookings.Services.Tests.Fakes;
+
+namespace Aries.Bookings.Services.Tests.Auth;
+
+public sealed class AuthServiceTests
+{
+    private static readonly Guid DemoMemberId = new("0193b2c0-0000-7000-8000-000000000111");
+    private static readonly Guid DemoAdminId = new("0193b2c0-0000-7000-8000-000000000112");
+    private static readonly Guid PlainMemberId = new("0193b2c0-0000-7000-8000-000000000113");
+
+    private static AuthService ServiceWith(params User[] users) => new(new FakeUserRepository(users), new FakePasswordHasher());
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_with_the_right_password_returns_the_user()
+    {
+        var user = new UserBuilder().WithName("Ines Okoro").WithEmail("ines.okoro@example.org").WithPassword("Ines-Pass-77").Build();
+        var service = ServiceWith(user);
+
+        var result = await service.SignInAsync("ines.okoro@example.org", "Ines-Pass-77", TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal("Ines Okoro", result.Value.Name);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_matches_the_email_ignoring_case_and_surrounding_spaces()
+    {
+        var user = new UserBuilder().WithEmail("ines.okoro@example.org").WithPassword("Ines-Pass-77").Build();
+        var service = ServiceWith(user);
+
+        var result = await service.SignInAsync("  Ines.Okoro@Example.ORG ", "Ines-Pass-77", TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal("ines.okoro@example.org", result.Value.Email);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_with_a_wrong_password_is_refused_with_USER_2()
+    {
+        var user = new UserBuilder().WithEmail("ines.okoro@example.org").WithPassword("Ines-Pass-77").Build();
+        var service = ServiceWith(user);
+
+        var result = await service.SignInAsync("ines.okoro@example.org", "ines-pass-77", TestContext.Current.CancellationToken);
+
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal("USER-2", violation.RuleId);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_with_an_unknown_email_is_refused_exactly_like_a_wrong_password()
+    {
+        var user = new UserBuilder().WithEmail("ines.okoro@example.org").WithPassword("Ines-Pass-77").Build();
+        var service = ServiceWith(user);
+        var ct = TestContext.Current.CancellationToken;
+
+        var wrongPassword = await service.SignInAsync("ines.okoro@example.org", "Not-Her-Pass-1", ct);
+        var unknownEmail = await service.SignInAsync("nobody.here@example.org", "Not-Her-Pass-1", ct);
+
+        Assert.False(unknownEmail.IsSuccess);
+        Assert.Equal(wrongPassword.Violations, unknownEmail.Violations);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Sign_in_of_a_deactivated_user_with_the_right_password_is_refused_exactly_like_a_wrong_password()
+    {
+        var user = new UserBuilder().WithEmail("ines.okoro@example.org").WithPassword("Ines-Pass-77").Inactive().Build();
+        var service = ServiceWith(user);
+        var ct = TestContext.Current.CancellationToken;
+
+        var wrongPassword = await service.SignInAsync("ines.okoro@example.org", "Not-Her-Pass-1", ct);
+        var deactivated = await service.SignInAsync("ines.okoro@example.org", "Ines-Pass-77", ct);
+
+        Assert.False(deactivated.IsSuccess);
+        Assert.Equal(wrongPassword.Violations, deactivated.Violations);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_of_a_demo_member_returns_that_member()
+    {
+        var demoMember = new UserBuilder().WithId(DemoMemberId).WithName("Theo Marsh").WithFlags("demo").Build();
+        var service = ServiceWith(demoMember);
+
+        var result = await service.SignInDemoAsync(DemoMemberId, TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal(DemoMemberId, result.Value.Id);
+        Assert.Equal(Role.Member, result.Value.Role);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_of_a_demo_admin_returns_that_admin()
+    {
+        var demoAdmin = new UserBuilder().WithId(DemoAdminId).WithName("Greta Vale").WithEmail("greta.vale@example.org")
+            .WithRole(Role.Admin).WithFlags("demo").Build();
+        var service = ServiceWith(demoAdmin);
+
+        var result = await service.SignInDemoAsync(DemoAdminId, TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal(Role.Admin, result.Value.Role);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_of_a_user_without_the_demo_flag_is_not_found_with_USER_2()
+    {
+        var plainMember = new UserBuilder().WithId(PlainMemberId).WithFlags("driver").Build();
+        var service = ServiceWith(plainMember);
+
+        var result = await service.SignInDemoAsync(PlainMemberId, TestContext.Current.CancellationToken);
+
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal(ViolationKind.NotFound, violation.Kind);
+        Assert.Equal("USER-2", violation.RuleId);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Demo_sign_in_of_an_unknown_user_is_not_found_with_USER_2()
+    {
+        var demoMember = new UserBuilder().WithId(DemoMemberId).WithFlags("demo").Build();
+        var service = ServiceWith(demoMember);
+
+        var result = await service.SignInDemoAsync(PlainMemberId, TestContext.Current.CancellationToken);
+
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal(ViolationKind.NotFound, violation.Kind);
+        Assert.Equal("USER-2", violation.RuleId);
+    }
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Builders/ResourceBuilder.cs b/tests/Aries.Bookings.Services.Tests/Builders/ResourceBuilder.cs
new file mode 100644
index 0000000..0c91246
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Builders/ResourceBuilder.cs
@@ -0,0 +1,49 @@
+using Aries.Bookings.Domain.Resources;
+
+namespace Aries.Bookings.Services.Tests.Builders;
+
+/// <summary>An active room by default.</summary>
+public sealed class ResourceBuilder
+{
+    private Guid id = new("0193b2c0-0000-7000-8000-000000000201");
+    private string typeCode = "Room";
+    private string name = "Larch";
+    private string location = "Test floor 2";
+    private string description = "Corner room by the lifts";
+    private int? seats = 6;
+    private HashSet<RoomFeature> features = [RoomFeature.Screen, RoomFeature.Whiteboard];
+    private string? plate;
+    private bool isRetired;
+    private DateTimeOffset? retiredAt;
+
+    public ResourceBuilder WithId(Guid value)
+    {
+        id = value;
+        return this;
+    }
+
+    public ResourceBuilder WithName(string value)
+    {
+        name = value;
+        return this;
+    }
+
+    public ResourceBuilder AsCar(string carPlate)
+    {
+        typeCode = "Car";
+        seats = 4;
+        features = [];
+        plate = carPlate;
+        return this;
+    }
+
+    public ResourceBuilder Retired(DateTimeOffset at)
+    {
+        isRetired = true;
+        retiredAt = at;
+        return this;
+    }
+
+    public Resource Build() =>
+        Resource.Restore(id, typeCode, name, location, description, seats, features, plate, isRetired, retiredAt);
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Builders/UserBuilder.cs b/tests/Aries.Bookings.Services.Tests/Builders/UserBuilder.cs
new file mode 100644
index 0000000..7b1a181
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Builders/UserBuilder.cs
@@ -0,0 +1,63 @@
+using Aries.Bookings.Domain.Users;
+
+namespace Aries.Bookings.Services.Tests.Builders;
+
+/// <summary>An active Member with no flags by default. The hash is the fake hasher's form of the password.</summary>
+public sealed class UserBuilder
+{
+    public const string DefaultPassword = "Rowan-Test-Pass-41";
+
+    private Guid id = new("0193b2c0-0000-7000-8000-000000000101");
+    private string name = "Rowan Pike";
+    private string email = "rowan.pike@example.org";
+    private string passwordHash = FakePasswordHasherForm(DefaultPassword);
+    private Role role = Role.Member;
+    private HashSet<string> flags = [];
+    private bool isActive = true;
+
+    public static string FakePasswordHasherForm(string password) => "fake-hash:" + password;
+
+    public UserBuilder WithId(Guid value)
+    {
+        id = value;
+        return this;
+    }
+
+    public UserBuilder WithName(string value)
+    {
+        name = value;
+        return this;
+    }
+
+    public UserBuilder WithEmail(string normalisedValue)
+    {
+        email = normalisedValue;
+        return this;
+    }
+
+    public UserBuilder WithPassword(string value)
+    {
+        passwordHash = FakePasswordHasherForm(value);
+        return this;
+    }
+
+    public UserBuilder WithRole(Role value)
+    {
+        role = value;
+        return this;
+    }
+
+    public UserBuilder WithFlags(params string[] values)
+    {
+        flags = [.. values];
+        return this;
+    }
+
+    public UserBuilder Inactive()
+    {
+        isActive = false;
+        return this;
+    }
+
+    public User Build() => User.Restore(id, name, email, passwordHash, role, flags, isActive);
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Fakes/FakePasswordHasher.cs b/tests/Aries.Bookings.Services.Tests/Fakes/FakePasswordHasher.cs
new file mode 100644
index 0000000..4c59598
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Fakes/FakePasswordHasher.cs
@@ -0,0 +1,12 @@
+using Aries.Bookings.Services.Ports;
+using Aries.Bookings.Services.Tests.Builders;
+
+namespace Aries.Bookings.Services.Tests.Fakes;
+
+public sealed class FakePasswordHasher : IPasswordHasher
+{
+    public string Hash(string password) => UserBuilder.FakePasswordHasherForm(password);
+
+    public bool Verify(string passwordHash, string password) =>
+        string.Equals(passwordHash, UserBuilder.FakePasswordHasherForm(password), StringComparison.Ordinal);
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Fakes/FakeResourceRepository.cs b/tests/Aries.Bookings.Services.Tests/Fakes/FakeResourceRepository.cs
new file mode 100644
index 0000000..d57b007
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Fakes/FakeResourceRepository.cs
@@ -0,0 +1,25 @@
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Services.Ports;
+
+namespace Aries.Bookings.Services.Tests.Fakes;
+
+/// <summary>In-memory resources that honour the query exactly as given, as the database query would.</summary>
+public sealed class FakeResourceRepository(params Resource[] resources) : IResourceRepository
+{
+    private readonly List<Resource> resources = [.. resources];
+
+    public ResourceQuery? LastQuery { get; private set; }
+
+    public Task<Page<Resource>> ListAsync(ResourceQuery query, CancellationToken ct)
+    {
+        LastQuery = query;
+        var matching = resources
+            .Where(resource => query.IncludeRetired || !resource.IsRetired)
+            .Where(resource => query.TypeCode is null || resource.TypeCode == query.TypeCode)
+            .Where(resource => query.Location is null || resource.Location == query.Location)
+            .OrderBy(resource => resource.Name, StringComparer.Ordinal)
+            .ToList();
+        var items = matching.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToList();
+        return Task.FromResult(new Page<Resource>(items, query.PageNumber, query.PageSize, matching.Count));
+    }
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Fakes/FakeUserRepository.cs b/tests/Aries.Bookings.Services.Tests/Fakes/FakeUserRepository.cs
new file mode 100644
index 0000000..4eefb7c
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Fakes/FakeUserRepository.cs
@@ -0,0 +1,16 @@
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Ports;
+
+namespace Aries.Bookings.Services.Tests.Fakes;
+
+/// <summary>In-memory users. Email lookup is an exact match on the stored (normalised) email, as the database's.</summary>
+public sealed class FakeUserRepository(params User[] users) : IUserRepository
+{
+    private readonly List<User> users = [.. users];
+
+    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
+        Task.FromResult(users.SingleOrDefault(user => user.Id == id));
+
+    public Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct) =>
+        Task.FromResult(users.SingleOrDefault(user => string.Equals(user.Email, normalisedEmail, StringComparison.Ordinal)));
+}
diff --git a/tests/Aries.Bookings.Services.Tests/GlobalUsings.cs b/tests/Aries.Bookings.Services.Tests/GlobalUsings.cs
new file mode 100644
index 0000000..c802f44
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/GlobalUsings.cs
@@ -0,0 +1 @@
+global using Xunit;
diff --git a/tests/Aries.Bookings.Services.Tests/Resources/ResourceServiceTests.cs b/tests/Aries.Bookings.Services.Tests/Resources/ResourceServiceTests.cs
new file mode 100644
index 0000000..4cf9716
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Resources/ResourceServiceTests.cs
@@ -0,0 +1,85 @@
+using Aries.Bookings.Domain.Audit;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Tests.Builders;
+using Aries.Bookings.Services.Tests.Fakes;
+
+namespace Aries.Bookings.Services.Tests.Resources;
+
+public sealed class ResourceServiceTests
+{
+    private static readonly DateTimeOffset RetiredAt = new(2026, 11, 2, 12, 0, 0, TimeSpan.Zero);
+    private static readonly Guid ActiveRoomId = new("0193b2c0-0000-7000-8000-000000000211");
+    private static readonly Guid RetiredRoomId = new("0193b2c0-0000-7000-8000-000000000212");
+    private static readonly Guid ActiveCarId = new("0193b2c0-0000-7000-8000-000000000213");
+
+    private static readonly Actor Member = new(new Guid("0193b2c0-0000-7000-8000-000000000131"), Role.Member, Channel.Api, null);
+    private static readonly Actor Admin = new(new Guid("0193b2c0-0000-7000-8000-000000000132"), Role.Admin, Channel.Api, null);
+
+    private static ResourceService ServiceWithRoomsAndACar() => new(new FakeResourceRepository(
+        new ResourceBuilder().WithId(ActiveRoomId).WithName("Larch").Build(),
+        new ResourceBuilder().WithId(RetiredRoomId).WithName("Old Annexe").Retired(RetiredAt).Build(),
+        new ResourceBuilder().WithId(ActiveCarId).WithName("Test Car 9").AsCar("TE57 CAR").Build()));
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Member_listing_resources_sees_the_active_ones()
+    {
+        var service = ServiceWithRoomsAndACar();
+
+        var result = await service.ListAsync(Member, new ResourceQuery(null, null, false, 1, 25), TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal([ActiveRoomId, ActiveCarId], result.Value.Items.Select(resource => resource.Id).Order().ToList());
+        Assert.Equal(2, result.Value.TotalCount);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Member_asking_for_retired_resources_still_never_sees_them()
+    {
+        var service = ServiceWithRoomsAndACar();
+
+        var result = await service.ListAsync(Member, new ResourceQuery(null, null, true, 1, 25), TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.DoesNotContain(result.Value.Items, resource => resource.Id == RetiredRoomId);
+        Assert.Equal(2, result.Value.TotalCount);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Admin_asking_for_retired_resources_sees_them()
+    {
+        var service = ServiceWithRoomsAndACar();
+
+        var result = await service.ListAsync(Admin, new ResourceQuery(null, null, true, 1, 25), TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.Contains(result.Value.Items, resource => resource.Id == RetiredRoomId);
+        Assert.Equal(3, result.Value.TotalCount);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Admin_not_asking_for_retired_resources_does_not_see_them()
+    {
+        var service = ServiceWithRoomsAndACar();
+
+        var result = await service.ListAsync(Admin, new ResourceQuery(null, null, false, 1, 25), TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.DoesNotContain(result.Value.Items, resource => resource.Id == RetiredRoomId);
+    }
+
+    [Fact]
+    public async Task Type_filter_and_paging_reach_the_repository_unchanged()
+    {
+        var repository = new FakeResourceRepository(new ResourceBuilder().WithId(ActiveCarId).AsCar("TE57 CAR").Build());
+        var service = new ResourceService(repository);
+
+        var result = await service.ListAsync(Member, new ResourceQuery("Car", "Test floor 2", false, 2, 10), TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal(new ResourceQuery("Car", "Test floor 2", false, 2, 10), repository.LastQuery);
+    }
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Users/UserServiceTests.cs b/tests/Aries.Bookings.Services.Tests/Users/UserServiceTests.cs
new file mode 100644
index 0000000..2d85556
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Users/UserServiceTests.cs
@@ -0,0 +1,45 @@
+using Aries.Bookings.Domain.Audit;
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Users;
+using Aries.Bookings.Services.Tests.Builders;
+using Aries.Bookings.Services.Tests.Fakes;
+
+namespace Aries.Bookings.Services.Tests.Users;
+
+public sealed class UserServiceTests
+{
+    private static readonly Guid MemberId = new("0193b2c0-0000-7000-8000-000000000121");
+    private static readonly Guid OtherMemberId = new("0193b2c0-0000-7000-8000-000000000122");
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Current_user_is_the_actors_own_user()
+    {
+        var member = new UserBuilder().WithId(MemberId).WithName("Ines Okoro").WithEmail("ines.okoro@example.org").Build();
+        var other = new UserBuilder().WithId(OtherMemberId).WithName("Theo Marsh").WithEmail("theo.marsh@example.org").Build();
+        var service = new UserService(new FakeUserRepository(member, other));
+        var actor = new Actor(MemberId, Role.Member, Channel.Api, null);
+
+        var result = await service.GetCurrentUserAsync(actor, TestContext.Current.CancellationToken);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal(MemberId, result.Value.Id);
+        Assert.Equal("Ines Okoro", result.Value.Name);
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Current_user_whose_row_is_missing_is_not_found_with_USER_2()
+    {
+        var other = new UserBuilder().WithId(OtherMemberId).Build();
+        var service = new UserService(new FakeUserRepository(other));
+        var actor = new Actor(MemberId, Role.Member, Channel.Api, null);
+
+        var result = await service.GetCurrentUserAsync(actor, TestContext.Current.CancellationToken);
+
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal(ViolationKind.NotFound, violation.Kind);
+        Assert.Equal("USER-2", violation.RuleId);
+    }
+}
diff --git a/tests/postman/README.md b/tests/postman/README.md
new file mode 100644
index 0000000..ea75d61
--- /dev/null
+++ b/tests/postman/README.md
@@ -0,0 +1,27 @@
+# Postman
+
+By-hand exploration of the API and the QA smoke check (e2e C3).
+
+## In Postman
+
+1. Import the three files here: `aries-bookings.postman_collection.json`, `local.postman_environment.json` and
+   `live.postman_environment.json`.
+2. Pick an environment (top right). `local` points at `http://localhost:5080`; `live` at the Render app.
+3. Set `role` in the environment to `Member` or `Admin`.
+4. Open a folder (one per node, `F2 skeleton` first) and run it.
+
+You never type a password. Before each request the collection signs in through the demo picker
+(`GET /api/demo-accounts`, then `POST /api/demo-sessions`) as `{{role}}` and keeps the token until a minute before
+it expires. Requests that need one particular role sign in as that role themselves. No password or key is stored in
+these files.
+
+## From the command line (QA)
+
+```sh
+npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json \
+  -e tests/postman/local.postman_environment.json \
+  --env-var baseUrl=http://localhost:<port> --folder "F2 skeleton"
+```
+
+The app must run with the demo seed on (`Seed:Enabled=true`) and the picker on (`Demo:PickerEnabled=true`). QA
+never runs the collection against `live`; that environment is for exploring by hand.
diff --git a/tests/postman/aries-bookings.postman_collection.json b/tests/postman/aries-bookings.postman_collection.json
new file mode 100644
index 0000000..174d617
--- /dev/null
+++ b/tests/postman/aries-bookings.postman_collection.json
@@ -0,0 +1,447 @@
+{
+  "info": {
+    "_postman_id": "0193b2c0-5f2a-7000-8000-00000000a001",
+    "name": "Aries bookings",
+    "description": "By-hand exploration and the QA smoke check (e2e C3). One folder per node, in node order; request names start with the rule ID.",
+    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
+  },
+  "auth": {
+    "type": "bearer",
+    "bearer": [{ "key": "token", "value": "{{token}}", "type": "string" }]
+  },
+  "event": [
+    {
+      "listen": "prerequest",
+      "script": {
+        "type": "text/javascript",
+        "exec": [
+          "// e2e C3: sign in through the demo picker as {{role}} when there is no token or it expires within a minute.",
+          "const baseUrl = pm.variables.get('baseUrl');",
+          "const role = pm.variables.get('role') || 'Member';",
+          "const token = pm.collectionVariables.get('token');",
+          "const expiresAt = pm.collectionVariables.get('tokenExpiresAt');",
+          "const expiring = !expiresAt || new Date(expiresAt).getTime() - Date.now() < 60 * 1000;",
+          "if (!token || expiring) {",
+          "  pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
+          "    if (error) { console.error(error); return; }",
+          "    const account = accounts.json().find((candidate) => candidate.role === role);",
+          "    if (!account) { console.error('No demo account with role ' + role); return; }",
+          "    pm.sendRequest({",
+          "      url: baseUrl + '/api/demo-sessions',",
+          "      method: 'POST',",
+          "      header: { 'Content-Type': 'application/json' },",
+          "      body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
+          "    }, (signInError, session) => {",
+          "      if (signInError) { console.error(signInError); return; }",
+          "      pm.collectionVariables.set('token', session.json().accessToken);",
+          "      pm.collectionVariables.set('tokenExpiresAt', session.json().expiresAt);",
+          "    });",
+          "  });",
+          "}"
+        ]
+      }
+    }
+  ],
+  "variable": [
+    { "key": "token", "value": "" },
+    { "key": "tokenExpiresAt", "value": "" }
+  ],
+  "item": [
+    {
+      "name": "F2 skeleton",
+      "description": "USER-2, API-1, API-2, API-3, DATA-1 on the skeleton's routes. Requests that need one role whatever {{role}} is sign in as that role in their own pre-request script.",
+      "item": [
+        {
+          "name": "API-1 · OpenAPI document → 200",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('lists the F2 routes', () => pm.expect(pm.response.json().paths).to.include.keys('/api/sessions', '/api/demo-accounts', '/api/demo-sessions', '/api/me', '/api/resources'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/openapi/v1.json", "host": ["{{baseUrl}}"], "path": ["openapi", "v1.json"] }
+          }
+        },
+        {
+          "name": "API-1 · API reference at /docs → 200",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": ["pm.test('status 200', () => pm.response.to.have.status(200));"]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/docs", "host": ["{{baseUrl}}"], "path": ["docs"] }
+          }
+        },
+        {
+          "name": "DATA-1 · /health up after migrations → 200",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('status ok', () => pm.expect(pm.response.json().status).to.eql('ok'));"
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
+          "name": "USER-2 · demo accounts list an Admin and a Member → 200",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('an Admin and a Member', () => pm.expect(pm.response.json().map((account) => account.role)).to.include.members(['Admin', 'Member']));"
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
+          "name": "USER-2 · demo sign-in as Member → 201",
+          "event": [
+            {
+              "listen": "prerequest",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "const baseUrl = pm.variables.get('baseUrl');",
+                  "pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
+                  "  if (error) { console.error(error); return; }",
+                  "  const account = accounts.json().find((candidate) => candidate.role === 'Member');",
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
+                  "pm.test('a Member session', () => pm.expect(pm.response.json().user.role).to.eql('Member'));",
+                  "pm.test('a token', () => pm.expect(pm.response.json().accessToken).to.be.a('string').and.not.empty);"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "POST",
+            "header": [{ "key": "Content-Type", "value": "application/json" }],
+            "body": { "mode": "raw", "raw": "{ \"userId\": \"set-by-pre-request\" }", "options": { "raw": { "language": "json" } } },
+            "url": { "raw": "{{baseUrl}}/api/demo-sessions", "host": ["{{baseUrl}}"], "path": ["api", "demo-sessions"] }
+          }
+        },
+        {
+          "name": "USER-2 · demo sign-in as Admin → 201",
+          "event": [
+            {
+              "listen": "prerequest",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "const baseUrl = pm.variables.get('baseUrl');",
+                  "pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
+                  "  if (error) { console.error(error); return; }",
+                  "  const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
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
+                  "pm.test('an Admin session', () => pm.expect(pm.response.json().user.role).to.eql('Admin'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "POST",
+            "header": [{ "key": "Content-Type", "value": "application/json" }],
+            "body": { "mode": "raw", "raw": "{ \"userId\": \"set-by-pre-request\" }", "options": { "raw": { "language": "json" } } },
+            "url": { "raw": "{{baseUrl}}/api/demo-sessions", "host": ["{{baseUrl}}"], "path": ["api", "demo-sessions"] }
+          }
+        },
+        {
+          "name": "USER-2 · me with a token → 200",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('role is {{role}}', () => pm.expect(pm.response.json().role).to.eql(pm.variables.get('role')));",
+                  "pm.test('Cache-Control no-store', () => pm.expect(pm.response.headers.get('Cache-Control')).to.include('no-store'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/api/me", "host": ["{{baseUrl}}"], "path": ["api", "me"] }
+          }
+        },
+        {
+          "name": "USER-2 · me without a token → 401",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 401', () => pm.response.to.have.status(401));",
+                  "pm.test('problem+json', () => pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'));",
+                  "pm.test('ruleId USER-2', () => pm.expect(pm.response.json().ruleId).to.eql('USER-2'));",
+                  "pm.test('type /problems/unauthenticated', () => pm.expect(pm.response.json().type).to.eql('/problems/unauthenticated'));",
+                  "pm.test('traceId present', () => pm.expect(pm.response.json().traceId).to.be.a('string').and.not.empty);"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/api/me", "host": ["{{baseUrl}}"], "path": ["api", "me"] }
+          }
+        },
+        {
+          "name": "USER-2 · sign in with a wrong password → 401",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 401', () => pm.response.to.have.status(401));",
+                  "pm.test('ruleId USER-2', () => pm.expect(pm.response.json().ruleId).to.eql('USER-2'));",
+                  "pm.test('type /problems/unauthenticated', () => pm.expect(pm.response.json().type).to.eql('/problems/unauthenticated'));",
+                  "pm.test('traceId present', () => pm.expect(pm.response.json().traceId).to.be.a('string').and.not.empty);"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "POST",
+            "header": [{ "key": "Content-Type", "value": "application/json" }],
+            "body": { "mode": "raw", "raw": "{ \"email\": \"nobody.here@example.com\", \"password\": \"not-the-demo-one\" }", "options": { "raw": { "language": "json" } } },
+            "url": { "raw": "{{baseUrl}}/api/sessions", "host": ["{{baseUrl}}"], "path": ["api", "sessions"] }
+          }
+        },
+        {
+          "name": "API-3 · sign in with an unknown field → 400",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 400', () => pm.response.to.have.status(400));",
+                  "pm.test('no ruleId (shape error)', () => pm.expect(pm.response.json()).to.not.have.property('ruleId'));",
+                  "pm.test('errors{} present', () => pm.expect(pm.response.json().errors).to.be.an('object'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "POST",
+            "header": [{ "key": "Content-Type", "value": "application/json" }],
+            "body": { "mode": "raw", "raw": "{ \"email\": \"nobody.here@example.com\", \"password\": \"not-the-demo-one\", \"rememberMe\": true }", "options": { "raw": { "language": "json" } } },
+            "url": { "raw": "{{baseUrl}}/api/sessions", "host": ["{{baseUrl}}"], "path": ["api", "sessions"] }
+          }
+        },
+        {
+          "name": "USER-2 · resources as Member asking for retired → 200, none retired",
+          "event": [
+            {
+              "listen": "prerequest",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "const baseUrl = pm.variables.get('baseUrl');",
+                  "pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
+                  "  if (error) { console.error(error); return; }",
+                  "  const account = accounts.json().find((candidate) => candidate.role === 'Member');",
+                  "  pm.sendRequest({",
+                  "    url: baseUrl + '/api/demo-sessions',",
+                  "    method: 'POST',",
+                  "    header: { 'Content-Type': 'application/json' },",
+                  "    body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
+                  "  }, (signInError, session) => {",
+                  "    if (signInError) { console.error(signInError); return; }",
+                  "    pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + session.json().accessToken });",
+                  "  });",
+                  "});"
+                ]
+              }
+            },
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('resources listed', () => pm.expect(pm.response.json().items).to.be.an('array').and.not.empty);",
+                  "pm.test('no retired resource', () => pm.response.json().items.forEach((item) => pm.expect(item.retired).to.eql(false)));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": {
+              "raw": "{{baseUrl}}/api/resources?includeRetired=true",
+              "host": ["{{baseUrl}}"],
+              "path": ["api", "resources"],
+              "query": [{ "key": "includeRetired", "value": "true" }]
+            }
+          }
+        },
+        {
+          "name": "USER-2 · resources as Admin with retired → 200, a page",
+          "event": [
+            {
+              "listen": "prerequest",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "const baseUrl = pm.variables.get('baseUrl');",
+                  "pm.sendRequest({ url: baseUrl + '/api/demo-accounts', method: 'GET' }, (error, accounts) => {",
+                  "  if (error) { console.error(error); return; }",
+                  "  const account = accounts.json().find((candidate) => candidate.role === 'Admin');",
+                  "  pm.sendRequest({",
+                  "    url: baseUrl + '/api/demo-sessions',",
+                  "    method: 'POST',",
+                  "    header: { 'Content-Type': 'application/json' },",
+                  "    body: { mode: 'raw', raw: JSON.stringify({ userId: account.userId }) }",
+                  "  }, (signInError, session) => {",
+                  "    if (signInError) { console.error(signInError); return; }",
+                  "    pm.request.headers.upsert({ key: 'Authorization', value: 'Bearer ' + session.json().accessToken });",
+                  "  });",
+                  "});"
+                ]
+              }
+            },
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('page shape', () => pm.expect(pm.response.json()).to.include.keys('items', 'page', 'pageSize', 'totalCount'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": { "type": "noauth" },
+            "method": "GET",
+            "header": [],
+            "url": {
+              "raw": "{{baseUrl}}/api/resources?includeRetired=true",
+              "host": ["{{baseUrl}}"],
+              "path": ["api", "resources"],
+              "query": [{ "key": "includeRetired", "value": "true" }]
+            }
+          }
+        },
+        {
+          "name": "API-3 · resources with an unknown type → 400",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 400', () => pm.response.to.have.status(400));",
+                  "pm.test('problem+json', () => pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'));",
+                  "pm.test('no ruleId (shape error)', () => pm.expect(pm.response.json()).to.not.have.property('ruleId'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "method": "GET",
+            "header": [],
+            "url": {
+              "raw": "{{baseUrl}}/api/resources?type=Boat",
+              "host": ["{{baseUrl}}"],
+              "path": ["api", "resources"],
+              "query": [{ "key": "type", "value": "Boat" }]
+            }
+          }
+        },
+        {
+          "name": "API-2 · unknown /api path → 404 problem",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 404', () => pm.response.to.have.status(404));",
+                  "pm.test('problem+json, not the web app', () => pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'));",
+                  "pm.test('traceId present', () => pm.expect(pm.response.json().traceId).to.be.a('string').and.not.empty);"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "method": "GET",
+            "header": [],
+            "url": { "raw": "{{baseUrl}}/api/no-such-collection", "host": ["{{baseUrl}}"], "path": ["api", "no-such-collection"] }
+          }
+        }
+      ]
+    }
+  ]
+}
diff --git a/tests/postman/live.postman_environment.json b/tests/postman/live.postman_environment.json
new file mode 100644
index 0000000..a0f2b9d
--- /dev/null
+++ b/tests/postman/live.postman_environment.json
@@ -0,0 +1,9 @@
+{
+  "id": "0193b2c0-5f2a-7000-8000-00000000a003",
+  "name": "Aries bookings · live",
+  "values": [
+    { "key": "baseUrl", "value": "https://aries-bookings.onrender.com", "type": "default", "enabled": true },
+    { "key": "role", "value": "Member", "type": "default", "enabled": true }
+  ],
+  "_postman_variable_scope": "environment"
+}
diff --git a/tests/postman/local.postman_environment.json b/tests/postman/local.postman_environment.json
new file mode 100644
index 0000000..f5b5267
--- /dev/null
+++ b/tests/postman/local.postman_environment.json
@@ -0,0 +1,9 @@
+{
+  "id": "0193b2c0-5f2a-7000-8000-00000000a002",
+  "name": "Aries bookings · local",
+  "values": [
+    { "key": "baseUrl", "value": "http://localhost:5080", "type": "default", "enabled": true },
+    { "key": "role", "value": "Member", "type": "default", "enabled": true }
+  ],
+  "_postman_variable_scope": "environment"
+}
diff --git a/tests/rule-counts.json b/tests/rule-counts.json
new file mode 100644
index 0000000..bc15ed9
--- /dev/null
+++ b/tests/rule-counts.json
@@ -0,0 +1,7 @@
+{
+  "API-1": 5,
+  "API-2": 11,
+  "API-3": 12,
+  "DATA-1": 6,
+  "USER-2": 44
+}
diff --git a/tests/rule-coverage.exempt.txt b/tests/rule-coverage.exempt.txt
new file mode 100644
index 0000000..a7f1b5d
--- /dev/null
+++ b/tests/rule-coverage.exempt.txt
@@ -0,0 +1,4 @@
+HAND-1 · proved by the handover, not a test
+HAND-2 · proved by the handover, not a test
+HAND-3 · proved by the handover, not a test
+HAND-4 · proved by the handover, not a test
diff --git a/tests/rule-coverage.pending.txt b/tests/rule-coverage.pending.txt
new file mode 100644
index 0000000..dbe57ce
--- /dev/null
+++ b/tests/rule-coverage.pending.txt
@@ -0,0 +1,44 @@
+USER-1
+USER-3
+RES-1
+RES-2
+RES-3
+RES-4
+RES-5
+CON-1
+CON-2
+CON-3
+CON-4
+CON-5
+CON-6
+CON-7
+CON-8
+CON-10
+BOOK-1
+BOOK-2
+BOOK-3
+BOOK-4
+BOOK-5
+BOOK-6
+BOOK-9
+UTIL-1
+UTIL-2
+UTIL-3
+UTIL-4
+AGENT-1
+AGENT-2
+AGENT-3
+AGENT-4
+AGENT-5
+AGENT-6
+AUDIT-1
+AUDIT-2
+AUDIT-3
+AUDIT-4
+UX-1
+UX-2
+UX-3
+A11Y-1
+API-4
+API-5
+DATA-2
```
