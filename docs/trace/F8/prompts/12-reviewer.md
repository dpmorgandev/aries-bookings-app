# 12 · reviewer · F8 · review · round 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (packet commit 5e018e3)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

The node's acceptance (the packet's DAG block), api-contract C8.6, C8.6.1, C8.6.2, C9 and the C2.8 check-in rows,
and David's screen ruling "Data decides" (in the packet's rulings).

## Task

Review round 1 of F8 from the packet `docs/trace/F8/packet-1.md` against `docs/contracts/` and your checklist
(rules met with a success and a failure test each, TDD order from the Step trailers, test strength, no assertion
weakened, stubs gone after green, status codes as api-contract, code quality, slop). The code reviewed is the packet
commit 5e018e39b68b9a9b95630c59cfcf43ccd37d1cd7. Write `head_sha` as `git rev-parse HEAD` at your start (the stop
hook requires HEAD).

Look hard at: the release job (still-running window strict on both sides, first run one interval after start, a new
scope per run, what happens when a run throws); the release instant kept in `cancelled_at` and hidden on the wire;
check-in's refusal order and C2.8 titles (no test pins the titles); the `.ics` writer (folding by octets, escaping,
CRLF, UTC); the refactor (`BookingAttendance`, `Booking.With`) changing no behaviour; the web check-in window read
only when the lists load (no timer) and the shared busy state (F4/9); the invite fetched through the client and
saved, and where the link shows per the ruling (F6/10); the one test changed for finding F8/1 (F5_2_5) and the
same-id test fix, neither weakening an assertion. Write your verdict to `docs/trace/F8/verdicts/1-reviewer.json`.

## Lessons from earlier features

- F8/1: In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database.
- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.

## Reply: one JSON object as your agent file says
