# Review packet 4 · F11 · App shell

HEAD 321b827f90997dbe28b49673e7e6f6d76cb053e2 · main 3213c73 · merge-base 3213c73

## Rule rows


| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
`app/shell/`, as ruled on finding F4/6. Contracts: design-system C7 and C10 (landmarks), web-architecture C3
(`shell/`), C5 (nav by role), C6 (sign-out), screens C3 composition, and the `app-shell` snippets in
`docs/design/screens/_preamble.md` (member and admin; main ids `main-member` / `main-admin`).

## Acceptance (the node's, from the DAG)

```yaml
- id: F11
  title: App shell
  kind: feature
  owner: loop
  depends_on: [F4]
  rules: []
  cuttable: []
  touches: [A11Y-1, USER-2]
  fixes: []
  design: false
  screens: [find, book, my-bookings, booking, admin-users, admin-resources, admin-resource, not-found]
  regions_in_scope: [page-header]
  gates: []
  release: false
  parallel_safe: false
  migrations: false
  budget: 1.5h
  status: in_progress
  attempts: 5
  signed_off: null
  cut: []
  acceptance: ['Given the seeded e2e app signed in as Sam (Member) with GET /api/bookings held, When /bookings is in its
      loading state and one Tab is pressed from the top at 1440 and 390, Then "Skip to main content" has focus with a solid
      outline of at least 2 px, and every my-bookings axe state returns [] (F4-6.1)', 'Given Sam on /bookings and Priya
      (Admin) on /admin/resources at 1440, When each page has loaded, Then there is exactly one main landmark holding every
      data-region, one header with a nav named Primary whose links are exactly Find, My bookings, Activity for Sam and Find,
      My bookings, All bookings, Resources, Users, Utilisation, Activity for Priya, aria-current="page" on the current one,
      "Sam Okafor · Member" or "Priya Shah · Admin", and a Sign out button; axe reports no landmark-* violation (F4-6.2)',
    'Given Sam on /bookings ready at 390, When Tab focuses the skip link and Enter is pressed, Then focus moves to the
      shell''s main and the next Tab reaches the first focusable element in the booking-list region, not a nav link
      (F4-6.3)', 'Given Sam on /bookings, When he clicks Sign out and then opens /bookings, Then sessionStorage holds no
      session, he lands on /sign-in with no shell drawn, and /bookings redirects to /sign-in?returnUrl=%2Fbookings with no
      GET /api/bookings sent (F4-6.4)', 'Given the shell built and David''s baseline rulings for each changed screen, When
      the e2e suite runs with baselines, Then every A11Y-1 axe test (sign-in, find, book, my-bookings, booking,
      admin-users, admin-resources, admin-resource, not-found) returns [], every first Tab on a signed-in screen focuses
      "Skip to main content", and test-ratchet passes (F4-6.5)', 'Given /sign-in and /kit, When opened, Then no shell is
      drawn']
```

## Findings in this node

- F11/1 · code · fixed · book-loading-header-has-no-resource-until-held-read-answers · criteria F11-1.1 (tightens), F11-1.2 (tightens) · docs/trace/F11/findings/1.json
- F11/2 · environment · fixed · e2e-host-cross-process-stall-on-10s-grid-not-api-code · criteria F11-2.1 (tightens), F11-2.2 (adds), F11-2.3 (tightens) · docs/trace/F11/findings/2.json
- F11/3 · test · fixed · journey-reach-counts-shared-list-against-seed-total-on-shared-db · criteria F11-3.1 (tightens), F11-3.2 (tightens), F11-3.3 (tightens) · docs/trace/F11/findings/3.json
- F11/4 · brief · fixed · brief-kept-s-page-frame-on-screen-root-inside-shell-main · criteria F11-4.1 (tightens), F11-4.2 (tightens) · docs/trace/F11/findings/4.json
- F11/5 · harness · fixed · kit-css-change-in-feature-loop-has-no-design-audit-gate · criteria F11-5.1 (tightens) · docs/trace/F11/findings/5.json

## Lessons from earlier features

- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
- bug2/5: When an e2e stall spans several processes, line up the response Date headers and teardown times across them before blaming the API, and keep a probe of the host's loopback path in every run folder.
- bug2/3: Before committing copied run output, replace the machine name and OS user name (for example xunit's computer= and user=) as well as path prefixes; the privacy scan is not the definition of private.
- bug2/2: When a change moves a file or output path, grep tests/ for the old path and name each test that checks it in the same brief and REQUEST, as a protected-file request if main already has that test.
- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.

## Commits

```text
321b827 build(F11): g1-g6 pass at 6d62080 (e2e 203/203); gD stands; F11/5 fixed
Node: F11
Step: work
Finding: F11/5
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

6d62080 refactor(F11): drop the dead sink from sign-in-hold.spec; nested e2e runs report to E2E_LATEST_REPORT, not e2e.json (review 3 P2s)
Node: F11
Step: refactor
Rule: USER-2
Finding: F11/5
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

b9af3e2 build(F11): gD design audits pass at 768b86e (F11-5.1); find/empty-390 Chrome drift left signed (David)
Node: F11
Step: work
Finding: F11/5
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

768b86e plan(F11): finding 5, harness (no design-audit gate after a kit change in the feature loop)
Node: F11
Step: work
Finding: F11/5
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

30b2125 plan(F11): investigator prompt for finding 5
Node: F11
Step: work
Finding: F11/5
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

f9cbc62 docs(context): f11-finding-5
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

8fba9cf plan(F11): finding 5 evidence (review R1: kit CSS changed without the kit and screens audits)
Node: F11
Step: work
Finding: F11/5
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

e4c4a66 review(F11): round 3 verdicts, reviewer FAIL (R1 P1: kit audits not re-run), security PASS
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

d5d634f review(F11): round 3 prompts
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

3d6533a plan(F11): F11/2 fixed (2.1, 2.2 pass at 0bca990; 2.3 run, inconclusive), bug2/5 fixed through it; packet 3 rewritten with these statuses
Node: F11
Step: work
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

7f374fd review(F11): packet 3
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

1f04b04 build(F11): g1-g6 pass at 0bca990 (e2e 203/203, scripts 3/3; ratchet USER-2 131)
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

0bca990 build(F11): gates at ee7ee3d (g5 failed on the orchestrator's gate order, not the code)
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

ee7ee3d feat(F11): kit body rules match the shell and s-page inside app-root (review R3, David's ruling)
Node: F11
Step: work
Rule: A11Y-1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

751829b test(F11): fix for finding 2 (10 s sign-in limits naming held requests; probe.log per e2e run)
Node: F11
Step: green
Rule: USER-2
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

a856137 build(F11): F11-2.1 red spec holds its request by leaving the route paused (David's yes to the tester's request)
David: "Yes, fix (a) (Recommended)". Chromium fails a request from the server-less stand-in page sent on to a loopback sink at once (net::ERR_FAILED), so the red spec held nothing. The sinkOrigin parameter is now unused; left for the tester's refactor.
Node: F11
Step: work
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

6d97d0f test(F11): red for finding 2 (sign-in holds fail within 12 s naming the held request; e2e runs leave probe.log)
Node: F11
Step: red
Rule: USER-2
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

6b5a2a1 build(F11): initial bundle warning budget 500 kB to 650 kB (David)
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

11881e6 plan(F11): bug2/5 answered by F11/2 (David)
David: "Yes, answered by F11/2 (Recommended)"
Node: F11
Step: work
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

5c959a0 plan(F11): David keeps Book's API meta 'L4, 8 seats' (F11/1)
David: "Keep 'L4, 8 seats' (Recommended)"
Node: F11
Step: work
Finding: F11/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

32a5230 build(F11): F11-2.3 run three times with the web shield paused (clean, but inconclusive)
Node: F11
Step: work
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

c0aa4f7 plan(F11): David rules yes on F11-2.2 (probe.log per e2e run, USER-2); F11/2 open
David: "Yes, add it (Recommended)"
Node: F11
Step: work
Rule: USER-2
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

1907649 build(F11): David's R3 ruling, baseline sign-in and the 8 px shift on the eight shell screens
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

b847a97 docs(context): f11-review-2-pass
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

a93684c review(F11): round 2 verdicts, reviewer PASS, security PASS
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

313c8d7 review(F11): round 2 prompts
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

e34c160 review(F11): packet 2
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

1c37acd plan(F11): findings 1, 3 and 4 fixed (criteria pass in g1-g5 at e44db8b); F11/2 still waiting
Node: F11
Step: work
Finding: F11/1
Finding: F11/3
Finding: F11/4
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

988fb35 build(F11): g1-g5 pass at e44db8b (e2e 200/200; ratchet A11Y-1 48)
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

e44db8b build(F11): drop the stopped gates run's line from gates.log
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

322ea74 feat(F11): green for finding 4 (screens' s-stack-loose root straight inside the shell's main; router back to C5)
Node: F11
Step: green
Rule: A11Y-1
Rule: USER-2
Finding: F11/4
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

89c8759 test(F11): red for finding 4 (no s-page or screen main ids inside the shell; header inset by main's padding only)
Node: F11
Step: red
Rule: A11Y-1
Rule: USER-2
Finding: F11/4
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

872ef66 build(F11): ratchet floor from g5 at cea34de (A11Y-1 43, USER-2 129)
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

f3ae924 plan(F11): finding 4, brief (02 item 4 kept s-page on screen roots inside the shell's main)
Node: F11
Step: work
Finding: F11/4
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

b262c8d docs(context): f11-finding-4
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

9235c10 plan(F11): finding 4 evidence (review R1: doubled s-page frame inside the shell's main)
Node: F11
Step: work
Finding: F11/4
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

948d6bb review(F11): round 1 verdicts, reviewer FAIL (R1 P1), security PASS
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

d49785b review(F11): packet 1
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

0087430 build(F11): g1-g5 pass at cea34de (e2e 195/195)
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

cea34de test(F11): fix for finding 3 (app-shell journeys wait on both reads and the 838/774 seed anchors, no card total)
Node: F11
Step: green
Rule: A11Y-1
Rule: USER-2
Finding: F11/3
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

bdd4cd5 test(F11): red for finding 3 (app-shell journeys write Sam a Hampstead booking first; the exact count of 9 now fails every run)
Node: F11
Step: red
Rule: A11Y-1
Rule: USER-2
Finding: F11/3
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

0747107 plan(F11): investigator prompt for finding 2 (sent at 4d5532c; missed from that commit)
Node: F11
Step: work
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

f2aba68 plan(F11): finding 3, test (app-shell journeys count Sam's cards against the seed total on the shared database)
Node: F11
Step: work
Finding: F11/3
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

dbe3da3 docs(context): f11-finding-3
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

d0de981 plan(F11): finding 3 evidence (app-shell journeys expect Sam's nine cards, see ten)
Node: F11
Step: work
Finding: F11/3
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

0bd42ea plan(F11): finding 2, environment (host filter still holds loopback on a 10 s grid; scan exclusion only), waiting on F11-2.2 adds
Node: F11
Step: work
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

4d5532c docs(context): f11-finding-2
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

db3e134 plan(F11): finding 2 evidence (admin-resource(s) ready stall at sign-in; host filter's 10 s steps)
Node: F11
Step: work
Finding: F11/2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

514bfea feat(F11): green for finding 1 (Find passes its Resource; Book seeds its header from it)
Node: F11
Step: green
Rule: A11Y-1
Finding: F11/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

c5c1c2d test(F11): red for finding 1 (book header from Find's resource while its read is held)
Node: F11
Step: red
Rule: A11Y-1
Finding: F11/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

f1ced7a plan(F11): amend F11-1.1's meta to the API's words (signed-page floor gap left to David)
Node: F11
Step: work
Finding: F11/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

9c3aa9c plan(F11): finding 1, code (book header has no resource until its held read answers; page-header newly in scope)
Node: F11
Step: work
Finding: F11/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

d667024 plan(F11): investigator prompt for finding 1
Node: F11
Step: work
Finding: F11/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

2505887 docs(context): f11-finding-1
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

9aa484a plan(F11): finding 1 evidence (book · loading header lost Thames after the shell)
Node: F11
Step: work
Finding: F11/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

9d5973f feat(F11): green web
Node: F11
Step: green
Rule: A11Y-1
Rule: USER-2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

fbb687f build(F11): David's baseline rulings for the eight shell screens
Node: F11
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

278bc2e test(F11): red web
Node: F11
Step: red
Rule: A11Y-1
Rule: USER-2
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

4d15991 plan(F11): start
Lessons: bug2/4, bug2/5, bug2/3, bug2/2, F4/6, F4/3, F3/7, F3/5, F3/6, F3/2.
Node: F11
Step: start
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

```

## gates.log

```text
2026-11-20T01:38:41Z · red-web-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree; --since had no baseline recorded for the dispatch) · exit 0 · HEAD 4d15991
2026-11-20T01:38:42Z · red-web-build · npm run build in src/Aries.Bookings.Web · exit 0 · HEAD 4d15991
2026-11-20T01:38:42Z · red-web-test · npm test in src/Aries.Bookings.Web (17 failed = the 17 new shell and app specs; 306 passed) · exit 1 · HEAD 4d15991
2026-11-20T01:54:23Z · green-web-scope · node .claude/hooks/lib/roles.mjs check web-builder (whole tree; --since had no baseline recorded, second time this node) · exit 0 · HEAD fbb687f
2026-11-20T01:54:23Z · green-web-build · npm run build in src/Aries.Bookings.Web · exit 0 · HEAD fbb687f
2026-11-20T01:54:23Z · green-web-test · npm test in src/Aries.Bookings.Web (323/323) · exit 0 · HEAD fbb687f
2026-11-20T01:54:54Z · refactor-skip · no refactor: candidates were an icon component (none exists in the kit; the shell pastes the snippet's SVG as screens do, and a new kit component is the designer's under C8's cap) and moving nav arrays to core (speculative) · exit 0 · HEAD 9d5973f
2026-11-20T01:55:19Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 9d5973f
2026-11-20T01:55:34Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 9d5973f
2026-11-20T01:55:40Z · g1 · npm run lint (node@24) · exit 0 · HEAD 9d5973f
2026-11-20T01:55:47Z · g1 · npm run build (node@24) · exit 0 · HEAD 9d5973f
2026-11-20T01:55:51Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 9d5973f
2026-11-20T01:55:54Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 9d5973f
2026-11-20T01:55:59Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 9d5973f
2026-11-20T01:56:13Z · g2 · npm test -- --reporters=json (node@24) ( Tests  323 passed (323) ) · exit 0 · HEAD 9d5973f
2026-11-20T01:56:33Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 9d5973f
2026-11-20T01:59:54Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 173 passed (2.1m) ) · exit 1 · HEAD 9d5973f
2026-11-20T02:18:41Z · red-F11-1-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree) · exit 0 · HEAD f1ced7a
2026-11-20T02:18:41Z · red-F11-1-test · npm test in src/Aries.Bookings.Web (1 failed = F11-1.2 case a; 325 passed; cases b, c pass today) · exit 1 · HEAD f1ced7a
2026-11-20T02:18:41Z · red-F11-1-e2e · npm run e2e -- --ignore-snapshots --project=1440 --project=390 -g 'Finding F11/1' (4 failed: h1 'Book' not 'Thames', meta 'Times are UK time.' only) · exit 1 · HEAD f1ced7a
2026-11-20T02:26:49Z · green-F11-1-scope · node .claude/hooks/lib/roles.mjs check web-builder (whole tree) · exit 0 · HEAD c5c1c2d
2026-11-20T02:26:49Z · green-F11-1-test · npm run build; npm test in src/Aries.Bookings.Web (326/326) · exit 0 · HEAD c5c1c2d
2026-11-20T02:27:00Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 514bfea
2026-11-20T02:27:13Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 514bfea
2026-11-20T02:27:19Z · g1 · npm run lint (node@24) · exit 0 · HEAD 514bfea
2026-11-20T02:27:25Z · g1 · npm run build (node@24) · exit 0 · HEAD 514bfea
2026-11-20T02:27:29Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 514bfea
2026-11-20T02:27:32Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 514bfea
2026-11-20T02:27:36Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 514bfea
2026-11-20T02:27:48Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD 514bfea
2026-11-20T02:28:07Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 514bfea
2026-11-20T02:31:57Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 177 passed (3.3m) ) · exit 1 · HEAD 514bfea
2026-11-20T02:37:05Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 0bd42ea
2026-11-20T02:37:18Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 0bd42ea
2026-11-20T02:37:24Z · g1 · npm run lint (node@24) · exit 0 · HEAD 0bd42ea
2026-11-20T02:37:30Z · g1 · npm run build (node@24) · exit 0 · HEAD 0bd42ea
2026-11-20T02:37:33Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 0bd42ea
2026-11-20T02:37:36Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 0bd42ea
2026-11-20T02:37:41Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 0bd42ea
2026-11-20T02:37:52Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD 0bd42ea
2026-11-20T02:38:10Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 0bd42ea
2026-11-20T02:41:10Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 193 passed (2.5m) ) · exit 1 · HEAD 0bd42ea
2026-11-20T02:53:30Z · red-F11-3-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree) · exit 0 · HEAD 0747107
2026-11-20T02:53:30Z · red-F11-3-e2e · npm run e2e -- --project=journeys --no-deps --ignore-snapshots under npx -p node@24, fresh build (4 Sam app-shell journeys fail: expected 9 cards, received 10; other journeys pass). Tester's REQUEST for Node 24 not raised to David: gates already run under npx -y -p node@24 · exit 1 · HEAD 0747107
2026-11-20T02:58:15Z · fix-F11-3-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree); no toHaveCount(9) left · exit 0 · HEAD bdd4cd5
2026-11-20T02:58:27Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD cea34de
2026-11-20T02:58:40Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD cea34de
2026-11-20T02:58:45Z · g1 · npm run lint (node@24) · exit 0 · HEAD cea34de
2026-11-20T02:58:51Z · g1 · npm run build (node@24) · exit 0 · HEAD cea34de
2026-11-20T02:58:54Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD cea34de
2026-11-20T02:58:58Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD cea34de
2026-11-20T02:59:02Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD cea34de
2026-11-20T02:59:14Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD cea34de
2026-11-20T02:59:31Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD cea34de
2026-11-20T03:01:54Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 195 passed (1.9m) ) · exit 0 · HEAD cea34de
2026-11-20T03:01:54Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD cea34de
2026-11-20T03:01:55Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD cea34de
2026-11-20T03:10:19Z · review-1 · verdicts/1-reviewer.json FAIL (P1 R1 doubled s-page frame inside the shell's main; P2 R2 router options, R3 kit selectors) · verdicts/1-security.json PASS · head_sha d49785b · patch-id 357ca7add3a169015af0b098f6380ca40ae7365e · exit 1 · HEAD d49785b
2026-11-20T03:28:57Z · red-F11-4-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree; first run flagged tests/rule-counts.json, the orchestrator's g5 floor, committed as 872ef66 before this check) · exit 0 · HEAD 872ef66
2026-11-20T03:28:57Z · red-F11-4-e2e · npm run e2e -- --ignore-snapshots --project=journeys --no-deps -g 'app-shell frame' (4 failed: s-page roots, main-<screen> ids, header inset 48/32 px not 24/16; the /sign-in and /kit guard passes); npm test 326/326 (app.spec R2 case passes at HEAD) · exit 1 · HEAD 872ef66
2026-11-20T03:35:12Z · note · a gates run started at 03:34 against uncommitted green work (staging had been refused) was stopped (its child process ran on to g2 and was killed at 03:36); every line it wrote is removed, nothing from it is reused · exit 0 · HEAD 89c8759
2026-11-20T03:35:13Z · green-F11-4 · roles check web-builder (whole tree) ok; npm run build; npm test 326/326; s-page left only on sign-in and kit-sink · exit 0 · HEAD 89c8759
2026-11-20T03:35:52Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD e44db8b
2026-11-20T03:36:05Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD e44db8b
2026-11-20T03:36:10Z · g1 · npm run lint (node@24) · exit 0 · HEAD e44db8b
2026-11-20T03:36:16Z · g1 · npm run build (node@24) · exit 0 · HEAD e44db8b
2026-11-20T03:36:19Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD e44db8b
2026-11-20T03:36:23Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD e44db8b
2026-11-20T03:36:27Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD e44db8b
2026-11-20T03:36:39Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD e44db8b
2026-11-20T03:36:56Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD e44db8b
2026-11-20T03:39:20Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 200 passed (1.9m) ) · exit 0 · HEAD e44db8b
2026-11-20T03:39:20Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD e44db8b
2026-11-20T03:39:21Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD e44db8b
2026-11-20T03:44:36Z · note-correction · corrects the 03:35:12 note: it was rewritten in e44db8b after its stamp; the stopped run's shell was killed before e44db8b (03:35:47), not at 03:36; its last line was stamped 03:35:30; the kept g1-g5 run started 03:35:52 at e44db8b, so the two runs did not overlap (review-2 reviewer note) · exit 0 · HEAD 313c8d7
2026-11-20T03:44:36Z · review-2 · verdicts/2-reviewer.json PASS (no findings; R3 open P2 for David) · verdicts/2-security.json PASS · head_sha 313c8d7 · patch-id cce0d6a8ee3d23596ae9b3e4459925e6817b0ad0 · exit 0 · HEAD 313c8d7
2026-11-20T11:11:03Z · F11-2.3 · David paused the host filter's web shield 10 min (no loopback interception exclusion exists; General > Exceptions holds 127.0.0.1 http/https, scan-only); npm run e2e -- --ignore-snapshots x3: 200/200 each, 2.0m, slowest 15.1-16.0 s (axe); the shield-on run at 03:39 was also clean (slowest 15.8 s), so inconclusive: no stall either way; probe.log (F11-2.2) names the layer next time · exit 0 · HEAD c0aa4f7
2026-11-20T11:31:18Z · red-F11-2 · roles check web-tester (whole tree) ok; npx playwright test runner/sign-in-hold.spec.ts --project=1440: 2 failed (still-waiting after 15 s), stand-in guard passes; node --test scripts/e2e-probe.test.mjs: 2 failed (run folder <repo>/artifacts/e2e-runs/... holds no probe.log); note: no /feature gate runs scripts/*.test.mjs, so the orchestrator adds e2e-probe.test.mjs to its gate run (harness gap for David) · exit 1 · HEAD 6b5a2a1
2026-11-20T11:58:40Z · green-F11-2 · roles check web-tester (whole tree) ok; npx playwright test runner/sign-in-hold.spec.ts --project=1440: 3/3 (after a856137, David's yes); node --test --test-concurrency=1 scripts/*.test.mjs: 3/3 (bug2-1.1, both F11-2.2) · exit 0 · HEAD a856137
2026-11-20T12:07:32Z · kit-R3 · roles check designer (whole tree) ok; designer's e2e 203/203 and build 609.65 kB reported, re-run in g1-g4 next; audit-kit not run (its node_modules are not installed in this worktree) · exit 0 · HEAD 751829b
2026-11-20T12:07:43Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD ee7ee3d
2026-11-20T12:07:56Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD ee7ee3d
2026-11-20T12:08:02Z · g1 · npm run lint (node@24) · exit 0 · HEAD ee7ee3d
2026-11-20T12:08:07Z · g1 · npm run build (node@24) · exit 0 · HEAD ee7ee3d
2026-11-20T12:08:11Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD ee7ee3d
2026-11-20T12:08:14Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD ee7ee3d
2026-11-20T12:08:19Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD ee7ee3d
2026-11-20T12:08:32Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD ee7ee3d
2026-11-20T12:08:50Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD ee7ee3d
2026-11-20T12:12:10Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 203 passed (2.6m) ) · exit 0 · HEAD ee7ee3d
2026-11-20T12:14:15Z · g4 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD ee7ee3d
2026-11-20T12:14:15Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD ee7ee3d
2026-11-20T12:14:16Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 1 · HEAD ee7ee3d
2026-11-20T12:14:35Z · note · g5 at ee7ee3d failed because the orchestrator's extra scripts gate (run before g5) reran e2e.mjs, which overwrote artifacts/test-results/e2e.json with a filtered run; the scripts gate now runs last as g6 and g1-g6 run again · exit 0 · HEAD ee7ee3d
2026-11-20T12:14:44Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 0bca990
2026-11-20T12:14:58Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 0bca990
2026-11-20T12:15:13Z · g1 · npm run lint (node@24) · exit 0 · HEAD 0bca990
2026-11-20T12:15:21Z · g1 · npm run build (node@24) · exit 0 · HEAD 0bca990
2026-11-20T12:15:24Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 0bca990
2026-11-20T12:15:28Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 0bca990
2026-11-20T12:15:34Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 0bca990
2026-11-20T12:15:48Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD 0bca990
2026-11-20T12:16:07Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 0bca990
2026-11-20T12:18:55Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 203 passed (2.3m) ) · exit 0 · HEAD 0bca990
2026-11-20T12:18:55Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 0bca990
2026-11-20T12:18:56Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 0bca990
2026-11-20T12:20:46Z · g6 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD 0bca990
2026-11-20T12:27:04Z · review-3 · verdicts/3-reviewer.json FAIL (P1 R1 kit CSS changed without audit-kit or the screens audit; P2 R2 dead sink code in sign-in-hold.spec, R3 e2e-probe.test overwrites e2e.json) · verdicts/3-security.json PASS · head_sha d5d634f · patch-id 413f821314dd041733335a3b938d60a7ae37ec68 · exit 1 · HEAD d5d634f
2026-11-20T12:44:52Z · gD · npm ci in .claude/scripts/design (locked; .claude unchanged); node .claude/scripts/design/audit-kit.mjs: exit 0, checks 1-11 pass, contrast 26/26; node .claude/scripts/design/audit-screens.mjs --shots (13 screens, no --sign): exit 0, checks 1-9 pass, failing {}, attempts 0; docs/design text files equal HEAD ignoring CR at EOL (the scripts write LF); 30 PNGs differ by spinner frames only (pixel diff); find/empty-390 differs visibly (Find rooms without Video conference wraps, 1251 to 1262 px), the same with the kit CSS of ee7ee3d~1, so Chrome drift, not F11; David: Leave signed shot, go on (Recommended); all regenerated files restored to HEAD · exit 0 · HEAD 768b86e
2026-11-20T12:49:57Z · refactor-P2 · roles check web-tester (whole tree) ok; no assertion line changed in sign-in-hold.spec; tester ran sign-in-hold 3/3 and scripts/*.test.mjs 3/3 with artifacts/test-results/e2e.json unchanged (sha256 equal); g1-g6 rerun next · exit 0 · HEAD b9af3e2
2026-11-20T12:50:16Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 6d62080
2026-11-20T12:50:29Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 6d62080
2026-11-20T12:50:34Z · g1 · npm run lint (node@24) · exit 0 · HEAD 6d62080
2026-11-20T12:50:40Z · g1 · npm run build (node@24) · exit 0 · HEAD 6d62080
2026-11-20T12:50:43Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 6d62080
2026-11-20T12:50:47Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 6d62080
2026-11-20T12:50:51Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 6d62080
2026-11-20T12:51:04Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD 6d62080
2026-11-20T12:51:22Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 6d62080
2026-11-20T12:53:59Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 203 passed (2.1m) ) · exit 0 · HEAD 6d62080
2026-11-20T12:54:00Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 6d62080
2026-11-20T12:54:00Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 6d62080
2026-11-20T12:55:50Z · g6 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD 6d62080
2026-11-20T12:56:04Z · gD-carry · no change under src/Aries.Bookings.Web/src/app/kit or docs/design between 768b86e and 6d62080 (git diff --stat empty), so gD at 768b86e stands; F11/5 criterion F11-5.1 met · exit 0 · HEAD 6d62080
```

## Diff stat

```text
 docs/context/20261120-020110-f11-finding-1.md                                                                                 |   34 +
 docs/context/20261120-023306-f11-finding-2.md                                                                                 |   36 +
 docs/context/20261120-024148-f11-finding-3.md                                                                                 |   35 +
 docs/context/20261120-031045-f11-finding-4.md                                                                                 |   40 +
 docs/context/20261120-034502-f11-review-2-pass.md                                                                             |   46 +
 docs/context/20261120-122723-f11-finding-5.md                                                                                 |   39 +
 docs/design/screens/_preamble.md                                                                                              |    6 +-
 docs/plans/build.dag.yaml                                                                                                     |    4 +-
 docs/trace/F11/findings/1-evidence.md                                                                                         |   39 +
 docs/trace/F11/findings/1-evidence/api.stderr.log                                                                             |    0
 docs/trace/F11/findings/1-evidence/api.stdout.log                                                                             |    8 +
 docs/trace/F11/findings/1-evidence/e2e.log                                                                                    |  287 +++
 "docs/trace/F11/findings/1-evidence/parity-book-book-\302\267-loading-\302\267-1440-1440.error-context.md"                    |  242 ++
 "docs/trace/F11/findings/1-evidence/parity-book-book-\302\267-loading-\302\267-390-390.error-context.md"                      |  242 ++
 docs/trace/F11/findings/1.json                                                                                                |   71 +
 docs/trace/F11/findings/2-evidence.md                                                                                         |   44 +
 docs/trace/F11/findings/2-evidence/api.stderr.log                                                                             |    0
 docs/trace/F11/findings/2-evidence/api.stdout.log                                                                             |    8 +
 docs/trace/F11/findings/2-evidence/e2e.log                                                                                    |  274 +++
 "docs/trace/F11/findings/2-evidence/parity-admin-resource-admin-resource-\302\267-ready-\302\267-1440-1440.error-context.md"  |  122 +
 .../trace/F11/findings/2-evidence/parity-admin-resources-admin-resources-\302\267-ready-\302\267-1440-1440.error-context.md"  |   39 +
 docs/trace/F11/findings/2.json                                                                                                |   90 +
 docs/trace/F11/findings/3-evidence.md                                                                                         |   31 +
 docs/trace/F11/findings/3-evidence/api.stderr.log                                                                             |    0
 docs/trace/F11/findings/3-evidence/api.stdout.log                                                                             |    8 +
 docs/trace/F11/findings/3-evidence/e2e.log                                                                                    |  319 +++
 docs/trace/F11/findings/3-evidence/journeys-app-shell-A11Y-1--c612d-irst-control-not-a-nav-link-journeys.error-context.md     |  395 ++++
 docs/trace/F11/findings/3-evidence/journeys-app-shell-USER-2--9b795-th-no-GET-api-bookings-sent-journeys.error-context.md     |  404 ++++
 docs/trace/F11/findings/3.json                                                                                                |   86 +
 docs/trace/F11/findings/4-evidence.md                                                                                         |   37 +
 docs/trace/F11/findings/4.json                                                                                                |   83 +
 docs/trace/F11/findings/5-evidence.md                                                                                         |   36 +
 docs/trace/F11/findings/5.json                                                                                                |   75 +
 docs/trace/F11/gates.log                                                                                                      |  124 +
 docs/trace/F11/packet-1.md                                                                                                    | 2688 ++++++++++++++++++++++
 docs/trace/F11/packet-2.md                                                                                                    | 6666 +++++++++++++++++++++++++++++++++++++++++++++++++++++
 docs/trace/F11/packet-3.md                                                                                                    | 8132 +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
 docs/trace/F11/prompts/01-web-tester.md                                                                                       |   86 +
 docs/trace/F11/prompts/02-web-builder.md                                                                                      |   94 +
 docs/trace/F11/prompts/03-investigator.md                                                                                     |   56 +
 docs/trace/F11/prompts/04-web-tester.md                                                                                       |   61 +
 docs/trace/F11/prompts/05-web-tester.md                                                                                       |   18 +
 docs/trace/F11/prompts/06-web-builder.md                                                                                      |   48 +
 docs/trace/F11/prompts/07-investigator.md                                                                                     |   36 +
 docs/trace/F11/prompts/08-investigator.md                                                                                     |   33 +
 docs/trace/F11/prompts/09-web-tester.md                                                                                       |   53 +
 docs/trace/F11/prompts/10-web-tester.md                                                                                       |   20 +
 docs/trace/F11/prompts/11-reviewer.md                                                                                         |   46 +
 docs/trace/F11/prompts/12-security.md                                                                                         |   36 +
 docs/trace/F11/prompts/13-investigator.md                                                                                     |   33 +
 docs/trace/F11/prompts/14-web-tester.md                                                                                       |   51 +
 docs/trace/F11/prompts/15-web-builder.md                                                                                      |   52 +
 docs/trace/F11/prompts/16-reviewer.md                                                                                         |   48 +
 docs/trace/F11/prompts/17-security.md                                                                                         |   37 +
 docs/trace/F11/prompts/18-web-tester.md                                                                                       |   49 +
 docs/trace/F11/prompts/19-web-tester.md                                                                                       |   40 +
 docs/trace/F11/prompts/20-designer.md                                                                                         |   39 +
 docs/trace/F11/prompts/21-reviewer.md                                                                                         |   48 +
 docs/trace/F11/prompts/22-security.md                                                                                         |   35 +
 docs/trace/F11/prompts/23-investigator.md                                                                                     |   31 +
 docs/trace/F11/prompts/24-web-tester.md                                                                                       |   43 +
 docs/trace/F11/verdicts/1-reviewer.json                                                                                       |   55 +
 docs/trace/F11/verdicts/1-security.json                                                                                       |   33 +
 docs/trace/F11/verdicts/2-reviewer.json                                                                                       |   29 +
 docs/trace/F11/verdicts/2-security.json                                                                                       |   31 +
 docs/trace/F11/verdicts/3-reviewer.json                                                                                       |   53 +
 docs/trace/F11/verdicts/3-security.json                                                                                       |   34 +
 docs/trace/bug2/findings/5.json                                                                                               |    2 +-
 src/Aries.Bookings.Web/angular.json                                                                                           |    2 +-
 src/Aries.Bookings.Web/src/app/app.routes.ts                                                                                  |   26 +-
 src/Aries.Bookings.Web/src/app/app.spec.ts                                                                                    |   66 +
 src/Aries.Bookings.Web/src/app/features/bookings/book/book.html                                                               |  396 ++--
 src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts                                                            |   95 +-
 src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts                                                                 |   10 +
 src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html                                                         |  602 +++--
 src/Aries.Bookings.Web/src/app/features/bookings/find/find.html                                                               |  345 ++-
 src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html                                                 |  134 +-
 src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html                                                    |   48 +-
 src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html                                          |  692 +++---
 src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html                                        |  422 ++--
 src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html                                                    |  408 ++--
 src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css                                                                     |   19 +-
 src/Aries.Bookings.Web/src/app/shell/shell.html                                                                               |   20 +
 src/Aries.Bookings.Web/src/app/shell/shell.spec.ts                                                                            |  230 ++
 src/Aries.Bookings.Web/src/app/shell/shell.ts                                                                                 |   60 +
 tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts                                                                   |  476 ++++
 tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts                                                                          |   26 +
 tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts                                                                   |   16 +-
 tests/Aries.Bookings.Web.UiCheck/runner/sign-in-hold.spec.ts                                                                  |  188 ++
 tests/Aries.Bookings.Web.UiCheck/scripts/e2e-evidence.test.mjs                                                                |   10 +-
 tests/Aries.Bookings.Web.UiCheck/scripts/e2e-probe.test.mjs                                                                   |  167 ++
 tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs                                                                              |   52 +-
 tests/Aries.Bookings.Web.UiCheck/scripts/probe-worker.mjs                                                                     |   51 +
 tests/Aries.Bookings.Web.UiCheck/scripts/probe.mjs                                                                            |  171 ++
 tests/Aries.Bookings.Web.UiCheck/support/app.ts                                                                               |  121 +-
 tests/ratchet.rulings.txt                                                                                                     |   10 +
 tests/rule-counts.json                                                                                                        |    4 +-
 97 files changed, 25398 insertions(+), 1589 deletions(-)
```

## Diff (git diff main...HEAD, excluding docs/specs, requirements.md, review packets and the findings/<k>-evidence/ folders (copied run logs; read them in place))

```diff
diff --git a/docs/context/20261120-020110-f11-finding-1.md b/docs/context/20261120-020110-f11-finding-1.md
new file mode 100644
index 0000000..7c9329c
--- /dev/null
+++ b/docs/context/20261120-020110-f11-finding-1.md
@@ -0,0 +1,34 @@
+---
+timestamp: 2026-11-20T02:01:10Z
+previous-context: 20261120-012103-bug2-merged.md
+checkpoint: false
+node: F11
+step: fail-1
+branch: feature/F11
+head: 9aa484a
+tests: not-run
+next-action: FAIL-1 step 2 for F11/1: dispatch the investigator with 1-evidence.md
+---
+## Summary
+F11 App shell: red (278bc2e, 23 tests) and green (9d5973f) committed; David's eight baseline rulings committed
+(fbb687f). Gates g1-g3 pass at 9d5973f; g4 fails: book · loading at 1440 and 390, page-header shows "Book", not
+"Thames", while the resource reads are held (passed on main). Finding 1 evidence committed; investigator next.
+The roles check had no --since baseline for either dispatch (twice); whole-tree checks passed.
+## Done since last
+9aa484a plan(F11): finding 1 evidence (book · loading header lost Thames after the shell)
+9d5973f feat(F11): green web
+fbb687f build(F11): David's baseline rulings for the eight shell screens
+278bc2e test(F11): red web
+4d15991 plan(F11): start
+## State
+branch feature/F11 · head 9aa484a · tests not-run · uncommitted 0 · blockers F11/1 · 39 min on F11
+## Next action
+FAIL-1 step 2 for F11/1: dispatch the investigator with 1-evidence.md.
+## Open decisions
+- Kit selectors body:has(> .k-app-shell) and body > .k-app-shell miss the shell inside app-root (designer).
+- roles.mjs --since has no baseline for this session's dispatches, two occurrences (harness; David).
+- bug2/5 criteria bug2-5.1 and 5.2 (David).
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F11/findings/1-evidence.md
+docs/trace/F11/gates.log
diff --git a/docs/context/20261120-023306-f11-finding-2.md b/docs/context/20261120-023306-f11-finding-2.md
new file mode 100644
index 0000000..206e3a5
--- /dev/null
+++ b/docs/context/20261120-023306-f11-finding-2.md
@@ -0,0 +1,36 @@
+---
+timestamp: 2026-11-20T02:33:06Z
+previous-context: 20261120-020110-f11-finding-1.md
+checkpoint: false
+node: F11
+step: fail-1
+branch: feature/F11
+head: db3e134
+tests: not-run
+next-action: FAIL-1 step 2 for F11/2: dispatch the investigator with 2-evidence.md
+---
+## Summary
+F11/1 (book header empty while its read is held) fixed: red c5c1c2d, green 514bfea; F11-1.1's meta amended to the
+API's words. g1-g3 pass at 514bfea; g4 failed again: admin-resource(s) · ready · 1440, 30 s timeouts at sign-in,
+the first two tests of the run. Avast logs show the 127.0.0.1 exception skips scanning but requests still move in
+10 s steps, as in bug2/5. Finding 2 evidence committed; investigator next.
+## Done since last
+db3e134 plan(F11): finding 2 evidence (admin-resource(s) ready stall at sign-in; host filter's 10 s steps)
+514bfea feat(F11): green for finding 1 (Find passes its Resource; Book seeds its header from it)
+c5c1c2d test(F11): red for finding 1 (book header from Find's resource while its read is held)
+f1ced7a plan(F11): amend F11-1.1's meta to the API's words (signed-page floor gap left to David)
+9c3aa9c plan(F11): finding 1, code (book header has no resource until its held read answers; page-header newly in scope)
+d667024 plan(F11): investigator prompt for finding 1
+## State
+branch feature/F11 · head db3e134 · tests not-run · uncommitted 0 · blockers F11/2 · 71 min on F11
+## Next action
+FAIL-1 step 2 for F11/2: dispatch the investigator with 2-evidence.md.
+## Open decisions
+- Book's signed meta says "L4" (seed floor); the API has no floor and the app shows "L4, 8 seats" (David).
+- Kit selectors body:has(> .k-app-shell) and body > .k-app-shell miss the shell inside app-root (designer).
+- roles.mjs --since has no baseline for this session's dispatches (harness; David).
+- bug2/5 criteria bug2-5.1 and 5.2 (David).
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F11/findings/1.json
+docs/trace/F11/findings/2-evidence.md
diff --git a/docs/context/20261120-024148-f11-finding-3.md b/docs/context/20261120-024148-f11-finding-3.md
new file mode 100644
index 0000000..d0aa600
--- /dev/null
+++ b/docs/context/20261120-024148-f11-finding-3.md
@@ -0,0 +1,35 @@
+---
+timestamp: 2026-11-20T02:41:48Z
+previous-context: 20261120-023306-f11-finding-2.md
+checkpoint: false
+node: F11
+step: fail-1
+branch: feature/F11
+head: d0de981
+tests: not-run
+next-action: FAIL-1 step 2 for F11/3 (investigator); F11/2 waits on David's yes for F11-2.2
+---
+## Summary
+F11/2 is environment (host filter holds loopback on a 10 s grid; the 127.0.0.1 exception skips scanning only), status
+waiting: F11-2.2 adds a loopback probe to USER-2 and needs David's yes. The one retry of g4 passed every parity test
+(193 passed) but failed two F11 app-shell journeys: they expect Sam's nine booking cards and see ten. Finding 3
+evidence committed; investigator next. The node then stops for David on F11/2.
+## Done since last
+d0de981 plan(F11): finding 3 evidence (app-shell journeys expect Sam's nine cards, see ten)
+0bd42ea plan(F11): finding 2, environment (host filter still holds loopback on a 10 s grid; scan exclusion only), waiting on F11-2.2 adds
+4d5532c docs(context): f11-finding-2
+## State
+branch feature/F11 · head d0de981 · tests not-run · uncommitted 0 · blockers F11/2 waiting, F11/3 open · 80 min on F11
+## Next action
+FAIL-1 step 2 for F11/3 (investigator); F11/2 waits on David's yes for F11-2.2.
+## Open decisions
+- RULE CHANGE F11/2 F11-2.2 adds to USER-2: probe.log per e2e run (David).
+- F11-2.3: take loopback out of the host filter's interception, then g4 three times (David's host).
+- Book's signed meta says "L4" (seed floor); the API has no floor and the app shows "L4, 8 seats" (David).
+- Kit selectors body:has(> .k-app-shell) and body > .k-app-shell miss the shell inside app-root (designer).
+- roles.mjs --since has no baseline for this session's dispatches (harness; David).
+- bug2/5 criteria bug2-5.1 and 5.2 (David; the same as F11-2.2 and F11-2.1).
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F11/findings/2.json
+docs/trace/F11/findings/3-evidence.md
diff --git a/docs/context/20261120-031045-f11-finding-4.md b/docs/context/20261120-031045-f11-finding-4.md
new file mode 100644
index 0000000..4e5e702
--- /dev/null
+++ b/docs/context/20261120-031045-f11-finding-4.md
@@ -0,0 +1,40 @@
+---
+timestamp: 2026-11-20T03:10:45Z
+previous-context: 20261120-024148-f11-finding-3.md
+checkpoint: false
+node: F11
+step: fail-1
+branch: feature/F11
+head: 9235c10
+tests: 1204/1204
+next-action: FAIL-1 step 2 for F11/4 (investigator); F11/2 still waits on David's yes for F11-2.2
+---
+## Summary
+F11/3 (app-shell journeys counted Sam's cards on the shared database) fixed: red bdd4cd5, fix cea34de. g1-g5 pass
+at cea34de (e2e 195/195). Review round 1: security PASS, reviewer FAIL on R1 (P1): the eight screens kept a
+div.s-page root inside the shell's main, doubling the frame; the orchestrator's brief 02 item 4 asked for that.
+P2s R2 (router options) and R3 (kit selectors, designer). Finding 4 evidence committed; investigator next.
+## Done since last
+9235c10 plan(F11): finding 4 evidence (review R1: doubled s-page frame inside the shell's main)
+948d6bb review(F11): round 1 verdicts, reviewer FAIL (R1 P1), security PASS
+d49785b review(F11): packet 1
+0087430 build(F11): g1-g5 pass at cea34de (e2e 195/195)
+cea34de test(F11): fix for finding 3 (app-shell journeys wait on both reads and the 838/774 seed anchors, no card total)
+bdd4cd5 test(F11): red for finding 3 (app-shell journeys write Sam a Hampstead booking first; the exact count of 9 now fails every run)
+0747107 plan(F11): investigator prompt for finding 2 (sent at 4d5532c; missed from that commit)
+f2aba68 plan(F11): finding 3, test (app-shell journeys count Sam's cards against the seed total on the shared database)
+## State
+branch feature/F11 · head 9235c10 · tests 1204/1204 · uncommitted 0 · blockers F11/2 waiting, F11/4 open · 109 min on F11
+## Next action
+FAIL-1 step 2 for F11/4 (investigator); F11/2 still waits on David's yes for F11-2.2.
+## Open decisions
+- RULE CHANGE F11/2 F11-2.2 adds to USER-2: probe.log per e2e run (David).
+- F11-2.3: take loopback out of the host filter's interception, then g4 three times (David's host).
+- Book's signed meta says "L4" (seed floor); the API has no floor and the app shows "L4, 8 seats" (David).
+- roles.mjs --since has no baseline for this session's dispatches (harness; David).
+- bug2/5 criteria bug2-5.1 and 5.2 (David; the same as F11-2.2 and F11-2.1).
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F11/verdicts/1-reviewer.json
+docs/trace/F11/findings/4-evidence.md
+docs/trace/F11/findings/2.json
diff --git a/docs/context/20261120-034502-f11-review-2-pass.md b/docs/context/20261120-034502-f11-review-2-pass.md
new file mode 100644
index 0000000..e19dfb3
--- /dev/null
+++ b/docs/context/20261120-034502-f11-review-2-pass.md
@@ -0,0 +1,46 @@
+---
+timestamp: 2026-11-20T03:45:02Z
+previous-context: 20261120-031045-f11-finding-4.md
+checkpoint: false
+node: F11
+step: review
+branch: feature/F11
+head: a93684c
+tests: not-run
+next-action: David rules R3 (kit body margin) and F11-2.2; then /qa F11 (slot 0) and the SIGN-OFF block
+---
+## Summary
+F11/4 (brief: screens kept div.s-page inside the shell's main) fixed: red 89c8759, green 322ea74; R2 router options
+removed in the same round. g1-g5 pass at e44db8b (e2e 200/200). Findings 1, 3, 4 fixed. Review round 2: reviewer
+PASS, security PASS, head_sha 313c8d7. Synced with main (merge-base = main). QA held: its shots would bake in R3's
+8 px inset bar before David rules on it, and F11/2 still waits, so F11 cannot close yet.
+## Done since last
+a93684c review(F11): round 2 verdicts, reviewer PASS, security PASS
+313c8d7 review(F11): round 2 prompts
+e34c160 review(F11): packet 2
+1c37acd plan(F11): findings 1, 3 and 4 fixed (criteria pass in g1-g5 at e44db8b); F11/2 still waiting
+988fb35 build(F11): g1-g5 pass at e44db8b (e2e 200/200; ratchet A11Y-1 48)
+e44db8b build(F11): drop the stopped gates run's line from gates.log
+322ea74 feat(F11): green for finding 4 (screens' s-stack-loose root straight inside the shell's main; router back to C5)
+89c8759 test(F11): red for finding 4 (no s-page or screen main ids inside the shell; header inset by main's padding only)
+872ef66 build(F11): ratchet floor from g5 at cea34de (A11Y-1 43, USER-2 129)
+f3ae924 plan(F11): finding 4, brief (02 item 4 kept s-page on screen roots inside the shell's main)
+## State
+branch feature/F11 · head a93684c · tests not-run at a93684c (1204 + 200 e2e at e44db8b) · uncommitted 0 · blockers F11/2 waiting, R3 ruling · 143 min on F11
+## Next action
+David rules R3 (kit body margin) and F11-2.2; then /qa F11 (slot 0) and the SIGN-OFF block.
+## Open decisions
+- R3 (review P2): kit selectors body:has(> .k-app-shell) / body > .k-app-shell never match inside app-root; the 8 px
+  body margin insets the header bar. A fix moves every page 8 px (sign-in too), beyond the header-only rulings.
+  Widen the rulings and send the designer, or accept the inset bar for now.
+- RULE CHANGE F11/2 F11-2.2 adds to USER-2: probe.log per e2e run (David).
+- F11-2.3: take loopback out of the host filter's interception, then g4 three times (David's host).
+- Book's signed meta says "L4" (seed floor); the API has no floor and the app shows "L4, 8 seats" (David).
+- roles.mjs --since has no baseline for dispatches; reviewers' head_sha should be the hook's HEAD (harness; David).
+- bug2/5 criteria bug2-5.1 and 5.2 (David; the same as F11-2.2 and F11-2.1).
+- Initial bundle 610 kB against the 500 kB budget (warning only).
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F11/verdicts/2-reviewer.json
+docs/trace/F11/findings/2.json
+docs/trace/F11/findings/4.json
diff --git a/docs/context/20261120-122723-f11-finding-5.md b/docs/context/20261120-122723-f11-finding-5.md
new file mode 100644
index 0000000..fc47a3a
--- /dev/null
+++ b/docs/context/20261120-122723-f11-finding-5.md
@@ -0,0 +1,39 @@
+---
+timestamp: 2026-11-20T12:27:23Z
+previous-context: 20261120-034502-f11-review-2-pass.md
+checkpoint: false
+node: F11
+step: fail-1
+branch: feature/F11
+head: 8fba9cf
+tests: not-run
+next-action: FAIL-1 step 2 for F11/5 (investigator): kit and screens audits not re-run after the kit CSS change
+---
+## Summary
+David ruled R3 fix now (baselines widened), F11-2.2 yes, Book meta kept, bundle budget 650 kB, bug2/5 via F11/2.
+F11/2 fixed (red 6d97d0f, spec fix a856137 on David's yes, green 751829b; the probe caught a live 10 s host stall).
+Kit R3 fix ee7ee3d. g1-g6 pass at 0bca990 (e2e 203/203). Review 3: security PASS, reviewer FAIL R1 (P1): audit-kit
+and the screens audit not re-run after the kit change; P2s: dead sink code, probe test overwrites e2e.json.
+## Done since last
+8fba9cf plan(F11): finding 5 evidence (review R1: kit CSS changed without the kit and screens audits)
+e4c4a66 review(F11): round 3 verdicts, reviewer FAIL (R1 P1: kit audits not re-run), security PASS
+d5d634f review(F11): round 3 prompts
+3d6533a plan(F11): F11/2 fixed (2.1, 2.2 pass at 0bca990; 2.3 run, inconclusive), bug2/5 fixed through it; packet 3 rewritten with these statuses
+7f374fd review(F11): packet 3
+1f04b04 build(F11): g1-g6 pass at 0bca990 (e2e 203/203, scripts 3/3; ratchet USER-2 131)
+0bca990 build(F11): gates at ee7ee3d (g5 failed on the orchestrator's gate order, not the code)
+ee7ee3d feat(F11): kit body rules match the shell and s-page inside app-root (review R3, David's ruling)
+751829b test(F11): fix for finding 2 (10 s sign-in limits naming held requests; probe.log per e2e run)
+a856137 build(F11): F11-2.1 red spec holds its request by leaving the route paused (David's yes to the tester's request)
+6d97d0f test(F11): red for finding 2 (sign-in holds fail within 12 s naming the held request; e2e runs leave probe.log)
+## State
+branch feature/F11 · head 8fba9cf · tests not-run at 8fba9cf (203 e2e at 0bca990) · uncommitted 0 · blockers F11/5 open · 666 min on F11
+## Next action
+FAIL-1 step 2 for F11/5 (investigator): kit and screens audits not re-run after the kit CSS change.
+## Open decisions
+- Harness (after F11, David's "Later"): roles.mjs --since baseline; reviewers' head_sha; no /feature gate runs
+  UiCheck scripts/*.test.mjs; packets should carry each red commit's test diff.
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F11/verdicts/3-reviewer.json
+docs/trace/F11/findings/5-evidence.md
diff --git a/docs/design/screens/_preamble.md b/docs/design/screens/_preamble.md
index b825e1b..ef2fd75 100644
--- a/docs/design/screens/_preamble.md
+++ b/docs/design/screens/_preamble.md
@@ -354,8 +354,10 @@ From the kit:
 - Dates dd/mm/yyyy with a short weekday where it helps; times 24-hour with an en dash; "Times are UK time" once.
 
 Layout (W1):
-- `<main>` carries `s-page` (max width, holds `s-measure`). A section heading inside a page is `s-section-title`,
-  one step below the page's h1.
+- A page drawn without the shell (sign-in) has its own `<main>`, which carries `s-page` (max width, holds
+  `s-measure`). A shell page has no `s-page`: its content (`s-stack-loose`) sits straight inside
+  `main.k-app-shell__main`, which is the same frame. A section heading inside a page is `s-section-title`, one step
+  below the page's h1.
 
 Buttons (W1, review rounds 5–6):
 - Exactly one filled (primary) button per state. Button variants are files: `button/default.html` plain,
diff --git a/docs/plans/build.dag.yaml b/docs/plans/build.dag.yaml
index 186a13e..62977e7 100644
--- a/docs/plans/build.dag.yaml
+++ b/docs/plans/build.dag.yaml
@@ -360,8 +360,8 @@ nodes:
   parallel_safe: false
   migrations: false
   budget: 1.5h
-  status: pending
-  attempts: 0
+  status: in_progress
+  attempts: 5
   signed_off: null
   cut: []
   acceptance: ['Given the seeded e2e app signed in as Sam (Member) with GET /api/bookings held, When /bookings is in its
diff --git a/docs/trace/F11/findings/1-evidence.md b/docs/trace/F11/findings/1-evidence.md
new file mode 100644
index 0000000..c3cd8d6
--- /dev/null
+++ b/docs/trace/F11/findings/1-evidence.md
@@ -0,0 +1,39 @@
+# F11 finding 1 · evidence
+
+Source: gate g4 (`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`), HEAD 9d5973f
+(`feat(F11): green web`), run folder `artifacts/e2e-runs/2026-11-20T01-57-24-481Z` (raw copy kept, ignored).
+
+```text
+2026-11-20T01:59:54Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 173 passed (2.1m) ) · exit 1 · HEAD 9d5973f
+  ✘   41 [1440] › support\suite.ts:19:7 › book · loading · 1440 (854ms)
+  ✘  142 [390] › support\suite.ts:19:7 › book · loading · 390 (685ms)
+  2 failed
+  16 did not run
+```
+
+Both failures are the same parity line (`parity.ts:180`, check 6, a field the signed page shows from seed.json):
+
+```text
+Error: page-header shows seed.resources[thames].name
+Expected substring: "Thames"
+Received string:    "Back to resultsBook Times are UK time."
+```
+
+The loading reach (`parity/book.spec.ts:71-78`) signs in as Member, opens Find with the Thames search, holds
+`GET /api/resources/<thames id>` and `GET /api/resources`, clicks "Book Thames" in the results and waits for the held
+read to be sent. `book.html:31` renders `{{ resource()?.name ?? 'Book' }}`.
+
+Before F11 the same test passed: bug2's QA run on main's code (fd6284b, merged as d034451, F11's base) passed e2e
+185/185 including `book · loading` at 1440 and 390 (`docs/qa/bug2.md`). The web builder's report for green
+(prompt `02-web-builder.md`) saw the same two failures in two full runs, and in one earlier run also
+`admin-resource · ready · 1440` and `admin-resources · ready · 1440`, which passed alone and in the next full run.
+
+What F11's green changed that the book screen goes through (commit 9d5973f): the shell is a pathless parent route
+holding every signed screen as a child; `app.config.ts` sets `onSameUrlNavigation: 'reload'`; the guarded child
+routes set `runGuardsAndResolvers: 'always'`; `book.html`'s root went from `<main>` to `<div class="s-page">`.
+
+16 tests did not run after the two failures (the run's failure limit), so this run's other counts are not final.
+
+Files: `1-evidence/e2e.log`, `1-evidence/parity-book-book-·-loading-·-{1440,390}-*.error-context.md`,
+`1-evidence/api.stdout.log`, `1-evidence/api.stderr.log` (paths as `<repo>`, `<home>`; machine and user names
+searched for, none present).
diff --git a/docs/trace/F11/findings/1.json b/docs/trace/F11/findings/1.json
new file mode 100644
index 0000000..7dc0995
--- /dev/null
+++ b/docs/trace/F11/findings/1.json
@@ -0,0 +1,71 @@
+{
+  "schema_version": 1,
+  "id": "F11/1",
+  "node": "F11",
+  "k": 1,
+  "rules": [
+    "A11Y-1",
+    "USER-2"
+  ],
+  "status": "fixed",
+  "source": "gate",
+  "source_ref": "g4",
+  "what_failed": "Gate g4 ran the full UiCheck at 9d5973f. `book · loading` failed at 1440 and 390 on parity check 6 (parity.ts:180). The page-header region was expected to contain seed.resources[thames].name, \"Thames\", but it read \"Back to resultsBook Times are UK time.\" The heading stayed \"Book\" while GET /api/resources/<thames id> was held. Every other loading state of the eight screens passed, and so did every other book state.",
+  "root_cause": "The book screen has nothing to name the resource with while its read is held. The field went unchecked until F11 put the page-header region in parity's scope. (1) Code: Book's `resource` signal starts null (src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts:55) and is set only from the answer to `resources.get(id)` (book.ts:275-283, which calls resources.service.ts:124-126, an uncached GET /api/resources/{id}). The header therefore falls back to 'Book' (book.html:31), with only 'Times are UK time.' as its meta (book.html:42-44). Find's result link passes only ids and the slot as query parameters (features/bookings/find/find.html:188-189), even though Find already holds the full `Resource` from availability (resources.service.ts:89-93). The signed loading page draws the full header, with 'Thames', '6 / 8' and 'Room · London office · L4 · Times are UK time.' (docs/design/screens/book/loading.html:36-40). screen.json pins 'Thames' as a loading page-header fixture field (docs/design/screens/book/screen.json:349-354). (2) Why it passed on main: parity checks only the regions of DAG nodes that are done or in_progress (tests/Aries.Bookings.Web.UiCheck/support/fixture.ts:115-119). The only node that puts `page-header` in scope for book is F11 (docs/plans/build.dag.yaml:356-357). F11 is pending on main and in_progress at HEAD (build.dag.yaml:363), so on main the page-header was never compared and the gap could not show. The F11 diff (parent Shell route, onSameUrlNavigation 'reload', runGuardsAndResolvers 'always', <main> to <div class=\"s-page\">) did not change how Book gets its resource. Find is unchanged, the hold matches the same two reads, and the snapshot shows the held state rendered correctly inside the shell's main. Those router changes are not the cause. Also: the briefs did not name the tests this scope change turns on. 01-web-tester.md:59 says only 'the page-header region is in scope'. It did not ask the tester to run the existing parity states with page-header newly in scope, or to list the check-6 fields that now fail, so red never named book · loading. 02-web-builder.md:74 says pages change shape 'only where the shell is added', which steered the builder away from page-header content. The builder then reported these two failures in two full runs and still returned green (1-evidence.md:27-28).",
+  "root_cause_kind": "code",
+  "root_cause_key": "book-loading-header-has-no-resource-until-held-read-answers",
+  "layer": "web",
+  "files": [
+    "src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts:55",
+    "src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts:275",
+    "src/Aries.Bookings.Web/src/app/features/bookings/book/book.html:31",
+    "src/Aries.Bookings.Web/src/app/features/bookings/book/book.html:42",
+    "src/Aries.Bookings.Web/src/app/features/bookings/find/find.html:188",
+    "src/Aries.Bookings.Web/src/app/core/api/resources.service.ts:124",
+    "docs/design/screens/book/loading.html:36",
+    "docs/design/screens/book/screen.json:350",
+    "tests/Aries.Bookings.Web.UiCheck/support/fixture.ts:115",
+    "tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts:71",
+    "docs/plans/build.dag.yaml:357"
+  ],
+  "proposed_fix": "Give the book screen the resource Find already has, so the page header can be drawn before the resource read answers. On Find's 'Book <name>' result link, also pass that result's Resource (from the availability answer) to the book route as router navigation state, next to the existing query parameters. In Book, when the component is created, read that state. If its resource id equals the resourceId query parameter, seed the `resource` signal with it so the header shows the name, the people/seats fit and the type · location meta. Book still sends its one GET /api/resources/{id}, keeps the booking-form region in its loading state until that read answers, and replaces the seeded value with the API's answer. Ignore state whose id does not match, and keep today's 'Book' fallback when the page is opened directly with no state. Do not use the session cache for this: availability is never cached (web-architecture C5a), and the reach holds GET /api/resources as well. Leave the parity test, screen.json and the signed page unchanged. After the fix, run the full UiCheck without the failure limit, so the 16 tests that did not run in this run report too.",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F11-1.1",
+      "rule_id": "A11Y-1",
+      "effect": "tightens",
+      "given": "The seeded e2e app with Sam (Member) on Find with the Thames search (Room, Tue 24/11/2026 15:00–16:00 London time, 6 people, Screen), and GET /api/resources/<thames id> and GET /api/resources both held at the sink",
+      "when": "He clicks 'Book Thames' in the results region at 1440 and at 390, and the held resource read has been sent",
+      "then": "The page-header region's h1 reads 'Thames', its fit reads '6 / 8 people / seats', its meta reads what the ready state shows from the API, 'Room · London office · L4, 8 seats · Times are UK time.', the booking-form region still shows its loading state, and parity `book · loading · 1440` and `book · loading · 390` pass",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F11-1.2",
+      "rule_id": "A11Y-1",
+      "effect": "tightens",
+      "given": "Book created for /book?resourceId=<thames id>&start=2026-11-24T15:00:00.000Z&end=2026-11-24T16:00:00.000Z&attendees=6, with ResourcesService.get not yet answered",
+      "when": "It is opened (a) with navigation state carrying Find's Thames resource, (b) with state carrying Kew's resource, (c) with no state, and then the GET answers with the API's Thames",
+      "then": "(a) the h1 reads 'Thames' before the answer; (b) and (c) the h1 reads 'Book' before the answer; in every case exactly one GET /api/resources/<thames id> is sent, and after the answer the header shows the API's name and meta",
+      "testable": true,
+      "untestable_reason": null
+    }
+  ],
+  "brief_fix": null,
+  "spec_fix": null,
+  "tags": [
+    "web",
+    "book",
+    "find",
+    "page-header",
+    "parity",
+    "loading-state",
+    "regions-in-scope",
+    "app-shell"
+  ],
+  "lesson": "When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.",
+  "orchestrator_notes": [
+    "2026-11-20 · F11-1.1 meta amended by the orchestrator on David's overnight authority (decisions on recommendation): the signed page's 'L4' comes from seed.json floor, a field the API does not have; the app shows the API description 'L4, 8 seats' in every book state since F4. The loading header now has to match the ready header. The signed-page vs API meta gap is an open decision for David (a floor field, or re-signing the page), outside F11."
+  ]
+}
diff --git a/docs/trace/F11/findings/2-evidence.md b/docs/trace/F11/findings/2-evidence.md
new file mode 100644
index 0000000..327ee58
--- /dev/null
+++ b/docs/trace/F11/findings/2-evidence.md
@@ -0,0 +1,44 @@
+# F11 finding 2 · evidence
+
+Source: gate g4 (`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`), HEAD 514bfea
+(`feat(F11): green for finding 1`), run folder `artifacts/e2e-runs/2026-11-20T02-28-16-936Z` (raw copy kept,
+ignored). The host's Avast Web Shield has David's exception for `127.0.0.1` (bug2/5).
+
+```text
+2026-11-20T02:31:57Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 177 passed (3.3m) ) · exit 1 · HEAD 514bfea
+  ✘    2 [1440] › support\suite.ts:19:7 › admin-resources · ready · 1440 (30.1s)
+  ✘    1 [1440] › support\suite.ts:19:7 › admin-resource · ready · 1440 (31.2s)
+  2 failed
+  16 did not run      (the journeys project, which depends on 1440 and 390)
+```
+
+Both are 30 s test timeouts. Test 2's stack ends in `signInThroughPicker` (`support/app.ts:44`, via `signedInAs`,
+`parity/admin-resources.spec.ts:28`). Tests 1 and 2 were the first tests of the run's first workers.
+
+The same two tests failed once in the web builder's first full run in green round 1 (`02-web-builder.md`'s report,
+summarised in `1-evidence.md`), passed alone and in the next run, and passed in the sweep of 02:11 (179 run, only
+book · loading failed).
+
+## Host network filter in the window (read-only, Avast logs; no machine details)
+
+StreamFilter.log logs each request to the app as `URL excluded from scanning: http://127.0.0.1:53913/<path>` (the
+exception works for scanning). Requests in the first minute, in 10 s steps:
+
+| Time (UTC) | Request |
+|---|---|
+| 02:28:23.503–.607 | /sign-in, main.js, styles.css, /api/demo-accounts, font |
+| 02:28:25.758–.778 | /sign-in (×2), main.js (×2), styles.css |
+| 02:28:35.783 | styles.css, font |
+| 02:28:45.793–46.019 | /api/demo-accounts, font, /api/demo-sessions |
+| 02:28:55.798–.927 | /api/demo-accounts, /admin/resources/<id>, main.js, styles.css, font, /api/resources/<id> |
+
+FilterEngine.log (NsfFE) in the same window: `NsfDC:PWB Write Inject command for connection … failed with code`
+at 02:28:24.262 (0x4d4), 02:28:35.809 (0x40), 02:28:45.795 (0x4d4), 02:28:45.816 (0x40), 02:28:55.954 (0x4d4),
+02:29:20.674 (0x4d4). The passing sweep window (02:11:40–02:13:30) has five of the same lines (02:11:54.700,
+02:12:05.649, 02:12:05.672, 02:12:56.279, 02:13:18.323).
+
+The 10 s steps match bug2/5's "shared 10 s clock" (`docs/trace/bug2/findings/5.json`).
+
+Files: `2-evidence/e2e.log`, `2-evidence/parity-admin-resource{,s}-…-ready-·-1440-1440.error-context.md`,
+`2-evidence/api.stdout.log`, `2-evidence/api.stderr.log` (paths as `<repo>`; machine and user names searched for,
+none present).
diff --git a/docs/trace/F11/findings/2.json b/docs/trace/F11/findings/2.json
new file mode 100644
index 0000000..4db1d83
--- /dev/null
+++ b/docs/trace/F11/findings/2.json
@@ -0,0 +1,90 @@
+{
+  "schema_version": 1,
+  "id": "F11/2",
+  "node": "F11",
+  "k": 2,
+  "rules": [
+    "USER-2",
+    "A11Y-1"
+  ],
+  "status": "fixed",
+  "source": "gate",
+  "source_ref": "g4 (gates.log line 2026-11-20T02:31:57Z, HEAD 514bfea), findings/2-evidence.md incl. the host filter table, 2-evidence/e2e.log, both error contexts, api.stdout.log, api.stderr.log",
+  "what_failed": "Expected the full UiCheck run (npm run e2e -- --ignore-snapshots) to pass 195 of 195 after green for F11/1. It passed 177, failed 2 and did not run 16, then exited 1. Both failures hit the 30 s test timeout and were the first test on each of the run's first two workers (e2e.log:44-45). Test 2, 'admin-resources · ready · 1440', was still on /sign-in showing 'Loading the demo accounts' with an empty list (admin-resources error-context.md:27-28). The error it reported was the finally block, 'browserContext.close: Target page, context or browser has been closed' at support/app.ts:44 (e2e.log:243-256). Test 1, 'admin-resource · ready · 1440', did get through sign-in, but it was still drawing Board Room ready when its 30 s ran out (admin-resource error-context.md:60-61). The same pair failed once in green round 1's first full run and passed in later runs.",
+  "root_cause": "The time was lost on the host's network path, not in F11's code or the tests. The host filter still handles every loopback request even with the 127.0.0.1 scanning exception, and in this window it let them through in steps on a 10 s clock. This is the cause bug2/5 named (docs/trace/bug2/findings/5.json:13). The Web Shield exception in place since then only turns off content scanning. It does not take the filter out of the connection path. (1) The filter still sees every request. StreamFilter.log logs each request to the app as 'URL excluded from scanning: http://127.0.0.1:53913/<path>' (2-evidence.md:24-25). (2) Requests reach it on a 10.0 s grid: 02:28:25.758, 02:28:35.783, 02:28:45.793 and 02:28:55.798 (2-evidence.md:27-33). The grid holds static files too. At 25.758 two /sign-in and two main.js went through but only one styles.css. The second styles.css and the font went through only at 35.783. Static files are served by UseStaticFiles (src/Aries.Bookings.Api/Program.cs:73-74), before the rate limiter, auth and controllers (:75-79). So no API code, Angular router option or test wait can hold a stylesheet for 10 s. (3) FilterEngine.log has 'Write Inject command for connection … failed' at 02:28:35.809, 02:28:45.795, 02:28:45.816 and 02:28:55.954 (2-evidence.md:35-38), each within about 30 ms of a step. (4) The sign-in sequence fits that grid. The /sign-in at 02:28:23.5 is the global setup's secure-context check (tests/Aries.Bookings.Web.UiCheck/support/global-setup.ts:17). The two workers' /sign-in loads follow at 25.758. One worker's GET /api/demo-accounts and POST /api/demo-sessions pass only at 45.793 to 46.019; that is test 1, which then reached /admin/resources/<id> and its read at 55.798 to .927, too late for its 30 s. The other worker's /api/demo-accounts shows up only at 55.798, about 30 s after its /sign-in, so test 2 timed out waiting at the picker click (support/app.ts:39). The API logged only its start-up lines, and stderr is empty (2-evidence/api.stdout.log:1-8). F11 is cleared on the sign-in path. I had no shell to run git diff main...HEAD, so I compared HEAD's files with the main checkout's (refs/heads/main). support/app.ts:32-75 is the same on both. sign-in.ts:61-69 (the demo-accounts read) is the same. The sign-in route is still a top-level route with no guard and no runGuardsAndResolvers, outside the Shell (src/Aries.Bookings.Web/src/app/app.routes.ts:21). The new onSameUrlNavigation: 'reload' (src/Aries.Bookings.Web/src/app/app.config.ts:14) acts only on a navigation to the URL already shown. Sign-in is a full page load (support/app.ts:37) followed by navigateByUrl to /find (sign-in.ts:106), so it never applies. What is still unproven: which part of the filter applies the 10 s clock, and why it hits the first connections of freshly launched Chromium processes. bug2's two stalls were also the first two tests on new workers. The passing sweep at 02:11 had five of the same inject-failure lines with no failed test, so those lines alone do not predict a failure. bug2-5.1's loopback probe, which would prove a stall the API takes no part in, has not been built (tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs:173-191 starts no probe). A second, smaller issue, which is not a new finding because bug2-5.2 already holds it: the goto at support/app.ts:37 and the click at :39 still have no limit of their own. So a held sign-in again reads as an anonymous 30 s timeout, and the error points at context.close at :44 instead of the request that was held.",
+  "root_cause_kind": "environment",
+  "root_cause_key": "e2e-host-cross-process-stall-on-10s-grid-not-api-code",
+  "layer": "tests",
+  "files": [
+    "docs/trace/F11/findings/2-evidence.md:24",
+    "docs/trace/F11/findings/2-evidence.md:27",
+    "docs/trace/F11/findings/2-evidence.md:35",
+    "docs/trace/F11/findings/2-evidence/e2e.log:44",
+    "docs/trace/F11/findings/2-evidence/e2e.log:243",
+    "docs/trace/F11/findings/2-evidence/parity-admin-resources-admin-resources-·-ready-·-1440-1440.error-context.md:27",
+    "docs/trace/F11/findings/2-evidence/parity-admin-resource-admin-resource-·-ready-·-1440-1440.error-context.md:60",
+    "docs/trace/F11/findings/2-evidence/api.stdout.log:1",
+    "docs/trace/bug2/findings/5.json:13",
+    "src/Aries.Bookings.Api/Program.cs:73",
+    "src/Aries.Bookings.Web/src/app/app.routes.ts:21",
+    "src/Aries.Bookings.Web/src/app/app.config.ts:14",
+    "src/Aries.Bookings.Web/src/app/features/sign-in/sign-in/sign-in.ts:62",
+    "src/Aries.Bookings.Web/src/app/features/sign-in/sign-in/sign-in.ts:106",
+    "tests/Aries.Bookings.Web.UiCheck/support/global-setup.ts:17",
+    "tests/Aries.Bookings.Web.UiCheck/support/app.ts:37",
+    "tests/Aries.Bookings.Web.UiCheck/support/app.ts:39",
+    "tests/Aries.Bookings.Web.UiCheck/support/app.ts:44",
+    "tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs:173"
+  ],
+  "proposed_fix": "No change to F11's production code. Leave the shell, the routes and the router options as they are, since the sign-in path does not go through them. Do not raise the test timeout, add retries or mark the two tests flaky. Step 1, for David, since it is his host: the scanning exception for 127.0.0.1 did not take loopback out of the filter. Take loopback out of the filter's interception altogether, not only out of scanning. For example, exclude the test processes (the API's dotnet process, node and Playwright's Chromium) from Web Shield's traffic interception, or turn the Web Shield off for a g4 run. Then run g4 three times at the same HEAD. Step 2, in the UiCheck project only (no package, no production code), build bug2/5's two criteria on F11 unless bug2 lands them on main first, in which case F11 takes them from main. (a) scripts/e2e.mjs writes probe.log in the run's folder. It probes the API's /health and a small loopback server of its own every 500 ms, and on a failed run it prints each target's longest gap. The next stall then shows whether a target that shares nothing with the API stalls too. (b) In support/app.ts, signInThroughPicker gives the goto('/sign-in') and the wait for the demo-picker button each a limit of about 10 s inside the 30 s test. Past the limit it throws one error that names the role, the page URL and each same-origin request still waiting, with its path and how long it waited. The error then names the held request instead of 'Test timeout of 30000ms exceeded' or the context.close at :44. The F3/2 session wait (app.ts:40) stays as it is.",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F11-2.1",
+      "rule_id": "USER-2",
+      "effect": "tightens",
+      "given": "a UiCheck worker that has not signed in as Admin yet, and a sign-in context whose GET /api/demo-accounts is sent to a sink that never answers, as hold() does. In a second case, the request held is the main bundle, main-*.js",
+      "when": "signedInAs(page, 'Admin') runs, so signInThroughPicker opens /sign-in and waits for 'Sign in as Admin' in the demo picker",
+      "then": "it fails within 12 s, well under the 30 s test timeout, with one error that names Admin, the /sign-in URL and the held request's path as sent with no answer after about 10 s: /api/demo-accounts in the first case, /main-*.js in the second. In neither case is the failure 'Test timeout of 30000ms exceeded' or 'browserContext.close: Target page, context or browser has been closed'",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F11-2.2",
+      "rule_id": "USER-2",
+      "effect": "adds",
+      "given": "npm run e2e -- --ignore-snapshots run against the seeded app on the local Docker Postgres path",
+      "when": "the run ends, passed or failed, and its folder artifacts/e2e-runs/<UTC timestamp>/ is read",
+      "then": "the folder holds probe.log, whose lines run from the first 200 from /health until the API was stopped, at most about 500 ms apart, for two targets: the API's GET /health and a loopback HTTP server that e2e.mjs started itself. Each line has a UTC time, the target, a status or 'no answer', and the elapsed ms. No line holds a token, the seed password, the signing key or a connection string. When a test failed, the console names each target's longest gap with its UTC start",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F11-2.3",
+      "rule_id": "USER-2",
+      "effect": "tightens",
+      "given": "the host with loopback taken out of the network filter's interception (not only out of its scanning), at HEAD 514bfea",
+      "when": "g4 (npm run e2e -- --ignore-snapshots) runs three times in a row",
+      "then": "each run passes 195 of 195, including 'admin-resource · ready · 1440' and 'admin-resources · ready · 1440' as the first tests of the first workers, and the filter's StreamFilter.log has no lines for http://127.0.0.1:<run port> in any run's window",
+      "testable": false,
+      "untestable_reason": "The cause is the host's network filter configuration, which lives outside the repo. Only reruns of the gate on David's machine after he changes it can show it, not a test a tester can write against HEAD."
+    }
+  ],
+  "brief_fix": null,
+  "spec_fix": null,
+  "tags": [
+    "tests",
+    "e2e",
+    "uicheck",
+    "environment",
+    "windows-host",
+    "loopback",
+    "network-filter",
+    "sign-in",
+    "demo-picker",
+    "timeout",
+    "flaky",
+    "parallel-workers"
+  ],
+  "lesson": "When an e2e sign-in stall comes back after a host-filter scanning exception, look in the filter's own log for loopback requests on a 10 s grid before you suspect app code, because a scanning exception does not take loopback out of the filter's path."
+}
diff --git a/docs/trace/F11/findings/3-evidence.md b/docs/trace/F11/findings/3-evidence.md
new file mode 100644
index 0000000..d600552
--- /dev/null
+++ b/docs/trace/F11/findings/3-evidence.md
@@ -0,0 +1,31 @@
+# F11 finding 3 · evidence
+
+Source: gate g4, the one retry FAIL-1 allows after F11/2 (environment), HEAD 0bd42ea (code as 514bfea), run folder
+`artifacts/e2e-runs/2026-11-20T02-38-19-883Z` (raw copy kept, ignored).
+
+```text
+2026-11-20T02:41:10Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 193 passed (2.5m) ) · exit 1 · HEAD 0bd42ea
+  ✘  188 [journeys] › journeys\app-shell.spec.ts:98:1 › A11Y-1 · app-shell · Sam on /bookings at 390: Tab from the top focuses the skip link, Enter moves focus to the shell’s main, and the next Tab reaches the booking list’s first control, not a nav link (15.3s)
+  ✘  195 [journeys] › journeys\app-shell.spec.ts:133:1 › USER-2 · app-shell · Sam signs out from /bookings: … (15.4s)
+  2 failed
+  193 passed (2.5m)
+```
+
+Both fail on the same step:
+
+```text
+Error: GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn
+expect(locator).toHaveCount(expected) failed
+Locator:  locator('[data-region="booking-list"] [data-comp^="booking-card"]')
+Expected: 9
+Received: 10
+  33 × locator resolved to 10 elements
+```
+
+Every parity test passed in this run (no sign-in stall). The web builder's report for green round 2
+(`06-web-builder.md`) saw `USER-2 · app-shell · Sam signs out` fail the same way once (expected 9, got 10) and pass
+in its next run. The journeys project runs its specs against one seeded app (`journeys/member-books.spec.ts` and
+`journeys/clash-alternative.spec.ts` book as a Member).
+
+Files: `3-evidence/e2e.log`, the two error contexts, `3-evidence/api.stdout.log`, `3-evidence/api.stderr.log`
+(paths as `<repo>`; machine and user names searched for, none present).
diff --git a/docs/trace/F11/findings/3.json b/docs/trace/F11/findings/3.json
new file mode 100644
index 0000000..9e74dad
--- /dev/null
+++ b/docs/trace/F11/findings/3.json
@@ -0,0 +1,86 @@
+{
+  "schema_version": 1,
+  "id": "F11/3",
+  "node": "F11",
+  "k": 3,
+  "rules": [
+    "A11Y-1",
+    "USER-2"
+  ],
+  "status": "fixed",
+  "source": "gate",
+  "source_ref": "g4 retry at HEAD 0bd42ea (code as 514bfea), run artifacts/e2e-runs/2026-11-20T02-38-19-883Z: 193 passed, 2 failed, journeys/app-shell.spec.ts:98 and :133 (docs/trace/F11/findings/3-evidence.md)",
+  "what_failed": "Two F11 journeys failed on the same reach step, before checking anything they exist to check. These were app-shell.spec.ts:98 (A11Y-1, the skip link and the Tab at 390, F4-6.3) and :133 (USER-2, Sign out, F4-6.4). The step expects exactly 9 cards matching [data-region=\"booking-list\"] [data-comp^=\"booking-card\"] on Sam's /bookings and saw 10 for the whole 15 s READ_LIMIT (3-evidence/e2e.log:243-261, 281-299). The same file's 1440 tests at :66 and :80 passed in the same run, and so did every parity test. The web builder saw :133 fail the same way once in green round 2, then pass.",
+  "root_cause": "This is a test defect. The F11 journeys count every card in Sam's My bookings and expect the seed's total. But the journeys project shares one database, and other journeys book for Sam on it. samOnMyBookings (app-shell.spec.ts:24-30) and the sign-out test (app-shell.spec.ts:141-142) both wait with toHaveCount(9) on the bookingCards locator (app-shell.spec.ts:19). That locator matches the cards in both lists, upcoming and past. My bookings reads each list with pageSize 5 (src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.ts:12, :91, :97). The seed gives Sam 4 upcoming and 111 past bookings, so the screen draws 4 + 5 = 9 cards only while nobody has booked for Sam. Every booking any journey adds for him in the future fills the upcoming page, and the count stops at 5 + 5 = 10. The extra bookings come from two other journeys on the same server. e2e C1 says one server and one fresh database serve the whole run (docs/contracts/e2e.md:44). First, clash-alternative's BOOK-9 test books Thames for Sam, Tue 24/11/2026 13:00-14:00 London, and gets a 201 (clash-alternative.spec.ts:53-60). Second, member-books books Focus Pod 2 for him, moves it and cancels it (member-books.spec.ts:57-74, :108-139). That booking stays in his upcoming list with the status Cancelled. The two failure snapshots show both. In the :98 failure, 'Upcoming · 5' (error-context A11Y-1...md:63) includes the new Thames card /bookings/01a207d9-2100-7c45-a35b-3831602d1503 'Team workshop' (:91-97). In the :133 failure, 'Upcoming · 6' and '1-5 of 6 upcoming bookings' (USER-2...md:63, :153) also include the cancelled Focus Pod 2 'Pairing session' (:108-117). That pushes the seed's 832 onto page 2, and the card count is again 10. The order explains why only these two tests failed. playwright.config.ts:20-22 sets workers 2 and fullyParallel false, so whole files go to two workers. The app-shell file ran on one worker and the writing journeys on the other (e2e.log:225-238). The tests at :66 (#182) and :80 (#186) read the list before clash-alternative's BOOK-9 test (#185) had booked. The test at :98 (#188) read it after #185, and the test at :133 (#195) read it after member-books had finished (#189-193). The config comment says this directly: the journeys share the database with each other in no fixed order, and each must find its own writes by id (playwright.config.ts:54-57). The tester's own header comment says app-shell writes nothing but a sign-in (app-shell.spec.ts:11). That is true, but it ignores what the other journeys write. The config's own proof, a --workers=1 run, cannot catch this. One worker runs the files alphabetically, so app-shell always runs before clash-alternative and member-books and passes. The brief is not the cause. 01-web-tester.md:24-34 never asks for a count, and the tester picked 9. The brief did leave out F4/7's lesson (01-web-tester.md:73-84 lists F4/6 and F4/3 but not F4/7). The shared-database rule was still in the config the tester runs. Code, environment and harness are ruled out: the run had no stall, and every card shown is a real, correct booking.",
+  "root_cause_kind": "test",
+  "root_cause_key": "journey-reach-counts-shared-list-against-seed-total-on-shared-db",
+  "layer": "web",
+  "files": [
+    "tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:11",
+    "tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:19",
+    "tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:28",
+    "tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:29",
+    "tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:141",
+    "tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:142",
+    "tests/Aries.Bookings.Web.UiCheck/journeys/clash-alternative.spec.ts:53",
+    "tests/Aries.Bookings.Web.UiCheck/journeys/member-books.spec.ts:57",
+    "tests/Aries.Bookings.Web.UiCheck/journeys/member-books.spec.ts:124",
+    "tests/Aries.Bookings.Web.UiCheck/playwright.config.ts:20",
+    "tests/Aries.Bookings.Web.UiCheck/playwright.config.ts:54",
+    "src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.ts:12",
+    "docs/contracts/e2e.md:44",
+    "docs/trace/F11/findings/3-evidence/journeys-app-shell-A11Y-1--c612d-irst-control-not-a-nav-link-journeys.error-context.md:63",
+    "docs/trace/F11/findings/3-evidence/journeys-app-shell-USER-2--9b795-th-no-GET-api-bookings-sent-journeys.error-context.md:153"
+  ],
+  "proposed_fix": "Send this to the web-tester. Only app-shell.spec.ts changes; no production code changes. This finding is the leave to change that test after its red commit. Replace the exact count of 9 in samOnMyBookings and in the sign-out test's own reach. The new reach should wait for things no other journey can change. (1) Both GET /api/bookings reads answer 200 within READ_LIMIT, each with its own named error. Upcoming is from=2026-11-23 sort=start; past is to=2026-11-22 sort=-start. (2) The upcoming list's first card links to the seed's /bookings/00000000-0000-4000-8000-400000000838 (Focus Pod 1, Mon 23/11/2026 10:15-11:15, 'Interview prep'). (3) The past list's first card links to the seed's /bookings/00000000-0000-4000-8000-400000000774 (Kew, Fri 20/11/2026 17:30-18:30). These anchors hold because every journey books on or after 24/11/2026 and none writes a past booking. They prove the screen is ready and is Sam's. If a lower bound is wanted, check at least one card in each list, never an exact total. Keep every later assertion as it is: the one main holding every data-region, the banner and the Primary nav, axe with no landmark-* violation (F4-6.2), and the Tab after the skip link landing on the booking list's first control, which with this reach is the 838 card's link (F4-6.3). Also keep the sign-out checks unchanged: no session in sessionStorage, no shell on /sign-in, the redirect to /sign-in?returnUrl=%2Fbookings, and no GET /api/bookings (F4-6.4). Correct the header comment at app-shell.spec.ts:7-11 to say that other journeys write to Sam's list while this file runs. Prove the fix two ways. First, run the full npm run e2e -- --ignore-snapshots with 2 workers. Second, do one red-proof run in which a booking for Sam is written through the API before the app-shell tests read /bookings. A --workers=1 run cannot be the proof, because alphabetical order always puts app-shell before clash-alternative and member-books.",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F11-3.1",
+      "rule_id": "A11Y-1",
+      "effect": "tightens",
+      "given": "The seeded e2e app (Clock:FixedNow 2026-11-23T10:00:00Z). Sam Okafor already has a booking beyond the seed's: Thames, Tue 24/11/2026 13:00-14:00 London, Active, written through POST /api/bookings before the app-shell journey reads /bookings, as clash-alternative's BOOK-9 test does. 'Upcoming · 5' therefore draws 5 upcoming cards and 5 past cards.",
+      "when": "app-shell.spec.ts:98 runs at 390: Sam signs in through the demo picker, opens /bookings, Tab from the top, Enter on the skip link, then Tab",
+      "then": "The reach step passes without counting cards: both GET /api/bookings reads answered 200, the first upcoming card links to /bookings/00000000-0000-4000-8000-400000000838, and the first past card links to /bookings/00000000-0000-4000-8000-400000000774. The first Tab focuses 'Skip to main content'. Enter moves focus to the shell's main. The next Tab focuses the booking list's first control (the 838 card's link), not a link in the nav named Primary.",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F11-3.2",
+      "rule_id": "USER-2",
+      "effect": "tightens",
+      "given": "The same seeded app. Sam's upcoming list holds 6 bookings: the seed's 4, the Thames 24/11/2026 13:00-14:00 booking, and Focus Pod 2 24/11/2026 15:00-16:00 cancelled by Sam ('1-5 of 6 upcoming bookings'), as after clash-alternative and member-books.",
+      "when": "app-shell.spec.ts:133 runs: Sam signs in on /sign-in through the demo picker, opens /bookings, clicks Sign out, then opens /bookings again",
+      "then": "The reach step passes on the same order-proof anchors (both reads answered 200, 838 first in upcoming, 774 first in past) whatever earlier journeys booked. After Sign out, sessionStorage has no aries.session. /sign-in draws the demo picker with no banner, no Primary nav, no skip link and no Sign out. /bookings redirects to /sign-in?returnUrl=%2Fbookings with no GET /api/bookings sent.",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F11-3.3",
+      "rule_id": "A11Y-1",
+      "effect": "tightens",
+      "given": "the full UiCheck run, npm run e2e -- --ignore-snapshots (workers 2, the journeys project after both parity projects, either file order across the two workers)",
+      "when": "the app-shell journeys at :66, :80, :98 and :133 read Sam's /bookings before, between, or after clash-alternative and member-books write for him",
+      "then": "none of the four app-shell journeys has an exact total of booking cards in its reach, and all four pass; the run ends with 195 passed and 0 failed",
+      "testable": true,
+      "untestable_reason": null
+    }
+  ],
+  "brief_fix": null,
+  "spec_fix": null,
+  "tags": [
+    "web",
+    "tests",
+    "uicheck",
+    "e2e",
+    "journeys",
+    "shared-database",
+    "test-isolation",
+    "order-dependence",
+    "pagination",
+    "app-shell",
+    "a11y-1",
+    "user-2"
+  ],
+  "lesson": "Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically."
+}
diff --git a/docs/trace/F11/findings/4-evidence.md b/docs/trace/F11/findings/4-evidence.md
new file mode 100644
index 0000000..4da41fd
--- /dev/null
+++ b/docs/trace/F11/findings/4-evidence.md
@@ -0,0 +1,37 @@
+# F11 finding 4 · evidence
+
+Source: blind review round 1, `docs/trace/F11/verdicts/1-reviewer.json` (FAIL), head_sha
+d49785b3e88a5646932eef97d0e50269e9a18136, packet `docs/trace/F11/packet-1.md`. Security round 1 passed
+(`verdicts/1-security.json`).
+
+```text
+2026-11-20T03:10:19Z · review-1 · verdicts/1-reviewer.json FAIL (P1 R1 doubled s-page frame inside the shell's main; P2 R2 router options, R3 kit selectors) · verdicts/1-security.json PASS · head_sha d49785b · patch-id 357ca7add3a169015af0b098f6380ca40ae7365e · exit 1 · HEAD d49785b
+```
+
+R1 (P1, A11Y-1), verbatim from the verdict:
+
+> what: The eight screens' roots are now div.s-page (id main-<screen>) inside the shell's main. No signed shell page
+> has this, and it applies the frame's padding and max-width twice.
+>
+> why: The kit says s-page is the frame for a page drawn without the app-shell, the same frame as
+> k-app-shell__main (kit/css/data-assistant.css:92-106, 290-297). Every signed shell page puts s-stack-loose straight
+> inside main.k-app-shell__main; only sign-in uses s-page. That is screens C3 composition and design-system C7. The
+> same wrapper is at find.html:14, book.html:24, booking.html:23, not-found.html:1, admin-resource.html:49,
+> admin-resources.html:11 and admin-users.html:26. The gutters double (24+24 px at 1440, 16+16 px at 390) and the
+> content gets narrower below the header. David's baseline rulings (tests/ratchet.rulings.txt:3-10) say they cover
+> the shell's header only, so the QA shots would record a layout change he has not ruled on. The leftover
+> main-<screen> ids on non-landmark divs are misleading. Root cause is the brief: 02-web-builder.md item 4 told the
+> builder to keep s-page.
+
+P2s in the same verdict (not failing the node, listed for the investigator):
+
+- R2 (USER-2, `app.config.ts:14`): `onSameUrlNavigation: 'reload'` and `runGuardsAndResolvers: 'always'` were added;
+  no acceptance line needs them, only app.spec's /find-to-/find case; web-architecture C5 names
+  `provideRouter(routes, withComponentInputBinding())`.
+- R3 (A11Y-1, `kit/css/data-assistant.css:130`): `body:has(> .k-app-shell)` and `body > .k-app-shell` never match with
+  the shell inside `app-root`; the body keeps its default margin and the shell has no min-height. The reviewer asks
+  for the designer before the QA baselines are shot.
+
+The orchestrator's own note: item 4 of `docs/trace/F11/prompts/02-web-builder.md` reads "Change each root to a
+non-landmark element that keeps its `s-page` class and its regions, so parity's region and class checks still
+match." The orchestrator wrote that line.
diff --git a/docs/trace/F11/findings/4.json b/docs/trace/F11/findings/4.json
new file mode 100644
index 0000000..7b80f9d
--- /dev/null
+++ b/docs/trace/F11/findings/4.json
@@ -0,0 +1,83 @@
+{
+  "schema_version": 1,
+  "id": "F11/4",
+  "node": "F11",
+  "k": 4,
+  "rules": [
+    "A11Y-1"
+  ],
+  "status": "fixed",
+  "source": "reviewer",
+  "source_ref": "R1 (P1) in docs/trace/F11/verdicts/1-reviewer.json, review round 1, head_sha d49785b; P2s R2 and R3 are answered in notes",
+  "what_failed": "Each signed screen's content should sit directly inside the shell's main.k-app-shell__main, as on the signed shell pages. All eight F11 screens instead render a div.s-page with id main-<screen> as their root, inside that main. The 75rem frame and its gutters are applied twice: 24+24 px at 48rem and up, 16+16 px below. The content is narrower and further in than the signed pages under the new header. The node's QA shots would record a content layout change that David's baseline rulings do not cover, because those rulings cover the shell's header only.",
+  "root_cause": "The cause is the brief. The builder did what 02-web-builder.md item 4 told it. docs/trace/F11/prompts/02-web-builder.md:65-66 says 'Change each root to a non-landmark element that keeps its `s-page` class and its regions, so parity's region and class checks still match.' That reason is false. Parity reads only [data-region] presence and order, data-req, [data-comp], visibility and text (tests/Aries.Bookings.Web.UiCheck/parity.ts:108-173). No test reads s-page or a main-<screen> id: grep over tests/ and src/app/**/*.ts finds none. The kit says s-page is the frame of a page drawn without app-shell, on that page's own main (src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css:92-106, 119-123). That frame is identical to .k-app-shell__main: max-width 75rem, margin auto, padding sp-5 sp-5 sp-7, and sp-4 sp-4 sp-6 below 48rem (data-assistant.css:290-297, 345-347). The shell now draws that main (src/Aries.Bookings.Web/src/app/shell/shell.html:18), so the frame nests inside itself. Every signed shell page of the eight screens puts div.s-stack-loose straight inside main.k-app-shell__main, for example docs/design/screens/my-bookings/ready.html:29-30. not-found puts div.s-stack-loose s-measure there (docs/design/screens/not-found/empty.html:29-30). Only sign-in uses main.s-page (docs/design/screens/sign-in/ready.html:12). The doubled wrapper is at find.html:14, book.html:24, booking.html:23, my-bookings.html:39, not-found.html:1, admin-resource.html:49, admin-resources.html:11 and admin-users.html:26 (all under src/Aries.Bookings.Web/src/app/features/). In every file the next line is already the signed page's s-stack-loose div. The contract (docs/contracts/design-system.md:102) says only that 'a screen's own root is not a main'; it does not say what the root becomes. The brief filled that gap with the wrong answer instead of the signed pages' structure. It was probably led there by the designer preamble's W1 line '`<main>` carries `s-page`' (docs/design/screens/_preamble.md:357), which only holds for a page with no shell. R1 is confirmed as written, including its numbers.",
+  "root_cause_kind": "brief",
+  "root_cause_key": "brief-kept-s-page-frame-on-screen-root-inside-shell-main",
+  "layer": "web",
+  "files": [
+    "docs/trace/F11/prompts/02-web-builder.md:65",
+    "src/Aries.Bookings.Web/src/app/features/bookings/find/find.html:14",
+    "src/Aries.Bookings.Web/src/app/features/bookings/book/book.html:24",
+    "src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html:23",
+    "src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html:39",
+    "src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html:1",
+    "src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html:49",
+    "src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html:11",
+    "src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html:26",
+    "src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css:92",
+    "src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css:99",
+    "src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css:290",
+    "src/Aries.Bookings.Web/src/app/shell/shell.html:18",
+    "docs/design/screens/my-bookings/ready.html:29",
+    "docs/design/screens/not-found/empty.html:29",
+    "tests/Aries.Bookings.Web.UiCheck/parity.ts:121",
+    "docs/contracts/design-system.md:102",
+    "docs/design/screens/_preamble.md:357"
+  ],
+  "proposed_fix": "In each of the eight screen templates (find, book, booking, my-bookings, not-found, admin-resource, admin-resources, admin-users), remove the outer div.s-page wrapper with id main-<screen> and its closing tag. The div that is already the next line becomes the template's root element: div.s-stack-loose, or div.s-stack-loose s-measure for not-found. Nothing inside it changes, only its indent. The main-<screen> ids go with the wrapper. The skip link targets the shell's main-member or main-admin, and no code or test refers to a screen id. Do not move s-page or any frame onto the component host, and add no component styles. sign-in.html:8 and kit-sink.html:3 keep their own main.s-page with id main-sign-in or main-kit, because they draw no shell. Existing tests need no change. Parity reads regions, data-req, data-comp and text, all inside s-stack-loose, which stays. The three page.locator('main') checks (parity/admin-resource.spec.ts:144, admin-resources.spec.ts:163, booking.spec.ts:149) still see one main. The app-shell journeys (one main, skip link focus to main, the next Tab into booking-list) and app.spec.ts:47-57 (page-header inside the shell's main) hold as they are. No snapshot PNG changes, because none was taken for F11; QA takes them. By the CSS, after the fix the content frame is the one main's s-page had before F11, so the only change in the QA shots is the shell's header, which is what David's rulings cover. For the re-dispatch, item 4 of the builder brief should read: 'Remove each screen's div.s-page root and its main-<screen> id; the s-stack-loose div (not-found: s-stack-loose s-measure) becomes the root, straight inside the shell's main, as on the signed shell pages.'",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F11-4.1",
+      "rule_id": "A11Y-1",
+      "effect": "tightens",
+      "given": "The seeded e2e app at 1440 and at 390. Sam (Member) is on /find, /bookings, /bookings/<one of his booking ids>, the Book page for Thames reached from Find, and /no-such-page. Priya (Admin) is on /admin/users, /admin/resources and /admin/resources/<Board Room id>",
+      "when": "Each page has loaded",
+      "then": "The document has no element with class s-page. It has no element with id main-find, main-book, main-booking, main-my-bookings, main-not-found, main-admin-users, main-admin-resources or main-admin-resource. The routed screen's first element inside main.k-app-shell__main (through its component host) is a div whose classes are exactly 's-stack-loose', or 's-stack-loose s-measure' on not-found. There is exactly one main, with id main-member or main-admin. /sign-in and /kit still have exactly one main, which carries s-page and the id main-sign-in or main-kit, and no app-shell",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F11-4.2",
+      "rule_id": "A11Y-1",
+      "effect": "tightens",
+      "given": "Sam on /bookings ready and Priya on /admin/resources ready, at 1440 and at 390",
+      "when": "The page-header region's box and main.k-app-shell__main's box and computed padding are measured",
+      "then": "The page-header region's left edge equals main's left edge plus main's padding-left: 24 px at 1440 and 16 px at 390, within 0.5 px. Its right edge equals main's right edge minus main's padding-right, within 0.5 px. Today both offsets are doubled, 48 px and 32 px, so the check fails on HEAD",
+      "testable": true,
+      "untestable_reason": null
+    }
+  ],
+  "brief_fix": {
+    "prompt_file": "docs/trace/F11/prompts/02-web-builder.md",
+    "what_was_missing": "Item 4 (lines 63-68) told the builder to keep the s-page class on each screen's new non-landmark root, 'so parity's region and class checks still match'. Parity checks no class on the root (parity.ts:108-173). s-page is the kit's frame for a page with no shell (data-assistant.css:92-106), and it is identical to k-app-shell__main (:290-297), so keeping it nests the frame inside the shell's own frame. The brief should have named the signed shell pages' structure: the s-stack-loose div (s-stack-loose s-measure on not-found) straight inside main.k-app-shell__main, with s-page and the main-<screen> ids removed. It should also have said that s-page stays only on sign-in and kit, which keep their own main. Before stating what a test checks, the brief should cite the check's line."
+  },
+  "spec_fix": null,
+  "tags": [
+    "web",
+    "app-shell",
+    "layout",
+    "s-page",
+    "parity",
+    "design-system-c7",
+    "screens-c3",
+    "brief",
+    "qa-baselines"
+  ],
+  "lesson": "When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.",
+  "notes": [
+    "R3 (kit selectors) changes what the QA shots show, but not in the way the reviewer put it. Every shell page is affected; the margin itself is not new. body:has(> .s-page) (data-assistant.css:96) never matched on main either, because the screens' main.s-page sat inside app-root. So the 8 px user-agent body margin is already in every existing baseline, sign-in's included. With the shell, that same margin now insets the header bar 8 px from the top and both sides of the viewport. The signed pages draw the bar edge to edge, because there body:has(> .k-app-shell) matches (data-assistant.css:130-132). The missing min-height (data-assistant.css:133-135) shows nothing: :root paints --c-bg (tokens.css:79), the same colour as .k-app-shell's background (data-assistant.css:142). Recommendation: dispatch the designer for R3 before the F11 QA shots, because the eight screens are shot at QA anyway. Tell David first that a fix goes beyond 'the shell's header only': with body margin 0, every page sits 8 px higher, and at 390 the content gets 16 px wider. If the selector at :96 is fixed in the same change, sign-in moves too. He would need to widen his rulings, or accept the inset bar and leave R3 for later. Either way it must be decided before QA, or the shots record an unruled change.",
+    "R2 (router options): no acceptance line needs them. F4-6.4 goes Sign out, then /sign-in (shell.ts:58), then /bookings, a new URL at each step, so the default router runs authGuard on /bookings without either option. Only app.spec.ts:59-72 needs them: it navigates /find to /find after clearing the session. web-architecture C5 names the router setup as provideRouter(routes, withComponentInputBinding()) (docs/contracts/web-architecture.md:88). I suggest removing withRouterConfig({ onSameUrlNavigation: 'reload' }) at app.config.ts:14 and runGuardsAndResolvers: 'always' at app.routes.ts:28-35. app.spec.ts:59-72, F11's own unmerged red test, would then go to a different guarded URL after clearing the session, for example /bookings, and expect /sign-in?returnUrl=%2Fbookings with no shell. That is a separate cause (a test shape that drove the config) and a P2, so it is not one of this finding's criteria. The orchestrator can fold it into the same round.",
+    "Designer cleanup, not blocking F11: two lines in designer-owned files say the opposite of the signed shell pages and should be reworded by the designer. _preamble.md:357 says '`<main>` carries `s-page`' without saying this applies only to pages with no shell. The kit comment at data-assistant.css:92 lists not-found as a page drawn without app-shell, but not-found's signed pages draw the shell (not-found/empty.html:12)."
+  ]
+}
diff --git a/docs/trace/F11/findings/5-evidence.md b/docs/trace/F11/findings/5-evidence.md
new file mode 100644
index 0000000..94cea35
--- /dev/null
+++ b/docs/trace/F11/findings/5-evidence.md
@@ -0,0 +1,36 @@
+# F11 finding 5 · evidence
+
+Source: blind review round 3, `docs/trace/F11/verdicts/3-reviewer.json` (FAIL), head_sha
+d5d634fce6e6922a06765d5dab8ec0db7ea8afb7, packet `docs/trace/F11/packet-3.md`. Security round 3 passed
+(`verdicts/3-security.json`).
+
+```text
+2026-11-20T12:27:04Z · review-3 · verdicts/3-reviewer.json FAIL (P1 R1 kit CSS changed without audit-kit or the screens audit; P2 R2 dead sink code in sign-in-hold.spec, R3 e2e-probe.test overwrites e2e.json) · verdicts/3-security.json PASS · head_sha d5d634f · patch-id 413f821314dd041733335a3b938d60a7ae37ec68 · exit 1 · HEAD d5d634f
+```
+
+R1 (P1, A11Y-1), verbatim from the verdict:
+
+> what: Kit CSS changed after D3 (ee7ee3d: s-page and app-shell body rules, :98 and :134-139) without audit-kit.mjs or
+> the screens audit re-run, and no test in the suite checks the new rules.
+>
+> why: design-system C12 and screens C9: after D3 any kit CSS change is a design change and both audits re-run. C11
+> calls audit-kit A11Y-1's check for the kit, and the A11Y-1 row names the kit and screens audits. gates.log 12:07:32
+> says it was not run (no node_modules). Reading the diff, the old selectors are kept and no colour is added, so I
+> expect both audits to pass. The fix is to run them, not to change code.
+
+The gates.log line it cites:
+
+```text
+2026-11-20T12:07:32Z · kit-R3 · roles check designer (whole tree) ok; designer's e2e 203/203 and build 609.65 kB reported, re-run in g1-g4 next; audit-kit not run (its node_modules are not installed in this worktree) · exit 0 · HEAD 751829b
+```
+
+P2s in the same verdict (they do not fail the node):
+
+- R2 (USER-2, `runner/sign-in-hold.spec.ts:99`): after a856137, `serveStandIn`'s `sinkOrigin` is unused and `openSink`
+  (:67-94, opened :117) holds nothing; comments :14-15 and :113 still describe a sink; :9 cites `support/app.ts:44`,
+  now :131.
+- R3 (USER-2, `scripts/e2e-probe.test.mjs:134`): its two runs go through `e2e.mjs:218-221`, which copies a 1-2 test
+  report over `artifacts/test-results/e2e.json`, the file the ratchet and QA read; only gate order keeps it safe.
+
+The orchestrator's own note: the designer reported audit-kit could not run, and the orchestrator logged it and went on
+to the gates without running either audit itself.
diff --git a/docs/trace/F11/findings/5.json b/docs/trace/F11/findings/5.json
new file mode 100644
index 0000000..dad9c4b
--- /dev/null
+++ b/docs/trace/F11/findings/5.json
@@ -0,0 +1,75 @@
+{
+  "schema_version": 1,
+  "id": "F11/5",
+  "node": "F11",
+  "k": 5,
+  "rules": [
+    "A11Y-1"
+  ],
+  "status": "fixed",
+  "source": "reviewer",
+  "source_ref": "R1 (P1) in docs/trace/F11/verdicts/3-reviewer.json, review round 3, head_sha d5d634f; P2s R2 and R3 are answered in notes",
+  "what_failed": "Commit ee7ee3d changed kit CSS after D3: data-assistant.css:98 and :134-139 widen the body rules for s-page and app-shell. design-system C12 and screens C9 then require audit-kit.mjs and the screens audit over every screen to run again. Neither ran. gates.log:80 records 'audit-kit not run (its node_modules are not installed in this worktree)' with exit 0, and the loop went on to g1-g5 and review.",
+  "root_cause": "The cause is the harness. Nothing in the /feature loop runs the design audits after a kit change, and the one agent told to run them is not allowed to install what they need. The contracts are clear. docs/contracts/design-system.md:192-193 says 'After D3, any change to tokens.css, the kit CSS or the fonts is a design change. It follows screens C9: both audits re-run'. docs/contracts/screens.md:158-159 says 'a kit CSS change re-runs audit-kit.mjs and the audit over every screen'. design-system.md:164 and screens.md:80 name these audits as A11Y-1's checks for the kit and the screens. The /feature gate table has only g1-g5: build, lint, unit, API, e2e and ratchet (.claude/skills/feature/SKILL.md:93-99). It has no design-audit gate, so the rule at SKILL.md:22-23 ('A gate with no result is a FAIL') never applied, and the orchestrator logged the skipped audit as exit 0 (gates.log:80). The designer agent file runs audit-kit only in the F1 kit stage (.claude/agents/designer.md:43). The feature-node stage at :48-50 names no audit, and :71 forbids 'npm install'. So the designer could only report that the audit could not run. The audits need .claude/scripts/design/node_modules, which holds @playwright/test, @axe-core/playwright and lucide-static 1.67.0 (audit-kit.mjs:4, audit-kit.mjs:84-86, audit-screens.mjs:134-135). That folder is not installed in this worktree or in the main checkout. The brief made it worse: docs/trace/F11/prompts/20-designer.md:34-37 asked only for e2e and the build and did not mention C12. That alone was not the cause, because the designer could not have installed the dependencies anyway. R1 is confirmed as written. From the CSS, the sink and the signed pages should render as before: the old selectors are kept as the first branch of each rule (:98, :134, :137), no colour or k-* root is added, and the sink's body has a plain main (audit-kit.mjs:76). So both audits are expected to pass.",
+  "root_cause_kind": "harness",
+  "root_cause_key": "kit-css-change-in-feature-loop-has-no-design-audit-gate",
+  "layer": "harness",
+  "files": [
+    ".claude/skills/feature/SKILL.md:93",
+    ".claude/skills/feature/SKILL.md:22",
+    ".claude/agents/designer.md:43",
+    ".claude/agents/designer.md:48",
+    ".claude/agents/designer.md:71",
+    "docs/trace/F11/prompts/20-designer.md:34",
+    "docs/trace/F11/gates.log:80",
+    "docs/contracts/design-system.md:192",
+    "docs/contracts/screens.md:158",
+    "src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css:98",
+    "src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css:134",
+    "src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css:137",
+    ".claude/scripts/design/audit-kit.mjs:4",
+    ".claude/scripts/design/audit-kit.mjs:81",
+    ".claude/scripts/design/audit-kit.mjs:98",
+    ".claude/scripts/design/audit-kit.mjs:180",
+    ".claude/scripts/design/audit-kit.mjs:199",
+    ".claude/scripts/design/audit-screens.mjs:32",
+    ".claude/scripts/design/audit-screens.mjs:176",
+    ".claude/scripts/design/audit-screens.mjs:227",
+    ".claude/scripts/design/audit-screens.mjs:237",
+    ".claude/scripts/design/package.json:5",
+    ".gitignore:15"
+  ],
+  "proposed_fix": "No code changes. The orchestrator runs the two audits itself, as a gate called gD, in the F11 worktree, and logs each command in gates.log with its exit code and HEAD. Step 1, install: in .claude/scripts/design run 'npx -y -p node@24 npm ci'. This is in scope and is not a package request. The four packages are the ones David approved on 17/11/2026 (package.json:5), pinned in that folder's own package-lock.json. npm ci does not rewrite package.json or the lockfile. node_modules is gitignored (.gitignore:15), so no tracked harness file changes and /harness-change is not needed. Before and after, 'git status --porcelain -- .claude' must be empty. Both audits launch the installed Google Chrome (channel 'chrome', audit-kit.mjs:98, audit-screens.mjs:144). It is present at Program Files/Google/Chrome, so no Playwright browser download is needed. Step 2, kit audit, from the worktree root: 'npx -y -p node@24 node .claude/scripts/design/audit-kit.mjs' (no --tokens-only). It writes docs/design/stylekit/kitchen-sink.html, docs/design/stylekit/audit.json, and docs/design/stylekit/_shots/sink-1440.png, sink-390.png and the sink-<w>-NN.png tiles (old tiles are deleted first). It also deletes and rewrites docs/design/stylekit/components/** (:180-193). It passes when it exits 0, all 11 rows read pass, and audit.json has every check pass true and all 26 contrast pairs passing. Step 3, screens audit, after step 2 because it reads stylekit/audit.json and the snippets (audit-screens.mjs:32-33): 'npx -y -p node@24 node .claude/scripts/design/audit-screens.mjs --shots'. Run it over every screen, as C9 says, so with no --screens. Never pass --sign: :237 and :275-298 rewrite all 13 screen.json files with a new signedAt, and only David's D4 can do that. It writes docs/design/screens/audit.json, docs/design/screens/<id>/_shots/<state>-{1440,390}.png for the 13 screens, and docs/design/review.html. It passes when it exits 0, all 9 rows (including check.mjs) read pass, and screens/audit.json has an empty failing and every attempts value 0. Step 4, did anything signed change: run 'git status --porcelain -- docs/design'. Every text file must be byte-identical to HEAD: kitchen-sink.html, components/**, both audit.json files and review.html. A changed text file fails the gate and goes back to FAIL-1. For each PNG that differs, the orchestrator opens the HEAD copy (git show HEAD:<path>) next to the new one. If none differs visibly, it logs the list and restores those files with 'git restore -- <paths>', so no unsigned artefact lands. If any differs visibly, it stops for David as C12 requires: he sees every screen whose shot changed and signs again, and a dated D3 line goes in signoff.md. Then review round 4 runs with this gate in the packet. Later, not needed to close this finding: offer David a timed /harness-change. It would add gD to the /feature gate table whenever 'git diff main...HEAD --name-only' touches src/Aries.Bookings.Web/src/app/kit/tokens.css, kit/css/** or the fonts. It would let the orchestrator do the locked npm ci for that folder, and make every kit-change brief name design-system C12.",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F11-5.1",
+      "rule_id": "A11Y-1",
+      "effect": "tightens",
+      "given": "The F11 worktree at the post-finding HEAD, with ee7ee3d's kit CSS (data-assistant.css:98, :134-139), .claude/scripts/design/node_modules installed by 'npx -y -p node@24 npm ci' from its own lockfile, and 'git status --porcelain' empty",
+      "when": "From the worktree root the orchestrator runs 'npx -y -p node@24 node .claude/scripts/design/audit-kit.mjs', then 'npx -y -p node@24 node .claude/scripts/design/audit-screens.mjs --shots' (all 13 screens, no --screens, no --sign), then 'git status --porcelain -- docs/design .claude'",
+      "then": "audit-kit exits 0 with checks 1-11 all pass, and docs/design/stylekit/audit.json shows 26 of 26 contrast pairs passing. audit-screens exits 0 with checks 1-9 all pass, and docs/design/screens/audit.json has failing {} and every attempts value 0. Under .claude nothing changes. Under docs/design no text file differs from HEAD, and every PNG that differs has no visible change from its HEAD copy, or else it goes to David under design-system C12 before the node goes on. gates.log has one gD line per command, each with exit 0 and the HEAD sha7",
+      "testable": false,
+      "untestable_reason": "This is a gate run of two existing audit scripts against the current HEAD, and both are expected to pass. Nothing in it can be written as a failing test on HEAD, and the fix is to run them, not to change code or tests. The orchestrator checks it from the exit codes, the two audit.json files and git status."
+    }
+  ],
+  "brief_fix": null,
+  "spec_fix": null,
+  "tags": [
+    "harness",
+    "design-audit",
+    "kit-css",
+    "a11y-1",
+    "design-system-c12",
+    "screens-c9",
+    "gates",
+    "web"
+  ],
+  "lesson": "When a node changes tokens.css, kit CSS or the fonts after D3, the orchestrator itself installs .claude/scripts/design from its lockfile and runs audit-kit.mjs and then audit-screens.mjs --shots over every screen as a gate; an audit that could not run is a FAIL, never exit 0.",
+  "notes": [
+    "R1 check against the contracts: confirmed on every point. design-system.md:164 names audit-kit as A11Y-1's check for the kit. design-system.md:192-193 makes any kit CSS change after D3 a design change under screens C9. screens.md:158-160 requires audit-kit.mjs and the audit over every screen. gates.log:80 shows neither ran. One limit, so nobody reads too much into a pass: both audits render only the sink and the signed static pages, where body has main or .k-app-shell directly. The new branches '> app-root > * > .s-page' (:98) and '> app-root > .k-app-shell' (:134, :138) never match there. A pass proves the signed renders and the kit's A11Y-1 checks are unchanged. It does not test the app's new behaviour. That is covered only indirectly, by g4 at 0bca990 (axe, 24 px and first-Tab, 203 of 203). The reviewer's 'no test in the suite checks the new rules' stays true after this gate. A regression test of body margin 0 and an edge-to-edge bar under app-root would pass on HEAD, so it cannot go through FAIL-1's red step. If David wants one, it is a separate tester addition. Otherwise the QA shots, which David ruled the new baselines (tests/ratchet.rulings.txt:11-12), show it.",
+    "Kind: not environment. Nothing failed or was down; the folder was simply never installed, and nothing in the loop installs it. Not brief alone either: 20-designer.md:34-37 left out C12, but designer.md:71 forbids npm install, so a better brief would still have ended in 'could not run'. The orchestrator owns gates (SKILL.md:21-23).",
+    "Writes and tracked files: both scripts rewrite tracked files under docs/design, so a run can show up in git status even when it passes. Chrome PNG bytes can differ between runs or Chrome versions without any visible change. That is why step 4 compares by eye and restores byte-only PNG changes rather than committing them. The f4-time-field-list-*.png shots in stylekit/_shots are left alone by audit-kit, which deletes only sink-<w>-* tiles (:124).",
+    "P2s, fold both into this round: one web-tester refactor dispatch (tests/ and scripts/ are its scope, as review 3 point 2 says), no red step, before g1-g5 and gD. R2 (runner/sign-in-hold.spec.ts): drop the unused sinkOrigin parameter of serveStandIn (:99), openSink (:67-94) and its call (:117) with the letGo in restore. Rewrite the comments at :14-15 and :113-114, which still describe a sink, to say the held request is left paused and never answered (:103-104). Fix :9's cite of support/app.ts:44 to the context close's current line, checked when the change is made. R3 (scripts/e2e-probe.test.mjs:134, :153): its two nested runs go through e2e.mjs:218-221, which copies their 1-2 test report over artifacts/test-results/e2e.json. Give e2e.mjs a way to send that copy somewhere else, for example a latest-report path the probe test sets to a temp location. The probe test's runs then never touch the file g4, g5 and QA read, and the gate order stops mattering. After that the tester reruns the e2e-probe tests (node --test scripts/e2e-probe.test.mjs). The orchestrator reruns g4 and then g5, so e2e.json comes from the full suite."
+  ]
+}
diff --git a/docs/trace/F11/gates.log b/docs/trace/F11/gates.log
new file mode 100644
index 0000000..afda75a
--- /dev/null
+++ b/docs/trace/F11/gates.log
@@ -0,0 +1,124 @@
+2026-11-20T01:38:41Z · red-web-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree; --since had no baseline recorded for the dispatch) · exit 0 · HEAD 4d15991
+2026-11-20T01:38:42Z · red-web-build · npm run build in src/Aries.Bookings.Web · exit 0 · HEAD 4d15991
+2026-11-20T01:38:42Z · red-web-test · npm test in src/Aries.Bookings.Web (17 failed = the 17 new shell and app specs; 306 passed) · exit 1 · HEAD 4d15991
+2026-11-20T01:54:23Z · green-web-scope · node .claude/hooks/lib/roles.mjs check web-builder (whole tree; --since had no baseline recorded, second time this node) · exit 0 · HEAD fbb687f
+2026-11-20T01:54:23Z · green-web-build · npm run build in src/Aries.Bookings.Web · exit 0 · HEAD fbb687f
+2026-11-20T01:54:23Z · green-web-test · npm test in src/Aries.Bookings.Web (323/323) · exit 0 · HEAD fbb687f
+2026-11-20T01:54:54Z · refactor-skip · no refactor: candidates were an icon component (none exists in the kit; the shell pastes the snippet's SVG as screens do, and a new kit component is the designer's under C8's cap) and moving nav arrays to core (speculative) · exit 0 · HEAD 9d5973f
+2026-11-20T01:55:19Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 9d5973f
+2026-11-20T01:55:34Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 9d5973f
+2026-11-20T01:55:40Z · g1 · npm run lint (node@24) · exit 0 · HEAD 9d5973f
+2026-11-20T01:55:47Z · g1 · npm run build (node@24) · exit 0 · HEAD 9d5973f
+2026-11-20T01:55:51Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 9d5973f
+2026-11-20T01:55:54Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 9d5973f
+2026-11-20T01:55:59Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 9d5973f
+2026-11-20T01:56:13Z · g2 · npm test -- --reporters=json (node@24) ( Tests  323 passed (323) ) · exit 0 · HEAD 9d5973f
+2026-11-20T01:56:33Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 9d5973f
+2026-11-20T01:59:54Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 173 passed (2.1m) ) · exit 1 · HEAD 9d5973f
+2026-11-20T02:18:41Z · red-F11-1-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree) · exit 0 · HEAD f1ced7a
+2026-11-20T02:18:41Z · red-F11-1-test · npm test in src/Aries.Bookings.Web (1 failed = F11-1.2 case a; 325 passed; cases b, c pass today) · exit 1 · HEAD f1ced7a
+2026-11-20T02:18:41Z · red-F11-1-e2e · npm run e2e -- --ignore-snapshots --project=1440 --project=390 -g 'Finding F11/1' (4 failed: h1 'Book' not 'Thames', meta 'Times are UK time.' only) · exit 1 · HEAD f1ced7a
+2026-11-20T02:26:49Z · green-F11-1-scope · node .claude/hooks/lib/roles.mjs check web-builder (whole tree) · exit 0 · HEAD c5c1c2d
+2026-11-20T02:26:49Z · green-F11-1-test · npm run build; npm test in src/Aries.Bookings.Web (326/326) · exit 0 · HEAD c5c1c2d
+2026-11-20T02:27:00Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 514bfea
+2026-11-20T02:27:13Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 514bfea
+2026-11-20T02:27:19Z · g1 · npm run lint (node@24) · exit 0 · HEAD 514bfea
+2026-11-20T02:27:25Z · g1 · npm run build (node@24) · exit 0 · HEAD 514bfea
+2026-11-20T02:27:29Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 514bfea
+2026-11-20T02:27:32Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 514bfea
+2026-11-20T02:27:36Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 514bfea
+2026-11-20T02:27:48Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD 514bfea
+2026-11-20T02:28:07Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 514bfea
+2026-11-20T02:31:57Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 177 passed (3.3m) ) · exit 1 · HEAD 514bfea
+2026-11-20T02:37:05Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 0bd42ea
+2026-11-20T02:37:18Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 0bd42ea
+2026-11-20T02:37:24Z · g1 · npm run lint (node@24) · exit 0 · HEAD 0bd42ea
+2026-11-20T02:37:30Z · g1 · npm run build (node@24) · exit 0 · HEAD 0bd42ea
+2026-11-20T02:37:33Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 0bd42ea
+2026-11-20T02:37:36Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 0bd42ea
+2026-11-20T02:37:41Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 0bd42ea
+2026-11-20T02:37:52Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD 0bd42ea
+2026-11-20T02:38:10Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 0bd42ea
+2026-11-20T02:41:10Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 193 passed (2.5m) ) · exit 1 · HEAD 0bd42ea
+2026-11-20T02:53:30Z · red-F11-3-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree) · exit 0 · HEAD 0747107
+2026-11-20T02:53:30Z · red-F11-3-e2e · npm run e2e -- --project=journeys --no-deps --ignore-snapshots under npx -p node@24, fresh build (4 Sam app-shell journeys fail: expected 9 cards, received 10; other journeys pass). Tester's REQUEST for Node 24 not raised to David: gates already run under npx -y -p node@24 · exit 1 · HEAD 0747107
+2026-11-20T02:58:15Z · fix-F11-3-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree); no toHaveCount(9) left · exit 0 · HEAD bdd4cd5
+2026-11-20T02:58:27Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD cea34de
+2026-11-20T02:58:40Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD cea34de
+2026-11-20T02:58:45Z · g1 · npm run lint (node@24) · exit 0 · HEAD cea34de
+2026-11-20T02:58:51Z · g1 · npm run build (node@24) · exit 0 · HEAD cea34de
+2026-11-20T02:58:54Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD cea34de
+2026-11-20T02:58:58Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD cea34de
+2026-11-20T02:59:02Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD cea34de
+2026-11-20T02:59:14Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD cea34de
+2026-11-20T02:59:31Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD cea34de
+2026-11-20T03:01:54Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 195 passed (1.9m) ) · exit 0 · HEAD cea34de
+2026-11-20T03:01:54Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD cea34de
+2026-11-20T03:01:55Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD cea34de
+2026-11-20T03:10:19Z · review-1 · verdicts/1-reviewer.json FAIL (P1 R1 doubled s-page frame inside the shell's main; P2 R2 router options, R3 kit selectors) · verdicts/1-security.json PASS · head_sha d49785b · patch-id 357ca7add3a169015af0b098f6380ca40ae7365e · exit 1 · HEAD d49785b
+2026-11-20T03:28:57Z · red-F11-4-scope · node .claude/hooks/lib/roles.mjs check web-tester (whole tree; first run flagged tests/rule-counts.json, the orchestrator's g5 floor, committed as 872ef66 before this check) · exit 0 · HEAD 872ef66
+2026-11-20T03:28:57Z · red-F11-4-e2e · npm run e2e -- --ignore-snapshots --project=journeys --no-deps -g 'app-shell frame' (4 failed: s-page roots, main-<screen> ids, header inset 48/32 px not 24/16; the /sign-in and /kit guard passes); npm test 326/326 (app.spec R2 case passes at HEAD) · exit 1 · HEAD 872ef66
+2026-11-20T03:35:12Z · note · a gates run started at 03:34 against uncommitted green work (staging had been refused) was stopped (its child process ran on to g2 and was killed at 03:36); every line it wrote is removed, nothing from it is reused · exit 0 · HEAD 89c8759
+2026-11-20T03:35:13Z · green-F11-4 · roles check web-builder (whole tree) ok; npm run build; npm test 326/326; s-page left only on sign-in and kit-sink · exit 0 · HEAD 89c8759
+2026-11-20T03:35:52Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD e44db8b
+2026-11-20T03:36:05Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD e44db8b
+2026-11-20T03:36:10Z · g1 · npm run lint (node@24) · exit 0 · HEAD e44db8b
+2026-11-20T03:36:16Z · g1 · npm run build (node@24) · exit 0 · HEAD e44db8b
+2026-11-20T03:36:19Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD e44db8b
+2026-11-20T03:36:23Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD e44db8b
+2026-11-20T03:36:27Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD e44db8b
+2026-11-20T03:36:39Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD e44db8b
+2026-11-20T03:36:56Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD e44db8b
+2026-11-20T03:39:20Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 200 passed (1.9m) ) · exit 0 · HEAD e44db8b
+2026-11-20T03:39:20Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD e44db8b
+2026-11-20T03:39:21Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD e44db8b
+2026-11-20T03:44:36Z · note-correction · corrects the 03:35:12 note: it was rewritten in e44db8b after its stamp; the stopped run's shell was killed before e44db8b (03:35:47), not at 03:36; its last line was stamped 03:35:30; the kept g1-g5 run started 03:35:52 at e44db8b, so the two runs did not overlap (review-2 reviewer note) · exit 0 · HEAD 313c8d7
+2026-11-20T03:44:36Z · review-2 · verdicts/2-reviewer.json PASS (no findings; R3 open P2 for David) · verdicts/2-security.json PASS · head_sha 313c8d7 · patch-id cce0d6a8ee3d23596ae9b3e4459925e6817b0ad0 · exit 0 · HEAD 313c8d7
+2026-11-20T11:11:03Z · F11-2.3 · David paused the host filter's web shield 10 min (no loopback interception exclusion exists; General > Exceptions holds 127.0.0.1 http/https, scan-only); npm run e2e -- --ignore-snapshots x3: 200/200 each, 2.0m, slowest 15.1-16.0 s (axe); the shield-on run at 03:39 was also clean (slowest 15.8 s), so inconclusive: no stall either way; probe.log (F11-2.2) names the layer next time · exit 0 · HEAD c0aa4f7
+2026-11-20T11:31:18Z · red-F11-2 · roles check web-tester (whole tree) ok; npx playwright test runner/sign-in-hold.spec.ts --project=1440: 2 failed (still-waiting after 15 s), stand-in guard passes; node --test scripts/e2e-probe.test.mjs: 2 failed (run folder <repo>/artifacts/e2e-runs/... holds no probe.log); note: no /feature gate runs scripts/*.test.mjs, so the orchestrator adds e2e-probe.test.mjs to its gate run (harness gap for David) · exit 1 · HEAD 6b5a2a1
+2026-11-20T11:58:40Z · green-F11-2 · roles check web-tester (whole tree) ok; npx playwright test runner/sign-in-hold.spec.ts --project=1440: 3/3 (after a856137, David's yes); node --test --test-concurrency=1 scripts/*.test.mjs: 3/3 (bug2-1.1, both F11-2.2) · exit 0 · HEAD a856137
+2026-11-20T12:07:32Z · kit-R3 · roles check designer (whole tree) ok; designer's e2e 203/203 and build 609.65 kB reported, re-run in g1-g4 next; audit-kit not run (its node_modules are not installed in this worktree) · exit 0 · HEAD 751829b
+2026-11-20T12:07:43Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD ee7ee3d
+2026-11-20T12:07:56Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD ee7ee3d
+2026-11-20T12:08:02Z · g1 · npm run lint (node@24) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:08:07Z · g1 · npm run build (node@24) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:08:11Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:08:14Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:08:19Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:08:32Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:08:50Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:12:10Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 203 passed (2.6m) ) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:14:15Z · g4 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:14:15Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD ee7ee3d
+2026-11-20T12:14:16Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 1 · HEAD ee7ee3d
+2026-11-20T12:14:35Z · note · g5 at ee7ee3d failed because the orchestrator's extra scripts gate (run before g5) reran e2e.mjs, which overwrote artifacts/test-results/e2e.json with a filtered run; the scripts gate now runs last as g6 and g1-g6 run again · exit 0 · HEAD ee7ee3d
+2026-11-20T12:14:44Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 0bca990
+2026-11-20T12:14:58Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 0bca990
+2026-11-20T12:15:13Z · g1 · npm run lint (node@24) · exit 0 · HEAD 0bca990
+2026-11-20T12:15:21Z · g1 · npm run build (node@24) · exit 0 · HEAD 0bca990
+2026-11-20T12:15:24Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 0bca990
+2026-11-20T12:15:28Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 0bca990
+2026-11-20T12:15:34Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 0bca990
+2026-11-20T12:15:48Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD 0bca990
+2026-11-20T12:16:07Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 0bca990
+2026-11-20T12:18:55Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 203 passed (2.3m) ) · exit 0 · HEAD 0bca990
+2026-11-20T12:18:55Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 0bca990
+2026-11-20T12:18:56Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 0bca990
+2026-11-20T12:20:46Z · g6 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD 0bca990
+2026-11-20T12:27:04Z · review-3 · verdicts/3-reviewer.json FAIL (P1 R1 kit CSS changed without audit-kit or the screens audit; P2 R2 dead sink code in sign-in-hold.spec, R3 e2e-probe.test overwrites e2e.json) · verdicts/3-security.json PASS · head_sha d5d634f · patch-id 413f821314dd041733335a3b938d60a7ae37ec68 · exit 1 · HEAD d5d634f
+2026-11-20T12:44:52Z · gD · npm ci in .claude/scripts/design (locked; .claude unchanged); node .claude/scripts/design/audit-kit.mjs: exit 0, checks 1-11 pass, contrast 26/26; node .claude/scripts/design/audit-screens.mjs --shots (13 screens, no --sign): exit 0, checks 1-9 pass, failing {}, attempts 0; docs/design text files equal HEAD ignoring CR at EOL (the scripts write LF); 30 PNGs differ by spinner frames only (pixel diff); find/empty-390 differs visibly (Find rooms without Video conference wraps, 1251 to 1262 px), the same with the kit CSS of ee7ee3d~1, so Chrome drift, not F11; David: Leave signed shot, go on (Recommended); all regenerated files restored to HEAD · exit 0 · HEAD 768b86e
+2026-11-20T12:49:57Z · refactor-P2 · roles check web-tester (whole tree) ok; no assertion line changed in sign-in-hold.spec; tester ran sign-in-hold 3/3 and scripts/*.test.mjs 3/3 with artifacts/test-results/e2e.json unchanged (sha256 equal); g1-g6 rerun next · exit 0 · HEAD b9af3e2
+2026-11-20T12:50:16Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 6d62080
+2026-11-20T12:50:29Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 6d62080
+2026-11-20T12:50:34Z · g1 · npm run lint (node@24) · exit 0 · HEAD 6d62080
+2026-11-20T12:50:40Z · g1 · npm run build (node@24) · exit 0 · HEAD 6d62080
+2026-11-20T12:50:43Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 116 ) · exit 0 · HEAD 6d62080
+2026-11-20T12:50:47Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 152 ) · exit 0 · HEAD 6d62080
+2026-11-20T12:50:51Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 37 ) · exit 0 · HEAD 6d62080
+2026-11-20T12:51:04Z · g2 · npm test -- --reporters=json (node@24) ( Tests  326 passed (326) ) · exit 0 · HEAD 6d62080
+2026-11-20T12:51:22Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 378 ) · exit 0 · HEAD 6d62080
+2026-11-20T12:53:59Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 203 passed (2.1m) ) · exit 0 · HEAD 6d62080
+2026-11-20T12:54:00Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 6d62080
+2026-11-20T12:54:00Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 6d62080
+2026-11-20T12:55:50Z · g6 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD 6d62080
+2026-11-20T12:56:04Z · gD-carry · no change under src/Aries.Bookings.Web/src/app/kit or docs/design between 768b86e and 6d62080 (git diff --stat empty), so gD at 768b86e stands; F11/5 criterion F11-5.1 met · exit 0 · HEAD 6d62080
diff --git a/docs/trace/F11/prompts/01-web-tester.md b/docs/trace/F11/prompts/01-web-tester.md
new file mode 100644
index 0000000..fb13e80
--- /dev/null
+++ b/docs/trace/F11/prompts/01-web-tester.md
@@ -0,0 +1,86 @@
+# 01 · web-tester · F11 · red · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 4d15991)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout that design-system C7 names
+(`app/shell/`), as ruled on finding F4/6 (requirements §7, 2026-11-19). Contracts to read: design-system C7 and C10
+(landmarks), web-architecture C3 (`shell/`), C5 (nav by role), C6 (sign-out), screens C3 composition and the
+`app-shell` snippets in `docs/design/screens/_preamble.md` (member and admin, ids `main-member` / `main-admin`),
+e2e C1 (the Tab-from-top check).
+
+## Acceptance
+
+- Given the seeded e2e app signed in as Sam (Member) with GET /api/bookings held, When /bookings is in its loading
+  state and one Tab is pressed from the top at 1440 and 390, Then "Skip to main content" has focus with a solid
+  outline of at least 2 px, and every my-bookings axe state returns [] (F4-6.1)
+- Given Sam on /bookings and Priya (Admin) on /admin/resources at 1440, When each page has loaded, Then there is
+  exactly one main landmark holding every data-region, one header with a nav named Primary whose links are exactly
+  Find, My bookings, Activity for Sam and Find, My bookings, All bookings, Resources, Users, Utilisation, Activity for
+  Priya, aria-current="page" on the current one, "Sam Okafor · Member" or "Priya Shah · Admin", and a Sign out
+  button; axe reports no landmark-* violation (F4-6.2)
+- Given Sam on /bookings ready at 390, When Tab focuses the skip link and Enter is pressed, Then focus moves to the
+  shell's main and the next Tab reaches the first focusable element in the booking-list region, not a nav link
+  (F4-6.3)
+- Given Sam on /bookings, When he clicks Sign out and then opens /bookings, Then sessionStorage holds no session, he
+  lands on /sign-in with no shell drawn, and /bookings redirects to /sign-in?returnUrl=%2Fbookings with no GET
+  /api/bookings sent (F4-6.4)
+- Given the shell built and David's baseline rulings for each changed screen, When the e2e suite runs with
+  baselines, Then every A11Y-1 axe test (sign-in, find, book, my-bookings, booking, admin-users, admin-resources,
+  admin-resource, not-found) returns [], every first Tab on a signed-in screen focuses "Skip to main content", and
+  test-ratchet passes (F4-6.5)
+- Given /sign-in and /kit, When opened, Then no shell is drawn
+
+## Task
+
+Red for F11 (web side only; F11 has no API work). Write failing tests, every test name starting `A11Y-1 · ` or
+`USER-2 · ` (pick the rule the line checks: focus, landmarks, axe → A11Y-1; nav by role, sign-out, guards → USER-2),
+and the throwing shell they need:
+
+1. **Vitest** for the shell in `src/Aries.Bookings.Web/src/app/shell/` (e.g. `shell.spec.ts`): the skip link is the
+   first focusable element and targets the main's id; one `header` with a `nav` named Primary; the exact link lists
+   per role above, with `aria-current="page"` on the current route; the name · role line; Sign out clears the
+   session store and `sessionStorage` (`aries.session`) and the session cache, then navigates to `/sign-in`; no shell
+   on `/sign-in` or `/kit`. Plus an `app.spec.ts` / `app.routes.spec.ts` case for where the shell sits (e.g. the app
+   draws it only for signed-in routes). Leave a throwing or empty `Shell` component the specs import so
+   `npm run build` passes.
+2. **UiCheck journey** in `tests/Aries.Bookings.Web.UiCheck/journeys/` for F4-6.2, F4-6.3 and F4-6.4 (the seeded app,
+   Sam and Priya through the demo picker).
+3. **Parity/axe** (F4-6.1, F4-6.5): remove the `LEFT_TO_THE_APP_SHELL_NODE` exception in
+   `parity/my-bookings.spec.ts` (its comment says this node removes it), and make the Tab-from-top check in
+   `support/app.ts` require the skip link ("Skip to main content") on every signed-in screen, not just any focusable
+   element. Parity's region checks stay as they are: the `page-header` region is in scope; screens keep their regions,
+   now inside the shell's main.
+4. **Existing tests that the shell changes (F4/3):** a screen's own root stops being a `<main>` (design-system C7).
+   Name every existing test whose expectation depends on that (for example `page.locator('main')` in
+   `parity/admin-resource.spec.ts:144`, `parity/admin-resources.spec.ts:163`, `parity/booking.spec.ts:149`, and any
+   Vitest spec asserting a component's `main`). You may update those expectations in this same round so they hold
+   once there is exactly one `main`; list each in your reply. Do not change any snapshot PNG.
+
+Do not change any non-test file other than the throwing `Shell` component (and its export). Gate under
+`npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run build` exits 0 and `npm test` shows the new shell specs
+failing (and only those, plus any you name). Run your new journey alone with
+`npm run e2e -- --ignore-snapshots -g "<its name>"` in `tests/Aries.Bookings.Web.UiCheck` and say how it fails.
+Nothing staged or committed.
+
+## Lessons from earlier features
+
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+- bug2/5: When an e2e stall spans several processes, line up the response Date headers and teardown times across them before blaming the API, and keep a probe of the host's loopback path in every run folder.
+- bug2/3: Before committing copied run output, replace the machine name and OS user name (for example xunit's computer= and user=) as well as path prefixes; the privacy scan is not the definition of private.
+- bug2/2: When a change moves a file or output path, grep tests/ for the old path and name each test that checks it in the same brief and REQUEST, as a protected-file request if main already has that test.
+- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
+- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
+- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
+- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/02-web-builder.md b/docs/trace/F11/prompts/02-web-builder.md
new file mode 100644
index 0000000..efbab60
--- /dev/null
+++ b/docs/trace/F11/prompts/02-web-builder.md
@@ -0,0 +1,94 @@
+# 02 · web-builder · F11 · green · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD fbb687f)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
+`app/shell/`, as ruled on finding F4/6. Contracts: design-system C7 and C10 (landmarks), web-architecture C3
+(`shell/`), C5 (nav by role), C6 (sign-out), screens C3 composition, and the `app-shell` snippets in
+`docs/design/screens/_preamble.md` (member and admin; main ids `main-member` / `main-admin`).
+
+## Acceptance
+
+- Given the seeded e2e app signed in as Sam (Member) with GET /api/bookings held, When /bookings is in its loading
+  state and one Tab is pressed from the top at 1440 and 390, Then "Skip to main content" has focus with a solid
+  outline of at least 2 px, and every my-bookings axe state returns [] (F4-6.1)
+- Given Sam on /bookings and Priya (Admin) on /admin/resources at 1440, When each page has loaded, Then there is
+  exactly one main landmark holding every data-region, one header with a nav named Primary whose links are exactly
+  Find, My bookings, Activity for Sam and Find, My bookings, All bookings, Resources, Users, Utilisation, Activity for
+  Priya, aria-current="page" on the current one, "Sam Okafor · Member" or "Priya Shah · Admin", and a Sign out
+  button; axe reports no landmark-* violation (F4-6.2)
+- Given Sam on /bookings ready at 390, When Tab focuses the skip link and Enter is pressed, Then focus moves to the
+  shell's main and the next Tab reaches the first focusable element in the booking-list region, not a nav link
+  (F4-6.3)
+- Given Sam on /bookings, When he clicks Sign out and then opens /bookings, Then sessionStorage holds no session, he
+  lands on /sign-in with no shell drawn, and /bookings redirects to /sign-in?returnUrl=%2Fbookings with no GET
+  /api/bookings sent (F4-6.4)
+- Given the shell built and David's baseline rulings for each changed screen, When the e2e suite runs with
+  baselines, Then every A11Y-1 axe test (sign-in, find, book, my-bookings, booking, admin-users, admin-resources,
+  admin-resource, not-found) returns [], every first Tab on a signed-in screen focuses "Skip to main content", and
+  test-ratchet passes (F4-6.5)
+- Given /sign-in and /kit, When opened, Then no shell is drawn
+
+## Task
+
+Green for F11 (commit `278bc2e` is red). Make these pass without changing any spec:
+
+- Vitest: `src/Aries.Bookings.Web/src/app/shell/shell.spec.ts` (15) and the 2 new cases in `src/app/app.spec.ts`
+  ("where the app-shell sits").
+- UiCheck: `journeys/app-shell.spec.ts` (6; run alone with `npm run e2e -- --ignore-snapshots -g "app-shell · "
+  --project=journeys --no-deps`), `A11Y-1 · my-bookings · axe` (its exception is gone), and every other screen's
+  `A11Y-1 · <screen> · axe`, whose Tab-from-top now requires the skip link on a signed-in page.
+
+What to build:
+
+1. `app/shell/shell.ts` (+ its template): the `app-shell` snippet from `_preamble.md` for the session's role, byte
+   for byte in parts, order, classes and ARIA: the skip link, the header bar with the product link, `primaryNav`
+   (Member: Find, My bookings, Activity; Admin: Find, My bookings, All bookings, Resources, Users, Utilisation,
+   Activity) read from `session.store`, `aria-current="page"` only on an exact nav route, "<name> · <role>", Sign out,
+   and the one `<main class="k-app-shell__main" id="main-<role>" tabindex="-1">` holding the router outlet. Leave out
+   the Assistant opener (F7 adds it). Links to routes that do not exist yet (Activity, All bookings, Utilisation) go
+   to the paths `_preamble.md` gives them.
+2. Sign out per web-architecture C6: clear the session store and `sessionStorage` (`aries.session`), clear the
+   session cache, then navigate to `/sign-in`.
+3. `app.html` / `app.ts`: draw the shell only on signed-in routes (not `/sign-in`, not `/kit`); those keep their
+   own page.
+4. **Every signed screen's root stops being a `<main>`** (design-system C7): find, book, my-bookings, booking,
+   admin-users, admin-resources, admin-resource, not-found each have `<main class="s-page" id="main-<screen>">` now.
+   Change each root to a non-landmark element that keeps its `s-page` class and its regions, so parity's region and
+   class checks still match. sign-in and kit-sink keep their own `<main>`. Three parity tests use
+   `page.locator('main')` (admin-resource:144, admin-resources:163, booking:149) and need exactly one main: the
+   shell's.
+5. The shell's host or root carries `k-app-shell` so the kit CSS applies. The kit's `body:has(> .k-app-shell)` and
+   `body > .k-app-shell` rules (kit/css/data-assistant.css:130-135) expect the shell as a child of `body`; in Angular it
+   sits in `app-root`. You may not edit `src/app/kit/**`. If the page needs those rules to look right, say so in
+   `notes` (the orchestrator dispatches the designer); do not work around them with component styles.
+
+Pages without a shell still change shape only where the shell is added: David has ruled baselines for the eight
+signed screens (`tests/ratchet.rulings.txt`), covering the shell's header only. Do not touch snapshot PNGs.
+
+Gate under `npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run lint`, `npm run build` and `npm test` (all
+pass). Then in `tests/Aries.Bookings.Web.UiCheck` `npm run e2e -- --ignore-snapshots` and report its counts. Nothing
+staged or committed. List refactor candidates if any.
+
+## Lessons from earlier features
+
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+- bug2/5: When an e2e stall spans several processes, line up the response Date headers and teardown times across them before blaming the API, and keep a probe of the host's loopback path in every run folder.
+- bug2/3: Before committing copied run output, replace the machine name and OS user name (for example xunit's computer= and user=) as well as path prefixes; the privacy scan is not the definition of private.
+- bug2/2: When a change moves a file or output path, grep tests/ for the old path and name each test that checks it in the same brief and REQUEST, as a protected-file request if main already has that test.
+- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
+- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
+- F3/6: In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
+- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/03-investigator.md b/docs/trace/F11/prompts/03-investigator.md
new file mode 100644
index 0000000..5023b39
--- /dev/null
+++ b/docs/trace/F11/prompts/03-investigator.md
@@ -0,0 +1,56 @@
+# 03 · investigator · F11 · fail-1 finding 1 · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 2505887)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 builds the `app-shell` (design-system C7) as ruled on finding F4/6; it owns no rule and touches A11Y-1 and
+USER-2.
+
+## Acceptance
+
+- Given the seeded e2e app signed in as Sam (Member) with GET /api/bookings held, When /bookings is in its loading
+  state and one Tab is pressed from the top at 1440 and 390, Then "Skip to main content" has focus with a solid
+  outline of at least 2 px, and every my-bookings axe state returns [] (F4-6.1)
+- Given Sam on /bookings and Priya (Admin) on /admin/resources at 1440, When each page has loaded, Then there is
+  exactly one main landmark holding every data-region, one header with a nav named Primary whose links are exactly
+  Find, My bookings, Activity for Sam and Find, My bookings, All bookings, Resources, Users, Utilisation, Activity for
+  Priya, aria-current="page" on the current one, "Sam Okafor · Member" or "Priya Shah · Admin", and a Sign out
+  button; axe reports no landmark-* violation (F4-6.2)
+- Given Sam on /bookings ready at 390, When Tab focuses the skip link and Enter is pressed, Then focus moves to the
+  shell's main and the next Tab reaches the first focusable element in the booking-list region, not a nav link
+  (F4-6.3)
+- Given Sam on /bookings, When he clicks Sign out and then opens /bookings, Then sessionStorage holds no session, he
+  lands on /sign-in with no shell drawn, and /bookings redirects to /sign-in?returnUrl=%2Fbookings with no GET
+  /api/bookings sent (F4-6.4)
+- Given the shell built and David's baseline rulings for each changed screen, When the e2e suite runs with
+  baselines, Then every A11Y-1 axe test (sign-in, find, book, my-bookings, booking, admin-users, admin-resources,
+  admin-resource, not-found) returns [], every first Tab on a signed-in screen focuses "Skip to main content", and
+  test-ratchet passes (F4-6.5)
+- Given /sign-in and /kit, When opened, Then no shell is drawn
+
+## Task
+
+FAIL-1 for F11, finding 1. Evidence: `docs/trace/F11/findings/1-evidence.md` and its folder `1-evidence/` (e2e log,
+the two error contexts, the API log). Also read `docs/trace/F11/gates.log` and the prompts in
+`docs/trace/F11/prompts/` (01 web-tester, 02 web-builder; the builder's report is summarised in the evidence).
+
+After green at 9d5973f, gate g4's full UiCheck run failed `book · loading` at 1440 and 390: parity check 6 expected
+the page-header to show seed.resources[thames].name ("Thames") and it read "Back to resultsBook Times are UK time."
+The same test passed on main before F11 (bug2's QA, e2e 185/185). Compare F11's green diff
+(`git diff 278bc2e 9d5973f`) with how the book screen gets the resource's name while its reads are held
+(`src/Aries.Bookings.Web/src/app/features/bookings/book/`, `core/cache/session-cache.ts`, the Find screen, the routes
+and `app.config.ts`), and with the loading reach (`tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts:71-78`) and
+the signed loading page (`docs/design/screens/book/loading.html`). Decide the kind: code (F11's change, e.g. the
+parent route, `onSameUrlNavigation: 'reload'`, `runGuardsAndResolvers: 'always'` or a re-created component or cache),
+test, brief, spec, environment or harness. If there is a second distinct cause, name it in notes. Earlier
+root_cause_keys to check for repeats: `grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as
+your agent file says.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/04-web-tester.md b/docs/trace/F11/prompts/04-web-tester.md
new file mode 100644
index 0000000..1edb376
--- /dev/null
+++ b/docs/trace/F11/prompts/04-web-tester.md
@@ -0,0 +1,61 @@
+# 04 · web-tester · F11 · red · round 2 (finding F11/1)
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 9c3aa9c)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is unchanged (see `01-web-tester.md`). This round adds finding F11/1's criteria, both
+`tightens` A11Y-1:
+
+- F11-1.1: Given the seeded e2e app with Sam (Member) on Find with the Thames search (Room, Tue 24/11/2026
+  15:00–16:00 London time, 6 people, Screen), and GET /api/resources/<thames id> and GET /api/resources both held at
+  the sink, When he clicks 'Book Thames' in the results region at 1440 and at 390, and the held resource read has been
+  sent, Then the page-header region's h1 reads 'Thames', its fit reads '6 / 8 people / seats', its meta reads
+  'Room · London office · L4 · Times are UK time.', the booking-form region still shows its loading state, and parity
+  `book · loading · 1440` and `book · loading · 390` pass
+- F11-1.2: Given Book created for
+  /book?resourceId=<thames id>&start=2026-11-24T15:00:00.000Z&end=2026-11-24T16:00:00.000Z&attendees=6, with
+  ResourcesService.get not yet answered, When it is opened (a) with navigation state carrying Find's Thames resource,
+  (b) with state carrying Kew's resource, (c) with no state, and then the GET answers with the API's Thames, Then (a)
+  the h1 reads 'Thames' before the answer; (b) and (c) the h1 reads 'Book' before the answer; in every case exactly
+  one GET /api/resources/<thames id> is sent, and after the answer the header shows the API's name and meta
+
+## Task
+
+Red for finding F11/1 (`docs/trace/F11/findings/1.json`, evidence `1-evidence.md`). Write each criterion as a
+failing test, named `A11Y-1 · …`:
+
+1. F11-1.2 as Vitest in `src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts` (cases a, b, c, with
+   the GET held and then answered). Navigation state is the router's (`history.state` / `Router.getCurrentNavigation()
+   ?.extras.state`); the test decides how it is set, the builder reads it.
+2. F11-1.1 in the UiCheck: the existing `book · loading` parity states already check the header name; add the fit and
+   meta lines and the booking-form loading state to a test in `parity/book.spec.ts` if parity does not already compare
+   them for loading.
+3. **Sweep (lesson from F11/1):** F11 put `page-header` in parity's scope for all eight signed screens. Run every
+   parity state of find, book, my-bookings, booking, admin-users, admin-resources, admin-resource and not-found at both
+   widths with no failure limit (`npm run e2e -- --ignore-snapshots --max-failures=0 --project=1440 --project=390`, or
+   what the config needs), and list every state that fails a page-header field, with its line. Do not write tests for
+   those other failures; just list them so the orchestrator can route them.
+
+Only test files change. Gate under `npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run build` exits 0 and
+`npm test` shows the new book specs failing (cases a must fail; b and c may pass today, say which). Nothing staged or
+committed.
+
+## Lessons from earlier features
+
+- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
+- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/05-web-tester.md b/docs/trace/F11/prompts/05-web-tester.md
new file mode 100644
index 0000000..3c2aa14
--- /dev/null
+++ b/docs/trace/F11/prompts/05-web-tester.md
@@ -0,0 +1,18 @@
+# 05 · web-tester · F11 · red · round 2 (finding F11/1) · after F11/1 criterion amendment
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD f1ced7a)
+
+## Task
+
+Follow-up to 04. Your criterion conflict is ruled: F11-1.1's meta is amended in
+`docs/trace/F11/findings/1.json` (commit f1ced7a). The loading header's meta must read what the ready state shows
+from the API: `Room · London office · L4, 8 seats · Times are UK time.` (the API has no floor field; the signed
+page's "L4" gap is left to David, outside F11).
+
+Change only the two UiCheck meta tests in `tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts` (≈ line 216-220)
+to expect exactly that text (whitespace-normalised). Keep everything else from round 04 as it is. Run those two tests
+alone and say how they fail at HEAD (they should still fail: the header has no resource while the read is held).
+Nothing staged or committed.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/06-web-builder.md b/docs/trace/F11/prompts/06-web-builder.md
new file mode 100644
index 0000000..3037946
--- /dev/null
+++ b/docs/trace/F11/prompts/06-web-builder.md
@@ -0,0 +1,48 @@
+# 06 · web-builder · F11 · green · round 2 (finding F11/1)
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD c5c1c2d)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/1
+(`docs/trace/F11/findings/1.json`), criteria F11-1.1 (meta amended to the API's words, f1ced7a) and F11-1.2.
+
+## Task
+
+Make the red tests of `c5c1c2d` pass without changing any spec:
+
+- Vitest `src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts`: the three `A11Y-1 · Finding F11/1 · …`
+  cases (a fails today).
+- UiCheck `tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts`: the four `A11Y-1 · book · Finding F11/1 · …` tests
+  and `book · loading · 1440` / `· 390` (run with `npm run e2e -- --ignore-snapshots --project=1440 --project=390 -g
+  "book · "`).
+
+The finding's proposed fix: on Find's "Book <name>" result link (`features/bookings/find/find.html:188`) pass that
+result's `Resource` from the availability answer as router navigation state `{ resource }`, next to the existing
+query parameters. In Book, read it when the component is created (`router.currentNavigation()?.extras.state` or
+`Location.getState()`, not `window.history.state`; the tester notes TestBed's MockPlatformLocation does not set the
+global). If its id equals the `resourceId` query parameter, seed the `resource` signal with it; otherwise ignore it.
+Book still sends its one `GET /api/resources/{id}`, keeps the booking-form region loading until that read answers,
+and replaces the seeded value with the API's answer. No session cache for this (availability is never cached,
+web-architecture C5a). Keep the 'Book' fallback when the page is opened with no state.
+
+Gate under `npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run lint`, `npm run build`, `npm test` all pass.
+Then in `tests/Aries.Bookings.Web.UiCheck` the full `npm run e2e -- --ignore-snapshots`; report its counts. Nothing
+staged or committed.
+
+## Lessons from earlier features
+
+- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/07-investigator.md b/docs/trace/F11/prompts/07-investigator.md
new file mode 100644
index 0000000..93eb1e6
--- /dev/null
+++ b/docs/trace/F11/prompts/07-investigator.md
@@ -0,0 +1,36 @@
+# 07 · investigator · F11 · fail-1 finding 2 · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 4d5532c)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is in `docs/trace/F11/prompts/01-web-tester.md`; finding F11/1's criteria are in
+`docs/trace/F11/findings/1.json`.
+
+## Task
+
+FAIL-1 for F11, finding 2. Evidence: `docs/trace/F11/findings/2-evidence.md` and its folder `2-evidence/` (e2e log,
+two error contexts, API log), with a table of the host network filter's log lines in the stall window. Also read
+`docs/trace/F11/gates.log`, the prompts in `docs/trace/F11/prompts/`, and bug2's findings 4 and 5
+(`docs/trace/bug2/findings/4.json`, `5.json`, `6-evidence.md`), whose cause was the host's network filter and whose
+fix was a Web Shield exception for 127.0.0.1, now in place.
+
+After green for F11/1 at 514bfea, g4's full UiCheck failed `admin-resource · ready · 1440` and
+`admin-resources · ready · 1440`: 30 s test timeouts in `signInThroughPicker`, the run's first two tests. The same two
+failed once in round 1's first full run and passed in later runs. Decide the kind: environment (the host filter still
+holding loopback connections despite the scan exclusion), test (the sign-in helper or its waits), code (F11's shell,
+routing or the router options it added, e.g. `onSameUrlNavigation: 'reload'`, `runGuardsAndResolvers: 'always'`,
+on the first sign-in of a worker), or harness. Check whether F11 changed anything on the sign-in path those two tests
+use (`git diff main...HEAD`). If more than one cause, name the main one and put the second in notes. Earlier
+root_cause_keys: `grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as your agent file
+says.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/08-investigator.md b/docs/trace/F11/prompts/08-investigator.md
new file mode 100644
index 0000000..2ad69c1
--- /dev/null
+++ b/docs/trace/F11/prompts/08-investigator.md
@@ -0,0 +1,33 @@
+# 08 · investigator · F11 · fail-1 finding 3 · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD dbe3da3)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is in `docs/trace/F11/prompts/01-web-tester.md` (F4-6.2, F4-6.3, F4-6.4 are the journeys
+here); findings 1 and 2 are in `docs/trace/F11/findings/`.
+
+## Task
+
+FAIL-1 for F11, finding 3. Evidence: `docs/trace/F11/findings/3-evidence.md` and its folder `3-evidence/`. Also read
+`docs/trace/F11/gates.log` and the prompts in `docs/trace/F11/prompts/` (01 and 04 web-tester wrote the journeys).
+
+In g4's retry at 0bd42ea every parity test passed, but two of F11's own journeys
+(`tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:98` and `:133`) failed on a reach step that expects
+Sam's nine booking cards in the booking-list region and saw ten. The builder saw `:133` fail the same way once.
+Find why there are ten (which journey or test writes a booking for Sam to the shared seeded app, and in what order
+the journeys run: `playwright.config.ts`, `journeys/*.spec.ts`, `support/`, `docs/contracts/e2e.md`), and decide the
+kind (test, brief, code, environment, harness). If the journeys' own count is the fault, say what the journeys should
+wait for instead so they hold whatever earlier journeys booked, without weakening what F4-6.2/6.3/6.4 check. Earlier
+root_cause_keys: `grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as your agent file
+says.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/09-web-tester.md b/docs/trace/F11/prompts/09-web-tester.md
new file mode 100644
index 0000000..9db0ba5
--- /dev/null
+++ b/docs/trace/F11/prompts/09-web-tester.md
@@ -0,0 +1,53 @@
+# 09 · web-tester · F11 · red · round 3 (finding F11/3)
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 0747107)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/3
+(`docs/trace/F11/findings/3.json`, kind `test`), criteria all `tightens`:
+
+- F11-3.1 (A11Y-1): with Sam already holding a booking beyond the seed's, `app-shell.spec.ts:98` at 390 passes its
+  reach without counting cards (both GET /api/bookings reads answered 200; first upcoming card links to
+  /bookings/00000000-0000-4000-8000-400000000838; first past card links to /bookings/00000000-0000-4000-8000-400000000774),
+  and the skip link, Enter, then Tab to the booking list's first control (the 838 card's link), not a Primary nav link.
+- F11-3.2 (USER-2): with Sam's upcoming list at 6 (seed 4, a Thames booking, a cancelled Focus Pod 2),
+  `app-shell.spec.ts:133` passes its reach on the same anchors, and every sign-out check stays as it is.
+- F11-3.3 (A11Y-1): in the full run (workers 2, either file order) none of the four app-shell journeys (:66, :80,
+  :98, :133) has an exact card total in its reach, and all four pass; 195 passed, 0 failed.
+
+## Task
+
+Two phases. **Stop after phase 1 and reply**; the orchestrator commits red and then messages you for phase 2.
+
+**Phase 1 (red):** make the order dependence deterministic so the current reach fails every run. In
+`journeys/app-shell.spec.ts` only, before the app-shell tests read /bookings, write one booking for Sam through the
+API (POST /api/bookings with a demo session for Sam) in a slot no other journey or parity test uses (read
+`journeys/*.spec.ts` and `parity/*` to pick it; not Thames 24/11 13:00-14:00 and not Focus Pod 2 24/11 15:00-16:00),
+on or after 24/11/2026 so the seed anchors 838 and 774 stay first. Find the write by its id, as playwright.config.ts
+:54-57 asks. Keep the exact count of 9 for now. Run the four app-shell journeys and show they fail on the count
+(expected 9, received 10), and that `clash-alternative` and `member-books` still pass in a full journeys run.
+
+**Phase 2 (after the orchestrator's message):** replace the exact counts in `samOnMyBookings` and the sign-out
+test's reach with the finding's anchors (both reads 200 within READ_LIMIT with named errors; 838 first upcoming; 774
+first past). Keep every later assertion; correct the header comment at :7-11. Prove with the full
+`npm run e2e -- --ignore-snapshots` (workers 2).
+
+Only `tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts` changes. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
+- F11/2: When an e2e sign-in stall comes back after a host-filter scanning exception, look in the filter's own log for loopback requests on a 10 s grid before you suspect app code, because a scanning exception does not take loopback out of the filter's path.
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/10-web-tester.md b/docs/trace/F11/prompts/10-web-tester.md
new file mode 100644
index 0000000..b06fde5
--- /dev/null
+++ b/docs/trace/F11/prompts/10-web-tester.md
@@ -0,0 +1,20 @@
+# 10 · web-tester · F11 · red · round 3 (finding F11/3) · phase 2
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD bdd4cd5)
+
+## Task
+
+Phase 1 is committed as `bdd4cd5` (the orchestrator ran it on a fresh build: the four Sam app-shell journeys fail
+on expected 9, received 10; the other journeys pass). Go on with phase 2 of `09-web-tester.md`: in
+`tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts` only, replace the exact counts in `samOnMyBookings` and
+the sign-out test's reach with the finding's anchors (both GET /api/bookings reads answer 200 within READ_LIMIT, each
+with its own named error; the first upcoming card links to /bookings/00000000-0000-4000-8000-400000000838; the first
+past card links to /bookings/00000000-0000-4000-8000-400000000774). Keep the Hampstead write and every later
+assertion; correct the header comment at :7-11.
+
+Your REQUEST for Node 24 is not needed: run every npm command as `npx -y -p node@24 npm …` (the gates do), so the
+build works. Prove with the full `npx -y -p node@24 npm run e2e -- --ignore-snapshots` in
+`tests/Aries.Bookings.Web.UiCheck` (workers 2) and report its counts. Nothing staged or committed.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/11-reviewer.md b/docs/trace/F11/prompts/11-reviewer.md
new file mode 100644
index 0000000..894250d
--- /dev/null
+++ b/docs/trace/F11/prompts/11-reviewer.md
@@ -0,0 +1,46 @@
+# 11 · reviewer · F11 · review · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD d49785b)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
+`app/shell/`, as ruled on finding F4/6 (requirements §7, 2026-11-19).
+
+## Acceptance
+
+The node's acceptance lines are in the packet (its DAG entry). Findings F11/1 (code, fixed in this branch), F11/2
+(environment, `waiting` on David for criterion F11-2.2) and F11/3 (test, fixed in this branch) are listed in the
+packet with their criteria.
+
+## Task
+
+Review round 1 of F11 from the packet `docs/trace/F11/packet-1.md` (rule rows, the node's DAG entry, findings,
+lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
+d49785b3e88a5646932eef97d0e50269e9a18136 (the packet commit; the prompt commit after it touches `docs/trace/` only).
+The diff leaves out the copied run logs in `docs/trace/F11/findings/<k>-evidence/`; read them in place if you need
+them.
+
+Points the orchestrator wants judged, not answered: (1) step 5 refactor was skipped (gates.log `refactor-skip` gives
+why); (2) the roles check ran on the whole tree each time because `--since` had no baseline for any dispatch
+(gates.log); (3) F11-1.1's meta was amended by the orchestrator to the API's words (`findings/1.json`,
+`orchestrator_notes`); (4) the shell is a pathless parent route, with `onSameUrlNavigation: 'reload'` and
+`runGuardsAndResolvers: 'always'` added; (5) the kit's `body > .k-app-shell` selectors do not match a shell inside
+`app-root`. Write your verdict to `docs/trace/F11/verdicts/1-reviewer.json` with `head_sha` as above.
+
+## Lessons from earlier features
+
+- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
+- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
+- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
+- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/12-security.md b/docs/trace/F11/prompts/12-security.md
new file mode 100644
index 0000000..e21ca35
--- /dev/null
+++ b/docs/trace/F11/prompts/12-security.md
@@ -0,0 +1,36 @@
+# 12 · security · F11 · review · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD d49785b)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` (skip link, nav by role, name · role,
+Sign out, the one main) in the Angular app.
+
+## Acceptance
+
+The node's acceptance lines are in the packet (its DAG entry).
+
+## Task
+
+Security review round 1 of F11 from the packet `docs/trace/F11/packet-1.md` (rule rows, commits, gates.log, the
+diff) against `docs/contracts/`. head_sha is d49785b3e88a5646932eef97d0e50269e9a18136 (the packet commit; the prompt
+commit after it touches `docs/trace/` only). The diff leaves out the copied run logs in
+`docs/trace/F11/findings/<k>-evidence/`; check those in place too.
+
+In scope: Sign out (web-architecture C6: the session store, `sessionStorage` key `aries.session` and the session cache
+all cleared; nothing left that a later visitor can use); the routes moved under a pathless Shell parent (every guarded
+route keeps `authGuard`, admin routes keep `roleGuard('Admin')`, `/sign-in` and `/kit` stay public, the `**` route's
+reach); the role-based nav (links shown are UI only; the API still refuses); router navigation state carrying a
+`Resource` from Find to Book (no trust placed in it beyond the header, the GET still decides); XSS through templates;
+and the committed trail (evidence, prompts, gates.log, context files): no machine name, OS user name, local path,
+secret or token. Do not write any machine or user name you find into the verdict: describe it and give file and line.
+Write your verdict to `docs/trace/F11/verdicts/1-security.json` with `head_sha` as above.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/13-investigator.md b/docs/trace/F11/prompts/13-investigator.md
new file mode 100644
index 0000000..1994ad0
--- /dev/null
+++ b/docs/trace/F11/prompts/13-investigator.md
@@ -0,0 +1,33 @@
+# 13 · investigator · F11 · fail-1 finding 4 · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD b262c8d)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is in `docs/trace/F11/prompts/01-web-tester.md`; findings 1-3 are in
+`docs/trace/F11/findings/`.
+
+## Task
+
+FAIL-1 for F11, finding 4. Evidence: `docs/trace/F11/findings/4-evidence.md` (review round 1's R1, P1, verbatim,
+and the P2s R2 and R3), the verdict `docs/trace/F11/verdicts/1-reviewer.json` and packet `docs/trace/F11/packet-1.md`.
+Also read the prompts in `docs/trace/F11/prompts/` (02-web-builder.md item 4 is the line R1 names).
+
+Confirm or correct R1 against the kit CSS (`src/Aries.Bookings.Web/src/app/kit/css/`), the signed shell pages under
+`docs/design/screens/*/` and `docs/design/screens/_preamble.md`, and the eight screen templates. Decide the kind
+(brief, code, spec, ...). Say what each screen root should become (element, classes, whether the `main-<screen>` ids
+go), and what the parity checks and existing tests need so they still hold. In notes, say whether R3 (kit selectors
+`body:has(> .k-app-shell)` / `body > .k-app-shell` with the shell inside `app-root`) changes what the QA shots will
+show and so must be fixed before QA (it is the designer's file), and whether R2's router options are needed by any
+acceptance line. Earlier root_cause_keys: `grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding
+JSON as your agent file says.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/14-web-tester.md b/docs/trace/F11/prompts/14-web-tester.md
new file mode 100644
index 0000000..d978d2e
--- /dev/null
+++ b/docs/trace/F11/prompts/14-web-tester.md
@@ -0,0 +1,51 @@
+# 14 · web-tester · F11 · red · round 4 (finding F11/4) · after F11/4
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD f3ae924)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/4
+(`docs/trace/F11/findings/4.json`, kind `brief`), criteria both `tightens` A11Y-1:
+
+- F11-4.1: on the seeded app at 1440 and 390, Sam on /find, /bookings, /bookings/<one of his ids>, Book for Thames
+  from Find, /no-such-page, and Priya on /admin/users, /admin/resources, /admin/resources/<Board Room id>: no element
+  has class `s-page`; no element has id main-find, main-book, main-booking, main-my-bookings, main-not-found,
+  main-admin-users, main-admin-resources or main-admin-resource; the routed screen's first element inside
+  `main.k-app-shell__main` (through its host) is a div whose classes are exactly `s-stack-loose` (`s-stack-loose
+  s-measure` on not-found); exactly one main, id main-member or main-admin. /sign-in and /kit still have exactly one
+  main, with `s-page` and id main-sign-in or main-kit, and no app-shell.
+- F11-4.2: Sam on /bookings ready and Priya on /admin/resources ready, at 1440 and 390: the page-header region's left
+  edge equals main's left edge plus main's padding-left (24 px at 1440, 16 px at 390) within 0.5 px, and its right
+  edge equals main's right edge minus main's padding-right within 0.5 px (doubled today, so it fails on HEAD).
+
+## Task
+
+Red for finding F11/4. Write both criteria as failing tests named `A11Y-1 · …`, in
+`tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts` (or a new `journeys/app-shell-frame.spec.ts`; keep the
+shared-database rules of F11/3: no card totals, find your own writes by id). Run them alone and say how they fail at
+HEAD (F11-4.1 on the s-page root and ids; F11-4.2 on the doubled offset).
+
+Also, folded in from review round 1's P2 R2: `src/Aries.Bookings.Web/src/app/app.spec.ts:59-72` reopens /find after
+clearing the session, which made the builder add `onSameUrlNavigation: 'reload'` and `runGuardsAndResolvers:
+'always'`. No acceptance line needs those. Change that case to go to a different guarded URL after the session ends
+(e.g. /bookings) and expect `/sign-in?returnUrl=%2Fbookings` with no shell, keeping what it checks. It may pass at
+HEAD; say whether it does.
+
+Only test files change. Run every npm command as `npx -y -p node@24 npm …`. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
+- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
+- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/15-web-builder.md b/docs/trace/F11/prompts/15-web-builder.md
new file mode 100644
index 0000000..87a92d9
--- /dev/null
+++ b/docs/trace/F11/prompts/15-web-builder.md
@@ -0,0 +1,52 @@
+# 15 · web-builder · F11 · green · round 4 (finding F11/4) · after F11/4
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 89c8759)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/4
+(`docs/trace/F11/findings/4.json`), criteria F11-4.1 and F11-4.2, and review round 1's P2 R2.
+
+## Task
+
+This brief corrects item 4 of `02-web-builder.md`, which was wrong (finding F11/4, kind `brief`): it told you to keep
+`s-page` on each screen's root "so parity's region and class checks still match". Parity reads no class on the root
+(`tests/Aries.Bookings.Web.UiCheck/parity.ts:108-173`), and `s-page` is the kit's frame for a page drawn without the
+shell (`kit/css/data-assistant.css:92-106`), the same frame as `k-app-shell__main` (`:290-297`), so it nested.
+
+1. **Item 4, corrected.** Remove each screen's `div.s-page` root and its `main-<screen>` id in find, book, booking,
+   my-bookings, not-found, admin-resource, admin-resources and admin-users (`features/**/<screen>.html`; e.g.
+   `my-bookings.html:39`). The `s-stack-loose` div that is already the next line (`s-stack-loose s-measure` on
+   not-found) becomes the template's root, straight inside the shell's main, as on the signed shell pages
+   (e.g. `docs/design/screens/my-bookings/ready.html:29-30`). Nothing inside it changes but its indent. `s-page` stays
+   only on sign-in and kit-sink, which keep their own `main`. No frame on the component host, no component styles.
+2. **R2.** Remove `withRouterConfig({ onSameUrlNavigation: 'reload' })` from `app.config.ts` and
+   `runGuardsAndResolvers: 'always'` from the routes in `app.routes.ts`, back to web-architecture C5's
+   `provideRouter(routes, withComponentInputBinding())`. `app.spec.ts`'s session-ends case now goes /find then
+   /bookings (commit 89c8759), so it no longer needs them.
+3. Do not touch `src/app/kit/**` (the body margin, review R3, is left for David).
+
+Make pass without changing any spec: the four failing `A11Y-1 · app-shell frame · …` journeys in
+`journeys/app-shell.spec.ts` (run with `npx -y -p node@24 npm run e2e -- --ignore-snapshots --project=journeys
+--no-deps -g "app-shell frame"`), with the /sign-in and /kit one still passing, and all of Vitest.
+
+Gate under `npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run lint`, `npm run build`, `npm test` all pass.
+Then the full `npx -y -p node@24 npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`; report its
+counts. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
+- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
+- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/16-reviewer.md b/docs/trace/F11/prompts/16-reviewer.md
new file mode 100644
index 0000000..86123d8
--- /dev/null
+++ b/docs/trace/F11/prompts/16-reviewer.md
@@ -0,0 +1,48 @@
+# 16 · reviewer · F11 · review · round 2
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD e34c160)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
+`app/shell/`, as ruled on finding F4/6 (requirements §7, 2026-11-19).
+
+## Acceptance
+
+The node's acceptance lines are in the packet (its DAG entry). Findings F11/1 (code), F11/3 (test) and F11/4
+(brief, from round 1's R1) are fixed in this branch; F11/2 (environment) is `waiting` on David for criterion
+F11-2.2. The packet lists each with its criteria.
+
+## Task
+
+Review round 2 of F11 from the packet `docs/trace/F11/packet-2.md` (rule rows, the node's DAG entry, findings,
+lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
+e34c160dd72d3c194b097af30eb8a9d0e81e7ef5 (the packet commit; the prompt commit after it touches `docs/trace/` only).
+The diff leaves out the copied run logs in `docs/trace/F11/findings/<k>-evidence/`; read them in place if you need
+them.
+
+Points the orchestrator wants judged, not answered: (1) step 5 refactor was skipped (gates.log `refactor-skip`);
+(2) the roles check ran on the whole tree each time because `--since` had no baseline (gates.log); (3) F11-1.1's
+meta was amended by the orchestrator to the API's words (`findings/1.json`, `orchestrator_notes`); (4) round 1's R2
+router options were removed and app.spec's session-ends case now goes /find then /bookings (89c8759, 322ea74);
+(5) round 1's R3, the kit's `body:has(> .k-app-shell)` / `body > .k-app-shell` selectors, is left untouched for
+David, because a fix moves every page beyond his header-only baseline rulings (`findings/4.json` notes); (6) a gates
+run was stopped part way and its lines removed from gates.log (the `note` line; e44db8b). Write your verdict to
+`docs/trace/F11/verdicts/2-reviewer.json` with `head_sha` as above.
+
+## Lessons from earlier features
+
+- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
+- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
+- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
+- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
+- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/17-security.md b/docs/trace/F11/prompts/17-security.md
new file mode 100644
index 0000000..85d1c51
--- /dev/null
+++ b/docs/trace/F11/prompts/17-security.md
@@ -0,0 +1,37 @@
+# 17 · security · F11 · review · round 2
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD e34c160)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` (skip link, nav by role, name · role,
+Sign out, the one main) in the Angular app.
+
+## Acceptance
+
+The node's acceptance lines are in the packet (its DAG entry).
+
+## Task
+
+Security review round 2 of F11 from the packet `docs/trace/F11/packet-2.md` (rule rows, commits, gates.log, the
+diff) against `docs/contracts/`. head_sha is e34c160dd72d3c194b097af30eb8a9d0e81e7ef5 (the packet commit; the prompt
+commit after it touches `docs/trace/` only). The diff leaves out the copied run logs in
+`docs/trace/F11/findings/<k>-evidence/`; check those in place too.
+
+In scope: Sign out (web-architecture C6: the session store, `sessionStorage` key `aries.session` and the session cache
+all cleared; nothing left that a later visitor can use); the routes under a pathless Shell parent, now without
+`runGuardsAndResolvers: 'always'` or `onSameUrlNavigation: 'reload'` (every guarded route keeps `authGuard`, admin
+routes keep `roleGuard('Admin')`, `/sign-in` and `/kit` stay public, the `**` route's reach); the role-based nav
+(links shown are UI only; the API still refuses); router navigation state carrying a `Resource` from Find to Book (no
+trust placed in it beyond the header, the GET still decides); XSS through templates; and the committed trail
+(evidence, prompts, gates.log, context files): no machine name, OS user name, local path, secret or token. Do not
+write any machine or user name you find into the verdict: describe it and give file and line. Write your verdict to
+`docs/trace/F11/verdicts/2-security.json` with `head_sha` as above.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/18-web-tester.md b/docs/trace/F11/prompts/18-web-tester.md
new file mode 100644
index 0000000..b1bc08d
--- /dev/null
+++ b/docs/trace/F11/prompts/18-web-tester.md
@@ -0,0 +1,49 @@
+# 18 · web-tester · F11 · red · round 5 (finding F11/2)
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 6b5a2a1)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/2
+(`docs/trace/F11/findings/2.json`, kind `environment`, layer `tests`). David ruled yes on F11-2.2 (2026-11-20), so
+both testable criteria now apply; F11-2.3 (host) was run and recorded in gates.log, not in this round.
+
+- F11-2.1 (tightens USER-2): given a UiCheck worker not yet signed in as Admin, and a sign-in context whose GET
+  /api/demo-accounts goes to a sink that never answers (as `hold()` does); in a second case the held request is the
+  main bundle `main-*.js`. When `signedInAs(page, 'Admin')` runs, `signInThroughPicker` opens /sign-in and waits for
+  'Sign in as Admin'. Then it fails within 12 s, with one error naming Admin, the /sign-in URL and the held request's
+  path as sent with no answer after about 10 s (`/api/demo-accounts`, then `/main-*.js`); never 'Test timeout of
+  30000ms exceeded' or 'browserContext.close: Target page, context or browser has been closed'.
+- F11-2.2 (adds to USER-2): given `npm run e2e -- --ignore-snapshots` against the seeded app on the local Docker
+  Postgres path; when the run ends, passed or failed, and `artifacts/e2e-runs/<UTC timestamp>/` is read; then it holds
+  `probe.log`, whose lines run from the first 200 from /health until the API stops, at most about 500 ms apart, for
+  two targets: the API's GET /health and a loopback HTTP server that `e2e.mjs` started itself. Each line has a UTC
+  time, the target, a status or 'no answer', and the elapsed ms. No line holds a token, the seed password, the signing
+  key or a connection string. When a test failed, the console names each target's longest gap with its UTC start.
+
+## Task
+
+Red for F11/2. Write each criterion as a failing test named `USER-2 · …` in the UiCheck project (for 2.1, e.g. a
+journey or support test that drives `signedInAs` with a held route; for 2.2, a test that runs or reads what
+`scripts/e2e.mjs` writes, e.g. a `node --test` file over its probe module, or the run-folder check, your choice, said
+in notes). The proposed fix in the finding names `scripts/e2e.mjs` (probe.log) and `support/app.ts`
+(`signInThroughPicker` limits); leave both unchanged this step except throwing stubs if a test needs a name to
+exist. Keep the F3/2 session wait (`app.ts:40`) as it is. Do not raise the test timeout, add retries or mark tests
+flaky. Run the new tests alone and say how each fails at HEAD. Only UiCheck test files change; no package, no
+production code. Run npm as `npx -y -p node@24 npm …`. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
+- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/19-web-tester.md b/docs/trace/F11/prompts/19-web-tester.md
new file mode 100644
index 0000000..3d3833e
--- /dev/null
+++ b/docs/trace/F11/prompts/19-web-tester.md
@@ -0,0 +1,40 @@
+# 19 · web-tester · F11 · green · round 5 (finding F11/2)
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 6d97d0f)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+Criteria F11-2.1 and F11-2.2 of finding F11/2 (`docs/trace/F11/findings/2.json`), now failing tests at 6d97d0f.
+
+## Task
+
+Fix for F11/2 (layer `tests`, so the tester makes its own red pass). Make pass without changing either test file:
+
+- `runner/sign-in-hold.spec.ts` (F11-2.1): in `support/app.ts`, `signInThroughPicker` gives `goto('/sign-in')` and
+  the wait for the demo-picker button each a limit of about 10 s. Past it, throw one error naming the role, the page
+  URL and each same-origin request still waiting, with its path and seconds waited (track the sign-in page's
+  request / requestfinished / requestfailed events, as your red notes said). Keep the F3/2 session wait (`app.ts:40`)
+  as it is. No raised test timeout, no retries, no flaky marks.
+- `scripts/e2e-probe.test.mjs` (F11-2.2): `scripts/e2e.mjs` starts a small loopback HTTP server of its own, probes it
+  and the API's `/health` every 500 ms from the first 200 until the API stops, and writes `probe.log` in the run's
+  folder in the line format your red notes fixed; on a failed run it prints each target's longest gap with its UTC
+  start. Nothing secret in any line. Stop the server and the probe on every exit path.
+
+Only UiCheck files (no package, no production code). Then run, under `npx -y -p node@24`: both tests alone, then
+`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck` (report counts; the new probe.log must
+appear in its run folder), and `node --test scripts/` there. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/20-designer.md b/docs/trace/F11/prompts/20-designer.md
new file mode 100644
index 0000000..e4e9a23
--- /dev/null
+++ b/docs/trace/F11/prompts/20-designer.md
@@ -0,0 +1,39 @@
+# 20 · designer · F11 · kit change · round 5 (review round 1 R3)
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 751829b)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The signed shell pages (`docs/design/screens/*/*.html`) draw `.k-app-shell` straight under `body`, with the bar edge
+to edge and no body margin; sign-in draws `main.s-page` straight under `body`. In the Angular app both sit inside
+`app-root` (the shell one level further, in `app-shell`'s host), so the body rules never match. David ruled
+(2026-11-20, `tests/ratchet.rulings.txt`) to fix it now: every page moves by the 8 px user-agent body margin, and the
+QA shots after this change are the new baselines.
+
+## Task
+
+Review round 1's R3 (`docs/trace/F11/verdicts/1-reviewer.json`, the P2 at `kit/css/data-assistant.css:130`) and the
+investigator's notes in `docs/trace/F11/findings/4.json`. In `src/Aries.Bookings.Web/src/app/kit/css/`:
+
+1. Make the page-level rules for the app-shell (`body:has(> .k-app-shell)` and `body > .k-app-shell`, ~:130-135) and
+   for a page drawn without the shell (`body:has(> .s-page)`, ~:96) also match when the element sits inside the
+   Angular app (`app-root`, and the shell inside its component host), so the app's body has no margin and the shell
+   gets its min-height, exactly as on the signed pages. The signed HTML pages must still render as before.
+2. Reword the two lines that contradict the signed shell pages: the kit comment at ~:92 that lists not-found as a page
+   drawn without the shell (its signed pages draw the shell), and `docs/design/screens/_preamble.md:357` "`<main>`
+   carries `s-page`", which holds only for a page with no shell.
+
+No component styles, no change to tokens or other kit parts, no screen template. Then, in
+`tests/Aries.Bookings.Web.UiCheck`, run `npx -y -p node@24 npm run e2e -- --ignore-snapshots` and report its counts,
+plus `npm run build` in `src/Aries.Bookings.Web`. Say in notes the body margin and the shell bar's box at 1440 on
+/bookings before and after. Nothing staged or committed.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/21-reviewer.md b/docs/trace/F11/prompts/21-reviewer.md
new file mode 100644
index 0000000..03be6e7
--- /dev/null
+++ b/docs/trace/F11/prompts/21-reviewer.md
@@ -0,0 +1,48 @@
+# 21 · reviewer · F11 · review · round 3
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 3d6533a)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
+`app/shell/`, as ruled on finding F4/6 (requirements §7, 2026-11-19).
+
+## Acceptance
+
+The node's acceptance lines are in the packet (its DAG entry). Findings F11/1 to F11/4 are all fixed in this branch;
+the packet lists each with its criteria.
+
+## Task
+
+Review round 3 of F11 from the packet `docs/trace/F11/packet-3.md` against `docs/contracts/`. The code under review
+is at 3d6533a0c07ca9644309fae265a9708f93f242aa (the packet commit). The prompts commit right after it touches
+`docs/trace/` only, and the stop hook checks HEAD, so write HEAD's sha as `head_sha` (the hook names it if asked).
+The diff leaves out `docs/trace/F11/findings/<k>-evidence/`; read them in place if needed.
+
+Since round 2 (PASS at 313c8d7), David ruled on 2026-11-20 (requirements §7, `tests/ratchet.rulings.txt`): R3 fixed
+now with wider baselines; F11-2.2 yes; Book's meta stays 'L4, 8 seats'; bundle warning raised to 650 kB; bug2/5
+answered by F11/2. Points to judge, not answer: (1) F11/2's red spec was changed after red on David's yes
+(a856137: the held route is left paused, since Chromium fails a request from the server-less stand-in sent on to a
+loopback sink); the commit leaves `sinkOrigin` unused; (2) the fix (751829b) was written by the web-tester, as the
+finding's layer is `tests`; (3) the kit change ee7ee3d (designer) has no red test of its own; QA's shots are its
+check, and audit-kit was not run in this worktree; (4) the orchestrator's extra gate g6 (`node --test` over
+`scripts/*.test.mjs`, which no /feature gate runs) first ran before g5 and broke it (gates.log note), now runs last;
+(5) the probe's first version caught a live 10 s stall on both targets with its own thread held (751829b body).
+Write your verdict to `docs/trace/F11/verdicts/3-reviewer.json`.
+
+## Lessons from earlier features
+
+- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
+- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
+- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
+- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/22-security.md b/docs/trace/F11/prompts/22-security.md
new file mode 100644
index 0000000..da10d3b
--- /dev/null
+++ b/docs/trace/F11/prompts/22-security.md
@@ -0,0 +1,35 @@
+# 22 · security · F11 · review · round 3
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD 3d6533a)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` (skip link, nav by role, name · role,
+Sign out, the one main) in the Angular app.
+
+## Acceptance
+
+The node's acceptance lines are in the packet (its DAG entry).
+
+## Task
+
+Security review round 3 of F11 from the packet `docs/trace/F11/packet-3.md` against `docs/contracts/`. The code under
+review is at 3d6533a0c07ca9644309fae265a9708f93f242aa (the packet commit). The prompts commit right after it touches
+`docs/trace/` only, and the stop hook checks HEAD, so write HEAD's sha as `head_sha`. Check
+`docs/trace/F11/findings/<k>-evidence/` in place too.
+
+New since round 2 (PASS): the UiCheck probe (`scripts/probe.mjs`, `scripts/probe-worker.mjs`, `scripts/e2e.mjs`):
+a loopback HTTP server of its own and `probe.log` lines in each run folder; no token, seed password, signing key or
+connection string may reach a line, the console or a committed file; the server listens on loopback only and stops on
+every exit path. `support/app.ts`'s sign-in errors name request paths (no query, no token, no body). The kit CSS
+change (selectors only). Still in scope: Sign out, the guarded routes, the role nav, the Find-to-Book state, XSS, and
+the committed trail (no machine name, OS user name, local path, secret or token; do not write any you find into the
+verdict, describe it with file and line). Write your verdict to `docs/trace/F11/verdicts/3-security.json`.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/23-investigator.md b/docs/trace/F11/prompts/23-investigator.md
new file mode 100644
index 0000000..d2d25ab
--- /dev/null
+++ b/docs/trace/F11/prompts/23-investigator.md
@@ -0,0 +1,31 @@
+# 23 · investigator · F11 · fail-1 finding 5 · round 1
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD f9cbc62)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+The node's acceptance is in `docs/trace/F11/prompts/01-web-tester.md`; findings 1-4 are in `docs/trace/F11/findings/`.
+
+## Task
+
+FAIL-1 for F11, finding 5. Evidence: `docs/trace/F11/findings/5-evidence.md` (review round 3's R1, P1, verbatim, the
+P2s R2 and R3), the verdict `docs/trace/F11/verdicts/3-reviewer.json`, packet `docs/trace/F11/packet-3.md`, and the
+prompts in `docs/trace/F11/prompts/` (20-designer.md is the kit change's brief).
+
+Confirm or correct R1 against `docs/contracts/` (design-system C11, C12; screens C9) and the audit scripts under
+`.claude/scripts/design/` (how each runs, what it needs installed, what it writes, whether running it changes tracked
+files). Decide the kind (brief, harness, environment, ...). Say exactly which audits must run, with which commands,
+where they write, and what result counts as a pass, so the orchestrator can run them as a gate. Say whether installing
+that folder's locked dependencies (its own lockfile, no new package) is in scope or is a package request. In notes,
+say whether the P2s R2 and R3 should be folded into this round and how. Earlier root_cause_keys:
+`grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as your agent file says.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/prompts/24-web-tester.md b/docs/trace/F11/prompts/24-web-tester.md
new file mode 100644
index 0000000..438101a
--- /dev/null
+++ b/docs/trace/F11/prompts/24-web-tester.md
@@ -0,0 +1,43 @@
+# 24 · web-tester · F11 · refactor · round 6 (review round 3 P2s R2, R3)
+
+Node: F11 · App shell
+Worktree: .claude/worktrees/F11 (HEAD b9af3e2)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
+| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
+
+## Acceptance
+
+Unchanged. Every test that passes now still passes, with the same assertions. This is a refactor: no test is
+weakened, removed or renamed.
+
+## Task
+
+Review round 3's two P2s (`docs/trace/F11/verdicts/3-reviewer.json`), as `docs/trace/F11/findings/5.json`'s notes
+describe:
+
+1. **R2, `runner/sign-in-hold.spec.ts`.** After a856137 the held request is left paused, so the sink is dead code. Drop
+   the unused `sinkOrigin` parameter of `serveStandIn`, `openSink` and its call, and its release in `restore`.
+   Rewrite the comments that still describe a sink (around :14-15 and :113-114) to say the held request is left
+   paused and never answered. Fix :9's cite of `support/app.ts:44` to the context close's current line.
+2. **R3, `scripts/e2e-probe.test.mjs` and `scripts/e2e.mjs`.** The probe test's two nested runs go through
+   `e2e.mjs:218-221`, which copies their 1-2 test report over `artifacts/test-results/e2e.json`, the file g4, g5 and
+   QA read. Give `e2e.mjs` a way to send that copy elsewhere (e.g. an environment variable naming the latest-report
+   path, default unchanged), and have the probe test set it to a temp location, so its runs never touch
+   `artifacts/test-results/e2e.json`. Keep the bug2-1.1 evidence test passing.
+
+Then, under `npx -y -p node@24`, in `tests/Aries.Bookings.Web.UiCheck`: `npx playwright test
+runner/sign-in-hold.spec.ts --project=1440` (3/3), and `E2E_SKIP_BUILD=1 node --test --test-concurrency=1
+"scripts/*.test.mjs"` (3/3). Show that `artifacts/test-results/e2e.json`'s mtime and size are unchanged by the scripts
+run. Only UiCheck files change. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F11/5: When a node changes tokens.css, kit CSS or the fonts after D3, the orchestrator itself installs .claude/scripts/design from its lockfile and runs audit-kit.mjs and then audit-screens.mjs --shots over every screen as a gate; an audit that could not run is a FAIL, never exit 0.
+- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F11/verdicts/1-reviewer.json b/docs/trace/F11/verdicts/1-reviewer.json
new file mode 100644
index 0000000..94142d1
--- /dev/null
+++ b/docs/trace/F11/verdicts/1-reviewer.json
@@ -0,0 +1,55 @@
+{
+  "schema_version": 1,
+  "agent": "reviewer",
+  "node": "F11",
+  "round": 1,
+  "head_sha": "d49785b3e88a5646932eef97d0e50269e9a18136",
+  "verdict": "FAIL",
+  "rules_checked": [
+    "A11Y-1",
+    "USER-2"
+  ],
+  "rules_missing": [],
+  "findings": [
+    {
+      "id": "R1",
+      "rule_id": "A11Y-1",
+      "severity": "P1",
+      "file": "src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html",
+      "line": 39,
+      "what": "The eight screens' roots are now div.s-page (id main-<screen>) inside the shell's main. No signed shell page has this, and it applies the frame's padding and max-width twice.",
+      "why": "The kit says s-page is the frame for a page drawn without the app-shell, the same frame as k-app-shell__main (kit/css/data-assistant.css:92-106, 290-297). Every signed shell page puts s-stack-loose straight inside main.k-app-shell__main; only sign-in uses s-page. That is screens C3 composition and design-system C7. The same wrapper is at find.html:14, book.html:24, booking.html:23, not-found.html:1, admin-resource.html:49, admin-resources.html:11 and admin-users.html:26. The gutters double (24+24 px at 1440, 16+16 px at 390) and the content gets narrower below the header. David's baseline rulings (tests/ratchet.rulings.txt:3-10) say they cover the shell's header only, so the QA shots would record a layout change he has not ruled on. The leftover main-<screen> ids on non-landmark divs are misleading. Root cause is the brief: 02-web-builder.md item 4 told the builder to keep s-page."
+    },
+    {
+      "id": "R2",
+      "rule_id": "USER-2",
+      "severity": "P2",
+      "file": "src/Aries.Bookings.Web/src/app/app.config.ts",
+      "line": 14,
+      "what": "onSameUrlNavigation 'reload' (app-wide) and runGuardsAndResolvers 'always' (each guarded route) were added. No acceptance line needs them; only app.spec's /find-to-/find case does.",
+      "why": "Slop item 4, invented requirement. web-architecture C5 names the router setup as provideRouter(routes, withComponentInputBinding()). F4-6.4 goes from Sign out to /sign-in and then to /bookings, a new URL each time, so the default router would re-run authGuard anyway. The change makes guards re-run on every query-param change and every same-URL click across the app (app.routes.ts:28-35). No bug found, so P2. It should be a stated decision, not a side effect of how a test was written."
+    },
+    {
+      "id": "R3",
+      "rule_id": "A11Y-1",
+      "severity": "P2",
+      "file": "src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css",
+      "line": 130,
+      "what": "The kit rules body:has(> .k-app-shell) and body > .k-app-shell never match, as the shell sits inside app-root. The body keeps its default margin and the shell has no min-height.",
+      "why": "The signed pages have the shell as a direct child of body (e.g. docs/design/screens/my-bookings/ready.html:11-12), so the built shell does not render the way the signed app-shell snippet does (design-system C7). The kit is the designer's file and the builder was rightly barred from it. The fix belongs to the designer, and it should be dispatched before the QA baselines are shot, or the shots will record the margin."
+    }
+  ],
+  "notes": [
+    "Orchestrator point 1 (refactor skipped): accepted. The kit has no icon component (kit/index.ts exports only AlternativeCard, BookingCard, DateField and TimeField), so pasting the snippet's SVG matches what the screens already do. Moving the nav arrays to core would be speculative. No refactor commit exists, so no refactor commit changed a test.",
+    "Orchestrator point 2 (roles check on the whole tree): accepted as at least as strict as a --since check, because every dispatch was committed before the next one, so the dirty set was that dispatch's own work. The missing --since baseline is a harness gap for David, not an F11 defect.",
+    "Orchestrator point 3 (F11-1.1 meta amended): accepted. The app may only show the API's words. The API has no floor field, and the ready state has shown 'L4, 8 seats' since F4, so the loading header now matches ready. Inventing 'L4' from seed.json would break the rule that screens show only API data. The gap between the signed page and the API stays an open decision for David, recorded in findings/1.json orchestrator_notes. The amendment came before red (f1ced7a precedes c5c1c2d), so no red test was loosened.",
+    "Orchestrator point 4 (pathless parent route): the structure is sound. sign-in and kit sit outside the shell, every guarded screen is a child, and the shell's main holds the outlet. The '**' route inside the shell has no authGuard, as on main, so a signed-out user on an unknown path gets the shell's main with no header. The two router options are R2.",
+    "Orchestrator point 5 (kit selectors): R3. The s-page doubling (R1) is a separate problem, in F11's own templates.",
+    "Book's seeded header stays when the resource read fails. That matches the signed book error page, which still draws Thames, 6 / 8 and its meta (docs/design/screens/book/error.html:36-40), so it is consistent with lesson F3/7.",
+    "TDD order: red 278bc2e before green 9d5973f; red c5c1c2d before green 514bfea; red bdd4cd5 before cea34de. Every red and green commit carries Node, Step and Rule, plus Finding where it belongs. cea34de is labelled Step: green but changes only a test file. It is the fix for a test-kind finding, and finding F11/3 (criteria F11-3.1 to 3.3) authorised the change. Its new checks (both reads answer 200, then the 838 and 774 seed anchors) replace a count that depended on file order, so I do not count it as a weakened test.",
+    "I had no git access, so I could not inspect each commit's diff to confirm that red 278bc2e's Shell stub was empty or threw. At HEAD there is no NotImplemented or stub text in src/.",
+    "Acceptance F4-6.5's 'When the e2e suite runs with baselines' has not run yet: every g4 used --ignore-snapshots and no snapshot PNG changed in the branch. By e2e C1 that happens at the node's QA. R1 and R3 should be settled before then.",
+    "At HEAD, findings/1.json and findings/3.json still say status 'open' although the branch fixes them, and F11/2 is 'waiting' on David for F11-2.2. The node cannot close while F11/2 waits.",
+    "Lessons: F11/3 applied (no card total; a booking for Sam is written first, found by its id and with a fixed Idempotency-Key). F11/1 applied (04-web-tester.md ordered the page-header sweep). F4/6 applied (F11 owns the shell). F4/3 applied (the tests' main locators were named in the brief and still hold with one main). F3/7 applied (book loading and error headers match their signed pages). F3/5 applied (app-shell.spec.ts:201-209 resets focus before the Tab check)."
+  ]
+}
diff --git a/docs/trace/F11/verdicts/1-security.json b/docs/trace/F11/verdicts/1-security.json
new file mode 100644
index 0000000..0dddd0d
--- /dev/null
+++ b/docs/trace/F11/verdicts/1-security.json
@@ -0,0 +1,33 @@
+{
+  "schema_version": 1,
+  "agent": "security",
+  "node": "F11",
+  "round": 1,
+  "head_sha": "d49785b3e88a5646932eef97d0e50269e9a18136",
+  "verdict": "PASS",
+  "rules_checked": [
+    "API2:2023",
+    "API5:2023"
+  ],
+  "rules_missing": [],
+  "findings": [],
+  "notes": [
+    "Sign out (src/Aries.Bookings.Web/src/app/shell/shell.ts:55) calls SessionStore.clear(), which removes sessionStorage key aries.session and sets the signal to null. It then calls SessionCache.clear() and navigates to /sign-in. The header is drawn only under @if (user()), so no shell is left. shell.spec.ts:179 and journeys/app-shell.spec.ts:234 cover it. web-architecture C6 is met. Shell repeats AuthService.signOut (core/api/auth.service.ts:45) instead of calling it. The two are identical today, so I did not file it.",
+    "Routes (app.routes.ts): '' redirect, /sign-in and /kit stay outside the Shell and public. Every moved route keeps authGuard with its runGuardsAndResolvers setting. The three admin routes (admin/users, admin/resources, admin/resources/:id) keep roleGuard('Admin'). /forbidden keeps authGuard. The '**' route has no authGuard, but it was unguarded before F11 (docs/trace/F3/packet-1.md:6983 shows the same line). It renders only a static not-found page and echoes the path through escaped interpolation. No data is reachable, so I did not file it.",
+    "Role-based nav (shell.ts:13-26, shell.html:7): the links are UI only. With no user the role defaults to Member, which is the narrower list. The nav adds no API call, and the API enforcement for USER-2 (401/403) was not changed in this diff. The Admin nav links /admin/bookings, /admin/utilisation and /activity have no route yet and fall to '**' (not-found), so they reach nothing.",
+    "Router state Find to Book (find.html:190, book.ts:41 and 297-301): the state is read once from currentNavigation and used only if it is an object whose id equals the resourceId query value. It fills the header until the GET /api/resources/{id} answer replaces it. Every page action (the create body, the alternatives) still takes its input from the query parameters and the form, never from the seed. The Resource shape holds no sensitive field (id, name, type, location, description, seats, features, plate, retired). history.state may outlive sign-out in the same tab, but it holds reference data every signed-in user can read and the guards stop a later visitor reaching /book.",
+    "XSS: no innerHTML, outerHTML, bypassSecurityTrust, eval, new Function, insertAdjacentHTML or document.write in src/Aries.Bookings.Web/src. No localStorage or document.cookie. The only Authorization write is auth.interceptor.ts:9. No absolute http(s) URL in non-spec app code except the SVG xmlns, which is not a request. Shell and not-found use only {{ }} interpolation and property or attribute bindings. The skip link href is built from a fixed id (main-member or main-admin).",
+    "Committed trail: I searched docs/trace/F11 (findings, evidence folders, prompts, gates.log, 1.json to 3.json) and docs/context for drive-letter paths, user-profile or home paths, AppData, worktree paths, COMPUTERNAME, USERNAME, computer= and user= attributes, JWT, sk-, ghp_, github_pat_, PEM headers, Bearer values, and password or connection strings with values. I found none. The logs use <repo> and <home> in place of path prefixes. The run ports (127.0.0.1 with a port) are throwaway loopback ports. 2-evidence.md names the host's network-filter product and David's exception for it. That is host configuration, not a machine or user name, so I did not file it.",
+    "Test code (tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:55-61, support/app.ts) reads the access token that the e2e sign-in stored at runtime. It uses it against the E2e instance only, and no token or password is committed.",
+    "Out, API1:2023: no route with an id and no list added or changed; the diff is Angular web and tests only.",
+    "Out, API3:2023: no request or response shape added in the API.",
+    "Out, API4:2023: no list, search, upload or assistant call added.",
+    "Out, API6:2023: no booking write path changed; book.ts only seeds a display header.",
+    "Out, API7:2023: no outbound call; every client call is a relative /api path.",
+    "Out, API8:2023: no Program.cs, header, CORS or options change; no CORS added.",
+    "Out, API9:2023: no route added under /api; the new Angular routes are client routes only.",
+    "Out, API10:2023: the assistant adapter and tool handlers are not touched.",
+    "Out, LLM01, LLM02, LLM05, LLM06 and LLM07:2025: F11 is not the assistant node and the assistant panel is F7's.",
+    "Always checks: no raw SQL in the diff; no new package or project reference (no package.json or csproj change); no secret under src/Aries.Bookings.Web; no CORS."
+  ]
+}
diff --git a/docs/trace/F11/verdicts/2-reviewer.json b/docs/trace/F11/verdicts/2-reviewer.json
new file mode 100644
index 0000000..b4eabfa
--- /dev/null
+++ b/docs/trace/F11/verdicts/2-reviewer.json
@@ -0,0 +1,29 @@
+{
+  "schema_version": 1,
+  "agent": "reviewer",
+  "node": "F11",
+  "round": 2,
+  "head_sha": "313c8d7e858416b89aa93f6809516d8807f98306",
+  "verdict": "PASS",
+  "rules_checked": [
+    "A11Y-1",
+    "USER-2"
+  ],
+  "rules_missing": [],
+  "findings": [],
+  "notes": [
+    "head_sha: the prompt named e34c160dd72d3c194b097af30eb8a9d0e81e7ef5 (the packet commit), but the stop hook (G7) requires HEAD, which is 313c8d7e858416b89aa93f6809516d8807f98306. The prompt says 313c8d7 is the round 2 prompts commit and touches docs/trace only. I reviewed the code at e34c160 and could not confirm 313c8d7's diff myself. The harness should give the reviewer the sha the hook checks.",
+    "Round 1 R1 (finding F11/4) is fixed at HEAD. Each of the eight screen templates has exactly one top-level element after its ng-templates: div.s-stack-loose in find.html:14, book.html:24, booking.html:23, my-bookings.html:39, admin-resource.html:49, admin-resources.html:11 and admin-users.html:26, and div.s-stack-loose s-measure in not-found.html:1. This matches the signed shell pages, e.g. activity/ready.html:33-34. A grep of src/app finds s-page only on sign-in.html:8, kit-sink.html:3 and the kit CSS. No main-<screen> id is left, and no code or test reads one.",
+    "F11-4.1 and F11-4.2 are tests whose arrange, act and assert match the criteria. app-shell.spec.ts:340-419 covers Sam's five pages, Priya's three and /sign-in plus /kit, at 1440 and 390. It checks for no .s-page, no screen main id, one main with the right id, and the exact root classes through the component host. app-shell.spec.ts:451-476 measures the page-header's inset against main's computed padding on both sides, within 0.5 px. The new tests write nothing and use seed rows or the beforeAll booking found by its id (lesson F11/3).",
+    "Orchestrator point 1 (refactor skipped): accepted. This round's greens only unwrap templates and remove two router options. There was nothing to refactor, and no refactor commit exists, so none changed a test.",
+    "Orchestrator point 2 (roles check on the whole tree): accepted, as in round 1. In red-F11-4 the whole-tree check flagged tests/rule-counts.json. That file is the orchestrator's g5 floor, and it was committed as 872ef66 before the check ran again. The floor only goes up: A11Y-1 28 to 48, USER-2 114 to 129. The missing --since baseline is still a harness gap for David.",
+    "Orchestrator point 3 (F11-1.1's meta amended): accepted, as in round 1. The amendment (f1ced7a) came before red c5c1c2d, and it holds the app to the API's words. The gap between the signed page's 'L4' and the API stays open for David.",
+    "Orchestrator point 4 (R2): accepted. app.config.ts:14 is again provideRouter(routes, withComponentInputBinding()), as web-architecture C5 says. grep finds no runGuardsAndResolvers or onSameUrlNavigation in src/. The app.spec.ts:61-74 case changed from /find-to-/find to /find-to-/bookings. It still asserts the exact URL /sign-in?returnUrl=%2Fbookings and no Shell, so the assertions are as strong as at red 278bc2e (compared with packet-1.md:1652-1665). It now follows F4-6.4's path. The same-URL scenario it dropped was not an acceptance line, so I do not count this as a weakened test.",
+    "Orchestrator point 5 (round 1 R3, kit selectors): leaving it for David is right. The fix is in a designer-owned kit file and moves every page, sign-in included, beyond his header-only baseline rulings (tests/ratchet.rulings.txt:3-10). R3 is still open as a P2. It must be ruled on before the F11 QA shots, or they will record the 8 px inset bar.",
+    "Orchestrator point 6 (stopped gates run): I accept the result but not the trail as written. The gates I read as evidence (g1-g5 at e44db8b) are a full run on the committed tree. Their counts match the run before: 116, 152, 37, 326 and 378, plus 200 e2e. Two gaps in gates.log:61 should go to David. First, the note line is stamped 03:35:12 but records a kill 'at 03:36', so it was written or edited after its own timestamp. Second, the killed child ran until 03:36, while the kept run's g1 and g2 lines (03:35:52-03:36:39) carry the same HEAD e44db8b. The log alone cannot show which process wrote those g2 lines, or that both did not run in the tree at once. This is not an F11 rule defect, so it is not a finding.",
+    "Rules: A11Y-1 has passing-path tests: the app-shell landmark, skip-link and frame journeys, and support/app.ts:204-627, where a signed-in first Tab must hit the skip link with a solid 2 px outline. Its failing-path tests are the frame and inset problem lists, and my-bookings axe with the F4/6 exception removed (parity/my-bookings.spec.ts). USER-2 has passing-path tests (the nav per role, the name and role, Sign out). Its failing-path tests are signed out to /sign-in?returnUrl with no GET /api/bookings, and app.spec.ts:61-74.",
+    "TDD order this round: red 89c8759 comes before green 322ea74. Both carry Node, Step, Rule (A11Y-1, USER-2) and Finding: F11/4. gates.log:60 records the frame tests failing at red on assertions: s-page roots, screen ids, 48/32 px insets. I still have no git access, so I could not diff 89c8759 against 322ea74 to prove green changed no spec. At HEAD the frame specs match the F11/4 criteria exactly, and the brief (15-web-builder.md:37) forbade spec changes.",
+    "Lessons: F11/4 applied (15-web-builder.md item 1, and the template roots at HEAD). F11/3 applied: the new frame journeys wait on seed anchors and the beforeAll booking's id, not on a card total. F11/1 does not apply this round, because regions_in_scope did not change. F4/6 and F4/3 applied, as in round 1. F3/7 does not apply, because no page-header content changed this round.",
+    "Open items, not findings: F4-6.5 ('When the e2e suite runs with baselines') has not run yet, since every g4 used --ignore-snapshots. QA does that. F11/2 is still waiting on David for F11-2.2, so the node cannot close until he rules."
+  ]
+}
diff --git a/docs/trace/F11/verdicts/2-security.json b/docs/trace/F11/verdicts/2-security.json
new file mode 100644
index 0000000..49fc58d
--- /dev/null
+++ b/docs/trace/F11/verdicts/2-security.json
@@ -0,0 +1,31 @@
+{
+  "schema_version": 1,
+  "agent": "security",
+  "node": "F11",
+  "round": 2,
+  "head_sha": "313c8d7e858416b89aa93f6809516d8807f98306",
+  "verdict": "PASS",
+  "rules_checked": [
+    "API2:2023",
+    "API5:2023"
+  ],
+  "rules_missing": [],
+  "findings": [],
+  "notes": [
+    "head_sha is HEAD 313c8d7, the round 2 prompts commit. The dispatch prompt gave e34c160, the packet commit. The commit after it touches docs/trace only, so the code I reviewed is the same.",
+    "API2:2023 In. Sign out in src/Aries.Bookings.Web/src/app/shell/shell.ts:55 calls SessionStore.clear(), which removes sessionStorage key aries.session and sets the signal to null. It then calls SessionCache.clear(), which empties the map, and navigates to /sign-in. The 401 path in core/problem/error.interceptor.ts does the same. Neither the session store nor the session cache holds any other state, and nothing else in core/ is a root-level state holder. auth.interceptor.ts adds Bearer only to URLs that start with /api/. Grep found no localStorage, cookie, eval, DomSanitizer or bypassSecurityTrust in non-spec web source. The only token read in the diff is at runtime in a UiCheck journey, from sessionStorage, and none is committed.",
+    "API5:2023 In, UI side only. src/Aries.Bookings.Web/src/app/app.routes.ts keeps authGuard on find, book, bookings, bookings/:id and forbidden. The three admin routes (admin/users, admin/resources, admin/resources/:id) keep authGuard plus roleGuard('Admin'). Only /sign-in and /kit are public, as web-architecture C5 requires. runGuardsAndResolvers and onSameUrlNavigation no longer appear anywhere in src, and app.config.ts uses provideRouter with withComponentInputBinding only. Guards re-run on each fresh activation, so Back after Sign out hits authGuard again. The ** route has no guard and renders only the not-found screen with no API call. That screen shows the requested path through interpolation, so it reveals no data and has no markup sink. The role nav in shell.ts (MEMBER_NAV and ADMIN_NAV) is a static list that only hides links. Per USER-2 the API still refuses each request, and this diff does not touch the API.",
+    "Router navigation state from Find to Book (book.ts seedHeader, find.html:189). The state resource is used only when its id equals the resourceId query parameter, is cleared after a single use, and is rendered by interpolation. It is replaced by the answer to GET /api/resources/{id}. It is the user's own reference data (resource names, seats), not a permission decision, so no trust is placed in it beyond the header. The history entry may keep the resource after Sign out, but it holds no user data.",
+    "XSS. Every [href] and [attr.href] binding in the diffed templates has a fixed prefix ('#', '/bookings/' or '/find') and goes through Angular's URL sanitiser. There is no innerHTML, outerHTML or bypassSecurityTrust, and the shell, not-found and booking templates use only interpolation. The inline SVG icons are static template markup.",
+    "Committed trail. I checked docs/trace/F11 (prompts, findings, evidence logs, error-context snapshots, gates.log) and docs/context/*f11* for drive paths, user-profile paths, machine and OS user names, home folders, JWTs, Bearer values, sk- keys, ghp_ and github_pat_ tokens, PEM headers, connection-string passwords and API-key assignments. I found none. The run logs show the content root as <repo>\\artifacts\\e2e-app, and stdout and stderr hold only listener lines on 127.0.0.1. Evidence file 2-evidence.md states that machine and user names were searched for and none are present, and my search agrees. It does name the host's antivirus product and its internal log file names (2-evidence.md lines 4 to 5 and 22 to 38). That product is already named in earlier committed context files, and it is not a machine name, user name, path or secret, so I raise no finding. The pre-commit privacy scan is not what I relied on.",
+    "Secrets and bundle. No key, password, signing key or connection string was added under src/Aries.Bookings.Web or in the diff. There is no raw SQL, because the diff has no server code. There is no CORS change. There are no package or project reference changes, because package.json and the csproj files are not in the diff.",
+    "Out, API1:2023: no route with an id and no list changed. This is a web-only diff.",
+    "Out, API3:2023: no request or response record changed.",
+    "Out, API4:2023: no list, search, upload or assistant call added.",
+    "Out, API6:2023: no booking write path changed. Only the Resource handoff between screens was added.",
+    "Out, API7:2023: no outbound HTTP call. Every web call is a relative /api/ URL.",
+    "Out, API8:2023: Program.cs, headers, options and error handling are untouched.",
+    "Out, API9:2023: no route added. The new client routes are Angular routes, not API routes.",
+    "Out, API10:2023 and LLM01, LLM02, LLM05, LLM06, LLM07:2025: the assistant adapter and tools are not touched, and F11 is not the assistant node. The Assistant opener is F7's."
+  ]
+}
diff --git a/docs/trace/F11/verdicts/3-reviewer.json b/docs/trace/F11/verdicts/3-reviewer.json
new file mode 100644
index 0000000..85161aa
--- /dev/null
+++ b/docs/trace/F11/verdicts/3-reviewer.json
@@ -0,0 +1,53 @@
+{
+  "schema_version": 1,
+  "agent": "reviewer",
+  "node": "F11",
+  "round": 3,
+  "head_sha": "d5d634fce6e6922a06765d5dab8ec0db7ea8afb7",
+  "verdict": "FAIL",
+  "rules_checked": [
+    "A11Y-1",
+    "USER-2"
+  ],
+  "rules_missing": [],
+  "findings": [
+    {
+      "id": "R1",
+      "rule_id": "A11Y-1",
+      "severity": "P1",
+      "file": "src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css",
+      "line": 98,
+      "what": "Kit CSS changed after D3 (ee7ee3d: s-page and app-shell body rules, :98 and :134-139) without audit-kit.mjs or the screens audit re-run, and no test in the suite checks the new rules.",
+      "why": "design-system C12 and screens C9: after D3 any kit CSS change is a design change and both audits re-run. C11 calls audit-kit A11Y-1's check for the kit, and the A11Y-1 row names the kit and screens audits. gates.log 12:07:32 says it was not run (no node_modules). Reading the diff, the old selectors are kept and no colour is added, so I expect both audits to pass. The fix is to run them, not to change code."
+    },
+    {
+      "id": "R2",
+      "rule_id": "USER-2",
+      "severity": "P2",
+      "file": "tests/Aries.Bookings.Web.UiCheck/runner/sign-in-hold.spec.ts",
+      "line": 99,
+      "what": "Dead code after a856137: serveStandIn's sinkOrigin is unused and openSink (:67-94, opened at :117) holds nothing; comments :14-15 and :113 still describe a sink.",
+      "why": "code-quality 'No dead code' (unused parameters) and 'comments say why': here the comments contradict the code. :9 also cites support/app.ts:44 for the context close, which is now :131. a856137 left this for a tester refactor, and none followed."
+    },
+    {
+      "id": "R3",
+      "rule_id": "USER-2",
+      "severity": "P2",
+      "file": "tests/Aries.Bookings.Web.UiCheck/scripts/e2e-probe.test.mjs",
+      "line": 134,
+      "what": "Its two runs (:134, :153) go through e2e.mjs:218-221, which copies a 1-2 test report over artifacts/test-results/e2e.json, the file the ratchet and QA read.",
+      "why": "code-quality: no side effects a name does not announce. This overwrite broke g5 at ee7ee3d, and only gate order keeps it safe now. A check that overwrites another gate's input makes later gate results depend on run order."
+    }
+  ],
+  "notes": [
+    "head_sha is HEAD d5d634fce6e6922a06765d5dab8ec0db7ea8afb7, read from .git/refs/heads/feature/F11. The code I reviewed is at 3d6533a. packet-3.md's header still says HEAD 7f374fd. I have no git, so I could not confirm that 1f04b04, 7f374fd, 3d6533a and d5d634f touch only docs/.",
+    "Point 1 (a856137, red spec changed after red on David's yes): I accept it as a strengthening. Per the commit body, at red 6d97d0f Chromium failed the forwarded request at once, so nothing was held, and red failed only because app.ts had no step limit. At HEAD, expectHeldSignInError (:179-195) asserts every part of F11-2.1's then: fails in 9-12 s, names Admin, the stand-in /sign-in URL, the held path, 'no answer', 8-12 s waited, and neither forbidden message. Gaps: findings/2.json:46 still says the held request goes 'to a sink, as hold() does', which no longer matches the mechanism. gates.log has no red run of the changed spec against the pre-fix app.ts, only the green run at 11:58:40. By reading, it would have stayed 'still-waiting'.",
+    "Point 2 (the web-tester wrote fix 751829b): consistent with layer 'tests'. support/app.ts and scripts/ are the tester's own scope, and no production code changed. The one control on an agent turning its own red green is prompt 19's 'without changing either test file'. I could not diff 6d97d0f against 751829b to confirm it. The harness should put each red commit's test diff against HEAD in the packet.",
+    "Point 3 (kit change with no red test): see R1. The selectors are right for the app: Shell's host carries k-app-shell (shell.ts:34) as a child of app-root, and sign-in and kit-sink put main.s-page under their component host. The signed pages keep their original body selectors. The g4 run at 0bca990 includes ee7ee3d, and its axe, 24 px and first-Tab checks pass (203/203). The _preamble.md:365-370 rewording now matches the F11/4 structure. David's 'Fix now' ruling is in tests/ratchet.rulings.txt:11-12; no signoff.md line was added. That fits, since no signed page's render changes, but the audits are still owed.",
+    "Point 4 (gate g6): I accept the reorder. The ratchet input g5 read at 0bca990 came from the full g4 run. The cause underneath is R3. Note for David: no /feature gate runs scripts/*.test.mjs, so these F11-2.2 tests run only because the orchestrator added them.",
+    "Point 5 (first probe caught a live 10 s stall on both targets with its own thread held): the worker-thread design (probe.mjs:11-14, probe-worker.mjs) is a sound answer. The main thread keeps writing a 'no answer' line every 500 ms through a stall. But this means the host's loopback stall was still live at 751829b, after F11-2.3's three clean runs. F11/2 'fixed' means the tests now name the held layer, not that the host cause is gone. A later g4 can still stall, now with a named error. That evidence is only in the commit body and not in a run folder under docs/trace.",
+    "F11-2.1 tests: runner/sign-in-hold.spec.ts:208 and :215 carry USER-2 titles and fail on assertions without the step limits. The stand-in guard (:197) proves the stand-in itself signs in. support/app.ts:103-134 adds 10 s limits to goto and the picker wait, and heldSignInError (:80-101) logs paths only, never queries. F11-2.2: e2e-probe.test.mjs checks the line format, the two targets, steps of at most 800 ms, a start at the first 200 from /health, an end after the tests, no secret-shaped strings, and the longest-gap lines on a failed run. e2e.mjs stops the probe on every exit path.",
+    "Rules: A11Y-1 and USER-2 keep their success- and failure-path tests from round 2 (my round 2 notes). This round adds two USER-2 failure-path tests. No NotImplementedException in src/. angular.json's 650 kB warning matches David's ruling; the build reports 609.65 kB.",
+    "Lessons: bug2/4 applied (own step limits, named errors, probe.log in the run folder). F11/1, F11/3, F11/4, F4/6 and F3/7 do not apply this round: no change to regions in scope, list waits, screen roots or page headers."
+  ]
+}
diff --git a/docs/trace/F11/verdicts/3-security.json b/docs/trace/F11/verdicts/3-security.json
new file mode 100644
index 0000000..a6059ce
--- /dev/null
+++ b/docs/trace/F11/verdicts/3-security.json
@@ -0,0 +1,34 @@
+{
+  "schema_version": 1,
+  "agent": "security",
+  "node": "F11",
+  "round": 3,
+  "head_sha": "d5d634fce6e6922a06765d5dab8ec0db7ea8afb7",
+  "verdict": "PASS",
+  "rules_checked": [
+    "API2:2023",
+    "API5:2023",
+    "API8:2023"
+  ],
+  "rules_missing": [],
+  "findings": [],
+  "notes": [
+    "API1:2023 Out: no API route, id route or list changed; F11 is Angular and UiCheck only.",
+    "API3:2023 Out: no request or response shape added on the API. The Find-to-Book navigation state carries a resource the API already returned, shown as text only and replaced by the API's own answer; it is used only when its id matches the query id.",
+    "API4:2023 Out: no list, search, upload or assistant call added; the probe makes one loopback GET every 500 ms in a test run only.",
+    "API6:2023 Out: no booking, quota or confirmation code changed. Book.ts keeps its existing idempotency-key write action.",
+    "API7:2023 Out: no route takes a URL from a client. The probe worker's ask targets come only from scripts/e2e.mjs (the run's own /health URL and the probe server's URL).",
+    "API9:2023 Out: no route added. The probe server is a UiCheck-only thread and never part of the app.",
+    "API10:2023 Out and LLM01, LLM02, LLM05, LLM06, LLM07:2025 Out: no assistant adapter, tool or prompt touched. The Assistant opener is F7's.",
+    "API2:2023 In: Sign out (shell.ts) clears the session store and the session cache and goes to /sign-in. auth.interceptor.ts is the only place that sets Authorization, and only on /api/ URLs. The guards on the routes are authGuard and roleGuard('Admin'), and the API is still the real check. Sign-in land() accepts only '/' paths and refuses '//', so there is no open redirect.",
+    "API5:2023 In: the shell's role nav (Admin and Member link sets) and the admin routes with roleGuard are UX only. No API authorisation was changed or weakened. Hiding nav links grants nothing; the API still refuses by role.",
+    "API8:2023 In: no CORS added. The kit CSS change (data-assistant.css) is selectors only, with no url(), @import or expression(). The probe server listens on 127.0.0.1 only (worker server.listen(0, '127.0.0.1')) and answers a fixed 200 'ok' with no request data used.",
+    "Probe logging: probe.mjs writes lines of UTC time, loopback URL, status and elapsed ms only. The worker's error text is a socket or listen error. e2e.mjs console lines carry commands without secrets, loopback URLs and err.message. The signing key, seed password and DB password go only into the child processes' environments. The Docker run passes secrets by name (-e NAME), not value.",
+    "support/app.ts sign-in errors name method, path (url.pathname, no query), page URL, the failure reason and timings. No token, body or header goes into them. The tests that read the stored accessToken use it only in a fetch header and do not log it.",
+    "Stop on every path: the probe thread is stopped in a finally block, and the worker is unref'd and terminated with the process, so the loopback server cannot outlive the run. Hardening only: in the finally block, probe.stop() has no inner try, so if it threw it would skip probeThread.stop() and db.stop(). That leaves the throwaway DB container, which binds 127.0.0.1 and has a random password. Not raised as a finding.",
+    "Web sinks: no innerHTML, outerHTML, bypassSecurityTrust, localStorage use (only in specs), document.cookie, eval or new Function in src/Aries.Bookings.Web/src. No absolute http(s) URL in non-spec src/app code. No secret literal in src/Aries.Bookings.Web. sessionStorage is used only under the one key aries.session. The templates interpolate only with {{ }}.",
+    "Committed trail: docs/trace/F11 and docs/context/20261120* hold no secret, token, JWT-shaped string, long base64 literal, local path, machine name or OS user name. The api logs in the findings/<k>-evidence folders show only 127.0.0.1 ports and a <repo>-relative content root. The error-context files hold only UI labels.",
+    "Pre-existing and out of this diff: e2e.mjs binds the API to 0.0.0.0 inside the Docker case (E2e environment, random secrets). Not part of the round 3 change.",
+    "Packages: no package.json or project reference change in the diff paths I read. The probe uses node built-ins only."
+  ]
+}
diff --git a/docs/trace/bug2/findings/5.json b/docs/trace/bug2/findings/5.json
index 0677ce7..093d0d5 100644
--- a/docs/trace/bug2/findings/5.json
+++ b/docs/trace/bug2/findings/5.json
@@ -6,7 +6,7 @@
   "rules": [
     "USER-2"
   ],
-  "status": "waiting",
+  "status": "fixed",
   "source": "gate",
   "source_ref": "g4 (QA step 2 full suite, HEAD 7e03eb6, gates line 2026-11-20T00:21:52Z), findings/4-evidence.md incl. 'Trace network timings'; raw trace text under artifacts/bug2-evidence/4-raw/2026-11-20T00-18-37-572Z/test-results/*/trace-text/. Round 2 of the finding 4 investigation; it replaces bug2/4's cause (the hook refused k=4, already written).",
   "what_failed": "Expected the full UiCheck run (npm run e2e -- --ignore-snapshots) to pass 185 of 185, as it did at 5adf411 with the same code. It passed 183 and exited 1. Two journeys hit the 30 s test timeout: 'RES-5 · an admin blocks Board Room …' (journeys/admin-block.spec.ts:26, worker 4) and 'RES-2 · saving Pool Car 1 unchanged …' (journeys/admin-resource-save.spec.ts:10, worker 5). They started 11 ms apart at 00:20:51.94 UTC. Both stuck in page.goto('/sign-in') (support/app.ts:37), whose load event never fired. Kestrel answered GET /sign-in in about 12 ms. Then main-3RCZTPOI.js and styles-GU2LGW4T.css took 10 to 20 s, and the font and GET /api/demo-accounts got no answer before the timeout. The reported error is the finally block at support/app.ts:44.",
diff --git a/src/Aries.Bookings.Web/angular.json b/src/Aries.Bookings.Web/angular.json
index e3d3598..5679ca8 100644
--- a/src/Aries.Bookings.Web/angular.json
+++ b/src/Aries.Bookings.Web/angular.json
@@ -36,7 +36,7 @@
               "budgets": [
                 {
                   "type": "initial",
-                  "maximumWarning": "500kB",
+                  "maximumWarning": "650kB",
                   "maximumError": "1MB"
                 },
                 {
diff --git a/src/Aries.Bookings.Web/src/app/app.routes.ts b/src/Aries.Bookings.Web/src/app/app.routes.ts
index 37e48a1..478a05c 100644
--- a/src/Aries.Bookings.Web/src/app/app.routes.ts
+++ b/src/Aries.Bookings.Web/src/app/app.routes.ts
@@ -9,6 +9,7 @@ import { KitSink } from './features/kit-sink/kit-sink/kit-sink';
 import { NotFound } from './features/not-found/not-found/not-found';
 import { AdminResource } from './features/resources/admin-resource/admin-resource';
 import { AdminResources } from './features/resources/admin-resources/admin-resources';
+import { Shell } from './shell/shell';
 import { SignIn } from './features/sign-in/sign-in/sign-in';
 import { AdminUsers } from './features/users/admin-users/admin-users';
 
@@ -18,14 +19,21 @@ import { AdminUsers } from './features/users/admin-users/admin-users';
 export const routes: Routes = [
   { path: '', pathMatch: 'full', redirectTo: 'find' },
   { path: 'sign-in', component: SignIn, title: 'Sign in · Aries bookings' },
-  { path: 'find', component: Find, canActivate: [authGuard], title: 'Find · Aries bookings' },
-  { path: 'book', component: Book, canActivate: [authGuard], title: 'Book · Aries bookings' },
-  { path: 'bookings', component: MyBookings, canActivate: [authGuard], title: 'My bookings · Aries bookings' },
-  { path: 'bookings/:id', component: BookingDetail, canActivate: [authGuard], title: 'Booking · Aries bookings' },
-  { path: 'admin/users', component: AdminUsers, canActivate: [authGuard, roleGuard('Admin')], title: 'Users · Aries bookings' },
-  { path: 'admin/resources', component: AdminResources, canActivate: [authGuard, roleGuard('Admin')], title: 'Resources · Aries bookings' },
-  { path: 'admin/resources/:id', component: AdminResource, canActivate: [authGuard, roleGuard('Admin')], title: 'Resource · Aries bookings' },
-  { path: 'forbidden', component: NotFound, canActivate: [authGuard], data: { forbidden: true }, title: 'No access · Aries bookings' },
   { path: 'kit', component: KitSink, title: 'Kit · Aries bookings' },
-  { path: '**', component: NotFound, title: 'Not found · Aries bookings' },
+  // design-system C7: every other screen draws inside the app-shell, which holds the one main landmark.
+  {
+    path: '',
+    component: Shell,
+    children: [
+      { path: 'find', component: Find, canActivate: [authGuard], title: 'Find · Aries bookings' },
+      { path: 'book', component: Book, canActivate: [authGuard], title: 'Book · Aries bookings' },
+      { path: 'bookings', component: MyBookings, canActivate: [authGuard], title: 'My bookings · Aries bookings' },
+      { path: 'bookings/:id', component: BookingDetail, canActivate: [authGuard], title: 'Booking · Aries bookings' },
+      { path: 'admin/users', component: AdminUsers, canActivate: [authGuard, roleGuard('Admin')], title: 'Users · Aries bookings' },
+      { path: 'admin/resources', component: AdminResources, canActivate: [authGuard, roleGuard('Admin')], title: 'Resources · Aries bookings' },
+      { path: 'admin/resources/:id', component: AdminResource, canActivate: [authGuard, roleGuard('Admin')], title: 'Resource · Aries bookings' },
+      { path: 'forbidden', component: NotFound, canActivate: [authGuard], data: { forbidden: true }, title: 'No access · Aries bookings' },
+      { path: '**', component: NotFound, title: 'Not found · Aries bookings' },
+    ],
+  },
 ];
diff --git a/src/Aries.Bookings.Web/src/app/app.spec.ts b/src/Aries.Bookings.Web/src/app/app.spec.ts
index ffb5a27..4496900 100644
--- a/src/Aries.Bookings.Web/src/app/app.spec.ts
+++ b/src/Aries.Bookings.Web/src/app/app.spec.ts
@@ -1,5 +1,17 @@
+import { provideHttpClientTesting } from '@angular/common/http/testing';
 import { TestBed } from '@angular/core/testing';
+import { By } from '@angular/platform-browser';
+import { Router } from '@angular/router';
 import { App } from './app';
+import { appConfig } from './app.config';
+import { Session, SessionStore } from './core/auth/session.store';
+import { Shell } from './shell/shell';
+
+// seed.json's demo member; the browser clock is pinned to TestClock.Now (2026-11-24T09:00:00Z), inside the session.
+const sam: Session = {
+  accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z',
+  user: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
+};
 
 describe('App', () => {
   it('creates the shell with its router outlet', async () => {
@@ -7,4 +19,58 @@ describe('App', () => {
     const fixture = TestBed.createComponent(App);
     expect(fixture.nativeElement.querySelector('router-outlet')).not.toBeNull();
   });
+
+  // design-system C7, web-architecture C3 and C5 (F11): the app draws the app-shell around a signed-in route, with the
+  // routed screen inside the shell's main, and no shell once there is no session.
+  describe('where the app-shell sits', () => {
+    beforeEach(() => {
+      vi.useFakeTimers({ toFake: ['Date'] });
+      vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
+      sessionStorage.clear();
+      TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
+    });
+
+    afterEach(() => {
+      vi.useRealTimers();
+      sessionStorage.clear();
+    });
+
+    async function at(url: string) {
+      const fixture = TestBed.createComponent(App);
+      await TestBed.inject(Router).navigateByUrl(url);
+      fixture.detectChanges();
+      await fixture.whenStable();
+      fixture.detectChanges();
+      return fixture;
+    }
+
+    it('USER-2 · a signed-in member on /find gets the app-shell, with the Find screen inside the shell’s main', async () => {
+      TestBed.inject(SessionStore).set(sam);
+
+      const fixture = await at('/find');
+
+      const shell = fixture.debugElement.query(By.directive(Shell));
+      expect(shell, 'the app-shell').not.toBeNull();
+      const main = (shell?.nativeElement as HTMLElement | undefined)?.querySelector('main');
+      expect(main, 'the shell’s main').toBeTruthy();
+      expect(main?.querySelector('[data-region="page-header"]'), 'the Find screen’s page-header inside it').not.toBeNull();
+    });
+
+    // Review round 1, R2: after the session ends the app goes to a different guarded URL, as a person does (F4-6.4:
+    // Sign out, then /bookings), so the default router runs authGuard; no same-URL reload is needed for this.
+    it('USER-2 · when the session ends the app stops drawing the app-shell: /find, then /bookings lands on /sign-in with none', async () => {
+      TestBed.inject(SessionStore).set(sam);
+      const fixture = await at('/find');
+      expect(fixture.debugElement.query(By.directive(Shell)), 'the app-shell while signed in').not.toBeNull();
+
+      TestBed.inject(SessionStore).clear();
+      await TestBed.inject(Router).navigateByUrl('/bookings');
+      fixture.detectChanges();
+      await fixture.whenStable();
+      fixture.detectChanges();
+
+      expect(TestBed.inject(Router).url).toBe('/sign-in?returnUrl=%2Fbookings');
+      expect(fixture.debugElement.query(By.directive(Shell)), 'the app-shell after the session ended').toBeNull();
+    });
+  });
 });
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/book/book.html b/src/Aries.Bookings.Web/src/app/features/bookings/book/book.html
index 15cd00a..143fa8a 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/book/book.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/book/book.html
@@ -21,235 +21,233 @@
   }
 </ng-template>
 
-<main class="s-page" id="main-book">
-  <div class="s-stack-loose">
-    <div class="s-stack" data-region="page-header" data-req="">
-      <header class="k-page-header" data-comp="page-header · layout · default">
-        <a class="k-link k-page-header__back" routerLink="/find"><span class="k-icon" data-icon="arrow-left" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7" /><path d="M19 12H5" /></svg></span>Back to results</a>
-        <div class="k-page-header__row">
-          <div class="k-page-header__heading">
-            <h1 class="k-page-header__title">{{ resource()?.name ?? 'Book' }}</h1>
-            @if (resource(); as current) {
-              @if (current.seats !== null && peopleCount() !== null) {
-                <span class="k-page-header__fit"><span>{{ peopleCount() }}</span><span class="k-page-header__seats">/ {{ current.seats }}</span><span class="k-page-header__unit">people / seats</span></span>
-              }
+<div class="s-stack-loose">
+  <div class="s-stack" data-region="page-header" data-req="">
+    <header class="k-page-header" data-comp="page-header · layout · default">
+      <a class="k-link k-page-header__back" routerLink="/find"><span class="k-icon" data-icon="arrow-left" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7" /><path d="M19 12H5" /></svg></span>Back to results</a>
+      <div class="k-page-header__row">
+        <div class="k-page-header__heading">
+          <h1 class="k-page-header__title">{{ resource()?.name ?? 'Book' }}</h1>
+          @if (resource(); as current) {
+            @if (current.seats !== null && peopleCount() !== null) {
+              <span class="k-page-header__fit"><span>{{ peopleCount() }}</span><span class="k-page-header__seats">/ {{ current.seats }}</span><span class="k-page-header__unit">people / seats</span></span>
             }
-          </div>
+          }
         </div>
-        <p class="k-page-header__meta k-num">
-          @if (resource(); as current) {
-            {{ current.type }} · {{ current.location }}{{ current.description ? ' · ' + current.description : '' }} · Times are UK time.
-          } @else {
-            Times are UK time.
+      </div>
+      <p class="k-page-header__meta k-num">
+        @if (resource(); as current) {
+          {{ current.type }} · {{ current.location }}{{ current.description ? ' · ' + current.description : '' }} · Times are UK time.
+        } @else {
+          Times are UK time.
+        }
+      </p>
+    </header>
+  </div>
+
+  @if (showSummary() && summary().length > 0) {
+    <div class="s-stack" data-region="error-summary" data-req="BOOK-3 API-2">
+      <div #summaryBox class="k-error-summary" role="alert" tabindex="-1" aria-labelledby="bk-summary-title"
+        [attr.data-comp]="summary().length > 1 ? 'error-summary · pattern · many' : 'error-summary · pattern · one'">
+        <h4 class="k-error-summary__title" id="bk-summary-title">
+          <ng-container *ngTemplateOutlet="alertIcon" />
+          <span><span class="k-num">{{ summary().length }}</span> {{ summary().length === 1 ? 'field' : 'fields' }} to fix</span>
+        </h4>
+        <ul class="k-error-summary__list">
+          @for (line of summary(); track $index) {
+            <li><a class="k-link" [href]="'#bk-' + line.field" (click)="goTo($event, 'bk-' + line.field)">{{ line.message }}</a></li>
           }
-        </p>
-      </header>
+        </ul>
+      </div>
     </div>
+  }
 
-    @if (showSummary() && summary().length > 0) {
-      <div class="s-stack" data-region="error-summary" data-req="BOOK-3 API-2">
-        <div #summaryBox class="k-error-summary" role="alert" tabindex="-1" aria-labelledby="bk-summary-title"
-          [attr.data-comp]="summary().length > 1 ? 'error-summary · pattern · many' : 'error-summary · pattern · one'">
-          <h4 class="k-error-summary__title" id="bk-summary-title">
-            <ng-container *ngTemplateOutlet="alertIcon" />
-            <span><span class="k-num">{{ summary().length }}</span> {{ summary().length === 1 ? 'field' : 'fields' }} to fix</span>
-          </h4>
-          <ul class="k-error-summary__list">
-            @for (line of summary(); track $index) {
-              <li><a class="k-link" [href]="'#bk-' + line.field" (click)="goTo($event, 'bk-' + line.field)">{{ line.message }}</a></li>
-            }
-          </ul>
+  <section data-region="booking-form" data-req="BOOK-2 BOOK-3 CON-1 CON-2 CON-3 CON-4 CON-5 UX-1 UX-2" aria-label="Request"
+    [attr.aria-busy]="isLoading() ? 'true' : null">
+    @if (loadProblem(); as failed) {
+      <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+        <ng-container *ngTemplateOutlet="alertIcon" />
+        <div class="k-inline-alert__body">
+          @if (failed.status === 404) {
+            <p class="k-inline-alert__title">Not found</p>
+          } @else {
+            <p class="k-inline-alert__title">The resource didn’t load.</p>
+            <p class="k-inline-alert__text">The server didn’t answer. Load it again; if it fails again, quote the trace ID.</p>
+          }
+          @if (failed.traceId) {
+            <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
+          }
         </div>
+        @if (failed.status !== 404) {
+          <button type="button" class="k-button k-inline-alert__action" (click)="reload()">Load the resource again</button>
+        }
       </div>
-    }
-
-    <section data-region="booking-form" data-req="BOOK-2 BOOK-3 CON-1 CON-2 CON-3 CON-4 CON-5 UX-1 UX-2" aria-label="Request"
-      [attr.aria-busy]="isLoading() ? 'true' : null">
-      @if (loadProblem(); as failed) {
+    } @else if (isLoading()) {
+      <div class="k-skeleton" data-comp="skeleton · primitive · default">
+        <span class="k-skeleton__label">Loading the resource</span>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+      </div>
+    } @else if (resource(); as current) {
+      @if (banner(); as failed) {
         <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
           <ng-container *ngTemplateOutlet="alertIcon" />
           <div class="k-inline-alert__body">
-            @if (failed.status === 404) {
-              <p class="k-inline-alert__title">Not found</p>
-            } @else {
-              <p class="k-inline-alert__title">The resource didn’t load.</p>
-              <p class="k-inline-alert__text">The server didn’t answer. Load it again; if it fails again, quote the trace ID.</p>
+            <p class="k-inline-alert__title">{{ failed.title }}</p>
+            @if (failed.detail) {
+              <p class="k-inline-alert__text">{{ failed.detail }}</p>
             }
             @if (failed.traceId) {
               <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
             }
           </div>
-          @if (failed.status !== 404) {
-            <button type="button" class="k-button k-inline-alert__action" (click)="reload()">Load the resource again</button>
-          }
         </div>
-      } @else if (isLoading()) {
-        <div class="k-skeleton" data-comp="skeleton · primitive · default">
-          <span class="k-skeleton__label">Loading the resource</span>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-        </div>
-      } @else if (resource(); as current) {
-        @if (banner(); as failed) {
-          <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-            <ng-container *ngTemplateOutlet="alertIcon" />
-            <div class="k-inline-alert__body">
-              <p class="k-inline-alert__title">{{ failed.title }}</p>
-              @if (failed.detail) {
-                <p class="k-inline-alert__text">{{ failed.detail }}</p>
-              }
-              @if (failed.traceId) {
-                <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
-              }
-            </div>
+      }
+      <form class="s-stack" id="bk-form" novalidate (submit)="submit($event)">
+        <div class="s-columns-3">
+          <div class="k-field" [attr.data-comp]="dateError() ? 'field · pattern · invalid' : 'field · pattern · default'">
+            <label class="k-field__label" for="bk-date">Date</label>
+            <ab-date-field inputId="bk-date" name="date" [value]="date.value()" [today]="today" [invalid]="dateError() !== null"
+              [describedBy]="dateError() ? 'bk-date-hint bk-date-error' : 'bk-date-hint'" data-comp="date-field · primitive · default"
+              (valueChange)="date.accept($event)" (errorChange)="date.fail($event)" />
+            <p class="k-field__hint" id="bk-date-hint">dd/mm/yyyy</p>
+            @if (dateError(); as words) {
+              <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-date-error', words: words }" />
+            }
           </div>
-        }
-        <form class="s-stack" id="bk-form" novalidate (submit)="submit($event)">
-          <div class="s-columns-3">
-            <div class="k-field" [attr.data-comp]="dateError() ? 'field · pattern · invalid' : 'field · pattern · default'">
-              <label class="k-field__label" for="bk-date">Date</label>
-              <ab-date-field inputId="bk-date" name="date" [value]="date.value()" [today]="today" [invalid]="dateError() !== null"
-                [describedBy]="dateError() ? 'bk-date-hint bk-date-error' : 'bk-date-hint'" data-comp="date-field · primitive · default"
-                (valueChange)="date.accept($event)" (errorChange)="date.fail($event)" />
-              <p class="k-field__hint" id="bk-date-hint">dd/mm/yyyy</p>
-              @if (dateError(); as words) {
-                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-date-error', words: words }" />
-              }
-            </div>
-            <div class="k-field" [attr.data-comp]="startError() ? 'field · pattern · invalid' : 'field · pattern · default'">
-              <label class="k-field__label" for="bk-start">Start</label>
-              <ab-time-field inputId="bk-start" name="start" [value]="startAt.value()" [invalid]="startError() !== null"
-                [describedBy]="startError() ? 'bk-start-error' : null" data-comp="time-field · primitive · default"
-                (valueChange)="startAt.accept($event)" (errorChange)="startAt.fail($event)" />
-              @if (startError(); as words) {
-                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-start-error', words: words }" />
-              }
-            </div>
-            <div class="k-field" [attr.data-comp]="endError() ? 'field · pattern · invalid' : 'field · pattern · default'">
-              <label class="k-field__label" for="bk-end">End</label>
-              <ab-time-field inputId="bk-end" name="end" [value]="endAt.value()" [invalid]="endError() !== null"
-                [describedBy]="endError() ? 'bk-end-error' : null" data-comp="time-field · primitive · default"
-                (valueChange)="endAt.accept($event)" (errorChange)="endAt.fail($event)" />
-              @if (endError(); as words) {
-                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-end-error', words: words }" />
-              }
-            </div>
+          <div class="k-field" [attr.data-comp]="startError() ? 'field · pattern · invalid' : 'field · pattern · default'">
+            <label class="k-field__label" for="bk-start">Start</label>
+            <ab-time-field inputId="bk-start" name="start" [value]="startAt.value()" [invalid]="startError() !== null"
+              [describedBy]="startError() ? 'bk-start-error' : null" data-comp="time-field · primitive · default"
+              (valueChange)="startAt.accept($event)" (errorChange)="startAt.fail($event)" />
+            @if (startError(); as words) {
+              <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-start-error', words: words }" />
+            }
           </div>
-          <div class="s-columns">
-            <div class="k-field" [attr.data-comp]="peopleWords() ? 'field · pattern · invalid' : 'field · pattern · default'">
-              <label class="k-field__label" for="bk-people">People</label>
-              <input class="k-number-field" id="bk-people" name="attendees" type="number" inputmode="numeric" min="1" step="1"
-                [value]="people()" [attr.aria-invalid]="peopleWords() ? 'true' : null"
-                [attr.aria-describedby]="peopleWords() ? 'bk-people-error' : null"
-                [attr.data-comp]="peopleWords() ? 'number-field · primitive · invalid' : 'number-field · primitive · default'"
-                (input)="typePeople($event)">
-              @if (peopleWords(); as words) {
-                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-people-error', words: words }" />
-              }
-            </div>
-            <div class="k-field" [attr.data-comp]="titleError() ? 'field · pattern · invalid' : 'field · pattern · default'">
-              <label class="k-field__label" for="bk-title">Title</label>
-              <input class="k-text-field" id="bk-title" name="title" type="text" autocomplete="off" [value]="title()"
-                [attr.aria-invalid]="titleError() ? 'true' : null" [attr.aria-describedby]="titleError() ? 'bk-title-error' : null"
-                [attr.data-comp]="titleError() ? 'text-field · primitive · invalid' : 'text-field · primitive · default'"
-                (input)="typeTitle($event)">
-              @if (titleError(); as words) {
-                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-title-error', words: words }" />
-              }
-            </div>
+          <div class="k-field" [attr.data-comp]="endError() ? 'field · pattern · invalid' : 'field · pattern · default'">
+            <label class="k-field__label" for="bk-end">End</label>
+            <ab-time-field inputId="bk-end" name="end" [value]="endAt.value()" [invalid]="endError() !== null"
+              [describedBy]="endError() ? 'bk-end-error' : null" data-comp="time-field · primitive · default"
+              (valueChange)="endAt.accept($event)" (errorChange)="endAt.fail($event)" />
+            @if (endError(); as words) {
+              <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-end-error', words: words }" />
+            }
           </div>
-          <div class="s-cluster">
-            <button type="submit" class="k-button k-button--primary" [disabled]="isWriting() || booked() !== null"
-              [attr.aria-busy]="isBooking() ? 'true' : null"
-              [attr.data-comp]="isBooking() ? 'button · primitive · busy' : isWriting() || booked() !== null ? 'button · primitive · disabled' : 'button · primitive · default'">
-              @if (isBooking()) {
-                <ng-container *ngTemplateOutlet="spinnerIcon" />Booking…
-              } @else {
-                Book {{ current.name }}
-              }
-            </button>
+        </div>
+        <div class="s-columns">
+          <div class="k-field" [attr.data-comp]="peopleWords() ? 'field · pattern · invalid' : 'field · pattern · default'">
+            <label class="k-field__label" for="bk-people">People</label>
+            <input class="k-number-field" id="bk-people" name="attendees" type="number" inputmode="numeric" min="1" step="1"
+              [value]="people()" [attr.aria-invalid]="peopleWords() ? 'true' : null"
+              [attr.aria-describedby]="peopleWords() ? 'bk-people-error' : null"
+              [attr.data-comp]="peopleWords() ? 'number-field · primitive · invalid' : 'number-field · primitive · default'"
+              (input)="typePeople($event)">
+            @if (peopleWords(); as words) {
+              <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-people-error', words: words }" />
+            }
           </div>
-        </form>
-      }
-    </section>
-
-    @if (refusedRules(); as refused) {
-      <div class="s-stack" data-region="violation-list" data-req="BOOK-3 API-2 CON-4">
-        <section class="k-violation-list" aria-labelledby="bk-viol-title"
-          [attr.data-comp]="refused.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
-          <h2 class="k-violation-list__title" id="bk-viol-title"><span class="k-num">{{ refused.violations.length }}</span> {{ refused.violations.length === 1 ? 'rule stops' : 'rules stop' }} this booking</h2>
-          <ul class="k-violation-list__list">
-            @for (violation of refused.violations; track $index) {
-              <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
+          <div class="k-field" [attr.data-comp]="titleError() ? 'field · pattern · invalid' : 'field · pattern · default'">
+            <label class="k-field__label" for="bk-title">Title</label>
+            <input class="k-text-field" id="bk-title" name="title" type="text" autocomplete="off" [value]="title()"
+              [attr.aria-invalid]="titleError() ? 'true' : null" [attr.aria-describedby]="titleError() ? 'bk-title-error' : null"
+              [attr.data-comp]="titleError() ? 'text-field · primitive · invalid' : 'text-field · primitive · default'"
+              (input)="typeTitle($event)">
+            @if (titleError(); as words) {
+              <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-title-error', words: words }" />
             }
-          </ul>
-        </section>
-        @if (refused.alternatives.length > 0) {
-          <section class="k-clash-panel" aria-labelledby="bk-viol-alt-title">
-            <div class="k-clash-panel__head"><h2 class="k-clash-panel__title" id="bk-viol-alt-title">Free instead</h2></div>
-            <table class="k-clash-panel__table">
-              <thead>
-                <tr><th scope="col">Room</th><th scope="col">Time</th><th scope="col">People / seats</th><th scope="col">Status</th><th scope="col"><span class="k-clash-panel__hidden">Action</span></th></tr>
-              </thead>
-              <tbody class="k-clash-panel__alternatives">
-                <ng-container *ngTemplateOutlet="alternativesRows; context: { $implicit: refused }" />
-              </tbody>
-            </table>
-          </section>
-        }
-      </div>
+          </div>
+        </div>
+        <div class="s-cluster">
+          <button type="submit" class="k-button k-button--primary" [disabled]="isWriting() || booked() !== null"
+            [attr.aria-busy]="isBooking() ? 'true' : null"
+            [attr.data-comp]="isBooking() ? 'button · primitive · busy' : isWriting() || booked() !== null ? 'button · primitive · disabled' : 'button · primitive · default'">
+            @if (isBooking()) {
+              <ng-container *ngTemplateOutlet="spinnerIcon" />Booking…
+            } @else {
+              Book {{ current.name }}
+            }
+          </button>
+        </div>
+      </form>
     }
+  </section>
 
-    @if (clash(); as taken) {
-      <div class="s-stack" data-region="clash-panel" data-req="BOOK-1 BOOK-9">
-        <section class="k-clash-panel" data-comp="clash-panel · pattern · default" role="alert" aria-labelledby="bk-clash-title">
-          <div class="k-clash-panel__head">
-            <h2 class="k-clash-panel__title" id="bk-clash-title"><ng-container *ngTemplateOutlet="crossIcon" />{{ taken.title }}</h2>
-            <span class="k-clash-panel__rule">{{ taken.ruleId }}</span>
-          </div>
-          @if (taken.detail) {
-            <p class="k-clash-panel__detail k-num">{{ taken.detail }}</p>
+  @if (refusedRules(); as refused) {
+    <div class="s-stack" data-region="violation-list" data-req="BOOK-3 API-2 CON-4">
+      <section class="k-violation-list" aria-labelledby="bk-viol-title"
+        [attr.data-comp]="refused.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
+        <h2 class="k-violation-list__title" id="bk-viol-title"><span class="k-num">{{ refused.violations.length }}</span> {{ refused.violations.length === 1 ? 'rule stops' : 'rules stop' }} this booking</h2>
+        <ul class="k-violation-list__list">
+          @for (violation of refused.violations; track $index) {
+            <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
           }
+        </ul>
+      </section>
+      @if (refused.alternatives.length > 0) {
+        <section class="k-clash-panel" aria-labelledby="bk-viol-alt-title">
+          <div class="k-clash-panel__head"><h2 class="k-clash-panel__title" id="bk-viol-alt-title">Free instead</h2></div>
           <table class="k-clash-panel__table">
-            <caption class="k-clash-panel__caption k-num">{{ clashDay(taken) }} · what you asked for, then what is free</caption>
             <thead>
-              <tr>
-                <th scope="col">Room</th>
-                <th scope="col">Time</th>
-                <th scope="col">People / seats</th>
-                <th scope="col">Status</th>
-                <th scope="col"><span class="k-clash-panel__hidden">Action</span></th>
-              </tr>
+              <tr><th scope="col">Room</th><th scope="col">Time</th><th scope="col">People / seats</th><th scope="col">Status</th><th scope="col"><span class="k-clash-panel__hidden">Action</span></th></tr>
             </thead>
-            <tbody>
-              <tr class="k-clash-panel__group"><th scope="rowgroup" colspan="5">Asked for</th></tr>
-              <tr class="k-clash-panel__clash">
-                <th scope="row" class="k-clash-panel__name">{{ resource()?.name }}</th>
-                <td class="k-clash-panel__time k-num">{{ clashTime(taken) }}</td>
-                <td class="k-clash-panel__fit-cell"><span class="k-clash-panel__boxes" aria-hidden="true">@for (box of personBoxes(resource()?.seats ?? null); track box) {<span class="k-clash-panel__person"></span>}@for (box of seatBoxes(resource()?.seats ?? null); track box) {<span class="k-clash-panel__seat"></span>}</span><span class="k-clash-panel__fit k-num"><span class="k-clash-panel__people">{{ peopleCount() }}</span><span class="k-clash-panel__of">/ {{ resource()?.seats }}</span></span></td>
-                <td><span class="k-clash-panel__status"><ng-container *ngTemplateOutlet="crossIcon" />Booked</span></td>
-                <td></td>
-              </tr>
+            <tbody class="k-clash-panel__alternatives">
+              <ng-container *ngTemplateOutlet="alternativesRows; context: { $implicit: refused }" />
             </tbody>
-            @if (taken.alternatives.length > 0) {
-              <tbody class="k-clash-panel__alternatives">
-                <ng-container *ngTemplateOutlet="alternativesRows; context: { $implicit: taken }" />
-              </tbody>
-            }
           </table>
-          <p class="k-clash-panel__legend">People / seats: your {{ peopleCount() }} against each room’s seats. One box per seat; a filled box is one of your people, an empty box an empty seat.</p>
         </section>
-      </div>
-    }
+      }
+    </div>
+  }
 
-    @if (booked(); as made) {
-      <div class="s-stack" data-region="success" data-req="UX-2 CON-9">
-        <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
-          <ng-container *ngTemplateOutlet="doneIcon" /><p class="k-success-banner__text"><strong class="k-success-banner__word">Booked</strong> {{ made.resource.name }}, <span class="k-num">{{ formatWeekdayDate(made.start) }}, {{ formatTime(made.start) }}–{{ formatTime(made.end) }}</span>@if (made.attendees !== null && made.resource.seats !== null) {, <span class="k-success-banner__fit k-num"><span class="k-success-banner__people">{{ made.attendees }}</span><span class="k-success-banner__of">/ {{ made.resource.seats }}</span></span> people / seats}.</p>
-          <a class="k-link k-success-banner__link" [routerLink]="['/bookings', made.id]">Open booking</a>
+  @if (clash(); as taken) {
+    <div class="s-stack" data-region="clash-panel" data-req="BOOK-1 BOOK-9">
+      <section class="k-clash-panel" data-comp="clash-panel · pattern · default" role="alert" aria-labelledby="bk-clash-title">
+        <div class="k-clash-panel__head">
+          <h2 class="k-clash-panel__title" id="bk-clash-title"><ng-container *ngTemplateOutlet="crossIcon" />{{ taken.title }}</h2>
+          <span class="k-clash-panel__rule">{{ taken.ruleId }}</span>
         </div>
-        <ab-booking-card [booking]="made" [href]="'/bookings/' + made.id" (opened)="open($event)" />
+        @if (taken.detail) {
+          <p class="k-clash-panel__detail k-num">{{ taken.detail }}</p>
+        }
+        <table class="k-clash-panel__table">
+          <caption class="k-clash-panel__caption k-num">{{ clashDay(taken) }} · what you asked for, then what is free</caption>
+          <thead>
+            <tr>
+              <th scope="col">Room</th>
+              <th scope="col">Time</th>
+              <th scope="col">People / seats</th>
+              <th scope="col">Status</th>
+              <th scope="col"><span class="k-clash-panel__hidden">Action</span></th>
+            </tr>
+          </thead>
+          <tbody>
+            <tr class="k-clash-panel__group"><th scope="rowgroup" colspan="5">Asked for</th></tr>
+            <tr class="k-clash-panel__clash">
+              <th scope="row" class="k-clash-panel__name">{{ resource()?.name }}</th>
+              <td class="k-clash-panel__time k-num">{{ clashTime(taken) }}</td>
+              <td class="k-clash-panel__fit-cell"><span class="k-clash-panel__boxes" aria-hidden="true">@for (box of personBoxes(resource()?.seats ?? null); track box) {<span class="k-clash-panel__person"></span>}@for (box of seatBoxes(resource()?.seats ?? null); track box) {<span class="k-clash-panel__seat"></span>}</span><span class="k-clash-panel__fit k-num"><span class="k-clash-panel__people">{{ peopleCount() }}</span><span class="k-clash-panel__of">/ {{ resource()?.seats }}</span></span></td>
+              <td><span class="k-clash-panel__status"><ng-container *ngTemplateOutlet="crossIcon" />Booked</span></td>
+              <td></td>
+            </tr>
+          </tbody>
+          @if (taken.alternatives.length > 0) {
+            <tbody class="k-clash-panel__alternatives">
+              <ng-container *ngTemplateOutlet="alternativesRows; context: { $implicit: taken }" />
+            </tbody>
+          }
+        </table>
+        <p class="k-clash-panel__legend">People / seats: your {{ peopleCount() }} against each room’s seats. One box per seat; a filled box is one of your people, an empty box an empty seat.</p>
+      </section>
+    </div>
+  }
+
+  @if (booked(); as made) {
+    <div class="s-stack" data-region="success" data-req="UX-2 CON-9">
+      <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
+        <ng-container *ngTemplateOutlet="doneIcon" /><p class="k-success-banner__text"><strong class="k-success-banner__word">Booked</strong> {{ made.resource.name }}, <span class="k-num">{{ formatWeekdayDate(made.start) }}, {{ formatTime(made.start) }}–{{ formatTime(made.end) }}</span>@if (made.attendees !== null && made.resource.seats !== null) {, <span class="k-success-banner__fit k-num"><span class="k-success-banner__people">{{ made.attendees }}</span><span class="k-success-banner__of">/ {{ made.resource.seats }}</span></span> people / seats}.</p>
+        <a class="k-link k-success-banner__link" [routerLink]="['/bookings', made.id]">Open booking</a>
       </div>
-    }
-  </div>
-</main>
+      <ab-booking-card [booking]="made" [href]="'/bookings/' + made.id" (opened)="open($event)" />
+    </div>
+  }
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts b/src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts
index 667cd71..a11f345 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts
@@ -1,7 +1,8 @@
 import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
 import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
 import { ComponentFixture, TestBed } from '@angular/core/testing';
-import { provideRouter } from '@angular/router';
+import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
+import { RouterTestingHarness } from '@angular/router/testing';
 import { fields400, newBooking, page, resources } from '../../../../testing/f4-bookings';
 import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
 import { asAnEnUsBrowserInNewYork, instant, screenOf, words } from '../../../../testing/screen-harness';
@@ -413,3 +414,95 @@ describe('Book', () => {
     expect(words(s.host())).toContain('RES-2');
   });
 });
+
+// Finding F11/1 (F11-1.2): Book is opened from Find's result link, which also hands over that result's Resource as
+// router navigation state, `{ resource: Resource }` (Router extras state, read through the router or Location, not the
+// global window.history). While GET /api/resources/<id> is held, a state resource whose id is the resourceId query
+// parameter names the page header (the signed book · loading page draws Thames, 6 / 8, Room · London office · L4);
+// any other state, or none, keeps 'Book'. The one GET is still sent and its answer is what the header shows after.
+describe('Book · opened from Find with navigation state', () => {
+  asAnEnUsBrowserInNewYork();
+
+  const url = `/book?resourceId=${thames.id}&start=2026-11-24T15:00:00.000Z&end=2026-11-24T16:00:00.000Z&attendees=6`;
+
+  let backend: HttpTestingController;
+  let s: ReturnType<typeof screenOf<unknown>>;
+
+  /** Navigates to `url` as Find's link does, with `state` as the navigation's state (none when undefined). */
+  async function openWithState(state?: Record<string, unknown>) {
+    TestBed.configureTestingModule({
+      providers: [
+        provideRouter([{ path: 'book', component: Book }, { path: '**', children: [] }], withComponentInputBinding()),
+        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
+        provideHttpClientTesting(),
+      ],
+    });
+    backend = TestBed.inject(HttpTestingController);
+    const harness = await RouterTestingHarness.create();
+    s = screenOf(harness.fixture);
+    await TestBed.inject(Router).navigateByUrl(url, state === undefined ? {} : { state });
+    await s.settle();
+  }
+
+  const header = () => s.mustFind(s.region('page-header'), 'the page-header region');
+  const heading = () => words(header().querySelector('h1'));
+  /** The fit's parts as read aloud, one space apart ("6", "/ 8", "people / seats"); '' when there is no fit. */
+  const fit = () => [...(header().querySelector('.k-page-header__fit')?.children ?? [])].map((part) => words(part)).join(' ');
+  const meta = () => words(header().querySelector('.k-page-header__meta'));
+  const formBusy = () => s.mustFind(s.region('booking-form'), 'the booking-form region').getAttribute('aria-busy');
+  const thamesReads = () => backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${thames.id}`);
+
+  /** Exactly one GET /api/resources/<thames id> was sent; it is answered with the API's Thames. */
+  async function answerTheOneRead() {
+    const reads = thamesReads();
+    expect(reads.length, `GET /api/resources/${thames.id} requests before the answer`).toBe(1);
+    reads[0].flush(thames);
+    for (const list of backend.match((r) => r.method === 'GET' && r.url === '/api/resources')) list.flush(page([resources.boardRoom, thames, kew]));
+    await s.settle();
+    expect(thamesReads().length, `GET /api/resources/${thames.id} requests after the answer`).toBe(0);
+  }
+
+  /** After the answer the header is the API's Thames: its name, 6 of its 8 seats and its type · location meta. */
+  function expectTheApisThames() {
+    expect(heading()).toBe('Thames');
+    expect(fit()).toBe('6 / 8 people / seats');
+    expect(meta().startsWith('Room · London office · L4')).toBe(true);
+    expect(meta().endsWith('Times are UK time.')).toBe(true);
+    expect(formBusy(), 'the booking form has loaded').toBeNull();
+  }
+
+  it('A11Y-1 · Finding F11/1 · opened with Find’s Thames as navigation state, the header reads Thames, 6 / 8 people / seats, Room · London office · L4 while its one GET is held', async () => {
+    await openWithState({ resource: thames });
+
+    expect(heading(), 'the h1 before the answer').toBe('Thames');
+    expect(fit(), 'the fit before the answer').toBe('6 / 8 people / seats');
+    expect(meta().startsWith('Room · London office · L4'), `the meta before the answer: "${meta()}"`).toBe(true);
+    expect(formBusy(), 'the booking form still loading').toBe('true');
+
+    await answerTheOneRead();
+    expectTheApisThames();
+  });
+
+  it('A11Y-1 · Finding F11/1 · opened with Kew’s resource as navigation state for Thames’s id, the header reads Book until the one GET answers Thames', async () => {
+    await openWithState({ resource: kew });
+
+    expect(heading(), 'the h1 before the answer').toBe('Book');
+    expect(words(header())).not.toContain('Kew');
+    expect(meta(), 'the meta before the answer').toBe('Times are UK time.');
+    expect(formBusy(), 'the booking form still loading').toBe('true');
+
+    await answerTheOneRead();
+    expectTheApisThames();
+  });
+
+  it('A11Y-1 · Finding F11/1 · opened with no navigation state, the header reads Book until the one GET answers Thames', async () => {
+    await openWithState();
+
+    expect(heading(), 'the h1 before the answer').toBe('Book');
+    expect(meta(), 'the meta before the answer').toBe('Times are UK time.');
+    expect(formBusy(), 'the booking form still loading').toBe('true');
+
+    await answerTheOneRead();
+    expectTheApisThames();
+  });
+});
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts b/src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts
index 6dd111c..6baa586 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts
@@ -37,6 +37,8 @@ export class Book {
   private readonly summaryEl = viewChild<ElementRef<HTMLElement>>('summaryBox');
   private readonly actions = new Map<string, WriteAction<Booking>>();
   private loadNumber = 0;
+  /** Find's result for the slot, handed over as navigation state: names the header while the one read is held. */
+  private seed: unknown = this.router.currentNavigation()?.extras.state?.['resource'];
 
   /** Query parameter: the resource to book. */
   readonly resourceId = input('');
@@ -274,6 +276,7 @@ export class Book {
 
   private load(id: string): void {
     const thisLoad = ++this.loadNumber;
+    this.seedHeader(id);
     this.isLoading.set(true);
     this.loadProblem.set(null);
     this.resources.get(id).subscribe({
@@ -290,6 +293,13 @@ export class Book {
     });
   }
 
+  /** Shows Find's resource for this id until the API's own answer replaces it; any other state is ignored. */
+  private seedHeader(id: string): void {
+    const seed = this.seed as Resource | undefined;
+    this.seed = undefined;
+    if (seed && typeof seed === 'object' && seed.id === id) this.resource.set(seed);
+  }
+
   private focusSummary(): void {
     afterNextRender(() => this.summaryEl()?.nativeElement.focus(), { injector: this.injector });
   }
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html
index 8d14908..d653a23 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html
@@ -20,333 +20,331 @@
   <p class="k-field__error" [id]="id"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
 </ng-template>
 
-<main class="s-page" id="main-booking">
-  <div class="s-stack-loose">
-    <div class="s-stack" data-region="page-header" data-req="">
-      <header class="k-page-header" data-comp="page-header · layout · default">
-        <a class="k-link k-page-header__back" [routerLink]="isAdmin() ? '/admin/bookings' : '/bookings'"><span class="k-icon" data-icon="arrow-left" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7" /><path d="M19 12H5" /></svg></span>{{ isAdmin() ? 'Back to all bookings' : 'Back to my bookings' }}</a>
-        <div class="k-page-header__row">
-          <div class="k-page-header__heading">
-            <h1 class="k-page-header__title">{{ booking()?.resource?.name ?? 'Booking' }}</h1>
-            @if (booking(); as current) {
-              @if (current.attendees !== null && current.resource.seats !== null) {
-                <span class="k-page-header__fit"><span>{{ current.attendees }}</span><span class="k-page-header__seats">/ {{ current.resource.seats }}</span><span class="k-page-header__unit">people / seats</span></span>
-              }
+<div class="s-stack-loose">
+  <div class="s-stack" data-region="page-header" data-req="">
+    <header class="k-page-header" data-comp="page-header · layout · default">
+      <a class="k-link k-page-header__back" [routerLink]="isAdmin() ? '/admin/bookings' : '/bookings'"><span class="k-icon" data-icon="arrow-left" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7" /><path d="M19 12H5" /></svg></span>{{ isAdmin() ? 'Back to all bookings' : 'Back to my bookings' }}</a>
+      <div class="k-page-header__row">
+        <div class="k-page-header__heading">
+          <h1 class="k-page-header__title">{{ booking()?.resource?.name ?? 'Booking' }}</h1>
+          @if (booking(); as current) {
+            @if (current.attendees !== null && current.resource.seats !== null) {
+              <span class="k-page-header__fit"><span>{{ current.attendees }}</span><span class="k-page-header__seats">/ {{ current.resource.seats }}</span><span class="k-page-header__unit">people / seats</span></span>
             }
-          </div>
+          }
         </div>
-        @if (booking(); as current) {
-          <p class="k-page-header__meta k-num">{{ current.title ? current.title + ' · ' : '' }}Times are UK time.</p>
-        }
-      </header>
-    </div>
+      </div>
+      @if (booking(); as current) {
+        <p class="k-page-header__meta k-num">{{ current.title ? current.title + ' · ' : '' }}Times are UK time.</p>
+      }
+    </header>
+  </div>
 
-    <section class="s-stack" data-region="booking-detail" data-req="BOOK-6 RES-4 AGENT-4 BOOK-10 UX-1" aria-label="Booking details"
-      [attr.aria-busy]="isLoading() ? 'true' : null">
-      @if (loadProblem(); as failed) {
-        <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-          <ng-container *ngTemplateOutlet="alertIcon" />
-          <div class="k-inline-alert__body">
-            @if (failed.status === 403) {
-              <p class="k-inline-alert__title">This booking isn’t yours.</p>
-              <p class="k-inline-alert__text">Members can open only their own bookings. Go back to my bookings to see yours.</p>
-            } @else if (failed.status === 404) {
-              <p class="k-inline-alert__title">Not found</p>
-            } @else {
-              <p class="k-inline-alert__title">The booking didn’t load.</p>
-              <p class="k-inline-alert__text">The server didn’t answer. Try again; if it fails again, quote the trace ID.</p>
-              @if (failed.traceId) {
-                <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
-              }
+  <section class="s-stack" data-region="booking-detail" data-req="BOOK-6 RES-4 AGENT-4 BOOK-10 UX-1" aria-label="Booking details"
+    [attr.aria-busy]="isLoading() ? 'true' : null">
+    @if (loadProblem(); as failed) {
+      <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+        <ng-container *ngTemplateOutlet="alertIcon" />
+        <div class="k-inline-alert__body">
+          @if (failed.status === 403) {
+            <p class="k-inline-alert__title">This booking isn’t yours.</p>
+            <p class="k-inline-alert__text">Members can open only their own bookings. Go back to my bookings to see yours.</p>
+          } @else if (failed.status === 404) {
+            <p class="k-inline-alert__title">Not found</p>
+          } @else {
+            <p class="k-inline-alert__title">The booking didn’t load.</p>
+            <p class="k-inline-alert__text">The server didn’t answer. Try again; if it fails again, quote the trace ID.</p>
+            @if (failed.traceId) {
+              <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
             }
-          </div>
-          @if (failed.status !== 403 && failed.status !== 404) {
-            <button type="button" class="k-button k-inline-alert__action" (click)="reload()">Load the booking again</button>
           }
         </div>
-      } @else if (booking(); as current) {
-        @if (notice(); as said) {
-          <div class="k-inline-alert k-inline-alert--info" role="status" data-comp="inline-alert · pattern · info">
-            <ng-container *ngTemplateOutlet="infoIcon" />
-            <div class="k-inline-alert__body">
-              <p class="k-inline-alert__title">{{ said.title }}</p>
-              <p class="k-inline-alert__text k-num">{{ said.text }}</p>
-            </div>
-          </div>
+        @if (failed.status !== 403 && failed.status !== 404) {
+          <button type="button" class="k-button k-inline-alert__action" (click)="reload()">Load the booking again</button>
         }
-        <article class="k-booking-card" [class.k-booking-card--cancelled]="state() === 'cancelled'" [class.k-booking-card--block]="state() === 'block'"
-          [attr.data-comp]="'booking-card · pattern · ' + state()" role="article" aria-labelledby="bk-card-name">
-          <div class="k-booking-card__when">
-            <p class="k-booking-card__date k-num">{{ when(current).date }}</p>
-            <p class="k-booking-card__time k-num">{{ when(current).time }}</p>
+      </div>
+    } @else if (booking(); as current) {
+      @if (notice(); as said) {
+        <div class="k-inline-alert k-inline-alert--info" role="status" data-comp="inline-alert · pattern · info">
+          <ng-container *ngTemplateOutlet="infoIcon" />
+          <div class="k-inline-alert__body">
+            <p class="k-inline-alert__title">{{ said.title }}</p>
+            <p class="k-inline-alert__text k-num">{{ said.text }}</p>
           </div>
-          <div class="k-booking-card__what">
-            <div class="k-booking-card__head">
-              <h3 class="k-booking-card__name" id="bk-card-name"><a class="k-booking-card__link" [routerLink]="['/bookings', current.id]">{{ current.resource.name }}</a></h3>
-              <span class="k-booking-card__fit k-num"><span class="k-booking-card__people">{{ current.attendees ?? '–' }}</span>@if (current.resource.seats !== null) {<span class="k-booking-card__of">/ {{ current.resource.seats }}</span>}</span><span class="k-booking-card__unit">people / seats</span>
-            </div>
-            @if (current.kind !== 'Block' && current.title) {
-              <p class="k-booking-card__title">{{ current.title }}</p>
+        </div>
+      }
+      <article class="k-booking-card" [class.k-booking-card--cancelled]="state() === 'cancelled'" [class.k-booking-card--block]="state() === 'block'"
+        [attr.data-comp]="'booking-card · pattern · ' + state()" role="article" aria-labelledby="bk-card-name">
+        <div class="k-booking-card__when">
+          <p class="k-booking-card__date k-num">{{ when(current).date }}</p>
+          <p class="k-booking-card__time k-num">{{ when(current).time }}</p>
+        </div>
+        <div class="k-booking-card__what">
+          <div class="k-booking-card__head">
+            <h3 class="k-booking-card__name" id="bk-card-name"><a class="k-booking-card__link" [routerLink]="['/bookings', current.id]">{{ current.resource.name }}</a></h3>
+            <span class="k-booking-card__fit k-num"><span class="k-booking-card__people">{{ current.attendees ?? '–' }}</span>@if (current.resource.seats !== null) {<span class="k-booking-card__of">/ {{ current.resource.seats }}</span>}</span><span class="k-booking-card__unit">people / seats</span>
+          </div>
+          @if (current.kind !== 'Block' && current.title) {
+            <p class="k-booking-card__title">{{ current.title }}</p>
+          }
+          @if (meta(current)) {
+            <p class="k-booking-card__meta">{{ meta(current) }}</p>
+          }
+          @if (current.catering; as catering) {
+            <p class="k-booking-card__meta"><span class="k-icon" data-icon="utensils" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 2v7c0 1.1.9 2 2 2h4a2 2 0 0 0 2-2V2" /><path d="M7 2v20" /><path d="M21 15V2a5 5 0 0 0-5 5v6c0 1.1.9 2 2 2h3Zm0 0v7" /></svg></span>{{ catering.itemName }} · <span class="k-num">{{ catering.headcount }}</span>{{ cateringCancelled() ? ' · cancelled' : '' }}</p>
+          }
+          @if (state() === 'cancelled') {
+            <p class="k-booking-card__note k-num">{{ cancelledNote(current) }}</p>
+          } @else if (state() === 'pending') {
+            <p class="k-booking-card__note">Needs an admin’s approval <span class="k-rule-chip">CON-9</span></p>
+          }
+        </div>
+        <div class="k-booking-card__status">
+          @switch (state()) {
+            @case ('cancelled') {
+              <span class="k-status-tag k-status-tag--cancelled"><ng-container *ngTemplateOutlet="banIcon" />Cancelled</span>
             }
-            @if (meta(current)) {
-              <p class="k-booking-card__meta">{{ meta(current) }}</p>
+            @case ('pending') {
+              <span class="k-status-tag k-status-tag--pending">Pending</span>
             }
-            @if (current.catering; as catering) {
-              <p class="k-booking-card__meta"><span class="k-icon" data-icon="utensils" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 2v7c0 1.1.9 2 2 2h4a2 2 0 0 0 2-2V2" /><path d="M7 2v20" /><path d="M21 15V2a5 5 0 0 0-5 5v6c0 1.1.9 2 2 2h3Zm0 0v7" /></svg></span>{{ catering.itemName }} · <span class="k-num">{{ catering.headcount }}</span>{{ cateringCancelled() ? ' · cancelled' : '' }}</p>
+            @case ('block') {
+              <span class="k-status-tag k-status-tag--block">Block</span>
             }
-            @if (state() === 'cancelled') {
-              <p class="k-booking-card__note k-num">{{ cancelledNote(current) }}</p>
-            } @else if (state() === 'pending') {
-              <p class="k-booking-card__note">Needs an admin’s approval <span class="k-rule-chip">CON-9</span></p>
+            @default {
+              <span class="k-status-tag k-status-tag--confirmed"><ng-container *ngTemplateOutlet="doneIcon" />Confirmed</span>
             }
-          </div>
-          <div class="k-booking-card__status">
-            @switch (state()) {
-              @case ('cancelled') {
-                <span class="k-status-tag k-status-tag--cancelled"><ng-container *ngTemplateOutlet="banIcon" />Cancelled</span>
+          }
+        </div>
+      </article>
+    } @else if (isLoading()) {
+      <div class="k-skeleton" data-comp="skeleton · primitive · default">
+        <span class="k-skeleton__label">Loading the booking</span>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+      </div>
+    }
+  </section>
+
+  @if (booking(); as current) {
+    @if (isChangeable() && !isAsking()) {
+      <section class="s-stack" data-region="change-form" data-req="BOOK-5 BOOK-3 BOOK-1 BOOK-9 API-2" aria-labelledby="chg-title">
+        <h2 class="s-section-title" id="chg-title">Change this booking</h2>
+        <div class="k-num">Change the date, time or people; the change is checked as a new booking.</div>
+        @if (banner(); as failed) {
+          <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+            <ng-container *ngTemplateOutlet="alertIcon" />
+            <div class="k-inline-alert__body">
+              <p class="k-inline-alert__title">{{ failed.title }}</p>
+              @if (failed.detail) {
+                <p class="k-inline-alert__text">{{ failed.detail }}</p>
               }
-              @case ('pending') {
-                <span class="k-status-tag k-status-tag--pending">Pending</span>
+              @if (failed.traceId) {
+                <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
               }
-              @case ('block') {
-                <span class="k-status-tag k-status-tag--block">Block</span>
+            </div>
+          </div>
+        }
+        <form class="s-stack" novalidate (submit)="submitChange($event)">
+          <div class="s-cluster">
+            <div class="k-field" [attr.data-comp]="date.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
+              <label class="k-field__label" for="chg-date">Date</label>
+              <ab-date-field inputId="chg-date" name="date" [value]="date.value()" [today]="today" [invalid]="date.error() !== null"
+                [describedBy]="date.error() ? 'chg-date-hint chg-date-error' : 'chg-date-hint'" data-comp="date-field · primitive · default"
+                (valueChange)="date.accept($event)" (errorChange)="date.fail($event)" />
+              <p class="k-field__hint" id="chg-date-hint">dd/mm/yyyy</p>
+              @if (date.error(); as words) {
+                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'chg-date-error', words: words }" />
               }
-              @default {
-                <span class="k-status-tag k-status-tag--confirmed"><ng-container *ngTemplateOutlet="doneIcon" />Confirmed</span>
+            </div>
+            <div class="k-field" [attr.data-comp]="startError() ? 'field · pattern · invalid' : 'field · pattern · default'">
+              <label class="k-field__label" for="chg-start">Start</label>
+              <ab-time-field inputId="chg-start" name="start" [value]="startAt.value()" [invalid]="startError() !== null"
+                [describedBy]="startError() ? 'chg-start-hint chg-start-error' : 'chg-start-hint'" data-comp="time-field · primitive · default"
+                (valueChange)="startAt.accept($event)" (errorChange)="startAt.fail($event)" />
+              <p class="k-field__hint" id="chg-start-hint">HH:mm</p>
+              @if (startError(); as words) {
+                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'chg-start-error', words: words }" />
               }
-            }
-          </div>
-        </article>
-      } @else if (isLoading()) {
-        <div class="k-skeleton" data-comp="skeleton · primitive · default">
-          <span class="k-skeleton__label">Loading the booking</span>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-        </div>
-      }
-    </section>
-
-    @if (booking(); as current) {
-      @if (isChangeable() && !isAsking()) {
-        <section class="s-stack" data-region="change-form" data-req="BOOK-5 BOOK-3 BOOK-1 BOOK-9 API-2" aria-labelledby="chg-title">
-          <h2 class="s-section-title" id="chg-title">Change this booking</h2>
-          <div class="k-num">Change the date, time or people; the change is checked as a new booking.</div>
-          @if (banner(); as failed) {
-            <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-              <ng-container *ngTemplateOutlet="alertIcon" />
-              <div class="k-inline-alert__body">
-                <p class="k-inline-alert__title">{{ failed.title }}</p>
-                @if (failed.detail) {
-                  <p class="k-inline-alert__text">{{ failed.detail }}</p>
-                }
-                @if (failed.traceId) {
-                  <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
-                }
-              </div>
             </div>
-          }
-          <form class="s-stack" novalidate (submit)="submitChange($event)">
-            <div class="s-cluster">
-              <div class="k-field" [attr.data-comp]="date.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                <label class="k-field__label" for="chg-date">Date</label>
-                <ab-date-field inputId="chg-date" name="date" [value]="date.value()" [today]="today" [invalid]="date.error() !== null"
-                  [describedBy]="date.error() ? 'chg-date-hint chg-date-error' : 'chg-date-hint'" data-comp="date-field · primitive · default"
-                  (valueChange)="date.accept($event)" (errorChange)="date.fail($event)" />
-                <p class="k-field__hint" id="chg-date-hint">dd/mm/yyyy</p>
-                @if (date.error(); as words) {
-                  <ng-container *ngTemplateOutlet="fieldError; context: { id: 'chg-date-error', words: words }" />
-                }
-              </div>
-              <div class="k-field" [attr.data-comp]="startError() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                <label class="k-field__label" for="chg-start">Start</label>
-                <ab-time-field inputId="chg-start" name="start" [value]="startAt.value()" [invalid]="startError() !== null"
-                  [describedBy]="startError() ? 'chg-start-hint chg-start-error' : 'chg-start-hint'" data-comp="time-field · primitive · default"
-                  (valueChange)="startAt.accept($event)" (errorChange)="startAt.fail($event)" />
-                <p class="k-field__hint" id="chg-start-hint">HH:mm</p>
-                @if (startError(); as words) {
-                  <ng-container *ngTemplateOutlet="fieldError; context: { id: 'chg-start-error', words: words }" />
-                }
-              </div>
-              <div class="k-field" [attr.data-comp]="endError() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                <label class="k-field__label" for="chg-end">End</label>
-                <ab-time-field inputId="chg-end" name="end" [value]="endAt.value()" [invalid]="endError() !== null"
-                  [describedBy]="endError() ? 'chg-end-hint chg-end-error' : 'chg-end-hint'" data-comp="time-field · primitive · default"
-                  (valueChange)="endAt.accept($event)" (errorChange)="endAt.fail($event)" />
-                <p class="k-field__hint" id="chg-end-hint">HH:mm</p>
-                @if (endError(); as words) {
-                  <ng-container *ngTemplateOutlet="fieldError; context: { id: 'chg-end-error', words: words }" />
-                }
-              </div>
-              <div class="k-field" [attr.data-comp]="peopleWords() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                <label class="k-field__label" for="chg-people">People</label>
-                <input class="k-number-field" id="chg-people" name="attendees" type="number" inputmode="numeric" min="1" step="1"
-                  [value]="people()" [attr.aria-invalid]="peopleWords() ? 'true' : null"
-                  [attr.aria-describedby]="peopleWords() ? 'chg-people-hint chg-people-error' : 'chg-people-hint'"
-                  [attr.data-comp]="peopleWords() ? 'number-field · primitive · invalid' : 'number-field · primitive · default'"
-                  (input)="typePeople($event)">
-                @if (current.resource.seats !== null) {
-                  <p class="k-field__hint k-num" id="chg-people-hint">{{ current.resource.name }} seats {{ current.resource.seats }}</p>
-                }
-                @if (peopleWords(); as words) {
-                  <ng-container *ngTemplateOutlet="fieldError; context: { id: 'chg-people-error', words: words }" />
-                }
-              </div>
+            <div class="k-field" [attr.data-comp]="endError() ? 'field · pattern · invalid' : 'field · pattern · default'">
+              <label class="k-field__label" for="chg-end">End</label>
+              <ab-time-field inputId="chg-end" name="end" [value]="endAt.value()" [invalid]="endError() !== null"
+                [describedBy]="endError() ? 'chg-end-hint chg-end-error' : 'chg-end-hint'" data-comp="time-field · primitive · default"
+                (valueChange)="endAt.accept($event)" (errorChange)="endAt.fail($event)" />
+              <p class="k-field__hint" id="chg-end-hint">HH:mm</p>
+              @if (endError(); as words) {
+                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'chg-end-error', words: words }" />
+              }
             </div>
-            <div class="s-cluster">
-              <button type="submit" class="k-button k-button--primary" [disabled]="isSaving()" [attr.aria-busy]="isSaving() ? 'true' : null"
-                [attr.data-comp]="isSaving() ? 'button · primitive · busy' : 'button · primitive · default'">
-                @if (isSaving()) {
-                  <ng-container *ngTemplateOutlet="spinnerIcon" />Saving…
-                } @else {
-                  Save change
-                }
-              </button>
+            <div class="k-field" [attr.data-comp]="peopleWords() ? 'field · pattern · invalid' : 'field · pattern · default'">
+              <label class="k-field__label" for="chg-people">People</label>
+              <input class="k-number-field" id="chg-people" name="attendees" type="number" inputmode="numeric" min="1" step="1"
+                [value]="people()" [attr.aria-invalid]="peopleWords() ? 'true' : null"
+                [attr.aria-describedby]="peopleWords() ? 'chg-people-hint chg-people-error' : 'chg-people-hint'"
+                [attr.data-comp]="peopleWords() ? 'number-field · primitive · invalid' : 'number-field · primitive · default'"
+                (input)="typePeople($event)">
+              @if (current.resource.seats !== null) {
+                <p class="k-field__hint k-num" id="chg-people-hint">{{ current.resource.name }} seats {{ current.resource.seats }}</p>
+              }
+              @if (peopleWords(); as words) {
+                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'chg-people-error', words: words }" />
+              }
             </div>
-          </form>
-
-          @if (refusedRules(); as refused) {
-            <section class="k-violation-list" aria-labelledby="chg-viol-title"
-              [attr.data-comp]="refused.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
-              <h2 class="k-violation-list__title" id="chg-viol-title"><span class="k-num">{{ refused.violations.length }}</span> {{ refused.violations.length === 1 ? 'rule stops' : 'rules stop' }} this change</h2>
-              <ul class="k-violation-list__list">
-                @for (violation of refused.violations; track $index) {
-                  <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
-                }
-              </ul>
-            </section>
-          }
+          </div>
+          <div class="s-cluster">
+            <button type="submit" class="k-button k-button--primary" [disabled]="isSaving()" [attr.aria-busy]="isSaving() ? 'true' : null"
+              [attr.data-comp]="isSaving() ? 'button · primitive · busy' : 'button · primitive · default'">
+              @if (isSaving()) {
+                <ng-container *ngTemplateOutlet="spinnerIcon" />Saving…
+              } @else {
+                Save change
+              }
+            </button>
+          </div>
+        </form>
 
-          @if (clash(); as taken) {
-            <section class="k-clash-panel" data-comp="clash-panel · pattern · default" role="alert" aria-labelledby="bk-clash-title">
-              <div class="k-clash-panel__head">
-                <h2 class="k-clash-panel__title" id="bk-clash-title"><ng-container *ngTemplateOutlet="crossIcon" />{{ taken.title }}</h2>
-                <span class="k-clash-panel__rule">{{ taken.ruleId }}</span>
-              </div>
-              @if (taken.detail) {
-                <p class="k-clash-panel__detail k-num">{{ taken.detail }}</p>
+        @if (refusedRules(); as refused) {
+          <section class="k-violation-list" aria-labelledby="chg-viol-title"
+            [attr.data-comp]="refused.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
+            <h2 class="k-violation-list__title" id="chg-viol-title"><span class="k-num">{{ refused.violations.length }}</span> {{ refused.violations.length === 1 ? 'rule stops' : 'rules stop' }} this change</h2>
+            <ul class="k-violation-list__list">
+              @for (violation of refused.violations; track $index) {
+                <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
               }
-              <table class="k-clash-panel__table">
-                <caption class="k-clash-panel__caption k-num">{{ clashDay(taken) }} · what you asked for, then what is free</caption>
-                <thead>
-                  <tr>
-                    <th scope="col">Room</th>
-                    <th scope="col">Time</th>
-                    <th scope="col">People / seats</th>
-                    <th scope="col">Status</th>
-                    <th scope="col"><span class="k-clash-panel__hidden">Action</span></th>
-                  </tr>
-                </thead>
-                <tbody>
-                  <tr class="k-clash-panel__group"><th scope="rowgroup" colspan="5">Asked for</th></tr>
-                  <tr class="k-clash-panel__clash">
-                    <th scope="row" class="k-clash-panel__name">{{ current.resource.name }}</th>
-                    <td class="k-clash-panel__time k-num">{{ clashTime(taken) }}</td>
-                    <td class="k-clash-panel__fit-cell"><span class="k-clash-panel__boxes" aria-hidden="true">@for (box of personBoxes(current.resource.seats, peopleCount()); track box) {<span class="k-clash-panel__person"></span>}@for (box of seatBoxes(current.resource.seats, peopleCount()); track box) {<span class="k-clash-panel__seat"></span>}</span><span class="k-clash-panel__fit k-num"><span class="k-clash-panel__people">{{ peopleCount() }}</span><span class="k-clash-panel__of">/ {{ current.resource.seats }}</span></span></td>
-                    <td><span class="k-clash-panel__status"><ng-container *ngTemplateOutlet="crossIcon" />Booked</span></td>
-                    <td></td>
-                  </tr>
+            </ul>
+          </section>
+        }
+
+        @if (clash(); as taken) {
+          <section class="k-clash-panel" data-comp="clash-panel · pattern · default" role="alert" aria-labelledby="bk-clash-title">
+            <div class="k-clash-panel__head">
+              <h2 class="k-clash-panel__title" id="bk-clash-title"><ng-container *ngTemplateOutlet="crossIcon" />{{ taken.title }}</h2>
+              <span class="k-clash-panel__rule">{{ taken.ruleId }}</span>
+            </div>
+            @if (taken.detail) {
+              <p class="k-clash-panel__detail k-num">{{ taken.detail }}</p>
+            }
+            <table class="k-clash-panel__table">
+              <caption class="k-clash-panel__caption k-num">{{ clashDay(taken) }} · what you asked for, then what is free</caption>
+              <thead>
+                <tr>
+                  <th scope="col">Room</th>
+                  <th scope="col">Time</th>
+                  <th scope="col">People / seats</th>
+                  <th scope="col">Status</th>
+                  <th scope="col"><span class="k-clash-panel__hidden">Action</span></th>
+                </tr>
+              </thead>
+              <tbody>
+                <tr class="k-clash-panel__group"><th scope="rowgroup" colspan="5">Asked for</th></tr>
+                <tr class="k-clash-panel__clash">
+                  <th scope="row" class="k-clash-panel__name">{{ current.resource.name }}</th>
+                  <td class="k-clash-panel__time k-num">{{ clashTime(taken) }}</td>
+                  <td class="k-clash-panel__fit-cell"><span class="k-clash-panel__boxes" aria-hidden="true">@for (box of personBoxes(current.resource.seats, peopleCount()); track box) {<span class="k-clash-panel__person"></span>}@for (box of seatBoxes(current.resource.seats, peopleCount()); track box) {<span class="k-clash-panel__seat"></span>}</span><span class="k-clash-panel__fit k-num"><span class="k-clash-panel__people">{{ peopleCount() }}</span><span class="k-clash-panel__of">/ {{ current.resource.seats }}</span></span></td>
+                  <td><span class="k-clash-panel__status"><ng-container *ngTemplateOutlet="crossIcon" />Booked</span></td>
+                  <td></td>
+                </tr>
+              </tbody>
+              @if (taken.alternatives.length > 0) {
+                <tbody class="k-clash-panel__alternatives">
+                  <tr class="k-clash-panel__group"><th scope="rowgroup" colspan="5"><span class="k-num">Free instead · {{ taken.alternatives.length }}</span></th></tr>
+                  @for (alternative of taken.alternatives; track alternativeKey(alternative) + alternative.resourceId) {
+                    <tr class="k-alternative-card" data-comp="alternative-card · pattern · default">
+                      <th scope="row" class="k-alternative-card__name">{{ alternative.resourceName }}</th>
+                      <td class="k-alternative-card__time k-num">{{ formatTime(alternative.start) }}–{{ formatTime(alternative.end) }}</td>
+                      <td class="k-alternative-card__fit-cell"><span class="k-alternative-card__boxes" aria-hidden="true">@for (box of personBoxes(alternative.seats, peopleCount()); track box) {<span class="k-alternative-card__person"></span>}@for (box of seatBoxes(alternative.seats, peopleCount()); track box) {<span class="k-alternative-card__seat"></span>}</span><span class="k-alternative-card__fit k-num"><span class="k-alternative-card__people">{{ peopleCount() }}</span><span class="k-alternative-card__of">/ {{ alternative.seats }}</span></span></td>
+                      <td><span class="k-alternative-card__status"><ng-container *ngTemplateOutlet="doneIcon" />Free</span></td>
+                      <td class="k-alternative-card__action">
+                        @if (isSameResource(alternative, current)) {
+                          <button type="button" class="k-button k-alternative-card__book" [disabled]="isSaving()"
+                            [attr.aria-busy]="isMoving() === alternativeKey(alternative) ? 'true' : null" (click)="moveTo(alternative)">
+                            @if (isMoving() === alternativeKey(alternative)) {
+                              <ng-container *ngTemplateOutlet="spinnerIcon" />Moving…
+                            } @else {
+                              Move to {{ alternative.resourceName }} <span class="k-num">{{ formatTime(alternative.start) }}–{{ formatTime(alternative.end) }}</span>
+                            }
+                          </button>
+                        } @else {
+                          <a class="k-button k-alternative-card__book" routerLink="/book" [queryParams]="bookQuery(alternative)">Book {{ alternative.resourceName }} <span class="k-num">{{ formatTime(alternative.start) }}–{{ formatTime(alternative.end) }}</span></a>
+                        }
+                      </td>
+                    </tr>
+                  }
                 </tbody>
-                @if (taken.alternatives.length > 0) {
-                  <tbody class="k-clash-panel__alternatives">
-                    <tr class="k-clash-panel__group"><th scope="rowgroup" colspan="5"><span class="k-num">Free instead · {{ taken.alternatives.length }}</span></th></tr>
-                    @for (alternative of taken.alternatives; track alternativeKey(alternative) + alternative.resourceId) {
-                      <tr class="k-alternative-card" data-comp="alternative-card · pattern · default">
-                        <th scope="row" class="k-alternative-card__name">{{ alternative.resourceName }}</th>
-                        <td class="k-alternative-card__time k-num">{{ formatTime(alternative.start) }}–{{ formatTime(alternative.end) }}</td>
-                        <td class="k-alternative-card__fit-cell"><span class="k-alternative-card__boxes" aria-hidden="true">@for (box of personBoxes(alternative.seats, peopleCount()); track box) {<span class="k-alternative-card__person"></span>}@for (box of seatBoxes(alternative.seats, peopleCount()); track box) {<span class="k-alternative-card__seat"></span>}</span><span class="k-alternative-card__fit k-num"><span class="k-alternative-card__people">{{ peopleCount() }}</span><span class="k-alternative-card__of">/ {{ alternative.seats }}</span></span></td>
-                        <td><span class="k-alternative-card__status"><ng-container *ngTemplateOutlet="doneIcon" />Free</span></td>
-                        <td class="k-alternative-card__action">
-                          @if (isSameResource(alternative, current)) {
-                            <button type="button" class="k-button k-alternative-card__book" [disabled]="isSaving()"
-                              [attr.aria-busy]="isMoving() === alternativeKey(alternative) ? 'true' : null" (click)="moveTo(alternative)">
-                              @if (isMoving() === alternativeKey(alternative)) {
-                                <ng-container *ngTemplateOutlet="spinnerIcon" />Moving…
-                              } @else {
-                                Move to {{ alternative.resourceName }} <span class="k-num">{{ formatTime(alternative.start) }}–{{ formatTime(alternative.end) }}</span>
-                              }
-                            </button>
-                          } @else {
-                            <a class="k-button k-alternative-card__book" routerLink="/book" [queryParams]="bookQuery(alternative)">Book {{ alternative.resourceName }} <span class="k-num">{{ formatTime(alternative.start) }}–{{ formatTime(alternative.end) }}</span></a>
-                          }
-                        </td>
-                      </tr>
-                    }
-                  </tbody>
-                }
-              </table>
-              <p class="k-clash-panel__legend">People / seats: the booking’s {{ peopleCount() }} against each room’s seats. One box per seat; a filled box is one of its people, an empty box an empty seat.</p>
-            </section>
-          }
-        </section>
-      }
+              }
+            </table>
+            <p class="k-clash-panel__legend">People / seats: the booking’s {{ peopleCount() }} against each room’s seats. One box per seat; a filled box is one of its people, an empty box an empty seat.</p>
+          </section>
+        }
+      </section>
+    }
 
-      <section class="s-stack-tight" data-region="cancel" data-req="BOOK-4 UX-2" [attr.aria-label]="isAsking() ? 'Cancel this booking' : null"
-        [attr.aria-labelledby]="isAsking() ? null : 'cnl-title'">
-        @if (state() === 'cancelled') {
-          <h2 class="s-section-title" id="cnl-title">Cancel this booking</h2>
-          <p>Nothing left to cancel.</p>
-        } @else if (isAsking()) {
-          <dialog class="k-confirm-dialog" open aria-labelledby="bk-dlg-title" aria-describedby="bk-dlg-body"
-            [attr.data-comp]="isCancelling() ? 'confirm-dialog · pattern · busy' : needsReason() ? 'confirm-dialog · pattern · reason-required' : 'confirm-dialog · pattern · plain'">
-            <h2 class="k-confirm-dialog__title" id="bk-dlg-title">Cancel this booking?</h2>
-            <p class="k-confirm-dialog__body k-num" id="bk-dlg-body">{{ named(current) }}. {{ freed(current, 'goes') }}</p>
-            @if (needsReason()) {
-              <div class="k-field">
-                <label class="k-field__label" for="bk-dlg-reason">Reason (required)</label>
-                <textarea #reasonField class="k-textarea" id="bk-dlg-reason" name="reason" rows="3" required [value]="reason()"
-                  [attr.aria-invalid]="reasonError() ? 'true' : null" [attr.aria-describedby]="reasonError() ? 'bk-dlg-hint bk-dlg-reason-error' : 'bk-dlg-hint'"
-                  (input)="typeReason($event)"></textarea>
-                <p class="k-field__hint" id="bk-dlg-hint">The activity log shows this reason.</p>
-                @if (reasonError(); as words) {
-                  <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-dlg-reason-error', words: words }" />
-                }
+    <section class="s-stack-tight" data-region="cancel" data-req="BOOK-4 UX-2" [attr.aria-label]="isAsking() ? 'Cancel this booking' : null"
+      [attr.aria-labelledby]="isAsking() ? null : 'cnl-title'">
+      @if (state() === 'cancelled') {
+        <h2 class="s-section-title" id="cnl-title">Cancel this booking</h2>
+        <p>Nothing left to cancel.</p>
+      } @else if (isAsking()) {
+        <dialog class="k-confirm-dialog" open aria-labelledby="bk-dlg-title" aria-describedby="bk-dlg-body"
+          [attr.data-comp]="isCancelling() ? 'confirm-dialog · pattern · busy' : needsReason() ? 'confirm-dialog · pattern · reason-required' : 'confirm-dialog · pattern · plain'">
+          <h2 class="k-confirm-dialog__title" id="bk-dlg-title">Cancel this booking?</h2>
+          <p class="k-confirm-dialog__body k-num" id="bk-dlg-body">{{ named(current) }}. {{ freed(current, 'goes') }}</p>
+          @if (needsReason()) {
+            <div class="k-field">
+              <label class="k-field__label" for="bk-dlg-reason">Reason (required)</label>
+              <textarea #reasonField class="k-textarea" id="bk-dlg-reason" name="reason" rows="3" required [value]="reason()"
+                [attr.aria-invalid]="reasonError() ? 'true' : null" [attr.aria-describedby]="reasonError() ? 'bk-dlg-hint bk-dlg-reason-error' : 'bk-dlg-hint'"
+                (input)="typeReason($event)"></textarea>
+              <p class="k-field__hint" id="bk-dlg-hint">The activity log shows this reason.</p>
+              @if (reasonError(); as words) {
+                <ng-container *ngTemplateOutlet="fieldError; context: { id: 'bk-dlg-reason-error', words: words }" />
+              }
+            </div>
+          }
+          @if (cancelProblem(); as failed) {
+            @if (failed.violations.length > 0) {
+              <section class="k-violation-list" aria-labelledby="bk-dlg-viol" data-comp="violation-list · pattern · one">
+                <h3 class="k-violation-list__title" id="bk-dlg-viol"><span class="k-num">{{ failed.violations.length }}</span> {{ failed.violations.length === 1 ? 'rule stops' : 'rules stop' }} this cancellation</h3>
+                <ul class="k-violation-list__list">
+                  @for (violation of failed.violations; track $index) {
+                    <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
+                  }
+                </ul>
+              </section>
+            } @else {
+              <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+                <ng-container *ngTemplateOutlet="alertIcon" />
+                <div class="k-inline-alert__body">
+                  <p class="k-inline-alert__title">{{ failed.title }}</p>
+                  @if (failed.detail) {
+                    <p class="k-inline-alert__text">{{ failed.detail }}</p>
+                  }
+                  @if (failed.traceId) {
+                    <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
+                  }
+                </div>
               </div>
             }
-            @if (cancelProblem(); as failed) {
-              @if (failed.violations.length > 0) {
-                <section class="k-violation-list" aria-labelledby="bk-dlg-viol" data-comp="violation-list · pattern · one">
-                  <h3 class="k-violation-list__title" id="bk-dlg-viol"><span class="k-num">{{ failed.violations.length }}</span> {{ failed.violations.length === 1 ? 'rule stops' : 'rules stop' }} this cancellation</h3>
-                  <ul class="k-violation-list__list">
-                    @for (violation of failed.violations; track $index) {
-                      <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
-                    }
-                  </ul>
-                </section>
+          }
+          <div class="k-confirm-dialog__actions">
+            <button type="button" class="k-button k-button--danger" [disabled]="isCancelling()" [attr.aria-busy]="isCancelling() ? 'true' : null" (click)="confirmCancel()">
+              @if (isCancelling()) {
+                <ng-container *ngTemplateOutlet="spinnerIcon" />Cancelling…
               } @else {
-                <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-                  <ng-container *ngTemplateOutlet="alertIcon" />
-                  <div class="k-inline-alert__body">
-                    <p class="k-inline-alert__title">{{ failed.title }}</p>
-                    @if (failed.detail) {
-                      <p class="k-inline-alert__text">{{ failed.detail }}</p>
-                    }
-                    @if (failed.traceId) {
-                      <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
-                    }
-                  </div>
-                </div>
+                Cancel booking
               }
-            }
-            <div class="k-confirm-dialog__actions">
-              <button type="button" class="k-button k-button--danger" [disabled]="isCancelling()" [attr.aria-busy]="isCancelling() ? 'true' : null" (click)="confirmCancel()">
-                @if (isCancelling()) {
-                  <ng-container *ngTemplateOutlet="spinnerIcon" />Cancelling…
-                } @else {
-                  Cancel booking
-                }
-              </button>
-              <button type="button" class="k-button k-button--quiet" [disabled]="isCancelling()" (click)="keepBooking()">Keep booking</button>
-            </div>
-          </dialog>
-        } @else {
-          <h2 class="s-section-title" id="cnl-title">Cancel this booking</h2>
-          <p class="k-num">If you cancel, {{ freed(current, 'goes') }} You confirm first.</p>
-          <div class="s-cluster">
-            <button type="button" class="k-button" [disabled]="isSaving()" [attr.data-comp]="isSaving() ? 'button · primitive · disabled' : 'button · primitive · default'" (click)="askToCancel()">Cancel booking</button>
+            </button>
+            <button type="button" class="k-button k-button--quiet" [disabled]="isCancelling()" (click)="keepBooking()">Keep booking</button>
           </div>
-        }
-      </section>
-    }
-  </div>
-</main>
+        </dialog>
+      } @else {
+        <h2 class="s-section-title" id="cnl-title">Cancel this booking</h2>
+        <p class="k-num">If you cancel, {{ freed(current, 'goes') }} You confirm first.</p>
+        <div class="s-cluster">
+          <button type="button" class="k-button" [disabled]="isSaving()" [attr.data-comp]="isSaving() ? 'button · primitive · disabled' : 'button · primitive · default'" (click)="askToCancel()">Cancel booking</button>
+        </div>
+      }
+    </section>
+  }
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/find/find.html b/src/Aries.Bookings.Web/src/app/features/bookings/find/find.html
index 6cae3fc..bfa4fd5 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/find/find.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/find/find.html
@@ -11,191 +11,190 @@
   <span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span>
 </ng-template>
 
-<main class="s-page" id="main-find">
-  <div class="s-stack-loose">
-    <div class="s-stack-tight" data-region="page-header" data-req="">
-      <header class="k-page-header" data-comp="page-header · layout · default">
-        <div class="k-page-header__row">
-          <div class="k-page-header__heading">
-            <h1 class="k-page-header__title">Find</h1>
-          </div>
+<div class="s-stack-loose">
+  <div class="s-stack-tight" data-region="page-header" data-req="">
+    <header class="k-page-header" data-comp="page-header · layout · default">
+      <div class="k-page-header__row">
+        <div class="k-page-header__heading">
+          <h1 class="k-page-header__title">Find</h1>
         </div>
-        <p class="k-page-header__meta k-num">Times are UK time.</p>
-      </header>
-    </div>
+      </div>
+      <p class="k-page-header__meta k-num">Times are UK time.</p>
+    </header>
+  </div>
 
-    <div class="s-stack" data-region="search-form" data-req="RES-3 UX-1">
-      <form class="k-filter-bar" role="search" aria-label="Find a resource" novalidate (submit)="submit($event)"
-        [attr.data-comp]="phase() === 'done' ? 'filter-bar · pattern · applied' : 'filter-bar · pattern · default'">
-        <div class="k-filter-bar__fields">
-          <div class="k-field">
-            <label class="k-field__label" for="find-type">Type</label>
-            <div class="k-select">
-              <select class="k-select__input" id="find-type" name="type" (change)="pickType($event)">
-                <option value="Room" [selected]="type() === 'Room'">Room</option>
-                <option value="Car" [selected]="type() === 'Car'">Car</option>
-              </select>
-              <span class="k-icon" data-icon="chevron-down" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6" /></svg></span>
-            </div>
-          </div>
-          <div class="k-field" [attr.data-comp]="date.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
-            <label class="k-field__label" for="find-date">Date</label>
-            <ab-date-field inputId="find-date" name="date" [value]="date.value()" [today]="today" [invalid]="date.error() !== null"
-              [describedBy]="date.error() ? 'find-date-hint find-date-error' : 'find-date-hint'" data-comp="date-field · primitive · default"
-              (valueChange)="date.accept($event)" (errorChange)="date.fail($event)" />
-            <p class="k-field__hint" id="find-date-hint">dd/mm/yyyy</p>
-            @if (date.error(); as words) {
-              <p class="k-field__error" id="find-date-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
-            }
-          </div>
-          <div class="k-field" [attr.data-comp]="start.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
-            <label class="k-field__label" for="find-start">Start</label>
-            <ab-time-field inputId="find-start" name="start" [value]="start.value()" [invalid]="start.error() !== null"
-              [describedBy]="start.error() ? 'find-start-error' : null" data-comp="time-field · primitive · default"
-              (valueChange)="start.accept($event)" (errorChange)="start.fail($event)" />
-            @if (start.error(); as words) {
-              <p class="k-field__error" id="find-start-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
-            }
-          </div>
-          <div class="k-field" [attr.data-comp]="end.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
-            <label class="k-field__label" for="find-end">End</label>
-            <ab-time-field inputId="find-end" name="end" [value]="end.value()" [invalid]="end.error() !== null"
-              [describedBy]="end.error() ? 'find-end-error' : null" data-comp="time-field · primitive · default"
-              (valueChange)="end.accept($event)" (errorChange)="end.fail($event)" />
-            @if (end.error(); as words) {
-              <p class="k-field__error" id="find-end-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
-            }
-          </div>
-          <div class="k-field" [attr.data-comp]="peopleError() ? 'field · pattern · invalid' : 'field · pattern · default'">
-            <label class="k-field__label" for="find-attendees">People</label>
-            <input class="k-number-field" id="find-attendees" name="attendees" type="number" inputmode="numeric" min="1" step="1"
-              [value]="people()" [attr.aria-invalid]="peopleError() ? 'true' : null"
-              [attr.aria-describedby]="peopleError() ? 'find-attendees-error' : null"
-              [attr.data-comp]="peopleError() ? 'number-field · primitive · invalid' : 'number-field · primitive · default'"
-              (input)="typePeople($event)">
-            @if (peopleError(); as words) {
-              <p class="k-field__error" id="find-attendees-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
-            }
+  <div class="s-stack" data-region="search-form" data-req="RES-3 UX-1">
+    <form class="k-filter-bar" role="search" aria-label="Find a resource" novalidate (submit)="submit($event)"
+      [attr.data-comp]="phase() === 'done' ? 'filter-bar · pattern · applied' : 'filter-bar · pattern · default'">
+      <div class="k-filter-bar__fields">
+        <div class="k-field">
+          <label class="k-field__label" for="find-type">Type</label>
+          <div class="k-select">
+            <select class="k-select__input" id="find-type" name="type" (change)="pickType($event)">
+              <option value="Room" [selected]="type() === 'Room'">Room</option>
+              <option value="Car" [selected]="type() === 'Car'">Car</option>
+            </select>
+            <span class="k-icon" data-icon="chevron-down" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6" /></svg></span>
           </div>
         </div>
-        <div class="s-split">
-          @if (type() === 'Room') {
-            <div class="k-field" role="group" aria-labelledby="find-features">
-              <span class="k-field__label" id="find-features">Features</span>
-              <div class="s-cluster">
-                @for (feature of roomFeatures; track feature.value) {
-                  <label class="k-checkbox" data-comp="checkbox · primitive · default">
-                    <span class="k-checkbox__control"><input class="k-checkbox__input" type="checkbox" name="features" [value]="feature.value"
-                      [checked]="has(feature.value)" (change)="toggleFeature(feature.value, $event)"><ng-container *ngTemplateOutlet="checkIcon" /></span>
-                    <span class="k-checkbox__label">{{ feature.label }}</span>
-                  </label>
-                }
-              </div>
-            </div>
+        <div class="k-field" [attr.data-comp]="date.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
+          <label class="k-field__label" for="find-date">Date</label>
+          <ab-date-field inputId="find-date" name="date" [value]="date.value()" [today]="today" [invalid]="date.error() !== null"
+            [describedBy]="date.error() ? 'find-date-hint find-date-error' : 'find-date-hint'" data-comp="date-field · primitive · default"
+            (valueChange)="date.accept($event)" (errorChange)="date.fail($event)" />
+          <p class="k-field__hint" id="find-date-hint">dd/mm/yyyy</p>
+          @if (date.error(); as words) {
+            <p class="k-field__error" id="find-date-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
           }
-          <div class="k-filter-bar__actions">
-            <button type="submit" class="k-button" [disabled]="phase() === 'loading'" [attr.aria-busy]="phase() === 'loading' ? 'true' : null">
-              <ng-container *ngTemplateOutlet="searchIcon" />Find {{ type() === 'Room' ? 'rooms' : 'cars' }}
-            </button>
-          </div>
         </div>
-        @if (phase() === 'done') {
-          @let slot = asked();
-          @if (slot) {
-            <div class="k-filter-bar__applied">
-              <p class="k-filter-bar__count" role="status"><span class="k-num">{{ results().length }}</span> {{ results().length === 1 ? singular() : noun() }} free</p>
-              <ul class="k-filter-bar__chips" aria-label="Filters applied">
-                <li class="k-filter-bar__chip"><span class="k-filter-bar__key">Type</span> {{ slot.type }}</li>
-                <li class="k-filter-bar__chip k-num"><span class="k-filter-bar__key">Date</span> {{ formatWeekdayDate(slot.day) }}</li>
-                <li class="k-filter-bar__chip k-num"><span class="k-filter-bar__key">Time</span> {{ formatTime(slot.start) }}–{{ formatTime(slot.end) }}</li>
-                <li class="k-filter-bar__chip k-num"><span class="k-filter-bar__key">People</span> {{ slot.people }}</li>
-                @if (featureWords().length > 0) {
-                  <li class="k-filter-bar__chip"><span class="k-filter-bar__key">Features</span> {{ featureWords().join(', ') }}</li>
-                }
-              </ul>
-              <a class="k-link k-filter-bar__clear" routerLink="/find">Clear filters</a>
-            </div>
+        <div class="k-field" [attr.data-comp]="start.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
+          <label class="k-field__label" for="find-start">Start</label>
+          <ab-time-field inputId="find-start" name="start" [value]="start.value()" [invalid]="start.error() !== null"
+            [describedBy]="start.error() ? 'find-start-error' : null" data-comp="time-field · primitive · default"
+            (valueChange)="start.accept($event)" (errorChange)="start.fail($event)" />
+          @if (start.error(); as words) {
+            <p class="k-field__error" id="find-start-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
           }
+        </div>
+        <div class="k-field" [attr.data-comp]="end.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
+          <label class="k-field__label" for="find-end">End</label>
+          <ab-time-field inputId="find-end" name="end" [value]="end.value()" [invalid]="end.error() !== null"
+            [describedBy]="end.error() ? 'find-end-error' : null" data-comp="time-field · primitive · default"
+            (valueChange)="end.accept($event)" (errorChange)="end.fail($event)" />
+          @if (end.error(); as words) {
+            <p class="k-field__error" id="find-end-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
+          }
+        </div>
+        <div class="k-field" [attr.data-comp]="peopleError() ? 'field · pattern · invalid' : 'field · pattern · default'">
+          <label class="k-field__label" for="find-attendees">People</label>
+          <input class="k-number-field" id="find-attendees" name="attendees" type="number" inputmode="numeric" min="1" step="1"
+            [value]="people()" [attr.aria-invalid]="peopleError() ? 'true' : null"
+            [attr.aria-describedby]="peopleError() ? 'find-attendees-error' : null"
+            [attr.data-comp]="peopleError() ? 'number-field · primitive · invalid' : 'number-field · primitive · default'"
+            (input)="typePeople($event)">
+          @if (peopleError(); as words) {
+            <p class="k-field__error" id="find-attendees-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
+          }
+        </div>
+      </div>
+      <div class="s-split">
+        @if (type() === 'Room') {
+          <div class="k-field" role="group" aria-labelledby="find-features">
+            <span class="k-field__label" id="find-features">Features</span>
+            <div class="s-cluster">
+              @for (feature of roomFeatures; track feature.value) {
+                <label class="k-checkbox" data-comp="checkbox · primitive · default">
+                  <span class="k-checkbox__control"><input class="k-checkbox__input" type="checkbox" name="features" [value]="feature.value"
+                    [checked]="has(feature.value)" (change)="toggleFeature(feature.value, $event)"><ng-container *ngTemplateOutlet="checkIcon" /></span>
+                  <span class="k-checkbox__label">{{ feature.label }}</span>
+                </label>
+              }
+            </div>
+          </div>
         }
-      </form>
-    </div>
-
-    <section class="s-stack" data-region="results" data-req="RES-3 CON-10 UTIL-4 AGENT-4" aria-labelledby="find-results-title"
-      [attr.aria-busy]="phase() === 'loading' ? 'true' : null">
-      <h2 class="s-sr-only" id="find-results-title">Results</h2>
-      @switch (phase()) {
-        @case ('idle') {
-          <p>Choose a type, a day, a start and end, and how many people, then press Find.</p>
-        }
-        @case ('loading') {
-          <div class="k-skeleton" data-comp="skeleton · primitive · default">
-            <span class="k-skeleton__label">Loading</span>
-            <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-            <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-            <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-filter-bar__actions">
+          <button type="submit" class="k-button" [disabled]="phase() === 'loading'" [attr.aria-busy]="phase() === 'loading' ? 'true' : null">
+            <ng-container *ngTemplateOutlet="searchIcon" />Find {{ type() === 'Room' ? 'rooms' : 'cars' }}
+          </button>
+        </div>
+      </div>
+      @if (phase() === 'done') {
+        @let slot = asked();
+        @if (slot) {
+          <div class="k-filter-bar__applied">
+            <p class="k-filter-bar__count" role="status"><span class="k-num">{{ results().length }}</span> {{ results().length === 1 ? singular() : noun() }} free</p>
+            <ul class="k-filter-bar__chips" aria-label="Filters applied">
+              <li class="k-filter-bar__chip"><span class="k-filter-bar__key">Type</span> {{ slot.type }}</li>
+              <li class="k-filter-bar__chip k-num"><span class="k-filter-bar__key">Date</span> {{ formatWeekdayDate(slot.day) }}</li>
+              <li class="k-filter-bar__chip k-num"><span class="k-filter-bar__key">Time</span> {{ formatTime(slot.start) }}–{{ formatTime(slot.end) }}</li>
+              <li class="k-filter-bar__chip k-num"><span class="k-filter-bar__key">People</span> {{ slot.people }}</li>
+              @if (featureWords().length > 0) {
+                <li class="k-filter-bar__chip"><span class="k-filter-bar__key">Features</span> {{ featureWords().join(', ') }}</li>
+              }
+            </ul>
+            <a class="k-link k-filter-bar__clear" routerLink="/find">Clear filters</a>
           </div>
         }
-        @case ('failed') {
-          @let failed = problem();
-          @if (failed) {
-            <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-              <ng-container *ngTemplateOutlet="alertIcon" />
-              <div class="k-inline-alert__body">
-                <p class="k-inline-alert__title">The free {{ noun() }} didn’t load.</p>
-                @if (failed.status === 0 || failed.status >= 500) {
-                  <p class="k-inline-alert__text">The server didn’t answer. Search again; if it fails again, quote the trace ID.</p>
-                } @else {
-                  <p class="k-inline-alert__text">{{ failed.detail ?? failed.title }}</p>
-                }
-                @if (failed.traceId) {
-                  <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
-                }
-              </div>
-              <button type="button" class="k-button k-inline-alert__action" (click)="search()">Search again</button>
+      }
+    </form>
+  </div>
+
+  <section class="s-stack" data-region="results" data-req="RES-3 CON-10 UTIL-4 AGENT-4" aria-labelledby="find-results-title"
+    [attr.aria-busy]="phase() === 'loading' ? 'true' : null">
+    <h2 class="s-sr-only" id="find-results-title">Results</h2>
+    @switch (phase()) {
+      @case ('idle') {
+        <p>Choose a type, a day, a start and end, and how many people, then press Find.</p>
+      }
+      @case ('loading') {
+        <div class="k-skeleton" data-comp="skeleton · primitive · default">
+          <span class="k-skeleton__label">Loading</span>
+          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        </div>
+      }
+      @case ('failed') {
+        @let failed = problem();
+        @if (failed) {
+          <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+            <ng-container *ngTemplateOutlet="alertIcon" />
+            <div class="k-inline-alert__body">
+              <p class="k-inline-alert__title">The free {{ noun() }} didn’t load.</p>
+              @if (failed.status === 0 || failed.status >= 500) {
+                <p class="k-inline-alert__text">The server didn’t answer. Search again; if it fails again, quote the trace ID.</p>
+              } @else {
+                <p class="k-inline-alert__text">{{ failed.detail ?? failed.title }}</p>
+              }
+              @if (failed.traceId) {
+                <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
+              }
             </div>
-          }
+            <button type="button" class="k-button k-inline-alert__action" (click)="search()">Search again</button>
+          </div>
         }
-        @case ('done') {
-          @let slot = asked();
-          @if (results().length === 0 && slot) {
-            <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="find-empty-title">
-              <h2 class="k-empty-state__title" id="find-empty-title">No {{ singular() }}{{ featureWords().length > 0 ? ' with ' + featureWords().join(' and ') : '' }} is free {{ formatTime(slot.start) }}–{{ formatTime(slot.end) }} for {{ slot.people }}. {{ withoutLastLabel() !== null ? 'Untick ' + withoutLastLabel() + ' or try another time.' : 'Try another time.' }}</h2>
-              @if (withoutLastLabel(); as last) {
-                <button type="button" class="k-button k-empty-state__action" (click)="searchWithoutLast()"><ng-container *ngTemplateOutlet="searchIcon" />Find {{ noun() }} without {{ last }}</button>
-              }
-            </section>
-          } @else {
-            <ul class="s-list s-stack" [attr.aria-label]="'Free ' + noun() + ', fewest seats first'">
-              @for (result of results(); track result.resource.id; let i = $index) {
-                <li>
-                  <article class="k-resource-card" data-comp="resource-card · pattern · default" [attr.aria-labelledby]="'find-rc-' + i">
-                    <div class="k-resource-card__head">
-                      <h3 class="k-resource-card__name" [id]="'find-rc-' + i">{{ result.resource.name }}</h3>
-                      <span class="k-resource-card__boxes" aria-hidden="true">@for (box of personBoxes(result); track box) {<span class="k-resource-card__person"></span>}@for (box of seatBoxes(result); track box) {<span class="k-resource-card__seat"></span>}</span><span class="k-resource-card__fit k-num"><span class="k-resource-card__people">{{ slot?.people }}</span><span class="k-resource-card__of">/ {{ result.resource.seats }}</span></span><span class="k-resource-card__unit">people / seats</span>
+      }
+      @case ('done') {
+        @let slot = asked();
+        @if (results().length === 0 && slot) {
+          <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="find-empty-title">
+            <h2 class="k-empty-state__title" id="find-empty-title">No {{ singular() }}{{ featureWords().length > 0 ? ' with ' + featureWords().join(' and ') : '' }} is free {{ formatTime(slot.start) }}–{{ formatTime(slot.end) }} for {{ slot.people }}. {{ withoutLastLabel() !== null ? 'Untick ' + withoutLastLabel() + ' or try another time.' : 'Try another time.' }}</h2>
+            @if (withoutLastLabel(); as last) {
+              <button type="button" class="k-button k-empty-state__action" (click)="searchWithoutLast()"><ng-container *ngTemplateOutlet="searchIcon" />Find {{ noun() }} without {{ last }}</button>
+            }
+          </section>
+        } @else {
+          <ul class="s-list s-stack" [attr.aria-label]="'Free ' + noun() + ', fewest seats first'">
+            @for (result of results(); track result.resource.id; let i = $index) {
+              <li>
+                <article class="k-resource-card" data-comp="resource-card · pattern · default" [attr.aria-labelledby]="'find-rc-' + i">
+                  <div class="k-resource-card__head">
+                    <h3 class="k-resource-card__name" [id]="'find-rc-' + i">{{ result.resource.name }}</h3>
+                    <span class="k-resource-card__boxes" aria-hidden="true">@for (box of personBoxes(result); track box) {<span class="k-resource-card__person"></span>}@for (box of seatBoxes(result); track box) {<span class="k-resource-card__seat"></span>}</span><span class="k-resource-card__fit k-num"><span class="k-resource-card__people">{{ slot?.people }}</span><span class="k-resource-card__of">/ {{ result.resource.seats }}</span></span><span class="k-resource-card__unit">people / seats</span>
+                  </div>
+                  <p class="k-resource-card__meta">{{ meta(result) }}</p>
+                  @if (slot) {
+                    <div class="k-availability-strip" data-comp="availability-strip · pattern · free">
+                      <p class="k-availability-strip__status"><ng-container *ngTemplateOutlet="freeIcon" /><span class="k-availability-strip__word">Free</span> <span class="k-num">{{ formatTime(slot.start) }}–{{ formatTime(slot.end) }}</span></p>
+                      <p class="k-availability-strip__sub k-num">{{ formatWeekdayDate(slot.start) }}</p>
                     </div>
-                    <p class="k-resource-card__meta">{{ meta(result) }}</p>
-                    @if (slot) {
-                      <div class="k-availability-strip" data-comp="availability-strip · pattern · free">
-                        <p class="k-availability-strip__status"><ng-container *ngTemplateOutlet="freeIcon" /><span class="k-availability-strip__word">Free</span> <span class="k-num">{{ formatTime(slot.start) }}–{{ formatTime(slot.end) }}</span></p>
-                        <p class="k-availability-strip__sub k-num">{{ formatWeekdayDate(slot.start) }}</p>
-                      </div>
-                    }
-                    @if (result.rules.length > 0) {
-                      <p class="k-resource-card__rules"><span class="k-resource-card__label">Rules</span> {{ rulesText(result) }}</p>
-                    }
-                    @if (slot) {
-                      <div class="k-resource-card__actions">
-                        <a class="k-button" routerLink="/book"
-                          [queryParams]="{ resourceId: result.resource.id, start: slot.start, end: slot.end, attendees: slot.people }">Book {{ result.resource.name }}, {{ result.resource.seats }} seats</a>
-                      </div>
-                    }
-                  </article>
-                </li>
-              }
-            </ul>
-          }
+                  }
+                  @if (result.rules.length > 0) {
+                    <p class="k-resource-card__rules"><span class="k-resource-card__label">Rules</span> {{ rulesText(result) }}</p>
+                  }
+                  @if (slot) {
+                    <div class="k-resource-card__actions">
+                      <a class="k-button" routerLink="/book"
+                        [queryParams]="{ resourceId: result.resource.id, start: slot.start, end: slot.end, attendees: slot.people }"
+                        [state]="{ resource: result.resource }">Book {{ result.resource.name }}, {{ result.resource.seats }} seats</a>
+                    </div>
+                  }
+                </article>
+              </li>
+            }
+          </ul>
         }
       }
-    </section>
-  </div>
-</main>
+    }
+  </section>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
index 238be29..42b8d8f 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
@@ -36,77 +36,75 @@
   }
 </ng-template>
 
-<main class="s-page" id="main-my-bookings">
-  <div class="s-stack-loose">
-    <div class="s-stack" data-region="page-header" data-req="">
-      <header class="k-page-header" data-comp="page-header · layout · default">
-        <div class="k-page-header__row">
-          <div class="k-page-header__heading">
-            <h1 class="k-page-header__title">My bookings</h1>
-          </div>
+<div class="s-stack-loose">
+  <div class="s-stack" data-region="page-header" data-req="">
+    <header class="k-page-header" data-comp="page-header · layout · default">
+      <div class="k-page-header__row">
+        <div class="k-page-header__heading">
+          <h1 class="k-page-header__title">My bookings</h1>
         </div>
-        <p class="k-page-header__meta">{{ userName() ? 'For ' + userName()?.name + ' · ' : '' }}Times are UK time.</p>
-      </header>
-    </div>
+      </div>
+      <p class="k-page-header__meta">{{ userName() ? 'For ' + userName()?.name + ' · ' : '' }}Times are UK time.</p>
+    </header>
+  </div>
 
-    <section class="s-stack-loose" data-region="booking-list" data-req="BOOK-6 BOOK-4 CON-9 API-4 UX-1" [attr.aria-busy]="isLoading() && !failed() ? 'true' : null">
-      @if (failed(); as problem) {
-        <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-          <ng-container *ngTemplateOutlet="alertIcon" />
-          <div class="k-inline-alert__body">
-            <p class="k-inline-alert__title">The bookings didn’t load.</p>
-            @if (problem.status === 0 || problem.status >= 500) {
-              <p class="k-inline-alert__text">The server didn’t answer. Try again; if it fails again, quote the trace ID.</p>
-            } @else {
-              <p class="k-inline-alert__text">{{ problem.detail ?? problem.title }}</p>
-            }
-            @if (problem.traceId) {
-              <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ problem.traceId }}</span></p>
-            }
-          </div>
-          <button type="button" class="k-button k-inline-alert__action" (click)="reload()">Load my bookings again</button>
-        </div>
-      } @else if (isLoading()) {
-        <div class="k-skeleton" data-comp="skeleton · primitive · default">
-          <span class="k-skeleton__label">Loading</span>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-        </div>
-      } @else if (isEmpty()) {
-        <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="bk-empty-title">
-          <h2 class="k-empty-state__title" id="bk-empty-title">No bookings yet.</h2>
-          <a class="k-button k-empty-state__action" routerLink="/find"><ng-container *ngTemplateOutlet="searchIcon" />Find a room</a>
-        </section>
-      } @else {
-        @if (upcoming().page; as upcomingPageOfBookings) {
-          @if (upcomingPageOfBookings.totalCount > 0) {
-            <section class="s-stack" aria-labelledby="mb-upcoming">
-              <h2 class="s-section-title" id="mb-upcoming">Upcoming · <span class="k-num">{{ upcomingPageOfBookings.totalCount }}</span></h2>
-              <ol class="s-list s-stack-tight" aria-labelledby="mb-upcoming">
-                @for (booking of upcomingPageOfBookings.items; track booking.id) {
-                  <li><ab-booking-card [booking]="booking" [href]="'/bookings/' + booking.id" (opened)="open($event)" /></li>
-                }
-              </ol>
-              <ng-container *ngTemplateOutlet="pager; context: { $implicit: upcoming(), key: 'upcomingPage', noun: 'upcoming' }" />
-            </section>
+  <section class="s-stack-loose" data-region="booking-list" data-req="BOOK-6 BOOK-4 CON-9 API-4 UX-1" [attr.aria-busy]="isLoading() && !failed() ? 'true' : null">
+    @if (failed(); as problem) {
+      <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+        <ng-container *ngTemplateOutlet="alertIcon" />
+        <div class="k-inline-alert__body">
+          <p class="k-inline-alert__title">The bookings didn’t load.</p>
+          @if (problem.status === 0 || problem.status >= 500) {
+            <p class="k-inline-alert__text">The server didn’t answer. Try again; if it fails again, quote the trace ID.</p>
+          } @else {
+            <p class="k-inline-alert__text">{{ problem.detail ?? problem.title }}</p>
           }
-        }
-        @if (past().page; as pastPageOfBookings) {
-          @if (pastPageOfBookings.totalCount > 0) {
-            <section class="s-stack" aria-labelledby="mb-past">
-              <h2 class="s-section-title" id="mb-past">Past · <span class="k-num">{{ pastPageOfBookings.totalCount }}</span></h2>
-              <ol class="s-list s-stack-tight" aria-labelledby="mb-past">
-                @for (booking of pastPageOfBookings.items; track booking.id) {
-                  <li><ab-booking-card [booking]="booking" [href]="'/bookings/' + booking.id" [past]="true" (opened)="open($event)" /></li>
-                }
-              </ol>
-              <ng-container *ngTemplateOutlet="pager; context: { $implicit: past(), key: 'pastPage', noun: 'past' }" />
-            </section>
+          @if (problem.traceId) {
+            <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ problem.traceId }}</span></p>
           }
+        </div>
+        <button type="button" class="k-button k-inline-alert__action" (click)="reload()">Load my bookings again</button>
+      </div>
+    } @else if (isLoading()) {
+      <div class="k-skeleton" data-comp="skeleton · primitive · default">
+        <span class="k-skeleton__label">Loading</span>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+      </div>
+    } @else if (isEmpty()) {
+      <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="bk-empty-title">
+        <h2 class="k-empty-state__title" id="bk-empty-title">No bookings yet.</h2>
+        <a class="k-button k-empty-state__action" routerLink="/find"><ng-container *ngTemplateOutlet="searchIcon" />Find a room</a>
+      </section>
+    } @else {
+      @if (upcoming().page; as upcomingPageOfBookings) {
+        @if (upcomingPageOfBookings.totalCount > 0) {
+          <section class="s-stack" aria-labelledby="mb-upcoming">
+            <h2 class="s-section-title" id="mb-upcoming">Upcoming · <span class="k-num">{{ upcomingPageOfBookings.totalCount }}</span></h2>
+            <ol class="s-list s-stack-tight" aria-labelledby="mb-upcoming">
+              @for (booking of upcomingPageOfBookings.items; track booking.id) {
+                <li><ab-booking-card [booking]="booking" [href]="'/bookings/' + booking.id" (opened)="open($event)" /></li>
+              }
+            </ol>
+            <ng-container *ngTemplateOutlet="pager; context: { $implicit: upcoming(), key: 'upcomingPage', noun: 'upcoming' }" />
+          </section>
         }
       }
-    </section>
-  </div>
-</main>
+      @if (past().page; as pastPageOfBookings) {
+        @if (pastPageOfBookings.totalCount > 0) {
+          <section class="s-stack" aria-labelledby="mb-past">
+            <h2 class="s-section-title" id="mb-past">Past · <span class="k-num">{{ pastPageOfBookings.totalCount }}</span></h2>
+            <ol class="s-list s-stack-tight" aria-labelledby="mb-past">
+              @for (booking of pastPageOfBookings.items; track booking.id) {
+                <li><ab-booking-card [booking]="booking" [href]="'/bookings/' + booking.id" [past]="true" (opened)="open($event)" /></li>
+              }
+            </ol>
+            <ng-container *ngTemplateOutlet="pager; context: { $implicit: past(), key: 'pastPage', noun: 'past' }" />
+          </section>
+        }
+      }
+    }
+  </section>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html b/src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html
index a224c21..fb17a51 100644
--- a/src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html
+++ b/src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html
@@ -1,27 +1,25 @@
-<main class="s-page" id="main-not-found">
-  <div class="s-stack-loose s-measure">
-    <div class="s-stack" data-region="page-header" data-req="">
-      <header class="k-page-header" data-comp="page-header · layout · default">
-        <div class="k-page-header__row">
-          <div class="k-page-header__heading">
-            <h1 class="k-page-header__title">{{ forbidden() ? 'You don’t have access to this' : 'Not found' }}</h1>
-          </div>
+<div class="s-stack-loose s-measure">
+  <div class="s-stack" data-region="page-header" data-req="">
+    <header class="k-page-header" data-comp="page-header · layout · default">
+      <div class="k-page-header__row">
+        <div class="k-page-header__heading">
+          <h1 class="k-page-header__title">{{ forbidden() ? 'You don’t have access to this' : 'Not found' }}</h1>
         </div>
-      </header>
-    </div>
-    <div class="s-stack" data-region="message" data-req="USER-2">
-      <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="nf-title">
-        <h2 class="k-empty-state__title" id="nf-title">
-          @if (forbidden()) {
-            Only admins can open {{ asked() }}.
-          } @else {
-            There is no page at {{ asked() }}.
-          }
-        </h2>
-        <a class="k-button k-empty-state__action" routerLink="/find">
-          <span class="k-icon" data-icon="search" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m21 21-4.34-4.34" /><circle cx="11" cy="11" r="8" /></svg></span>Go to find
-        </a>
-      </section>
-    </div>
+      </div>
+    </header>
   </div>
-</main>
+  <div class="s-stack" data-region="message" data-req="USER-2">
+    <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="nf-title">
+      <h2 class="k-empty-state__title" id="nf-title">
+        @if (forbidden()) {
+          Only admins can open {{ asked() }}.
+        } @else {
+          There is no page at {{ asked() }}.
+        }
+      </h2>
+      <a class="k-button k-empty-state__action" routerLink="/find">
+        <span class="k-icon" data-icon="search" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m21 21-4.34-4.34" /><circle cx="11" cy="11" r="8" /></svg></span>Go to find
+      </a>
+    </section>
+  </div>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html b/src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html
index 1e63657..57442fa 100644
--- a/src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html
+++ b/src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html
@@ -46,86 +46,297 @@
   </table>
 </ng-template>
 
-<main class="s-page" id="main-admin-resource">
-  <div class="s-stack-loose">
-    <div class="s-stack" data-region="page-header" data-req="">
-      <header class="k-page-header" data-comp="page-header · layout · default">
-        <a class="k-link k-page-header__back" [routerLink]="loadProblem()?.status === 403 ? '/find' : '/admin/resources'"><span class="k-icon" data-icon="arrow-left" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7" /><path d="M19 12H5" /></svg></span>{{ loadProblem()?.status === 403 ? 'Back to find' : 'Back to resources' }}</a>
-        <div class="k-page-header__row">
-          <div class="k-page-header__heading">
-            <h1 class="k-page-header__title">{{ resource()?.name ?? 'Resource' }}</h1>
+<div class="s-stack-loose">
+  <div class="s-stack" data-region="page-header" data-req="">
+    <header class="k-page-header" data-comp="page-header · layout · default">
+      <a class="k-link k-page-header__back" [routerLink]="loadProblem()?.status === 403 ? '/find' : '/admin/resources'"><span class="k-icon" data-icon="arrow-left" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7" /><path d="M19 12H5" /></svg></span>{{ loadProblem()?.status === 403 ? 'Back to find' : 'Back to resources' }}</a>
+      <div class="k-page-header__row">
+        <div class="k-page-header__heading">
+          <h1 class="k-page-header__title">{{ resource()?.name ?? 'Resource' }}</h1>
+        </div>
+      </div>
+      <p class="k-page-header__meta k-num">
+        @if (resource(); as current) {
+          {{ current.type }} · {{ current.location }}{{ current.seats ? ' · ' + current.seats + ' seats' : '' }} · Times are UK time.
+        } @else {
+          Times are UK time.
+        }
+      </p>
+    </header>
+  </div>
+
+  @if (loadProblem()?.status === 404) {
+    <div class="s-stack" data-region="message" data-req="USER-2">
+      <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="rs-missing-title">
+        <h2 class="k-empty-state__title" id="rs-missing-title">{{ loadProblem()?.detail ?? 'Not found' }}</h2>
+        <a class="k-button k-empty-state__action" routerLink="/admin/resources">Back to resources</a>
+      </section>
+    </div>
+  } @else {
+    <section class="s-stack" data-region="resource-form" data-req="RES-1 RES-2" aria-labelledby="rs-details-title" [attr.aria-busy]="isLoading() ? 'true' : null">
+      <h2 class="s-section-title" id="rs-details-title">Details</h2>
+      @if (loadProblem(); as failed) {
+        <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+          <ng-container *ngTemplateOutlet="alertIcon" />
+          <div class="k-inline-alert__body">
+            @if (failed.status === 403) {
+              <p class="k-inline-alert__title">You don’t have access to this.</p>
+              <p class="k-inline-alert__text">Resource settings are for admins, and you are signed in as a member. Go back to find to book a room.</p>
+            } @else {
+              <p class="k-inline-alert__title">The resource didn’t load.</p>
+              <p class="k-inline-alert__text">The server didn’t answer. Load it again; if it fails again, quote the trace ID.</p>
+            }
+            @if (failed.traceId) {
+              <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
+            }
           </div>
+          @if (failed.status !== 403) {
+            <button type="button" class="k-button k-inline-alert__action" (click)="reload()">Load the resource again</button>
+          }
         </div>
-        <p class="k-page-header__meta k-num">
-          @if (resource(); as current) {
-            {{ current.type }} · {{ current.location }}{{ current.seats ? ' · ' + current.seats + ' seats' : '' }} · Times are UK time.
+      } @else if (resource(); as current) {
+        @if (current.retired) {
+          <div class="s-cluster">
+            <span class="k-status-tag k-status-tag--retired" data-comp="status-tag · primitive · retired"><span class="k-icon" data-icon="archive" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="5" x="2" y="3" rx="1" /><path d="M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8" /><path d="M10 12h4" /></svg></span>Retired</span>
+            <p>New bookings are refused; past bookings stay in the history.</p>
+          </div>
+        }
+        @if (saved()) {
+          <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
+            <span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span><p class="k-success-banner__text"><strong class="k-success-banner__word">Saved</strong> {{ current.name }}.</p>
+          </div>
+        }
+        @if (issues().length > 0) {
+          <div #summary class="k-error-summary" role="alert" tabindex="-1" aria-labelledby="rs-summary-title"
+            [attr.data-comp]="issues().length > 1 ? 'error-summary · pattern · many' : 'error-summary · pattern · one'">
+            <h4 class="k-error-summary__title" id="rs-summary-title">
+              <ng-container *ngTemplateOutlet="alertIcon" />
+              <span><span class="k-num">{{ issues().length }}</span> {{ issues().length === 1 ? 'field' : 'fields' }} to fix</span>
+            </h4>
+            <ul class="k-error-summary__list">
+              @for (issue of issues(); track $index) {
+                <li><a class="k-link" [href]="'#rs-' + issue.field" (click)="goTo($event, 'rs-' + issue.field)">{{ issue.message }}</a></li>
+              }
+            </ul>
+          </div>
+        }
+        @if (problem(); as failed) {
+          @if (failed.violations.length > 0) {
+            <section class="k-violation-list" aria-labelledby="rs-viol-title"
+              [attr.data-comp]="failed.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
+              <h2 class="k-violation-list__title" id="rs-viol-title"><span class="k-num">{{ failed.violations.length }}</span> {{ failed.violations.length === 1 ? 'rule stops' : 'rules stop' }} this change</h2>
+              <ul class="k-violation-list__list">
+                @for (violation of failed.violations; track $index) {
+                  <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
+                }
+              </ul>
+            </section>
           } @else {
-            Times are UK time.
+            <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: failed }" />
           }
-        </p>
-      </header>
-    </div>
-
-    @if (loadProblem()?.status === 404) {
-      <div class="s-stack" data-region="message" data-req="USER-2">
-        <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="rs-missing-title">
-          <h2 class="k-empty-state__title" id="rs-missing-title">{{ loadProblem()?.detail ?? 'Not found' }}</h2>
-          <a class="k-button k-empty-state__action" routerLink="/admin/resources">Back to resources</a>
-        </section>
-      </div>
-    } @else {
-      <section class="s-stack" data-region="resource-form" data-req="RES-1 RES-2" aria-labelledby="rs-details-title" [attr.aria-busy]="isLoading() ? 'true' : null">
-        <h2 class="s-section-title" id="rs-details-title">Details</h2>
-        @if (loadProblem(); as failed) {
-          <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-            <ng-container *ngTemplateOutlet="alertIcon" />
-            <div class="k-inline-alert__body">
-              @if (failed.status === 403) {
-                <p class="k-inline-alert__title">You don’t have access to this.</p>
-                <p class="k-inline-alert__text">Resource settings are for admins, and you are signed in as a member. Go back to find to book a room.</p>
-              } @else {
-                <p class="k-inline-alert__title">The resource didn’t load.</p>
-                <p class="k-inline-alert__text">The server didn’t answer. Load it again; if it fails again, quote the trace ID.</p>
+        }
+        <form class="s-stack" id="rs-details" [formGroup]="form" (ngSubmit)="submitSave()" novalidate>
+          <div class="s-columns-3">
+            @let nameIssue = issueOf('name');
+            <div class="k-field" [attr.data-comp]="nameIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+              <label class="k-field__label" for="rs-name">Name</label>
+              <input class="k-text-field" id="rs-name" name="name" type="text" formControlName="name" autocomplete="off"
+                [attr.aria-invalid]="nameIssue ? 'true' : null" [attr.aria-describedby]="nameIssue ? 'rs-name-error' : null"
+                [attr.data-comp]="nameIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
+              @if (nameIssue) {
+                <p class="k-field__error" id="rs-name-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ nameIssue.message }}</p>
               }
-              @if (failed.traceId) {
-                <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
+            </div>
+            @let locationIssue = issueOf('location');
+            <div class="k-field" [attr.data-comp]="locationIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+              <label class="k-field__label" for="rs-location">Location</label>
+              <input class="k-text-field" id="rs-location" name="location" type="text" formControlName="location" autocomplete="off"
+                [attr.aria-invalid]="locationIssue ? 'true' : null" [attr.aria-describedby]="locationIssue ? 'rs-location-error' : null"
+                [attr.data-comp]="locationIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
+              @if (locationIssue) {
+                <p class="k-field__error" id="rs-location-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ locationIssue.message }}</p>
               }
             </div>
-            @if (failed.status !== 403) {
-              <button type="button" class="k-button k-inline-alert__action" (click)="reload()">Load the resource again</button>
-            }
+            <div class="k-field" data-comp="field · pattern · default">
+              <label class="k-field__label" for="rs-description">Description</label>
+              <input class="k-text-field" id="rs-description" name="description" type="text" formControlName="description" autocomplete="off" data-comp="text-field · primitive · default">
+            </div>
           </div>
-        } @else if (resource(); as current) {
-          @if (current.retired) {
-            <div class="s-cluster">
-              <span class="k-status-tag k-status-tag--retired" data-comp="status-tag · primitive · retired"><span class="k-icon" data-icon="archive" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="5" x="2" y="3" rx="1" /><path d="M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8" /><path d="M10 12h4" /></svg></span>Retired</span>
-              <p>New bookings are refused; past bookings stay in the history.</p>
+          <div class="s-columns-3">
+            @let seatsIssue = issueOf('seats');
+            <div class="k-field" [attr.data-comp]="seatsIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+              <label class="k-field__label" for="rs-seats">Seats</label>
+              <input class="k-number-field" id="rs-seats" name="seats" type="number" inputmode="numeric" min="1" step="1" formControlName="seats"
+                [attr.aria-invalid]="seatsIssue ? 'true' : null" [attr.aria-describedby]="seatsIssue ? 'rs-seats-hint rs-seats-error' : 'rs-seats-hint'"
+                [attr.data-comp]="seatsIssue ? 'number-field · primitive · invalid' : 'number-field · primitive · default'">
+              <p class="k-field__hint" id="rs-seats-hint">Members can book for up to {{ current.seats }} people</p>
+              @if (seatsIssue) {
+                <p class="k-field__error" id="rs-seats-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ seatsIssue.message }}</p>
+              }
             </div>
-          }
-          @if (saved()) {
+            @if (current.type === 'Room') {
+              <div class="k-field" role="group" aria-labelledby="rs-features-label" data-comp="field · pattern · default" formGroupName="features">
+                <p class="k-field__label" id="rs-features-label">Features</p>
+                <div class="s-cluster">
+                  @for (feature of roomFeatures; track feature.value) {
+                    <label class="k-checkbox" data-comp="checkbox · primitive · default">
+                      <span class="k-checkbox__control"><input class="k-checkbox__input" type="checkbox" name="features" [formControlName]="feature.value"><ng-container *ngTemplateOutlet="checkIcon" /></span>
+                      <span class="k-checkbox__label">{{ feature.label }}</span>
+                    </label>
+                  }
+                </div>
+              </div>
+            }
+            @if (current.type === 'Car') {
+              <div class="k-field" data-comp="field · pattern · default">
+                <label class="k-field__label" for="rs-plate">Plate</label>
+                <input class="k-text-field" id="rs-plate" name="plate" type="text" formControlName="plate" autocomplete="off" data-comp="text-field · primitive · default">
+              </div>
+            }
+          </div>
+          <div class="s-cluster">
+            <button type="submit" class="k-button" [disabled]="save.busy()" [attr.aria-busy]="save.busy() ? 'true' : null"
+              [attr.data-comp]="save.busy() ? 'button · primitive · busy' : 'button · primitive · default'">
+              @if (save.busy()) {
+                <ng-container *ngTemplateOutlet="spinnerIcon" />Saving resource…
+              } @else {
+                Save resource
+              }
+            </button>
+            @if (!current.retired) {
+              <button type="button" class="k-button" data-comp="button · primitive · default" [disabled]="retireStep() !== 'none'" (click)="startRetiring()">Retire {{ current.name }}</button>
+            }
+          </div>
+        </form>
+      } @else {
+        <div class="k-skeleton" data-comp="skeleton · primitive · default">
+          <span class="k-skeleton__label">Loading the resource</span>
+          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        </div>
+      }
+    </section>
+
+    @if (resource(); as current) {
+      @if (retireStep() !== 'none') {
+        <section class="s-stack" data-region="retire" data-req="RES-2" aria-labelledby="rs-retire-title" [attr.aria-busy]="retireStep() === 'preview' && !future() && !futureProblem() ? 'true' : null">
+          <h2 class="s-section-title" id="rs-retire-title">Retire {{ current.name }}</h2>
+
+          @if (retireStep() === 'done') {
             <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
-              <span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span><p class="k-success-banner__text"><strong class="k-success-banner__word">Saved</strong> {{ current.name }}.</p>
+              <span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span><p class="k-success-banner__text"><strong class="k-success-banner__word">Retired</strong> {{ current.name }}. New bookings are refused; its history stays.</p>
+              <a class="k-link k-success-banner__link" routerLink="/activity" [queryParams]="{ resourceId: current.id }">See every change to {{ current.name }}</a>
             </div>
-          }
-          @if (issues().length > 0) {
-            <div #summary class="k-error-summary" role="alert" tabindex="-1" aria-labelledby="rs-summary-title"
-              [attr.data-comp]="issues().length > 1 ? 'error-summary · pattern · many' : 'error-summary · pattern · one'">
-              <h4 class="k-error-summary__title" id="rs-summary-title">
-                <ng-container *ngTemplateOutlet="alertIcon" />
-                <span><span class="k-num">{{ issues().length }}</span> {{ issues().length === 1 ? 'field' : 'fields' }} to fix</span>
-              </h4>
-              <ul class="k-error-summary__list">
-                @for (issue of issues(); track $index) {
-                  <li><a class="k-link" [href]="'#rs-' + issue.field" (click)="goTo($event, 'rs-' + issue.field)">{{ issue.message }}</a></li>
+            @if (retiredAffected().length > 0) {
+              <section class="k-impact-list" data-comp="impact-list · pattern · some" aria-labelledby="rs-impact-retired">
+                <h3 class="k-impact-list__title" id="rs-impact-retired"><span class="k-num">{{ retiredAffected().length }}</span> future {{ retiredAffected().length === 1 ? 'booking' : 'bookings' }} affected</h3>
+                <p class="k-impact-list__lede">They are still booked. Cancel each one from its booking.</p>
+                <ng-container *ngTemplateOutlet="impactRows; context: { $implicit: retiredAffected() }" />
+              </section>
+            }
+          } @else if (futureProblem(); as failed) {
+            <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+              <ng-container *ngTemplateOutlet="alertIcon" />
+              <div class="k-inline-alert__body">
+                <p class="k-inline-alert__title">The future bookings didn’t load.</p>
+                @if (failed.status === 0 || failed.status >= 500) {
+                  <p class="k-inline-alert__text">The server didn’t answer. Try again; if it fails again, quote the trace ID.</p>
+                } @else if (failed.status === 404) {
+                  <p class="k-inline-alert__text">Not found</p>
+                } @else if (failed.detail) {
+                  <p class="k-inline-alert__text">{{ failed.detail }}</p>
                 }
-              </ul>
+                @if (failed.traceId) {
+                  <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
+                }
+              </div>
+              <button type="button" class="k-button k-inline-alert__action" (click)="loadFuture()">Try again</button>
             </div>
+          } @else if (future(); as bookings) {
+            @if (bookings.totalCount > 0) {
+              <section class="k-impact-list" data-comp="impact-list · pattern · some" aria-labelledby="rs-impact-retire">
+                <h3 class="k-impact-list__title" id="rs-impact-retire"><span class="k-num">{{ bookings.totalCount }}</span> future {{ bookings.totalCount === 1 ? 'booking' : 'bookings' }} on {{ current.name }}</h3>
+                <p class="k-impact-list__lede">Retiring {{ current.name }} affects these. They stay booked until you cancel them.</p>
+                <ng-container *ngTemplateOutlet="impactRows; context: { $implicit: bookings.items }" />
+              </section>
+            } @else {
+              <section class="k-impact-list" data-comp="impact-list · pattern · empty" aria-labelledby="rs-impact-retire">
+                <h3 class="k-impact-list__title" id="rs-impact-retire"><span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span><span class="k-num">0</span> future bookings affected</h3>
+                <p class="k-impact-list__lede">Nothing booked would break. The change applies to new bookings.</p>
+              </section>
+            }
+          } @else {
+            <div class="k-skeleton" data-comp="skeleton · primitive · default">
+              <span class="k-skeleton__label">Loading the future bookings</span>
+              <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+              <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+            </div>
+          }
+
+          <!-- Retire stays reachable when the list did not load (F3/11, David 2026-11-18); the dialog then gives no count. -->
+          @if (retireStep() !== 'done' && (future() || futureProblem())) {
+            @let futureCount = future()?.totalCount ?? 0;
+            @if (retireStep() === 'preview') {
+              <div class="s-cluster">
+                <button type="button" class="k-button" data-comp="button · primitive · default" (click)="askForReason()">Retire {{ current.name }}</button>
+              </div>
+            } @else {
+              <dialog class="k-confirm-dialog" open aria-labelledby="rs-dlg-title" aria-describedby="rs-dlg-body"
+                [attr.data-comp]="retirement.busy() ? 'confirm-dialog · pattern · busy' : 'confirm-dialog · pattern · reason-required'">
+                <h2 class="k-confirm-dialog__title" id="rs-dlg-title">Retire {{ current.name }}?</h2>
+                <p class="k-confirm-dialog__body k-num" id="rs-dlg-body">New bookings on {{ current.name }} are refused; its history stays.{{ futureCount > 0 ? ' Its ' + futureCount + ' future bookings stay booked until you cancel them.' : '' }}</p>
+                <div class="k-field">
+                  <label class="k-field__label" for="rs-dlg-reason">Reason (required)</label>
+                  <textarea #reasonField class="k-textarea" id="rs-dlg-reason" name="reason" rows="3" required [formControl]="reason"
+                    [attr.aria-invalid]="reasonIssue() ? 'true' : null"
+                    [attr.aria-describedby]="reasonIssue() ? 'rs-dlg-hint rs-dlg-reason-error' : 'rs-dlg-hint'"></textarea>
+                  <p class="k-field__hint" id="rs-dlg-hint">The activity log shows this reason.</p>
+                  @if (reasonIssue(); as issue) {
+                    <p class="k-field__error" id="rs-dlg-reason-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ issue.message }}</p>
+                  }
+                </div>
+                @if (retireProblem(); as failed) {
+                  <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: failed }" />
+                }
+                <div class="k-confirm-dialog__actions">
+                  <button type="button" class="k-button k-button--danger" [disabled]="retirement.busy()"
+                    [attr.aria-busy]="retirement.busy() ? 'true' : null" (click)="confirmRetirement()">
+                    @if (retirement.busy()) {
+                      <ng-container *ngTemplateOutlet="spinnerIcon" />Retiring…
+                    } @else {
+                      Retire {{ current.name }}
+                    }
+                  </button>
+                  <button type="button" class="k-button" [disabled]="retirement.busy()" (click)="keepResource()">Keep {{ current.name }}</button>
+                </div>
+              </dialog>
+            }
+          }
+        </section>
+      }
+
+      <section class="s-stack" data-region="block" data-req="RES-5 UX-1" aria-labelledby="rs-block-title">
+        <h2 class="s-section-title" id="rs-block-title">Block {{ current.name }} for maintenance</h2>
+        @if (blockDone(); as made) {
+          <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
+            <ng-container *ngTemplateOutlet="checkIcon" /><p class="k-success-banner__text"><strong class="k-success-banner__word">Blocked</strong> {{ current.name }} from <span class="k-num">{{ formatDateTime(made.block.start) }}</span> to <span class="k-num">{{ formatDateTime(made.block.end) }}</span>.{{ made.clashingBookings.length > 0 ? ' ' + made.clashingBookings.length + (made.clashingBookings.length === 1 ? ' booking was' : ' bookings were') + ' cancelled with the block’s reason.' : '' }}</p>
+          </div>
+          @if (made.clashingBookings.length > 0) {
+            <section class="k-impact-list" data-comp="impact-list · pattern · some" aria-labelledby="rs-impact-blocked">
+              <h3 class="k-impact-list__title" id="rs-impact-blocked"><span class="k-num">{{ made.clashingBookings.length }}</span> {{ made.clashingBookings.length === 1 ? 'booking' : 'bookings' }} cancelled</h3>
+              <ng-container *ngTemplateOutlet="impactRows; context: { $implicit: made.clashingBookings }" />
+            </section>
           }
-          @if (problem(); as failed) {
+        }
+        <form class="s-stack" id="rs-block" novalidate (submit)="submitBlock($event)">
+          <p id="rs-block-intro">Bookings the block clashes with are listed first. Nothing is cancelled until you confirm; then they are cancelled with your reason.</p>
+          @if (blockProblem(); as failed) {
             @if (failed.violations.length > 0) {
-              <section class="k-violation-list" aria-labelledby="rs-viol-title"
+              <section class="k-violation-list" aria-labelledby="rs-block-viol"
                 [attr.data-comp]="failed.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
-                <h2 class="k-violation-list__title" id="rs-viol-title"><span class="k-num">{{ failed.violations.length }}</span> {{ failed.violations.length === 1 ? 'rule stops' : 'rules stop' }} this change</h2>
+                <h3 class="k-violation-list__title" id="rs-block-viol"><span class="k-num">{{ failed.violations.length }}</span> {{ failed.violations.length === 1 ? 'rule stops' : 'rules stop' }} this block</h3>
                 <ul class="k-violation-list__list">
                   @for (violation of failed.violations; track $index) {
                     <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
@@ -136,303 +347,90 @@
               <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: failed }" />
             }
           }
-          <form class="s-stack" id="rs-details" [formGroup]="form" (ngSubmit)="submitSave()" novalidate>
-            <div class="s-columns-3">
-              @let nameIssue = issueOf('name');
-              <div class="k-field" [attr.data-comp]="nameIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-                <label class="k-field__label" for="rs-name">Name</label>
-                <input class="k-text-field" id="rs-name" name="name" type="text" formControlName="name" autocomplete="off"
-                  [attr.aria-invalid]="nameIssue ? 'true' : null" [attr.aria-describedby]="nameIssue ? 'rs-name-error' : null"
-                  [attr.data-comp]="nameIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
-                @if (nameIssue) {
-                  <p class="k-field__error" id="rs-name-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ nameIssue.message }}</p>
+          <div class="s-measure">
+            <div class="s-columns">
+              <div class="k-field" [attr.data-comp]="blockFromDate.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
+                <label class="k-field__label" for="rs-block-from-date">From date</label>
+                <ab-date-field inputId="rs-block-from-date" name="fromDate" [value]="blockFromDate.value()" [today]="today" [invalid]="blockFromDate.error() !== null"
+                  [describedBy]="blockFromDate.error() ? 'rs-block-from-date-error' : null" data-comp="date-field · primitive · default"
+                  (valueChange)="blockFromDate.accept($event)" (errorChange)="blockFromDate.fail($event)" />
+                @if (blockFromDate.error(); as words) {
+                  <p class="k-field__error" id="rs-block-from-date-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
                 }
               </div>
-              @let locationIssue = issueOf('location');
-              <div class="k-field" [attr.data-comp]="locationIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-                <label class="k-field__label" for="rs-location">Location</label>
-                <input class="k-text-field" id="rs-location" name="location" type="text" formControlName="location" autocomplete="off"
-                  [attr.aria-invalid]="locationIssue ? 'true' : null" [attr.aria-describedby]="locationIssue ? 'rs-location-error' : null"
-                  [attr.data-comp]="locationIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
-                @if (locationIssue) {
-                  <p class="k-field__error" id="rs-location-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ locationIssue.message }}</p>
+              <div class="k-field" [attr.data-comp]="blockFromTime.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
+                <label class="k-field__label" for="rs-block-from-time">From time</label>
+                <ab-time-field inputId="rs-block-from-time" name="fromTime" [value]="blockFromTime.value()" [invalid]="blockFromTime.error() !== null"
+                  [describedBy]="blockFromTime.error() ? 'rs-block-from-time-error' : null" data-comp="time-field · primitive · default"
+                  (valueChange)="blockFromTime.accept($event)" (errorChange)="blockFromTime.fail($event)" />
+                @if (blockFromTime.error(); as words) {
+                  <p class="k-field__error" id="rs-block-from-time-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
                 }
               </div>
-              <div class="k-field" data-comp="field · pattern · default">
-                <label class="k-field__label" for="rs-description">Description</label>
-                <input class="k-text-field" id="rs-description" name="description" type="text" formControlName="description" autocomplete="off" data-comp="text-field · primitive · default">
+              <div class="k-field" [attr.data-comp]="blockToDate.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
+                <label class="k-field__label" for="rs-block-to-date">To date</label>
+                <ab-date-field inputId="rs-block-to-date" name="toDate" [value]="blockToDate.value()" [today]="today" [invalid]="blockToDate.error() !== null"
+                  [describedBy]="blockToDate.error() ? 'rs-block-to-date-error' : null" data-comp="date-field · primitive · default"
+                  (valueChange)="blockToDate.accept($event)" (errorChange)="blockToDate.fail($event)" />
+                @if (blockToDate.error(); as words) {
+                  <p class="k-field__error" id="rs-block-to-date-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
+                }
               </div>
-            </div>
-            <div class="s-columns-3">
-              @let seatsIssue = issueOf('seats');
-              <div class="k-field" [attr.data-comp]="seatsIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-                <label class="k-field__label" for="rs-seats">Seats</label>
-                <input class="k-number-field" id="rs-seats" name="seats" type="number" inputmode="numeric" min="1" step="1" formControlName="seats"
-                  [attr.aria-invalid]="seatsIssue ? 'true' : null" [attr.aria-describedby]="seatsIssue ? 'rs-seats-hint rs-seats-error' : 'rs-seats-hint'"
-                  [attr.data-comp]="seatsIssue ? 'number-field · primitive · invalid' : 'number-field · primitive · default'">
-                <p class="k-field__hint" id="rs-seats-hint">Members can book for up to {{ current.seats }} people</p>
-                @if (seatsIssue) {
-                  <p class="k-field__error" id="rs-seats-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ seatsIssue.message }}</p>
+              <div class="k-field" [attr.data-comp]="blockToTime.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
+                <label class="k-field__label" for="rs-block-to-time">To time</label>
+                <ab-time-field inputId="rs-block-to-time" name="toTime" [value]="blockToTime.value()" [invalid]="blockToTime.error() !== null"
+                  [describedBy]="blockToTime.error() ? 'rs-block-to-time-error' : null" data-comp="time-field · primitive · default"
+                  (valueChange)="blockToTime.accept($event)" (errorChange)="blockToTime.fail($event)" />
+                @if (blockToTime.error(); as words) {
+                  <p class="k-field__error" id="rs-block-to-time-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
                 }
               </div>
-              @if (current.type === 'Room') {
-                <div class="k-field" role="group" aria-labelledby="rs-features-label" data-comp="field · pattern · default" formGroupName="features">
-                  <p class="k-field__label" id="rs-features-label">Features</p>
-                  <div class="s-cluster">
-                    @for (feature of roomFeatures; track feature.value) {
-                      <label class="k-checkbox" data-comp="checkbox · primitive · default">
-                        <span class="k-checkbox__control"><input class="k-checkbox__input" type="checkbox" name="features" [formControlName]="feature.value"><ng-container *ngTemplateOutlet="checkIcon" /></span>
-                        <span class="k-checkbox__label">{{ feature.label }}</span>
-                      </label>
-                    }
-                  </div>
-                </div>
-              }
-              @if (current.type === 'Car') {
-                <div class="k-field" data-comp="field · pattern · default">
-                  <label class="k-field__label" for="rs-plate">Plate</label>
-                  <input class="k-text-field" id="rs-plate" name="plate" type="text" formControlName="plate" autocomplete="off" data-comp="text-field · primitive · default">
-                </div>
+            </div>
+          </div>
+          <div class="s-measure">
+            <div class="k-field" [attr.data-comp]="blockReasonError() ? 'field · pattern · invalid' : 'field · pattern · default'">
+              <label class="k-field__label" for="rs-block-reason">Reason (required)</label>
+              <textarea class="k-textarea" id="rs-block-reason" name="reason" rows="3" required [value]="blockReason()"
+                [attr.aria-invalid]="blockReasonError() ? 'true' : null"
+                [attr.aria-describedby]="blockReasonError() ? 'rs-block-intro rs-block-reason-error' : 'rs-block-intro'"
+                [attr.data-comp]="blockReasonError() ? 'textarea · primitive · invalid' : 'textarea · primitive · default'"
+                (input)="typeBlockReason($event)"></textarea>
+              @if (blockReasonError(); as words) {
+                <p class="k-field__error" id="rs-block-reason-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
               }
             </div>
+          </div>
+          @if (blockStep() === 'preview') {
+            <section class="k-impact-list" data-comp="impact-list · pattern · some" aria-labelledby="rs-impact-block">
+              <h3 class="k-impact-list__title" id="rs-impact-block"><span class="k-num">{{ blockClashes().length }}</span> {{ blockClashes().length === 1 ? 'booking clashes' : 'bookings clash' }} with this block</h3>
+              <p class="k-impact-list__lede k-num">{{ blockClashDetail() }}</p>
+              <ng-container *ngTemplateOutlet="impactRows; context: { $implicit: blockClashes() }" />
+            </section>
             <div class="s-cluster">
-              <button type="submit" class="k-button" [disabled]="save.busy()" [attr.aria-busy]="save.busy() ? 'true' : null"
-                [attr.data-comp]="save.busy() ? 'button · primitive · busy' : 'button · primitive · default'">
-                @if (save.busy()) {
-                  <ng-container *ngTemplateOutlet="spinnerIcon" />Saving resource…
+              <button type="button" class="k-button" [disabled]="blocking()" [attr.aria-busy]="blocking() ? 'true' : null"
+                [attr.data-comp]="blocking() ? 'button · primitive · busy' : 'button · primitive · default'" (click)="confirmBlock()">
+                @if (blocking()) {
+                  <ng-container *ngTemplateOutlet="spinnerIcon" />Blocking…
                 } @else {
-                  Save resource
+                  Block {{ current.name }} and cancel {{ blockClashes().length }} {{ blockClashes().length === 1 ? 'booking' : 'bookings' }}
                 }
               </button>
-              @if (!current.retired) {
-                <button type="button" class="k-button" data-comp="button · primitive · default" [disabled]="retireStep() !== 'none'" (click)="startRetiring()">Retire {{ current.name }}</button>
-              }
+              <button type="button" class="k-button" data-comp="button · primitive · default" [disabled]="blocking()" (click)="changeBlock()">Change the block</button>
             </div>
-          </form>
-        } @else {
-          <div class="k-skeleton" data-comp="skeleton · primitive · default">
-            <span class="k-skeleton__label">Loading the resource</span>
-            <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-            <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-            <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-            <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          </div>
-        }
-      </section>
-
-      @if (resource(); as current) {
-        @if (retireStep() !== 'none') {
-          <section class="s-stack" data-region="retire" data-req="RES-2" aria-labelledby="rs-retire-title" [attr.aria-busy]="retireStep() === 'preview' && !future() && !futureProblem() ? 'true' : null">
-            <h2 class="s-section-title" id="rs-retire-title">Retire {{ current.name }}</h2>
-
-            @if (retireStep() === 'done') {
-              <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
-                <span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span><p class="k-success-banner__text"><strong class="k-success-banner__word">Retired</strong> {{ current.name }}. New bookings are refused; its history stays.</p>
-                <a class="k-link k-success-banner__link" routerLink="/activity" [queryParams]="{ resourceId: current.id }">See every change to {{ current.name }}</a>
-              </div>
-              @if (retiredAffected().length > 0) {
-                <section class="k-impact-list" data-comp="impact-list · pattern · some" aria-labelledby="rs-impact-retired">
-                  <h3 class="k-impact-list__title" id="rs-impact-retired"><span class="k-num">{{ retiredAffected().length }}</span> future {{ retiredAffected().length === 1 ? 'booking' : 'bookings' }} affected</h3>
-                  <p class="k-impact-list__lede">They are still booked. Cancel each one from its booking.</p>
-                  <ng-container *ngTemplateOutlet="impactRows; context: { $implicit: retiredAffected() }" />
-                </section>
-              }
-            } @else if (futureProblem(); as failed) {
-              <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-                <ng-container *ngTemplateOutlet="alertIcon" />
-                <div class="k-inline-alert__body">
-                  <p class="k-inline-alert__title">The future bookings didn’t load.</p>
-                  @if (failed.status === 0 || failed.status >= 500) {
-                    <p class="k-inline-alert__text">The server didn’t answer. Try again; if it fails again, quote the trace ID.</p>
-                  } @else if (failed.status === 404) {
-                    <p class="k-inline-alert__text">Not found</p>
-                  } @else if (failed.detail) {
-                    <p class="k-inline-alert__text">{{ failed.detail }}</p>
-                  }
-                  @if (failed.traceId) {
-                    <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
-                  }
-                </div>
-                <button type="button" class="k-button k-inline-alert__action" (click)="loadFuture()">Try again</button>
-              </div>
-            } @else if (future(); as bookings) {
-              @if (bookings.totalCount > 0) {
-                <section class="k-impact-list" data-comp="impact-list · pattern · some" aria-labelledby="rs-impact-retire">
-                  <h3 class="k-impact-list__title" id="rs-impact-retire"><span class="k-num">{{ bookings.totalCount }}</span> future {{ bookings.totalCount === 1 ? 'booking' : 'bookings' }} on {{ current.name }}</h3>
-                  <p class="k-impact-list__lede">Retiring {{ current.name }} affects these. They stay booked until you cancel them.</p>
-                  <ng-container *ngTemplateOutlet="impactRows; context: { $implicit: bookings.items }" />
-                </section>
-              } @else {
-                <section class="k-impact-list" data-comp="impact-list · pattern · empty" aria-labelledby="rs-impact-retire">
-                  <h3 class="k-impact-list__title" id="rs-impact-retire"><span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span><span class="k-num">0</span> future bookings affected</h3>
-                  <p class="k-impact-list__lede">Nothing booked would break. The change applies to new bookings.</p>
-                </section>
-              }
-            } @else {
-              <div class="k-skeleton" data-comp="skeleton · primitive · default">
-                <span class="k-skeleton__label">Loading the future bookings</span>
-                <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-                <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-              </div>
-            }
-
-            <!-- Retire stays reachable when the list did not load (F3/11, David 2026-11-18); the dialog then gives no count. -->
-            @if (retireStep() !== 'done' && (future() || futureProblem())) {
-              @let futureCount = future()?.totalCount ?? 0;
-              @if (retireStep() === 'preview') {
-                <div class="s-cluster">
-                  <button type="button" class="k-button" data-comp="button · primitive · default" (click)="askForReason()">Retire {{ current.name }}</button>
-                </div>
-              } @else {
-                <dialog class="k-confirm-dialog" open aria-labelledby="rs-dlg-title" aria-describedby="rs-dlg-body"
-                  [attr.data-comp]="retirement.busy() ? 'confirm-dialog · pattern · busy' : 'confirm-dialog · pattern · reason-required'">
-                  <h2 class="k-confirm-dialog__title" id="rs-dlg-title">Retire {{ current.name }}?</h2>
-                  <p class="k-confirm-dialog__body k-num" id="rs-dlg-body">New bookings on {{ current.name }} are refused; its history stays.{{ futureCount > 0 ? ' Its ' + futureCount + ' future bookings stay booked until you cancel them.' : '' }}</p>
-                  <div class="k-field">
-                    <label class="k-field__label" for="rs-dlg-reason">Reason (required)</label>
-                    <textarea #reasonField class="k-textarea" id="rs-dlg-reason" name="reason" rows="3" required [formControl]="reason"
-                      [attr.aria-invalid]="reasonIssue() ? 'true' : null"
-                      [attr.aria-describedby]="reasonIssue() ? 'rs-dlg-hint rs-dlg-reason-error' : 'rs-dlg-hint'"></textarea>
-                    <p class="k-field__hint" id="rs-dlg-hint">The activity log shows this reason.</p>
-                    @if (reasonIssue(); as issue) {
-                      <p class="k-field__error" id="rs-dlg-reason-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ issue.message }}</p>
-                    }
-                  </div>
-                  @if (retireProblem(); as failed) {
-                    <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: failed }" />
-                  }
-                  <div class="k-confirm-dialog__actions">
-                    <button type="button" class="k-button k-button--danger" [disabled]="retirement.busy()"
-                      [attr.aria-busy]="retirement.busy() ? 'true' : null" (click)="confirmRetirement()">
-                      @if (retirement.busy()) {
-                        <ng-container *ngTemplateOutlet="spinnerIcon" />Retiring…
-                      } @else {
-                        Retire {{ current.name }}
-                      }
-                    </button>
-                    <button type="button" class="k-button" [disabled]="retirement.busy()" (click)="keepResource()">Keep {{ current.name }}</button>
-                  </div>
-                </dialog>
-              }
-            }
-          </section>
-        }
-
-        <section class="s-stack" data-region="block" data-req="RES-5 UX-1" aria-labelledby="rs-block-title">
-          <h2 class="s-section-title" id="rs-block-title">Block {{ current.name }} for maintenance</h2>
-          @if (blockDone(); as made) {
-            <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
-              <ng-container *ngTemplateOutlet="checkIcon" /><p class="k-success-banner__text"><strong class="k-success-banner__word">Blocked</strong> {{ current.name }} from <span class="k-num">{{ formatDateTime(made.block.start) }}</span> to <span class="k-num">{{ formatDateTime(made.block.end) }}</span>.{{ made.clashingBookings.length > 0 ? ' ' + made.clashingBookings.length + (made.clashingBookings.length === 1 ? ' booking was' : ' bookings were') + ' cancelled with the block’s reason.' : '' }}</p>
-            </div>
-            @if (made.clashingBookings.length > 0) {
-              <section class="k-impact-list" data-comp="impact-list · pattern · some" aria-labelledby="rs-impact-blocked">
-                <h3 class="k-impact-list__title" id="rs-impact-blocked"><span class="k-num">{{ made.clashingBookings.length }}</span> {{ made.clashingBookings.length === 1 ? 'booking' : 'bookings' }} cancelled</h3>
-                <ng-container *ngTemplateOutlet="impactRows; context: { $implicit: made.clashingBookings }" />
-              </section>
-            }
-          }
-          <form class="s-stack" id="rs-block" novalidate (submit)="submitBlock($event)">
-            <p id="rs-block-intro">Bookings the block clashes with are listed first. Nothing is cancelled until you confirm; then they are cancelled with your reason.</p>
-            @if (blockProblem(); as failed) {
-              @if (failed.violations.length > 0) {
-                <section class="k-violation-list" aria-labelledby="rs-block-viol"
-                  [attr.data-comp]="failed.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
-                  <h3 class="k-violation-list__title" id="rs-block-viol"><span class="k-num">{{ failed.violations.length }}</span> {{ failed.violations.length === 1 ? 'rule stops' : 'rules stop' }} this block</h3>
-                  <ul class="k-violation-list__list">
-                    @for (violation of failed.violations; track $index) {
-                      <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
-                    }
-                  </ul>
-                </section>
-              } @else {
-                <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: failed }" />
-              }
-            }
-            <div class="s-measure">
-              <div class="s-columns">
-                <div class="k-field" [attr.data-comp]="blockFromDate.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                  <label class="k-field__label" for="rs-block-from-date">From date</label>
-                  <ab-date-field inputId="rs-block-from-date" name="fromDate" [value]="blockFromDate.value()" [today]="today" [invalid]="blockFromDate.error() !== null"
-                    [describedBy]="blockFromDate.error() ? 'rs-block-from-date-error' : null" data-comp="date-field · primitive · default"
-                    (valueChange)="blockFromDate.accept($event)" (errorChange)="blockFromDate.fail($event)" />
-                  @if (blockFromDate.error(); as words) {
-                    <p class="k-field__error" id="rs-block-from-date-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
-                  }
-                </div>
-                <div class="k-field" [attr.data-comp]="blockFromTime.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                  <label class="k-field__label" for="rs-block-from-time">From time</label>
-                  <ab-time-field inputId="rs-block-from-time" name="fromTime" [value]="blockFromTime.value()" [invalid]="blockFromTime.error() !== null"
-                    [describedBy]="blockFromTime.error() ? 'rs-block-from-time-error' : null" data-comp="time-field · primitive · default"
-                    (valueChange)="blockFromTime.accept($event)" (errorChange)="blockFromTime.fail($event)" />
-                  @if (blockFromTime.error(); as words) {
-                    <p class="k-field__error" id="rs-block-from-time-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
-                  }
-                </div>
-                <div class="k-field" [attr.data-comp]="blockToDate.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                  <label class="k-field__label" for="rs-block-to-date">To date</label>
-                  <ab-date-field inputId="rs-block-to-date" name="toDate" [value]="blockToDate.value()" [today]="today" [invalid]="blockToDate.error() !== null"
-                    [describedBy]="blockToDate.error() ? 'rs-block-to-date-error' : null" data-comp="date-field · primitive · default"
-                    (valueChange)="blockToDate.accept($event)" (errorChange)="blockToDate.fail($event)" />
-                  @if (blockToDate.error(); as words) {
-                    <p class="k-field__error" id="rs-block-to-date-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
-                  }
-                </div>
-                <div class="k-field" [attr.data-comp]="blockToTime.error() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                  <label class="k-field__label" for="rs-block-to-time">To time</label>
-                  <ab-time-field inputId="rs-block-to-time" name="toTime" [value]="blockToTime.value()" [invalid]="blockToTime.error() !== null"
-                    [describedBy]="blockToTime.error() ? 'rs-block-to-time-error' : null" data-comp="time-field · primitive · default"
-                    (valueChange)="blockToTime.accept($event)" (errorChange)="blockToTime.fail($event)" />
-                  @if (blockToTime.error(); as words) {
-                    <p class="k-field__error" id="rs-block-to-time-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
-                  }
-                </div>
-              </div>
-            </div>
-            <div class="s-measure">
-              <div class="k-field" [attr.data-comp]="blockReasonError() ? 'field · pattern · invalid' : 'field · pattern · default'">
-                <label class="k-field__label" for="rs-block-reason">Reason (required)</label>
-                <textarea class="k-textarea" id="rs-block-reason" name="reason" rows="3" required [value]="blockReason()"
-                  [attr.aria-invalid]="blockReasonError() ? 'true' : null"
-                  [attr.aria-describedby]="blockReasonError() ? 'rs-block-intro rs-block-reason-error' : 'rs-block-intro'"
-                  [attr.data-comp]="blockReasonError() ? 'textarea · primitive · invalid' : 'textarea · primitive · default'"
-                  (input)="typeBlockReason($event)"></textarea>
-                @if (blockReasonError(); as words) {
-                  <p class="k-field__error" id="rs-block-reason-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
+          } @else {
+            <div class="s-cluster">
+              <button type="submit" class="k-button" [disabled]="blocking()" [attr.aria-busy]="blocking() ? 'true' : null"
+                [attr.data-comp]="blocking() ? 'button · primitive · busy' : 'button · primitive · default'">
+                @if (blocking()) {
+                  <ng-container *ngTemplateOutlet="spinnerIcon" />Blocking…
+                } @else {
+                  Block {{ current.name }}
                 }
-              </div>
+              </button>
             </div>
-            @if (blockStep() === 'preview') {
-              <section class="k-impact-list" data-comp="impact-list · pattern · some" aria-labelledby="rs-impact-block">
-                <h3 class="k-impact-list__title" id="rs-impact-block"><span class="k-num">{{ blockClashes().length }}</span> {{ blockClashes().length === 1 ? 'booking clashes' : 'bookings clash' }} with this block</h3>
-                <p class="k-impact-list__lede k-num">{{ blockClashDetail() }}</p>
-                <ng-container *ngTemplateOutlet="impactRows; context: { $implicit: blockClashes() }" />
-              </section>
-              <div class="s-cluster">
-                <button type="button" class="k-button" [disabled]="blocking()" [attr.aria-busy]="blocking() ? 'true' : null"
-                  [attr.data-comp]="blocking() ? 'button · primitive · busy' : 'button · primitive · default'" (click)="confirmBlock()">
-                  @if (blocking()) {
-                    <ng-container *ngTemplateOutlet="spinnerIcon" />Blocking…
-                  } @else {
-                    Block {{ current.name }} and cancel {{ blockClashes().length }} {{ blockClashes().length === 1 ? 'booking' : 'bookings' }}
-                  }
-                </button>
-                <button type="button" class="k-button" data-comp="button · primitive · default" [disabled]="blocking()" (click)="changeBlock()">Change the block</button>
-              </div>
-            } @else {
-              <div class="s-cluster">
-                <button type="submit" class="k-button" [disabled]="blocking()" [attr.aria-busy]="blocking() ? 'true' : null"
-                  [attr.data-comp]="blocking() ? 'button · primitive · busy' : 'button · primitive · default'">
-                  @if (blocking()) {
-                    <ng-container *ngTemplateOutlet="spinnerIcon" />Blocking…
-                  } @else {
-                    Block {{ current.name }}
-                  }
-                </button>
-              </div>
-            }
-          </form>
-        </section>
-      }
+          }
+        </form>
+      </section>
     }
-  </div>
-</main>
+  }
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html b/src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html
index 8ee9291..f48fb5b 100644
--- a/src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html
+++ b/src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html
@@ -8,239 +8,237 @@
   <span class="k-icon" data-icon="check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5" /></svg></span>
 </ng-template>
 
-<main class="s-page" id="main-admin-resources">
-  <div class="s-stack-loose">
-    <div class="s-stack" data-region="page-header" data-req="">
-      <header class="k-page-header" data-comp="page-header · layout · default">
-        @if (loadProblem()?.status === 403) {
-          <a class="k-link k-page-header__back" routerLink="/find"><span class="k-icon" data-icon="arrow-left" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7" /><path d="M19 12H5" /></svg></span>Back to find</a>
+<div class="s-stack-loose">
+  <div class="s-stack" data-region="page-header" data-req="">
+    <header class="k-page-header" data-comp="page-header · layout · default">
+      @if (loadProblem()?.status === 403) {
+        <a class="k-link k-page-header__back" routerLink="/find"><span class="k-icon" data-icon="arrow-left" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7" /><path d="M19 12H5" /></svg></span>Back to find</a>
+      }
+      <div class="k-page-header__row">
+        <div class="k-page-header__heading">
+          <h1 class="k-page-header__title">Resources</h1>
+        </div>
+        @if (loadProblem()?.status !== 403) {
+          <div class="k-page-header__actions"><a class="k-link" href="#add-resource" data-comp="link · primitive · default" (click)="goTo($event, 'ar-name')">Add a resource</a></div>
         }
-        <div class="k-page-header__row">
-          <div class="k-page-header__heading">
-            <h1 class="k-page-header__title">Resources</h1>
-          </div>
-          @if (loadProblem()?.status !== 403) {
-            <div class="k-page-header__actions"><a class="k-link" href="#add-resource" data-comp="link · primitive · default" (click)="goTo($event, 'ar-name')">Add a resource</a></div>
+      </div>
+    </header>
+  </div>
+
+  <section class="s-stack" data-region="resource-table" data-req="RES-1 API-4" aria-label="Rooms and cars" [attr.aria-busy]="isLoading() ? 'true' : null">
+    @if (loadProblem(); as problem) {
+      <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+        <ng-container *ngTemplateOutlet="alertIcon" />
+        <div class="k-inline-alert__body">
+          @if (problem.status === 403) {
+            <p class="k-inline-alert__title">You don’t have access to this.</p>
+            <p class="k-inline-alert__text">Only admins can see and change resources. Go back to find to book a room or car.</p>
+          } @else {
+            <p class="k-inline-alert__title">The rooms and cars didn’t load.</p>
+            <p class="k-inline-alert__text">The server didn’t answer. Try again; if it fails again, quote the trace ID.</p>
+          }
+          @if (problem.traceId) {
+            <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ problem.traceId }}</span></p>
           }
         </div>
-      </header>
-    </div>
-
-    <section class="s-stack" data-region="resource-table" data-req="RES-1 API-4" aria-label="Rooms and cars" [attr.aria-busy]="isLoading() ? 'true' : null">
-      @if (loadProblem(); as problem) {
-        <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-          <ng-container *ngTemplateOutlet="alertIcon" />
-          <div class="k-inline-alert__body">
-            @if (problem.status === 403) {
-              <p class="k-inline-alert__title">You don’t have access to this.</p>
-              <p class="k-inline-alert__text">Only admins can see and change resources. Go back to find to book a room or car.</p>
+        @if (problem.status !== 403) {
+          <button type="button" class="k-button k-inline-alert__action" (click)="load()">Load resources again</button>
+        }
+      </div>
+    } @else {
+      <div class="k-data-table" role="region" aria-labelledby="ar-table-cap" tabindex="0"
+        [attr.aria-busy]="rows() === null ? 'true' : null"
+        [attr.data-comp]="rows() === null ? 'data-table · pattern · loading' : rows()?.length === 0 ? 'data-table · pattern · empty' : 'data-table · pattern · default'">
+        <table class="k-data-table__table">
+          <caption class="k-data-table__caption" id="ar-table-cap">
+            <strong>Rooms and cars</strong>
+            @if (rows() === null) {
+              <span class="s-sr-only"> · Loading</span>
+            } @else if (rows()?.length === 0) {
+              · none yet
             } @else {
-              <p class="k-inline-alert__title">The rooms and cars didn’t load.</p>
-              <p class="k-inline-alert__text">The server didn’t answer. Try again; if it fails again, quote the trace ID.</p>
-            }
-            @if (problem.traceId) {
-              <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ problem.traceId }}</span></p>
+              · features for rooms, plates for cars; — where the type has none
             }
-          </div>
-          @if (problem.status !== 403) {
-            <button type="button" class="k-button k-inline-alert__action" (click)="load()">Load resources again</button>
-          }
-        </div>
-      } @else {
-        <div class="k-data-table" role="region" aria-labelledby="ar-table-cap" tabindex="0"
-          [attr.aria-busy]="rows() === null ? 'true' : null"
-          [attr.data-comp]="rows() === null ? 'data-table · pattern · loading' : rows()?.length === 0 ? 'data-table · pattern · empty' : 'data-table · pattern · default'">
-          <table class="k-data-table__table">
-            <caption class="k-data-table__caption" id="ar-table-cap">
-              <strong>Rooms and cars</strong>
-              @if (rows() === null) {
-                <span class="s-sr-only"> · Loading</span>
-              } @else if (rows()?.length === 0) {
-                · none yet
-              } @else {
-                · features for rooms, plates for cars; — where the type has none
+          </caption>
+          <thead>
+            <tr>
+              <th scope="col">Resource</th>
+              <th scope="col" class="k-data-table__num">Seats</th>
+              <th scope="col">Type</th>
+              <th scope="col">Features</th>
+              <th scope="col">Plate</th>
+              <th scope="col">Status</th>
+              <th scope="col">Location</th>
+            </tr>
+          </thead>
+          <tbody>
+            @if (rows() === null) {
+              @for (n of skeletonRows; track n) {
+                <tr>
+                  <th scope="row"><span class="k-data-table__skeleton"></span></th>
+                  <td class="k-data-table__num"><span class="k-data-table__skeleton"></span></td>
+                  <td><span class="k-data-table__skeleton"></span></td>
+                  <td><span class="k-data-table__skeleton"></span></td>
+                  <td><span class="k-data-table__skeleton"></span></td>
+                  <td><span class="k-data-table__skeleton"></span></td>
+                  <td><span class="k-data-table__skeleton"></span></td>
+                </tr>
               }
-            </caption>
-            <thead>
+            } @else if (rows()?.length === 0) {
               <tr>
-                <th scope="col">Resource</th>
-                <th scope="col" class="k-data-table__num">Seats</th>
-                <th scope="col">Type</th>
-                <th scope="col">Features</th>
-                <th scope="col">Plate</th>
-                <th scope="col">Status</th>
-                <th scope="col">Location</th>
+                <td class="k-data-table__empty" colspan="7"><p class="k-data-table__empty-text"><span class="k-icon" data-icon="door-open" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M10 21H2" /><path d="M10 3H7a2 2 0 00-2 2v16" /><path d="M14 12h.01" /><path d="M19 21V5a2 2 0 00-1.675-1.974l-6.163-1.013A1 1 0 0010 3v18a1 1 0 001.124.992z" /><path d="M22 21h-3" /></svg></span>No rooms or cars yet. Add a room or car below to open it for booking.</p></td>
               </tr>
-            </thead>
-            <tbody>
-              @if (rows() === null) {
-                @for (n of skeletonRows; track n) {
-                  <tr>
-                    <th scope="row"><span class="k-data-table__skeleton"></span></th>
-                    <td class="k-data-table__num"><span class="k-data-table__skeleton"></span></td>
-                    <td><span class="k-data-table__skeleton"></span></td>
-                    <td><span class="k-data-table__skeleton"></span></td>
-                    <td><span class="k-data-table__skeleton"></span></td>
-                    <td><span class="k-data-table__skeleton"></span></td>
-                    <td><span class="k-data-table__skeleton"></span></td>
-                  </tr>
-                }
-              } @else if (rows()?.length === 0) {
+            } @else {
+              @for (resource of rows(); track resource.id) {
                 <tr>
-                  <td class="k-data-table__empty" colspan="7"><p class="k-data-table__empty-text"><span class="k-icon" data-icon="door-open" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M10 21H2" /><path d="M10 3H7a2 2 0 00-2 2v16" /><path d="M14 12h.01" /><path d="M19 21V5a2 2 0 00-1.675-1.974l-6.163-1.013A1 1 0 0010 3v18a1 1 0 001.124.992z" /><path d="M22 21h-3" /></svg></span>No rooms or cars yet. Add a room or car below to open it for booking.</p></td>
+                  <th scope="row" [id]="'ar-row-' + resource.id" tabindex="-1"><a class="k-link" [routerLink]="['/admin/resources', resource.id]">{{ resource.name }}</a></th>
+                  <td class="k-data-table__num">{{ resource.seats ?? '—' }}</td>
+                  <td class="k-data-table__muted">{{ resource.type }}</td>
+                  <td [class.k-data-table__muted]="!featureList(resource)">{{ featureList(resource) || '—' }}</td>
+                  <td [class.k-data-table__muted]="!resource.plate">{{ resource.plate ?? '—' }}</td>
+                  <td>
+                    @if (resource.retired) {
+                      <span class="k-status-tag k-status-tag--retired" data-comp="status-tag · primitive · retired"><span class="k-icon" data-icon="archive" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="5" x="2" y="3" rx="1" /><path d="M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8" /><path d="M10 12h4" /></svg></span>Retired</span>
+                    } @else {
+                      Active
+                    }
+                  </td>
+                  <td>{{ resource.location }}</td>
                 </tr>
-              } @else {
-                @for (resource of rows(); track resource.id) {
-                  <tr>
-                    <th scope="row" [id]="'ar-row-' + resource.id" tabindex="-1"><a class="k-link" [routerLink]="['/admin/resources', resource.id]">{{ resource.name }}</a></th>
-                    <td class="k-data-table__num">{{ resource.seats ?? '—' }}</td>
-                    <td class="k-data-table__muted">{{ resource.type }}</td>
-                    <td [class.k-data-table__muted]="!featureList(resource)">{{ featureList(resource) || '—' }}</td>
-                    <td [class.k-data-table__muted]="!resource.plate">{{ resource.plate ?? '—' }}</td>
-                    <td>
-                      @if (resource.retired) {
-                        <span class="k-status-tag k-status-tag--retired" data-comp="status-tag · primitive · retired"><span class="k-icon" data-icon="archive" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="5" x="2" y="3" rx="1" /><path d="M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8" /><path d="M10 12h4" /></svg></span>Retired</span>
-                      } @else {
-                        Active
-                      }
-                    </td>
-                    <td>{{ resource.location }}</td>
-                  </tr>
-                }
               }
-            </tbody>
-          </table>
+            }
+          </tbody>
+        </table>
+      </div>
+    }
+  </section>
+
+  @if (loadProblem()?.status !== 403) {
+    <section class="s-stack" id="add-resource" data-region="add-resource" data-req="RES-1 UX-2" aria-labelledby="ar-add-title">
+      <h2 class="s-section-title" id="ar-add-title">Add a resource</h2>
+      @if (added(); as resource) {
+        <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
+          <span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span><p class="k-success-banner__text"><strong class="k-success-banner__word">Added</strong> {{ resource.name }}: {{ resource.type | lowercase }}, {{ resource.location }}, <span class="k-num">{{ resource.seats }}</span> seats{{ featureList(resource) ? ', ' + featureList(resource) : '' }}{{ resource.plate ? ', ' + resource.plate : '' }}. It is in the list above and open for booking.</p>
+          <a class="k-link k-success-banner__link" [href]="'#ar-row-' + resource.id" (click)="goTo($event, 'ar-row-' + resource.id)">Show {{ resource.name }} in the list</a>
         </div>
       }
-    </section>
-
-    @if (loadProblem()?.status !== 403) {
-      <section class="s-stack" id="add-resource" data-region="add-resource" data-req="RES-1 UX-2" aria-labelledby="ar-add-title">
-        <h2 class="s-section-title" id="ar-add-title">Add a resource</h2>
-        @if (added(); as resource) {
-          <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
-            <span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span><p class="k-success-banner__text"><strong class="k-success-banner__word">Added</strong> {{ resource.name }}: {{ resource.type | lowercase }}, {{ resource.location }}, <span class="k-num">{{ resource.seats }}</span> seats{{ featureList(resource) ? ', ' + featureList(resource) : '' }}{{ resource.plate ? ', ' + resource.plate : '' }}. It is in the list above and open for booking.</p>
-            <a class="k-link k-success-banner__link" [href]="'#ar-row-' + resource.id" (click)="goTo($event, 'ar-row-' + resource.id)">Show {{ resource.name }} in the list</a>
-          </div>
-        }
-        @if (issues().length > 0) {
-          <div #summary class="k-error-summary" role="alert" tabindex="-1" aria-labelledby="ar-summary-title"
-            [attr.data-comp]="issues().length > 1 ? 'error-summary · pattern · many' : 'error-summary · pattern · one'">
-            <h4 class="k-error-summary__title" id="ar-summary-title">
-              <ng-container *ngTemplateOutlet="alertIcon" />
-              <span><span class="k-num">{{ issues().length }}</span> {{ issues().length === 1 ? 'field' : 'fields' }} to fix</span>
-            </h4>
-            <ul class="k-error-summary__list">
-              @for (issue of issues(); track $index) {
-                <li><a class="k-link" [href]="'#ar-' + issue.field" (click)="goTo($event, 'ar-' + issue.field)">{{ issue.message }}</a></li>
+      @if (issues().length > 0) {
+        <div #summary class="k-error-summary" role="alert" tabindex="-1" aria-labelledby="ar-summary-title"
+          [attr.data-comp]="issues().length > 1 ? 'error-summary · pattern · many' : 'error-summary · pattern · one'">
+          <h4 class="k-error-summary__title" id="ar-summary-title">
+            <ng-container *ngTemplateOutlet="alertIcon" />
+            <span><span class="k-num">{{ issues().length }}</span> {{ issues().length === 1 ? 'field' : 'fields' }} to fix</span>
+          </h4>
+          <ul class="k-error-summary__list">
+            @for (issue of issues(); track $index) {
+              <li><a class="k-link" [href]="'#ar-' + issue.field" (click)="goTo($event, 'ar-' + issue.field)">{{ issue.message }}</a></li>
+            }
+          </ul>
+        </div>
+      }
+      @if (problem(); as failed) {
+        @if (failed.violations.length > 0) {
+          <section class="k-violation-list" aria-labelledby="ar-viol-title"
+            [attr.data-comp]="failed.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
+            <h2 class="k-violation-list__title" id="ar-viol-title"><span class="k-num">{{ failed.violations.length }}</span> {{ failed.violations.length === 1 ? 'rule stops' : 'rules stop' }} this resource</h2>
+            <ul class="k-violation-list__list">
+              @for (violation of failed.violations; track $index) {
+                <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
               }
             </ul>
-          </div>
-        }
-        @if (problem(); as failed) {
-          @if (failed.violations.length > 0) {
-            <section class="k-violation-list" aria-labelledby="ar-viol-title"
-              [attr.data-comp]="failed.violations.length === 1 ? 'violation-list · pattern · one' : 'violation-list · pattern · many'">
-              <h2 class="k-violation-list__title" id="ar-viol-title"><span class="k-num">{{ failed.violations.length }}</span> {{ failed.violations.length === 1 ? 'rule stops' : 'rules stop' }} this resource</h2>
-              <ul class="k-violation-list__list">
-                @for (violation of failed.violations; track $index) {
-                  <li class="k-violation-list__item"><ng-container *ngTemplateOutlet="alertIcon" /><p class="k-violation-list__detail k-num">{{ violation.detail }}</p><span class="k-rule-chip k-rule-chip--violated">{{ violation.ruleId }}</span></li>
-                }
-              </ul>
-            </section>
-          } @else {
-            <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-              <ng-container *ngTemplateOutlet="alertIcon" />
-              <div class="k-inline-alert__body">
-                <p class="k-inline-alert__title">{{ failed.title }}</p>
-                @if (failed.detail) {
-                  <p class="k-inline-alert__text">{{ failed.detail }}</p>
-                }
-                @if (failed.traceId) {
-                  <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
-                }
-              </div>
-            </div>
-          }
-        }
-        <form class="s-stack" [formGroup]="form" (ngSubmit)="submit()" novalidate>
-          @let nameIssue = issueOf('name');
-          <div class="k-field" [attr.data-comp]="nameIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-            <label class="k-field__label" for="ar-name">Name</label>
-            <input class="k-text-field" id="ar-name" name="name" type="text" formControlName="name" autocomplete="off"
-              [attr.aria-invalid]="nameIssue ? 'true' : null" [attr.aria-describedby]="nameIssue ? 'ar-name-error' : null"
-              [attr.data-comp]="nameIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
-            @if (nameIssue) {
-              <p class="k-field__error" id="ar-name-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ nameIssue.message }}</p>
-            }
-          </div>
-          <div class="s-columns">
-            @let typeIssue = issueOf('type');
-            <div class="k-field" [attr.data-comp]="typeIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-              <label class="k-field__label" for="ar-type">Type</label>
-              <div class="k-select" [attr.data-comp]="typeIssue ? 'select · primitive · invalid' : 'select · primitive · default'">
-                <select class="k-select__input" id="ar-type" name="type" formControlName="type"
-                  [attr.aria-invalid]="typeIssue ? 'true' : null" [attr.aria-describedby]="typeIssue ? 'ar-type-error' : null">
-                  <option value="">Choose a type</option>
-                  <option value="Room">Room</option>
-                  <option value="Car">Car</option>
-                </select>
-                <span class="k-icon" data-icon="chevron-down" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6" /></svg></span>
-              </div>
-              @if (typeIssue) {
-                <p class="k-field__error" id="ar-type-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ typeIssue.message }}</p>
+          </section>
+        } @else {
+          <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+            <ng-container *ngTemplateOutlet="alertIcon" />
+            <div class="k-inline-alert__body">
+              <p class="k-inline-alert__title">{{ failed.title }}</p>
+              @if (failed.detail) {
+                <p class="k-inline-alert__text">{{ failed.detail }}</p>
               }
-            </div>
-            @let seatsIssue = issueOf('seats');
-            <div class="k-field" [attr.data-comp]="seatsIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-              <label class="k-field__label" for="ar-seats">Seats</label>
-              <input class="k-number-field" id="ar-seats" name="seats" type="number" inputmode="numeric" min="1" step="1" formControlName="seats"
-                [attr.aria-invalid]="seatsIssue ? 'true' : null" [attr.aria-describedby]="seatsIssue ? 'ar-seats-error' : null"
-                [attr.data-comp]="seatsIssue ? 'number-field · primitive · invalid' : 'number-field · primitive · default'">
-              @if (seatsIssue) {
-                <p class="k-field__error" id="ar-seats-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ seatsIssue.message }}</p>
+              @if (failed.traceId) {
+                <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ failed.traceId }}</span></p>
               }
             </div>
           </div>
-          @let locationIssue = issueOf('location');
-          <div class="k-field" [attr.data-comp]="locationIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-            <label class="k-field__label" for="ar-location">Location</label>
-            <input class="k-text-field" id="ar-location" name="location" type="text" formControlName="location" autocomplete="off"
-              [attr.aria-invalid]="locationIssue ? 'true' : null" [attr.aria-describedby]="locationIssue ? 'ar-location-error' : null"
-              [attr.data-comp]="locationIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
-            @if (locationIssue) {
-              <p class="k-field__error" id="ar-location-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ locationIssue.message }}</p>
-            }
-          </div>
-          <div class="k-field" role="group" aria-labelledby="ar-features" aria-describedby="ar-features-hint" data-comp="field · pattern · default" formGroupName="features">
-            <span class="k-field__label" id="ar-features">Features</span>
-            <div class="s-cluster">
-              @for (feature of roomFeatures; track feature.value) {
-                <label class="k-checkbox" data-comp="checkbox · primitive · default">
-                  <span class="k-checkbox__control"><input class="k-checkbox__input" type="checkbox" name="features" [formControlName]="feature.value"><ng-container *ngTemplateOutlet="checkIcon" /></span>
-                  <span class="k-checkbox__label">{{ feature.label }}</span>
-                </label>
-              }
+        }
+      }
+      <form class="s-stack" [formGroup]="form" (ngSubmit)="submit()" novalidate>
+        @let nameIssue = issueOf('name');
+        <div class="k-field" [attr.data-comp]="nameIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+          <label class="k-field__label" for="ar-name">Name</label>
+          <input class="k-text-field" id="ar-name" name="name" type="text" formControlName="name" autocomplete="off"
+            [attr.aria-invalid]="nameIssue ? 'true' : null" [attr.aria-describedby]="nameIssue ? 'ar-name-error' : null"
+            [attr.data-comp]="nameIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
+          @if (nameIssue) {
+            <p class="k-field__error" id="ar-name-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ nameIssue.message }}</p>
+          }
+        </div>
+        <div class="s-columns">
+          @let typeIssue = issueOf('type');
+          <div class="k-field" [attr.data-comp]="typeIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+            <label class="k-field__label" for="ar-type">Type</label>
+            <div class="k-select" [attr.data-comp]="typeIssue ? 'select · primitive · invalid' : 'select · primitive · default'">
+              <select class="k-select__input" id="ar-type" name="type" formControlName="type"
+                [attr.aria-invalid]="typeIssue ? 'true' : null" [attr.aria-describedby]="typeIssue ? 'ar-type-error' : null">
+                <option value="">Choose a type</option>
+                <option value="Room">Room</option>
+                <option value="Car">Car</option>
+              </select>
+              <span class="k-icon" data-icon="chevron-down" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6" /></svg></span>
             </div>
-            <p class="k-field__hint" id="ar-features-hint">Rooms only</p>
+            @if (typeIssue) {
+              <p class="k-field__error" id="ar-type-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ typeIssue.message }}</p>
+            }
           </div>
-          <div class="k-field" data-comp="field · pattern · default">
-            <label class="k-field__label" for="ar-plate">Plate</label>
-            <input class="k-text-field" id="ar-plate" name="plate" type="text" formControlName="plate" autocomplete="off" aria-describedby="ar-plate-hint" data-comp="text-field · primitive · default">
-            <p class="k-field__hint" id="ar-plate-hint">Cars only</p>
+          @let seatsIssue = issueOf('seats');
+          <div class="k-field" [attr.data-comp]="seatsIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+            <label class="k-field__label" for="ar-seats">Seats</label>
+            <input class="k-number-field" id="ar-seats" name="seats" type="number" inputmode="numeric" min="1" step="1" formControlName="seats"
+              [attr.aria-invalid]="seatsIssue ? 'true' : null" [attr.aria-describedby]="seatsIssue ? 'ar-seats-error' : null"
+              [attr.data-comp]="seatsIssue ? 'number-field · primitive · invalid' : 'number-field · primitive · default'">
+            @if (seatsIssue) {
+              <p class="k-field__error" id="ar-seats-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ seatsIssue.message }}</p>
+            }
           </div>
+        </div>
+        @let locationIssue = issueOf('location');
+        <div class="k-field" [attr.data-comp]="locationIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+          <label class="k-field__label" for="ar-location">Location</label>
+          <input class="k-text-field" id="ar-location" name="location" type="text" formControlName="location" autocomplete="off"
+            [attr.aria-invalid]="locationIssue ? 'true' : null" [attr.aria-describedby]="locationIssue ? 'ar-location-error' : null"
+            [attr.data-comp]="locationIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
+          @if (locationIssue) {
+            <p class="k-field__error" id="ar-location-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ locationIssue.message }}</p>
+          }
+        </div>
+        <div class="k-field" role="group" aria-labelledby="ar-features" aria-describedby="ar-features-hint" data-comp="field · pattern · default" formGroupName="features">
+          <span class="k-field__label" id="ar-features">Features</span>
           <div class="s-cluster">
-            <button type="submit" class="k-button k-button--primary" [disabled]="add.busy()" [attr.aria-busy]="add.busy() ? 'true' : null"
-              [attr.data-comp]="add.busy() ? 'button · primitive · busy' : 'button · primitive · default'">
-              @if (add.busy()) {
-                <ng-container *ngTemplateOutlet="spinnerIcon" />Adding resource…
-              } @else {
-                Add resource
-              }
-            </button>
+            @for (feature of roomFeatures; track feature.value) {
+              <label class="k-checkbox" data-comp="checkbox · primitive · default">
+                <span class="k-checkbox__control"><input class="k-checkbox__input" type="checkbox" name="features" [formControlName]="feature.value"><ng-container *ngTemplateOutlet="checkIcon" /></span>
+                <span class="k-checkbox__label">{{ feature.label }}</span>
+              </label>
+            }
           </div>
-        </form>
-      </section>
-    }
-  </div>
-</main>
+          <p class="k-field__hint" id="ar-features-hint">Rooms only</p>
+        </div>
+        <div class="k-field" data-comp="field · pattern · default">
+          <label class="k-field__label" for="ar-plate">Plate</label>
+          <input class="k-text-field" id="ar-plate" name="plate" type="text" formControlName="plate" autocomplete="off" aria-describedby="ar-plate-hint" data-comp="text-field · primitive · default">
+          <p class="k-field__hint" id="ar-plate-hint">Cars only</p>
+        </div>
+        <div class="s-cluster">
+          <button type="submit" class="k-button k-button--primary" [disabled]="add.busy()" [attr.aria-busy]="add.busy() ? 'true' : null"
+            [attr.data-comp]="add.busy() ? 'button · primitive · busy' : 'button · primitive · default'">
+            @if (add.busy()) {
+              <ng-container *ngTemplateOutlet="spinnerIcon" />Adding resource…
+            } @else {
+              Add resource
+            }
+          </button>
+        </div>
+      </form>
+    </section>
+  }
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html b/src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html
index c02122d..329941b 100644
--- a/src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html
+++ b/src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html
@@ -23,223 +23,221 @@
   </div>
 </ng-template>
 
-<main class="s-page" id="main-admin-users">
-  <div class="s-stack-loose">
-    <div class="s-stack" data-region="page-header" data-req="">
-      <header class="k-page-header" data-comp="page-header · layout · default">
-        <div class="k-page-header__row">
-          <div class="k-page-header__heading">
-            <h1 class="k-page-header__title">Users</h1>
-          </div>
+<div class="s-stack-loose">
+  <div class="s-stack" data-region="page-header" data-req="">
+    <header class="k-page-header" data-comp="page-header · layout · default">
+      <div class="k-page-header__row">
+        <div class="k-page-header__heading">
+          <h1 class="k-page-header__title">Users</h1>
         </div>
-      </header>
-    </div>
+      </div>
+    </header>
+  </div>
 
-    <section class="s-stack" data-region="user-table" data-req="USER-1 USER-3 CON-6 API-4" aria-label="Users" [attr.aria-busy]="isLoading() ? 'true' : null">
-      @if (tableProblem(); as problem) {
-        <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: problem }" />
-      }
-      @if (loadProblem(); as problem) {
-        <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
-          <ng-container *ngTemplateOutlet="alertIcon" />
-          <div class="k-inline-alert__body">
-            @if (problem.status === 403) {
-              <p class="k-inline-alert__title">You don’t have access to this.</p>
-              <p class="k-inline-alert__text">{{ problem.detail }}</p>
-            } @else {
-              <p class="k-inline-alert__title">The users didn’t load.</p>
-              <p class="k-inline-alert__text">The server didn’t answer. Load the users again; if it fails again, quote the trace ID.</p>
-            }
-            @if (problem.traceId) {
-              <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ problem.traceId }}</span></p>
-            }
-          </div>
-          @if (problem.status !== 403) {
-            <button type="button" class="k-button k-inline-alert__action" (click)="load()">Load users again</button>
+  <section class="s-stack" data-region="user-table" data-req="USER-1 USER-3 CON-6 API-4" aria-label="Users" [attr.aria-busy]="isLoading() ? 'true' : null">
+    @if (tableProblem(); as problem) {
+      <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: problem }" />
+    }
+    @if (loadProblem(); as problem) {
+      <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+        <ng-container *ngTemplateOutlet="alertIcon" />
+        <div class="k-inline-alert__body">
+          @if (problem.status === 403) {
+            <p class="k-inline-alert__title">You don’t have access to this.</p>
+            <p class="k-inline-alert__text">{{ problem.detail }}</p>
+          } @else {
+            <p class="k-inline-alert__title">The users didn’t load.</p>
+            <p class="k-inline-alert__text">The server didn’t answer. Load the users again; if it fails again, quote the trace ID.</p>
+          }
+          @if (problem.traceId) {
+            <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ problem.traceId }}</span></p>
           }
         </div>
-      } @else if (rows() === null) {
-        <div class="k-skeleton" data-comp="skeleton · primitive · default">
-          <span class="k-skeleton__label">Loading</span>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-          <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
-        </div>
-      } @else if (rows()?.length === 0) {
-        <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="au-empty-title">
-          <h2 class="k-empty-state__title" id="au-empty-title">No other users yet. Add a user so they can sign in.</h2>
-          <a class="k-button k-empty-state__action" href="#add-user" (click)="goTo($event, 'au-name')">
-            <span class="k-icon" data-icon="users" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" /><path d="M16 3.128a4 4 0 0 1 0 7.744" /><path d="M22 21v-2a4 4 0 0 0-3-3.87" /><circle cx="9" cy="7" r="4" /></svg></span>Add a user
-          </a>
-        </section>
-      } @else {
-        <div class="k-data-table" role="region" aria-labelledby="au-table-cap" tabindex="0" data-comp="data-table · pattern · default">
-          <table class="k-data-table__table">
-            <caption class="k-data-table__caption" id="au-table-cap"><strong>Users</strong> · <span class="k-num">{{ totalCount() }}</span> · only drivers can book cars</caption>
-            <thead>
+        @if (problem.status !== 403) {
+          <button type="button" class="k-button k-inline-alert__action" (click)="load()">Load users again</button>
+        }
+      </div>
+    } @else if (rows() === null) {
+      <div class="k-skeleton" data-comp="skeleton · primitive · default">
+        <span class="k-skeleton__label">Loading</span>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+        <div class="k-skeleton__row" aria-hidden="true"><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span><span class="k-skeleton__bar"></span></div>
+      </div>
+    } @else if (rows()?.length === 0) {
+      <section class="k-empty-state" data-comp="empty-state · pattern · default" aria-labelledby="au-empty-title">
+        <h2 class="k-empty-state__title" id="au-empty-title">No other users yet. Add a user so they can sign in.</h2>
+        <a class="k-button k-empty-state__action" href="#add-user" (click)="goTo($event, 'au-name')">
+          <span class="k-icon" data-icon="users" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" /><path d="M16 3.128a4 4 0 0 1 0 7.744" /><path d="M22 21v-2a4 4 0 0 0-3-3.87" /><circle cx="9" cy="7" r="4" /></svg></span>Add a user
+        </a>
+      </section>
+    } @else {
+      <div class="k-data-table" role="region" aria-labelledby="au-table-cap" tabindex="0" data-comp="data-table · pattern · default">
+        <table class="k-data-table__table">
+          <caption class="k-data-table__caption" id="au-table-cap"><strong>Users</strong> · <span class="k-num">{{ totalCount() }}</span> · only drivers can book cars</caption>
+          <thead>
+            <tr>
+              <th scope="col">Name</th>
+              <th scope="col">Email</th>
+              <th scope="col">Role</th>
+              <th scope="col">Driver</th>
+              <th scope="col">Sign-in</th>
+            </tr>
+          </thead>
+          <tbody>
+            @for (user of rows(); track user.id) {
+              @let isFlagging = driverFlag.busy() && flagged()?.id === user.id;
               <tr>
-                <th scope="col">Name</th>
-                <th scope="col">Email</th>
-                <th scope="col">Role</th>
-                <th scope="col">Driver</th>
-                <th scope="col">Sign-in</th>
+                <th scope="row">{{ user.name }}</th>
+                <td>{{ user.email }}</td>
+                <td>{{ user.role }}</td>
+                <td>
+                  @if (user.isDriver) {
+                    <span><span class="k-icon" data-icon="car" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M19 17h2c.6 0 1-.4 1-1v-3c0-.9-.7-1.7-1.5-1.9C18.7 10.6 16 10 16 10s-1.3-1.4-2.2-2.3c-.5-.4-1.1-.7-1.8-.7H5c-.6 0-1.1.4-1.4.9l-1.4 2.9A3.7 3.7 0 0 0 2 12v4c0 .6.4 1 1 1h2" /><circle cx="7" cy="17" r="2" /><path d="M9 17h6" /><circle cx="17" cy="17" r="2" /></svg></span> Driver</span>
+                  } @else {
+                    <span class="k-data-table__muted">Not a driver</span>
+                  }
+                  @if (user.active) {
+                    &ensp;<button type="button" class="k-button" data-comp="button · primitive · default" [disabled]="driverFlag.busy()"
+                      [attr.aria-busy]="isFlagging ? 'true' : null"
+                      [attr.aria-label]="(isFlagging ? 'Setting driver flag for ' : user.isDriver ? 'Remove driver flag for ' : 'Set driver flag for ') + user.name + (isFlagging ? '…' : '')"
+                      (click)="toggleDriver(user)">
+                      @if (isFlagging) {
+                        <ng-container *ngTemplateOutlet="spinnerIcon" />Setting driver flag…
+                      } @else {
+                        {{ user.isDriver ? 'Remove driver flag' : 'Set driver flag' }}
+                      }
+                    </button>
+                  }
+                </td>
+                <td>
+                  @if (user.active) {
+                    <span>Active</span>&ensp;<button type="button" class="k-button" data-comp="button · primitive · default"
+                      [disabled]="deactivation.busy()" (click)="askToDeactivate(user)">Deactivate {{ user.name }}</button>
+                  } @else {
+                    <span class="k-status-tag k-status-tag--deactivated" data-comp="status-tag · primitive · deactivated"><span class="k-icon" data-icon="user-x" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" /><circle cx="9" cy="7" r="4" /><line x1="17" x2="22" y1="8" y2="13" /><line x1="22" x2="17" y1="8" y2="13" /></svg></span>Deactivated</span>
+                  }
+                </td>
               </tr>
-            </thead>
-            <tbody>
-              @for (user of rows(); track user.id) {
-                @let isFlagging = driverFlag.busy() && flagged()?.id === user.id;
-                <tr>
-                  <th scope="row">{{ user.name }}</th>
-                  <td>{{ user.email }}</td>
-                  <td>{{ user.role }}</td>
-                  <td>
-                    @if (user.isDriver) {
-                      <span><span class="k-icon" data-icon="car" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M19 17h2c.6 0 1-.4 1-1v-3c0-.9-.7-1.7-1.5-1.9C18.7 10.6 16 10 16 10s-1.3-1.4-2.2-2.3c-.5-.4-1.1-.7-1.8-.7H5c-.6 0-1.1.4-1.4.9l-1.4 2.9A3.7 3.7 0 0 0 2 12v4c0 .6.4 1 1 1h2" /><circle cx="7" cy="17" r="2" /><path d="M9 17h6" /><circle cx="17" cy="17" r="2" /></svg></span> Driver</span>
-                    } @else {
-                      <span class="k-data-table__muted">Not a driver</span>
-                    }
-                    @if (user.active) {
-                      &ensp;<button type="button" class="k-button" data-comp="button · primitive · default" [disabled]="driverFlag.busy()"
-                        [attr.aria-busy]="isFlagging ? 'true' : null"
-                        [attr.aria-label]="(isFlagging ? 'Setting driver flag for ' : user.isDriver ? 'Remove driver flag for ' : 'Set driver flag for ') + user.name + (isFlagging ? '…' : '')"
-                        (click)="toggleDriver(user)">
-                        @if (isFlagging) {
-                          <ng-container *ngTemplateOutlet="spinnerIcon" />Setting driver flag…
-                        } @else {
-                          {{ user.isDriver ? 'Remove driver flag' : 'Set driver flag' }}
-                        }
-                      </button>
-                    }
-                  </td>
-                  <td>
-                    @if (user.active) {
-                      <span>Active</span>&ensp;<button type="button" class="k-button" data-comp="button · primitive · default"
-                        [disabled]="deactivation.busy()" (click)="askToDeactivate(user)">Deactivate {{ user.name }}</button>
-                    } @else {
-                      <span class="k-status-tag k-status-tag--deactivated" data-comp="status-tag · primitive · deactivated"><span class="k-icon" data-icon="user-x" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" /><circle cx="9" cy="7" r="4" /><line x1="17" x2="22" y1="8" y2="13" /><line x1="22" x2="17" y1="8" y2="13" /></svg></span>Deactivated</span>
-                    }
-                  </td>
-                </tr>
-              }
-            </tbody>
-          </table>
-        </div>
-      }
-    </section>
+            }
+          </tbody>
+        </table>
+      </div>
+    }
+  </section>
 
-    <section class="s-stack" data-region="add-user" data-req="USER-1 UX-2" id="add-user" aria-labelledby="au-title">
-      <h2 class="s-section-title" id="au-title">Add a user</h2>
-      @if (added(); as user) {
-        <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
-          <ng-container *ngTemplateOutlet="successIcon" /><p class="k-success-banner__text"><strong class="k-success-banner__word">Added</strong> {{ user.name }}, {{ user.email }}, as a {{ user.role }}. {{ user.name }} now appears in the user list.</p>
+  <section class="s-stack" data-region="add-user" data-req="USER-1 UX-2" id="add-user" aria-labelledby="au-title">
+    <h2 class="s-section-title" id="au-title">Add a user</h2>
+    @if (added(); as user) {
+      <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
+        <ng-container *ngTemplateOutlet="successIcon" /><p class="k-success-banner__text"><strong class="k-success-banner__word">Added</strong> {{ user.name }}, {{ user.email }}, as a {{ user.role }}. {{ user.name }} now appears in the user list.</p>
+      </div>
+    }
+    @if (addIssues().length > 0) {
+      <div #addSummary class="k-error-summary" role="alert" tabindex="-1" aria-labelledby="au-summary-title"
+        [attr.data-comp]="addIssues().length > 1 ? 'error-summary · pattern · many' : 'error-summary · pattern · one'">
+        <h4 class="k-error-summary__title" id="au-summary-title">
+          <ng-container *ngTemplateOutlet="alertIcon" />
+          <span><span class="k-num">{{ addIssues().length }}</span> {{ addIssues().length === 1 ? 'field' : 'fields' }} to fix</span>
+        </h4>
+        <ul class="k-error-summary__list">
+          @for (issue of addIssues(); track $index) {
+            <li><a class="k-link" [href]="'#au-' + issue.field" (click)="goTo($event, 'au-' + issue.field)">{{ issue.message }}</a></li>
+          }
+        </ul>
+      </div>
+    }
+    @if (addProblem(); as problem) {
+      <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: problem }" />
+    }
+    <form class="s-stack" [formGroup]="addForm" (ngSubmit)="submitAdd()" novalidate>
+      <div class="s-columns-3">
+        @let nameIssue = addIssueOf('name');
+        <div class="k-field" [attr.data-comp]="nameIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+          <label class="k-field__label" for="au-name">Name</label>
+          <input class="k-text-field" id="au-name" name="name" type="text" formControlName="name" autocomplete="off"
+            [attr.aria-invalid]="nameIssue ? 'true' : null" [attr.aria-describedby]="nameIssue ? 'au-name-error' : null"
+            [attr.data-comp]="nameIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
+          @if (nameIssue) {
+            <p class="k-field__error" id="au-name-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ nameIssue.message }}</p>
+          }
         </div>
-      }
-      @if (addIssues().length > 0) {
-        <div #addSummary class="k-error-summary" role="alert" tabindex="-1" aria-labelledby="au-summary-title"
-          [attr.data-comp]="addIssues().length > 1 ? 'error-summary · pattern · many' : 'error-summary · pattern · one'">
-          <h4 class="k-error-summary__title" id="au-summary-title">
-            <ng-container *ngTemplateOutlet="alertIcon" />
-            <span><span class="k-num">{{ addIssues().length }}</span> {{ addIssues().length === 1 ? 'field' : 'fields' }} to fix</span>
-          </h4>
-          <ul class="k-error-summary__list">
-            @for (issue of addIssues(); track $index) {
-              <li><a class="k-link" [href]="'#au-' + issue.field" (click)="goTo($event, 'au-' + issue.field)">{{ issue.message }}</a></li>
-            }
-          </ul>
+        @let emailIssue = addIssueOf('email');
+        <div class="k-field" [attr.data-comp]="emailIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
+          <label class="k-field__label" for="au-email">Email</label>
+          <input class="k-text-field" id="au-email" name="email" type="email" formControlName="email" spellcheck="false" autocomplete="off"
+            [attr.aria-invalid]="emailIssue ? 'true' : null" [attr.aria-describedby]="emailIssue ? 'au-email-error' : null"
+            [attr.data-comp]="emailIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
+          @if (emailIssue) {
+            <p class="k-field__error" id="au-email-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ emailIssue.message }}</p>
+          }
         </div>
-      }
-      @if (addProblem(); as problem) {
-        <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: problem }" />
-      }
-      <form class="s-stack" [formGroup]="addForm" (ngSubmit)="submitAdd()" novalidate>
-        <div class="s-columns-3">
-          @let nameIssue = addIssueOf('name');
-          <div class="k-field" [attr.data-comp]="nameIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-            <label class="k-field__label" for="au-name">Name</label>
-            <input class="k-text-field" id="au-name" name="name" type="text" formControlName="name" autocomplete="off"
-              [attr.aria-invalid]="nameIssue ? 'true' : null" [attr.aria-describedby]="nameIssue ? 'au-name-error' : null"
-              [attr.data-comp]="nameIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
-            @if (nameIssue) {
-              <p class="k-field__error" id="au-name-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ nameIssue.message }}</p>
-            }
+        <div class="k-field" data-comp="field · pattern · default">
+          <label class="k-field__label" for="au-role">Role</label>
+          <div class="k-select" data-comp="select · primitive · default">
+            <select class="k-select__input" id="au-role" name="role" formControlName="role">
+              <option value="Member">Member</option>
+              <option value="Admin">Admin</option>
+            </select>
+            <span class="k-icon" data-icon="chevron-down" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6" /></svg></span>
           </div>
-          @let emailIssue = addIssueOf('email');
-          <div class="k-field" [attr.data-comp]="emailIssue ? 'field · pattern · invalid' : 'field · pattern · default'">
-            <label class="k-field__label" for="au-email">Email</label>
-            <input class="k-text-field" id="au-email" name="email" type="email" formControlName="email" spellcheck="false" autocomplete="off"
-              [attr.aria-invalid]="emailIssue ? 'true' : null" [attr.aria-describedby]="emailIssue ? 'au-email-error' : null"
-              [attr.data-comp]="emailIssue ? 'text-field · primitive · invalid' : 'text-field · primitive · default'">
-            @if (emailIssue) {
-              <p class="k-field__error" id="au-email-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ emailIssue.message }}</p>
+        </div>
+      </div>
+      <label class="k-checkbox" data-comp="checkbox · primitive · default">
+        <span class="k-checkbox__control"><input class="k-checkbox__input" type="checkbox" id="au-driver" name="isDriver" formControlName="isDriver"><ng-container *ngTemplateOutlet="checkIcon" /></span>
+        <span class="k-checkbox__label">Driver (can book cars)</span>
+      </label>
+      <div class="s-cluster">
+        <button type="submit" class="k-button k-button--primary" data-comp="button · primitive · default"
+          [disabled]="add.busy()" [attr.aria-busy]="add.busy() ? 'true' : null">
+          @if (add.busy()) {
+            <ng-container *ngTemplateOutlet="spinnerIcon" />Adding user…
+          } @else {
+            Add user
+          }
+        </button>
+      </div>
+    </form>
+  </section>
+
+  @if (target() || deactivated()) {
+    <section class="s-stack" data-region="deactivate" data-req="USER-3" aria-label="Deactivate a user">
+      @if (target(); as user) {
+        <dialog class="k-confirm-dialog" open aria-labelledby="au-dlg-title" aria-describedby="au-dlg-body"
+          [attr.data-comp]="deactivation.busy() ? 'confirm-dialog · pattern · busy' : 'confirm-dialog · pattern · reason-required'">
+          <h2 class="k-confirm-dialog__title" id="au-dlg-title">Deactivate {{ user.name }}?</h2>
+          <p class="k-confirm-dialog__body k-num" id="au-dlg-body">{{ user.name }} can no longer sign in once deactivated. Nothing is deleted: their bookings stay as they are.</p>
+          <div class="k-field">
+            <label class="k-field__label" for="au-dlg-reason">Reason (required)</label>
+            <textarea #reasonField class="k-textarea" id="au-dlg-reason" name="reason" rows="3" required [formControl]="reason"
+              [attr.aria-invalid]="reasonIssue() ? 'true' : null"
+              [attr.aria-describedby]="reasonIssue() ? 'au-dlg-hint au-dlg-reason-error' : 'au-dlg-hint'"></textarea>
+            <p class="k-field__hint" id="au-dlg-hint">The activity log shows this reason.</p>
+            @if (reasonIssue(); as issue) {
+              <p class="k-field__error" id="au-dlg-reason-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ issue.message }}</p>
             }
           </div>
-          <div class="k-field" data-comp="field · pattern · default">
-            <label class="k-field__label" for="au-role">Role</label>
-            <div class="k-select" data-comp="select · primitive · default">
-              <select class="k-select__input" id="au-role" name="role" formControlName="role">
-                <option value="Member">Member</option>
-                <option value="Admin">Admin</option>
-              </select>
-              <span class="k-icon" data-icon="chevron-down" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6" /></svg></span>
-            </div>
+          @if (deactivateProblem(); as problem) {
+            <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: problem }" />
+          }
+          <div class="k-confirm-dialog__actions">
+            <button type="button" class="k-button k-button--danger" [disabled]="deactivation.busy()"
+              [attr.aria-busy]="deactivation.busy() ? 'true' : null" (click)="confirmDeactivation()">
+              @if (deactivation.busy()) {
+                <ng-container *ngTemplateOutlet="spinnerIcon" />Deactivating {{ user.name }}…
+              } @else {
+                Deactivate {{ user.name }}
+              }
+            </button>
+            <button type="button" class="k-button" [disabled]="deactivation.busy()" (click)="keepActive()">Keep {{ user.name }} active</button>
           </div>
+        </dialog>
+      } @else if (deactivated(); as user) {
+        <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
+          <ng-container *ngTemplateOutlet="successIcon" /><p class="k-success-banner__text"><strong class="k-success-banner__word">Deactivated</strong> {{ user.name }}. {{ user.name }} can no longer sign in. Nothing is deleted: their bookings stay as they are.</p>
         </div>
-        <label class="k-checkbox" data-comp="checkbox · primitive · default">
-          <span class="k-checkbox__control"><input class="k-checkbox__input" type="checkbox" id="au-driver" name="isDriver" formControlName="isDriver"><ng-container *ngTemplateOutlet="checkIcon" /></span>
-          <span class="k-checkbox__label">Driver (can book cars)</span>
-        </label>
-        <div class="s-cluster">
-          <button type="submit" class="k-button k-button--primary" data-comp="button · primitive · default"
-            [disabled]="add.busy()" [attr.aria-busy]="add.busy() ? 'true' : null">
-            @if (add.busy()) {
-              <ng-container *ngTemplateOutlet="spinnerIcon" />Adding user…
-            } @else {
-              Add user
-            }
-          </button>
-        </div>
-      </form>
+      }
     </section>
-
-    @if (target() || deactivated()) {
-      <section class="s-stack" data-region="deactivate" data-req="USER-3" aria-label="Deactivate a user">
-        @if (target(); as user) {
-          <dialog class="k-confirm-dialog" open aria-labelledby="au-dlg-title" aria-describedby="au-dlg-body"
-            [attr.data-comp]="deactivation.busy() ? 'confirm-dialog · pattern · busy' : 'confirm-dialog · pattern · reason-required'">
-            <h2 class="k-confirm-dialog__title" id="au-dlg-title">Deactivate {{ user.name }}?</h2>
-            <p class="k-confirm-dialog__body k-num" id="au-dlg-body">{{ user.name }} can no longer sign in once deactivated. Nothing is deleted: their bookings stay as they are.</p>
-            <div class="k-field">
-              <label class="k-field__label" for="au-dlg-reason">Reason (required)</label>
-              <textarea #reasonField class="k-textarea" id="au-dlg-reason" name="reason" rows="3" required [formControl]="reason"
-                [attr.aria-invalid]="reasonIssue() ? 'true' : null"
-                [attr.aria-describedby]="reasonIssue() ? 'au-dlg-hint au-dlg-reason-error' : 'au-dlg-hint'"></textarea>
-              <p class="k-field__hint" id="au-dlg-hint">The activity log shows this reason.</p>
-              @if (reasonIssue(); as issue) {
-                <p class="k-field__error" id="au-dlg-reason-error"><ng-container *ngTemplateOutlet="alertIcon" />{{ issue.message }}</p>
-              }
-            </div>
-            @if (deactivateProblem(); as problem) {
-              <ng-container *ngTemplateOutlet="problemAlert; context: { $implicit: problem }" />
-            }
-            <div class="k-confirm-dialog__actions">
-              <button type="button" class="k-button k-button--danger" [disabled]="deactivation.busy()"
-                [attr.aria-busy]="deactivation.busy() ? 'true' : null" (click)="confirmDeactivation()">
-                @if (deactivation.busy()) {
-                  <ng-container *ngTemplateOutlet="spinnerIcon" />Deactivating {{ user.name }}…
-                } @else {
-                  Deactivate {{ user.name }}
-                }
-              </button>
-              <button type="button" class="k-button" [disabled]="deactivation.busy()" (click)="keepActive()">Keep {{ user.name }} active</button>
-            </div>
-          </dialog>
-        } @else if (deactivated(); as user) {
-          <div class="k-success-banner" data-comp="success-banner · pattern · default" role="status">
-            <ng-container *ngTemplateOutlet="successIcon" /><p class="k-success-banner__text"><strong class="k-success-banner__word">Deactivated</strong> {{ user.name }}. {{ user.name }} can no longer sign in. Nothing is deleted: their bookings stay as they are.</p>
-          </div>
-        }
-      </section>
-    }
-  </div>
-</main>
+  }
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css b/src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css
index 122190e..0497067 100644
--- a/src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css
+++ b/src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css
@@ -89,11 +89,13 @@
   .s-columns-3 { grid-template-columns: repeat(3, minmax(0, 1fr)); }
 }
 
-/* s-page: the frame of a page drawn without app-shell (sign-in, not-found), on the page's main, a direct child
-   of body. The same frame as k-app-shell__main: 75rem wide at most, centred, 24 px gutters at 48rem and up,
-   16 px below. A narrow page puts s-measure inside it; the measure keeps the frame's left edge, as a shell
-   page's content does. */
-body:has(> .s-page) {
+/* s-page: the frame of a page drawn without app-shell (sign-in, and /kit in the app), on the page's own main.
+   A shell page never carries it: its content sits straight inside k-app-shell__main. The s-page main is a
+   direct child of body on a signed page, and of the screen's component host inside app-root in the app;
+   either way the body loses its margin. The same frame as k-app-shell__main: 75rem wide at most, centred, 24 px gutters
+   at 48rem and up, 16 px below. A narrow page puts s-measure inside it; the measure keeps the frame's left
+   edge, as a shell page's content does. */
+body:has(> .s-page, > app-root > * > .s-page) {
   margin: 0;
 }
 .s-page {
@@ -127,10 +129,13 @@ body:has(> .s-page) {
    The assistant panel, when open, is the shell's last child: a side column at 48rem and up, a sheet below.
    ===================================================================================================== */
 
-body:has(> .k-app-shell) {
+/* The shell is a direct child of body on a signed page and app-root's child in the app (app-shell's host
+   carries k-app-shell); either way the bar runs edge to edge and the shell fills the viewport's height. */
+body:has(> .k-app-shell, > app-root > .k-app-shell) {
   margin: 0;
 }
-body > .k-app-shell {
+body > .k-app-shell,
+body > app-root > .k-app-shell {
   min-height: 100vh;
 }
 
diff --git a/src/Aries.Bookings.Web/src/app/shell/shell.html b/src/Aries.Bookings.Web/src/app/shell/shell.html
new file mode 100644
index 0000000..9778c11
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/shell/shell.html
@@ -0,0 +1,20 @@
+@if (user(); as signedIn) {
+  <a class="k-app-shell__skip" [attr.href]="'#' + mainId()" (click)="skipToMain($event, main)">Skip to main content</a>
+  <header class="k-app-shell__bar">
+    <a class="k-app-shell__product" routerLink="/find">Aries bookings</a>
+    <nav class="k-app-shell__nav" aria-label="Primary">
+      <ul class="k-app-shell__links">
+        @for (link of links(); track link.path) {
+          <li><a class="k-app-shell__link" [routerLink]="link.path" routerLinkActive [routerLinkActiveOptions]="{ exact: true }" ariaCurrentWhenActive="page">{{ link.label }}</a></li>
+        }
+      </ul>
+    </nav>
+    <div class="k-app-shell__tools">
+      <span class="k-app-shell__who">{{ signedIn.name }} <span class="k-app-shell__role">· {{ signedIn.role }}</span></span>
+      <button type="button" class="k-app-shell__signout" (click)="signOut()"><span class="k-icon" data-icon="log-out" aria-hidden="true"><svg class="lucide lucide-log-out" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m16 17 5-5-5-5" /><path d="M21 12H9" /><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4" /></svg></span>Sign out</button>
+    </div>
+  </header>
+}
+<main #main class="k-app-shell__main" [id]="mainId()" tabindex="-1">
+  <router-outlet />
+</main>
diff --git a/src/Aries.Bookings.Web/src/app/shell/shell.spec.ts b/src/Aries.Bookings.Web/src/app/shell/shell.spec.ts
new file mode 100644
index 0000000..1c503a3
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/shell/shell.spec.ts
@@ -0,0 +1,230 @@
+import { provideHttpClientTesting } from '@angular/common/http/testing';
+import { ComponentFixture, TestBed } from '@angular/core/testing';
+import { By } from '@angular/platform-browser';
+import { Router } from '@angular/router';
+import { of } from 'rxjs';
+import { App } from '../app';
+import { appConfig } from '../app.config';
+import { SESSION_STORAGE_KEY, Session, SessionStore } from '../core/auth/session.store';
+import { SessionCache } from '../core/cache/session-cache';
+import { Shell } from './shell';
+
+// The app-shell (design-system C7, C10; web-architecture C3, C5, C6), drawn by the app around every signed-in screen,
+// as the signed `app-shell` snippets in docs/design/screens/_preamble.md have it: a skip link to the one main
+// (`main-member` / `main-admin`), one header with a nav named Primary for the session's role (aria-current="page" on
+// the current screen's link only), "<name> · <role>", and Sign out. The app is rendered whole, with its own providers
+// and routes, so the shell is checked where it sits. Users are seed.json's demo accounts; the browser clock is pinned to
+// TestClock.Now (2026-11-24T09:00:00Z), inside both sessions.
+const sam: Session = {
+  accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z',
+  user: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
+};
+const priya: Session = {
+  accessToken: 'token-for-priya', expiresAt: '2026-11-24T17:00:00Z',
+  user: { id: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin', isDriver: false, active: true },
+};
+/** Sam's Retrospective in the seed (bookings, row 740): a booking page, a screen that is not in the nav. */
+const samsRetrospective = '00000000-0000-4000-8000-400000000740';
+
+// The signed snippets' links, in order (app-shell/member.html, app-shell/admin.html).
+const MEMBER_LINKS = [
+  ['Find', '/find'], ['My bookings', '/bookings'], ['Activity', '/activity'],
+];
+const ADMIN_LINKS = [
+  ['Find', '/find'], ['My bookings', '/bookings'], ['All bookings', '/admin/bookings'], ['Resources', '/admin/resources'],
+  ['Users', '/admin/users'], ['Utilisation', '/admin/utilisation'], ['Activity', '/activity'],
+];
+
+const FOCUSABLE = 'a[href], button:not([disabled]), input:not([type="hidden"]):not([disabled]), select:not([disabled]), textarea:not([disabled]), summary, [tabindex]';
+const words = (el: Element | null | undefined) => (el?.textContent ?? '').replace(/\s+/g, ' ').trim();
+
+describe('Shell', () => {
+  let fixture: ComponentFixture<App>;
+
+  beforeEach(async () => {
+    vi.useFakeTimers({ toFake: ['Date'] });
+    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
+    sessionStorage.clear();
+    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
+    fixture = TestBed.createComponent(App);
+    await settle();
+  });
+
+  afterEach(() => {
+    vi.useRealTimers();
+    sessionStorage.clear();
+  });
+
+  async function settle() {
+    fixture.detectChanges();
+    await fixture.whenStable();
+    fixture.detectChanges();
+  }
+
+  async function open(url: string, as?: Session) {
+    if (as) TestBed.inject(SessionStore).set(as);
+    await TestBed.inject(Router).navigateByUrl(url);
+    await settle();
+  }
+
+  const root = () => fixture.nativeElement as HTMLElement;
+  const shell = () => fixture.debugElement.query(By.directive(Shell));
+  const mains = () => [...root().querySelectorAll('main')];
+  const skipLink = () => [...root().querySelectorAll('a')].find((a) => words(a) === 'Skip to main content') ?? null;
+  /** The page's own header: a `header` outside the main (a page-header inside the main is not a banner). */
+  const banners = () => [...root().querySelectorAll('header')].filter((h) => h.closest('main') === null);
+  const primaryNav = () => root().querySelector<HTMLElement>('nav[aria-label="Primary"]');
+  const navLinks = () => [...(primaryNav()?.querySelectorAll('a') ?? [])];
+  const signOut = () => [...(banners()[0]?.querySelectorAll('button') ?? [])].find((b) => words(b) === 'Sign out') ?? null;
+  const focusables = () => [...root().querySelectorAll<HTMLElement>(FOCUSABLE)].filter((el) => el.getAttribute('tabindex') !== '-1');
+
+  it('A11Y-1 · the first focusable element on a signed-in screen is the "Skip to main content" link, and it targets the main', async () => {
+    await open('/bookings', sam);
+
+    const first = focusables()[0];
+    expect(words(first), 'the first focusable element').toBe('Skip to main content');
+    expect(mains().length, 'main landmarks').toBe(1);
+    expect(first?.getAttribute('href'), 'the skip link’s target').toBe(`#${mains()[0]?.id}`);
+  });
+
+  it('A11Y-1 · a member’s skip link goes to #main-member, a main that takes focus by script (tabindex -1)', async () => {
+    await open('/bookings', sam);
+
+    expect(skipLink()?.getAttribute('href')).toBe('#main-member');
+    const main = root().querySelector('#main-member');
+    expect(main?.tagName, 'the element #main-member').toBe('MAIN');
+    expect(main?.getAttribute('tabindex')).toBe('-1');
+  });
+
+  it('A11Y-1 · an admin’s skip link goes to #main-admin, a main that takes focus by script (tabindex -1)', async () => {
+    await open('/admin/resources', priya);
+
+    expect(skipLink()?.getAttribute('href')).toBe('#main-admin');
+    const main = root().querySelector('#main-admin');
+    expect(main?.tagName, 'the element #main-admin').toBe('MAIN');
+    expect(main?.getAttribute('tabindex')).toBe('-1');
+  });
+
+  it('A11Y-1 · there is exactly one main, the shell’s, and every data-region of the screen is inside it', async () => {
+    await open('/bookings', sam);
+
+    expect(mains().length, 'main landmarks').toBe(1);
+    const main = mains()[0];
+    expect(shell()?.nativeElement.contains(main), 'the main is the shell’s').toBe(true);
+    const regions = [...root().querySelectorAll('[data-region]')];
+    expect(regions.map((r) => r.getAttribute('data-region')), 'the screen’s regions').toEqual(expect.arrayContaining(['page-header', 'booking-list']));
+    expect(regions.filter((r) => !main?.contains(r)).map((r) => r.getAttribute('data-region')), 'regions outside the main').toEqual([]);
+  });
+
+  it('A11Y-1 · there is one header outside the main, and it holds the nav named Primary', async () => {
+    await open('/bookings', sam);
+
+    expect(banners().length, 'headers outside the main').toBe(1);
+    expect(root().querySelectorAll('nav[aria-label="Primary"]').length, 'navs named Primary').toBe(1);
+    expect(banners()[0]?.contains(primaryNav()), 'the Primary nav is in the header').toBe(true);
+  });
+
+  it('USER-2 · a member’s Primary nav links are exactly Find, My bookings, Activity, in that order', async () => {
+    await open('/bookings', sam);
+
+    expect(navLinks().map((a) => [words(a), a.getAttribute('href')])).toEqual(MEMBER_LINKS);
+  });
+
+  it('USER-2 · an admin’s Primary nav links are exactly Find, My bookings, All bookings, Resources, Users, Utilisation, Activity, in that order', async () => {
+    await open('/admin/resources', priya);
+
+    expect(navLinks().map((a) => [words(a), a.getAttribute('href')])).toEqual(ADMIN_LINKS);
+  });
+
+  it('USER-2 · on /bookings only My bookings carries aria-current="page"', async () => {
+    await open('/bookings', sam);
+
+    expect(navLinks().map((a) => [words(a), a.getAttribute('aria-current')])).toEqual([
+      ['Find', null], ['My bookings', 'page'], ['Activity', null],
+    ]);
+  });
+
+  it('USER-2 · on /admin/resources only Resources carries aria-current="page"', async () => {
+    await open('/admin/resources', priya);
+
+    expect(navLinks().filter((a) => a.getAttribute('aria-current') === 'page').map(words)).toEqual(['Resources']);
+    expect(navLinks().filter((a) => a.hasAttribute('aria-current')).length, 'links with any aria-current').toBe(1);
+  });
+
+  it('USER-2 · on /find only Find carries aria-current="page"; on a booking’s page, not in the nav, no link does', async () => {
+    await open('/find', sam);
+    expect(navLinks().filter((a) => a.getAttribute('aria-current') === 'page').map(words), 'current on /find').toEqual(['Find']);
+
+    await open(`/bookings/${samsRetrospective}`);
+    expect(navLinks().length, 'the nav is still drawn on the booking page').toBe(3);
+    expect(navLinks().filter((a) => a.hasAttribute('aria-current')).map(words), 'current on /bookings/<id>').toEqual([]);
+  });
+
+  it('USER-2 · the header names the signed-in user and role: "Sam Okafor · Member"', async () => {
+    await open('/bookings', sam);
+
+    const header = banners()[0];
+    expect(header, 'the header').toBeTruthy();
+    expect([...(header?.querySelectorAll('*') ?? [])].some((el) => words(el) === 'Sam Okafor · Member'), words(header)).toBe(true);
+  });
+
+  it('USER-2 · the header names the signed-in user and role: "Priya Shah · Admin"', async () => {
+    await open('/admin/resources', priya);
+
+    const header = banners()[0];
+    expect(header, 'the header').toBeTruthy();
+    expect([...(header?.querySelectorAll('*') ?? [])].some((el) => words(el) === 'Priya Shah · Admin'), words(header)).toBe(true);
+  });
+
+  it('USER-2 · Sign out clears the session store, sessionStorage (aries.session) and the session cache, then goes to /sign-in with no shell', async () => {
+    await open('/bookings', sam);
+    const cache = TestBed.inject(SessionCache);
+    cache.get('me', () => of(sam.user)).subscribe();
+    expect(sessionStorage.getItem(SESSION_STORAGE_KEY), 'the stored session before sign-out').not.toBeNull();
+
+    const button = signOut();
+    expect(button, 'a Sign out button in the header').toBeTruthy();
+    button?.click();
+    await settle();
+
+    const store = TestBed.inject(SessionStore);
+    expect(store.isSignedIn(), 'signed in after Sign out').toBe(false);
+    expect(store.accessToken(), 'the access token after Sign out').toBeNull();
+    expect(store.user(), 'the user after Sign out').toBeNull();
+    expect(sessionStorage.getItem(SESSION_STORAGE_KEY), 'sessionStorage aries.session after Sign out').toBeNull();
+    const reload = vi.fn(() => of(priya.user));
+    cache.get('me', reload).subscribe();
+    expect(reload, 'the cached `me` is gone: the next read loads again').toHaveBeenCalledTimes(1);
+    expect(TestBed.inject(Router).url).toBe('/sign-in');
+    expect(shell(), 'the shell on /sign-in').toBeNull();
+    expect(skipLink(), 'the skip link on /sign-in').toBeNull();
+  });
+
+  it('USER-2 · the shell drawn on /find goes when the user opens /kit: no skip link, no Primary nav, no Sign out', async () => {
+    await open('/find', sam);
+    expect(shell(), 'the shell on /find').not.toBeNull();
+    expect(skipLink(), 'the skip link on /find').not.toBeNull();
+
+    await open('/kit');
+
+    expect(TestBed.inject(Router).url).toBe('/kit');
+    expect(shell(), 'the shell on /kit').toBeNull();
+    expect(skipLink(), 'the skip link on /kit').toBeNull();
+    expect(primaryNav(), 'the Primary nav on /kit').toBeNull();
+    expect(signOut(), 'Sign out on /kit').toBeNull();
+  });
+
+  it('USER-2 · the shell drawn on /find goes when the user opens /sign-in: no skip link, no Primary nav, no Sign out', async () => {
+    await open('/find', sam);
+    expect(shell(), 'the shell on /find').not.toBeNull();
+    expect(primaryNav(), 'the Primary nav on /find').not.toBeNull();
+
+    await open('/sign-in');
+
+    expect(TestBed.inject(Router).url).toBe('/sign-in');
+    expect(shell(), 'the shell on /sign-in').toBeNull();
+    expect(skipLink(), 'the skip link on /sign-in').toBeNull();
+    expect(primaryNav(), 'the Primary nav on /sign-in').toBeNull();
+    expect(signOut(), 'Sign out on /sign-in').toBeNull();
+  });
+});
diff --git a/src/Aries.Bookings.Web/src/app/shell/shell.ts b/src/Aries.Bookings.Web/src/app/shell/shell.ts
new file mode 100644
index 0000000..7a0ecaa
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/shell/shell.ts
@@ -0,0 +1,60 @@
+import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
+import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
+import { SessionStore } from '../core/auth/session.store';
+import { SessionCache } from '../core/cache/session-cache';
+
+interface NavLink {
+  label: string;
+  path: string;
+}
+
+// design-system C7 and C10, web-architecture C3, C5 and C6: the nav per role, as the signed `app-shell` snippets have it.
+// The Assistant opener is F7's.
+const MEMBER_NAV: NavLink[] = [
+  { label: 'Find', path: '/find' },
+  { label: 'My bookings', path: '/bookings' },
+  { label: 'Activity', path: '/activity' },
+];
+const ADMIN_NAV: NavLink[] = [
+  { label: 'Find', path: '/find' },
+  { label: 'My bookings', path: '/bookings' },
+  { label: 'All bookings', path: '/admin/bookings' },
+  { label: 'Resources', path: '/admin/resources' },
+  { label: 'Users', path: '/admin/users' },
+  { label: 'Utilisation', path: '/admin/utilisation' },
+  { label: 'Activity', path: '/activity' },
+];
+
+@Component({
+  selector: 'app-shell',
+  changeDetection: ChangeDetectionStrategy.OnPush,
+  imports: [RouterLink, RouterLinkActive, RouterOutlet],
+  templateUrl: './shell.html',
+  host: {
+    class: 'k-app-shell',
+    '[attr.data-comp]': '"app-shell · layout · " + role().toLowerCase()',
+  },
+})
+export class Shell {
+  private readonly session = inject(SessionStore);
+  private readonly cache = inject(SessionCache);
+  private readonly router = inject(Router);
+
+  protected readonly user = this.session.user;
+  protected readonly role = computed(() => this.user()?.role ?? 'Member');
+  protected readonly mainId = computed(() => `main-${this.role().toLowerCase()}`);
+  protected readonly links = computed(() => (this.role() === 'Admin' ? ADMIN_NAV : MEMBER_NAV));
+
+  /** The skip link's href is a fragment, which under <base href="/"> would reload the app: focus the main instead. */
+  protected skipToMain(event: Event, main: HTMLElement): void {
+    event.preventDefault();
+    main.focus();
+  }
+
+  /** web-architecture C6. */
+  protected signOut(): void {
+    this.session.clear();
+    this.cache.clear();
+    void this.router.navigateByUrl('/sign-in');
+  }
+}
diff --git a/tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts b/tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts
new file mode 100644
index 0000000..5ce4f2f
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts
@@ -0,0 +1,476 @@
+import AxeBuilder from '@axe-core/playwright';
+import { Page, Response, expect, test } from '@playwright/test';
+import { SESSION_KEY, WIDTHS, Width, preparePage, signedInAs, waitForStoredSession } from '../support/app';
+import {
+  THAMES_FREE_SEARCH, apiGet, bookLink, boardRoom, openBookFromResults, openFind, priya, requestsTo, sam, seedBooking, thames,
+} from '../support/bookings';
+import { resource, user } from '../support/fixture';
+
+// F11, the app-shell (design-system C7, C10; web-architecture C5, C6), on the seeded app (criteria F4-6.2, F4-6.3,
+// F4-6.4). Sam Okafor (the demo Member) on /bookings, Priya Shah (the demo Admin) on /admin/resources, both signed in
+// through the real demo picker. The shell is checked by role and name, the way a screen reader meets it: one banner
+// (the header outside the main) holding the nav named Primary, the one main holding every data-region, a Sign out
+// button. Nothing is answered for the API. This file writes a sign-in and one booking of its own for Sam (the
+// beforeAll below), and other journeys write to Sam's My bookings while this file runs (clash-alternative books
+// Thames for him, member-books books and cancels Focus Pod 2), on the one shared database in no fixed order. So no
+// reach here counts Sam's cards (F11/3): it waits for both GET /api/bookings reads to answer 200 and for the seed's
+// first upcoming (838) and first past (774) cards, which no journey can move.
+const MEMBER_NAV = ['Find', 'My bookings', 'Activity'];
+const ADMIN_NAV = ['Find', 'My bookings', 'All bookings', 'Resources', 'Users', 'Utilisation', 'Activity'];
+
+const banner = (page: Page) => page.getByRole('banner');
+const primaryNav = (page: Page) => page.getByRole('navigation', { name: 'Primary' });
+const skipLink = (page: Page) => page.getByRole('link', { name: 'Skip to main content' });
+const signOut = (page: Page) => banner(page).getByRole('button', { name: 'Sign out' });
+const bookingList = (page: Page) => page.locator('[data-region="booking-list"]');
+/** The first card's link in the booking list's list named "Upcoming · n" or "Past · n". */
+const firstCardLink = (page: Page, list: 'Upcoming' | 'Past') => bookingList(page)
+  .getByRole('list', { name: new RegExp(`^${list} · `) }).locator('[data-comp^="booking-card"]').first().locator('a.k-booking-card__link');
+
+// bug2/4: every wait on a real API read has its own limit and names the read, so a stall reads as that read.
+const READ_LIMIT = 15_000;
+
+// F11/3: the journeys share one database with each other, in no fixed file order (playwright.config.ts, F4/7), and
+// clash-alternative and member-books both book for Sam. So before any test here reads /bookings, this file writes one
+// booking of its own for Sam through the API, and every read below meets a list another journey has already written
+// to, whichever file ran first. Hampstead, Thu 26/11/2026 16:00–17:00 London (GMT, so 16:00Z), for 2: a slot no
+// other journey or parity test uses (Hampstead's seed rows are 819 on 25/11 and 830 on 27/11), after 24/11/2026 so
+// the seed's 838 stays first in upcoming, and in the future so 774 stays first in past. The write has a fixed
+// Idempotency-Key (api-contract C11), so the beforeAll a restarted worker runs again replays the first 201, the same
+// id, and writes nothing twice. It is found by that id, never by its slot or title (playwright.config.ts :54-57); the
+// title is its own all the same.
+const hampstead = resource('hampstead');
+const OWN_BOOKING = {
+  key: 'f11-app-shell-sam-hampstead-2026-11-26-1600',
+  body: { resourceId: hampstead.id, start: '2026-11-26T16:00:00.000Z', end: '2026-11-26T17:00:00.000Z', attendees: 2, title: 'App-shell order check' },
+};
+let ownBookingId = '';
+
+test.beforeAll(async ({ browser }) => {
+  const context = await browser.newContext({ baseURL: process.env['BASE_URL'], locale: 'en-US', timezoneId: 'America/New_York', colorScheme: 'dark' });
+  try {
+    const page = await context.newPage();
+    await preparePage(page);
+    await signedInAs(page, 'Member');
+    await page.goto('/sign-in');
+    const made = await page.evaluate(async ({ key, body, limit }) => {
+      const stored = sessionStorage.getItem('aries.session');
+      const token = stored ? (JSON.parse(stored) as { accessToken?: string }).accessToken : undefined;
+      if (!token) return { status: -1, text: 'no stored session for Sam to write with' };
+      try {
+        const response = await fetch('/api/bookings', {
+          method: 'POST',
+          headers: { Authorization: `Bearer ${token}`, 'X-Client': 'web', 'Content-Type': 'application/json', 'Idempotency-Key': key },
+          body: JSON.stringify(body),
+          signal: AbortSignal.timeout(limit),
+        });
+        return { status: response.status, text: await response.text() };
+      } catch (e) {
+        return { status: 0, text: `POST /api/bookings did not answer within ${limit / 1000} s (${String(e)})` };
+      }
+    }, { key: OWN_BOOKING.key, body: OWN_BOOKING.body, limit: READ_LIMIT });
+    expect(made.status, `POST /api/bookings for Sam, Hampstead 26/11/2026 16:00–17:00, answered ${made.text}`).toBe(201);
+    ownBookingId = String((JSON.parse(made.text) as { id?: string }).id ?? '');
+    expect(ownBookingId, 'the id of Sam’s Hampstead booking from the 201').not.toBe('');
+
+    const held = await apiGet(page, `/api/bookings/${ownBookingId}`);
+    expect(held.status, `GET /api/bookings/${ownBookingId} (Sam’s Hampstead booking) answered`).toBe(200);
+    expect((held.body['resource'] as { id?: string } | undefined)?.id, 'Sam’s own booking, found by its id, is on Hampstead').toBe(hampstead.id);
+    expect((held.body['bookedFor'] as { id?: string } | undefined)?.id, 'Sam’s own booking, found by its id, is for Sam').toBe(sam.id);
+    expect(held.body['status'], 'Sam’s own booking, found by its id, holds its slot').toBe('Active');
+    expect(new Date(String(held.body['start'])).toISOString(), 'Sam’s own booking, found by its id, starts 26/11/2026 16:00').toBe(OWN_BOOKING.body.start);
+  } finally {
+    await context.close();
+  }
+});
+
+// F11/3: the seed anchors of Sam's two lists. 838 (Focus Pod 1, Mon 23/11/2026 10:15–11:15, 'Interview prep') is his
+// first upcoming booking and 774 (Kew, Fri 20/11/2026 17:30–18:30) his latest past one. Every journey books on or
+// after 24/11/2026 and none writes a past booking, so whatever has been booked for Sam, these two stay first.
+const FIRST_UPCOMING = seedBooking('00000000-0000-4000-8000-400000000838');
+const FIRST_PAST = seedBooking('00000000-0000-4000-8000-400000000774');
+
+// My bookings' two reads at the design now (Mon 23/11/2026, London): upcoming from today by start, past to yesterday
+// by start descending.
+const READS = {
+  upcoming: { query: { from: '2026-11-23', sort: 'start' }, name: 'GET /api/bookings upcoming (from=2026-11-23, sort=start)' },
+  past: { query: { to: '2026-11-22', sort: '-start' }, name: 'GET /api/bookings past (to=2026-11-22, sort=-start)' },
+} as const;
+
+/** Waits at most READ_LIMIT for one of My bookings' reads to answer; past that, an error naming the read (bug2/4). */
+function bookingsRead(page: Page, read: (typeof READS)[keyof typeof READS]): Promise<Response> {
+  return page.waitForResponse((r) => {
+    const url = new URL(r.url());
+    return r.request().method() === 'GET' && url.pathname === '/api/bookings'
+      && Object.entries(read.query).every(([k, v]) => url.searchParams.get(k) === v);
+  }, { timeout: READ_LIMIT }).catch((e: unknown) => {
+    const why = e instanceof Error ? e.message.split('\n')[0] : String(e);
+    throw new Error(`${read.name} did not answer within ${READ_LIMIT / 1000} s at ${page.url()} (${why})`);
+  });
+}
+
+/** Opens /bookings (already signed in as Sam) and waits until it is ready and his: both reads answered 200, the
+ * seed's 838 first in Upcoming and 774 first in Past. No card total (F11/3). */
+async function openSamsBookings(page: Page) {
+  const upcoming = bookingsRead(page, READS.upcoming);
+  const past = bookingsRead(page, READS.past);
+  await page.goto('/bookings');
+  expect((await upcoming).status(), `${READS.upcoming.name} status`).toBe(200);
+  expect((await past).status(), `${READS.past.name} status`).toBe(200);
+  await expect(firstCardLink(page, 'Upcoming'), `the first Upcoming card on Sam’s /bookings is the seed’s ${FIRST_UPCOMING.id}`)
+    .toHaveAttribute('href', `/bookings/${FIRST_UPCOMING.id}`, { timeout: READ_LIMIT });
+  await expect(firstCardLink(page, 'Past'), `the first Past card on Sam’s /bookings is the seed’s ${FIRST_PAST.id}`)
+    .toHaveAttribute('href', `/bookings/${FIRST_PAST.id}`, { timeout: READ_LIMIT });
+}
+
+/** Sam on /bookings, ready: both GET /api/bookings reads answered 200, the seed's 838 and 774 first in their lists. */
+async function samOnMyBookings(page: Page) {
+  await signedInAs(page, 'Member');
+  await openSamsBookings(page);
+}
+
+/** Priya on /admin/resources, ready: GET /api/resources answered, the van's plate in the table. */
+async function priyaOnResources(page: Page) {
+  await signedInAs(page, 'Admin');
+  await page.goto('/admin/resources');
+  await expect(page.locator('[data-region="resource-table"]'), 'GET /api/resources answered and the seed’s van listed by its plate')
+    .toContainText(resource('van').plate ?? '', { timeout: READ_LIMIT });
+}
+
+/** Every data-region that is not inside the page's one main, by id. */
+const regionsOutsideMain = (page: Page) => page.evaluate(() => {
+  const main = document.querySelector('main');
+  return [...document.querySelectorAll('[data-region]')].filter((r) => !main?.contains(r)).map((r) => r.getAttribute('data-region'));
+});
+
+/** axe with every rule it runs by default (the landmark rules are best-practice, not WCAG-tagged): its landmark-* lines. */
+async function landmarkViolations(page: Page): Promise<string[]> {
+  const result = await new AxeBuilder({ page }).analyze();
+  return result.violations.filter((v) => v.id.startsWith('landmark')).map((v) => `${v.id}: ${v.nodes.map((n) => n.target.join(' ')).join(', ')}`);
+}
+
+async function expectOneShellAroundTheScreen(page: Page) {
+  await expect(page.getByRole('main'), 'main landmarks').toHaveCount(1);
+  expect(await page.locator('[data-region]').count(), 'the screen’s data-regions').toBeGreaterThan(0);
+  expect(await regionsOutsideMain(page), 'data-regions outside the one main').toEqual([]);
+  await expect(banner(page), 'banner landmarks (a header outside the main)').toHaveCount(1);
+  await expect(primaryNav(page), 'navs named Primary').toHaveCount(1);
+  await expect(banner(page).getByRole('navigation', { name: 'Primary' }), 'the Primary nav inside the banner').toHaveCount(1);
+  expect(await landmarkViolations(page), 'axe landmark-* violations').toEqual([]);
+}
+
+/** The Primary nav's links as [name, aria-current]. */
+const navState = (page: Page) => primaryNav(page).getByRole('link').evaluateAll((links) =>
+  links.map((a) => [(a.textContent ?? '').replace(/\s+/g, ' ').trim(), a.getAttribute('aria-current')]));
+
+test('A11Y-1 · app-shell · Sam on /bookings at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation', async ({ page }) => {
+  await preparePage(page);
+  await samOnMyBookings(page);
+
+  await expectOneShellAroundTheScreen(page);
+});
+
+test('A11Y-1 · app-shell · Priya on /admin/resources at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation', async ({ page }) => {
+  await preparePage(page);
+  await priyaOnResources(page);
+
+  await expectOneShellAroundTheScreen(page);
+});
+
+test('USER-2 · app-shell · Sam on /bookings: the Primary nav is exactly Find, My bookings, Activity with My bookings current, the header reads "Sam Okafor · Member", and there is a Sign out button', async ({ page }) => {
+  await preparePage(page);
+  await samOnMyBookings(page);
+
+  expect(await navState(page), 'the Primary nav’s links and aria-current').toEqual(MEMBER_NAV.map((name) => [name, name === 'My bookings' ? 'page' : null]));
+  await expect(banner(page).getByText(`${sam.name} · Member`, { exact: true }), 'the signed-in user and role').toBeVisible();
+  await expect(signOut(page), 'the Sign out button').toBeVisible();
+});
+
+test('USER-2 · app-shell · Priya on /admin/resources: the Primary nav is exactly Find, My bookings, All bookings, Resources, Users, Utilisation, Activity with Resources current, the header reads "Priya Shah · Admin", and there is a Sign out button', async ({ page }) => {
+  await preparePage(page);
+  await priyaOnResources(page);
+
+  expect(await navState(page), 'the Primary nav’s links and aria-current').toEqual(ADMIN_NAV.map((name) => [name, name === 'Resources' ? 'page' : null]));
+  await expect(banner(page).getByText(`${priya.name} · Admin`, { exact: true }), 'the signed-in user and role').toBeVisible();
+  await expect(signOut(page), 'the Sign out button').toBeVisible();
+});
+
+test('A11Y-1 · app-shell · Sam on /bookings at 390: Tab from the top focuses the skip link, Enter moves focus to the shell’s main, and the next Tab reaches the booking list’s first control, not a nav link', async ({ page }) => {
+  await page.setViewportSize({ width: 390, height: 844 });
+  await preparePage(page);
+  await samOnMyBookings(page);
+
+  // F3/5: the Tab starts from the top of the document, not where loading left focus.
+  await page.evaluate(() => {
+    (document.activeElement as HTMLElement | null)?.blur?.();
+    const start = document.createElement('span');
+    start.tabIndex = -1;
+    document.body.prepend(start);
+    start.focus({ preventScroll: true });
+    start.remove();
+  });
+  await page.keyboard.press('Tab');
+  await expect(skipLink(page), 'the first Tab from the top').toBeFocused();
+
+  await page.keyboard.press('Enter');
+  await expect(page.getByRole('main'), 'focus after Enter on the skip link').toBeFocused();
+
+  await page.keyboard.press('Tab');
+  const next = await page.evaluate(() => {
+    const el = document.activeElement;
+    const list = document.querySelector('[data-region="booking-list"]');
+    const first = list?.querySelector('a[href], button:not([disabled]), input:not([type="hidden"]):not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])') ?? null;
+    return {
+      focused: el ? `${el.tagName.toLowerCase()} "${(el.textContent ?? '').replace(/\s+/g, ' ').trim().slice(0, 60)}"` : 'nothing',
+      inNav: !!el?.closest('nav[aria-label="Primary"]'),
+      isFirstInList: first !== null && el === first,
+      href: el?.getAttribute('href') ?? null,
+    };
+  });
+  expect(next.inNav, `the Tab after the skip link reached ${next.focused}, in the Primary nav`).toBe(false);
+  expect(next.isFirstInList, `the Tab after the skip link reached ${next.focused}, not the booking list’s first control`).toBe(true);
+  // F11-3.1: with this reach, the booking list's first control is the seed's 838 card's link.
+  expect(next.href, `the Tab after the skip link reached ${next.focused}, not the 838 card’s link`).toBe(`/bookings/${FIRST_UPCOMING.id}`);
+});
+
+test('USER-2 · app-shell · Sam signs out from /bookings: sessionStorage holds no session, /sign-in draws no shell, and /bookings then redirects to /sign-in?returnUrl=%2Fbookings with no GET /api/bookings sent', async ({ page }) => {
+  await preparePage(page);
+  // His own demo-picker sign-in on this page (not signedInAs, whose init script would put the session back on the
+  // next page load and so hide a sign-out that did not clear it).
+  await page.goto('/sign-in');
+  await page.locator('[data-region="demo-picker"]').getByRole('button', { name: /Sign in as Member/ }).click();
+  await waitForStoredSession(page, 'Member');
+  await openSamsBookings(page);
+
+  await expect(signOut(page), 'the Sign out button in the banner on /bookings').toBeVisible({ timeout: 5_000 });
+  await signOut(page).click();
+
+  await expect(page, 'Sign out goes to /sign-in').toHaveURL('/sign-in');
+  expect(await page.evaluate((key) => sessionStorage.getItem(key), SESSION_KEY), 'sessionStorage aries.session after Sign out').toBeNull();
+  await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
+  await expect(skipLink(page), 'the skip link on /sign-in').toHaveCount(0);
+  await expect(banner(page), 'a banner on /sign-in').toHaveCount(0);
+  await expect(primaryNav(page), 'the Primary nav on /sign-in').toHaveCount(0);
+  await expect(page.getByRole('button', { name: 'Sign out' }), 'Sign out on /sign-in').toHaveCount(0);
+
+  const reads = requestsTo(page, 'GET', '/api/bookings');
+  await page.goto('/bookings');
+
+  await expect(page, '/bookings after Sign out').toHaveURL('/sign-in?returnUrl=%2Fbookings');
+  await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
+  expect(reads.map((r) => r.url()), 'GET /api/bookings sent after Sign out').toEqual([]);
+});
+
+// F11/4 (criteria F11-4.1, F11-4.2; design-system C7): a screen inside the app-shell draws no frame of its own. Every
+// signed shell page puts the screen's div.s-stack-loose (div.s-stack-loose s-measure on not-found) straight inside
+// main.k-app-shell__main (docs/design/screens/my-bookings/ready.html:29-30, not-found/empty.html:29-30); s-page, the
+// same 75rem frame with the same gutters (kit data-assistant.css:99-106, :290-297), is only for a page with no shell,
+// on that page's own main (sign-in, kit). Each width is loaded fresh (journeys run at 1440; 390 is set here). Nothing
+// here writes: Sam's booking is the one this file's beforeAll made, found by its id; the rest are seed rows.
+const VIEWPORTS: Record<Width, { width: number; height: number }> = { 1440: { width: 1440, height: 900 }, 390: { width: 390, height: 844 } };
+/** main.k-app-shell__main's padding-left and padding-right at each width: --sp-5 at 48rem and up, --sp-4 below. */
+const SHELL_GUTTER: Record<Width, number> = { 1440: 24, 390: 16 };
+/** The ids the eight screens' own s-page roots carried before F11/4; none may be in the document. */
+const SCREEN_MAIN_IDS = [
+  'main-find', 'main-book', 'main-booking', 'main-my-bookings', 'main-not-found', 'main-admin-users', 'main-admin-resources', 'main-admin-resource',
+];
+const NOT_FOUND_PATH = '/no-such-page';
+const ben = user('ben-carter');
+const STACK = ['s-stack-loose'];
+const NARROW_STACK = ['s-stack-loose', 's-measure'];
+
+/**
+ * F11-4.1 on the page as it stands: no s-page anywhere, no screen main id, exactly one main (`mainId`), and the routed
+ * screen's first element inside main.k-app-shell__main (through its component host, the one child that is not the
+ * router-outlet) a div whose classes are exactly `rootClasses`. Returns one line per problem, prefixed with `where`.
+ */
+async function shellFrameProblems(page: Page, where: string, mainId: string, rootClasses: string[]): Promise<string[]> {
+  const found = await page.evaluate(({ mainId, rootClasses, screenIds }) => {
+    const describe = (el: Element) => {
+      const id = el.id ? `#${el.id}` : '';
+      const cls = (el.getAttribute('class') ?? '').trim().split(/\s+/).filter(Boolean).map((c) => `.${c}`).join('');
+      return `${el.tagName.toLowerCase()}${id}${cls}`;
+    };
+    const problems: string[] = [];
+    const framed = [...document.querySelectorAll('.s-page')];
+    if (framed.length) problems.push(`elements with class s-page: ${framed.map(describe).join(', ')}`);
+    const ids = screenIds.filter((id) => document.getElementById(id) !== null);
+    if (ids.length) problems.push(`elements with a screen's own main id: ${ids.map((id) => describe(document.getElementById(id) as Element)).join(', ')}`);
+    const mains = [...document.querySelectorAll('main')];
+    if (mains.length !== 1) problems.push(`${mains.length} main elements (${mains.map(describe).join(', ')}), not 1`);
+    else if (mains[0].id !== mainId) problems.push(`the one main is ${describe(mains[0])}, not id ${mainId}`);
+    const shellMain = document.querySelector('main.k-app-shell__main');
+    if (!shellMain) {
+      problems.push('no main.k-app-shell__main');
+      return problems;
+    }
+    const hosts = [...shellMain.children].filter((el) => el.tagName !== 'ROUTER-OUTLET');
+    if (hosts.length !== 1) {
+      problems.push(`main.k-app-shell__main holds ${hosts.length} screen hosts (${hosts.map(describe).join(', ')}), not 1`);
+      return problems;
+    }
+    const root = hosts[0].firstElementChild;
+    const want = [...rootClasses].sort().join(' ');
+    const got = root ? (root.getAttribute('class') ?? '').trim().split(/\s+/).filter(Boolean).sort().join(' ') : '';
+    if (!root || root.tagName !== 'DIV' || got !== want) {
+      problems.push(`the screen's first element inside main.k-app-shell__main (through ${describe(hosts[0])}) is ${root ? describe(root) : 'nothing'}, not a div whose classes are exactly "${rootClasses.join(' ')}"`);
+    }
+    return problems;
+  }, { mainId, rootClasses, screenIds: SCREEN_MAIN_IDS });
+  return found.map((p) => `${where} · ${p}`);
+}
+
+/** F11-4.1 on a page with no shell (sign-in, kit): one main, carrying s-page and `mainId`, and no app-shell at all. */
+async function ownFrameProblems(page: Page, where: string, mainId: string): Promise<string[]> {
+  const found = await page.evaluate((mainId) => {
+    const problems: string[] = [];
+    const mains = [...document.querySelectorAll('main')];
+    if (mains.length !== 1) problems.push(`${mains.length} main elements, not 1`);
+    else {
+      if (mains[0].id !== mainId) problems.push(`the one main has id "${mains[0].id}", not ${mainId}`);
+      if (!mains[0].classList.contains('s-page')) problems.push(`the one main has classes "${mains[0].getAttribute('class') ?? ''}", without s-page`);
+    }
+    const shell = [...document.querySelectorAll('app-shell, .k-app-shell, .k-app-shell__main, .k-app-shell__bar, [data-comp^="app-shell"]')];
+    if (shell.length) problems.push(`app-shell elements: ${shell.map((el) => `${el.tagName.toLowerCase()}.${(el.getAttribute('class') ?? '').trim().replace(/\s+/g, '.')}`).join(', ')}`);
+    return problems;
+  }, mainId);
+  return found.map((p) => `${where} · ${p}`);
+}
+
+test('A11Y-1 · app-shell frame · Sam at 1440 and 390 on /find, /bookings, /bookings/<his id>, Book Thames from Find and /no-such-page: no s-page, no main-<screen> id, the screen’s root inside main.k-app-shell__main is div.s-stack-loose (s-stack-loose s-measure on not-found), one main#main-member', async ({ page }) => {
+  test.setTimeout(180_000);
+  await preparePage(page);
+  await signedInAs(page, 'Member');
+  const problems: string[] = [];
+
+  for (const width of WIDTHS) {
+    await page.setViewportSize(VIEWPORTS[width]);
+
+    await page.goto('/find');
+    await expect(page.locator('[data-region="search-form"]'), `/find at ${width}: the search form`).toBeVisible({ timeout: READ_LIMIT });
+    problems.push(...await shellFrameProblems(page, `/find at ${width}`, 'main-member', STACK));
+
+    await openSamsBookings(page);
+    problems.push(...await shellFrameProblems(page, `/bookings at ${width}`, 'main-member', STACK));
+
+    await page.goto(`/bookings/${ownBookingId}`);
+    await expect(page.locator('[data-region="booking-detail"]'), `/bookings/${ownBookingId} at ${width}: GET /api/bookings/${ownBookingId} answered with Sam’s Hampstead booking`)
+      .toContainText(OWN_BOOKING.body.title, { timeout: READ_LIMIT });
+    problems.push(...await shellFrameProblems(page, `/bookings/<Sam’s Hampstead id> at ${width}`, 'main-member', STACK));
+
+    await openFind(page, THAMES_FREE_SEARCH);
+    await expect(bookLink(page, thames.name), `/find at ${width}: the search for 24/11/2026 15:00–16:00 answered with Thames’s Book link`)
+      .toBeVisible({ timeout: READ_LIMIT });
+    await openBookFromResults(page, thames.name);
+    problems.push(...await shellFrameProblems(page, `Book Thames from Find at ${width}`, 'main-member', STACK));
+
+    await page.goto(NOT_FOUND_PATH);
+    await expect(page.locator('[data-region="message"]'), `${NOT_FOUND_PATH} at ${width}: the not-found message naming the path`)
+      .toContainText(NOT_FOUND_PATH, { timeout: READ_LIMIT });
+    problems.push(...await shellFrameProblems(page, `${NOT_FOUND_PATH} at ${width}`, 'main-member', NARROW_STACK));
+  }
+
+  expect(problems, 'F11-4.1: Sam’s screens draw no frame of their own inside the shell’s main').toEqual([]);
+});
+
+test('A11Y-1 · app-shell frame · Priya at 1440 and 390 on /admin/users, /admin/resources and /admin/resources/<Board Room id>: no s-page, no main-<screen> id, the screen’s root inside main.k-app-shell__main is div.s-stack-loose, one main#main-admin', async ({ page }) => {
+  test.setTimeout(120_000);
+  await preparePage(page);
+  await signedInAs(page, 'Admin');
+  const problems: string[] = [];
+
+  for (const width of WIDTHS) {
+    await page.setViewportSize(VIEWPORTS[width]);
+
+    await page.goto('/admin/users');
+    await expect(page.locator('[data-region="user-table"]'), `/admin/users at ${width}: GET /api/users answered with the seed’s Ben Carter, by his email`)
+      .toContainText(ben.email, { timeout: READ_LIMIT });
+    problems.push(...await shellFrameProblems(page, `/admin/users at ${width}`, 'main-admin', STACK));
+
+    await priyaOnResources(page);
+    problems.push(...await shellFrameProblems(page, `/admin/resources at ${width}`, 'main-admin', STACK));
+
+    await page.goto(`/admin/resources/${boardRoom.id}`);
+    await expect(page.locator('[data-region="resource-form"]').getByLabel('Name'), `/admin/resources/${boardRoom.id} at ${width}: GET /api/resources/${boardRoom.id} answered with Board Room`)
+      .toHaveValue(boardRoom.name, { timeout: READ_LIMIT });
+    problems.push(...await shellFrameProblems(page, `/admin/resources/<Board Room id> at ${width}`, 'main-admin', STACK));
+  }
+
+  expect(problems, 'F11-4.1: Priya’s screens draw no frame of their own inside the shell’s main').toEqual([]);
+});
+
+test('A11Y-1 · app-shell frame · /sign-in and /kit at 1440 and 390 keep their own frame: one main with s-page and id main-sign-in or main-kit, and no app-shell', async ({ page }) => {
+  await preparePage(page);
+  const problems: string[] = [];
+
+  for (const width of WIDTHS) {
+    await page.setViewportSize(VIEWPORTS[width]);
+
+    await page.goto('/sign-in');
+    await expect(page.locator('[data-region="demo-picker"]'), `/sign-in at ${width}: the demo picker`).toBeVisible({ timeout: READ_LIMIT });
+    problems.push(...await ownFrameProblems(page, `/sign-in at ${width}`, 'main-sign-in'));
+
+    await page.goto('/kit');
+    await expect(page.locator('main'), `/kit at ${width}: the kit sink’s main`).toBeVisible({ timeout: READ_LIMIT });
+    problems.push(...await ownFrameProblems(page, `/kit at ${width}`, 'main-kit'));
+  }
+
+  expect(problems, 'F11-4.1: the pages with no shell keep their own s-page main').toEqual([]);
+});
+
+/**
+ * F11-4.2 on the page as it stands: main.k-app-shell__main's padding is `gutter` on both sides, the page-header
+ * region's left edge is main's left edge plus its padding-left, and its right edge main's right edge minus its
+ * padding-right, each within 0.5 px. Returns one line per problem, prefixed with `where`.
+ */
+async function headerInsetProblems(page: Page, where: string, gutter: number): Promise<string[]> {
+  const m = await page.evaluate(() => {
+    const main = document.querySelector('main.k-app-shell__main');
+    const headers = [...document.querySelectorAll('[data-region="page-header"]')];
+    if (!main || headers.length !== 1) return { main: !!main, headers: headers.length };
+    const mb = main.getBoundingClientRect();
+    const hb = headers[0].getBoundingClientRect();
+    const style = getComputedStyle(main);
+    return {
+      main: true, headers: 1, mainLeft: mb.left, mainRight: mb.right, padLeft: parseFloat(style.paddingLeft), padRight: parseFloat(style.paddingRight),
+      headerLeft: hb.left, headerRight: hb.right,
+    };
+  });
+  if (!m.main) return [`${where} · no main.k-app-shell__main`];
+  if (m.mainLeft === undefined || m.mainRight === undefined || m.padLeft === undefined || m.padRight === undefined
+    || m.headerLeft === undefined || m.headerRight === undefined) return [`${where} · ${m.headers} page-header regions, not 1`];
+  const problems: string[] = [];
+  if (m.padLeft !== gutter || m.padRight !== gutter) problems.push(`main.k-app-shell__main's padding is ${m.padLeft} px left and ${m.padRight} px right, not ${gutter} px`);
+  const leftInset = m.headerLeft - m.mainLeft;
+  const rightInset = m.mainRight - m.headerRight;
+  if (Math.abs(leftInset - m.padLeft) > 0.5) problems.push(`the page-header region's left edge is ${leftInset.toFixed(1)} px inside main's left edge, not main's padding-left (${m.padLeft} px)`);
+  if (Math.abs(rightInset - m.padRight) > 0.5) problems.push(`the page-header region's right edge is ${rightInset.toFixed(1)} px inside main's right edge, not main's padding-right (${m.padRight} px)`);
+  return problems.map((p) => `${where} · ${p}`);
+}
+
+test('A11Y-1 · app-shell frame · Sam on /bookings ready at 1440 and 390: the page-header region is inset from main.k-app-shell__main by main’s padding only (24 px, then 16 px), on both sides', async ({ page }) => {
+  await preparePage(page);
+  await signedInAs(page, 'Member');
+  const problems: string[] = [];
+
+  for (const width of WIDTHS) {
+    await page.setViewportSize(VIEWPORTS[width]);
+    await openSamsBookings(page);
+    problems.push(...await headerInsetProblems(page, `/bookings at ${width}`, SHELL_GUTTER[width]));
+  }
+
+  expect(problems, 'F11-4.2: the page header sits on the shell’s one frame').toEqual([]);
+});
+
+test('A11Y-1 · app-shell frame · Priya on /admin/resources ready at 1440 and 390: the page-header region is inset from main.k-app-shell__main by main’s padding only (24 px, then 16 px), on both sides', async ({ page }) => {
+  await preparePage(page);
+  const problems: string[] = [];
+
+  for (const width of WIDTHS) {
+    await page.setViewportSize(VIEWPORTS[width]);
+    await priyaOnResources(page);
+    problems.push(...await headerInsetProblems(page, `/admin/resources at ${width}`, SHELL_GUTTER[width]));
+  }
+
+  expect(problems, 'F11-4.2: the page header sits on the shell’s one frame').toEqual([]);
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts b/tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts
index a51ca82..253232c 100644
--- a/tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts
@@ -196,3 +196,29 @@ test('BOOK-2 · book · Start 14:10 shows the time-field’s own quarter-hour er
   expect(await fieldErrorOf(page, 'Start')).toBe('Times are on the quarter hour, e.g. 14:15');
   expect(posts.length, 'POST /api/bookings requests').toBe(0);
 });
+
+// Finding F11/1 (F11-1.1): book · loading reached from Find's 'Book Thames' with GET /api/resources/<thames id> and
+// GET /api/resources held at the sink. Parity compares only the page header's name (screen.json's fixture field); the
+// signed loading page also draws the fit and the meta, and keeps the booking form loading. One test per width (the
+// title's last part picks the project); the meta has its own test, so its line is routed on its own.
+const pageHeader = (page: Page) => page.locator('[data-region="page-header"]');
+
+for (const width of ['1440', '390'] as const) {
+  test(`A11Y-1 · book · Finding F11/1 · loading from Find’s Book Thames: the header reads Thames and 6 / 8 people / seats, and the booking form is still loading · ${width}`, async ({ page }) => {
+    await states['loading'](page);
+
+    await expect(pageHeader(page).locator('h1'), 'the page-header h1 while the resource read is held').toHaveText('Thames');
+    await expect(pageHeader(page).locator('.k-page-header__fit > span'), 'the page-header fit, part by part').toHaveText(['6', '/ 8', 'people / seats']);
+    await expect(bookingForm(page), 'the booking form is aria-busy while the read is held').toHaveAttribute('aria-busy', 'true');
+    await expect(bookingForm(page).locator('[data-comp^="skeleton"]'), 'the booking form shows its skeleton').toBeVisible();
+  });
+
+  // F11-1.1 as amended (f1ced7a): the meta is what the ready state shows from the API, whose Thames has no floor field
+  // and the description 'L4, 8 seats'. A string toHaveText compares whitespace-normalised.
+  test(`A11Y-1 · book · Finding F11/1 · loading from Find’s Book Thames: the header meta reads Room · London office · L4, 8 seats · Times are UK time. · ${width}`, async ({ page }) => {
+    await states['loading'](page);
+
+    await expect(pageHeader(page).locator('.k-page-header__meta'), 'the page-header meta while the resource read is held')
+      .toHaveText('Room · London office · L4, 8 seats · Times are UK time.');
+  });
+}
diff --git a/tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts b/tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts
index 15f4a13..b1e85a3 100644
--- a/tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts
@@ -1,5 +1,5 @@
 import { Page, expect, test } from '@playwright/test';
-import { WIDTHS, answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
+import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
 import { apiBookingOf } from '../support/bookings';
 import { seed, variant } from '../support/fixture';
 import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';
@@ -117,16 +117,12 @@ const states: Record<string, Reach> = {
 
 parityTests(SCREEN, states);
 
-// F4/6, David's ruling of 2026-11-19: the app-shell (skip link, header, nav) is a new node before F5, and F4 leaves
-// the my-bookings loading state's focus line to it. In that state the screen has nothing to focus until the read
-// answers, and the shell's skip link is what will take the first Tab. So exactly these lines are left out, by name;
-// every other axe, target and focus line of every state, loading included, still fails the test. The app-shell
-// node removes this exception.
-const LEFT_TO_THE_APP_SHELL_NODE = WIDTHS.map((width) => `${SCREEN} · loading · ${width} · focus: nothing took focus`);
-
+// F4/6, David's ruling of 2026-11-19: F4 left the loading state's focus line ("nothing took focus": the screen has
+// nothing to focus until the read answers) to the app-shell node. F11 (criterion F4-6.1) removes that exception: the
+// shell's "Skip to main content" link takes the first Tab in every state, loading included, and every line of every
+// state fails the test.
 test('A11Y-1 · my-bookings · axe', async ({ context }) => {
-  const problems = await accessibilityOfEveryState(context, SCREEN, states);
-  expect(problems.filter((line) => !LEFT_TO_THE_APP_SHELL_NODE.includes(line))).toEqual([]);
+  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
 });
 
 // BOOK-6 on the seeded app: the upcoming list is read from today's London date, soonest first; the past list up to
diff --git a/tests/Aries.Bookings.Web.UiCheck/runner/sign-in-hold.spec.ts b/tests/Aries.Bookings.Web.UiCheck/runner/sign-in-hold.spec.ts
new file mode 100644
index 0000000..1314a05
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/runner/sign-in-hold.spec.ts
@@ -0,0 +1,188 @@
+import { Browser, BrowserContext, Page, Route, expect, test } from '@playwright/test';
+import type * as AppModule from '../support/app';
+
+// F11-2.1 (finding F11/2, tightens USER-2): a demo sign-in whose page never finishes loading, or whose demo accounts
+// never answer, fails inside the test within 12 s with one error naming the role, the /sign-in URL and the request
+// that was sent with no answer, never as 'Test timeout of 30000ms exceeded' or as the context.close in
+// signInThroughPicker's finally block (support/app.ts:131).
+//
+// The sign-in context is the one signInThroughPicker makes for itself (browser.newContext), so for these tests the
+// worker's browser hands it out with the sign-in served by a stand-in: /sign-in and the main bundle are answered by
+// context routes at STAND_IN, the bundle reads GET /api/demo-accounts and draws the demo picker's buttons, and a click
+// stores a session under `aries.session` as the app does. The one held request is left paused on its route and never
+// answered; it is not sent on anywhere. Nothing reaches the seeded API, and nothing here needs the app, so this runs
+// with or without BASE_URL.
+//
+// signedInAs signs in once per role per worker (support/app.ts:30); a worker that ran a parity test as Admin first
+// would never reach the picker. So each test loads its own copy of support/app.ts, whose session map is empty, and
+// puts the worker's shared copy back at once, so no other spec in this worker sees the change.
+
+const STAND_IN = 'http://localhost:47111';
+const MAIN_BUNDLE = '/main-STANDIN.js';
+const SESSION_KEY = 'aries.session';
+/** How long a test waits for signedInAs to give up before it records that it was still waiting. */
+const RACE_MS = 15_000;
+
+// docs/design/fixture/seed.json: the two demo accounts.
+const DEMO_ACCOUNTS = [
+  { userId: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin' },
+  { userId: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member' },
+];
+
+const SIGN_IN_HTML =
+  '<!doctype html><html lang="en"><head><title>Sign in · Aries bookings</title>' +
+  `<script type="module" src="${MAIN_BUNDLE}"></script></head>` +
+  '<body><main><h1>Sign in</h1><section data-region="demo-picker" aria-busy="true">' +
+  '<p>Loading the demo accounts</p></section></main></body></html>';
+
+const MAIN_JS = `
+const picker = document.querySelector('[data-region="demo-picker"]');
+fetch('/api/demo-accounts').then((r) => r.json()).then((accounts) => {
+  picker.removeAttribute('aria-busy');
+  picker.replaceChildren(...accounts.map((account) => {
+    const button = document.createElement('button');
+    button.type = 'button';
+    button.textContent = 'Sign in as ' + account.role + ' ' + account.name;
+    button.addEventListener('click', () => sessionStorage.setItem(${JSON.stringify(SESSION_KEY)}, 'stand-in-session-' + account.role));
+    return button;
+  }));
+});
+`;
+
+/** A copy of support/app.ts with an empty session map; the worker's shared copy is put back in the cache at once. */
+function freshApp(): typeof AppModule {
+  const id = require.resolve('../support/app');
+  const shared = require.cache[id];
+  delete require.cache[id];
+  try {
+    return require('../support/app') as typeof AppModule;
+  } finally {
+    if (shared) require.cache[id] = shared;
+    else delete require.cache[id];
+  }
+}
+
+type Held = 'demo-accounts' | 'main-bundle' | null;
+
+/** Serves the stand-in sign-in on `context`; the `held` request is left paused and never answered. */
+async function serveStandIn(context: BrowserContext, held: Held) {
+  await context.route(`${STAND_IN}/**`, async (route: Route) => {
+    const url = new URL(route.request().url());
+    const isHeld = (held === 'demo-accounts' && url.pathname === '/api/demo-accounts') || (held === 'main-bundle' && url.pathname === MAIN_BUNDLE);
+    // Left paused, never answered, not sent on to a loopback sink as hold() does: Chromium fails such a request from
+    // this server-less page at once.
+    if (isHeld) return new Promise<void>(() => undefined);
+    if (url.pathname === '/sign-in') return route.fulfill({ status: 200, contentType: 'text/html', body: SIGN_IN_HTML });
+    if (url.pathname === MAIN_BUNDLE) return route.fulfill({ status: 200, contentType: 'text/javascript', body: MAIN_JS });
+    if (url.pathname === '/api/demo-accounts') return route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify(DEMO_ACCOUNTS) });
+    return route.fulfill({ status: 404, contentType: 'text/plain', body: 'not part of the stand-in' });
+  });
+}
+
+/**
+ * Until `restore()`, every context the worker's browser makes is the stand-in sign-in (its baseURL STAND_IN, `held`
+ * left paused and never answered). `restore()` puts newContext back and closes those contexts.
+ */
+async function standInSignIn(browser: Browser, held: Held) {
+  const made: BrowserContext[] = [];
+  const original = browser.newContext;
+  browser.newContext = async (options) => {
+    const context = await original.call(browser, { ...options, baseURL: STAND_IN });
+    made.push(context);
+    await serveStandIn(context, held);
+    return context;
+  };
+  return {
+    made,
+    restore: async () => {
+      browser.newContext = original;
+      for (const context of made) await context.close().catch(() => undefined);
+    },
+  };
+}
+
+type Outcome = { kind: 'signed-in' } | { kind: 'error'; message: string } | { kind: 'still-waiting' };
+
+/** Runs a fresh signedInAs(page, 'Admin') against the stand-in with `held` held; what it did within RACE_MS, and when. */
+async function signInAsAdminWith(page: Page, held: Held): Promise<{ outcome: Outcome; waited: number; contexts: number }> {
+  const browser = page.context().browser();
+  if (!browser) throw new Error('no browser to sign in with');
+  const app = freshApp();
+  const standIn = await standInSignIn(browser, held);
+  const started = Date.now();
+  let timer: NodeJS.Timeout | undefined;
+  try {
+    const attempt = app.signedInAs(page, 'Admin').then(
+      (): Outcome => ({ kind: 'signed-in' }),
+      (e: unknown): Outcome => ({ kind: 'error', message: e instanceof Error ? e.message : String(e) }),
+    );
+    const late = new Promise<Outcome>((resolve) => (timer = setTimeout(() => resolve({ kind: 'still-waiting' }), RACE_MS)));
+    const outcome = await Promise.race([attempt, late]);
+    return { outcome, waited: Date.now() - started, contexts: standIn.made.length };
+  } finally {
+    clearTimeout(timer);
+    await standIn.restore();
+  }
+}
+
+/** The error's message, or a line saying what happened instead, so a failed check reads as what went wrong. */
+function messageOf(outcome: Outcome): string {
+  if (outcome.kind === 'error') return outcome.message;
+  return outcome.kind === 'signed-in'
+    ? '(no error: signedInAs signed in although a request was held)'
+    : `(no error: signedInAs was still waiting after ${RACE_MS / 1000} s)`;
+}
+
+/** The seconds the message gives just after `path` on the same line, e.g. "/api/demo-accounts … no answer after 10.0 s". */
+function secondsNamedFor(message: string, path: RegExp): number | null {
+  for (const line of message.split('\n')) {
+    const at = line.search(path);
+    if (at < 0) continue;
+    const found = /(\d+(?:\.\d+)?)\s?s\b/.exec(line.slice(at));
+    if (found) return Number(found[1]);
+  }
+  return null;
+}
+
+function expectHeldSignInError(result: { outcome: Outcome; waited: number }, heldPath: RegExp, heldLabel: string) {
+  const { outcome, waited } = result;
+  const message = messageOf(outcome);
+  expect(outcome.kind, `signedInAs(page, 'Admin') fails with an error inside ${RACE_MS / 1000} s: ${message}`).toBe('error');
+  expect(waited, 'it fails within 12 s, well under the 30 s test timeout').toBeLessThan(12_000);
+  expect(waited, 'after waiting its own limit of about 10 s, not at once').toBeGreaterThanOrEqual(9_000);
+  expect(message, 'the error names the role').toContain('Admin');
+  expect(message, 'the error names the page URL').toContain(`${STAND_IN}/sign-in`);
+  expect(message, `the error names the held request's path (${heldLabel})`).toMatch(heldPath);
+  expect(message, 'the error says the request had no answer').toMatch(/no answer/i);
+  const seconds = secondsNamedFor(message, heldPath);
+  expect(seconds, `the error gives how long ${heldLabel} waited, after its path`).not.toBeNull();
+  expect(seconds ?? 0, `${heldLabel} waited about 10 s`).toBeGreaterThanOrEqual(8);
+  expect(seconds ?? 99, `${heldLabel} waited about 10 s`).toBeLessThanOrEqual(12);
+  expect(message, 'not the test timeout').not.toContain('Test timeout of 30000ms exceeded');
+  expect(message, 'not the context.close in the finally block').not.toContain('browserContext.close: Target page, context or browser has been closed');
+}
+
+test('stand-in sign-in · with nothing held, a fresh signedInAs signs in as Admin through the stand-in demo picker', async ({ page }) => {
+  // The stand-in itself works: what the two USER-2 tests below hold is all that stops the sign-in.
+  test.setTimeout(30_000);
+  const result = await signInAsAdminWith(page, null);
+  expect(result.contexts, 'signedInAs made its own sign-in context').toBe(1);
+  expect(result.outcome, messageOf(result.outcome)).toEqual({ kind: 'signed-in' });
+  await page.route(`${STAND_IN}/**`, (route) => route.fulfill({ status: 200, contentType: 'text/html', body: '<!doctype html><title>probe</title><main>probe</main>' }));
+  await page.goto(`${STAND_IN}/probe`);
+  expect(await page.evaluate((key) => sessionStorage.getItem(key), SESSION_KEY), 'the page starts with the session the picker stored').toBe('stand-in-session-Admin');
+});
+
+test('USER-2 · a demo sign-in whose GET /api/demo-accounts never answers fails within 12 s, naming Admin, /sign-in and /api/demo-accounts', async ({ page }) => {
+  test.setTimeout(30_000);
+  const result = await signInAsAdminWith(page, 'demo-accounts');
+  expect(result.contexts, 'signedInAs made its own sign-in context, so the worker had not signed in as Admin yet').toBe(1);
+  expectHeldSignInError(result, /\/api\/demo-accounts/, '/api/demo-accounts');
+});
+
+test('USER-2 · a demo sign-in whose main bundle (main-*.js) never answers fails within 12 s, naming Admin, /sign-in and /main-*.js', async ({ page }) => {
+  test.setTimeout(30_000);
+  const result = await signInAsAdminWith(page, 'main-bundle');
+  expect(result.contexts, 'signedInAs made its own sign-in context, so the worker had not signed in as Admin yet').toBe(1);
+  expectHeldSignInError(result, /\/main-[A-Za-z0-9]+\.js/, '/main-*.js');
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/scripts/e2e-evidence.test.mjs b/tests/Aries.Bookings.Web.UiCheck/scripts/e2e-evidence.test.mjs
index 23a6c05..628958f 100644
--- a/tests/Aries.Bookings.Web.UiCheck/scripts/e2e-evidence.test.mjs
+++ b/tests/Aries.Bookings.Web.UiCheck/scripts/e2e-evidence.test.mjs
@@ -5,10 +5,12 @@
 // folder of its own under artifacts/e2e-runs/ holding its Playwright JSON report, the failing test's error-context.md
 // and trace.zip, and the API process's log; the second run must leave the first run's folder exactly as it was.
 // It needs what `npm run e2e` needs (Docker or E2E_DATABASE, dotnet, the web app's packages); E2E_SKIP_BUILD is
-// passed through unchanged to both runs.
+// passed through unchanged to both runs. Each run's latest-report copy goes to a temp file (E2E_LATEST_REPORT), never to
+// artifacts/test-results/e2e.json, the full suite's report that the ratchet and QA read.
 import { spawn } from 'node:child_process';
 import { createHash } from 'node:crypto';
 import fs from 'node:fs';
+import os from 'node:os';
 import path from 'node:path';
 import test from 'node:test';
 import assert from 'node:assert/strict';
@@ -19,12 +21,16 @@ const repo = path.resolve(uiCheck, '..', '..');
 const runsRoot = path.join(repo, 'artifacts', 'e2e-runs');
 const PROBE_TITLE = 'bug2-1.1 · evidence probe · a test that times out on purpose';
 
+/** Where these runs' latest-report copies go: a temp folder of this test file's own, removed when it ends. */
+const latestDir = fs.mkdtempSync(path.join(os.tmpdir(), 'e2e-evidence-latest-'));
+test.after(() => fs.rmSync(latestDir, { recursive: true, force: true }));
+
 /** One `npm run e2e -- --ignore-snapshots` (filtered to the probe), its console echoed to stderr and kept. */
 function runSuite() {
   return new Promise((resolve, reject) => {
     const child = spawn(process.execPath, [path.join(uiCheck, 'scripts', 'e2e.mjs'), '--ignore-snapshots', 'evidence-probe'], {
       cwd: uiCheck,
-      env: { ...process.env, E2E_EVIDENCE_PROBE: '1' },
+      env: { ...process.env, E2E_EVIDENCE_PROBE: '1', E2E_LATEST_REPORT: path.join(latestDir, 'e2e.json') },
       stdio: ['ignore', 'pipe', 'pipe'],
     });
     let output = '';
diff --git a/tests/Aries.Bookings.Web.UiCheck/scripts/e2e-probe.test.mjs b/tests/Aries.Bookings.Web.UiCheck/scripts/e2e-probe.test.mjs
new file mode 100644
index 0000000..09e19aa
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/scripts/e2e-probe.test.mjs
@@ -0,0 +1,167 @@
+// F11-2.2 (finding F11/2, adds to USER-2): every e2e run leaves a loopback probe log. Run with
+// `node --test scripts/e2e-probe.test.mjs` in tests/Aries.Bookings.Web.UiCheck. It drives the real runner
+// (scripts/e2e.mjs, the real playwright.config.ts) with --ignore-snapshots twice: once failing (the evidence probe,
+// runner/evidence-probe.spec.ts, a test that times out on purpose) and once passing (one runner/ guard that needs no
+// app). After each it reads the run's own new folder under artifacts/e2e-runs/ and asks for probe.log: lines from the
+// first 200 from the API's GET /health until the API was stopped, at most about 500 ms apart, for two targets, the
+// API's /health and a loopback HTTP server e2e.mjs started itself; each line "<UTC time> <target URL> <status or 'no
+// answer'> <elapsed> ms"; no line holding a token, a password, the signing key or a connection string. After the
+// failed run the console names each target's longest gap with its UTC start.
+// It needs what `npm run e2e` needs (Docker or E2E_DATABASE, dotnet, the web app's packages); E2E_SKIP_BUILD is
+// passed through unchanged. Each run's latest-report copy goes to a temp file (E2E_LATEST_REPORT), never to
+// artifacts/test-results/e2e.json, the full suite's report that the ratchet and QA read.
+import { spawn } from 'node:child_process';
+import fs from 'node:fs';
+import os from 'node:os';
+import path from 'node:path';
+import test from 'node:test';
+import assert from 'node:assert/strict';
+import { fileURLToPath } from 'node:url';
+
+const uiCheck = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
+const repo = path.resolve(uiCheck, '..', '..');
+const runsRoot = path.join(repo, 'artifacts', 'e2e-runs');
+const PROBE_TITLE = 'bug2-1.1 · evidence probe · a test that times out on purpose';
+const PASSING_TITLE = 'USER-2 · a loopback or HTTPS BASE_URL, or none, gets no secure-origin switch';
+/** "At most about 500 ms apart": the longest step allowed between two lines of one target. */
+const MAX_STEP_MS = 800;
+/** "From the first 200 from /health": how far a target's first line may lie from /health's first 200. */
+const START_SLACK_MS = 1_000;
+
+const LINE = /^(\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d(?:\.\d{1,3})?Z)\s+(\S+)\s+(\d{3}|no answer)\s+(\d+)\s*ms\s*$/;
+const ISO = /\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d(?:\.\d{1,3})?Z/;
+// A connection string's keys, a bearer token or a JWT, the API's setting names, or any run of 24+ base64url
+// characters (the run's seed password is 24 of them, the signing key 64; a time or a loopback URL has none).
+const SECRET = /password|username=|host=|database=|bearer|authorization|signingkey|demopassword|eyJ[A-Za-z0-9_-]{8,}|[A-Za-z0-9_-]{24,}/i;
+
+/** Where these runs' latest-report copies go: a temp folder of this test file's own, removed when it ends. */
+const latestDir = fs.mkdtempSync(path.join(os.tmpdir(), 'e2e-probe-latest-'));
+test.after(() => fs.rmSync(latestDir, { recursive: true, force: true }));
+
+/** One `node scripts/e2e.mjs <args>`, its console echoed to stderr and kept. */
+function runSuite(args, env = {}) {
+  return new Promise((resolve, reject) => {
+    const child = spawn(process.execPath, [path.join(uiCheck, 'scripts', 'e2e.mjs'), ...args], {
+      cwd: uiCheck,
+      env: { ...process.env, ...env, E2E_LATEST_REPORT: path.join(latestDir, 'e2e.json') },
+      stdio: ['ignore', 'pipe', 'pipe'],
+    });
+    let output = '';
+    const keep = (chunk) => { output += chunk; process.stderr.write(chunk); };
+    child.stdout.on('data', keep);
+    child.stderr.on('data', keep);
+    child.on('error', reject);
+    child.on('close', (code) => resolve({ code, output }));
+  });
+}
+
+const runFolders = () => (fs.existsSync(runsRoot)
+  ? fs.readdirSync(runsRoot, { withFileTypes: true }).filter((e) => e.isDirectory()).map((e) => e.name)
+  : []);
+
+/** The one folder the run made under artifacts/e2e-runs. */
+function newFolder(before, label) {
+  const made = runFolders().filter((name) => !before.has(name));
+  assert.equal(made.length, 1, `${label}: the run writes one folder of its own under ${runsRoot}; new folders: ${made.join(', ') || 'none'}`);
+  return path.join(runsRoot, made[0]);
+}
+
+function readJson(file) {
+  try { return JSON.parse(fs.readFileSync(file, 'utf8')); } catch { return null; }
+}
+
+/** The API's port, from the "Now listening on: http://127.0.0.1:<port>" line in this run's API log. */
+function apiPort(dir, label) {
+  const log = path.join(dir, 'api.stdout.log');
+  const text = fs.existsSync(log) ? fs.readFileSync(log, 'utf8') : '';
+  const found = /Now listening on: http:\/\/(?:127\.0\.0\.1|0\.0\.0\.0):(\d+)/.exec(text);
+  assert.ok(found, `${label}: the run's API log ${log} says which port the API listened on`);
+  return Number(found[1]);
+}
+
+/** When the run's tests started and ended, from its Playwright JSON report. */
+function testWindow(dir, label) {
+  const report = readJson(path.join(dir, 'e2e.json'));
+  assert.ok(report?.stats?.startTime, `${label}: the run's Playwright report e2e.json is in ${dir}`);
+  const start = Date.parse(report.stats.startTime);
+  return { start, end: start + Number(report.stats.duration ?? 0), report };
+}
+
+const isLoopbackHost = (host) => host === '127.0.0.1' || host === 'localhost' || host === '[::1]';
+
+/**
+ * What probe.log in `dir` must hold; returns the two target URLs (health, loopback). Each failure names the line.
+ */
+function assertProbeLog(dir, label) {
+  const file = path.join(dir, 'probe.log');
+  assert.ok(fs.existsSync(file), `${label}: the run's folder ${dir} holds probe.log; it holds ${fs.readdirSync(dir).join(', ') || 'nothing'}`);
+  const lines = fs.readFileSync(file, 'utf8').split(/\r?\n/).filter((l) => l.trim() !== '');
+  assert.ok(lines.length > 0, `${label}: probe.log has lines`);
+
+  for (const line of lines) assert.doesNotMatch(line, SECRET, `${label}: no probe.log line holds a token, a password, the signing key or a connection string: "${line}"`);
+
+  const rows = lines.map((line, i) => {
+    const m = LINE.exec(line);
+    assert.ok(m, `${label}: probe.log line ${i + 1} reads "<UTC time> <target URL> <status or 'no answer'> <elapsed> ms": "${line}"`);
+    return { line, at: Date.parse(m[1]), target: m[2], status: m[3], elapsed: Number(m[4]) };
+  });
+
+  const port = apiPort(dir, label);
+  const targets = [...new Set(rows.map((r) => r.target))];
+  assert.equal(targets.length, 2, `${label}: probe.log has exactly two targets; it has ${targets.join(', ')}`);
+  const parsed = targets.map((t) => { try { return new URL(t); } catch { return null; } });
+  const health = targets.find((t, i) => parsed[i] && parsed[i].pathname === '/health' && Number(parsed[i].port) === port && isLoopbackHost(parsed[i].hostname));
+  const loopback = targets.find((t, i) => t !== health && parsed[i] && parsed[i].protocol === 'http:' && isLoopbackHost(parsed[i].hostname) && Number(parsed[i].port) !== port);
+  assert.ok(health, `${label}: one target is the API's GET /health on port ${port}; targets: ${targets.join(', ')}`);
+  assert.ok(loopback, `${label}: the other target is a loopback HTTP server of e2e.mjs's own, not the API's port ${port}; targets: ${targets.join(', ')}`);
+
+  const byTarget = (t) => rows.filter((r) => r.target === t);
+  const healthRows = byTarget(health);
+  assert.equal(healthRows[0].status, '200', `${label}: probe.log starts at the first 200 from /health; its first /health line is "${healthRows[0].line}"`);
+  const firstOk = healthRows[0].at;
+  const { start, end } = testWindow(dir, label);
+  assert.ok(firstOk <= start, `${label}: the first 200 from /health (${new Date(firstOk).toISOString()}) comes before the tests start (${new Date(start).toISOString()})`);
+
+  for (const [name, t] of [['/health', health], ['the loopback server', loopback]]) {
+    const own = byTarget(t);
+    assert.ok(Math.abs(own[0].at - firstOk) <= START_SLACK_MS, `${label}: ${name}'s lines start with the first 200 from /health (${new Date(firstOk).toISOString()}); its first is "${own[0].line}"`);
+    for (let i = 1; i < own.length; i++) {
+      const step = own[i].at - own[i - 1].at;
+      assert.ok(step >= 0 && step <= MAX_STEP_MS, `${label}: ${name}'s lines are at most about 500 ms apart; ${step} ms between "${own[i - 1].line}" and "${own[i].line}"`);
+    }
+    const last = own[own.length - 1];
+    assert.ok(last.at >= end, `${label}: ${name}'s lines run until the API was stopped, after the tests ended (${new Date(end).toISOString()}); its last is "${last.line}"`);
+  }
+  return { health, loopback, rows };
+}
+
+test('USER-2 · a failed e2e run leaves probe.log for /health and a loopback server of its own, and the console names each target\'s longest gap with its UTC start', { timeout: 20 * 60_000 }, async () => {
+  const before = new Set(runFolders());
+  const run = await runSuite(['--ignore-snapshots', 'evidence-probe'], { E2E_EVIDENCE_PROBE: '1' });
+  assert.ok(run.output.includes(PROBE_TITLE), 'the run reached Playwright and ran the probe (if not, the app or its database did not start: an environment failure, not this check)');
+  assert.notEqual(run.code, 0, 'the run fails, because the probe times out');
+  const dir = newFolder(before, 'failed run');
+
+  const { health, loopback, rows } = assertProbeLog(dir, 'failed run');
+
+  const consoleLines = run.output.split(/\r?\n/);
+  for (const [name, target] of [['/health', health], ['the loopback server', loopback]]) {
+    const named = consoleLines.find((l) => l.includes(target) && /longest gap/i.test(l) && ISO.test(l));
+    assert.ok(named, `failed run: the console names ${name} (${target})'s longest gap with its UTC start, on one line with "longest gap"`);
+    const at = Date.parse(ISO.exec(named)[0]);
+    const own = rows.filter((r) => r.target === target);
+    assert.ok(at >= own[0].at && at <= own[own.length - 1].at, `failed run: ${name}'s longest gap starts inside its probe.log lines: "${named}"`);
+  }
+});
+
+test('USER-2 · a passed e2e run leaves probe.log for /health and a loopback server of its own too', { timeout: 20 * 60_000 }, async () => {
+  const before = new Set(runFolders());
+  const run = await runSuite(['--ignore-snapshots', '-g', 'loopback.or.HTTPS.BASE_URL']);
+  assert.ok(run.output.includes(PASSING_TITLE), 'the run reached Playwright and ran the one passing guard (if not, the app or its database did not start: an environment failure, not this check)');
+  assert.equal(run.code, 0, 'the run passes');
+  const dir = newFolder(before, 'passed run');
+  const { report } = testWindow(dir, 'passed run');
+  assert.equal(report.stats.unexpected, 0, 'passed run: the report has no failed test');
+
+  assertProbeLog(dir, 'passed run');
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs b/tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs
index 7463105..c8f5e83 100644
--- a/tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs
+++ b/tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs
@@ -11,7 +11,13 @@
 // report (e2e.json), its HTML report (playwright-report/), its output folder (test-results/: error contexts, traces)
 // and the API process's stdout and stderr (api.stdout.log, api.stderr.log, also echoed to the console as before). No
 // run clears or writes into another run's folder. The JSON report is then copied to artifacts/test-results/e2e.json,
-// which the test ratchet and QA read.
+// which the test ratchet and QA read, or to E2E_LATEST_REPORT if set (a file path; scripts/*.test.mjs point it at a
+// temp file, so their short nested runs never replace the full suite's report).
+// Probe (F11/2, bug2-5.1): the run's folder also holds probe.log, a line every 500 ms for the API's GET /health and for
+// a loopback HTTP server this script starts itself (scripts/probe.mjs, its sockets on a thread of their own,
+// scripts/probe-worker.mjs), from /health's first 200 until the API has
+// stopped. A failed run then prints each target's longest gap with its UTC start, so a stall names its layer: both
+// targets stalling at once is the host's loopback path, /health alone is the API.
 // Secrets (the signing key, the seed accounts' shared password, the database password) are made at random for the
 // run and live only in the child processes' environments.
 import { spawn, spawnSync } from 'node:child_process';
@@ -20,6 +26,7 @@ import fs from 'node:fs';
 import net from 'node:net';
 import path from 'node:path';
 import { fileURLToPath } from 'node:url';
+import { longestGaps, startProbe, startProbeThread } from './probe.mjs';
 
 const DESIGN_NOW = '2026-11-23T10:00:00Z';
 const PLAYWRIGHT_IMAGE = 'mcr.microsoft.com/playwright:v1.65.1-noble';
@@ -29,7 +36,9 @@ const repo = path.resolve(uiCheck, '..', '..');
 const web = path.join(repo, 'src', 'Aries.Bookings.Web');
 const appDir = path.join(repo, 'artifacts', 'e2e-app');
 const runsRoot = path.join(repo, 'artifacts', 'e2e-runs');
-const latestReport = path.join(repo, 'artifacts', 'test-results', 'e2e.json');
+const latestReport = process.env.E2E_LATEST_REPORT
+  ? path.resolve(process.env.E2E_LATEST_REPORT)
+  : path.join(repo, 'artifacts', 'test-results', 'e2e.json');
 const playwrightArgs = process.argv.slice(2);
 const onWindows = process.platform === 'win32';
 const inDocker = process.platform !== 'linux' && process.env.E2E_DOCKER !== '0' && !playwrightArgs.includes('--ignore-snapshots');
@@ -130,16 +139,17 @@ function startApp(args, options, runDir) {
   return app;
 }
 
-async function waitForHealth(url, app, timeoutMs) {
+/**
+ * Waits for the first 200 from `url`, asked through the probe's thread, and returns that ask (when it was sent, its
+ * status, its elapsed ms): probe.log's first line.
+ */
+async function waitForHealth(url, app, ask, timeoutMs) {
   const until = Date.now() + timeoutMs;
   while (Date.now() < until) {
     if (app.exitCode !== null) throw new Error(`the app exited with ${app.exitCode} before /health answered`);
-    try {
-      const response = await fetch(url);
-      if (response.ok) return;
-    } catch {
-      // not listening yet
-    }
+    // Not listening yet is no answer; anything but 200 is not up yet.
+    const answer = await ask(url, 5_000).done;
+    if (answer.status === 200) return answer;
     await sleep(500);
   }
   throw new Error(`${url} did not answer 200 in ${timeoutMs / 1000} s`);
@@ -170,10 +180,17 @@ async function main() {
   appEnv.Auth__SigningKey = secret(48);
   appEnv.Seed__DemoPassword = seedSecret;
 
-  const app = startApp([path.join(appDir, 'Aries.Bookings.Api.dll')], { cwd: appDir, env: appEnv }, runDir);
+  const healthUrl = `http://127.0.0.1:${port}/health`;
+  const probeLog = path.join(runDir, 'probe.log');
+  let probeThread = null;
+  let probe = null;
+  let app = null;
   let status = 1;
   try {
-    await waitForHealth(`http://127.0.0.1:${port}/health`, app, 180_000);
+    probeThread = await startProbeThread();
+    app = startApp([path.join(appDir, 'Aries.Bookings.Api.dll')], { cwd: appDir, env: appEnv }, runDir);
+    const firstOk = await waitForHealth(healthUrl, app, probeThread.ask, 180_000);
+    probe = startProbe(probeLog, [healthUrl, probeThread.url], probeThread.ask, { target: healthUrl, ...firstOk });
     // The browser always sees http://127.0.0.1:<port>, a secure context (e2e C1, F3/2). In Docker, scripts/loopback.mjs
     // forwards that port inside the container to the app on the host (E2E_APP_ORIGIN).
     const testEnv = { ...process.env, BASE_URL: `http://127.0.0.1:${port}` };
@@ -190,8 +207,17 @@ async function main() {
         ], { env: testEnv })
       : runAsync('npx', ['playwright', 'test', ...playwrightArgs], { cwd: uiCheck, env: testEnv }));
   } finally {
-    await app.stop();
-    db.stop();
+    // The probe runs until the API has stopped, then ends; the loopback server goes on every path, probe or not.
+    try {
+      if (app) await app.stop();
+    } finally {
+      if (probe) {
+        const rows = await probe.stop();
+        if (status !== 0) for (const said of longestGaps(rows, path.relative(repo, probeLog).split(path.sep).join('/'))) console.error(said);
+      }
+      if (probeThread) await probeThread.stop();
+      db.stop();
+    }
     const report = path.join(runDir, 'e2e.json');
     if (fs.existsSync(report)) {
       fs.mkdirSync(path.dirname(latestReport), { recursive: true });
diff --git a/tests/Aries.Bookings.Web.UiCheck/scripts/probe-worker.mjs b/tests/Aries.Bookings.Web.UiCheck/scripts/probe-worker.mjs
new file mode 100644
index 0000000..fbcad17
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/scripts/probe-worker.mjs
@@ -0,0 +1,51 @@
+// F11/2: the probe's sockets, on a thread of their own (scripts/probe.mjs starts it). It runs the loopback HTTP server
+// and makes each ask the main thread sends, on a new connection. A socket call the host holds then holds this thread,
+// not the one that keeps the probe's clock, so probe.log keeps a line every 500 ms through a stall.
+import http from 'node:http';
+import { parentPort } from 'node:worker_threads';
+
+const asks = new Map();
+
+const server = http.createServer((request, response) => {
+  request.resume();
+  response.writeHead(200, { 'Content-Type': 'text/plain', Connection: 'close' });
+  response.end('ok');
+});
+
+server.once('error', (err) => parentPort.postMessage({ type: 'error', message: err.message }));
+server.listen(0, '127.0.0.1', () => {
+  parentPort.postMessage({ type: 'ready', url: `http://127.0.0.1:${server.address().port}/probe` });
+});
+
+function answer(id, status) {
+  const request = asks.get(id);
+  if (!asks.delete(id)) return;
+  request?.destroy();
+  parentPort.postMessage({ type: 'answer', id, status });
+}
+
+parentPort.on('message', (message) => {
+  if (message.type === 'ask') {
+    try {
+      const request = http.get(message.url, { agent: false, headers: { Connection: 'close' } }, (response) => {
+        response.resume();
+        response.on('end', () => answer(message.id, response.statusCode ?? null));
+        response.on('error', () => answer(message.id, null));
+      });
+      asks.set(message.id, request);
+      request.setTimeout(message.timeoutMs, () => answer(message.id, null));
+      request.on('error', () => answer(message.id, null));
+    } catch {
+      parentPort.postMessage({ type: 'answer', id: message.id, status: null });
+    }
+  } else if (message.type === 'cancel') {
+    answer(message.id, null);
+  } else if (message.type === 'stop') {
+    for (const id of [...asks.keys()]) answer(id, null);
+    server.closeAllConnections();
+    server.close(() => {
+      parentPort.postMessage({ type: 'stopped' });
+      parentPort.close();
+    });
+  }
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/scripts/probe.mjs b/tests/Aries.Bookings.Web.UiCheck/scripts/probe.mjs
new file mode 100644
index 0000000..15466a6
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/scripts/probe.mjs
@@ -0,0 +1,171 @@
+// F11/2 (bug2-5.1): the loopback probe of an e2e run. scripts/e2e.mjs starts a small HTTP server of its own on
+// 127.0.0.1 and, from the API's first 200 from GET /health until the API has stopped, asks both it and the API's
+// /health every 500 ms, each on a new connection (no keep-alive), and writes one line per ask to probe.log in the
+// run's folder:
+//
+//   <UTC time the ask was sent> <target URL> <status, or 'no answer'> <elapsed> ms
+//
+// A stall the API takes no part in (a host filter holding loopback connections) then shows on the server of its own
+// too. A line holds only a time, a loopback URL, a status and a number: never a header, a body, a token or a setting.
+//
+// The sockets (the server and every ask) live on a worker thread (scripts/probe-worker.mjs); this thread only keeps
+// the clock, times each ask out and writes the lines. The first e2e-probe run showed why: twice a socket call held
+// the one thread that did both for 10.0 s, and no ask was even sent until it let go, so the log had a 10 s hole where
+// it should have had twenty lines saying 'no answer'.
+import fs from 'node:fs';
+import { Worker } from 'node:worker_threads';
+
+export const PROBE_INTERVAL_MS = 500;
+/** How long one ask waits before its line says 'no answer'. */
+export const PROBE_TIMEOUT_MS = 10_000;
+/** At stop, how long the asks still in flight get to answer before they are given up. */
+const STOP_GRACE_MS = 2_000;
+
+const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms).unref());
+
+/**
+ * Starts the probe's thread with its loopback HTTP server (answers every request 200 at once, on a port of its own).
+ * Returns the server's URL, `ask(url)` and `stop()` (closes the server and ends the thread; safe to call twice).
+ */
+export async function startProbeThread() {
+  const worker = new Worker(new URL('./probe-worker.mjs', import.meta.url));
+  worker.unref();
+  const waiting = new Map();
+  let next = 0;
+  let stoppedMessage;
+  const stoppedSeen = new Promise((resolve) => (stoppedMessage = resolve));
+  const url = await new Promise((resolve, reject) => {
+    worker.once('error', reject);
+    worker.on('message', (message) => {
+      if (message.type === 'ready') resolve(message.url);
+      else if (message.type === 'error') reject(new Error(`the probe's loopback server did not start: ${message.message}`));
+      else if (message.type === 'answer') waiting.get(message.id)?.(message.status);
+      else if (message.type === 'stopped') stoppedMessage();
+    });
+  });
+  worker.on('error', (err) => console.error(`e2e: the probe's thread failed (${err.message}); its asks now read 'no answer'`));
+
+  /**
+   * One GET of `url` on a new connection. `done` resolves (never rejects) with when it was sent, the status (null for
+   * no answer: refused, reset, or nothing within `timeoutMs`) and the ms until it answered or was given up, all on
+   * this thread's clock. `cancel()` gives up at once.
+   */
+  const ask = (target, timeoutMs = PROBE_TIMEOUT_MS) => {
+    const id = next++;
+    const at = Date.now();
+    const started = performance.now();
+    let settle;
+    const done = new Promise((resolve) => {
+      const timer = setTimeout(() => settle(null), timeoutMs);
+      timer.unref();
+      settle = (status) => {
+        if (!waiting.delete(id)) return;
+        clearTimeout(timer);
+        resolve({ at, status, elapsed: Math.round(performance.now() - started) });
+      };
+      waiting.set(id, settle);
+    });
+    try {
+      worker.postMessage({ type: 'ask', id, url: target, timeoutMs });
+    } catch {
+      settle(null);
+    }
+    return {
+      done,
+      cancel: () => {
+        settle(null);
+        try { worker.postMessage({ type: 'cancel', id }); } catch { /* the thread has ended */ }
+      },
+    };
+  };
+
+  let stopped = null;
+  const stop = () => (stopped ??= (async () => {
+    for (const settle of [...waiting.values()]) settle(null);
+    try { worker.postMessage({ type: 'stop' }); } catch { /* the thread has ended */ }
+    await Promise.race([stoppedSeen, sleep(2_000)]);
+    await worker.terminate();
+  })());
+
+  return { url, ask, stop };
+}
+
+const line = (target, { at, status, elapsed }) => `${new Date(at).toISOString()} ${target} ${status ?? 'no answer'} ${elapsed} ms`;
+
+/**
+ * Starts probing `targets` with `ask` every PROBE_INTERVAL_MS into `file`. `first` (optional) is an ask already made,
+ * written as its target's first line: the run's first 200 from /health. `stop()` (call it once the API has stopped)
+ * makes one last ask of each target, gives any ask still in flight STOP_GRACE_MS, then gives it up (its line says
+ * 'no answer'), and resolves with every target's rows once probe.log is complete and closed.
+ */
+export function startProbe(file, targets, ask, first = null) {
+  const out = fs.createWriteStream(file);
+  const rows = new Map(targets.map((t) => [t, []]));
+  // Per target, lines are written in the order the asks were sent, whenever each answers.
+  const chains = new Map(targets.map((t) => [t, Promise.resolve()]));
+  const inFlight = new Set();
+  const record = (target, row) => {
+    rows.get(target).push(row);
+    out.write(`${line(target, row)}\n`);
+  };
+  if (first) record(first.target, first);
+
+  const tick = () => {
+    for (const target of targets) {
+      const one = ask(target);
+      inFlight.add(one);
+      chains.set(target, chains.get(target).then(() => one.done).then((row) => {
+        inFlight.delete(one);
+        record(target, row);
+      }));
+    }
+  };
+  tick();
+  const timer = setInterval(tick, PROBE_INTERVAL_MS);
+  timer.unref();
+
+  let stopped = null;
+  const stop = () => (stopped ??= (async () => {
+    clearInterval(timer);
+    tick();
+    const all = () => Promise.all(chains.values());
+    await Promise.race([all(), sleep(STOP_GRACE_MS)]);
+    for (const one of inFlight) one.cancel();
+    await all();
+    await new Promise((resolve) => out.end(resolve));
+    return rows;
+  })());
+  return { stop };
+}
+
+/**
+ * Each target's longest time between two answers (arrival to arrival) and when it started (the earlier answer's
+ * arrival), as one console line each. A target with fewer than two answers says so.
+ */
+export function longestGaps(rows, file) {
+  const said = [];
+  for (const [target, own] of rows) {
+    const answered = own.filter((r) => r.status !== null).map((r) => r.at + r.elapsed).sort((a, b) => a - b);
+    const unanswered = own.length - answered.length;
+    if (own.length === 0) {
+      said.push(`e2e: probe ${target}: longest gap unknown, the probe made no ask`);
+      continue;
+    }
+    if (answered.length < 2) {
+      said.push(`e2e: probe ${target}: longest gap ${own[own.length - 1].at - own[0].at} ms from ${new Date(own[0].at).toISOString()}, ` +
+        `${answered.length === 0 ? 'no answer at all' : 'one answer only'} (${own.length} asks; ${file})`);
+      continue;
+    }
+    let gap = -1;
+    let from = answered[0];
+    for (let i = 1; i < answered.length; i++) {
+      if (answered[i] - answered[i - 1] > gap) {
+        gap = answered[i] - answered[i - 1];
+        from = answered[i - 1];
+      }
+    }
+    said.push(`e2e: probe ${target}: longest gap ${gap} ms between two answers, from ${new Date(from).toISOString()} ` +
+      `(${own.length} asks, ${unanswered} with no answer; ${file})`);
+  }
+  return said;
+}
diff --git a/tests/Aries.Bookings.Web.UiCheck/support/app.ts b/tests/Aries.Bookings.Web.UiCheck/support/app.ts
index ea25c2c..b220319 100644
--- a/tests/Aries.Bookings.Web.UiCheck/support/app.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/support/app.ts
@@ -29,19 +29,107 @@ export async function preparePage(page: Page) {
 // with that worker's stored session, the opaque value the app itself wrote under `aries.session`.
 const sessions = new Map<Role, string>();
 
+// F11/2 (bug2-5.2): the sign-in page's load and the wait for the demo-picker button each get a limit of their own,
+// well inside the 30 s test, so a held request reads as the request and not as a test timeout.
+const SIGN_IN_STEP_MS = 10_000;
+
+type Pending = { method: string; origin: string; path: string; sentAt: number; answered: number | null };
+type Failed = Pending & { failedAt: number; why: string };
+
+/**
+ * Tracks `page`'s requests from now on: `waiting()` lists those to the sign-in page's own origin (the origin of its
+ * first navigation) that have neither finished nor failed, `failed()` those that failed. Each keeps the origin and path it was sent with (a route
+ * may send it on elsewhere), the path only (a query could carry a value that must not reach a log).
+ */
+function trackRequests(page: Page) {
+  const pending = new Map<Request, Pending>();
+  const failures: Failed[] = [];
+  let origin: string | null = null;
+  let firstNavigation: string | null = null;
+  page.on('request', (request) => {
+    const url = new URL(request.url());
+    if (firstNavigation === null && request.isNavigationRequest()) {
+      firstNavigation = url.href;
+      origin = url.origin;
+    }
+    pending.set(request, { method: request.method(), origin: url.origin, path: url.pathname, sentAt: Date.now(), answered: null });
+  });
+  page.on('response', (response) => {
+    const entry = pending.get(response.request());
+    if (entry) entry.answered = response.status();
+  });
+  page.on('requestfinished', (request) => void pending.delete(request));
+  page.on('requestfailed', (request) => {
+    const entry = pending.get(request);
+    pending.delete(request);
+    if (entry) failures.push({ ...entry, failedAt: Date.now(), why: request.failure()?.errorText ?? 'no reason given' });
+  });
+  // Before any navigation there is no origin yet, so every request is listed.
+  const sameOrigin = (entry: Pending) => origin === null || entry.origin === origin;
+  return {
+    signInUrl: () => firstNavigation,
+    waiting: (): Pending[] => [...pending.values()].filter(sameOrigin),
+    failed: (): Failed[] => failures.filter(sameOrigin),
+  };
+}
+
+/**
+ * One error naming the role, the step, the page URL and every same-origin request still waiting, one per line, then
+ * any that failed (a request that failed was not held: it is no answer only while it waits).
+ */
+function heldSignInError(role: Role, step: string, page: Page, requests: ReturnType<typeof trackRequests>, cause: unknown): Error {
+  const now = Date.now();
+  const shown = page.url();
+  const url = shown && shown !== 'about:blank' ? shown : (requests.signInUrl() ?? shown);
+  const why = cause instanceof Error ? cause.message.split('\n')[0] : String(cause);
+  const waiting = requests.waiting().sort((a, b) => a.sentAt - b.sentAt);
+  const lines = waiting.map((r) => {
+    const seconds = ((now - r.sentAt) / 1000).toFixed(1);
+    return r.answered === null
+      ? `  ${r.method} ${r.path} · sent, no answer after ${seconds} s`
+      : `  ${r.method} ${r.path} · answered ${r.answered}, body not finished after ${seconds} s`;
+  });
+  const failed = requests.failed().map((r) => {
+    const seconds = ((r.failedAt - r.sentAt) / 1000).toFixed(1);
+    return `  ${r.method} ${r.path} · failed ${seconds} s after it was sent (${r.why})`;
+  });
+  return new Error(
+    `signing in as ${role} through the demo picker: ${step} did not finish within ${SIGN_IN_STEP_MS / 1000} s at ${url} (${why}); ` +
+      (lines.length > 0 ? `same-origin requests still waiting:\n${lines.join('\n')}` : 'no same-origin request was still waiting') +
+      (failed.length > 0 ? `\nsame-origin requests that failed:\n${failed.join('\n')}` : ''),
+  );
+}
+
 async function signInThroughPicker(browser: Browser, role: Role): Promise<string> {
   const context = await browser.newContext(contextOptions);
+  let failed = false;
   try {
     const page = await context.newPage();
     await preparePage(page);
-    await page.goto('/sign-in');
+    const requests = trackRequests(page);
+    try {
+      await page.goto('/sign-in', { timeout: SIGN_IN_STEP_MS });
+    } catch (e) {
+      throw heldSignInError(role, 'the /sign-in page load', page, requests, e);
+    }
     await assertSecureContext(page);
-    await page.locator('[data-region="demo-picker"]').getByRole('button', { name: new RegExp(`Sign in as ${role}`) }).click();
+    const button = page.locator('[data-region="demo-picker"]').getByRole('button', { name: new RegExp(`Sign in as ${role}`) });
+    try {
+      await button.waitFor({ state: 'visible', timeout: SIGN_IN_STEP_MS });
+    } catch (e) {
+      throw heldSignInError(role, `the wait for the demo picker's 'Sign in as ${role}' button`, page, requests, e);
+    }
+    await button.click();
     const stored = await waitForStoredSession(page, role, 10_000);
     expect(stored, `the demo picker signed in as ${role}`).toBeTruthy();
     return stored;
+  } catch (e) {
+    failed = true;
+    throw e;
   } finally {
-    await context.close();
+    // A failed close must not replace the error that says why the sign-in failed.
+    if (failed) await context.close().catch(() => undefined);
+    else await context.close();
   }
 }
 
@@ -208,13 +296,30 @@ export async function accessibilityProblems(page: Page, where: string): Promise<
     start.remove();
   });
   await page.keyboard.press('Tab');
-  const focus = await page.evaluate(() => {
+  // F11 (criteria F4-6.1, F4-6.5; design-system C10): on a signed-in screen (a session held under `aries.session`) the
+  // one Tab from the top must land on the app-shell's "Skip to main content" link, drawn with a solid outline of at
+  // least 2 px; any other first stop is a line. A page with no session (sign-in, or a probe page with no storage)
+  // keeps the plain check: something takes focus and shows a visible 2 px outline.
+  const focus = await page.evaluate((key) => {
+    let signedIn = false;
+    try {
+      signedIn = sessionStorage.getItem(key) !== null;
+    } catch {
+      signedIn = false;
+    }
     const el = document.activeElement as HTMLElement | null;
-    if (!el || el === document.body) return 'nothing took focus';
+    if (!el || el === document.body) return signedIn ? 'nothing took focus, not the "Skip to main content" link' : 'nothing took focus';
+    const what = `${el.tagName.toLowerCase()} "${(el.textContent ?? '').replace(/\s+/g, ' ').trim().slice(0, 40)}"`;
     const style = getComputedStyle(el);
-    const outline = style.outlineStyle !== 'none' && parseFloat(style.outlineWidth) >= 2;
-    return outline ? null : `${el.tagName.toLowerCase()} "${(el.textContent ?? '').trim().slice(0, 40)}" has no visible 2 px outline`;
-  });
+    const width = parseFloat(style.outlineWidth);
+    if (signedIn) {
+      const isSkip = el.tagName === 'A' && (el.textContent ?? '').replace(/\s+/g, ' ').trim() === 'Skip to main content';
+      if (!isSkip) return `the first Tab reached ${what}, not the "Skip to main content" link`;
+      return style.outlineStyle === 'solid' && width >= 2 ? null : `${what} has no solid 2 px outline (${style.outlineStyle} ${style.outlineWidth})`;
+    }
+    const outline = style.outlineStyle !== 'none' && width >= 2;
+    return outline ? null : `${what} has no visible 2 px outline`;
+  }, SESSION_KEY);
   if (focus) found.push(`${where} · focus: ${focus}`);
   return found;
 }
diff --git a/tests/ratchet.rulings.txt b/tests/ratchet.rulings.txt
index 6f492c5..ac10690 100644
--- a/tests/ratchet.rulings.txt
+++ b/tests/ratchet.rulings.txt
@@ -1,2 +1,12 @@
 baseline:admin-resource · David, 2026-11-19 · "baseline: admin-resource" (after "they look fine to me" on the 12 OLD/NEW shots: F4's block form)
 baseline:find · David, 2026-11-19 · "baseline: find" (find · empty · 1440: run 1 baselined the wire value VideoConference; F4/11 fixed the words)
+baseline:find · David, 2026-11-20 · "baseline: find" (F11 app shell; ruled before seeing the shots; covers the shell's header only)
+baseline:book · David, 2026-11-20 · "baseline: book" (F11 app shell; ruled before seeing the shots; covers the shell's header only)
+baseline:my-bookings · David, 2026-11-20 · "baseline: my-bookings" (F11 app shell; ruled before seeing the shots; covers the shell's header only)
+baseline:booking · David, 2026-11-20 · "baseline: booking" (F11 app shell; ruled before seeing the shots; covers the shell's header only)
+baseline:admin-users · David, 2026-11-20 · "baseline: admin-users" (F11 app shell; ruled before seeing the shots; covers the shell's header only)
+baseline:admin-resources · David, 2026-11-20 · "baseline: admin-resources" (F11 app shell; ruled before seeing the shots; covers the shell's header only)
+baseline:admin-resource · David, 2026-11-20 · "baseline: admin-resource" (F11 app shell; ruled before seeing the shots; covers the shell's header only)
+baseline:not-found · David, 2026-11-20 · "baseline: not-found" (F11 app shell; ruled before seeing the shots; covers the shell's header only)
+baseline:sign-in · David, 2026-11-20 · "Fix now (Recommended)" (F11 review R3: kit body margin fixed so the shell bar runs edge to edge; every page moves 8 px)
+baseline:find,book,my-bookings,booking,admin-users,admin-resources,admin-resource,not-found · David, 2026-11-20 · "Fix now (Recommended)" (widens his F11 header-only rulings to the 8 px body-margin shift of review R3)
diff --git a/tests/rule-counts.json b/tests/rule-counts.json
index 0e91d7d..0526b35 100644
--- a/tests/rule-counts.json
+++ b/tests/rule-counts.json
@@ -1,5 +1,5 @@
 {
-  "A11Y-1": 28,
+  "A11Y-1": 48,
   "API-1": 17,
   "API-2": 11,
   "API-3": 31,
@@ -18,7 +18,7 @@
   "RES-3": 37,
   "RES-5": 60,
   "USER-1": 68,
-  "USER-2": 114,
+  "USER-2": 131,
   "USER-3": 57,
   "UX-1": 72,
   "UX-2": 43,
```
