# Review packet 1 · F11 · App shell

HEAD 0087430fb6a5006c086431bf1c50cb8d777b4333 · main 3213c73 · merge-base 3213c73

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
  attempts: 3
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

- F11/1 · code · open · book-loading-header-has-no-resource-until-held-read-answers · criteria F11-1.1 (tightens), F11-1.2 (tightens) · docs/trace/F11/findings/1.json
- F11/2 · environment · waiting · e2e-host-cross-process-stall-on-10s-grid-not-api-code · criteria F11-2.1 (tightens), F11-2.2 (adds), F11-2.3 (tightens) · docs/trace/F11/findings/2.json
- F11/3 · test · open · journey-reach-counts-shared-list-against-seed-total-on-shared-db · criteria F11-3.1 (tightens), F11-3.2 (tightens), F11-3.3 (tightens) · docs/trace/F11/findings/3.json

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
```

## Diff stat

```text
 docs/context/20261120-020110-f11-finding-1.md                                                                                 |  34 ++++++
 docs/context/20261120-023306-f11-finding-2.md                                                                                 |  36 ++++++
 docs/context/20261120-024148-f11-finding-3.md                                                                                 |  35 ++++++
 docs/plans/build.dag.yaml                                                                                                     |   4 +-
 docs/trace/F11/findings/1-evidence.md                                                                                         |  39 +++++++
 docs/trace/F11/findings/1-evidence/api.stderr.log                                                                             |   0
 docs/trace/F11/findings/1-evidence/api.stdout.log                                                                             |   8 ++
 docs/trace/F11/findings/1-evidence/e2e.log                                                                                    | 287 +++++++++++++++++++++++++++++++++++++++++++++++
 "docs/trace/F11/findings/1-evidence/parity-book-book-\302\267-loading-\302\267-1440-1440.error-context.md"                    | 242 +++++++++++++++++++++++++++++++++++++++
 "docs/trace/F11/findings/1-evidence/parity-book-book-\302\267-loading-\302\267-390-390.error-context.md"                      | 242 +++++++++++++++++++++++++++++++++++++++
 docs/trace/F11/findings/1.json                                                                                                |  71 ++++++++++++
 docs/trace/F11/findings/2-evidence.md                                                                                         |  44 ++++++++
 docs/trace/F11/findings/2-evidence/api.stderr.log                                                                             |   0
 docs/trace/F11/findings/2-evidence/api.stdout.log                                                                             |   8 ++
 docs/trace/F11/findings/2-evidence/e2e.log                                                                                    | 274 +++++++++++++++++++++++++++++++++++++++++++++
 "docs/trace/F11/findings/2-evidence/parity-admin-resource-admin-resource-\302\267-ready-\302\267-1440-1440.error-context.md"  | 122 ++++++++++++++++++++
 .../trace/F11/findings/2-evidence/parity-admin-resources-admin-resources-\302\267-ready-\302\267-1440-1440.error-context.md"  |  39 +++++++
 docs/trace/F11/findings/2.json                                                                                                |  90 +++++++++++++++
 docs/trace/F11/findings/3-evidence.md                                                                                         |  31 +++++
 docs/trace/F11/findings/3-evidence/api.stderr.log                                                                             |   0
 docs/trace/F11/findings/3-evidence/api.stdout.log                                                                             |   8 ++
 docs/trace/F11/findings/3-evidence/e2e.log                                                                                    | 319 ++++++++++++++++++++++++++++++++++++++++++++++++++++
 docs/trace/F11/findings/3-evidence/journeys-app-shell-A11Y-1--c612d-irst-control-not-a-nav-link-journeys.error-context.md     | 395 ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
 docs/trace/F11/findings/3-evidence/journeys-app-shell-USER-2--9b795-th-no-GET-api-bookings-sent-journeys.error-context.md     | 404 ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
 docs/trace/F11/findings/3.json                                                                                                |  86 ++++++++++++++
 docs/trace/F11/gates.log                                                                                                      |  57 ++++++++++
 docs/trace/F11/prompts/01-web-tester.md                                                                                       |  86 ++++++++++++++
 docs/trace/F11/prompts/02-web-builder.md                                                                                      |  94 ++++++++++++++++
 docs/trace/F11/prompts/03-investigator.md                                                                                     |  56 ++++++++++
 docs/trace/F11/prompts/04-web-tester.md                                                                                       |  61 ++++++++++
 docs/trace/F11/prompts/05-web-tester.md                                                                                       |  18 +++
 docs/trace/F11/prompts/06-web-builder.md                                                                                      |  48 ++++++++
 docs/trace/F11/prompts/07-investigator.md                                                                                     |  36 ++++++
 docs/trace/F11/prompts/08-investigator.md                                                                                     |  33 ++++++
 docs/trace/F11/prompts/09-web-tester.md                                                                                       |  53 +++++++++
 docs/trace/F11/prompts/10-web-tester.md                                                                                       |  20 ++++
 src/Aries.Bookings.Web/src/app/app.config.ts                                                                                  |   4 +-
 src/Aries.Bookings.Web/src/app/app.routes.ts                                                                                  |  26 +++--
 src/Aries.Bookings.Web/src/app/app.spec.ts                                                                                    |  64 +++++++++++
 src/Aries.Bookings.Web/src/app/features/bookings/book/book.html                                                               |   4 +-
 src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts                                                            |  95 +++++++++++++++-
 src/Aries.Bookings.Web/src/app/features/bookings/book/book.ts                                                                 |  10 ++
 src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html                                                         |   4 +-
 src/Aries.Bookings.Web/src/app/features/bookings/find/find.html                                                               |   7 +-
 src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html                                                 |   4 +-
 src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html                                                    |   4 +-
 src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html                                          |   4 +-
 src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html                                        |   4 +-
 src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html                                                    |   4 +-
 src/Aries.Bookings.Web/src/app/shell/shell.html                                                                               |  20 ++++
 src/Aries.Bookings.Web/src/app/shell/shell.spec.ts                                                                            | 230 ++++++++++++++++++++++++++++++++++++++
 src/Aries.Bookings.Web/src/app/shell/shell.ts                                                                                 |  60 ++++++++++
 tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts                                                                   | 260 ++++++++++++++++++++++++++++++++++++++++++
 tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts                                                                          |  26 +++++
 tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts                                                                   |  16 +--
 tests/Aries.Bookings.Web.UiCheck/support/app.ts                                                                               |  27 ++++-
 tests/ratchet.rulings.txt                                                                                                     |   8 ++
 57 files changed, 4215 insertions(+), 46 deletions(-)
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
diff --git a/docs/plans/build.dag.yaml b/docs/plans/build.dag.yaml
index 186a13e..ab0f2cd 100644
--- a/docs/plans/build.dag.yaml
+++ b/docs/plans/build.dag.yaml
@@ -360,8 +360,8 @@ nodes:
   parallel_safe: false
   migrations: false
   budget: 1.5h
