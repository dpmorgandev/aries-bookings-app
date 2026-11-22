# 02 · api-tester · F8 · red-api · round 1 · after SPEC FIX 2 (C8.6.1.3)

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 20efea3)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

`docs/contracts/api-contract.md` C8.6.1.3 as amended at 20efea3 (re-read it): a booking is due for release only
while it is **still running**, start + 15 min < now < end, strictly on both sides; a booking that has ended is never
released; a check-in at exactly start + 15 min wins; the job never runs at host start-up, its first run is one
interval after start.

## Task

David ruled on the gap you raised ("Only bookings still running (Recommended)"). Bring your uncommitted red work in
line with the amended C8.6.1.3, nothing else:

- Domain: `A_booking_already_over_and_never_checked_in_is_released` becomes its opposite (an ended booking is not
  released); a booking at exactly start + 15 min is not yet due (one minute later it is); add the end edge (at its
  end instant, not due).
- Services: the release run's due set follows the same rule, with an ended unchecked room booking among the rows
  left as they are.
- Api: auto-release tests advance the clock to a point inside a still-running booking (past start + 15 min, before
  its end); add one test that a seeded factory's host start releases nothing (a seeded past Confirmed room booking
  with no check-in still reads `Confirmed` after start-up and after one run).
- Keep every other test as it is. `dotnet build Aries.Bookings.sln -warnaserror` exits 0, every Rule-traited test
  still fails on the stubs, guards as before. Nothing staged or committed.

## Lessons from earlier features

- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.

## Reply: one JSON object as your agent file says
