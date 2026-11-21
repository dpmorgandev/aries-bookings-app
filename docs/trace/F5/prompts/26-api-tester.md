# 26 · api-tester · F5 · red · round 6 (FAIL-1: findings 5 and 6)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD e6d4e7b)

## Rules

The rule rows are those of `docs/trace/F5/prompts/01-api-tester.md` § Rules, unchanged. This round touches CON-6
and AUDIT-1.

## Acceptance

- `docs/trace/F5/findings/5.json` → `acceptance[]`: F5-5.1 to F5-5.4 (all tightens).
- `docs/trace/F5/findings/6.json` → `acceptance[]`: F5-6.1 to F5-6.4, per data-model C6 and C8 as changed today
  (David's SPEC FIX and RULE CHANGE AUDIT-1): a Constraint entry's `entity_id` is the `constraints.id` of the
  (scope, kind) row, the new `audit_entries.resource_type_code` names a type default's type, and Services makes the
  row ids and the one now.

## Task

Write each criterion as a failing test, traited `Rule` with its rule id and titled with the criterion id, in the
project its `given` names (Api.Tests on real Postgres, or the Services harness). Each must fail at HEAD for the reason
its `then` names, on an assertion, on a build that compiles. F5-6.x reads `resource_type_code`, which does not exist
yet: read it through raw SQL in the test support (as `ActivityRows` reads audit rows), so the build compiles and the
test fails on the missing column; do not add the column, an entity property or a migration (the builder does).
Update `ActivityRows` so F5's constraint entries can be found by entity id now that one is pinned. Add a Postman
request for F5-5.1 in the F5 folder. Existing tests that pin the old entity id on the resource path (the resource's
id) are to be changed to the new contract, named in your notes. Run each test you write with
`dotnet run --project <proj> -- --filter-class <class>`; `dotnet build Aries.Bookings.sln -warnaserror` exits 0;
`dotnet format --verify-no-changes` clean. Nothing staged or committed.

## Lessons from earlier features

- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.
- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F5/2: Bound every per-request loop by a constant or a contract cap, never by a client-sent value such as end − start, and test each rule check with a year-9999 end.

## Reply: one JSON object as your agent file says
