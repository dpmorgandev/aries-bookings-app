# 03 · designer · F7 · kit-shells · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD 88a1dfb)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).

## Task

Kit shell for F7, so the web-tester can write the kit's tests first (design-system C8 "How each is built"). David
said yes to this on 2026-11-21 ("Yes", to the web-tester's request).

Read `docs/contracts/design-system.md` C1, C3, C7, C8 and the busy-state rule, `docs/contracts/web-architecture.md`
C4, `docs/contracts/assistant.md` C5–C7 (the proposal and its kinds), and the kit's CSS
`src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css` for `.k-proposal-card`'s root class, parts and states.

Create, under `src/Aries.Bookings.Web/src/app/kit/`, F7's slice of C8 and nothing else: `proposal-card`.
`chat-message` and `citation-list` stay classes (a twelfth component needs David's yes). It is a standalone component
with selector `ab-proposal-card`, `host: { class: 'k-proposal-card' }`, no `styles` or `styleUrl`, and the `input()`
and `output()` signals C8 and the proposal shape need, typed from the assistant wire types the red web step put in
`src/Aries.Bookings.Web/src/app/core/api/assistant.service.ts` (or the kit's `api-shapes.ts` where the kit already
keeps API shapes). The template is empty and any method body throws `Error('proposal-card is a red shell; F7 kit
builds it')`. Export it from `kit/index.ts`.

`npx -y -p node@24 npm run build` and `npx -y -p node@24 npm run lint` in `src/Aries.Bookings.Web` must exit 0.
Name every input and output in your reply, so the tester's specs and your later build agree. No spec files (the
tester's), no screens, no CSS changes. Nothing staged or committed.

## Lessons from earlier features

- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.

## Reply: one JSON object as your agent file says
