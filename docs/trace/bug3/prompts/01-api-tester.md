# 01 · api-tester · bug3 · red-api · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD e181ccd)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |
| AGENT-5 | SHOULD | Admin questions | "Which rooms were least used last month?" answered from UTIL-1..3 data. |
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms for big meetings. |
| BOOK-6 | MUST | My bookings | A user sees their upcoming and past bookings. |
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- t1: a failing test reproduces each API-side symptom below, tagged with its Rule, and fails **for the reported
  reason** (its failure message shows the symptom: a 500, a second booking write, a raw control character, the key
  in a string, and so on).
- Every corrected behaviour below is pinned by that test; nothing already passing is weakened.

## Task

Red on the API side for bug3, a bug node over merged code. Each item is a defect in code that is already built.
Read `docs/contracts/api-contract.md` (C1–C5 errors, the 400 shape in C1 item 6, C7 and C10.2 for the route table,
C8 routes, C9 shapes, C11 idempotency), `docs/contracts/assistant.md` (C2 tools, C4 instructions, C5 confirm, C8 key
safety, C12 testing without OpenAI), `docs/contracts/architecture.md` (C10 logging, Result and RuleViolation),
`docs/contracts/data-model.md` and `docs/contracts/testing.md`. The contracts are not changing in this node; where a
fix would need a new contract word, say so in `notes` and do not test it.

API-side items (the item numbers are the node's; the web tester takes 1–4, 10 and 11 after you):

- **5 · API-3, API-4 — never a 500 for out-of-range input.** Each of these answers 500 today; each must answer the
  contract's 400 (`ValidationProblemDetails`, `errors{}` keyed by the parameter or JSON path, no `ruleId`) or, where
  it is a business rule, the 422 that rule names:
  - a huge `page` (for example `page=2147483647`) on every paged list route (users, resources, bookings, activity
    entries): the `(page - 1) * pageSize` offset overflows in the repositories' `Skip`;
  - `GET /api/bookings?to=9999-12-31` (and `from=0001-01-01` if it also throws): `AddDays` past the calendar's end;
  - `POST /api/bookings` (and the change route) with a start or end at or near `DateTimeOffset.MinValue` /
    `MaxValue`, which throws inside the CON-4 availability walk;
  - a constraint value (minutes, days, quota) large enough to overflow when added to a time (admin constraints
    route).
  Do not invent text-length limits; the contracts name none.
- **6 · AGENT-3 — two simultaneous confirmations of one proposal.** `POST /api/assistant/proposals/{id}/confirmation`
  checks Pending, writes, then sets the status, so two at once both run, and the loser's BOOK-1 can turn a Confirmed
  proposal into Failed. Test: two confirmations of the same Pending proposal started together (different
  `Idempotency-Key`s) → exactly one 200 and one 409 AGENT-3, exactly one booking row, and the proposal ends
  `Confirmed`. Also the same race between a confirmation and a rejection: one wins, the other gets 409 AGENT-3.
- **7 · AUDIT-4 — the audit FK and older databases.** `fk_audit_entries_assistant_message` (migration
  `20261121181046_AssistantMessages`) was added with no backfill. Find whether any reachable state (a database
  migrated and seeded at the commit before that migration, then migrated forward) holds an `audit_entries` row whose
  `assistant_message_id` has no `assistant_messages` row. If you can build that state with the test harness, write
  the test (the forward migration must apply). If no such state can exist, write no test and say why in `notes`.
- **8 · AGENT-1, AGENT-5 — assistant words** (C4 instructions; the fake model of C12, never OpenAI):
  - "last week" must mean the previous Monday–Sunday in Europe/London, not the current week: test the date window
    the instructions give the model (or the tool argument the fake model is steered to), whichever the code makes
    testable;
  - a Member who asks about other people's activity is told he sees only his own (`search_activity` forces it): test
    the words the turn returns when the tool result was narrowed.
  - The example `[U1]` must never reach a reply that cites no utilisation rows: test that a reply with a
    citation marker and no rows behind it is not sent as is (assistant C6.2).
  Resource refs and `find_resources` features are **not** in this round (they would change assistant C2).
- **9 · UX-1, API-3 — dates on the bookings list.** `GET /api/bookings?from=05/11/2026` binds leniently and reads 11
  May. Only `yyyy-MM-dd` may bind (as F6's activity and utilisation query dates do): `05/11/2026`, `2026-5-11` and
  `11 May 2026` → 400 keyed `from` / `to`.
- **12 · BOOK-8 — .ics control characters.** A booking title or a resource location holding VT (U+000B), FF
  (U+000C), NEL (U+0085), U+2028, U+2029 or NUL makes `GET /api/bookings/{id}/calendar-invite` carry it raw. Test each
  character in SUMMARY and LOCATION: none appears raw in the body, and the body still parses as one VEVENT with CRLF
  lines. Also the fold case: a line folded at 75 **octets** with a multi-octet character (for example "é" or an
  emoji) on the boundary is never split inside a character.
- **13 · BOOK-7 — the release use case's actor.** `ReleaseDueAsync` never checks its actor is `Actor.System`. Test
  that any other actor (a Member, an Admin) is refused with nothing released and nothing written.
- **14 · AGENT-6 — the key never prints.** `AssistantOptions` is a positional record holding `ApiKey`, so its
  `ToString()` (and any log of the options) contains the key. Test with a key generated at run time: `ToString()` of
  the options, and of anything that holds them, does not contain it.
- **15 · AGENT-6 — Postman.** The request "F7 assistant / AGENT-6 · the rest of the app answers, key or not:
  resources → 200" asserts an array; `/api/resources` answers a `Page<Resource>`. Fix the assertion to check the page
  shape (`items` array, `page`, `pageSize`, `totalCount`).

Rules for the step:

- Throwing stubs only where a test needs a type or member to compile. Every rule test carries
  `[Trait("Rule", "<ID>")]` and the trait `Finding` is not used (this is a bug node).
- Any new route status goes in the OpenAPI route-table test (api-contract C10.2) — none is expected here.
- `dotnet build Aries.Bookings.sln -warnaserror` exits 0; every Rule-traited test you add fails on HEAD for its
  symptom. Name in `notes` each guard that passes and any test on already-correct behaviour that passes at HEAD.
- Leave `tests/rule-coverage.pending.txt` alone. Secrets in tests are generated at run time, never literals.
- Any package or project reference goes in `requests[]`. Nothing staged or committed.

## Lessons from earlier features

- F8/5: When a brief or criterion asks for a caught exception to be logged, name architecture C10. Tell the builder to log SecretRedactor.Redact(exception.ToString()) with no exception object attached, and the tester to throw a message that holds a secret and check every captured line and exception text for it.
- F8/4: When a route answers 404 for a kind (a Block), check the kind before the owner-or-admin check, and test that 404 as a Member, another Admin and the maker.
- F8/3: When a C2.8 words row is signed after a red step, re-brief that side's tester to assert each title and detail exactly with Problem.AssertWords, with a BST date for any London HH:mm, before the builder is dispatched.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.
- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F6/9: When a test asks for a read's query exactly, leave out API-4's paging defaults (page=1, pageSize=25) first, as src/testing/requests.ts queryOf does, so that paging never counts as a filter.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/7: When two contracts give the same threshold differently, take the edge case to David before red and pin it with a test; never let a brief pick a side and leave the edge unpinned.

## Reply: one JSON object as your agent file says
