# 19 · reviewer · F8 · review · round 2

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (packet commit 3ae59f5)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

The node's acceptance (the packet's DAG block), api-contract C8.6, C8.6.1, C8.6.2, C9 and the C2.8 check-in rows,
David's screen ruling "Data decides", and the criteria of findings F8/2, F8/3 and F8/4
(`docs/trace/F8/findings/<k>.json`).

## Task

Review round 2 of F8 from the packet `docs/trace/F8/packet-2.md` against `docs/contracts/` and your checklist
(rules met with a success and a failure test each, TDD order from the Step trailers, test strength, no assertion
weakened, stubs gone after green, status codes as api-contract, code quality, slop). The code reviewed is the packet
commit 3ae59f5eb167c01b83072e970cdb178755050a4f. Write `head_sha` as `git rev-parse HEAD` at your start (the stop
hook requires HEAD).

Round 1's verdict is `docs/trace/F8/verdicts/1-reviewer.json`. Judge whether its P1s R1, R2 and R3 are fixed, each by
its finding's criteria: a test for each criterion, red before green from the trailers (commits 2f7c0e1 red, 7a448de
green). Look hard at:
- the per-run catch in `BookingReleaseService` (no swallowed shutdown, the exception logged itself, nothing secret);
- the test harness that wraps `IBookingService` (`ReleaseRunFactories.cs`) and its one-minute steps;
- the invite read's new order;
- the C2.8 word checks, including the BST class.

The round 1 P2s are in `docs/plans/build.plan.md` Backlog (the F8 lines): do not repeat them as findings unless one is
P0 or P1. Write your verdict to `docs/trace/F8/verdicts/2-reviewer.json`.

## Lessons from earlier features

- F8/4: When a route answers 404 for a kind (a Block), check the kind before the owner-or-admin check, and test that 404 as a Member, another Admin and the maker.
- F8/3: When a C2.8 words row is signed after a red step, re-brief that side's tester to assert each title and detail exactly with Problem.AssertWords, with a BST date for any London HH:mm, before the builder is dispatched.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.
- F8/1: In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database.
- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.

## Reply: one JSON object as your agent file says
