# 15 · investigator · F7 · fail-1 · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD 841fb6e)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).

## Task

Finding F7/2, from blind review round 1: reviewer item **R2** (P1) in `docs/trace/F7/verdicts/1-reviewer.json`.
Evidence: `docs/trace/F7/findings/1-evidence.md`. Prompts for this node: `docs/trace/F7/prompts/`.

R2 says no OpenAPI route-table test covers the five assistant routes (status, conversations, messages,
confirmation, rejection) and their statuses, which api-contract C10.2 requires and C8.9 lists; every earlier node
added its rows, and lesson F3/12 asks for the test in the same round as the `[ProducesResponseType]` lists. Judge
whether this is real (find the existing route-table test and what it asserts, the assistant routes' statuses in
`docs/contracts/api-contract.md` and `docs/contracts/assistant.md`, and the controller's attributes), say whose gap it
is (the api-tester's brief, the tester, or the contract), and propose the fix in words with Given/When/Then criteria.
This is one cause; F7/1 (R1) is investigated separately.

No earlier findings in this node. Earlier keys worth checking for reuse: grep `root_cause_key` in
`docs/trace/*/findings/*.json` (F3/12 named this gap before).

## Lessons from earlier features

- F3/12: When a fix adds or removes a status on a route, brief the tester to update the C10.2 OpenAPI route-table test and the builder to update that action's [ProducesResponseType] list (C7) in the same round.

## Reply: one JSON object as your agent file says
