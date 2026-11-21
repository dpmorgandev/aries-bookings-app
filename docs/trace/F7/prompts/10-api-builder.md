# 10 · api-builder · F7 · refactor · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD a2229d3)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-2 | MUST | The agent has no extra powers | Its tools call the same application services, as the signed-in user, under the same rules. A violation comes back as the same rule IDs, explained in words. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).
- The same tests pass after the refactor as before it: every F7 Rule-traited test in Services.Tests and Api.Tests,
  and Architecture.Tests in full.

## Task

Refactor on the API side, from the candidates your green reply named (f5e7e8d), with no behaviour change:

1. Split `src/Aries.Bookings.Api/Contracts/AssistantContracts.cs` into one file per contract type.
2. Make the per-conversation turn count safe under two simultaneous messages (`Conversation.UserTurns++` is not
   atomic, so the 20-turn limit can be passed by one): an `Interlocked` increment or a per-conversation lock, so the
   check and the increment are one step.
3. Move `AssistantToolbox`'s result shaping (AvailabilityItem, BookingItem, the anonymous resource and user items)
   into a `ToolItems` class beside `ToolOutputs`.
4. `AssistantLimits`: drop the `used.Value` read of a Result that cannot fail; let `CountSinceAsync` return the usage
   directly.

Item 2 changes behaviour only under a race no test drives; keep the tests as they are and say in your notes how the
change keeps the limit at 20. Then `dotnet build Aries.Bookings.sln -warnaserror` and
`dotnet format Aries.Bookings.sln --verify-no-changes` exit 0, and the acceptance tests pass (run them with
`dotnet run --project tests/<project> -- --filter-trait "Rule=<ID>"` or `--filter-class`; Docker is up). No test
change. Nothing staged or committed.

## Lessons from earlier features

- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.
- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.

## Reply: one JSON object as your agent file says
