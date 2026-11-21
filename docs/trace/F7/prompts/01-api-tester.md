# 01 · api-tester · F7 · red-api · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD e4769dd)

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

Touched: AUDIT-1, API-5, UX-2 (rows in `requirements.md`; your contracts state what they need).

## Acceptance

- With no key set, the panel says so and every other test passes (DAG).
- The daily cap and the per-user limit refuse further calls with a plain message (DAG).
- The rule rows above, each with a success and a failure test where the contract names a failure.

## Task

Red on the API side for F7, following `docs/contracts/assistant.md` (C1–C12; C12 is the test plan, follow it
scenario by scenario), `docs/contracts/testing.md` (C1–C8, C10), `docs/contracts/api-contract.md` (C1–C5 errors and
status table incl. 429 and 503, C8.9 assistant routes, C9 shapes, the Idempotency-Key rule for the confirmation
route), `docs/contracts/architecture.md` (Channel.Assistant actor, config and secrets rows, key redaction) and
`docs/contracts/data-model.md` (C8 audit entries, `assistantPrompt`).

In scope: every assistant route, the toolbox and its tool schema snapshot, the turn loop against
`ScriptedChatModel`, confirm-before-write, the in-memory store and its limits (daily caps, per-user rate limit,
proposal expiry), key safety and the no-key fallback, the stored prompt on assistant-made changes, AUDIT-3's
read-only activity answers with citations, AGENT-5's utilisation answers, and AGENT-7's change and cancel
proposals (cuttable, but build their tests).

- **Domain.Tests / Services.Tests:** only where a contract places assistant logic there (the assistant lives in
  Api per C1); keep existing guards green.
- **Api.Tests** (real Postgres, `FakeTimeProvider`, `ScriptedChatModel` per C12.1): each C12.2 scenario, each
  route's success and every listed failure with its problem type, the C12.3 approved tool schema JSON (commit the
  approved file you expect), the C12.4 adapter test against a recorded Responses JSON you commit, and C12.5's
  Live tests traited `Category=Live` that skip with no key. A no-key app answers the status route as disabled and
  503 on messages while other routes answer 200.
- **Architecture.Tests:** the C1 guards a contract names (only `OpenAiAssistantModel.cs` uses the SDK; the key is
  read only in `Api/Assistant/`; Api assistant depends on `I*Service`, never a port).
- **Postman:** a folder `F7 assistant`, request names starting with the rule ID (`AGENT-6 · `), using the
  collection's sign-in path; with no key, the folder asserts the disabled status and the 503.
- **Package:** C1.2 names `OpenAI` 2.15.0, pinned in `Directory.Packages.props` and referenced from Api. The
  orchestrator owns csproj, props and package files: put it in `requests[]` (and anything else you need). Until
  David's yes, keep the SDK-dependent adapter test and `OpenAiAssistantModel` stub out of the build only if it
  cannot compile, and say so in notes.
- Leave `tests/rule-coverage.pending.txt` alone; the orchestrator removes F7's IDs in the red commit.
- Throwing stubs only where a test needs a type to compile. Every rule test carries `[Trait("Rule", "<ID>")]`.
- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; every Rule-traited test must fail on the stubs. Guards
  may pass; list them in your notes. Rule tests on already-built behaviour (AUDIT-1, API-5 on existing routes)
  that pass at HEAD: name each in your notes.
- Secrets in tests are generated at run time (`TestSecrets.NewPassword()`, and a fake key built at run time), never
  literals; no real key anywhere.
- Nothing staged or committed.

## Lessons from earlier features

- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.
- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F4/2: Make each spec's reach send the request it answers and keep it pending: HttpTestingController.match removes what it returns, so flush the requests you matched, and to reach a server refusal type only values the kit accepts.

## Reply: one JSON object as your agent file says
