# 16 · investigator · F5 · fail-1 · round 2

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD ad3fbba)

## Rules

The rule rows are in `docs/trace/F5/packet-1.md` § Rule rows (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in `docs/trace/F5/packet-1.md` § Acceptance.

## Task

Finding F5/3, from review round 1's reviewer verdict (`docs/trace/F5/verdicts/1-reviewer.json`, P1 R1, with P2 R7 and
R8 and security S5 named beside it). Evidence: `docs/trace/F5/findings/3-evidence.md`. Prompts for this node:
`docs/trace/F5/prompts/`. Earlier findings: `docs/trace/F5/findings/{1,2}.json` and the other nodes'
`docs/trace/*/findings/*.json` with their `root_cause_key`s.

Find the root cause of R1 and return one finding. Say whether R7, R8 and S5 share it (one fix, criteria for each) or
are a separate cause. F5/2 (S1) and F5/4 (R2) are investigated separately; do not take them on here.

## Lessons from earlier features

The lessons of `docs/trace/F5/prompts/05-api-builder.md` § Lessons, unchanged.

## Reply: one JSON object as your agent file says
