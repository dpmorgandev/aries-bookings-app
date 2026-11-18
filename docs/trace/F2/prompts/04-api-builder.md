# 04 · api-builder · F2 · green-api · round 1

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD f1a94ae)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Acceptance

- The seams before any feature: four layers, the ports in Services, internal Persistence records and mappers, Result,
  RuleViolation and problem details, architecture tests A1–A12 green.
- CI green on main, render.yaml on branch live, released to live on Render + Neon.
- On the live URL: demo-picker sign-in as Admin and as Member, list the seeded resources.
- `/health` answers 200 without touching the database.
- Deployment C20 proofs pass, #9 included (the orchestrator and David run these at release; not tests).

## Task

Green on the API side for F2, outside-in in one dispatch: domain → services → persistence → api, per
docs/contracts/architecture.md (C1–C17, C17 is F2's scope), api-contract (C1–C8, routes marked [F2]), data-model
(the first migration: `btree_gist`, users, resources, resource types, idempotency_keys, the demo seed C10),
deployment (C2 Dockerfile, `.dockerignore`, `render.yaml`, `.github/workflows/ci.yml`, `docker-compose.yml`, C10/C11
`/health` and `/health/ready`) and testing C5 for the test host settings.

Make every test in red commit f1a94ae pass, and replace every `NotImplementedException` in `src/`. The failing tests
are listed in that commit's body (`git show -s f1a94ae`): Domain.Tests 9, Services.Tests 16, Api.Tests 69,
Architecture.Tests A3–A7, A9–A11, RuleIds. The seven guards that pass now must still pass.

Run tests with `dotnet run --project tests/<project> -- --filter-trait "Rule=<ID>"` (or `--filter-class`):
`dotnet test` exits 35 on this SDK (MTP handshake mismatch). Api.Tests need Docker (it is up).

The api-tester's red notes, for you to check against the tests, not to take on trust:
- The test host runs in environment `Testing`; ProblemDetailsTests adds a test-only ProbeController through
  `AddApplicationPart`, so the app must call `AddControllers` and `MapControllers`; ProblemCatalog needs a title for
  CON-1, CON-4 and BOOK-1 (or a fallback).
- Sign-in rate limits are partitioned per client IP and must work under TestServer, where `RemoteIpAddress` may be
  null.
- Tokens are issued on the FakeTimeProvider (2026-11-24T09:00Z): JWT lifetime validation uses the injected
  `TimeProvider`; `expiresAt` is written with a `Z`.
- `/health` is 200 `{status:"ok"}` while `ConnectionStrings:Bookings` is unreachable; `/health/ready` is 503 then;
  start-up migrations use `ConnectionStrings:Migrations`.
- Tests resolve `IPasswordHasher` from DI to hash test passwords.

Known open questions you do not decide: `IIdempotencyService` (architecture C16/C17 in F2 vs API-5 planned on F3);
build only what the tests and C17 require, and say in `notes[]` what you built for it. The architecture C14 vs
testing C7 trait conflict stays as the tests have it (`Trait("Arch", …)`).

Packages, csproj and props are the orchestrator's: a package, project reference or tool you need (for example
`dotnet-ef` for the migration) is a `requests[]` item. No secret in any file; the OpenAI key is not F2's.

List refactor candidates in your JSON if you see any.

## Lessons from earlier features

- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect
  them to pass on stubs that follow the architecture, and name them in the red commit.

## Reply: one JSON object as your agent file says
