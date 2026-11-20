# 05 · investigator · bug2 · fail-1 finding 1 · round 1

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD c5f4e67)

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

FAIL-1 for bug2, finding 1. Evidence: `docs/trace/bug2/findings/1-evidence.md`. Also read `docs/trace/bug2/gates.log`,
`docs/trace/bug2/verdicts/1-reviewer.json` (R1), the prompts in `docs/trace/bug2/prompts/`, and the logs the evidence
names (`artifacts/bug2-g4-rerun.log`, `artifacts/bug2-evidence/e2e-run1.log`, `e2e-run2.log`).

After green at 11625b7, gate g4's full UiCheck run had two 30 s test timeouts at 1440: 'BOOK-1 · book · Thames
24/11/2026 14:00–15:00 … is refused by the API with 409 …' (parity/book.spec.ts:123) and 'booking · ready · 1440'.
Neither test opens `/`. The orchestrator re-ran without FAIL-1 and overwrote that run's raw log. Four later runs at
the same HEAD passed. A similar pair of 30 s timeouts happened in F4 (admin-resource · busy · 390,
admin-resources · ready · 390).

Find the root cause from the evidence and the code (`tests/Aries.Bookings.Web.UiCheck/` config, support files and
the two specs; `docs/contracts/e2e.md`, `docs/contracts/testing.md`). Decide whether it is environment (machine load
or timing outside the code), test (a wait or timeout in the suite that is too tight or races), code (bug2's
change or the app), or brief/harness (the orchestrator's gate handling, which is R1's point). If more than one, name
the main one and put the second in notes. Earlier root_cause_keys in this repo you can check for repeats:
`grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as your agent file says.

## Reply: one JSON object as your agent file says
