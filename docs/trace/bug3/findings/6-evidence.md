# bug3 finding 6 · evidence

Source: review round 1, reviewer verdict FAIL at packet commit d18a45b (`docs/trace/bug3/verdicts/1-reviewer.json`), finding R1, P1.

- Rule: AGENT-3
- File: `src/Aries.Bookings.Api/Assistant/AssistantProposals.cs` line 68
- What: A confirmation whose write throws (a 500, or the request is cancelled) keeps its claim. The status stays Pending, and the UI's retry gets 409 AGENT-3 saying it was confirmed, dismissed or expired.
- Why: Assistant C5.4 says a Pending, unexpired proposal runs, and 409 AGENT-3 is only for one that is not Pending or has expired. IdempotencyFilter.cs:82 frees the key after a failed first request (api-contract C11.7). So the resend with the kept key (web-architecture C5a, after 0/502/503/504) runs again and is refused with untrue words, although nothing was written. Only the Result-failure path closes the proposal (Failed). The exception path leaves it claimed with nothing to show for it. No test covers a write that throws after TryClaim.

The packet: `docs/trace/bug3/packet-1.md`. The trail: `docs/trace/bug3/gates.log`.
