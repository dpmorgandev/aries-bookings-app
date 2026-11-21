# 28 · api-tester · F5 · work · round 6 (FAIL-1: findings 5 and 6, fake follows the port)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 1482c2c)

## Rules

The rule rows are those of `docs/trace/F5/prompts/01-api-tester.md` § Rules, unchanged.

## Acceptance

`tests/Aries.Bookings.Services.Tests` compiles and passes in full, F5-5.3 (`WhoMayBookChangeDetectionTests`)
included, with no assertion weakened.

## Task

Green `1482c2c` changed the port `src/Aries.Bookings.Services/Ports/IConstraintRepository.cs` (read it, and
`Ports/ConstraintRow.cs`). Update `tests/Aries.Bookings.Services.Tests/Fakes/FakeConstraintRepository.cs` to
implement it: `GetRowsForResourceAsync` and `GetRowsForTypeAsync` return each seeded constraint with a row id (give
seeded constraints stable ids), and `SetForResource` / `SetForType` take the rows and `now` and commit the rows'
constraints as the scope's set. Change only the fake and, where a test reads the fake's old members, the least
needed to keep its meaning; name every such change. `dotnet build Aries.Bookings.sln -warnaserror` exits 0,
`dotnet format --verify-no-changes` clean, `dotnet run --project tests/Aries.Bookings.Services.Tests` passes.
Nothing staged or committed.

## Lessons from earlier features

- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.

## Reply: one JSON object as your agent file says
