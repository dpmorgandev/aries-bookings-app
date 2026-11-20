# 17 · investigator · F5 · fail-1 · round 2

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 43ea384)

## Rules

The rule rows are in `docs/trace/F5/packet-1.md` § Rule rows (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in `docs/trace/F5/packet-1.md` § Acceptance.

## Task

Finding F5/4, from review round 1's reviewer verdict (`docs/trace/F5/verdicts/1-reviewer.json`, P1 R2, with P2 R3
named beside it). Evidence: `docs/trace/F5/findings/4-evidence.md`. Prompts for this node: `docs/trace/F5/prompts/`.
Earlier findings: `docs/trace/F5/findings/{1,2,3}.json` and the other nodes' `docs/trace/*/findings/*.json` with
their `root_cause_key`s.

Find the root cause of R2 and return one finding. The reviewer suspects the contract: the type-rules route gives
words, not a verdict on the asked slot. If the cause is a spec gap, give `spec_fix` with the file, the quoted words and
the proposed new words. Say whether R3 shares the cause. F5/2 (S1) and F5/3 (R1) are investigated separately; do not
take them on here.

## Lessons from earlier features

The lessons of `docs/trace/F5/prompts/06-web-builder.md` § Lessons, unchanged.

## Reply: one JSON object as your agent file says
