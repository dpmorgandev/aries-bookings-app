# 05 · api-builder · bug3 · green-api · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 1a35483)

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

- Every failing API-side test from the red commits 54d06eb and fca990a passes, with no test or assertion changed.
- The whole API suite stays green: domain, services, architecture and integration.

## Task

Green on the API side for bug3, a bug node over merged code. Make the red tests pass, outside-in, following
`docs/contracts/api-contract.md`, `docs/contracts/assistant.md` (C2 as amended by the SPEC FIX in a6ecd26: the
`find_resources` items carry `ref` and `features`, and `propose_booking` takes `resource`, a ref or an id),
`docs/contracts/architecture.md`, `docs/contracts/data-model.md` and `docs/contracts/testing.md`.

The failing classes:
- **Api.Tests:** `Errors/OutOfRangeQueryTests`, `Bookings/BookingsQueryDateFormatTests`,
  `Bookings/ExtremeInstantBookingTests`, `Constraints/OverflowingConstraintValueTests`,
  `Assistant/AssistantConfirmationRaceTests`, `Platform/AssistantMessageForeignKeyMigrationTests`,
  `Assistant/AssistantWordsTests`, `Assistant/AssistantLastWeekAtLondonMidnightTests`,
  `Bookings/CalendarInviteEndpointTests` (the control-character rows), `Assistant/AssistantOptionsKeyTests`,
  `Assistant/AssistantResourceRefsTests`, `Assistant/AssistantToolSchemaTests`, and the existing assistant classes
  whose scripted calls now send `resource`.
- **Services.Tests:** `Bookings/BookingServiceReleaseActorTests`.

Run each with `dotnet run --project <proj> -- --filter-class <class>`.

What each item needs, in short (the tests are the spec):
- **5:**
  - Page bounds that never overflow `Skip`: a 400 keyed `page` for any pageSize.
  - Bookings `to=9999-12-31` gives a 400 keyed `to`.
  - Extreme start and end instants return their 422s, never a 500. That includes BOOK-2's message formatting under
    Europe/London's LMT on Linux.
  - A horizon of int.MaxValue days is refused with a 422 CON-3 on PUT. One already stored never throws on preview,
    booking or search.
- **6:** claim the proposal before the write, so exactly one confirmation (or a dismissal) wins and the other gets
  409 AGENT-3. Use a conditional status update, or a row lock, in the unit of work (architecture C7).
- **7, with David's yes on the REQUEST:** "Yes: backfill in that migration (Recommended)". You may edit
  `src/Aries.Bookings.Persistence/Migrations/20261121181046_AssistantMessages.cs`. Before the foreign key is added,
  insert the missing `assistant_messages` rows for any `audit_entries.assistant_message_id` with no message. Write
  them as plain SQL normalised to LF (lesson F7/1). Live has already applied this migration, so the edit only helps
  older databases. Don't touch the model snapshot unless the model changes.
- **8:**
  - The instructions name last week's Monday and Sunday in Europe/London.
  - `search_activity`'s output tells the model when a Member's search was narrowed to their own activity.
  - A citation marker with no row behind it never reaches the reply.
  - Refs: `R1…` per conversation, `features` on `find_resources` items, and `propose_booking`'s `resource` resolved
    by the toolbox. An unknown or foreign ref gets `{ok: false}` with RES-1 words.
- **9:** only `yyyy-MM-dd` binds on the bookings list's `from` and `to`, as F6's query dates do.
- **12:** the .ics writer escapes or drops VT, FF, NEL, U+2028 and U+2029 in SUMMARY and LOCATION.
- **13:** `ReleaseDueAsync` refuses any actor that isn't `Actor.System`. Make `IsSystem` mean the system actor, not
  any actor on the System channel. Refuse with a single Forbidden USER-2 violation and save nothing.
- **14:** `AssistantOptions` never prints the key: no positional record holding `ApiKey`, or a `ToString` that
  leaves it out.

Out of scope: a NUL in free text answers 500 (22021). It goes to the Backlog, so don't fix it here.

Rules for the step:
- The build exits 0 with `-warnaserror`. Every node test passes, and the full API suite stays green.
- Any caught exception is logged per architecture C10 (lesson F8/5).
- Any package or project reference goes in `requests[]`. Don't change any test.
- List refactor candidates in your JSON. Nothing staged or committed.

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
