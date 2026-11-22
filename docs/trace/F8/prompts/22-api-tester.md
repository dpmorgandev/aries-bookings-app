# 22 · api-tester · F8 · red · round 3 · after F8/5

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD after "trace(F8): finding 5 (brief: release error log skips SecretRedactor)")

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |

## Acceptance

`docs/trace/F8/findings/5.json` criteria F8-5.1 and F8-5.2, written as failing tests (both `testable`, `tightens`).
Read its `proposed_fix`.

## Task

Architecture C10 (Redaction) wins over F8-2.2's wording. A release run's Error entry attaches **no exception
object**, and its message carries the exception text after `SecretRedactor`, as `UnexpectedExceptionHandler` does.
Read "carrying the thrown exception" in F8-2.2 as "carrying the redacted exception text".

- **The throwing run.** In `tests/Aries.Bookings.Api.Tests/Support/ReleaseRunFactories.cs`, the armed run throws an
  `InvalidOperationException` whose message is made at run time. It holds `Release run probe failure`, the class's
  Migrations connection-string password, `ApiFactory.TestSigningKey`, and `sk-` plus 16 hex characters from a new
  Guid (never a literal). F8-2.1 and F8-2.5 still use this throw.
- **The checks.** In `ReleaseRunFailureTests.cs`, check every captured line (`Logs.Lines`) and every entry's
  `Message` and `Exception` text written since the step, the way `tests/Aries.Bookings.Api.Tests/Errors/ProblemDetailsTests.cs`
  checks the handler.
- **The lines that give way.** The two assertions that the raw `InvalidOperationException` is attached are replaced
  by F8-5.2's "Exception is null". This is the orchestrator's ruling, logged in gates.log: it replaces an assertion
  that pins what C10 forbids, and weakens nothing.

Run `dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class
Aries.Bookings.Api.Tests.Bookings.ReleaseRunThatThrowsTests` (and any class you add), and report which tests fail on
HEAD and why. Tests only: no `src/` change. Nothing staged or committed.

## Lessons from earlier features

- F8/5: When a brief or criterion asks for a caught exception to be logged, name architecture C10. Tell the builder to log SecretRedactor.Redact(exception.ToString()) with no exception object attached, and the tester to throw a message that holds a secret and check every captured line and exception text for it.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.
- F8/1: In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database.

## Reply: one JSON object as your agent file says
