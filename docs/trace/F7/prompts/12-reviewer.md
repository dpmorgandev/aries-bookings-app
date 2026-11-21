# 12 · reviewer · F7 · review · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD 472892b)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-2 | MUST | The agent has no extra powers | Its tools call the same application services, as the signed-in user, under the same rules. A violation comes back as the same rule IDs, explained in words. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |
| AGENT-5 | SHOULD | Admin questions | "Which rooms were least used last month?" answered from UTIL-1..3 data. |
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |
| AGENT-7 | COULD | Change and cancel by text (N9) | "Move my 2pm to Thursday", "cancel tomorrow's car": the agent calls BOOK-4 and BOOK-5's services, confirms first (AGENT-3), and reports violations by rule ID (AGENT-2). *Benefit:* the assistant covers the whole lifecycle, not only new bookings. |
| AUDIT-3 | MUST | Admins ask the chat about it | Through the assistant panel an admin asks "who cancelled bookings on Room 3 last week, and why?" or "what did Sam change yesterday?". The agent answers from AUDIT-2's queries **read-only**, as the signed-in admin (AGENT-2), cites the entries it used, and opens the filtered activity page so the answer can be checked (AGENT-4). Members asking get only their own activity. *Benefit:* oversight without learning a filter screen; the answer is always backed by the real entries. |
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |

Touched: AUDIT-1, API-5, UX-2.

## Acceptance

- With no key set, the panel says so and every other test passes (DAG).
- The daily cap and the per-user limit refuse further calls with a plain message (DAG).
- The rule rows above, each with a success and a failure test where the contract names a failure.
## Task

Review round 1 of F7 from the packet `docs/trace/F7/packet-1.md` against `docs/contracts/` and your checklist
(rules met with a success and a failure test each, TDD order from the Step trailers, test strength, no assertion
weakened, stubs gone after green, status codes as api-contract, code quality, slop). The code reviewed is the packet
commit 472892be909b1c28f7c72711dc27ce3e1ca2fdb2. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook requires HEAD).

Look hard at: the assistant's limit order (turn limit before the per-user rate limit, then daily caps) and the turn
count taken under the conversation lock; USER-2 moved into the admin read use cases; the booking previews sharing the
create/change/cancel checks; proposal summaries in dd/mm/yyyy (assistant C5.2, David's ruling); the changes to
earlier nodes' code (IdempotencyFilter's stored body escaping, the seed's assistant message row, the audit FK); the
web panel's confirm/dismiss in-flight handling (F4/9) and the regions shown per signed state (F6/10); the kit
`ab-proposal-card`. The node's deferred P2s are in `docs/plans/build.plan.md` Backlog (the F7 line): judge them, do
not repeat them as findings unless one is P0 or P1. Write your verdict to `docs/trace/F7/verdicts/1-reviewer.json`.

## Lessons from earlier features


- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.
- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F3/12: When a fix adds or removes a status on a route, brief the tester to update the C10.2 OpenAPI route-table test and the builder to update that action's [ProducesResponseType] list (C7) in the same round.

## Reply: one JSON object as your agent file says
