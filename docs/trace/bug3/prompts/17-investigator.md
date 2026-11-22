# 17 · investigator · bug3 · fail-1 · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD d18a45b)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |

## Acceptance

- One finding JSON naming the root cause of review finding S1, with its kind and new Given/When/Then criteria.

## Task

Review round 1 failed. Evidence: `docs/trace/bug3/findings/4-evidence.md`, with the verdicts in `docs/trace/bug3/verdicts/`, the packet `docs/trace/bug3/packet-1.md`, the prompts in `docs/trace/bug3/prompts/` and earlier findings in `docs/trace/bug3/findings/1.json` to `3.json`. You are finding 4.

Also check every other assistant tool that takes a date (list_my_bookings, get_utilisation, search_activity, search_availability) for the same unguarded edge, and say where the guard belongs.

## Reply: one JSON object as your agent file says