-  status: pending
-  attempts: 0
+  status: in_progress
+  attempts: 3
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
index 0000000..ef49c14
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
+  "status": "open",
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
index 0000000..fc1a5ab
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
+  "status": "waiting",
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
index 0000000..ff5c4b1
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
+  "status": "open",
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
diff --git a/docs/trace/F11/gates.log b/docs/trace/F11/gates.log
new file mode 100644
index 0000000..2f2a41b
--- /dev/null
+++ b/docs/trace/F11/gates.log
@@ -0,0 +1,57 @@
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
diff --git a/src/Aries.Bookings.Web/src/app/app.config.ts b/src/Aries.Bookings.Web/src/app/app.config.ts
index c83a7be..a5eecda 100644
--- a/src/Aries.Bookings.Web/src/app/app.config.ts
+++ b/src/Aries.Bookings.Web/src/app/app.config.ts
@@ -1,6 +1,6 @@
 import { provideHttpClient, withInterceptors } from '@angular/common/http';
 import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
-import { provideRouter, withComponentInputBinding } from '@angular/router';
+import { provideRouter, withComponentInputBinding, withRouterConfig } from '@angular/router';
 import { routes } from './app.routes';
 import { clientInterceptor } from './core/api/client.interceptor';
 import { authInterceptor } from './core/auth/auth.interceptor';
