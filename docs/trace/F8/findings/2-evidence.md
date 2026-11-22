# F8 · finding 2 · evidence

Source: review round 1, `docs/trace/F8/verdicts/1-reviewer.json` (verdict FAIL, head_sha ae76ac80e96711660eced2b75dea1478f985e64f), finding R1, severity P1, rule BOOK-7.

- **File:** `src/Aries.Bookings.Api/Background/BookingReleaseService.cs:18`
- **What (verbatim):** Any exception in a release run escapes ExecuteAsync. The default StopHost then stops the whole API, and the job never runs again. No test covers this.
- **Why (verbatim):** api-contract C8.6.1.3 says the job runs once a minute and each run decides again. No HostOptions are set, so BackgroundServiceExceptionBehavior is StopHost, and one transient failure (a dropped DB connection, a save error that is not a concurrency error) stops the host. No test covers a run that throws, the stale-xmin branch of BookingAttendance.ReleaseDueAsync (TrySaveReleasesAsync returning false) or the warning log. That failure path has no failing-path test (review-checklist 1).

Packet: `docs/trace/F8/packet-1.md`. Gates g1–g6 passed at 15574dc (gates.log).
