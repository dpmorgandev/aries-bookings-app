# 11 · api-builder · F8 · refactor · round 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD after "trace(F8): gates g1-g6 pass, finding 1 fixed")

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

Behaviour unchanged: every test that passes now still passes; `dotnet build Aries.Bookings.sln -warnaserror` and
`dotnet format --verify-no-changes` exit 0.

## Task

Refactor only the two candidates you listed at green (db0531e):

1. `src/Aries.Bookings.Services/BookingService.cs` is about 540 lines: move check-in, release and the invite read
   into an internal class beside `BookingWrites` (your name: `BookingAttendance`), keeping `IBookingService`'s
   signatures and every Architecture guard green.
2. `src/Aries.Bookings.Domain/Bookings/Booking.cs` repeats the 21-argument constructor call: let `Rescheduled`,
   `Decided`, `Cancel`, `CheckIn`, `Release` share one `With` copy method.

No new behaviour, no test edits. Run Domain, Services, Architecture and Api tests with `dotnet run --project
tests/<project>` and report the counts. Nothing staged or committed.

## Lessons from earlier features

- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.

## Reply: one JSON object as your agent file says
