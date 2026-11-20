# 10 · reviewer · bug2 · review · round 2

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

Review round 2 of bug2 from the packet `docs/trace/bug2/packet-2.md` (rule rows, the node's DAG entry with its
acceptance, findings, lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
1742cbe8dedc1022441767b86141085282a6247a (the packet commit; the prompt commit after it touches `docs/trace/` only).

Since round 1 (`verdicts/1-reviewer.json`, FAIL on R1, P2s R2-R4) the node answered two findings. bug2/1 (harness):
each UiCheck run now keeps its reports, error contexts, traces and API log in its own folder under
`artifacts/e2e-runs/` (criterion bug2-1.1, a `node --test` check driving the real runner twice with an env-gated
probe), and CI uploads that folder; R2-R4 are answered in the route tests. bug2/2 (test): the CI workflow
architecture test now checks `artifacts/e2e-runs` instead of Playwright's old default folders (bug2-2.1, bug2-2.2).
Check that each round 1 item is answered, that each finding's criteria are met by a test that fails without the
change, and that the runner change keeps `artifacts/test-results/e2e.json` and the exit code as before. Write your
verdict to `docs/trace/bug2/verdicts/2-reviewer.json` with `head_sha` as above.

## Lessons from earlier features

- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/4: Pin any API detail that a signed screen shows word for word in api-contract, and mock the web's unit tests with the API's real problem body, not invented words.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/14: Map the empty ModelState key (an empty or null body) to the root path `$`, count it as a refused body so `request` is dropped, and test 400 keys with a raw empty body and a literal null as well as with objects.
- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.
- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.

## Reply: one JSON object as your agent file says
