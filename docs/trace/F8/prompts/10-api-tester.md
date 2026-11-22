# 10 · api-tester · F8 · red-api · round 2 · after F8/1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD after "plan(F8): investigator prompt for finding 1")

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

The test under fix guards RES-3 and CON-4 (F5).

## Acceptance

`docs/trace/F8/findings/1.json` criteria F8-1.1 and F8-1.2: with F5_2_4's `Test Aspen 70` already in the class
database, `FarFutureEndEndpointTests.F5_2_5` passes (the warm-up 200 contains each of its own six room ids, wherever
other rows appear; the year-9999 search is 200 with an empty array in under 2 s); the class run reports 2 passed,
0 failed; the method run alone still passes.

## Task

Finding F8/1 (root cause kind `test`, read `docs/trace/F8/findings/1.json`): F5_2_5 asserts the warm-up search over
the shared class database returns exactly `Rooms.Length` rooms, which only holds when it runs before F5_2_4.

In `tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs`, change only F5_2_5's warm-up assertion
to "contains each of the six room ids this test inserted" (found by id, `Id(10)` to `Id(15)`). Keep the timed
year-9999 assertion, its Rule traits and its name. Do not touch F5_2_4, `ApiFactory` or production code.

Prove it: `dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class
Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests` → 2 passed, and the method alone
(`--filter-method` with its full name) → passed. Report both counts. Nothing staged or committed.

## Lessons from earlier features

- F8/1: In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database.
- F4/7: Have every e2e journey find its own write by the id the API returned, never by a title, name or slot that another journey on the one shared seeded database may also write, and prove it with a --workers=1 journeys-only run.

## Reply: one JSON object as your agent file says
