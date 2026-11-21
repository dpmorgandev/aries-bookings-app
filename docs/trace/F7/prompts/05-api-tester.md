# 05 · api-tester · F7 · red-api · round 2

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD da9add7)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-7 | COULD | Change and cancel by text (N9) | "Move my 2pm to Thursday", "cancel tomorrow's car": the agent calls BOOK-4 and BOOK-5's services, confirms first (AGENT-3), and reports violations by rule ID (AGENT-2). *Benefit:* the assistant covers the whole lifecycle, not only new bookings. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).

## Task

A contract correction David said yes to on 2026-11-21 (commit e0e221f): `docs/contracts/assistant.md` C5.2 now
writes a proposal's summary with the date as dd/mm/yyyy (`"Room 3 · 20/11/2026 14:00–15:00 · 6 people · catering:
sandwiches ×6"`), not the day-name form your red tests pin. Re-read C5.2 and change only the assertions that pin the
old form, to the same text in the new form (the day and time unchanged, London time):

- `tests/Aries.Bookings.Api.Tests/Assistant/AssistantBookingScenarioTests.cs:66` (`"Hazel · Wed 25 Nov 14:00–15:00 · 6 people"`)
- `tests/Aries.Bookings.Api.Tests/Assistant/AssistantBookingScenarioTests.cs:131` (`"Juniper · Wed 25 Nov 14:00–15:00 · 6 people · catering: Club sandwiches ×6"`)
- `tests/Aries.Bookings.Api.Tests/Assistant/AssistantChangeAndCancelTests.cs:53` (`"Thu 26 Nov 14:00–15:00"`)

Search the rest of your F7 red work (`tests/Aries.Bookings.Api.Tests/Assistant/`, `tests/Aries.Bookings.Services.Tests`
BookingPreviewTests, the Postman folder "F7 assistant", the recorded JSON) for any other pinned summary and change it
the same way; name each in your notes. Doc comments that name a day ("Tomorrow is Wed 25 Nov 2026") are not summaries:
leave them. Nothing else changes: no assertion weakened, no test removed, no stub touched.

`dotnet build Aries.Bookings.sln -warnaserror` exits 0 and each changed test still fails on the stubs
(`dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class <class>`; Docker is up). Nothing staged or
committed.

## Lessons from earlier features

(none for this correction)

## Reply: one JSON object as your agent file says
