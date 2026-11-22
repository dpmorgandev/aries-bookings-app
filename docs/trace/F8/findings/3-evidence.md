# F8 · finding 3 · evidence

Source: review round 1, `docs/trace/F8/verdicts/1-reviewer.json` (verdict FAIL, head_sha ae76ac80e96711660eced2b75dea1478f985e64f), finding R2, severity P1, rule BOOK-7.

- **File:** `tests/Aries.Bookings.Api.Tests/Bookings/CheckInEndpointTests.cs:54`
- **What (verbatim):** No .NET test pins the C2.8 check-in rows: the titles (Already checked in, Check-in not open yet, Check-in closed, Rule not met, Not allowed), the details with London HH:mm, or the invite 403's verb.
- **Why (verbatim):** This breaks the api-contract C2.8 rows added in this node (David 2026-11-22) and C8.6.1.2. AssertRefused422Async only checks that the detail is not empty. Each_kind_of_BOOK_7_refusal only checks that four details differ. The 403 and 409 tests check status, ruleId and that a title exists. Problem.AssertWords and AssertSingleViolation are not used in any F8 test. A wrong title, a UTC {at}/{opens}/{closes} (no BST case) or a wrong {verb} would all pass. Only the web mocks hold these words.

Packet: `docs/trace/F8/packet-1.md`. Gates g1–g6 passed at 15574dc (gates.log).
