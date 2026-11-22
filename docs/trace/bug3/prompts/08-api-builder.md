# 08 · api-builder · bug3 · refactor · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 81d8d87)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |

## Acceptance

- Behaviour unchanged: every test that passed at 81d8d87 still passes, with no test changed.

## Task

Refactor the candidates from your green JSON (commit 7fe1b82):

1. Extract one shared `PageLimits` (DefaultPageSize, MaxPageSize, MaxPage) for the four list controllers.
2. Pass the item's index to `ToolOutputs.Listing`'s `nextRef`, and drop find_resources' counter closure.
3. Use `OfficeTime.StartOfNextDay` where `OfficeTime.StartOfDay(date.AddDays(1))` is written, in UtilisationCalculator
   and BookingAlternatives. Only where the result is the same for every date that worked before.

Run the build with `-warnaserror`, `dotnet format --verify-no-changes`, and the domain, services and architecture suites,
plus the Api.Tests classes for the files you touch. Nothing staged or committed.

## Lessons from earlier features

- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.

## Reply: one JSON object as your agent file says
