# 03 · reviewer · bug1 · review · round 1

Node: bug1 · CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
Worktree: .claude/worktrees/bug1 (HEAD 3931485)
head_sha: 393148556b9d9cc9321779e6f05337d5f5092c8c (code HEAD; the packet and prompt commit after it touches docs/trace only)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

bug1 has no rules of its own; it touches and fixes A11Y-1 through the UI check that checks it.

## Acceptance

- t1: a failing test reproduces the symptom, tagged Rule A11Y-1.
- Given the UiCheck run in CI's setup (app and browser in one Linux container, E2E_DATABASE to a postgres:17 service),
  When npm run e2e runs against the committed baselines, Then all its tests pass, admin-users at 390 matches its
  baselines and the admin-resource clicks complete.
- Given the e2e job in the CI run on main, When the bug1 merge is pushed, Then it ends green.

## Task

Review round 1 of bug1 from the packet `docs/trace/bug1/packet-1.md` (diff, commits with trailers, gates.log, rule
rows, lessons) against `docs/contracts/` (e2e C1, C2, C4; testing). The symptom is CI run 44450638491 on main: a busy
state's write, held by `support/app.ts` `hold()`, reached the one shared e2e database when its page closed, so later
tests saw an extra user and Hampstead already retired. t1 is the red commit e1e54e9; the fix is 5cbc083. In a bug
node the fix to test support is the tester's scope, so the green commit is by web-tester. Acceptance line 2's
comparison against the committed baselines is a QA run, and line 3 is the CI run after the merge; neither is in this
diff. Write your verdict to `docs/trace/bug1/verdicts/1-reviewer.json` with `head_sha` as above.

## Lessons from earlier features

- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/3: Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.

## Reply: one JSON object as your agent file says
