# F8 · finding 5 · evidence

Source: review round 2, `docs/trace/F8/verdicts/2-reviewer.json` (verdict FAIL, head_sha 73ea768e3fbbdee8eb5ef8cddec625c277e95bdd), finding R1, severity P1, rule BOOK-7. Security round 2 raised the same point as P2 (`docs/trace/F8/verdicts/2-security.json` S1).

- **File:** `src/Aries.Bookings.Api/Background/BookingReleaseService.cs:36`
- **What (verbatim):** The per-run catch passes the raw exception to LogError without SecretRedactor, so any sink prints the driver's message unredacted. The F8-2.2 secret check reads only the fixed template.
- **Why (verbatim):** architecture C10 (Redaction) says no code logs a raw SDK exception message, and UnexpectedExceptionHandler.cs:24 redacts exception.ToString() before logging. A failed release run will be an Npgsql or EF Core exception, and this is the first code path that logs one raw. Finding F8/2's proposed_fix asked for '(architecture redaction)'. The test at ReleaseRunFailureTests.cs:131-134 checks error.Message, which is the constant template and cannot hold a secret, so 'nothing secret' is checked vacuously. CapturedLogEntry.Exception and CapturingLoggerProvider.Lines (which include the exception text) are never checked for secrets. F8-2.2's wording 'carrying the thrown exception' pulls against C10; the investigator should settle which one the test pins.
- **Security S1 (verbatim):** The per-run catch logs the raw exception at Error with no SecretRedactor, and the test checks only the message, not the exception text. Architecture C10 and C15 want no secret or raw exception text logged, redacted by SecretRedactor. A DB exception with Detail could carry row values. Hardening only: none of the data the run touches is secret.

Packet: `docs/trace/F8/packet-2.md`. Gates g1–g6 passed at 7a448de (gates.log). Related: finding F8/2 (its criterion F8-2.2 and proposed_fix).
