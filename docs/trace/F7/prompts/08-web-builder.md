# 08 · web-builder · F7 · green-web · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD e368910)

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

Green on the Angular side for F7: the assistant panel and the kit's `ab-proposal-card`, from the kit and the signed
`docs/design/screens/assistant/screen.json` and `admin-utilisation/screen.json`, wired to the API, per
`docs/contracts/web-architecture.md` (C2–C8, C5a, C11), `docs/contracts/assistant.md` (C5–C9),
`docs/contracts/screens.md`, `docs/contracts/design-system.md` (C8 "How each is built", the busy-state rule) and
`docs/contracts/api-contract.md` (C2, C9).

Make every test in the red web commits pass: `88a1dfb` (52 Vitest specs: assistant-panel, ui-follow.store, shell,
find, admin-utilisation, activity) and `da9add7` (21 kit specs: `kit/proposal-card/proposal-card.spec.ts`).
`git show <sha> --stat` lists the files. Replace every red shell, including the designer's `ab-proposal-card` shell
(1a15073: its inputs and outputs are fixed; build its template and methods to the five signed states). The 508
tests passing now must stay green. The API is green at `f5e7e8d`.

Build the screens so the UiCheck specs in `88a1dfb` can pass (`parity/assistant.spec.ts`, 13 states × 2 widths and
axe; the new `parity/admin-utilisation.spec.ts` test; `journeys/assistant.spec.ts`), but **do not run UiCheck**: the
orchestrator runs it at g4 with David's web guard off. Never write a baseline.

Regions in scope: panel-header, chat-log, proposal, citations, composer (assistant); ask-assistant
(admin-utilisation).

The web-tester's notes, for you to check against the tests, not to take on trust:
- The server's UI routes are `/search` and `/utilisation`; the app's are `/find` and `/admin/utilisation`. The tests
  need the named screen to open (an alias or redirect). Find reads `type`, `start`, `end`, `attendees`, `features`
  from its query; admin-utilisation reads `from`, `to`, `type`; activity reads the filters it is opened with.
- `toProblem` drops the problem `type` and `Retry-After` today; the daily cap and the rate limit are told apart by
  `type`, and the wait is read from `Retry-After`. Carry both.
- The panel is closed by default (an existing shell test requires every `data-region` inside `main`); it is an aside
  outside `main`, opened by the header's Assistant button before the user's name, and stays open across screen
  changes. The shell asks `GET /api/assistant/status` once after sign-in.
- The signed words say "Dismiss", not "Reject". The reply and the summary are plain text (no HTML from the model).
- The confirmation sends a UUID `Idempotency-Key`, the same one on a retry after a 503; the rejection sends none.
  While either is in flight, both of the card's buttons are disabled (F4/9).
- A citation links to `/activity?entryId=<id>`; the activity API has no `entryId` filter, so follow the tests and
  name what the activity screen does with it in your notes.
- `parity.ts` treats `thinking` as an unsettled state, like busy and loading.
- ask-assistant shows in admin-utilisation's ready state whatever the key status; pressed, it opens the panel with
  the question in the message box, not sent.

The designer's mapping of `ab-proposal-card`'s inputs to its states, which the kit spec pins: refusal set, or
status Failed or Expired → refused; Confirmed → confirmed ("Booked", the booked link to `href`); Rejected → declined
("Dismissed", no buttons); Pending with `busy` → confirming; Pending otherwise (and with `disabled`) → proposed
("Waiting for you", "Open until HH:mm" in London time). CreateBooking reads "New booking" / "Confirm booking",
ChangeBooking "Move booking" / "Confirm change". The refusal sentence is the screen's, and each rule ID is a
`k-rule-chip--violated`. The refused card has no slot for a violation-list or clash-panel: the signed screens
draw those beside the card, inside the panel.

Kit change: if you change `kit/tokens.css`, `kit/css/**` or the fonts, say so in your notes; the orchestrator then
runs design-system C12's audits (gD) before review.

The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.
`npm run build` and `npm run lint` must exit 0. Run web commands as `npx -y -p node@24 npm …`. Nothing staged or
committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F4/2: Make each spec's reach send the request it answers and keep it pending: HttpTestingController.match removes what it returns, so flush the requests you matched, and to reach a server refusal type only values the kit accepts.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.

## Reply: one JSON object as your agent file says
