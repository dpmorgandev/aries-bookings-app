# 17 · api-tester · F8 · red · round 2 · after F8/2, F8/3, F8/4

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD after "trace(F8): findings 2-4 (2 brief, 3 brief, 4 code)")

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

Every `acceptance` criterion in these three findings, written as failing tests (all `testable`, all `tightens`):

- `docs/trace/F8/findings/2.json` · F8-2.1 to F8-2.5 · the release job when a run fails.
- `docs/trace/F8/findings/3.json` · F8-3.1 to F8-3.10 · the C2.8 check-in words and the invite 403 verb.
- `docs/trace/F8/findings/4.json` · F8-4.1 to F8-4.4 · a Block's invite is 404 for every caller.

Read each finding's `proposed_fix` for where the tests go and which helpers to use.

## Task

This brief adds what the red brief (01) left out.

**Release job (F8/2), api-contract C8.6.1.3.** "Runs once a minute" means one failed run never stops the host or
the job. Write:
- an Api.Tests factory (via `ConfigureExtraTestServices`, `tests/Aries.Bookings.Api.Tests/Support/ApiFactory.cs`)
  that wraps `IBookingService`, so the first `ReleaseDueAsync` throws or returns a BOOK-7 Conflict and every later
  call goes to the real service, with a capturing `ILoggerProvider` (no new package);
- a Services.Tests case for the stale save, using `FakeUnitOfWork.FailSaveWith(ConflictReason.Concurrency)`, then
  a clean run.

**Problem words (F8/3), api-contract C2.8 (the check-in rows and the 403 BOOK-4 `{verb}` row) and C8.6.1.2.**
These words were signed after your red step.
- Assert every 409, 422 and 403 check-in title and detail exactly, with `Problem.AssertWords`, or
  `Problem.AssertSingleViolation` for the 422s, using the test's own resource names and London HH:mm.
- Do the same for the invite's 403 with the verb `download the invite for`.
- Add a check-in test class whose factory clock is a BST instant, so London HH:mm differs from UTC.

**Block invite (F8/4), api-contract C8.6.2.3 and architecture C4.** Ask for a Block's invite as a Member, as
another Admin and as the Block's Admin. Each is 404 with ruleId BOOK-8. Another member's Booking is still 403
BOOK-4, and an unknown id is still 404 BOOK-4.

Each new test carries `Trait("Rule", "<ID>")`. Run each new class with `dotnet run --project tests/<project> --
--filter-class <Full.Class.Name>` and report which fail on HEAD and why. A criterion that already passes on HEAD
(production words may be right) is reported as passing, with its name; do not weaken it to make it fail. Tests
only: no `src/` change. Nothing staged or committed.

## Lessons from earlier features

- F8/4: When a route answers 404 for a kind (a Block), check the kind before the owner-or-admin check, and test that 404 as a Member, another Admin and the maker.
- F8/3: When a C2.8 words row is signed after a red step, re-brief that side's tester to assert each title and detail exactly with Problem.AssertWords, with a BST date for any London HH:mm, before the builder is dispatched.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.
- F8/1: In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database.
- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.

## Reply: one JSON object as your agent file says
