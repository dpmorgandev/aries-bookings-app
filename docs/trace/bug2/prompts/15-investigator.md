# 15 · investigator · bug2 · fail-1 finding 4 · round 1

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD 354e424)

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

FAIL-1 for bug2, finding 4. Evidence: `docs/trace/bug2/findings/4-evidence.md` and the text copy in
`docs/trace/bug2/findings/4-evidence/` (e2e.log, both error-context.md, the API logs). The raw run, with both
`trace.zip` files and the Playwright JSON and HTML reports, is at `artifacts/bug2-evidence/4-raw/` and
`artifacts/e2e-runs/2026-11-20T00-18-37-572Z/`: read the traces' text parts if you can (network and action logs),
and say what you could and could not read. Earlier findings: `docs/trace/bug2/findings/1.json` (whose g4 run had two
unproven 30 s stalls) and `2.json`, `3.json`, with their `root_cause_key`s; `docs/trace/*/findings/*.json` for any other
e2e stall. Also read `tests/Aries.Bookings.Web.UiCheck/support/app.ts`, the two journeys
(`journeys/admin-block.spec.ts`, `journeys/admin-resource-save.spec.ts`), `playwright.config.ts`, `scripts/e2e.mjs`,
the sign-in page's demo-accounts load in `src/Aries.Bookings.Web`, the API's demo-accounts endpoint and its
rate limiting, and `docs/contracts/e2e.md`.

Two journeys started 11 ms apart on different workers, both stalled for the full 30 s on the sign-in page with
"Loading the demo accounts", and the other 183 passed; code is unchanged from a 185/185 run. Find why the
demo-accounts request was not answered (for example a rate limit or concurrency cap shared by parallel workers, a
connection pool, the run's database, or the test harness), and whether it is the same cause as bug2/1's stalls.
Decide the kind (code, test, environment, harness, spec). If you cannot prove a cause from this evidence, say so,
and propose the cheapest change that would capture the missing evidence next time. Write the finding JSON as your
agent file says.

## Reply: one JSON object as your agent file says
