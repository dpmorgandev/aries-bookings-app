# 23 · security · F5 · review · round 2

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD f1f4961)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`, and the fixed findings' criteria in
`docs/trace/F5/findings/{2,3,4}.json`.

## Task

Security review round 2 of F5 from the packet `docs/trace/F5/packet-2.md` (rule rows, commits, gates.log, the diff)
against `docs/contracts/`. head_sha is f1f4961aa9d8220ad68f2074a71ea73fdb610aff (the packet commit; the prompt commit
after it touches `docs/trace/` only). Round 1's verdicts are `docs/trace/F5/verdicts/1-*.json`. The diff leaves out
the copied run logs in `docs/trace/F5/findings/1-evidence/`; check those in place too.

Judge the whole node again. In scope as in round 1 (authorisation on every new route, mass assignment, input bounds,
the CON-8 lock and raw SQL, lean responses, idempotency with the rollback, audit, XSS, the committed trail), and the
changes since: the bounded CON-4 walk (S1) and availability's end-plus-buffer overflow guard; the type-rules route's
new optional `start`/`end` query (validation, cost, what an anonymous demo session can learn from `outside`, `opens`
and `closes`); constraint change detection and the audit values it now writes; Find's new rules-read error alert
(XSS, what the trace ID shows); and S6's redaction of the two copied e2e.json files. Do not write any machine or user
name you find into the verdict: describe it and give file and line. Write your verdict to
`docs/trace/F5/verdicts/2-security.json` with `head_sha` as above.

## Reply: one JSON object as your agent file says
