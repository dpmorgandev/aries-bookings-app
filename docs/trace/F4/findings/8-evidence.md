# F4 finding 8 · evidence

Source: verdict (review round 1). Reviewer: `docs/trace/F4/verdicts/1-reviewer.json`, verdict **FAIL**. Security:
`docs/trace/F4/verdicts/1-security.json`, verdict PASS (P2s S1–S3 only). Both at head_sha
4b1996bc38b0a53a15aaace9e4360d567c5be2b6; the code reviewed is b0517c9 (later commits touch docs/trace only).

The failing finding, verbatim:

> R1 · BOOK-5 · P1 · src/Aries.Bookings.Domain/Bookings/Booking.cs:201
> what: Booking.Change accepts a Block. An admin PUT /api/bookings/{blockId} (attendees required, >= 1) writes
> attendees onto a Block row, ck_bookings_block refuses it (23514) and the API answers 500.
> why: api-contract C2.7 and C4 keep 500 for the unexpected; a refused request is a 4xx with a ruleId.
> Architecture says expected outcomes are Results, not exceptions. data-model C6 forbids attendees on a block.
> UnitOfWork maps only 23505 and 23P01, so the 23514 surfaces as a 500. The UI can reach it: booking.html:131 shows
> the change form whenever isActive(), and isActive() is true for state 'block' (booking.ts:101).
> BookingService.ChangeAsync (line 84) and no Domain, Services or Api test ever changes a block.

The reviewer's P2s R2–R10 are in the same verdict file. R9 (UX-2: while one BOOK-9 alternative is booking, the other
alternative cards stay enabled, so one refusal can produce two bookings) and R4 (RES-2: the retire preview's
`from` = today includes bookings that already started today, which affectedBookings leaves out) touch rule
behaviour; the rest are tests, names, mapping and a trailer.
