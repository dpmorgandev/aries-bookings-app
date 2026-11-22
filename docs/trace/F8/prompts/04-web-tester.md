# 04 · web-tester · F8 · red-web · round 1 · after David's rulings on your two requests

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 3b9f505, plus the uncommitted ruling line in requirements.md)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

- `docs/contracts/api-contract.md` C2.8 now has the check-in rows (409 BOOK-7 twice, 422 BOOK-7 too early, too
  late, a car, not Confirmed, 403 BOOK-4 another user's check-in) and the 403 BOOK-4 `{verb}` `download the invite
  for` (3b9f505). Web tests mock only these words.
- David ruled "Data decides": the my-bookings check-in region shows on every row that qualifies (owner, Confirmed
  room booking, inside the window) in every state, the signed cancelled state included; booking calendar-invite
  shows on every loaded Booking page (ready, busy, confirm, clash, success, pending, violation) and never for a
  Block, cancelled, released, loading, error or forbidden.

## Task

Bring your committed red work (052223c) in line with both, nothing else:

- Move the check-in problem bodies in `src/testing/f8-check-in.ts` to the C2.8 words, into
  `pinned-problems.ts` beside the other pinned rows, and assert the screen shows those words exactly with BOOK-7.
- Add presence tests per the ruling: on my-bookings cancelled, 838's check-in shows; on booking, the invite link
  shows in busy, confirm, clash, success, pending and violation (one Vitest each, or a table test), and stays absent
  for Block, cancelled, released, loading, error and forbidden. Parity specs: assert the region in the states their
  parity tests already reach; add no new parity state and write no baseline.
- Keep every other test as it is. `npm run build` and `npm run lint` exit 0; each new rule spec fails on HEAD.
  Do not run the UiCheck e2e. Nothing staged or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.

## Reply: one JSON object as your agent file says