@@ -11,7 +11,7 @@ import { idempotencyInterceptor } from './core/write/idempotency.interceptor';
 export const appConfig: ApplicationConfig = {
   providers: [
     provideBrowserGlobalErrorListeners(),
-    provideRouter(routes, withComponentInputBinding()),
+    provideRouter(routes, withComponentInputBinding(), withRouterConfig({ onSameUrlNavigation: 'reload' })),
     provideHttpClient(withInterceptors([clientInterceptor, authInterceptor, idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
   ],
 };
diff --git a/src/Aries.Bookings.Web/src/app/app.routes.ts b/src/Aries.Bookings.Web/src/app/app.routes.ts
index 37e48a1..0f07111 100644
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
+      { path: 'find', component: Find, runGuardsAndResolvers: 'always', canActivate: [authGuard], title: 'Find · Aries bookings' },
+      { path: 'book', component: Book, runGuardsAndResolvers: 'always', canActivate: [authGuard], title: 'Book · Aries bookings' },
+      { path: 'bookings', component: MyBookings, runGuardsAndResolvers: 'always', canActivate: [authGuard], title: 'My bookings · Aries bookings' },
+      { path: 'bookings/:id', component: BookingDetail, runGuardsAndResolvers: 'always', canActivate: [authGuard], title: 'Booking · Aries bookings' },
+      { path: 'admin/users', component: AdminUsers, runGuardsAndResolvers: 'always', canActivate: [authGuard, roleGuard('Admin')], title: 'Users · Aries bookings' },
+      { path: 'admin/resources', component: AdminResources, runGuardsAndResolvers: 'always', canActivate: [authGuard, roleGuard('Admin')], title: 'Resources · Aries bookings' },
+      { path: 'admin/resources/:id', component: AdminResource, runGuardsAndResolvers: 'always', canActivate: [authGuard, roleGuard('Admin')], title: 'Resource · Aries bookings' },
+      { path: 'forbidden', component: NotFound, runGuardsAndResolvers: 'always', canActivate: [authGuard], data: { forbidden: true }, title: 'No access · Aries bookings' },
+      { path: '**', component: NotFound, title: 'Not found · Aries bookings' },
+    ],
+  },
 ];
diff --git a/src/Aries.Bookings.Web/src/app/app.spec.ts b/src/Aries.Bookings.Web/src/app/app.spec.ts
index ffb5a27..1f94986 100644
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
@@ -7,4 +19,56 @@ describe('App', () => {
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
+    it('USER-2 · when the session ends the app stops drawing the app-shell: /find then lands on /sign-in with none', async () => {
+      TestBed.inject(SessionStore).set(sam);
+      const fixture = await at('/find');
+      expect(fixture.debugElement.query(By.directive(Shell)), 'the app-shell while signed in').not.toBeNull();
+
+      TestBed.inject(SessionStore).clear();
+      await TestBed.inject(Router).navigateByUrl('/find');
+      fixture.detectChanges();
+      await fixture.whenStable();
+      fixture.detectChanges();
+
+      expect(TestBed.inject(Router).url).toBe('/sign-in?returnUrl=%2Ffind');
+      expect(fixture.debugElement.query(By.directive(Shell)), 'the app-shell after the session ended').toBeNull();
+    });
+  });
 });
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/book/book.html b/src/Aries.Bookings.Web/src/app/features/bookings/book/book.html
index 15cd00a..cb2f3dd 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/book/book.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/book/book.html
@@ -21,7 +21,7 @@
   }
 </ng-template>
 
-<main class="s-page" id="main-book">
+<div class="s-page" id="main-book">
   <div class="s-stack-loose">
     <div class="s-stack" data-region="page-header" data-req="">
       <header class="k-page-header" data-comp="page-header · layout · default">
@@ -252,4 +252,4 @@
       </div>
     }
   </div>
-</main>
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
index 8d14908..c0164b6 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html
@@ -20,7 +20,7 @@
   <p class="k-field__error" [id]="id"><ng-container *ngTemplateOutlet="alertIcon" />{{ words }}</p>
 </ng-template>
 
-<main class="s-page" id="main-booking">
+<div class="s-page" id="main-booking">
   <div class="s-stack-loose">
     <div class="s-stack" data-region="page-header" data-req="">
       <header class="k-page-header" data-comp="page-header · layout · default">
@@ -349,4 +349,4 @@
       </section>
     }
   </div>
-</main>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/find/find.html b/src/Aries.Bookings.Web/src/app/features/bookings/find/find.html
index 6cae3fc..e5ea451 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/find/find.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/find/find.html
@@ -11,7 +11,7 @@
   <span class="k-icon" data-icon="circle-check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="m16 9-5.5 5.5L8 12" /></svg></span>
 </ng-template>
 
-<main class="s-page" id="main-find">
+<div class="s-page" id="main-find">
   <div class="s-stack-loose">
     <div class="s-stack-tight" data-region="page-header" data-req="">
       <header class="k-page-header" data-comp="page-header · layout · default">
