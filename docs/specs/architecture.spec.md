---
spec: architecture
status: decided
written: 2026-11-17
depends-on: [data-model, api-contract, assistant, web-architecture, deployment, testing]
rules: [USER-2, USER-3, AGENT-2, AGENT-6, AUDIT-1, AUDIT-4, API-2, API-3, API-5, DATA-1, BOOK-1, BOOK-9]
---

# architecture.spec.md

## Dependencies

- **data-model** (sister spec): owns tables, the BOOK-1 constraint SQL, seed data and the EF mapping detail. This spec
  owns the layers that use them.
- ASSUMES (api-contract): routes live under `/api`; sign-in is `POST /api/sessions` (email + password → token);
  the picker lists `GET /api/demo-accounts` and signs in with `POST /api/demo-sessions {userId}`; problem `type` is `/problems/{rule-id lower-case}`; api-contract owns
  the exact JSON options (strict input, API-3) and every response shape.
- ASSUMES (assistant): the assistant's code lives in `src/Aries.Bookings.Api/Assistant/`; it confirms a write by
  calling the same Services method the controller calls, with `Channel.Assistant` and the id of the user message that
  asked for it (AUDIT-4). How it talks to OpenAI is the assistant spec's.
- ASSUMES (web-architecture): the Angular app keeps the token in `sessionStorage`, sends it as
  `Authorization: Bearer …`, and sends `X-Client: web` on every call (this is how AUDIT-1's channel tells UI from API).
- ASSUMES (deployment): the Docker image is Debian-based (it carries `tzdata`, so `Europe/London` resolves); Render
  sets the environment variables in C10; app traffic uses Neon's pooled string, migrations the direct one.
- ASSUMES (testing): Api.Tests run the real migrations against a Testcontainers Postgres with `Seed:Enabled=false`.
- ASSUMES (harness): a protected-files hook denies every agent edits to `**/*.csproj`, `Directory.Packages.props`,
  `Directory.Build.props`, `global.json`, `BannedSymbols.txt` and `tests/Aries.Bookings.Architecture.Tests/**`; the
  orchestrator makes those edits after David's yes.
- ASSUMES (deployment): the privacy pre-commit and a CI step scan for secret patterns (`sk-…`, connection strings).
- ASSUMES (web-architecture): the Angular app sends a fresh `Idempotency-Key` (`crypto.randomUUID()`) per create
  attempt and reuses it only when retrying that same attempt.

## Research

- Requirements §4 "Layering, as uInsure", §2 preamble (UTC, Europe/London, `TimeProvider`, half-open), USER-2 (D3),
  AUDIT-1, AGENT-2, AGENT-6, API-2, DATA-1.
- uInsure's architecture spec, Contract C1–C8 and its 2026-10-18 amendment (a model per layer, interfaces at the seams,
  Persistence records internal, `Restore` called only from Persistence). Its code: `Domain/Common/Result.cs` (a list
  of violations, sorted by `RuleIds.Order`, `Value` throws on failure), `RuleViolation.cs` (`RuleId, Kind, Message,
  Extensions`), `Api/Errors/ResultExtensions.cs` (first violation names the problem; a 422 lists all in
  `violations[]`), `ProblemCatalog.cs` (rule ID → status, type, title in one place).
- uInsure's lesson (harness study §6): ~37 h for its API. We cut the SQLite/SQL Server dual provider and
  OpenTelemetry. Mapperly (Q5) and Scalar (Q11) stay, as uInsure, by David's rulings of 2026-11-17.
- uInsure's final shape is onion / clean-lite, but it added the seams (ports, internal records, mappers, problem
  details, architecture tests) after its first feature, costing a whole node; uInsure banned `IUnitOfWork` because it
  had one aggregate per write. David, 2026-11-17 (round 2): build the seams in F2, keep onion, keep UoW for AUDIT-1.
- API-5 (David, 2026-11-17: "we need to plan for concurrency"). IETF draft-ietf-httpapi-idempotency-key-header-08
  (fetched https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/, 22 Oct 2026): 422 for a key
  reused with a different payload, 409 while the first request with that key is still processing, 400 for a missing
  key where required; the server publishes its expiry.
