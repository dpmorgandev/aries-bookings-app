# 16 · investigator · F8 · fail-1 · round 1 · finding 4

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 711bfd2)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

One finding JSON for finding 4 (`docs/trace/F8/findings/4.json`), with the root cause from the evidence, its kind,
its key, the fix in words and Given/When/Then criteria.

## Task

Review round 1 FAILed on packet commit 5e018e3 (code at 15574dc). Evidence: `docs/trace/F8/findings/4-evidence.md`
(the reviewer's finding verbatim) and `docs/trace/F8/verdicts/1-reviewer.json`. Prompts so far:
`docs/trace/F8/prompts/`. Findings 2, 3 and 4 are investigated separately; judge only this one.

Finding R3 (P1): a member who is not a Block's maker asking for its invite gets 403 BOOK-4 instead of 404, because
`BookingAttendance`'s invite read checks ownership (`ReadAsync`) before the Block check; only the Block's admin is
tested (`CalendarInviteEndpointTests.A_block_has_no_invite_404`). Confirm from the code, api-contract C8.6.2.3 and
architecture C4's 404-before-403 order. Note security's view (verdicts/1-security.json) that the 403 leaks nothing
the GET route doesn't; decide whether the contract or the code is wrong, and give criteria for each caller (member,
other admin, the Block's admin).

Earlier findings with related keys, to compare: F4's `block-change-unspecified-put-reaches-db-check` and F6's
`f6-web-admin-bookings-block-row-ignores-kind-and-instant-regex-outside-core-time` (Block handled per kind).

## Lessons from earlier features

- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.

## Reply: one JSON object as your agent file says
