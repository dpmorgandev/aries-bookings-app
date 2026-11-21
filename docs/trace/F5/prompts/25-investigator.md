# 25 · investigator · F5 · fail-1 · round 3

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 03c38a2)

## Rules

The rule rows are in `docs/trace/F5/packet-2.md` § Rule rows (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in `docs/trace/F5/packet-2.md` § Acceptance.

## Task

Finding F5/6, from review round 2's reviewer verdict (`docs/trace/F5/verdicts/2-reviewer.json`, P1 R2, with the
related P2 R10). Evidence: `docs/trace/F5/findings/6-evidence.md`. Prompts for this node: `docs/trace/F5/prompts/`.
Earlier findings: `docs/trace/F5/findings/{1,2,3,4,5}.json` and the other nodes' `docs/trace/*/findings/*.json` with
their `root_cause_key`s.

Find the root cause of R2 and return one finding. Say whether `docs/contracts/` already decides what `entity_id`
names for a type-default constraint entry, quoting the lines; if it does not, the kind is `spec` with a `spec_fix`
for David. F5/5 (R1) is already investigated (`findings/5.json`); do not take it on here.

## Lessons from earlier features

- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.

## Reply: one JSON object as your agent file says
