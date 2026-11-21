# 26 · api-tester · F6 · red · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 42480d1)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms for big meetings. |

## Acceptance

- Finding F6/7 (`docs/trace/F6/findings/7.json`): F6-7.1 to F6-7.3 hold.

## Task

Tests for finding F6/7. Read the finding in full. api-contract C8.4 (`docs/contracts/api-contract.md`) now says
`smallerAlternative` is set when `attendees ÷ seats < 0.5`, null at exactly half, as data-model C9 step 5.

- **F6-7.1 and F6-7.2 (Domain):** in `tests/Aries.Bookings.Domain.Tests/Utilisation/RightSizeNudgeTests.cs`, pin the
  edge as each `then` says: 6 attendees in Board Test (12) gives null; 2 in Hampstead Test (4) gives null though Pod
  Test (2) fits.
- **F6-7.3 (Api integration):** in `tests/Aries.Bookings.Api.Tests/Utilisation/RightSizeNudgeEndpointTests.cs`, the
  GET /api/availability call and rooms the criterion describes, asserting Nudge Mid null (4 of 8), Nudge Big's
  smallerAlternative Nudge Small, Nudge Small null.
- Correct the comments at `RightSizeNudgeTests.cs:8-11` and `RightSizeNudgeEndpointTests.cs:12` so they say the edge
  is decided (C8.4 and C9.5 agree, < 0.5) and pinned. Change no existing assertion.
- The code already follows < 0.5, so these tests are expected to **pass** at HEAD: they guard the edge. Say for each
  whether it passes; a failure means the code does not follow the contract (report it, write no production code).
- Every new test carries `Trait("Rule", "UTIL-4")` and its criterion id in its name. Run
  `dotnet build Aries.Bookings.sln -warnaserror` and each touched class with
  `dotnet run --project <proj> -- --filter-class <full class name>`. No production code, no package or project
  reference. Nothing staged or committed.

## Lessons from earlier features

- F6/7: When two contracts give the same threshold differently, take the edge case to David before red and pin it with a test; never let a brief pick a side and leave the edge unpinned.
- F4/10: When a contract says two reads list the same rows, pin one bound, comparator and clock for both, and test it with a row before now on the clock's own day.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.

## Reply: one JSON object as your agent file says
