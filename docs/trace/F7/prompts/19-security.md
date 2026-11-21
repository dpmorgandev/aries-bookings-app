# 19 · security · F7 · review · round 2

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

Security review round 2 of F7 from the packet `docs/trace/F7/packet-2.md` against `docs/contracts/`. The code
reviewed is the packet commit a3aaa54482b361c335822ec8ed9d01bf6a173f9f. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook requires
HEAD). Your round-1 verdict is `docs/trace/F7/verdicts/1-security.json` (PASS; its P2s S1-S5 are in
`docs/plans/build.plan.md` Backlog).

In scope: everything new since round 1 (`git diff f2bc9f3..a3aaa54482b361c335822ec8ed9d01bf6a173f9f`): the check-constraint line-ending fix in
`src/Aries.Bookings.Persistence/Configurations/ConstraintRecordConfiguration.cs` and the two migration files
(5f9e915), the new tests (002071c), and the committed trail added since round 1 (verdicts 1, findings 1 and 2 and
1-evidence.md, prompts 14-17, gates.log, the context file, the Backlog lines, packet 2): no machine name, OS user
name, local path, secret or token. Do not write any machine or user name you find into the verdict: describe it and
give file and line. Write your verdict to `docs/trace/F7/verdicts/2-security.json`.

## Reply: one JSON object as your agent file says
