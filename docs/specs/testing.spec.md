---
spec: testing
status: decided
written: 2026-11-17
depends-on: [architecture, data-model, api-contract, assistant, web-architecture, screens, planning, branching, orchestration, traceability, harness, deployment]
rules: [BOOK-1, BOOK-2, BOOK-3, BOOK-9, CON-1, CON-2, CON-3, CON-4, CON-5, CON-7, CON-8, USER-2, API-1, API-2, API-3, API-5, DATA-1, DATA-2, AUDIT-1, AGENT-2, AGENT-6, UX-1, UX-2, UX-3]
---

# testing.spec.md

One spec for the API and the Angular app: what each test type proves, where tests live, the TDD order, the gates,
the QA table for sign-off, and how CI runs it. The end-to-end tests (parity specs, pixel baselines, journeys,
Postman) are e2e.spec (David, 2026-11-17, Q21).

## Dependencies

- **architecture:** the four layers, `Result<T>`, `RuleViolation`, injected `TimeProvider`. This spec tests them.
- **data-model:** the BOOK-1 exclusion constraint. This spec proves it on real Postgres.
- **api-contract:** routes, status codes, problem-details shape. Integration tests assert them.
- **web-architecture:** the Angular tree (C3), the pieces with logic (C2, C6, C7, C8). This spec says which get tests.
- **orchestration:** the feature loop and when QA runs. **traceability:** the `Rule:` trailer and the matrix.
  **harness:** who may write which paths. **deployment:** the CI workflow file and `render.yaml`.
- **e2e:** the Playwright parity specs, pixel baselines, journeys and the Postman collection (e2e C1–C4). This spec
  counts their tests (rule coverage C8, ratchet C10a) and shows their results in the QA table (C11).

ASSUMES (architecture, C14 as drafted): the arch-test library is `NetArchTest.eNhancedEdition` 1.4.5, and
architecture owns the rule list (A1..A12); this spec hosts the tests (C7).

ASSUMES (data-model): BOOK-1 is a Postgres exclusion constraint named `ex_bookings_no_overlap`:
`EXCLUDE USING gist (resource_id WITH =, occupied WITH &&) WHERE (status IN ('Confirmed','Pending'))`, where
`occupied` is a `tstzrange` `[start, end + buffer)` (CON-7) and blocks (RES-5) are rows of kind `Block`. A clash
raises SQLSTATE `23P01`, which Persistence maps to a BOOK-1 conflict (409).

ASSUMES (architecture and deployment, as drafted): demo seeding (DATA-2) is switched by `Seed:Enabled` (`false` in
tests except the one seed test). Migrations run at app start on `ConnectionStrings:Migrations`; app traffic uses
`ConnectionStrings:Bookings`. Starting the test host therefore migrates the test database.

ASSUMES (assistant): the model call is behind one interface, `IChatModel`, in `Api/Assistant/`, so tests swap in a
scripted fake that returns fixed tool calls. No test calls OpenAI.

ASSUMES (data-model and deployment, as drafted): Postgres 17 on Neon and locally. The test image is the same major,
`postgres:17`.

ASSUMES (harness): the `api-tester` writes the .NET test projects and `tests/postman/**`; the `web-tester` writes
`**/*.spec.ts` and `tests/Aries.Bookings.Web.UiCheck/**`; neither builder may edit those. Each tester may add
throwing stubs on its own side of `src/` (C3). `scripts/test-ratchet.mjs`, `tests/rule-counts.json`,
`tests/ratchet.rulings.txt` and the snapshot files `tests/Aries.Bookings.Web.UiCheck/**/*-snapshots/**` are written
only by the orchestrator (protected for every agent).

ASSUMES (api-contract): `Idempotency-Key` is optional on the create calls (`POST /api/bookings`, `/api/blocks`,
`/api/users`, `/api/resources`, `/api/assistant/proposals/{id}/confirmation`), scoped to the signed-in user, and
stored with its response for 24 h; same key and same body → the first response; same key and a different body →
422 `/problems/idempotency-key-reused` with `ruleId` `API-5`.

