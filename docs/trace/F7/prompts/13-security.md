# 13 · security · F7 · review · round 1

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

Security review round 1 of F7 from the packet `docs/trace/F7/packet-1.md` against `docs/contracts/` and your
checklist: OWASP API Security Top 10 (2023), web security, and for this assistant node OWASP LLM Top 10 (2025)
LLM01, LLM02, LLM05, LLM06, LLM07. The code reviewed is the packet commit 472892be909b1c28f7c72711dc27ce3e1ca2fdb2. Write `head_sha` as
`git rev-parse HEAD` at your start (the stop hook requires HEAD).

In scope: the OpenAI key (server-side only, read only in Api/Assistant, never in a file, test, log or the bundle);
prompt injection through tool outputs, stored data and user text (the instructions' "data, not instructions"); the
tools calling the same services as the signed-in user, never a port, with no extra powers (AGENT-2) and every write
only on the user's confirmation (AGENT-3); proposal and conversation ownership (another user's id is 404); the
confirmation's idempotency; the turn limit, the per-user rate limit and the daily caps (unbounded consumption); the
model's text and summaries rendered as plain text in the panel (no HTML); citations and UI actions limited to the
app's own routes; and the committed trail (prompts, gates.log, packet, the recorded JSON): no machine name, OS user
name, local path, secret or token. Do not write any machine or user name you find into the verdict: describe it and
give file and line. Write your verdict to `docs/trace/F7/verdicts/1-security.json`.

## Reply: one JSON object as your agent file says
