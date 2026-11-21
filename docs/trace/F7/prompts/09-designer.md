# 09 · designer · F7 · green-web · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD a3783fa)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-7 | COULD | Change and cancel by text (N9) | "Move my 2pm to Thursday", "cancel tomorrow's car": the agent calls BOOK-4 and BOOK-5's services, confirms first (AGENT-3), and reports violations by rule ID (AGENT-2). *Benefit:* the assistant covers the whole lifecycle, not only new bookings. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).

## Task

Build the kit's `ab-proposal-card` so its spec passes, under `src/Aries.Bookings.Web/src/app/kit/proposal-card/`.
The shell is yours (1a15073); the web-tester's spec beside it (da9add7, 21 failing) says what each state must render.
Keep the inputs and outputs you named (`proposal`, `resource`, `busy`, `disabled`, `refusal`, `href`; `confirm`,
`dismiss`, `opened`), unless the spec needs otherwise (then say so). Follow `docs/contracts/design-system.md` C3, C8
and the busy-state rule: the sink snippet's parts, order, classes and ARIA for each state, as the signed assistant
pages draw them (`docs/design/screens/assistant/*.html`), and `.k-proposal-card` in `kit/css/data-assistant.css`;
no `styles` or `styleUrl`. Format times only through `src/app/core/time/london-time.ts` (you may not edit it; a
helper you still need is a note in your reply).

The assistant panel (a3783fa) already imports `ProposalCard` from the kit index and uses it; 11 of
`features/assistant/assistant-panel/assistant-panel.spec.ts`'s tests fail only because the card is empty. They must
pass too: read how the panel binds the card, and do not change the panel.

A CancelBooking proposal has no signed words. The panel's builder suggests "Cancel booking" / "Confirm cancellation";
use those unless the catalogue says otherwise, and name it in your notes. Add the card's states to `/kit` if the sink
does not show them yet.

`npx -y -p node@24 npm test -- --include src/app/kit/proposal-card/proposal-card.spec.ts --include
src/app/features/assistant/assistant-panel/assistant-panel.spec.ts` all pass, and `npm run build`, `npm run lint`
(in `src/Aries.Bookings.Web`) and `node .claude/scripts/design/audit-kit.mjs` (from the repo root) exit 0. No spec,
screen, `core/` or CSS change unless the sink needs a part it lacks (then say so: a CSS change runs gD). Nothing
staged or committed.

## Lessons from earlier features

- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.

## Reply: one JSON object as your agent file says
