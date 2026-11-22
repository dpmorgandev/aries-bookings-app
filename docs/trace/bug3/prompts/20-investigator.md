# 20 · investigator · bug3 · fail-1 · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD d18a45b)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |

## Acceptance

- One finding JSON naming the root cause of review finding R2, with its kind and new Given/When/Then criteria.

## Task

Review round 1 failed. Evidence: `docs/trace/bug3/findings/7-evidence.md`, with the verdicts in `docs/trace/bug3/verdicts/`, the packet `docs/trace/bug3/packet-1.md`, the prompts in `docs/trace/bug3/prompts/` and earlier findings in `docs/trace/bug3/findings/1.json` to `3.json`. You are finding 7.

The acceptance line is in docs/plans/build.dag.yaml (bug3). Say whether the signed screens and contracts define "the last day" well enough to test (24 h from the release instant, or the London calendar day), or whether it is a spec gap for David.

## Reply: one JSON object as your agent file says
