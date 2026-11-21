# 30 · security · F5 · review · round 3

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 955a83c)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`, and the fixed findings' criteria in
`docs/trace/F5/findings/{2,3,4,5,6}.json`.

## Task

Security review round 3 of F5 from the packet `docs/trace/F5/packet-3.md` against `docs/contracts/` (data-model C6
and C8 changed today by David). head_sha is 955a83ca49a1743084aa36350ed55ac183cf19ed (the packet commit; the prompt
commit after it touches `docs/trace/` only, so write the HEAD the hook requires). Earlier verdicts:
`docs/trace/F5/verdicts/{1,2}-*.json`.

Judge the whole node again. In scope as before, and the changes since round 2: CON-6 values made canonical on write
and both constraint PUTs answering the stored set; the new `audit_entries.resource_type_code` column and migration
(the append-only trigger still holds); constraint row ids and now chosen in Services and passed to the repository
(can a request choose or reuse a row id?); constraint rows deleted on a removed kind; and round-2 S4's redaction of
the copied e2e.json files. Do not write any machine or user name you find into the verdict: describe it and give file
and line. Write your verdict to `docs/trace/F5/verdicts/3-security.json`.

## Reply: one JSON object as your agent file says
