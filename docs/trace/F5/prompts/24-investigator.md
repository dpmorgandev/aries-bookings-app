# 24 · investigator · F5 · fail-1 · round 3

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 6f9102e)

## Rules

The rule rows are in `docs/trace/F5/packet-2.md` § Rule rows (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in `docs/trace/F5/packet-2.md` § Acceptance.

## Task

Finding F5/5, from review round 2's reviewer verdict (`docs/trace/F5/verdicts/2-reviewer.json`, P1 R1). Evidence:
`docs/trace/F5/findings/5-evidence.md`. Prompts for this node: `docs/trace/F5/prompts/`. Earlier findings:
`docs/trace/F5/findings/{1,2,3,4}.json` and the other nodes' `docs/trace/*/findings/*.json` with their
`root_cause_key`s.

Find the root cause of R1 and return one finding. Say plainly whether it is the same cause as F5/3
(`constraint-put-change-detected-by-con-10-words-not-typed-values`). If it is, reuse that key and give
`different_approach`: the fix that F5/3 tried, why it failed here, and a different approach (B3). F5/6 (R2) is
investigated separately; do not take it on here.

## Lessons from earlier features

- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.

## Reply: one JSON object as your agent file says
