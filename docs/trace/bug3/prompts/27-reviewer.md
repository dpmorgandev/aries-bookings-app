# 27 · reviewer · bug3 · review · round 2

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (packet commit 160f168)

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
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |

## Acceptance

The node's acceptance (the packet's DAG block and its plan section, including David's 2026-11-22 ruling that the check-in region has no age limit, owner only), the amended assistant C2, and David's rulings in the packet: the cards under their replies, the Resource chip's words, the migration backfill, and the assistant panel's height (finding bug3/3). The round 1 findings answered in this round: bug3/4 to bug3/8 (`docs/trace/bug3/findings/`).

## Task

Review round 2 of bug3 from the packet `docs/trace/bug3/packet-2.md` against `docs/contracts/` and your checklist (rules met with a success and a failure test each, TDD order from the Step trailers, test strength, no assertion weakened, stubs gone after green, status codes as api-contract, code quality, slop). The code reviewed is the packet commit 160f168a79efe5fa48d959cc9f9b87f76d9495e5. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook requires HEAD).

Round 1 failed. Its P2s are in the Backlog section of docs/plans/build.plan.md and do not need raising again. Look hard at what changed since round 1:
- BookingRepository.ListAsync at the calendar's last day (bug3/4), and the tool-path tests that pin each assistant date tool;
- Proposal.ReleaseClaim and the guarded write in AssistantProposals (bug3/6): a write that throws leaves the proposal Pending, and no other path releases a claim;
- IdempotencyStore on a context factory, UnderUserLockAsync's rollback on every exception, and UnitOfWork.RollbackAsync (bug3/8). Check the one swallowed rollback failure against the code-quality catch rule;
- the lock-hold helpers moved into tests/…/Support, and that the bug3/6 tests' assertions are unchanged by the move;
- recordChip's booking branch (round 1 R4).

Write your verdict to `docs/trace/bug3/verdicts/2-reviewer.json`.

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
