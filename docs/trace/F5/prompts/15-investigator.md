# 15 · investigator · F5 · fail-1 · round 2

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 41a3f16)

## Rules

The rule rows are in `docs/trace/F5/packet-1.md` § Rule rows (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in `docs/trace/F5/packet-1.md` § Acceptance.

## Task

Finding F5/2, from review round 1's security verdict (`docs/trace/F5/verdicts/1-security.json`, P1 S1, with P2 S2 and
S3 named beside it). Evidence: `docs/trace/F5/findings/2-evidence.md`. Prompts for this node:
`docs/trace/F5/prompts/`. Earlier findings: `docs/trace/F5/findings/1.json` (environment, not related) and the other
nodes' `docs/trace/*/findings/*.json` with their `root_cause_key`s.

Find the root cause of S1 and return one finding. Say whether S2 and S3 share it (one fix, criteria for each) or are a
separate cause; the orchestrator dispatches you again for a second distinct cause. Findings F5/3 (R1) and F5/4 (R2)
are investigated separately; do not take them on here.

## Lessons from earlier features

The lessons of `docs/trace/F5/prompts/05-api-builder.md` § Lessons, unchanged.

## Reply: one JSON object as your agent file says
