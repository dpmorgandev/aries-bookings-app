# 06 · api-tester · bug3 · red-api · round 2 (test faults found at green)

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 1a35483, with the api-builder's green work uncommitted in the tree)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |

## Acceptance

- Each test below asserts what the contracts say, and passes on the tree as it stands. Fix the tests only, and change no src/ file.

## Task

The green gate found three faults in your red tests. The code is right in each case:

1. **`tests/Aries.Bookings.Api.Tests/Bookings/ExtremeInstantBookingTests.cs`:** the two first-instant tests (create and
   change) expect the violations `[BOOK-2, CON-4]`. But api-contract C2 item 4 orders a 422's violations by rule ID, and
   `RuleIds.Order` puts CON before BOOK. `BookingUnderConstraintsTests` already pins `[RES-2, CON-1, CON-5, BOOK-2]`.
   Expect `[CON-4, BOOK-2]`, and keep each violation's words exactly as they are.
2. **The same file, line 114:** `dotnet format --verify-no-changes` reports a WHITESPACE error. Fix it.
3. **`tests/Aries.Bookings.Api.Tests/Platform/AssistantMessageForeignKeyMigrationTests.cs`, line 98:** the query
   `SELECT count(*) FROM "__EFMigrationsHistory" WHERE "MigrationId" = …` fails with 42703, `column "MigrationId" does
   not exist`. Read the history table's real name and column names from the Persistence project's configuration, or
   from a database the factory has migrated, and use those.

Run with `dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class <class>`. Both classes must pass
(the migration backfill is now in the tree, with David's yes). Then run `dotnet format --verify-no-changes`, which
must exit 0. Nothing staged or committed.

## Lessons from earlier features

- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.

## Reply: one JSON object as your agent file says
