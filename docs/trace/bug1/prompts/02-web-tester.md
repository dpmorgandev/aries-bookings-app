# 02 · web-tester · bug1 · green-web · round 1

Node: bug1 · CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
Worktree: .claude/worktrees/bug1 (HEAD e1e54e9)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- t1: a failing test reproduces the symptom, tagged Rule A11Y-1.
- Given the UiCheck run in CI's setup (app and browser in one Linux container, E2E_DATABASE to a postgres:17 service),
  When npm run e2e runs against the committed baselines, Then all its tests pass, admin-users at 390 matches its
  baselines and the admin-resource clicks complete.
- Given the e2e job in the CI run on main, When the bug1 merge is pushed, Then it ends green.

## Task

Green for bug1. The fix lives in `tests/Aries.Bookings.Web.UiCheck/`, which only your role may write, so you make it.
t1 (e1e54e9) is the two serial pairs at the end of `parity/admin-users.spec.ts` and `parity/admin-resource.spec.ts`:
on HEAD the read tests fail because a busy state's write, held by `support/app.ts` `hold()`, reaches the shared
database when it is let go.

Make a busy state's held write unable to change the shared database, so that every later test reads the seed, keeping
e2e C1 as it is (one server, one fresh database per run) and changing no app code. For example, `hold()` answers the
held request itself when it lets go (fulfil it, or abort it) instead of sending it to the API; or `hold()` keeps the
request away from the API in a way that `page.unrouteAll()` cannot undo. Every busy state must still show its busy
UI exactly as now: its shots and assertions do not change.

If t1 cannot be made to pass without a per-test database reset, an API change or an e2e contract change, do not build
it: say so in your reply with the reason, and change nothing.

Never weaken t1 or any other test. Run t1
(`npx -y -p node@24 npm run e2e -- --ignore-snapshots --grep "held writes and the shared database"`, 4/4), then the
whole UiCheck with `--ignore-snapshots` (report the counts), then once comparing shots
(`npx -y -p node@24 npm run e2e`, no snapshot update), and report the counts. Change only
`tests/Aries.Bookings.Web.UiCheck/` (never a `*-snapshots/` folder); nothing staged or committed.

## Lessons from earlier features

- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/3: Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.

## Reply: one JSON object as your agent file says
