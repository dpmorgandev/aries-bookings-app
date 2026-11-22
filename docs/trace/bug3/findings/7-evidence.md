# bug3 finding 7 · evidence

Source: review round 1, reviewer verdict FAIL at packet commit d18a45b (`docs/trace/bug3/verdicts/1-reviewer.json`), finding R2, P1.

- Rule: BOOK-7
- File: `src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.ts` line 51
- What: The check-in region lists the caller's released bookings of any age. The acceptance's 'released or open in the last day' limit has no test and no code. Only the owner check is pinned.
- Why: Node acceptance (build.dag.yaml:404): 'the check-in region lists only the caller's own room bookings released or open in the last day'. Brief 03 let the tester pin only the owner check because the screen and api-contract C8.6.1 say nothing. No ruling from David is recorded, so the limit is unpinned (lesson F6/7; review-checklist 1: each acceptance criterion has a test).

The packet: `docs/trace/bug3/packet-1.md`. The trail: `docs/trace/bug3/gates.log`.
