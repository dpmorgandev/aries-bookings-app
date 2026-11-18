# F2 finding 2 · evidence

Step: review round 1 · packet docs/trace/F2/packet-1.md · HEAD 91c265d · patch-id 561e4b8f0e764526ff103d647e16da31c8543174

Verdicts (full text in the files):
- docs/trace/F2/verdicts/1-reviewer.json · FAIL · rules_missing DATA-1, API-1
- docs/trace/F2/verdicts/1-security.json · FAIL

## P1 findings (each fails the node)

- **R1 (DATA-1)** tests/Aries.Bookings.Api.Tests/Platform/MigrationTests.cs:50 · "All six DATA-1 tests are
  success-path. No DATA-1 test shows the database or the app refusing anything." (review-checklist 1)
- **R2 (API-1)** tests/Aries.Bookings.Api.Tests/Platform/OpenApiDocumentTests.cs:32 · "All five API-1 tests are
  success-path. No API-1 test sends a request that breaks the REST conventions." (review-checklist 1)
- **R3 (DATA-1)** src/Aries.Bookings.Persistence/PersistenceServiceCollectionExtensions.cs:16 ·
  "ConnectionStrings:Bookings is read only at first use. If it is missing, the app boots and /health answers 200,
  but every /api call returns 500." (architecture C10: a missing secret stops the app at boot)
- **R4 (API-1)** src/Aries.Bookings.Web/proxy.conf.json:2 · "The proxy targets localhost:5000, but the API launch
  profile listens on 5297 (launchSettings.json:8)." (web-architecture C9: target http://localhost:5080, the API's
  launch profile runs on 5080). The orchestrator wrote proxy.conf.json in SETUP (build(F2): packages, 16741fb).
- **S1 (API8:2023)** .github/workflows/ci.yml:17 · "CI secrets scan runs `sh .githooks/pre-commit --all`, but the
  script ignores `--all` and scans only `git diff --cached`. CI stages nothing, so the scan always passes." Also:
  "Its `password=` pattern also misses spaced C# and JSON forms." .githooks/ is harness.

## P2 findings (do not fail the node; listed for the record)

Reviewer R5–R14 and security S2–S8, see the verdict files. R5 depends on David's ruling on IIdempotencyService;
S2 on his ruling on test-only passwords.
