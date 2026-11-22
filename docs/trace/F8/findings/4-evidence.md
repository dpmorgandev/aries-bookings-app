# F8 · finding 4 · evidence

Source: review round 1, `docs/trace/F8/verdicts/1-reviewer.json` (verdict FAIL, head_sha ae76ac80e96711660eced2b75dea1478f985e64f), finding R3, severity P1, rule BOOK-8.

- **File:** `src/Aries.Bookings.Services/BookingAttendance.cs:85`
- **What (verbatim):** A member asking for a block's invite gets 403 BOOK-4 ('belongs to someone else') instead of 404. ReadAsync's ownership check runs before the block check. Only the admin who made the block is tested.
- **Why (verbatim):** api-contract C8.6.2.3 says a Block is 404 because it has no invitee. architecture C4 puts 404 before 403 ownership. Lesson F4/8 asks for each route to be answered and tested for each kind. CalendarInviteEndpointTests.A_block_has_no_invite_404 signs in only as the block's admin, so the member path is never exercised.

Packet: `docs/trace/F8/packet-1.md`. Gates g1–g6 passed at 15574dc (gates.log).
