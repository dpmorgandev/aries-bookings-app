---
name: architecture
description: The app's layers, their direction, the Result and RuleViolation error path, time handling and the unit of work, with pointers to the contracts that own them. Preloaded into testers, builders, reviewer and investigator.
user-invocable: false
---

# architecture

The contracts are the truth. This skill tells you where to look and what is never negotiable.

## Where the contracts are

| Read | For |
|---|---|
| `docs/contracts/architecture.md` | projects, references, `Result`, error path, time, unit of work, auth, packages, banned APIs, A1-A12, idempotency |
| `docs/contracts/data-model.md` | domain types, tables, constraints, BOOK-1 in the database, audit entries, utilisation formulas, seed |
| `docs/contracts/api-contract.md` | routes, shapes, problem details, status codes, evaluation order, `alternatives[]`, `Idempotency-Key` |
| `docs/contracts/assistant.md` | the assistant's tools, turn loop, confirm before write, key safety, prompt-injection stance |
| `docs/contracts/web-architecture.md` | the Angular side (see the `angular-web` skill) |

Never open `docs/specs/` or `requirements.md`. Your prompt carries the node's rule rows.

## The four layers (onion, every reference points inward)

```text
Api  ──►  Services  ──►  Domain
Persistence ──►  Services, Domain        (Api references Persistence from Program.cs only)
```

- **Domain**: BCL only. Entities, rules, `Result<T>`, `OfficeTime`. No package, no Aries reference, no
  `TimeProvider`. Entities have no public setters; they are built by factories and rebuilt by `Restore(...)`.
- **Services**: the use cases (`I*Service` + `*Service`) and the ports in `Services/Ports/` (repositories,
  `IAuditLog`, `IUnitOfWork`, `IPasswordHasher`, `IIdempotencyStore`, …). No EF Core, ASP.NET, Npgsql or OpenAI.
- **Persistence**: EF Core + Npgsql. Implements the ports. Records, repositories and mappers are `internal`.
  `Restore(...)` is called only here.
- **Api**: controllers (`sealed`, `ControllerBase`, `[ApiController]`, under `/api`), the assistant, the
  composition root. Controllers and `Api/Assistant/` reach data only through `I*Service`, never a port.

The architecture tests A1-A12 check these. They are frozen once on `main`; you never edit them.

## Results, not exceptions

- Domain returns `Result<T>`; Services return `Task<Result<T>>`. No exceptions for expected outcomes.
- `RuleViolation(RuleId, Kind, Message, Extensions)`; `ViolationKind` maps to status:
  `NotFound` 404 · `Forbidden` 403 · `Conflict` 409 · `BusinessRule` 422.
- Rule IDs come from `RuleIds` constants (`RuleIds.Book1`), never a string typed inline.
- Every violation's message says what went wrong **and** how to fix it, with the request's own values.

## Evaluation order (every write use case)

400 shape → 401/403 route role → 404 → 403 ownership (BOOK-4) → 409 state, each returned alone → **all**
422 rules collected together (BOOK-2, BOOK-3 over CON-1..8, RES-2, RES-4) → only if none, the BOOK-1 overlap
check → save.

## The error path

1. Postgres `23P01` (exclusion, BOOK-1) or `23505` (unique: USER-1 email, RES-1 name) is caught in the
   repository's save and rethrown as `PersistenceConflictException(ConflictReason…)`.
2. The Services method catches it and returns `Result.Failure` with the rule ID. For an overlap it reloads
   the clashing booking and BOOK-9's `alternatives[]` into `Extensions`.
3. Controller: `return result.IsSuccess ? Ok(...) : this.ToProblem(result.Violations);`
4. Stale `xmin` → 409 `/problems/concurrency`, no `ruleId`. Anything else → 500, generic, `traceId`, log only.

## Time

- `TimeProvider` is injected. Each use case reads `var now = clock.GetUtcNow();` **once** and passes `now`
  into the domain. The domain never sees a clock.
- All stored instants are `DateTimeOffset` with offset 0. Bookings are half-open `[start, end)`:
  10:00-11:00 and 11:00-12:00 do not overlap.
- Office rules (CON-4 window, BOOK-2 15-minute grid, filter dates) are read in **Europe/London** through
  `OfficeTime`. BST and GMT both matter; so do the clock-change days.
- New ids are `Guid.CreateVersion7(now)`, made in Services and passed to the domain factory.
- Banned: `DateTime.Now`, `DateTime.UtcNow`, `DateTime.Today`, `DateTimeOffset.Now`, `DateTimeOffset.UtcNow`,
  `TimeProvider.GetLocalNow`, `TimeZoneInfo.Local`, `EnsureCreated(Async)` (a build error, `RS0030`).

## The unit of work and the audit (AUDIT-1)

```text
load → now → domain call → on success: repository.Add/Update
→ auditLog.Add(AuditEntry.For(actor, now, action, entity, changes, reason)) → await unitOfWork.SaveChangesAsync(ct)
```

- One `SaveChangesAsync` per use case. The change and its audit entry commit together or not at all.
- `IAuditLog` has `Add` only. Reads never write audit entries.
- CON-8: booking create and change begin the transaction, lock the user's row, then count and save.

## The actor

- `Actor(UserId, Role, Channel, AssistantMessageId)` is the first parameter of every Services write method
  (A12). The Api builds it from the token; the assistant builds it from the caller's own claims (AGENT-2).
- Writes reload the user; an inactive user gets 403 USER-3.
- BOOK-10's "for" user is a use-case parameter, not the actor.

## Idempotency (API-5)

Create actions carry `[Idempotent]`. The filter talks to `IIdempotencyService`, never a port. Details:
`docs/contracts/architecture.md` C16.
