# 18 · web-tester · F11 · red · round 5 (finding F11/2)

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 6b5a2a1)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/2
(`docs/trace/F11/findings/2.json`, kind `environment`, layer `tests`). David ruled yes on F11-2.2 (2026-11-20), so
both testable criteria now apply; F11-2.3 (host) was run and recorded in gates.log, not in this round.

- F11-2.1 (tightens USER-2): given a UiCheck worker not yet signed in as Admin, and a sign-in context whose GET
  /api/demo-accounts goes to a sink that never answers (as `hold()` does); in a second case the held request is the
  main bundle `main-*.js`. When `signedInAs(page, 'Admin')` runs, `signInThroughPicker` opens /sign-in and waits for
  'Sign in as Admin'. Then it fails within 12 s, with one error naming Admin, the /sign-in URL and the held request's
  path as sent with no answer after about 10 s (`/api/demo-accounts`, then `/main-*.js`); never 'Test timeout of
  30000ms exceeded' or 'browserContext.close: Target page, context or browser has been closed'.
- F11-2.2 (adds to USER-2): given `npm run e2e -- --ignore-snapshots` against the seeded app on the local Docker
  Postgres path; when the run ends, passed or failed, and `artifacts/e2e-runs/<UTC timestamp>/` is read; then it holds
  `probe.log`, whose lines run from the first 200 from /health until the API stops, at most about 500 ms apart, for
  two targets: the API's GET /health and a loopback HTTP server that `e2e.mjs` started itself. Each line has a UTC
  time, the target, a status or 'no answer', and the elapsed ms. No line holds a token, the seed password, the signing
  key or a connection string. When a test failed, the console names each target's longest gap with its UTC start.

## Task

Red for F11/2. Write each criterion as a failing test named `USER-2 · …` in the UiCheck project (for 2.1, e.g. a
journey or support test that drives `signedInAs` with a held route; for 2.2, a test that runs or reads what
`scripts/e2e.mjs` writes, e.g. a `node --test` file over its probe module, or the run-folder check, your choice, said
in notes). The proposed fix in the finding names `scripts/e2e.mjs` (probe.log) and `support/app.ts`
(`signInThroughPicker` limits); leave both unchanged this step except throwing stubs if a test needs a name to
exist. Keep the F3/2 session wait (`app.ts:40`) as it is. Do not raise the test timeout, add retries or mark tests
flaky. Run the new tests alone and say how each fails at HEAD. Only UiCheck test files change; no package, no
production code. Run npm as `npx -y -p node@24 npm …`. Nothing staged or committed.

## Lessons from earlier features

- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.

## Reply: one JSON object as your agent file says
