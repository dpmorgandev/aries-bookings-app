# 01 · api-tester · F2 · red-api · round 1

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD 16741fb)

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

Red on the API side for F2, following docs/contracts/testing.md (C1–C8, C10) and the skeleton scope in
docs/contracts/architecture.md C17, api-contract C8's routes marked [F2], data-model (the F2 migration's first
tables, users and resources, and the demo seed, C10) and deployment C10/C11 for `/health`.

- **Domain.Tests:** `Result` / `RuleViolation` / `ViolationKind` behaviour (architecture C3) at their boundaries;
  `TestClock` and builders per testing C2.
- **Services.Tests:** the F2 use cases (sign-in with a password, demo sign-in for seeded demo users only, current
  user, list resources with members never seeing retired ones) against hand-written fake ports.
- **Api.Tests** (real Postgres via Testcontainers, testing C5, C6): `POST /api/sessions`, `GET /api/demo-accounts`,
  `POST /api/demo-sessions`, `GET /api/me`, `GET /api/resources` (each success and each listed failure: 400, 401,
  403, 404, 429 where the contract lists it); problem-details shape with `ruleId` and `traceId` (API-2); unknown
  fields and bad enums give 400 (API-3); `/health` 200 without the database; the OpenAPI document published
  (API-1); migrations applied at start and `btree_gist` present (DATA-1); every `/api/...` response carries
  `Cache-Control: no-store`.
- **Architecture.Tests:** A1–A12 (architecture C14) and the rule-coverage check (testing C8).
- **Postman:** the node's folder `F2 skeleton` per docs/contracts/e2e.md, request names starting with the rule ID.
- Throwing stubs (`NotImplementedException`) only where a test needs a type to compile; no behaviour.
- Every rule test carries `[Trait("Rule", "<ID>")]` for USER-2, API-1, API-2, API-3 and DATA-1.
- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; each new test must fail on the stubs.
- The orchestrator owns csproj, props and package files: a package or reference you need is a `requests[]` item.

## Lessons from earlier features

- none (F2 is the first /feature node).

## Reply: one JSON object as your agent file says
