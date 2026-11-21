# 02 · web-tester · F7 · red-web · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD 236a241)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-2 | MUST | The agent has no extra powers | Its tools call the same application services, as the signed-in user, under the same rules. A violation comes back as the same rule IDs, explained in words. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |
| AGENT-5 | SHOULD | Admin questions | "Which rooms were least used last month?" answered from UTIL-1..3 data. |
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |
| AGENT-7 | COULD | Change and cancel by text (N9) | "Move my 2pm to Thursday", "cancel tomorrow's car": the agent calls BOOK-4 and BOOK-5's services, confirms first (AGENT-3), and reports violations by rule ID (AGENT-2). *Benefit:* the assistant covers the whole lifecycle, not only new bookings. |
| AUDIT-3 | MUST | Admins ask the chat about it | Through the assistant panel an admin asks "who cancelled bookings on Room 3 last week, and why?" or "what did Sam change yesterday?". The agent answers from AUDIT-2's queries **read-only**, as the signed-in admin (AGENT-2), cites the entries it used, and opens the filtered activity page so the answer can be checked (AGENT-4). Members asking get only their own activity. *Benefit:* oversight without learning a filter screen; the answer is always backed by the real entries. |
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |

Touched: AUDIT-1, API-5, UX-2.

## Acceptance

- With no key set, the panel says so and every other test passes (DAG).
- The daily cap and the per-user limit refuse further calls with a plain message (DAG).

## Task

Red on the Angular side for F7, following `docs/contracts/testing.md` (C9, C10), `docs/contracts/e2e.md` (C1 parity,
pixel baselines, axe; C2 naming; the `assistant.spec.ts` journey row), `docs/contracts/web-architecture.md`
(C2–C7, C5a, C11), `docs/contracts/assistant.md` (C6 routes and payloads, C7 the UI follows the agent, C8 no-key
fallback, C9 limits as the UI shows them), `docs/contracts/screens.md` and the signed screens.

- **Screens and regions in scope** (DAG): assistant (new screen: a parity spec) and admin-utilisation (existing
  spec: extend it with the ask-assistant region; never change earlier tests or baselines). Regions: panel-header,
  chat-log, proposal, citations, composer, ask-assistant. Each signed `docs/design/screens/<id>/screen.json` lists
  states, regions, tags and fixture fields. Take every assistant state; on admin-utilisation take the states the
  ask-assistant region changes. Lesson F6/10: a conditional region (proposal, citations, a limit banner) shows only
  in the states its screen.json lists; test its absence in the other signed states reached with data that would
  trigger it. Name in your notes which states you took and how each is reached.
- **Reaching states without OpenAI:** UiCheck's app has no key, so a real call gives the no-key state. Reach the
  other assistant states by routing the assistant routes with the API's real response shapes (C6, C9 of api-contract
  and the red api tests under `tests/Aries.Bookings.Api.Tests/Assistant/`), as e2e.md allows for a scripted model.
  The no-key state uses the real API.
- **Parity:** one test per state × width titled `<screen> · <state> · <width>`, calling `expectParity` and ending
  with the `toHaveScreenshot` call e2e C1 names; loading and busy via `support/app.ts` `hold()`.
- **e2e journey** `journeys/assistant.spec.ts` as e2e.md's F7 row: nothing booked before Confirm (read with
  `request` from the API), Confirm → the booking card opens and the slot is highlighted (AGENT-1, AGENT-3, AGENT-4).
  Also: with no key, the panel says so and Find and booking still work (AGENT-6).
- **Vitest specs** beside the code: the panel sends messages to C6's routes with exact bodies; a proposal card shows
  the server's summary with Confirm and Reject, and Confirm sends an `Idempotency-Key` (API-5) and is `disabled` with
  `aria-busy="true"` in flight, sending once (UX-2, lesson F4/9: every write control on the card); each C7 UI action
  (navigate, highlightSlot, open the booking card, open the filtered activity page) is applied; citations render
  and link to the activity entries (AUDIT-3); a rule violation shows its rule ID and words (AGENT-2); the no-key
  status, 503, the daily-cap 429 and rate-limit 429 each show their plain message and leave the rest of the app
  working (AGENT-6, acceptance); ask-assistant on admin-utilisation opens the panel with the question (AGENT-5).
  Mocks use the API's real problem bodies. Query strings and bodies checked with exact equality.
- The API side is red (commit 0c72fe4). Where a contract leaves a wire detail open, follow the red api tests and
  name the choice in your notes.
- Every test title for a rule starts `<ID> · `. Throwing shells only: components, services and routes a spec needs
  to compile, with no behaviour.
- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` must exit 0; `npm test` must show each new rule spec
  failing. Run web commands as `npx -y -p node@24 npm …`. **Do not run the UiCheck e2e**: the orchestrator runs it at
  g4 with David's web guard off. Make the new UiCheck specs type-check and say they were not run. Never write a
  baseline.
- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.
- No secrets, keys or passwords as literals. Nothing staged or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F4/2: Make each spec's reach send the request it answers and keep it pending: HttpTestingController.match removes what it returns, so flush the requests you matched, and to reach a server refusal type only values the kit accepts.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.

## Reply: one JSON object as your agent file says
