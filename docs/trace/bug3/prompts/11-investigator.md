# 11 · investigator · bug3 · fail-1 · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 88e769c)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |

## Acceptance

- One finding JSON naming the root cause of gate g4's 3 failures and 56 tests not run, with its kind.

## Task

Gate g4 failed: 3 e2e tests failed and 56 did not run, and each failure says ENOSPC (no space left on device).
Evidence: `docs/trace/bug3/findings/2-evidence.md`, which includes the host's disk readings and what was cleared,
and the raw log `docs/trace/bug3/findings/2-evidence/e2e.log`. The trail is in `docs/trace/bug3/gates.log`, and
the earlier finding is `docs/trace/bug3/findings/1.json` (environment, host CPU starvation).

Decide the kind (`code`, `test` or `environment`) and say whether finding 1 shares the cause. Say also whether anything
in this repo's e2e run writes enough to fill a disk (traces, videos, e2e-runs folders kept per run), so that the next
run does not repeat it.

## Reply: one JSON object as your agent file says
