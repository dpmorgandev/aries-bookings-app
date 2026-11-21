# 27 · api-builder · F5 · green · round 3 (FAIL-1: findings 5 and 6)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 95dedcd)

## Rules

The rule rows are those of `docs/trace/F5/prompts/03-api-builder.md` § Rules, unchanged. This round touches CON-6
and AUDIT-1.

## Acceptance

`docs/trace/F5/findings/5.json` (F5-5.1 to 5.4) and `docs/trace/F5/findings/6.json` (F5-6.1 to 6.4), now tests in
red commit `23b0a05` (`git show 23b0a05 --stat`). F5-5.3 passes already and must stay green.

## Task

Make the 7 failing tests pass, per data-model C6 and C8 as changed today (David's SPEC FIX and RULE CHANGE AUDIT-1)
and architecture's Time and ids rules.

**F5/5 is a repeat cause (B3).** F5/3's fix compared typed values but CON-6's `SameValueAs` still compared a
trimmed flag. Take the finding's `different_approach`, not another equality tweak:
1. Make CON-6's value canonical once, on the write path only (trimmed flag, blank → null, empty roles → null).
   Never normalise on read.
2. `SameValueAs` and `StoredValue` compare and print exactly what is stored; remove `NormalisedFlag`. The CON-6
   check, `IsDriversOnly` and the CON-10 words read that one stored value with no second trim.
3. Both PUT paths answer with the set as stored (the before set when nothing changed), never the request echoed.

**F5/6:** follow the finding's `proposed_fix` steps 1–4: a migration adding `audit_entries.resource_type_code text
null`; Services chooses each kind's row id (the existing row's id, else `Guid.CreateVersion7(now)`) and passes ids
and the one `now` to the repository; `ConstraintRepository` drops its `TimeProvider`; one audit target per changed
kind with `entity_id` the row id, `resource_id` / `resource_type_code` by scope. One entry per changed kind and one
`SaveChangesAsync`, as now.

You cannot edit tests. `tests/Aries.Bookings.Services.Tests/Fakes/FakeConstraintRepository.cs` implements
`IConstraintRepository`; if you change the port, list in `notes` the exact new member signatures, so the orchestrator
can have the api-tester update the fake. Run the Api.Tests classes from `23b0a05` and the Domain suite; say which
Services tests you could not run because the fake no longer compiles. `dotnet build -warnaserror` of the src
projects and `dotnet format --verify-no-changes` clean. Nothing staged or committed.

## Lessons from earlier features

- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.
- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.

## Reply: one JSON object as your agent file says
