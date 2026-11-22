# 25 · security · F8 · review · round 3

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (packet commit 649a643)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

api-contract C3 (auth), C8.6, C8.6.1, C8.6.2 and C9; architecture's layers and C10 (Redaction).

## Task

Security review round 3 of F8 from the packet `docs/trace/F8/packet-3.md` against `docs/contracts/` and your
checklist: OWASP API Security Top 10 (2023) and web security. The code reviewed is the packet commit
649a643337e0bbfdf0ec2a530531a3eaf70ad9c6. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook
requires HEAD).

In scope, besides round 2's scope (`docs/trace/F8/prompts/20-security.md`):
- **The release job's Error log:** it now holds `SecretRedactor.Redact(exception.ToString())` with no exception object
  attached. Check that no configured secret, token or sk- value can reach a log sink.
- **The new test probe values:** the test signing key, the test container's connection string and a run-time sk-
  value. None may be real or committed as a literal secret.
- **The committed trail since round 2:** finding 5, its evidence and prompts 21–25 must hold no machine name, OS user
  name, local path, secret or token.

Round 1 and round 2 P2s are in the Backlog; do not repeat them unless one is P0 or P1. Do not write any machine or
user name you find into the verdict: describe it and give file and line. Write your verdict to
`docs/trace/F8/verdicts/3-security.json`.

## Reply: one JSON object as your agent file says
