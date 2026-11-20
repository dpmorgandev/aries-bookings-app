# 11 · api-builder · F5 · refactor · round 1

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD dbb5576)

## Rules

The rule rows are those of `docs/trace/F5/prompts/05-api-builder.md` § Rules, unchanged.

## Acceptance

Unchanged from 05.

## Task

Refactor on the API side, from the candidates your green reply (prompt 05) listed. No behaviour change.

Do: `BookingService` is about 450 lines. Move its shared tail (`CommitAsync`, `ForUserAsync`, `DecideAsync`) into a
collaborator beside `BookingConflicts`, so the service reads as one level of abstraction.

Do not: the batch reads for `ConstraintService.PreviewForTypeAsync` and `BrokenByAsync` (new port members would break
the frozen fakes); splitting `BookingRepository.ToViewsAsync`'s view type (no profiling asks for it); the C2.8 wording
helpers (nothing has grown); dropping the old 6-argument `BookingService` constructor (tests still call it).

The same tests must still pass: `dotnet build Aries.Bookings.sln -warnaserror`, `dotnet format --verify-no-changes`,
Domain 222, Services 218, Api 473, Architecture 37. No test edits. Nothing staged or committed.

## Lessons from earlier features

The lessons of `docs/trace/F5/prompts/05-api-builder.md` § Lessons, unchanged.

## Reply: one JSON object as your agent file says
