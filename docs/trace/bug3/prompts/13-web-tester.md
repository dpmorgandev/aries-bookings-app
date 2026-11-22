# 13 · web-tester · bug3 · red · round 2 (after bug3/3)

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 5a7cbb9)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- Each testable criterion of finding bug3/3 is a failing e2e test on HEAD, titled with its rule ID.

## Task

Finding `docs/trace/bug3/findings/3.json`: on wide screens the assistant panel is 100vh tall, but it starts below the
49 px header bar, so its foot hangs below the window. **David's ruling, 2026-11-22:** "Panel = window minus bar
(Recommended)". The panel is the viewport height minus the bar, and the bar stays edge to edge.

Extend `tests/Aries.Bookings.Web.UiCheck/journeys/assistant-composer.spec.ts` with the finding's criteria:
- bug3-3.1: at 1440 × 540, with the panel open and no message sent, the 'Assistant' complementary landmark's
  bottom is 540 or less, and the Message box and Send message are wholly inside the viewport, with scrollY 0.
- bug3-3.2: at 1440 × 900, measured at scrollY 0 and again after scrolling the page to its end, the panel's top is
  0 or more and its bottom is 900 or less, and Send message is inside the viewport.
- bug3-3.3: already covered by the existing five-turn test. Keep it, and add the landmark's bottom edge to it.

Keep the existing tests. Titles start with the rule ID. `npx tsc --noEmit` in the UiCheck folder must pass. Do not
run the e2e; the orchestrator runs it. Nothing staged or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.

## Reply: one JSON object as your agent file says
