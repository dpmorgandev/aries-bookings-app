# 11 · security · bug2 · review · round 2

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD 1742cbe)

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

Security review round 2 of bug2 from the packet `docs/trace/bug2/packet-2.md` (rule rows, commits, gates.log, the
diff) against `docs/contracts/`. head_sha is 1742cbe8dedc1022441767b86141085282a6247a (the packet commit; the prompt
commit after it touches `docs/trace/` only).

Since round 1 (`verdicts/1-security.json`, PASS) the diff adds: the UiCheck runner (`scripts/e2e.mjs`,
`playwright.config.ts`) writing each run's reports, traces and the API's stdout and stderr to
`artifacts/e2e-runs/<time>/`, with the run folder passed into the Playwright container; a test-only probe and check;
CI uploading `artifacts/e2e-runs` on an e2e failure; a CI workflow test change; and committed evidence under
`docs/trace/bug2/findings/2-evidence/`. In scope: that no secret (the e2e signing key, demo password, database
password, any token) reaches a log that CI uploads or a committed file; that the runner's spawn and shell use takes
no untrusted input; that the committed evidence holds no local path or secret; and that the route changes still keep
every route but `/sign-in` and `/kit` behind `authGuard`. Write your verdict to
`docs/trace/bug2/verdicts/2-security.json` with `head_sha` as above.

## Reply: one JSON object as your agent file says
