# 04 · security · bug2 · review · round 1

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD 28d2967)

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

Security review round 1 of bug2 from the packet `docs/trace/bug2/packet-1.md` (rule rows, commits, gates.log, the
diff) against `docs/contracts/`. head_sha is 28d2967fddfd79ad24b4de3f9bca309960092522 (the packet commit; the prompt
commit after it touches `docs/trace/` only).

bug2 changes the Angular route table so `/` redirects to the guarded home instead of falling to the unguarded
not-found route, plus two tests. In scope: that every route but `/sign-in` and `/kit` stays behind `authGuard` and the
admin routes behind `roleGuard`, that the redirect and the sign-in page's `returnUrl` handling cannot become an open
redirect, and that nothing in the diff exposes a secret, a token or a local path. Write your verdict to
`docs/trace/bug2/verdicts/1-security.json` with `head_sha` as above.

## Reply: one JSON object as your agent file says
