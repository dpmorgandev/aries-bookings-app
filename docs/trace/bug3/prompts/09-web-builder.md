# 09 · web-builder · bug3 · refactor · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 14c34c4)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- Behaviour and markup unchanged: every web test that passed at 81d8d87 still passes, with no test changed, and every signed state keeps its parity.

## Task

Refactor the candidates from your green JSON (commit 81d8d87):

1. The failed-read inline alert repeated in activity.html, book.html and assistant-panel.html: use the kit's inline
   alert component if the kit has one. If it doesn't, leave the markup as it is (no new kit component in this step).
2. ProposalEntry/proposals() in AssistantChat: a Set of ids, if that is all it is used for.
3. isOwn() in my-bookings: share it only if a second caller exists today; otherwise leave it.

Run `npm run build`, `npm run lint` and `npm test` in `src/Aries.Bookings.Web` on node 24 (`npx -y -p node@24 npm …`).
Nothing staged or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.

## Reply: one JSON object as your agent file says