ASSUMES (branching): CI runs on pushes to `main` only (`live` is added only if F2's proof shows Render needs it);
feature branches are checked by the local gates.

## Research

- **xUnit v3** (NuGet, fetched 2026-11-17): `xunit.v3` **4.0.3** (released 2026-11-08,
  https://xunit.net/releases/v3/4.0.3). Since 4.0.0 (2026-08-14) "the default version of Microsoft Testing Platform
  support now is v2" and MTP v1 is no longer supported; on the .NET 10 SDK, `global.json` must opt `dotnet test` into
  MTP (https://xunit.net/releases/v3/4.0.0). `xunit.v3.assert` 4.0.3.
- **Testcontainers** (NuGet, fetched 2026-11-17): `Testcontainers.PostgreSql` **4.17.0**. Usage:
  `new PostgreSqlBuilder("postgres:17").Build()`, `StartAsync()`, `GetConnectionString()`
  (https://dotnet.testcontainers.org/modules/postgres/). CI: GitHub-hosted runners match Microsoft-hosted agents,
  which have Docker pre-installed; Windows agents can't run Linux containers, so CI runs on Ubuntu
  (https://dotnet.testcontainers.org/cicd/).
- **Other packages** (NuGet, fetched 2026-11-17): `Microsoft.AspNetCore.Mvc.Testing` 10.0.15 (11.0.0 exists but is for
  .NET 11), `Microsoft.Extensions.TimeProvider.Testing` 10.11.0, `NetArchTest.eNhancedEdition` 1.4.5.
- **Angular tests** (https://angular.dev/guide/testing, fetched 2026-11-17): `ng test` runs **Vitest** by default.
- **Postgres versions on Neon:** 14 to 18 (https://neon.com/docs/postgresql/postgres-version-policy).
- **Reports for the ratchet** (https://xunit.net/docs/getting-started/v3/microsoft-testing-platform, fetched
  2026-11-17): on Microsoft Testing Platform, `--report-xunit --report-xunit-filename <file>` writes the xUnit v2+
  XML report (it carries each test's traits) to `--results-directory`.
- **David, 2026-11-17 ("apply"):** a per-rule test ratchet; API-5 and UX-2 tests; testers and builders split into
  API and web roles. The parity, baseline, journey and Postman parts of that ruling are e2e.spec's (Q21).
- **David, 2026-11-17 (Q14):** CON-8 is guarded in the database, so it gets a concurrency test (C6).
- **David, 2026-11-17 (Q11):** the live app serves `/openapi/v1.json` and a Scalar page at `/docs`; one smoke test
  proves both (C6).
- **Requirements:** BOOK-1 ("two simultaneous requests can't both succeed", 409), BOOK-3 (every violation listed),
  §4 Tests (xUnit v3, `[Trait("Rule", …)]`, rule-coverage check, real Postgres, "Angular tests: spec decides how
  much"), §4 B2 (gates cheapest first), SIGN-1 (one table: rule ID, what was tried, pass or fail).
- **uInsure's testing spec** carried over: one test project per layer; plain `Assert`; builders with valid defaults
  and no random data; a fixed test clock; boundary tests at, just inside and just outside each edge; the literal
  `Trait("Rule", …)`; `RuleCoverageTests` computed from source text with a pending list and a typo guard; red must
  compile and fail on an assertion (throwing stubs). Its F1 lesson, kept: **distinct test data and full read-back**,
  because canned responses passed five acceptance tests.
- **Cut from uInsure:** the stub-controller step and Pause 1, git hooks that run the suite, SQLite (we test on the
  real engine instead), trace trails and its derived-screen machinery. uInsure's web nodes ran 11 h+ each; that
  weight doesn't fit 3½ days. **Kept, lighter (David, 2026-11-17):** Postman as a by-hand smoke tool, not a gate (in
  uInsure it caught nothing the integration tests didn't); parity and pixel baselines on the node's own screens.

## Options

**T1. How to prove BOOK-1 under concurrency.**
1. **Two tests** (recommended): (a) a *deterministic* race: an open transaction holds an overlapping row while the
   API books the same slot; the API's domain check can't see the uncommitted row, so only the database can stop it;
   (b) a *burst*: 10 parallel identical requests, exactly one 201. Together they prove the constraint and the mapping.
2. The burst only. Always passes, but may never reach the constraint: the domain check might catch every one.
3. A test seam in Services that pauses between check and insert. Deterministic, but puts test code in production.

**T2. Integration-test isolation.** 1. **One container per test run, one fresh database per test class**
(recommended): real migrations per class, classes run in parallel. 2. Respawn to wipe tables between tests: one more
package to explain.

**T3. How much Angular testing.** 1. **Vitest on logic, plus Playwright parity specs per screen and ~6 journeys**
(recommended, David 2026-11-17): run locally at QA and in CI on `main` only. 2. Component tests for every screen:
screens are thin by rule (web-architecture C4); the cost is high and parity covers what they'd check. 3. The full
e2e suite on every branch: browser installs and flake on every push.

## Recommendation

T1.1, T2.1, T3.1. xUnit v3 4.0.3 on Microsoft Testing Platform, plain `Assert`, real Postgres 17 in Testcontainers,
a rule-coverage test that fails the build, a per-rule test ratchet, outside-in red → green → refactor with no stub
step, gates in B2 order, one QA table per feature.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

## Contract

### C1. Projects and packages

| Project | References | Holds |
|---|---|---|
| `tests/Aries.Bookings.Domain.Tests` | Domain | Every rule's logic at its boundaries. No database, no HTTP. |
| `tests/Aries.Bookings.Services.Tests` | Services, Domain | Use-case logic: all violations collected, alternatives chosen, audit entry built, assistant tools call the same services. Hand-written fake repositories. |
| `tests/Aries.Bookings.Api.Tests` | Api, Persistence | Integration over HTTP on real Postgres (C5, C6). |
| `tests/Aries.Bookings.Architecture.Tests` | all four `src` projects | Layer rules (C7) and the rule-coverage check (C8). |

- Packages, pinned once in the root `Directory.Packages.props`: `xunit.v3` 4.0.3, `Testcontainers.PostgreSql` 4.17.0,
  `Microsoft.AspNetCore.Mvc.Testing` 10.0.15, `Microsoft.Extensions.TimeProvider.Testing` 10.11.0,
  `NetArchTest.eNhancedEdition` 1.4.5. A patch bump is allowed with a green suite.
- `global.json` at the root: `{ "sdk": { "version": "10.0.x", "rollForward": "latestFeature" }, "test": { "runner": "Microsoft.Testing.Platform" } }`
  (architecture fixes the exact SDK).
- **Not used:** FluentAssertions (commercial licence since v8), Moq or other mocking libraries, AutoFixture, Bogus,
  Respawn, SQLite, EF InMemory, `.http` files (Postman replaces them, e2e C3).

### C2. Conventions

- **Naming.** Class = subject + `Tests` (`BookingIntervalTests`, `CreateBookingEndpointTests`). Method = a sentence
  with underscores: `Booking_ending_exactly_at_19_00_inside_the_window_is_allowed`. One behaviour per test.
- **Rule trait.** Every test that proves a rule carries `[Trait("Rule", "BOOK-1")]`: a string literal, one ID per
  attribute, the ID exactly as in `requirements.md`. A test may carry several. Plumbing tests carry none.
  Run one rule: `dotnet test --project tests/Aries.Bookings.Domain.Tests -- --filter-trait "Rule=CON-4"`.
- **Clock.** `TestClock.Now = 2026-11-24T09:00:00Z` (a Tuesday, GMT, so UTC = London). Every boundary is arithmetic
  from it. `FakeTimeProvider` wherever "now" matters. Tests never read the real clock.
- **Builders** in `tests/<project>/Builders/`. `Build()` with no overrides is **valid** relative to `TestClock.Now`;
  a test overrides only the field under test. No random data.
- **Distinct test data.** Builder defaults never equal api-contract's example payloads. Every success test asserts at
  least one value it set itself.
- **Full read-back.** Every create or change test reads the resource back with `GET` and compares it to what it sent,
  through one shared helper per resource. Derived values (utilisation %, an end time) are literals in the test.
- **Assertions.** Plain `Assert`. For errors: status first, then the problem body: `ruleId`, `traceId` present, and
  for 422 the full `violations[]` rule-ID set; for BOOK-9 the `alternatives[]`.

### C3. Outside-in TDD order (each feature)

Orchestration's dispatches (one RED, then GREEN api, GREEN web, REFACTOR) set who works when. This is the order
the testers and builders work in inside them.

| # | Step | Who (dispatch) | What | Commit `Step:` |
|---|---|---|---|---|
| 1 | **Red: acceptance** | api-tester (RED) | Api.Tests for every rule of the feature: each success and each failure row, traited. Throwing stubs in `src/` only so it compiles. | `red` |
| 2 | **Red: units** | api-tester, web-tester (RED) | api-tester: Domain.Tests at every boundary (C4); Services.Tests where a service has logic; the node's Postman folder (e2e C3). web-tester, when the node has UI: Vitest for any new logic file (C9), a parity spec per node screen (e2e C1), and the journeys e2e C2 gives the node. | `red` (one commit with step 1) |
| 3 | **Green, inside out** | api-builder (GREEN api) | Domain → Services → Persistence (migration) → Api. Units go green first; **the acceptance suite goes green last**. | `green` |
| 4 | **Screen** | web-builder (GREEN web) | The screen from the kit, wired to the API; its red Vitest goes green, and its parity specs and journeys pass locally without pixel shots (`npm run e2e -- --ignore-snapshots`). | `green` |
| 5 | **Refactor** | api-builder or web-builder (REFACTOR) | No behaviour change; the full suite stays green. | `refactor` |
| 6 | Gates, review, QA | orchestrator | C10, then C11. | — |

- **Red must fail first, and fail for the right reason.** Red compiles and fails on an assertion. A compile error,
  a missing type, a host that didn't start or a Docker error is not red. Each tester runs its new tests and records the
  failing test names in the red commit body. A new rule-traited test that **passes at red** is a finding: it proves
  nothing.
- **Throwing stubs.** A tester may add to its side of `src/` only type headers, member signatures and bodies of exactly
  `throw new NotImplementedException();`. Green replaces every one; a `NotImplementedException` left in `src/` fails
  review.
- No test is weakened or deleted after its red commit (the reviewer checks the diff; the ratchet, C10a, checks the
  counts).
- Commits carry the `Rule:` trailer (traceability owns the full set).

### C4. Domain tests: the boundary method

Test **at, just inside and just outside** each edge, on the 15-minute grid. The minimum cases:

| Rule | Must fail | Must pass |
|---|---|---|
| BOOK-2 | end = start; 10:05 start (off grid); start 15 min before now | 10:00–10:15; start = now rounded up to the grid |
| BOOK-1 (domain) | 10:00–11:00 vs existing 10:30–11:30; vs a `Block` | 11:00–12:00 after 10:00–11:00 (half-open); overlap with a cancelled booking |
| CON-1 | rooms 4 h 15 min | exactly 4 h |
| CON-2 | catering 23 h 45 min before start | exactly 24 h before |
| CON-3 | start at now + 60 days + 15 min | start at now + 60 days |
| CON-4 | Mon 07:45 start; Mon 18:30–19:15; Saturday 10:00 | Mon 08:00–09:00; Mon 18:00–19:00 |
| CON-4 (BST) | 2027-06-15T06:45Z (07:45 BST) | 2027-06-15T07:00Z (08:00 BST) |
| CON-4 (clock change) | — | the window is read in London time on 2027-03-28 and 2027-10-31 (one test each) |
| CON-5 | attendees = seats + 1; catering headcount > room seats | attendees = seats |
| CON-6 | Member without the driver flag books a car | Member with the flag |
| CON-7 | car 13:15 start after a 10:00–13:00 car booking with a 30 min buffer | 13:30 start |
| CON-8 | a third active future car booking | the second; a third after one was cancelled |
| BOOK-3 | one booking breaking CON-1, CON-3 and CON-5 returns all **three** violations | — |
| UTIL-1 | — | 22 booked h in a 55 h window = 40 %; cancelled hours not counted |

Each row is its own test (no `[Theory]` across a boundary). Other rules get the same treatment in their feature's red.

### C5. Integration harness (real Postgres)

- **One container per test run.** `PostgresFixture` (an xUnit v3 assembly fixture, `[assembly: AssemblyFixture(typeof(PostgresFixture))]`)
  starts `new PostgreSqlBuilder("postgres:17").Build()` once and stops it at the end.
- **One database per test class.** `ApiFactory : WebApplicationFactory<Program>` (one per class, `IClassFixture`)
  creates a database named `t_<class>_<8 hex>` in that container and points both `ConnectionStrings:Bookings` and
  `ConnectionStrings:Migrations` at it. App
  start runs the real EF migrations, so every class also proves the migrations (DATA-1).
- `ConfigureTestServices`: replace `TimeProvider` with a `FakeTimeProvider` at `TestClock.Now` (exposed as
  `factory.Clock`); replace `IChatModel` with `ScriptedChatModel`; set `Seed:Enabled=false`, `Demo:PickerEnabled=true` and a
  test `Auth:SigningKey`.
- Add `public partial class Program;` to the Api if `Program` isn't visible to the test project.
- **Sign-in helper.** `await factory.SignInAs(Role.Admin)` inserts a user with a known password and calls the real
  `POST /api/sessions`, returning an `HttpClient` with the bearer token. Tests never forge tokens.
- **Docker must be running.** If Testcontainers can't reach Docker, that is an environment failure: report it to
  David, don't open a finding.

### C6. Required integration tests (beyond each feature's own rows)

- **BOOK-1, database only:** `Overlapping_active_rows_inserted_by_sql_raise_23P01`; touching rows `[10,11)` and
  `[11,12)` both insert; a cancelled row doesn't conflict; a `Block` row conflicts.
- **BOOK-1, deterministic race (T1a):** test opens its own `NpgsqlConnection`, begins a transaction, inserts an
  active booking for Room A 10:00–11:00, **doesn't commit**. It starts `POST /api/bookings` for the same slot (the
  domain check passes: it can't see the uncommitted row; the insert waits on the constraint). The test polls
  `pg_stat_activity` until a session shows `wait_event_type = 'Lock'` (max 10 s), so it knows the API reached the
  insert, then commits its transaction. The API call returns **409** with `ruleId` `BOOK-1` naming 10:00–11:00. The table holds exactly one
  active booking for that slot.
- **BOOK-1, burst (T1b):** 10 `HttpClient`s (separate signed-in Members) send the same booking at once with
  `Task.WhenAll`. Exactly one **201**, nine **409** with `ruleId` `BOOK-1`, none 500. One active row in the table.
- **CON-8, concurrency (Q14):** a Member with quota 2 already holds one active future car booking. Two
  `HttpClient`s for that Member send two different car bookings at once with `Task.WhenAll`. Exactly one **201** and
  one **422** with `ruleId` `CON-8`, none 500; the table holds two active future car bookings for that Member.
  Traited `CON-8`.
- **API-1, OpenAPI smoke (Q11):** `GET /openapi/v1.json` and `GET /docs` each return **200** without a token.
- **BOOK-9:** a 409 carries `alternatives[]` with at least one free slot on the same resource and one other resource
  of the same type that fits; booking an alternative returns 201.
- **USER-2:** no token → 401; Member token on an Admin route → 403; each problem body has `ruleId` `USER-2`.
- **API-2 / API-3:** an unknown JSON field → 400; a bad enum → 400; an unknown `/api/...` path → 404 problem details,
  **not** `index.html` (web-architecture C10).
- **AUDIT-1:** a write creates exactly one audit entry with who, when (= `factory.Clock` now), what, channel; a write
  that fails on the constraint leaves **no** entry (same transaction).
- **AGENT-2 / AGENT-6:** the scripted model asks to book a slot that breaks CON-1 → the reply carries `CON-1`; with
  no key configured, `GET /api/assistant/status` returns `enabled: false` and booking by REST still works.
- **DATA-2:** with `Seed:Enabled=true`, the demo users, rooms, cars, catering items and past bookings exist.
- **API-5, idempotency** (`IdempotencyTests`, each traited `API-5`):
  - same key, same body, sent twice → the second response has the first's status and body (same `id`); one row and
    one audit entry in the database. One test per create route.
  - same key, different body → 422, type `/problems/idempotency-key-reused`, `ruleId` `API-5`; nothing written.
  - the same key from two different users → two independent results.
  - `POST /api/users` with a key, then `factory.Clock.Advance(24 h + 1 min)`, then the same key and body → treated as
    new: 409 `USER-1` (the email now exists), proving the stored response expired.
  - 10 parallel requests with one key and one body → exactly one row, no 500.
  - no key → the create still works (201).

### C7. Architecture tests

`LayerTests` in Architecture.Tests implement **architecture's C14 rules (A1..A12) one test each**, named after the
rule (`A1_Domain_depends_on_no_framework_or_other_Aries_assembly`), traited `[Trait("Arch", "A1")]` (not `Rule`, so
the coverage check ignores them). At minimum they prove: Domain depends on nothing outward; Services doesn't
reference Persistence or Api; controllers and `Api/Assistant/` reach data only through `I*Service`. Banned clock
calls (`DateTime.Now` and friends) are architecture's analyzer, a build error, not a test.

### C8. Rule-coverage check

`RuleCoverageTests` in Architecture.Tests. It reads source text, so it needs no other test project built.
1. **Universe U** = IDs in rule-table rows of `requirements.md` whose priority is **MUST or SHOULD**:
   regex `^\|\s*([A-Z][A-Z0-9]*-\d+)\s*\|\s*(MUST|SHOULD)\s*\|` (so `A11Y-1` counts).
2. **Tests T** = every `[Trait("Rule", "X")]` literal in `tests/**/*.cs`, plus every test title that starts with
   `X · ` in `src/Aries.Bookings.Web/**/*.spec.ts` and `tests/Aries.Bookings.Web.UiCheck/**/*.spec.ts`.
3. **Pending P** = `tests/rule-coverage.pending.txt`: rules of features not built yet, one per line. The node's api-tester or
   web-tester removes a feature's IDs in its red step. Empty after F8.
4. **Exempt E** = `tests/rule-coverage.exempt.txt`, `ID · reason` per line. Starts with `HAND-1..4` ("proved by the
   handover, not a test"). A rule cut by the cut order goes here with "cut, David, <date>". Only David adds lines.
5. **Fails, listing offenders, when:** an ID in U∖P∖E has no test; an ID in T isn't in `requirements.md` at all
   (typo guard, any priority); an ID in P already has a test (stale pending).
COULD rules don't have to have tests, but if built they get traited tests like any other.

### C9. Angular tests (lean, T3.1)

**Vitest via `ng test`, spec files beside the code** (`*.spec.ts`, Angular's default). Test only files with logic:
- `core/time/london-time.spec.ts`: GMT and BST, both 2027 clock-change days, the 01:30 that doesn't exist in spring.
- `core/problem/problem.spec.ts` and `error.interceptor.spec.ts`: each status maps as web-architecture C7; 401 clears
  the session.
- `core/auth/*.spec.ts`: `authGuard` redirects with `returnUrl`; `roleGuard('Admin')` blocks a Member; the
  interceptor adds the token to `/api/` only; an expired session is dropped on start.
- `core/follow/ui-follow.store.spec.ts`: each `uiActions` type; an unknown type is ignored.
- `core/time/london-time.spec.ts` also proves UX-1: `formatDate` → `24/11/2026`, `formatTime` → `14:00`,
  `parseUkDate('24/11/2026')` → `2026-11-24`, `parseUkDate('31/02/2026')` and `'11/24/2026'` → `null`.
- `core/write/write-action.spec.ts` (UX-2, API-5): `busy` is true while the call is in flight and false after
  success and after error; a second `run()` while busy sends **no** second request (`HttpTestingController` sees
  exactly one); the key passed is a UUID; it is **reused** after status 0 and after 503, and **new** after a 201 and
  after a 422.
- `core/write/idempotency.interceptor.spec.ts` (API-5): the header is on each create route, not on a `GET` or any
  other `POST`; a create with no context token gets a fresh key.
- `core/cache/session-cache.spec.ts` and `cache.interceptor.spec.ts` (UX-3): a second `get` of `resources` sends no
  request; a 2xx `POST` clears it; a 4xx `POST` doesn't; sign-out clears it; availability and bookings services send
  a request every call.
- Kit components **with outputs**: one test per output and per busy or disabled state (e.g. `ab-alternatives` emits
  the picked slot; `ab-proposal-card` emits confirm only on click; `ab-button` with `busy` is `disabled`, has
  `aria-busy="true"` and emits no click). `ab-date-field` (UX-1): shows `24/11/2026` for `2026-11-24`, emits the ISO
  date on valid input, emits `null` and shows its invalid state on `31/02/2026`. Display-only kit components and
  screens get none.

**Why this much:** these are the only places the UI decides anything. Screens are kit-only with no business logic
(web-architecture C4), so their bugs are visible, and the QA UI check plus David's eye catch them faster than
component tests. Expect about 45 to 55 tests in total.

### C10. Gates (B2: cheapest first; stop at the first failure)

| # | Gate | Command (repo root) |
|---|---|---|
| 1 | Build | `dotnet build Aries.Bookings.sln -warnaserror` and, in `src/Aries.Bookings.Web`, `npm run lint && npm run build` |
| 2 | Domain | `dotnet test --project tests/Aries.Bookings.Domain.Tests`, then `…Services.Tests`, then `…Architecture.Tests` (incl. rule coverage), then `npm test` in the web folder |
| 3 | Integration | `dotnet test --project tests/Aries.Bookings.Api.Tests` (needs Docker) |
| 3b | Ratchet | `node scripts/test-ratchet.mjs artifacts/test-results` (C10a) |
| 4 | Review | reviewer and security agents (orchestration) |

Every `dotnet test` in gates 2 and 3 adds `-- --report-xunit --report-xunit-filename <project>.xml
--results-directory artifacts/test-results`, and `npm test` adds `-- --reporters=default --reporters=json
--output-file=../../artifacts/test-results/web.json` (`ng test` options, angular.dev/cli/test, fetched 2026-11-17). `artifacts/` is git-ignored. Parity, journeys and Postman
(e2e) run at QA (C11), not as gates, with one exception (F3/3): for a node with `screens`, g4 (orchestration C4,
rule coverage) runs `npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck` and counts a rule's
passed tests from the xUnit XML and, by title prefix `X · `, from `artifacts/test-results/web.json` and
`e2e.json` (as C10a does). A gate run takes no pixel shots and writes no snapshot file. Baselines are made only at
QA (`E2E_SHOTS=<the node's screens> npm run e2e -- --update-snapshots=missing`, e2e C1), and Playwright never
writes a snapshot without an explicit `--update-snapshots`. `E2E_SHOTS` set but empty names no screen and shoots
none; only an unset `E2E_SHOTS` (CI on `main`) shoots every screen with a baseline.

The rule-coverage check is a test inside Architecture.Tests, so `dotnet test` runs it; it has no separate command.

A compile, lint or format failure goes straight back to the builder for that side once (B1). Any other failure takes
FAIL-1.

### C10a. The test ratchet

`scripts/test-ratchet.mjs <reports folder>` (Node, built-ins only). It runs at gate 3b, and again at QA with the
Playwright JSON report (`artifacts/test-results/e2e.json`) added.
1. **Count.** From the reports, the number of **passed** tests per rule: an xUnit test with trait `Rule=X`, or a
   Vitest or Playwright test whose title starts with `X · `. A skipped or failed test does not count.
2. **Floor.** `git show main:tests/rule-counts.json` (`{ "BOOK-1": 14, … }`). No file on `main` yet → every floor is 0.
3. **Fails, listing offenders, when:**
   - a rule's count is below `main`'s, unless `tests/ratchet.rulings.txt` has a line for that rule;
   - a test file that exists on `main` is deleted on the branch
     (`git diff --name-status --diff-filter=D main...HEAD` over `tests/**/*.cs`, `**/*.spec.ts` and
     `tests/postman/*.json`), unless the ruling file names that path;
   - an existing snapshot file under `*-snapshots/` changed with no `baseline:<screen>` line (e2e C1).
4. **Rulings.** `tests/ratchet.rulings.txt`, one per line: `<RULE-ID | path | baseline:<screen>> · David, <date> ·
   <his words>`. Only David's words create a line (`baseline: <screen>`, `drop test: <path>`, or a rule's count,
   orchestration C5); the orchestrator writes it, and the node's sign-off commit quotes its lines.
5. **On pass** it writes the branch's counts to `tests/rule-counts.json`; the orchestrator commits it with the node,
   so after the merge `main` holds the new floor.

### C11. QA table (SIGN-1): `docs/qa/<node>.md`

Written by Claude after gate 4 passes. The app is started from the feature's commit against a local Postgres with
demo seed on, on the real clock.

```markdown
# QA · F4 · bookings
Commit: <sha> · Run: 2026-11-20 14:05 Europe/London · App: http://localhost:5080
Suite: build ✓ · domain 52/52 · services 14/14 · architecture 6/6 (rule coverage ✓) · integration 33/33 · web 18/18 · ratchet ✓
E2E: parity 24/24 · journeys 2/2 · shots 8 (new 8, changed 0) · Postman F4: 11/11

| Rule | What was tried | Result |
|---|---|---|
| BOOK-1 | Booked Room 3 tomorrow 10:00–11:00 as Member, then again as Admin → 201, then 409 naming 10:00–11:00 | PASS |
| BOOK-9 | The 409 offered 11:00–12:00 on Room 3 and Room 5; booked Room 5 in one click → 201 | PASS |
| CON-4 | Room 3 Saturday 10:00 → 422 CON-4 "Mon–Fri 08:00–19:00" | PASS |

## Live API calls
<each curl command as run, then its status line and the response's ruleId / key fields>

## E2E
<the `npm run e2e` command, pass counts, and each new or changed baseline at 1440 and 390 beside its signed mockup shot>

## Postman smoke
<the newman command and its summary>

## Sign-off
Waiting for David: type "sign off".
```

- One row per rule of the feature, at least. "What was tried" names the input and the outcome seen.
- Every row's call is a real HTTP call against the running app (curl or the node's Postman folder), not a test
  re-run.
- A FAIL row stops sign-off: it goes to FAIL-1 as a finding.
- Only David's "sign off" closes the feature. Claude never writes "signed off".

### C12. CI (GitHub Actions)

Deployment owns `.github/workflows/ci.yml`; it must run these steps on `ubuntu-latest` on every push to `main`:
1. `actions/setup-dotnet` with `global-json-file: global.json`; `actions/setup-node` with `node-version-file: .nvmrc`
   (repo root, Node 24) and npm cache.
2. Web: `npm ci`, `npm run lint`, `npm test`, `npm run build` in `src/Aries.Bookings.Web`.
3. API: `dotnet build Aries.Bookings.sln -c Release -warnaserror`, then `dotnet test --solution Aries.Bookings.sln -c Release --no-build`
   (all four projects, rule coverage included). Testcontainers uses the runner's Docker and pulls `postgres:17`; no
   service container or extra setup is needed.
4. **E2E, on pushes to `main` only** (a separate job): e2e C4.
5. The jobs' pass is the check `render.yaml`'s `autoDeployTrigger: checksPass` waits for.
Never run CI on a Windows runner (no Linux containers).

## Open questions

None. (The earlier OQ1, keeping Playwright out of CI, is superseded by David, 2026-11-17: parity and journeys run
in CI on `main`, e2e C4.)
