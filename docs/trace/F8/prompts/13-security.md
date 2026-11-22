# 13 · security · F8 · review · round 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (packet commit 5e018e3)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

api-contract C3 (auth), C8.6, C8.6.1, C8.6.2 and C9; architecture's layers.

## Task

Security review round 1 of F8 from the packet `docs/trace/F8/packet-1.md` against `docs/contracts/` and your
checklist: OWASP API Security Top 10 (2023) and web security. The code reviewed is the packet commit
5e018e39b68b9a9b95630c59cfcf43ccd37d1cd7. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook
requires HEAD).

In scope: object-level authorisation on check-in (owner only; an admin who is neither is refused) and on the invite
(owner or admin; a Block is 404); the background job acting as `Actor.System` with no user and no extra reach; the
`.ics` body built from stored text (injection of extra calendar properties through a title or location: escaping,
line folding, no raw CR or LF); the `Content-Disposition` filename built only from the id; the web saving the
downloaded text (no HTML injected, the bearer token only on the app's own API); the wire hiding a released row's
cancellation fields; and the committed trail (prompts, gates.log, packet, finding evidence): no machine name, OS
user name, local path, secret or token. Do not write any machine or user name you find into the verdict: describe
it and give file and line. Write your verdict to `docs/trace/F8/verdicts/1-security.json`.

## Reply: one JSON object as your agent file says