- Secrets (David, 2026-11-17, round 2): local `dotnet user-secrets`, never a committed `.env`; Render secret in
  production; redacted in logs; a daily cap on assistant calls.
- Versions fetched 2026-11-17 from nuget.org: `Microsoft.EntityFrameworkCore` 10.0.15 (11.0.0 is out but targets
  .NET 11, so we stay on 10); `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 (needs EF Core ≥ 10.0.4);
  `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.15; `Microsoft.AspNetCore.OpenApi` 10.0.15;
  `NetArchTest.eNhancedEdition` 1.4.5 (MIT, Jun 2025); `Microsoft.CodeAnalysis.BannedApiAnalyzers` 5.6.0;
  `Testcontainers.PostgreSql` 4.17.0.
- EF Core "Applying migrations" (learn.microsoft.com, fetched 2026-11-17): runtime `MigrateAsync()` is acceptable
  "for applications that prefer simple deployment"; EF 9+ takes a database-wide lock; `UseAsyncSeeding` runs inside
  that lock; `MigrateAsync` throws if the model has pending changes; don't call `EnsureCreated` first.
- Npgsql concurrency docs (fetched): a `uint` mapped with `IsRowVersion()` uses Postgres `xmin`.
- Npgsql date/time docs (fetched): `DateTimeOffset` is written to `timestamptz` **only with offset 0**.

## Options

**O1 Saving several things in one transaction (AUDIT-1).**
A. Narrow repositories in Services plus one `IUnitOfWork.SaveChangesAsync`, all on the one scoped `DbContext`. One
   `SaveChanges` = one transaction, so the change and its audit entry commit together. *(recommended)*
B. Services use `DbContext` directly. Fewest types, but Services then references EF and the layering story goes.
C. Explicit `BeginTransaction` in every use case. Correct, but noise: EF already wraps one `SaveChanges` in a transaction.
uInsure banned a unit of work because each write touched one aggregate; ours touch two (the change and its audit
entry, AUDIT-1), across two repositories, so the one save needs one owner.

**O2 The role token (USER-2).**
A. JWT bearer, HS256, signed with a key from config, 8 h life, held by Angular in `sessionStorage`. Works the same
   from curl, tests and the UI. *(recommended)*
B. ASP.NET cookie auth (HttpOnly, SameSite=Strict). Safer against XSS token theft, but curl and reviewers need a
   cookie jar, and it needs an antiforgery story.
C. Opaque session id in a `sessions` table. Revocable, but one more table and a DB hit on every request.