@@ -186,7 +186,8 @@
                     @if (slot) {
                       <div class="k-resource-card__actions">
                         <a class="k-button" routerLink="/book"
-                          [queryParams]="{ resourceId: result.resource.id, start: slot.start, end: slot.end, attendees: slot.people }">Book {{ result.resource.name }}, {{ result.resource.seats }} seats</a>
+                          [queryParams]="{ resourceId: result.resource.id, start: slot.start, end: slot.end, attendees: slot.people }"
+                          [state]="{ resource: result.resource }">Book {{ result.resource.name }}, {{ result.resource.seats }} seats</a>
                       </div>
                     }
                   </article>
@@ -198,4 +199,4 @@
       }
     </section>
   </div>
-</main>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
index 238be29..a156649 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
@@ -36,7 +36,7 @@
   }
 </ng-template>
 
-<main class="s-page" id="main-my-bookings">
+<div class="s-page" id="main-my-bookings">
   <div class="s-stack-loose">
     <div class="s-stack" data-region="page-header" data-req="">
       <header class="k-page-header" data-comp="page-header · layout · default">
@@ -109,4 +109,4 @@
       }
     </section>
   </div>
-</main>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html b/src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html
index a224c21..3d852b2 100644
--- a/src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html
+++ b/src/Aries.Bookings.Web/src/app/features/not-found/not-found/not-found.html
@@ -1,4 +1,4 @@
-<main class="s-page" id="main-not-found">
+<div class="s-page" id="main-not-found">
   <div class="s-stack-loose s-measure">
     <div class="s-stack" data-region="page-header" data-req="">
       <header class="k-page-header" data-comp="page-header · layout · default">
@@ -24,4 +24,4 @@
       </section>
     </div>
   </div>
-</main>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html b/src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html
index 1e63657..6f6dfd9 100644
--- a/src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html
+++ b/src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html
@@ -46,7 +46,7 @@
   </table>
 </ng-template>
 
-<main class="s-page" id="main-admin-resource">
+<div class="s-page" id="main-admin-resource">
   <div class="s-stack-loose">
     <div class="s-stack" data-region="page-header" data-req="">
       <header class="k-page-header" data-comp="page-header · layout · default">
@@ -435,4 +435,4 @@
       }
     }
   </div>
-</main>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html b/src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html
index 8ee9291..4f6d835 100644
--- a/src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html
+++ b/src/Aries.Bookings.Web/src/app/features/resources/admin-resources/admin-resources.html
@@ -8,7 +8,7 @@
   <span class="k-icon" data-icon="check" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5" /></svg></span>
 </ng-template>
 
-<main class="s-page" id="main-admin-resources">
+<div class="s-page" id="main-admin-resources">
   <div class="s-stack-loose">
     <div class="s-stack" data-region="page-header" data-req="">
       <header class="k-page-header" data-comp="page-header · layout · default">
@@ -243,4 +243,4 @@
       </section>
     }
   </div>
-</main>
+</div>
diff --git a/src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html b/src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html
index c02122d..f316090 100644
--- a/src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html
+++ b/src/Aries.Bookings.Web/src/app/features/users/admin-users/admin-users.html
@@ -23,7 +23,7 @@
   </div>
 </ng-template>
 
-<main class="s-page" id="main-admin-users">
+<div class="s-page" id="main-admin-users">
   <div class="s-stack-loose">
     <div class="s-stack" data-region="page-header" data-req="">
       <header class="k-page-header" data-comp="page-header · layout · default">
@@ -242,4 +242,4 @@
       </section>
     }
   </div>
-</main>
+</div>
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
index 0000000..04f0fab
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts
@@ -0,0 +1,260 @@
+import AxeBuilder from '@axe-core/playwright';
+import { Page, Response, expect, test } from '@playwright/test';
+import { SESSION_KEY, preparePage, signedInAs, waitForStoredSession } from '../support/app';
+import { apiGet, priya, requestsTo, sam, seedBooking } from '../support/bookings';
+import { resource } from '../support/fixture';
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
diff --git a/tests/Aries.Bookings.Web.UiCheck/support/app.ts b/tests/Aries.Bookings.Web.UiCheck/support/app.ts
index ea25c2c..a393920 100644
--- a/tests/Aries.Bookings.Web.UiCheck/support/app.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/support/app.ts
@@ -208,13 +208,30 @@ export async function accessibilityProblems(page: Page, where: string): Promise<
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
index 6f492c5..d1434c5 100644
--- a/tests/ratchet.rulings.txt
+++ b/tests/ratchet.rulings.txt
@@ -1,2 +1,10 @@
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
```
