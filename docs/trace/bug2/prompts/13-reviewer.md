# 13 · reviewer · bug2 · review · round 3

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

Review round 3 of bug2 from the packet `docs/trace/bug2/packet-3.md` (rule rows, the node's DAG entry with its
acceptance, findings, lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
3a300f70e8686c110fda7060f88c8ffce2e86540 (the packet commit; the prompt commit after it touches `docs/trace/` only).

Since round 2 (`verdicts/2-reviewer.json` PASS with P2 R1-R2; `verdicts/2-security.json` FAIL S1) the node answered
finding bug2/3: the machine name and OS user name in committed evidence were replaced in HEAD (bug2-3.1), the
unpushed branch history was rewritten on David's option B (`docs/trace/bug2/rewrite-20261119.md` maps old commit IDs
to new; IDs cited earlier in the trail are the old ones), and harness evidence-redaction (main, synced in at 5adf411)
changed FAIL-1 step 1 (bug2-3.2, untestable). Check that bug2-3.1 holds at HEAD, that the rewrite note is accurate
against the commits in the packet, and that nothing else in the diff changed since round 2 beyond the fix, the note,
the sync and the trail. Round 2's P2s R1-R2 are carried, not required. Write your verdict to
`docs/trace/bug2/verdicts/3-reviewer.json` with `head_sha` as above.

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
