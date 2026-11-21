# 11 · web-builder · F7 · refactor · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD d3b756c)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |
| AGENT-2 | MUST | The agent has no extra powers | Its tools call the same application services, as the signed-in user, under the same rules. A violation comes back as the same rule IDs, explained in words. |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).
- The same tests pass after the refactor as before it: `npm test` 581/581 in `src/Aries.Bookings.Web`.

## Task

Refactor on the web side, from the candidates your green reply named (a3783fa), with no behaviour change and no
change to the rendered markup (the UiCheck parity specs compare it with the signed pages):

- The inline-alert markup is repeated six times in `features/assistant/assistant-panel/assistant-panel.html`. Draw it
  once inside the panel (an `ng-template` with a context, or a small component under `features/assistant/`), with the
  same parts, order, classes and ARIA in every case.

Out of this round (they go to the Backlog, not to you): a kit `ab-inline-alert` or `ab-clash-panel` (a twelfth kit
component needs David's yes; the kit is the designer's), shared icon templates, moving focus into the panel on open
(a behaviour change), and Activity's Clear filters.

`npm run build`, `npm run lint` and `npm test` (581/581) exit 0 in `src/Aries.Bookings.Web`, run as
`npx -y -p node@24 npm …`. Do not run UiCheck. No spec or kit change. Nothing staged or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.

## Reply: one JSON object as your agent file says
