# 23 · api-builder · F8 · green · round 3 · after F8/5

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 1cb7b85)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |

## Acceptance

The red commit 1cb7b85's tests pass: `Aries.Bookings.Api.Tests.Bookings.ReleaseRunThatThrowsTests` (all facts) and
`ReleaseJobShutdownTests`. Every other test still passes.

## Task

Finding `docs/trace/F8/findings/5.json`: read its `proposed_fix`. Architecture C10 (Redaction) applies.

In `src/Aries.Bookings.Api/Background/BookingReleaseService.cs`:
- Inject the app's `SecretRedactor`.
- In the per-run catch, log at Error with a message template whose value is
  `SecretRedactor.Redact(exception.ToString())`, and attach **no exception object**. Follow the pattern of
  `src/Aries.Bookings.Api/Errors/UnexpectedExceptionHandler.cs`.
- Keep the shutdown filter, the BOOK-7 Warning and the Information line exactly as they are.
- No change to `SecretRedactor`'s list in `Program.cs`, and no test edits.

Then run:
- `dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format --verify-no-changes`;
- Domain, Services, Architecture and Api tests with `dotnet run --project tests/<project>`.

Report the counts. Nothing staged or committed.

## Lessons from earlier features

- F8/5: When a brief or criterion asks for a caught exception to be logged, name architecture C10. Tell the builder to log SecretRedactor.Redact(exception.ToString()) with no exception object attached, and the tester to throw a message that holds a secret and check every captured line and exception text for it.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.

## Reply: one JSON object as your agent file says
