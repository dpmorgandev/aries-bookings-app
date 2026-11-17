---
name: dotnet-api
description: How C# is written in the API projects - pragmatic SOLID, async with cancellation, EF Core reads, no N+1, structured logging, banned APIs, Mapperly mappers and ports in Services. Preloaded into api-builder, api-tester and reviewer.
user-invocable: false
---

# dotnet-api

Owning contract: `docs/contracts/architecture.md` (C1-C17), with shapes in `docs/contracts/data-model.md`
and `docs/contracts/api-contract.md`.

## Design, applied pragmatically

- **One job per class.** A service holds one area's use cases; a repository holds one aggregate's queries.
- **Interfaces only at real seams**: the `I*Service`s the Api calls and the ports in `Services/Ports/`.
  No interface with one implementation "for testing" elsewhere.
- **No speculative abstraction.** No generic repository, no mediator, no CQRS split, no base classes for
  one child, no options nobody sets.
- **Rule of three.** Duplicate twice; extract on the third copy.
- Records for commands, results and DTOs. `sealed` by default.

## Async all the way down

- Every I/O method is `async` and takes `CancellationToken ct` as its last parameter, passed to every call
  below it (`ToListAsync(ct)`, `SaveChangesAsync(ct)`).
- No `.Result`, `.Wait()`, `async void`, or `Task.Run` around I/O.

## EF Core

- Reads use `AsNoTracking()`. Writes load tracked records, change them through the mapper's `Apply`, and
  save once per use case through `IUnitOfWork`.
- **No N+1.** A list is one query: `Include` what you show, or project with `Select` into the shape you
  need. Never a query inside a loop over results.
- Filter and page in the database (`Where`, `OrderBy`, `Skip`, `Take`), never in memory.
- Raw SQL only through `FromSqlInterpolated` / parameters, and in migrations through `migrationBuilder.Sql`
  for the constraints EF can't model (BOOK-1's exclusion). Never string-concatenate SQL.
- Never `EnsureCreated`. Migrations only, applied at app start.
- Snake_case names come from `UseSnakeCaseNamingConvention()`; don't hand-name columns.

## Logging

- `ILogger<T>` with message templates: `logger.LogInformation("Booking {BookingId} refused by {RuleId}", id, ruleId)`.
  Never string interpolation into a log message.
- Log rule ID, outcome, entity id, `traceId`. Never a password, a token, a request header, the OpenAI key,
  or assistant message text. Exception messages from SDKs pass through `SecretRedactor`.

## Banned APIs (`BannedSymbols.txt`, a build error)

`DateTime.Now`, `DateTime.UtcNow`, `DateTime.Today`, `DateTimeOffset.Now`, `DateTimeOffset.UtcNow`,
`TimeProvider.GetLocalNow`, `TimeZoneInfo.Local`, `DatabaseFacade.EnsureCreated`, `EnsureCreatedAsync`.
Use the injected `TimeProvider` and `OfficeTime`.

## Mappers (Mapperly)

- Each mapper is `[Mapper] internal static partial class …Mapper`.
- Persistence maps domain → record (`ToRecord`) and onto a tracked record (`Apply`). Record → domain stays
  **hand-written** through the domain's `Restore(...)` (A10).
- Api maps contract ↔ domain (`ToResponse`, request → command). Controllers' public signatures use
  contract types only, never Domain types (A7).
- Never AutoMapper. Never map by reflection.

## Ports

- Declared in `Aries.Bookings.Services/Ports/` only. Implemented in Persistence (`internal sealed`).
- Services depend on ports; controllers and the assistant depend on `I*Service` (A6).
- `IAuditLog` has exactly one method, `Add` (A11).

## Controllers

- `sealed`, `[ApiController]`, inherit `ControllerBase`, name ends `Controller`, routed under `/api`.
- `[Authorize]` is the default (fallback policy); `[AllowAnonymous]` only where api-contract C3 says.
  Admin routes `[Authorize(Roles = "Admin")]`.
- One line of logic: call the service, then `result.IsSuccess ? Ok(...) : this.ToProblem(result.Violations)`.
- Path ids use `{id:guid}`. Create actions carry `[Idempotent]` (API-5).
- No CORS policy (same origin). OpenAPI on in every environment (API-1).

## Packages

Only those in architecture C12. A new one is a `requests[]` item; David decides.
Not used: MediatR, AutoMapper, FluentValidation, FluentAssertions, a Result library, Serilog, Swashbuckle.
