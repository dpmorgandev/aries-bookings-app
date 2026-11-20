# 24 · web-tester · F11 · refactor · round 6 (review round 3 P2s R2, R3)

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD b9af3e2)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

Unchanged. Every test that passes now still passes, with the same assertions. This is a refactor: no test is
weakened, removed or renamed.

## Task

Review round 3's two P2s (`docs/trace/F11/verdicts/3-reviewer.json`), as `docs/trace/F11/findings/5.json`'s notes
describe:

1. **R2, `runner/sign-in-hold.spec.ts`.** After a856137 the held request is left paused, so the sink is dead code. Drop
   the unused `sinkOrigin` parameter of `serveStandIn`, `openSink` and its call, and its release in `restore`.
   Rewrite the comments that still describe a sink (around :14-15 and :113-114) to say the held request is left
   paused and never answered. Fix :9's cite of `support/app.ts:44` to the context close's current line.
2. **R3, `scripts/e2e-probe.test.mjs` and `scripts/e2e.mjs`.** The probe test's two nested runs go through
   `e2e.mjs:218-221`, which copies their 1-2 test report over `artifacts/test-results/e2e.json`, the file g4, g5 and
   QA read. Give `e2e.mjs` a way to send that copy elsewhere (e.g. an environment variable naming the latest-report
   path, default unchanged), and have the probe test set it to a temp location, so its runs never touch
   `artifacts/test-results/e2e.json`. Keep the bug2-1.1 evidence test passing.

Then, under `npx -y -p node@24`, in `tests/Aries.Bookings.Web.UiCheck`: `npx playwright test
runner/sign-in-hold.spec.ts --project=1440` (3/3), and `E2E_SKIP_BUILD=1 node --test --test-concurrency=1
"scripts/*.test.mjs"` (3/3). Show that `artifacts/test-results/e2e.json`'s mtime and size are unchanged by the scripts
run. Only UiCheck files change. Nothing staged or committed.

## Lessons from earlier features

- F11/5: When a node changes tokens.css, kit CSS or the fonts after D3, the orchestrator itself installs .claude/scripts/design from its lockfile and runs audit-kit.mjs and then audit-screens.mjs --shots over every screen as a gate; an audit that could not run is a FAIL, never exit 0.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.

## Reply: one JSON object as your agent file says
