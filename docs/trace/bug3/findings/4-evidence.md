# bug3 finding 4 · evidence

Source: review round 1, security verdict FAIL at packet commit d18a45b (`docs/trace/bug3/verdicts/1-security.json`), finding S1, P1.

- Rule: API10:2023
- File: `src/Aries.Bookings.Persistence/Repositories/BookingRepository.cs` line 66
- What: The assistant's list_my_bookings can pass toDate 9999-12-31; the repository adds a day to it, which throws uncaught, so the turn ends in a 500.
- Why: Only the REST controller refuses a 'to' of 9999-12-31 (BookingsController.cs). The assistant tool reaches the same repository query with no such guard. Model output is untrusted, and tool arguments must get the same 400/422 as a REST call, never a 500. The node's acceptance names this class (extreme dates never 500). Activity and utilisation are guarded for the tool path; bookings is not. An ordinary request such as 'all my future bookings' can trigger it. The guard belongs in Services or the repository, with a test through the assistant.

The packet: `docs/trace/bug3/packet-1.md`. The trail: `docs/trace/bug3/gates.log`.
