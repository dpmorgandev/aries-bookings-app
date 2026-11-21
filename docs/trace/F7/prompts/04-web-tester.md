# 04 · web-tester · F7 · red-web · round 2

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD 1a15073)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-7 | COULD | Change and cancel by text (N9) | "Move my 2pm to Thursday", "cancel tomorrow's car": the agent calls BOOK-4 and BOOK-5's services, confirms first (AGENT-3), and reports violations by rule ID (AGENT-2). *Benefit:* the assistant covers the whole lifecycle, not only new bookings. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).

## Task

Red for the kit's `ab-proposal-card`, which David said yes to on 2026-11-21 ("Yes", to your request for a red-kit
dispatch). `chat-message` and `citation-list` stay CSS classes (design-system C8 table); no spec for them here.

The designer's shell is in (1a15073): `src/Aries.Bookings.Web/src/app/kit/proposal-card/proposal-card.ts`, exported
from `src/app/kit/index.ts`. Its inputs are `proposal` (required `Proposal`), `resource` (`ResourceSummary | null`),
`busy`, `disabled`, `refusal` (`ProposalRefusal | null`: `{ reason, ruleIds }`) and `href`; its outputs are `confirm`
and `dismiss` (each emits the `Proposal`) and `opened` (a plain left click on the booked link). Read them in the
file; do not change them.

Write `proposal-card.spec.ts` beside it, per `docs/contracts/design-system.md` C8 ("How each is built") and its
busy-state rule, and the catalogue's `.k-proposal-card` states in `src/app/kit/css/data-assistant.css` and the
signed assistant pages (`docs/design/screens/assistant/*.html`): each state's root class, parts, words and ARIA.
The designer maps the inputs to the five signed states as: refusal set, or status Failed or Expired → refused (each
ruleId a `k-rule-chip--violated`); Confirmed → confirmed ("Booked", the booked link to `href`); Rejected → declined
("Dismissed", no buttons); Pending with `busy` → confirming (Confirm `disabled`, `aria-busy="true"`, the spinner,
"Confirming…", Dismiss `disabled`); Pending otherwise → proposed ("Waiting for you", "Open until HH:mm" from
`expiresAt` in Europe/London, whatever the locale). Kind CreateBooking reads "New booking" / "Confirm booking";
ChangeBooking reads "Move booking" / "Confirm change". The summary shows as the server wrote it (plain text).

Test, each titled `<ID> · …`: Confirm and Dismiss each emit once per click with the proposal (AGENT-3); nothing is
emitted while `busy` or `disabled`, for a click on either button, not only a double click on the first (UX-2,
F4/9); `disabled` disables both with their usual labels and no `aria-busy`; the confirmed link emits `opened` on a
plain left click and not on a modified click; ChangeBooking's words (AGENT-7). They must fail on the empty shell.

`npx -y -p node@24 npm run build` exits 0, `npx -y -p node@24 npm run lint` exits 0, and
`npx -y -p node@24 npm test` shows the new kit spec failing, in `src/Aries.Bookings.Web`. Report failing and passing
counts. The spec only: no kit, screen or CSS change. Nothing staged or committed.

## Lessons from earlier features

- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.

## Reply: one JSON object as your agent file says
