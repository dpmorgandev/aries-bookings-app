# 20 · security · F8 · review · round 2

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (packet commit 3ae59f5)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

api-contract C3 (auth), C8.6, C8.6.1, C8.6.2 and C9; architecture's layers.

## Task

Security review round 2 of F8 from the packet `docs/trace/F8/packet-2.md` against `docs/contracts/` and your
checklist: OWASP API Security Top 10 (2023) and web security. The code reviewed is the packet commit
3ae59f5eb167c01b83072e970cdb178755050a4f. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook
requires HEAD).

In scope, besides round 1's scope (`docs/trace/F8/prompts/13-security.md`):
- **The release job's new per-run catch:** the Error log must carry no connection string, key, token or personal
  data, and a failed run must gain no wider reach.
- **The invite read's new order:** a Block is 404 for every caller, and another member's booking is still 403 BOOK-4,
  so no booking leaks.
- **The new test harness and Postman requests:** no secret, token or real password.
- **The committed trail:** prompts, gates.log, packet, findings 2–4 and their evidence must hold no machine name, OS
  user name, local path, secret or token.

Round 1's S1 and S2 are in the Backlog; do not repeat them unless one is P0 or P1. Do not write any machine or user
name you find into the verdict: describe it and give file and line. Write your verdict to
`docs/trace/F8/verdicts/2-security.json`.

## Reply: one JSON object as your agent file says
