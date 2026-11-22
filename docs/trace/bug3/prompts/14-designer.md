# 14 · designer · bug3 · green (kit change) · round 1 (after bug3/3)

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 52a7063)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- The three failing journey tests in `tests/Aries.Bookings.Web.UiCheck/journeys/assistant-composer.spec.ts` (commit 52a7063) pass.
- Nothing else about the panel or the shell changes.

## Task

Finding `docs/trace/bug3/findings/3.json`. At 48rem and wider, the assistant panel is `position: sticky; top: 0;
height: 100vh` in grid row 2, under a 49 px header bar (`src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css`,
lines 315–322). So its foot (Send message) sits 49 px below the window at scrollY 0.

**David's ruling, 2026-11-22:** "Panel = window minus bar (Recommended)". At 48rem and wider, the panel's height is
the viewport height minus the header bar, and the bar stays edge to edge.
- Use the bar's own measure: a token, or a custom property set beside the bar's min-height and border. Don't write a
  bare 49px.
- Change only the 48rem-and-up panel rule.
- Leave the below-48rem sheet (lines 353–359) and the panel's inner layout (lines 1507–1609) as they are.
- Take care that the panel never leaves a gap or runs past the bottom, both at scrollY 0 and once the bar has
  scrolled away.

Change only kit files under `src/Aries.Bookings.Web/src/app/kit/`. Then run `npm run build` in
`src/Aries.Bookings.Web` (with `npx -y -p node@24`). Don't run the e2e or the design audits, because the orchestrator
runs them. Nothing staged or committed.

## Reply: one JSON object as your agent file says
