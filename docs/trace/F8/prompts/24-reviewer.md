# 24 · reviewer · F8 · review · round 3

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (packet commit 649a643)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

The node's acceptance (the packet's DAG block), api-contract C8.6, C8.6.1, C8.6.2, C9 and the C2.8 check-in rows,
architecture C10 (Redaction), David's screen ruling "Data decides", and the criteria of findings F8/2 to F8/5.

## Task

Review round 3 of F8 from the packet `docs/trace/F8/packet-3.md` against `docs/contracts/` and your checklist (rules
met with a success and a failure test each, TDD order from the Step trailers, test strength, no assertion weakened,
stubs gone after green, status codes as api-contract, code quality, slop). The code reviewed is the packet commit
649a643337e0bbfdf0ec2a530531a3eaf70ad9c6. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook
requires HEAD).

Round 2's verdict is `docs/trace/F8/verdicts/2-reviewer.json`. Judge whether its P1 R1 is fixed by finding F8/5's
criteria (red 1cb7b85, green 3f4cc25). Look hard at:
- the redacted Error entry, with no exception object attached;
- the probe secrets in `ReleaseRunFactories.cs`;
- the two orchestrator rulings in gates.log: the F8-2.2 raw-exception assertions became `Exception` null under C10,
  and the probe holds the configured secret values, not the bare password. Judge whether either weakens a test.

Round 1 and round 2 P2s are in `docs/plans/build.plan.md` Backlog: do not repeat them as findings unless one is P0 or
P1. Write your verdict to `docs/trace/F8/verdicts/3-reviewer.json`.

## Lessons from earlier features

- F8/5: When a brief or criterion asks for a caught exception to be logged, name architecture C10. Tell the builder to log SecretRedactor.Redact(exception.ToString()) with no exception object attached, and the tester to throw a message that holds a secret and check every captured line and exception text for it.
- F8/4: When a route answers 404 for a kind (a Block), check the kind before the owner-or-admin check, and test that 404 as a Member, another Admin and the maker.
- F8/3: When a C2.8 words row is signed after a red step, re-brief that side's tester to assert each title and detail exactly with Problem.AssertWords, with a BST date for any London HH:mm, before the builder is dispatched.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.
- F8/1: In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database.

## Reply: one JSON object as your agent file says
