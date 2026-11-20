# 19 · web-tester · F11 · green · round 5 (finding F11/2)

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 6d97d0f)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

Criteria F11-2.1 and F11-2.2 of finding F11/2 (`docs/trace/F11/findings/2.json`), now failing tests at 6d97d0f.

## Task

Fix for F11/2 (layer `tests`, so the tester makes its own red pass). Make pass without changing either test file:

- `runner/sign-in-hold.spec.ts` (F11-2.1): in `support/app.ts`, `signInThroughPicker` gives `goto('/sign-in')` and
  the wait for the demo-picker button each a limit of about 10 s. Past it, throw one error naming the role, the page
  URL and each same-origin request still waiting, with its path and seconds waited (track the sign-in page's
  request / requestfinished / requestfailed events, as your red notes said). Keep the F3/2 session wait (`app.ts:40`)
  as it is. No raised test timeout, no retries, no flaky marks.
- `scripts/e2e-probe.test.mjs` (F11-2.2): `scripts/e2e.mjs` starts a small loopback HTTP server of its own, probes it
  and the API's `/health` every 500 ms from the first 200 until the API stops, and writes `probe.log` in the run's
  folder in the line format your red notes fixed; on a failed run it prints each target's longest gap with its UTC
  start. Nothing secret in any line. Stop the server and the probe on every exit path.

Only UiCheck files (no package, no production code). Then run, under `npx -y -p node@24`: both tests alone, then
`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck` (report counts; the new probe.log must
appear in its run folder), and `node --test scripts/` there. Nothing staged or committed.

## Lessons from earlier features

- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.

## Reply: one JSON object as your agent file says
