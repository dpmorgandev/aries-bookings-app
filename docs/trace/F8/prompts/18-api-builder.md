# 18 · api-builder · F8 · green · round 2 · after F8/2, F8/4

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 2f7c0e1)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

The red commit 2f7c0e1's tests pass, and every other test still passes:

- `Aries.Bookings.Api.Tests.Bookings.ReleaseRunThatThrowsTests` (both facts);
- `Aries.Bookings.Api.Tests.Bookings.CalendarInviteEndpointTests.A_member_asking_for_a_blocks_invite_is_404_BOOK_8_not_403_BOOK_4`;
- `ReleaseRunRefusedAsStaleTests`, `ReleaseJobShutdownTests`, `CheckInEndpointTests`, `CheckInSummerTimeEndpointTests`
  and `BookingServiceReleaseStaleSaveTests` stay green.

## Task

Findings `docs/trace/F8/findings/2.json` and `docs/trace/F8/findings/4.json`: read each `proposed_fix`.

1. **F8/2 · `src/Aries.Bookings.Api/Background/BookingReleaseService.cs`.** Catch and log each run, so one run that
   throws never ends the loop or stops the host:
   - Log at Error with `ILogger<BookingReleaseService>`, passing the thrown exception itself and no secret in the
     message.
   - Shutdown (`stoppingToken` cancelled) still ends the loop normally, with no Error entry.
   - The BOOK-7 Conflict Warning stays as it is.
   - Do not change `HostOptions.BackgroundServiceExceptionBehavior`.
2. **F8/4 · `src/Aries.Bookings.Services/BookingAttendance.cs` `GetForInviteAsync`.** Use this order: an unknown id is
   404 BOOK-4; then a Block is 404 BOOK-8 for every caller; then owner-or-admin, 403 BOOK-4 with the invite verb.
   - Reuse `BookingWrites.MayAct` and `NotYoursToAct`.
   - Leave `ReadAsync` unchanged, because it also serves `GET /api/bookings/{id}`.

No test edits. Then run:

- `dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format --verify-no-changes`;
- Domain, Services, Architecture and Api tests with `dotnet run --project tests/<project>`.

Report the counts. Nothing staged or committed.

## Lessons from earlier features

- F8/4: When a route answers 404 for a kind (a Block), check the kind before the owner-or-admin check, and test that 404 as a Member, another Admin and the maker.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.
- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.

## Reply: one JSON object as your agent file says
