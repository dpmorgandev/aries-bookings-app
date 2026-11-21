# 17 · api-builder · F7 · green-api · round 2 · after F7/1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD 002071c)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |

## Acceptance

The criteria of finding `docs/trace/F7/findings/1.json` (F7-1.1, F7-1.2, F7-1.3). Read the finding in full.

## Task

Make the red tests of 002071c pass: `tests/Aries.Bookings.Api.Tests/Platform/ModelSqlLineEndingTests.cs` (F7-1.1 and
F7-1.2 fail at HEAD; F7-1.3 passes here and must keep passing). The finding's proposed fix, for you to check, not to
take on trust:

1. In `src/Aries.Bookings.Persistence/Configurations/ConstraintRecordConfiguration.cs`, make the
   `ck_constraints_values` SQL independent of the source file's line endings: its line breaks are always a single LF,
   and it equals, character for character, the SQL migration `20261120175225_ConstraintsAndCatering` created.
2. Put the `ck_constraints_values` string in `BookingsDbContextModelSnapshot.cs` and
   `20261121181046_AssistantMessages.Designer.cs` back to the LF form, as main's last Designer
   (`20261121010846_AuditEntryResourceTypeCode.Designer.cs`) has it. After that the only snapshot changes under
   `Migrations/` against main are the assistant tables.
3. No new migration: the database already holds the LF SQL. No `.gitattributes` change.

Then `dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0,
`dotnet ef migrations has-pending-model-changes --project src/Aries.Bookings.Persistence --startup-project
src/Aries.Bookings.Api` reports no changes, and `ModelSqlLineEndingTests` 3/3 and `MigrationTests` pass
(`dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class <Class>`; Docker is up). No test change.
Nothing staged or committed.

## Lessons from earlier features

- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.

## Reply: one JSON object as your agent file says