**O3 Mapping between layers (decided, Q5).** A. Hand-written `ToRecord` / `ToDomain` / `ToResponse` methods (every
line explainable in the live round). B. Mapperly as uInsure (source-generated; a build error you must explain)
*(David's pick)*.

**O4 Where the assistant code lives.** A. `src/Aries.Bookings.Api/Assistant/`, a caller of Services like the
controllers *(recommended: keeps the fixed project list)*. B. A fifth project `Aries.Bookings.Assistant`.

**O5 Where idempotency (API-5) is handled.**
A. An Api action filter `[Idempotent]` on the create actions, storing through `IIdempotencyService` (Services) over a
   port implemented by a Persistence table *(recommended: the header is HTTP, so the Api reads it; the record must
   survive a restart, so Postgres holds it; use cases stay free of HTTP)*.
B. Inside each Services use case. Puts an HTTP header and response bodies into the application layer, five times.
C. A middleware with an in-memory cache. Lost on every Render restart or sleep, and it sees raw bytes, not routes.

## Recommendation

O1 A, O2 A, O3 B (David, Q5), O4 A, O5 A. Migrations and seeding at app start (Render's `preDeployCommand` is paid-only; EF 9+ locks).
Hand-rolled `Result<T>` exactly as uInsure, plus a `Forbidden` kind for ownership checks. A database conflict
(BOOK-1 exclusion, a unique index) is caught **in Services** and turned into a `Result` failure, so the controller
and the assistant receive the same answer with the same rule ID (AGENT-2).

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

- [ ] O1 one `IUnitOfWork` over narrow repositories (A) / `DbContext` in Services (B) / explicit transactions (C)
- [ ] O2 JWT bearer in `sessionStorage` (A) / cookie (B) / session table (C)
- [ ] O3 hand-written mappers (A) / Mapperly (B)
- [ ] O4 assistant in `Api/Assistant/` (A) / own project (B)
- [ ] O5 Api filter + Persistence-backed store (A) / in each use case (B) / in-memory middleware (C)

## Contract

**C1 Solution layout.** Root: `Aries.Bookings.sln`, `global.json` (.NET 10 SDK), `Directory.Build.props`
(nullable, warnings as errors, BannedApiAnalyzers on every `src` C# project), `Directory.Packages.props` (central
versions, C12), `BannedSymbols.txt`, `Dockerfile`, `render.yaml`.
```text
src/
  Aries.Bookings.Domain/        BCL only. No PackageReference, no ProjectReference.
    Common/       Result.cs RuleViolation.cs ViolationKind.cs RuleIds.cs OfficeTime.cs
    Users/        User.cs Role.cs
    Resources/    Resource.cs ResourceType.cs RoomFeature.cs
    Constraints/  Constraint.cs (+ one record per CON kind) ConstraintSet.cs ConstraintText.cs (CON-10 words)
    Bookings/     Booking.cs BookingKind.cs BookingStatus.cs CateringOrder.cs MenuItem.cs
    Audit/        AuditEntry.cs AuditAction.cs Channel.cs FieldChange.cs
    Utilisation/  UtilisationCalculator.cs UtilisationReport.cs
  Aries.Bookings.Services/      use cases; references Domain only
    Actor.cs  PersistenceConflictException.cs
    I*Service.cs + *Service.cs  (Auth, Users, Resources, Constraints, Bookings, Catering, Utilisation, Activity,
                                 AssistantMessages, Idempotency)
    Ports/  IUserRepository IResourceRepository IBookingRepository IMenuItemRepository IAuditLog IUnitOfWork
            IPasswordHasher IAssistantMessageRepository IIdempotencyStore
  Aries.Bookings.Persistence/   EF Core + Npgsql; references Services, Domain
    BookingsDbContext.cs  BookingsDbContextFactory.cs (design-time)  PersistenceServiceCollectionExtensions.cs
    Records/ (internal)  Configurations/  Mappers/ (internal, Mapperly: record ↔ domain, C12)
    Repositories/ (internal sealed)
    Migrations/  Seed/DemoSeed.cs
  Aries.Bookings.Api/           composition root; references Services, Persistence (Program.cs only), Domain
    Program.cs  Controllers/  Contracts/  Errors/ (ProblemCatalog ResultExtensions UnexpectedExceptionHandler)
    Auth/ (TokenIssuer AuthOptions HttpActorAccessor AspNetPasswordHasher)  Assistant/ (assistant spec)
    Mappers/ (internal, Mapperly: contract ↔ domain, C12)  Filters/
    wwwroot/ (Angular build, copied in by the Dockerfile; not committed)
  Aries.Bookings.Web/           Angular (web-architecture)
tests/
  Aries.Bookings.Domain.Tests/  Aries.Bookings.Services.Tests/  Aries.Bookings.Api.Tests/
  Aries.Bookings.Architecture.Tests/
```

**C2 Who may reference whom.** The pattern is **onion / clean-lite**, uInsure's final shape. Domain is the core
(entities, rules, `Result`; no dependencies). Services is the application ring: the use cases, plus the ports they
need, which Services owns. Persistence and Api are the outer ring: Persistence is the adapter that implements the
ports with EF Core; Api (controllers and the assistant) drives the use cases and is the composition root. Every
reference points inward. "Lite" means one Services project (no separate Application and Ports projects), no mediator,
no CQRS split, no generic repository.

| Project | May reference | Must not reference |
|---|---|---|
| Domain | BCL | any Aries project, any package, `System.TimeProvider` |
| Services | Domain | Persistence, Api, `Microsoft.EntityFrameworkCore*`, `Microsoft.AspNetCore*`, `Npgsql*`, OpenAI |
| Persistence | Services, Domain, EF Core, Npgsql | Api, `Microsoft.AspNetCore*` |
| Api | Services, Domain; Persistence from `Program.cs` only | any test project |
| Tests | the project under test (Architecture.Tests: all four) | — |

Services owns the ports (C1 `Ports/`); Persistence implements them. No generic repository. Controllers and the
assistant depend on `I*Service` interfaces, never on a port.

**C3 Result and RuleViolation (Domain/Common), ported from uInsure.**
```csharp
public enum ViolationKind { NotFound, Forbidden, Conflict, BusinessRule }      // → 404, 403, 409, 422
public sealed record RuleViolation(string RuleId, ViolationKind Kind, string Message,
    IReadOnlyDictionary<string, object?>? Extensions = null);   // e.g. BOOK-1: conflictingSlot, alternatives
public sealed class Result<T>
{
    public bool IsSuccess { get; }                      // Violations.Count == 0
    public T Value { get; }                             // throws InvalidOperationException on failure
    public IReadOnlyList<RuleViolation> Violations { get; }   // sorted by RuleIds.Order
    public static Result<T> Success(T value);
    public static Result<T> Failure(params RuleViolation[] violations);   // ≥ 1, else ArgumentException
}
public static class RuleIds { public const string Book1 = "BOOK-1"; /* every ID in requirements.md */
    public static IReadOnlyList<string> Order { get; } }   // requirements.md order
```
No exceptions for expected outcomes. Operations with nothing to return use `Result<T>` of the changed entity.

**C4 Evaluation order (every write use case).** 400 shape (model binding) → 401/403 route role (ASP.NET
`[Authorize]`) → 404 (Services) → 403 ownership, e.g. a Member cancelling another's booking (`Forbidden`, BOOK-4)
→ 409 state, e.g. cancelling twice (BOOK-4), each returned alone → all 422 rules collected together (BOOK-2, BOOK-3
over CON-1..8, RES-2, RES-4) → only if there are none, the BOOK-1 overlap check → save. Rules come before the overlap
check because "outside opening hours" is the more useful answer than "taken".

**C5 The error path.**
1. Domain returns `Result<T>`. Services return `Task<Result<T>>`.
2. A Postgres `23P01` (exclusion, BOOK-1) or `23505` (unique: USER-1 email, RES-1 name) is caught in the Persistence
   repository's save and rethrown as `PersistenceConflictException(ConflictReason.Overlap | DuplicateEmail |
   DuplicateName)`. The Services method catches it and returns `Result.Failure` with the rule ID. For `Overlap` it
   first reloads the clashing booking and BOOK-9's `alternatives[]` and puts both in `Extensions`.
3. Controller: `return result.IsSuccess ? Ok(...) : this.ToProblem(result.Violations);`
   `ResultExtensions.ToProblem` and `ProblemCatalog` are uInsure's, unchanged in shape: status from the first
   violation's kind, `type`, `title`, `detail`, `instance`, `ruleId`, `traceId`, and `violations[{ruleId, detail}]`
   on a 422; a single violation's `Extensions` are copied onto the body.
4. `DbUpdateConcurrencyException` (stale `xmin`) → `ConflictReason.Concurrency` → not caught by Services →
   `UnexpectedExceptionHandler` returns 409 `type: /problems/concurrency`, no `ruleId`, "changed meanwhile, retry".
5. Any other exception → 500, generic detail + `traceId`; the exception goes to the log only.
The assistant receives the same `Result` and explains its violations by rule ID (AGENT-2).

**C6 Time.** `TimeProvider.System` is registered in `Program`; tests use `FakeTimeProvider`. Each Services use case
reads `var now = clock.GetUtcNow();` **once** and passes `now` into the domain. The domain never sees a clock.
`OfficeTime` (Domain/Common) holds `Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London")`, `ToLocal`,
`ToUtc`, and the 15-minute grid check (BOOK-2). All stored instants are `DateTimeOffset` with offset 0 (the domain
factories call `.ToUniversalTime()`); Npgsql rejects any other offset. New ids are
`Guid.CreateVersion7(now)`, made in Services and passed to the domain factory.

**C7 The unit of work and AUDIT-1.** Repositories, `IAuditLog` and `IUnitOfWork` share the request-scoped
`BookingsDbContext`. Every write use case follows one shape:
```text
load (repositories) → now → domain call → on success: repository.Add/Update
→ auditLog.Add(AuditEntry.For(actor, now, action, entity, changes, reason)) → await unitOfWork.SaveChangesAsync(ct)
```
One `SaveChangesAsync` per use case, so the change and its history entry commit in one Postgres transaction or not
at all. This is why `IUnitOfWork` exists: AUDIT-1 writes the change and its audit entry across two repositories in one
transaction, so the save belongs to neither repository (uInsure banned UoW because its writes had one aggregate). No use case calls `SaveChangesAsync` twice. `IAuditLog` has `Add` only (no update, no delete); the table is
also guarded by a trigger (data-model). Reads never write audit entries. `AuditEntry.For` takes the before → after
field values; the Services method builds them from the entity before and after the domain call.
- **CON-8 is guarded in the database (Q14).** Booking create and change open the transaction first
  (`IUnitOfWork.BeginAsync`), lock the for-user's row (`IUserRepository.LockAsync`: `SELECT 1 FROM users WHERE id =
  @id FOR UPDATE`), then load, count the active bookings of that type, call the domain and save. A second request for
  the same user waits for the first commit and then counts its row, so the quota can't be beaten; other users never
  wait. Still one `SaveChangesAsync`; the commit releases the lock.

**C8 The actor.** `public sealed record Actor(Guid UserId, Role Role, Channel Channel, Guid? AssistantMessageId);`
Every Services method takes `Actor actor` as its first parameter. The Api builds it per request in
`HttpActorAccessor`: user id and role from the token's claims; `Channel.Ui` if the header `X-Client: web` is present,
else `Channel.Api`. The assistant builds `Actor(... , Channel.Assistant, messageId)` from the signed-in user's own
claims, so it can never act as anyone else or with another role (AGENT-2). Write use cases reload the user row and
return a `Forbidden` violation with rule USER-3 (403) if `IsActive` is false, so a deactivated user's token stops
working for writes at once (sign-in refuses them with 401).
BOOK-10's "for" user is a parameter of the booking use case, not part of the actor.

**C9 Auth (USER-2).**
- `POST /api/sessions` → `AuthService.SignIn(email, password)` → `IPasswordHasher.Verify` (Api's
  `AspNetPasswordHasher` wraps `Microsoft.AspNetCore.Identity.PasswordHasher<T>`, which ships in the ASP.NET Core
  shared framework; no package) → `TokenIssuer` signs a JWT.
- JWT: HS256; key `Auth:SigningKey` (≥ 32 bytes); issuer and audience `aries-bookings`; lifetime `Auth:TokenHours`
  (default 8); claims `sub` (user id), `name`, `role` (`Admin` | `Member`). Validated by `AddJwtBearer`; clock skew
  1 minute. No refresh tokens: after 8 h the user signs in again. Sign-out is the web dropping the token.
- Routes are `[Authorize]` by default (a fallback policy); `[AllowAnonymous]` only on `POST /api/sessions`,
  `GET /api/demo-accounts`, `POST /api/demo-sessions`, `/health` and the static Angular files. Admin routes use
  `[Authorize(Roles = "Admin")]`. 401 without a valid token, 403 with the wrong role (both `ruleId: USER-2`).
- Demo picker, when `Demo:PickerEnabled` is true (it is on the live app): `GET /api/demo-accounts` lists the seeded
  demo users (id, name, role); `POST /api/demo-sessions {userId}` → `AuthService.SignInDemo(userId)` issues the same
  JWT for a user flagged `demo` in the seed, with no password. Off → 404. The seeded password still works on the
  normal form (HAND-2 prints it in the README).
- Passwords are stored only as `PasswordHasher` hashes. Wrong email and wrong password give the same 401; a
  deactivated user gets 403 USER-3.

**C10 Configuration and secrets.** `appsettings.json` holds shape and safe defaults; `appsettings.Development.json`
points at a local Postgres (`docker run postgres:17`). Each section binds to an options class with
`ValidateDataAnnotations().ValidateOnStart()`, so a missing secret stops the app at boot, not at first use.

| Key (env var form) | Purpose | Where set |
|---|---|---|
| `ConnectionStrings__Bookings` | app traffic, Neon pooled endpoint | Render env (secret) |
| `ConnectionStrings__Migrations` | C11 only, Neon direct endpoint (EF's migration lock needs a real session) | Render env (secret) |
| `Auth__SigningKey`, `Auth__TokenHours` | JWT | Render env (secret), default 8 |
| `Seed__Enabled`, `Seed__DemoPassword` | DATA-2 seeding; every seeded account shares the password (stored hashed) | `true` + secret on Render; `false` in tests |
| `Demo__PickerEnabled` | C9 picker | `true` on Render |
| `OpenAI__ApiKey`, `OpenAI__Model` | AGENT-6; key optional, model `gpt-6-luna` | Render env (secret) |
| `Assistant__DailyCapPerUser`, `Assistant__DailyCapGlobal` | assistant spend cap (assistant C9) | defaults 50 and 500 |
| `Idempotency__Hours` | C16 expiry | default 24 |

- **Local secrets:** `Auth:SigningKey`, `Seed:DemoPassword` and `OpenAI:ApiKey` are set with `dotnet user-secrets`
  on `src/Aries.Bookings.Api` (its csproj carries a `UserSecretsId`; the Development environment loads them). No
  `.env` file is committed; `.gitignore` lists `.env*`. The README says how to set each and that no OpenAI key is
  included.
- **Production:** Render secret env vars (`sync: false`), never in the repo or CI.
- **Test-only keys.** `Clock:FixedNow`, `Assistant:Model=Scripted` and `Assistant:ScriptPath` are honoured only when
  `ASPNETCORE_ENVIRONMENT=E2e`. In any other environment the app refuses to start if any of them is set.
- No secret is committed. `OpenAI:ApiKey` is the one optional secret: missing means the assistant reports "not
  configured" and the app runs (AGENT-6). The key is read only in `Api/Assistant/`; it never reaches the browser.
- **Redaction:** no code logs a secret, a request header, a token or a raw SDK exception message (OpenAI's 401 text
  echoes part of the key). `Api/Errors/SecretRedactor.cs` replaces the configured secret values and the pattern
  `sk-[A-Za-z0-9_-]{8,}` with `[redacted]`; `UnexpectedExceptionHandler` and the assistant adapter pass every logged
  message through it. `System.Net.Http.HttpClient` logging is set to Warning. A test forces an OpenAI 401 and a 500
  and asserts the key's text appears in no captured log line.

**C11 Migrations and seeding at app start.** In `Program.cs`, after `Build()` and before `Run()`: build one
`BookingsDbContext` on `ConnectionStrings:Migrations`, `await db.Database.MigrateAsync()`, then delete expired `idempotency_keys` rows (C16), dispose it. The app does
not listen until this succeeds; a failed migration fails the deploy (deployment spec). EF's migration lock covers two instances starting together. Seeding is registered
with `UseAsyncSeeding` in `AddPersistence` and runs inside that call when `Seed:Enabled` is true; it inserts only into
an empty `users` table, so restarts never duplicate data. `EnsureCreated` is never called (banned, C13). CI runs
`dotnet ef migrations has-pending-model-changes` and fails if the model and migrations differ. One feature at a time
owns new migrations (requirements §4). `/health` returns 200 without touching the database (Neon compute budget);
`/health/ready` runs the `DbContext` check and is not used by the pinger.

**C12 Packages (no agent adds another: a new package or project reference is a request in the agent's receipt, David says yes, and the orchestrator edits the protected csproj and props files).** Versions pinned once in
`Directory.Packages.props`:

| Package | Project | Version |
|---|---|---|
| `Microsoft.EntityFrameworkCore` (+ `.Design`, PrivateAssets=all) | Persistence | 10.0.15 |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | Persistence | 10.0.3 |
| `EFCore.NamingConventions` (snake_case tables and columns, data-model) | Persistence | 10.0.1 |
| `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` | Persistence | 10.0.x, verify in F2 |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | Api | 10.0.15 |
| `Microsoft.AspNetCore.OpenApi` | Api | 10.0.15 |
| `Scalar.AspNetCore` (the `/docs` API reference, C15) | Api | 2.21.0 |
| `Riok.Mapperly` (source generator, PrivateAssets=all) | Persistence, Api | 4.3.1 |
| OpenAI client | Api | assistant spec pins it |
| `Microsoft.CodeAnalysis.BannedApiAnalyzers` (PrivateAssets=all) | all `src` C# | 5.6.0 |
| `xunit.v3`, `Microsoft.Extensions.TimeProvider.Testing`, `Microsoft.AspNetCore.Mvc.Testing`, `Testcontainers.PostgreSql` 4.17.0 | tests | testing spec pins the rest |
| `NetArchTest.eNhancedEdition` | Architecture.Tests | 1.4.5 |

Not added: MediatR, AutoMapper, FluentValidation, FluentAssertions, a Result library, Serilog, Swashbuckle,
ASP.NET Identity stores, any SQLite provider.

**C13 Banned APIs** (`BannedSymbols.txt`, `RS0030` is an error): `DateTime.Now`, `DateTime.UtcNow`,
`DateTime.Today`, `DateTimeOffset.Now`, `DateTimeOffset.UtcNow`, `TimeProvider.GetLocalNow`, `TimeZoneInfo.Local`
(use the injected `TimeProvider` and `OfficeTime`); `DatabaseFacade.EnsureCreated`, `EnsureCreatedAsync` (use
migrations). F2 checks whether a doc-ID without parameters bans every overload; if not, list each.

**C14 Architecture tests** (`tests/Aries.Bookings.Architecture.Tests`, NetArchTest + reflection + source text;
each test carries `[Trait("Rule", "ARCH-n")]`):

| # | Rule |
|---|---|
| A1 | Domain depends on no `Microsoft.*`, `System.TimeProvider`, `Npgsql*` or other Aries assembly |
| A2 | Services depends on no `Microsoft.EntityFrameworkCore*`, `Microsoft.AspNetCore*`, `Npgsql*`, OpenAI, Persistence, Api |
| A3 | Persistence depends on no `Microsoft.AspNetCore*`, Api |
| A4 | No `src` assembly references xunit, `Microsoft.Extensions.TimeProvider.Testing`, `Mvc.Testing`, Testcontainers |
| A5 | No Api type except `Program` depends on Persistence or `Microsoft.EntityFrameworkCore*` |
| A6 | No Api type (controllers, `Assistant/` included) depends on a type in `Services.Ports` (repositories, `IAuditLog`, `IUnitOfWork`): the UI, API and assistant reach data only through `I*Service` (AGENT-2) |
| A7 | Controllers are `sealed`, inherit `ControllerBase`, end in `Controller`; their public signatures use no Domain type |
| A8 | Domain entity types have no public setters and no non-public parameterless constructor |
| A9 | Every type in `Persistence.Records` and `Persistence.Repositories` is `internal`; no `IEntityTypeConfiguration<T>` targets a Domain type |
| A10 | Domain `Restore(...)` factories are called only from `Persistence` (source-text check over `src/`) |
| A11 | `IAuditLog` declares exactly one method, `Add` |
| A12 | Every public method on an `I*Service` whose name is not `Get*`, `List*`, `Find*`, `Search*`, `Preview*` or `SignIn*` takes `Actor` first (the audit needs a who) |

AUDIT-1's "same transaction" is proved behaviourally, not by these tests: testing spec owns one Api.Tests case per
write route asserting the entry exists, and one forcing the save to fail asserting neither row exists.

**C15 Cross-cutting.** Controllers are `[ApiController]`, `sealed`, routed under `/api`. Logging uses `ILogger`
message templates: rule ID, outcome, entity id, `traceId`. Never log passwords, tokens, the OpenAI key, or assistant
message text. OpenAPI: `AddOpenApi()` and `MapOpenApi()` in every environment, live included (the reviewers read
it, API-1), and `MapScalarApiReference("/docs")` serves a Scalar reference page over `/openapi/v1.json` (Q11). The
Api serves `wwwroot` with `UseStaticFiles` and `MapFallbackToFile("index.html")` for non-`/api` paths (and not
`/docs`).
- **Mappers (Q5).** Mapperly, as uInsure: each mapper is a `[Mapper] internal static partial class`. Persistence maps
  record ↔ domain (`ToRecord`, and `Apply` onto the tracked record); turning a record into a domain object stays
  hand-written, through the domain's `Restore(...)` (A10). Api maps contract ↔ domain (`ToResponse`, request →
  command). No AutoMapper.

**C16 Idempotency (API-5).** The create actions in api-contract C11 carry `[Idempotent]`
(`Api/Filters/IdempotencyFilter.cs`, an `IAsyncActionFilter`). It runs after authorization and after the
`[ApiController]` 400 check, so a bad shape or token never reserves a key. With no `Idempotency-Key` header it does
nothing. With one:
1. Validate the key (1–64 chars of `[A-Za-z0-9-]`, else 400). Hash = SHA-256 hex of `METHOD path` + newline + the
   action arguments serialised with the app's JSON options (so whitespace and field order don't matter).
2. `IIdempotencyService.ReserveAsync(actor, key, method, path, hash, ct)` (Services, over the `IIdempotencyStore`
   port; the filter never touches a port, A6) returns one of:
   `Reserved` → run the action; `Replay(status, location, body)` → return the stored response with header
   `Idempotent-Replayed: true`, the action doesn't run; `InProgress` → 409 `/problems/idempotency-key-in-progress`
   with `Retry-After: 2`; `KeyReused` → 422 `/problems/idempotency-key-reused`.
   Reserve first deletes this user's expired rows, then inserts the row with no status. A row with the same
   (user, key) and another hash is `KeyReused`; a completed one is `Replay`; one with no status younger than 2 min
   is `InProgress` (a concurrent insert's `23505` also maps here); one older than 2 min is abandoned and taken over.
3. After the action: a 2xx → `CompleteAsync(actor, key, status, location, bodyJson, ct)`; anything else →
   `ReleaseAsync(actor, key, ct)` deletes the row, so a refused request (it wrote nothing) can be retried and is
   checked again.
- The idempotency writes are their own small saves outside the use case; the use case still does exactly one
  `SaveChangesAsync` (C7). If the process dies between the use case's commit and `CompleteAsync`, a retry after 2 min
  runs again: BOOK-1's exclusion and USER-1's and RES-1's unique indexes then refuse the duplicate with a 409, so the
  worst case is a 409, never a second booking, block, user or resource.
- Expired rows (after `Idempotency:Hours`, 24) are swept at start-up after migrations (C11) and per user on
  reserve. No timer, so an idle app never wakes Neon. Table: data-model `idempotency_keys`.

**C17 The skeleton (F2) builds every seam before any feature.** The four projects and references (C1, C2), the ports
in Services, internal Persistence records, configurations and Mapperly mappers (for `users` and `resources`),
`Result`/`RuleViolation`/`ProblemCatalog`/`ResultExtensions` (C3, C5), `SecretRedactor` (C10), the idempotency
filter and table (C16), and architecture tests A1–A12 (C14) all land in F2, so F3 onwards only adds types inside
them. (uInsure added these after its first feature, which cost a whole node.)

**C18 Agent-facing extract.** The `dotnet-api` and architecture skills (api-builder, api-tester, reviewer) carry
C1–C17 only, no rationale.

## Open questions

- Decided by David, 2026-11-17 (Q4): the JWT stays in `sessionStorage`; the README names HttpOnly cookies and real
  SSO (OUT-2) as the next step.
- Decided by David, 2026-11-17 (Q14): CON-8's quota is guarded in the database (C7): the booking transaction locks
  the user's row before it counts, so two simultaneous requests can't leave a user over the quota.
- Decided by David, 2026-11-17 (Q5): Mapperly, as uInsure (O3, C12, C15).
