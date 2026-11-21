# 07 · api-tester · F7 · red-api · round 3

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD f5e7e8d)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-7 | COULD | Change and cancel by text (N9) | "Move my 2pm to Thursday", "cancel tomorrow's car": the agent calls BOOK-4 and BOOK-5's services, confirms first (AGENT-3), and reports violations by rule ID (AGENT-2). *Benefit:* the assistant covers the whole lifecycle, not only new bookings. |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).

## Task

B1, mechanical: `dotnet format Aries.Bookings.sln --verify-no-changes` exits 2 on your file, raw output:

```text
tests\Aries.Bookings.Api.Tests\Assistant\AssistantChangeAndCancelTests.cs(55,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'. [tests\Aries.Bookings.Api.Tests\Aries.Bookings.Api.Tests.csproj]
```

Fix the whitespace only (a line break before `with`), with no change to what the test asserts. Then
`dotnet format Aries.Bookings.sln --verify-no-changes` must exit 0, and
`dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class "*AssistantChangeAndCancelTests"` must pass
(green is in, f5e7e8d; Docker is up). Nothing staged or committed.

## Lessons from earlier features

(none for this fix)

## Reply: one JSON object as your agent file says
