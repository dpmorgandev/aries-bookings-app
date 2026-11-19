# 14 · security · bug2 · review · round 3

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD 3a300f7)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

bug2 fixes USER-2's route rule (web-architecture C5: `/sign-in` is public, every other route has `authGuard`).

## Acceptance

- t1: a failing test reproduces the symptom, tagged Rule USER-2
- Given a signed-out visitor, When they open /, Then authGuard sends them to /sign-in (with returnUrl) and the
  not-found screen is not shown

## Task

Security review round 3 of bug2 from the packet `docs/trace/bug2/packet-3.md` (rule rows, commits, gates.log, the
diff) against `docs/contracts/`. head_sha is 3a300f70e8686c110fda7060f88c8ffce2e86540 (the packet commit; the prompt
commit after it touches `docs/trace/` only).

Round 2 (`verdicts/2-security.json`) failed on S1: the machine name and OS user name were in committed evidence
(`findings/2-evidence/Aries.Bookings.Architecture.Tests.xml`, `packet-2.md`). Since then: those values were replaced
with `<machine>` and `<user>` in HEAD, and the unpushed branch history was rewritten so no bug2 commit holds them
(`docs/trace/bug2/rewrite-20261119.md`). Check that S1 is answered: no committed file in the diff, the packet or the
trail holds a machine name, an OS user name, a local path, a secret or a token. Re-check round 2's other scope (CI
upload logs, the runner's spawn and shell use, routes behind `authGuard`) only where the diff changed since round 2.
Do not write any machine or user name you find into the verdict: describe it and give file and line. Write your
verdict to `docs/trace/bug2/verdicts/3-security.json` with `head_sha` as above.

## Reply: one JSON object as your agent file says
