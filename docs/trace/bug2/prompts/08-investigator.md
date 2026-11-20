# 08 · investigator · bug2 · fail-1 finding 2 · round 1

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD e8c02e1)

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

FAIL-1 for bug2, finding 2. Evidence: `docs/trace/bug2/findings/2-evidence.md` and the copied run output in
`docs/trace/bug2/findings/2-evidence/`. Also read `docs/trace/bug2/gates.log`, `docs/trace/bug2/findings/1.json`
(finding 1 and its criterion bug2-1.1), the prompts in `docs/trace/bug2/prompts/` (07's reply raised the CI request),
`.github/workflows/ci.yml`, `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs`, and the contracts that test
cites (`docs/contracts/e2e.md`, `docs/contracts/testing.md`, `docs/contracts/deployment.md`).

At b9916d1, g2's 'CiWorkflowTests.E2e_job_uploads_the_test_results_and_html_report_on_failure' fails. It asserts
the e2e job uploads `tests/Aries.Bookings.Web.UiCheck/test-results` and `.../playwright-report`. b9916d1 changed that
upload to `artifacts/e2e-runs`, because the bug2-1.1 runner change (9c06c32) now writes Playwright's output there.

Decide the root cause kind. Is it test (the architecture test should follow the new paths, as F4/3's lesson says),
spec (a contract names the old paths, so it needs a SPEC FIX for David first), or brief (the orchestrator applied
the request without naming the test that pins the file)? If a contract names those paths, quote it and give the new
wording. Say which role may change the test file: it exists on main and is protected for every agent role. Write the
finding JSON as your agent file says.

## Reply: one JSON object as your agent file says
