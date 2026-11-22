# 12 · investigator · bug3 · fail-1 · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 88e769c)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- One finding JSON naming the root cause of the assistant-composer journey's failure, with its kind and the fix in words.

## Task

g4 has one failure: `tests/Aries.Bookings.Web.UiCheck/journeys/assistant-composer.spec.ts:94`. At 1440 × 540, the
Send message button's bottom edge is at 573, so it is outside the viewport before any message is sent.
Evidence: `docs/trace/bug3/findings/3-evidence.md`, `findings/3-evidence/e2e.log` and `findings/3-evidence/error-context.md`.
The trace is at the artifacts path the evidence names.

Find why the composer sits below the fold at that height. Is it the panel's layout (the chat log, or a region outside
it, pushing the composer down), a change from green web 81d8d87, or a test that asks for more than the signed
assistant screen allows (`docs/design/screens/assistant/screen.json`, `docs/contracts/screens.md`)? Name the side and
the files the fix touches.

## Reply: one JSON object as your agent file says
