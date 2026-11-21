# 21 · investigator · F6 · fail-1 · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 84ef89c)

## Rules

The rule rows are those of `docs/trace/F6/prompts/09-web-tester.md` § Rules (UTIL-1, UTIL-2, AUDIT-2, API-4; touched
CON-9, CON-10), unchanged.

## Acceptance

Unchanged from 01.

## Task

Finding F6/6, from blind review round 1 (head_sha 9559eb4). Evidence: `docs/trace/F6/findings/6-evidence.md` (row
k 6) and security S1 in `docs/trace/F6/verdicts/1-security.json`: formatIfInstant
(`src/Aries.Bookings.Web/src/app/core/time/london-time.ts:113`, added for F6/2) formats any instant-shaped text, so
free text such as a Member's title `9999-99-99T99:99Z` reaching an activity entry's changes would make Intl throw
while the activity page renders.

Confirm or correct it by reading the code (which values reach valueWords and formatIfInstant, what the API writes
into `changes`, whether such text can be stored through any route), say whether it is the code or the contract, and
return one finding. Do not cover reviewer R1 or R2; those are F6/7 and F6/8. Earlier findings and their keys:
`docs/trace/F6/findings/1.json` to `5.json`.

## Lessons from earlier features

- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.

## Reply: one JSON object as your agent file says
