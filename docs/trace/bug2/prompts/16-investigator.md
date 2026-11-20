# 16 · investigator · bug2 · fail-1 finding 4 · round 2

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD 7e05399)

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

FAIL-1 for bug2, finding 4, investigation round 2. Your round 1 finding (`docs/trace/bug2/findings/4.json`, kind
test) said the `/api` path stalled while static files were served. The orchestrator unpacked both traces: see the new
section "Trace network timings" in `docs/trace/bug2/findings/4-evidence.md`. `main-*.js` and `styles-*.css`, served
by the same API process from wwwroot, waited 10 to 20 s for a first byte in steps of about 10 s, from 00:20:52.3,
and then the font and `GET /api/demo-accounts` never got a response. So the whole API process stopped answering both
workers for at least 30 s while 183 other tests passed around it. The text of each trace is at
`artifacts/bug2-evidence/4-raw/**/trace-text/` (`*.trace`, `*.network`) if you need more.

Re-decide the root cause with this evidence. Look at what in this repo can stall a whole Kestrel process for about
10 s steps: `scripts/e2e.mjs` (bug2-1.1 changed it at 9c06c32 to pipe the API's stdout and stderr, echo them, and write
them to files; check whether a full or unread pipe can block the API's console logger and so its request threads),
`playwright.config.ts` (workers), the API's start-up and logging (`src/Aries.Bookings.Api/Program.cs`, `appsettings*.json`),
static file and SPA fallback middleware, thread pool use (sync over async, `.Result`, `.Wait()`), and the e2e
environment settings. Say whether the stall started only after 9c06c32 (bug2/1's 22:26 stalls were at 0df322a..11625b7,
before it; the F4 kit run's stalls were earlier still). Name the kind (code, test, environment, harness). If it is the
machine (for example an antivirus scanning the published files), say what evidence would show that and what the
cheapest check is. Update `findings/4.json`: same `k`, new `root_cause`, `root_cause_kind`, `proposed_fix` and
`acceptance` as the evidence supports, and keep only what this evidence proves.

## Reply: one JSON object as your agent file says
