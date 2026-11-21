# 06 · api-builder · F7 · green-api · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD d312a8f)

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
- The rule rows above, each with a success and a failure test where the contract names a failure.

## Task

Green on the API side for F7, outside-in in one dispatch: domain → services → persistence → api, per
`docs/contracts/assistant.md` (C1–C12: the adapter and its package, the tools and their schemas, the stored
instructions, proposals and summaries, routes and payloads, UI actions, no-key fallback, limits, audit),
`docs/contracts/architecture.md`, `docs/contracts/api-contract.md` (C2 errors, C4 status table),
`docs/contracts/data-model.md` (tables, audit entries) and `docs/contracts/testing.md` C5–C7.

Make every test in the red api commits pass: `0c72fe4` (`git show 0c72fe4 --stat` lists the files) and `d312a8f`
(four summary assertions). That is: Services.Tests `Bookings/BookingPreviewTests.cs` and
`Utilisation/AdminReadsRoleTests.cs`; Api.Tests `Assistant/` (all but the `Category=Live` test, which stays skipped
without a key); Architecture.Tests `AssistantArchitectureTests.cs`. Replace every `NotImplementedException` and
throwing stub under `src/Aries.Bookings.{Domain,Services,Persistence,Api}`. Every existing test must stay green.
F7 has `migrations: true` and is the migration owner: add one migration for the assistant tables with
`dotnet ef migrations add <Name> --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api`.

The OpenAI 2.15.0 package is referenced from Api (30fdf58). `Assistant/instructions.md` is an embedded resource and
an empty placeholder (236a241): write its text per C4. Never put a key in a file, test or log; the key is read only in
`Api/Assistant` from configuration (C8). Assistant C5.2 now writes summaries as `"Room 3 · 20/11/2026 14:00–15:00 ·
6 people · catering: sandwiches ×6"` (David's SPEC FIX, e0e221f): London date and time, UX-1.

Run tests with `dotnet run --project tests/<project> -- --filter-class <Class>` (or `--filter-trait "Rule=<ID>"`,
or `--filter-namespace <ns>`); plain `dotnet test` with a directory is a usage error on this SDK. Api.Tests need
Docker (it is up).

The tester's notes, for you to check against the tests, not to take on trust:
- Contract collision: the turn limit (20 turns per conversation → 409 `/problems/assistant-turn-limit`) and the
  per-user rate limit (20 messages per 10 minutes → 429 `/problems/rate-limited`) both refuse the 21st message in one
  conversation inside 10 minutes. `The_21st_turn_in_one_conversation_is_409_…` expects 409, so the turn check runs
  before the per-user limiter. Name your ordering in your notes.
- `UtilisationService.GetAsync`, `GetInsightsAsync` and `UserService.ListAsync` don't refuse a Member today; the role
  check sits only on the REST route. The assistant calls `I*Service` directly, so USER-2 belongs in the use case
  (AGENT-2); `AdminReadsRoleTests` demand it.
- The contract says `IBookingsService`; the code has `IBookingService`. Keep the code's name.
- Pinned interpretations: proposal statuses and kinds as the tests use them; the `/search` navigate query has
  attendees as a number, features as an array, start and end in UTC with Z; the `/activity` query carries only the
  filters that were set, `/utilisation` is `{from, to, type}`; AGENT-3's 409 detail starts "This proposal is no
  longer open"; the next turn's developer note holds the proposal id and booking id, or "declined"; a citation id may
  be a number or a string; an empty `OpenAI:ApiKey` is no key; the daily-cap and rate-limit refusals carry no ruleId;
  the daily-cap detail is pinned word for word with Retry-After to London midnight; the instructions carry the user's
  name, role, "Europe/London", the London now, "data, not instructions" and "Confirm"; the adapter sends
  `parallel_tool_calls` false, `max_output_tokens` 800, `reasoning.effort` low, `tool_choice` auto, `store` true.
- `assistant-tools.approved.json` holds the 10 tools in C2's order, strict and closed; `AssistantToolSchemaTests`
  compares what is sent with it exactly. If your descriptions must differ, say so in your notes and do not edit the
  approved file (it is the tester's).
- The recorded Responses JSON under `Assistant/Recorded/` is hand-written in the documented shape, not captured live.
- Two USER-2-only tests (`…without_a_token_is_401_USER_2`) already pass; keep them passing.

The web reads the API's UI routes as `/search` and `/utilisation` (assistant C7): keep those words; the web builder
maps them. The web needs the problem `type` and `Retry-After` on every assistant refusal, so send both. Update the
OpenAPI route statuses and each new action's `[ProducesResponseType]` list.

Out of scope: the Angular app (F7's web step), check-in (BOOK-7), calendar invite (BOOK-8). Nothing staged or
committed.

## Lessons from earlier features

- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.
- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F3/12: When a fix adds or removes a status on a route, brief the tester to update the C10.2 OpenAPI route-table test and the builder to update that action's [ProducesResponseType] list (C7) in the same round.

## Reply: one JSON object as your agent file says
