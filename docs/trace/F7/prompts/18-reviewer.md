# 18 · reviewer · F7 · review · round 2

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD a3aaa54)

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

Review round 2 of F7 from the packet `docs/trace/F7/packet-2.md` against `docs/contracts/`. The code reviewed is the
packet commit a3aaa54482b361c335822ec8ed9d01bf6a173f9f. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook requires HEAD). Your
round-1 verdict is `docs/trace/F7/verdicts/1-reviewer.json` (FAIL on P1 R1 and R2; its P2s R3-R10 are in
`docs/plans/build.plan.md` Backlog).

Since round 1, R1 became finding F7/1 (`docs/trace/F7/findings/1.json`, code) and R2 finding F7/2
(`docs/trace/F7/findings/2.json`, brief). Judge, not answer: (1) whether F7/1 is closed: its red (002071c,
`tests/Aries.Bookings.Api.Tests/Platform/ModelSqlLineEndingTests.cs`, F7-1.1 and F7-1.2 failing, F7-1.3 passing on
CRLF) and fix (5f9e915: `ConstraintRecordConfiguration.cs`, the snapshot and the AssistantMessages Designer), and
whether the model and snapshot now agree on an LF checkout as well; (2) whether F7/2 is closed: the route-table
guards `tests/Aries.Bookings.Api.Tests/Assistant/OpenApiAssistantTests.cs` against api-contract C10.2 and assistant
C6; (3) anything else new in `git diff f2bc9f3..a3aaa54482b361c335822ec8ed9d01bf6a173f9f`. g1-g6 passed at 5f9e915 (gates.log). Write your verdict to
`docs/trace/F7/verdicts/2-reviewer.json`.

## Lessons from earlier features

- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.

## Reply: one JSON object as your agent file says
