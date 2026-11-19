# 01 · web-tester · bug1 · red-web · round 1

Node: bug1 · CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
Worktree: .claude/worktrees/bug1 (HEAD 7fd53d1)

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

Red for bug1. Read `docs/contracts/e2e.md` (C1, C2, C4) and `docs/contracts/testing.md`. The symptom: CI run
44450638491 on main (job `e2e`, `npm run e2e` in `tests/Aries.Bookings.Web.UiCheck`, two workers, projects `1440` and
`390`, one database) failed 10 of 99:

- `admin-users · ready, busy, success, violation, confirm, deactivated · 390`: `toHaveScreenshot` failed, each page 33 px
  taller than its baseline (390×899 against 390×866).
- `admin-resource · busy, success, confirm · 390`: `locator.click` timed out waiting for
  `[data-region="resource-form"]` button `/^Retire Hampstead/`.
- `A11Y-1 · admin-resource · axe` (1440): `locator.click` timed out at the 9-minute test limit.

The orchestrator's reading of CI's failure artefacts (error-context page snapshots), not yet proven: the CI page for
`admin-users · ready · 390` lists a **Grace Owusu** row, the user an admin-users write state adds (one extra row is the
33 px). The CI page for `admin-resource · busy · 390` shows Hampstead already **Retired**, so its Retire button is
gone. So the parity write states (success, confirm, deactivated, retire and the like) change the one seeded database
that every project and worker shares, and what a later screenshot sees depends on which test ran first. Locally the
order happened to hide it; CI's did not.

1. Confirm or refute that reading from `parity.ts`, `support/` (`app.ts`, `fixture.ts`, `suite.ts`), the parity specs
   and `scripts/e2e.mjs`.
2. Write t1: a test tagged `A11Y-1 · ` (e2e C2 naming) that reproduces it deterministically on any machine. For
   example: run an admin-users write state, then the admin-users ready state, in one fixed order on one worker, and
   assert the ready state sees only the seeded users; the same for admin-resource after a retire. It must fail on
   HEAD **for the reported reason** (an extra user row, or Hampstead already retired), and its failure message must
   say so. Put it under `tests/Aries.Bookings.Web.UiCheck/runner/` or beside the parity specs, as fits the suite.
3. Run it with `npx -y -p node@24 npm run e2e -- --ignore-snapshots <its path or a --grep>` and report the exact
   failure lines. Run the whole UiCheck once with `--ignore-snapshots` and report the counts.

Change only `tests/Aries.Bookings.Web.UiCheck/` (never a `*-snapshots/` folder); nothing staged or committed.

## Lessons from earlier features

- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
- F3/3: Run the UiCheck at a gate only as `npm run e2e -- --ignore-snapshots`, never make up an E2E_SHOTS value, and let only QA's explicit `--update-snapshots=missing` write a baseline.
- F3/1: Keep the SPA fallback to client routes only, excluding both /api and any path with a file name (nonfile), and prove with an Api test that a wwwroot .js file is served as JavaScript, not index.html.

## Reply: one JSON object as your agent file says
