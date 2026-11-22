# 22 · investigator · bug3 · fail-1 · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD the red commit for findings 4 and 6)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |

## Acceptance

- One finding JSON naming the second root cause behind finding bug3/6's red tests, with its kind and new Given/When/Then criteria (or a pointer to the existing bug3-6.x criteria if they already pin it).

## Task

Evidence: `docs/trace/bug3/findings/8-evidence.md`, and the red tests in `tests/Aries.Bookings.Api.Tests/Assistant/AssistantConfirmationWriteFailureTests.cs`. Finding bug3/6 (`docs/trace/bug3/findings/6.json`) names the kept proposal claim. You are finding 8: confirm or refute the tester's claim that the idempotency key stays in progress after a write that throws, because the request's unit-of-work transaction is dead when IdempotencyFilter releases the key (api-contract C11.7, architecture's unit of work). Say whether this reaches every write route that throws mid-transaction, not only the assistant's confirmation, and where the fix belongs. Earlier findings are in `docs/trace/bug3/findings/1.json` to `7.json`.

## Reply: one JSON object as your agent file says
