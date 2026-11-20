# 02 · web-builder · F11 · green · round 1

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD fbb687f)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
`app/shell/`, as ruled on finding F4/6. Contracts: design-system C7 and C10 (landmarks), web-architecture C3
(`shell/`), C5 (nav by role), C6 (sign-out), screens C3 composition, and the `app-shell` snippets in
`docs/design/screens/_preamble.md` (member and admin; main ids `main-member` / `main-admin`).

## Acceptance

- Given the seeded e2e app signed in as Sam (Member) with GET /api/bookings held, When /bookings is in its loading
  state and one Tab is pressed from the top at 1440 and 390, Then "Skip to main content" has focus with a solid
  outline of at least 2 px, and every my-bookings axe state returns [] (F4-6.1)
- Given Sam on /bookings and Priya (Admin) on /admin/resources at 1440, When each page has loaded, Then there is
  exactly one main landmark holding every data-region, one header with a nav named Primary whose links are exactly
  Find, My bookings, Activity for Sam and Find, My bookings, All bookings, Resources, Users, Utilisation, Activity for
  Priya, aria-current="page" on the current one, "Sam Okafor · Member" or "Priya Shah · Admin", and a Sign out
  button; axe reports no landmark-* violation (F4-6.2)
- Given Sam on /bookings ready at 390, When Tab focuses the skip link and Enter is pressed, Then focus moves to the
  shell's main and the next Tab reaches the first focusable element in the booking-list region, not a nav link
  (F4-6.3)
- Given Sam on /bookings, When he clicks Sign out and then opens /bookings, Then sessionStorage holds no session, he
  lands on /sign-in with no shell drawn, and /bookings redirects to /sign-in?returnUrl=%2Fbookings with no GET
  /api/bookings sent (F4-6.4)
- Given the shell built and David's baseline rulings for each changed screen, When the e2e suite runs with
  baselines, Then every A11Y-1 axe test (sign-in, find, book, my-bookings, booking, admin-users, admin-resources,
  admin-resource, not-found) returns [], every first Tab on a signed-in screen focuses "Skip to main content", and
  test-ratchet passes (F4-6.5)
- Given /sign-in and /kit, When opened, Then no shell is drawn

## Task

Green for F11 (commit `278bc2e` is red). Make these pass without changing any spec:

- Vitest: `src/Aries.Bookings.Web/src/app/shell/shell.spec.ts` (15) and the 2 new cases in `src/app/app.spec.ts`
  ("where the app-shell sits").
- UiCheck: `journeys/app-shell.spec.ts` (6; run alone with `npm run e2e -- --ignore-snapshots -g "app-shell · "
  --project=journeys --no-deps`), `A11Y-1 · my-bookings · axe` (its exception is gone), and every other screen's
  `A11Y-1 · <screen> · axe`, whose Tab-from-top now requires the skip link on a signed-in page.

What to build:

1. `app/shell/shell.ts` (+ its template): the `app-shell` snippet from `_preamble.md` for the session's role, byte
   for byte in parts, order, classes and ARIA: the skip link, the header bar with the product link, `primaryNav`
   (Member: Find, My bookings, Activity; Admin: Find, My bookings, All bookings, Resources, Users, Utilisation,
   Activity) read from `session.store`, `aria-current="page"` only on an exact nav route, "<name> · <role>", Sign out,
   and the one `<main class="k-app-shell__main" id="main-<role>" tabindex="-1">` holding the router outlet. Leave out
   the Assistant opener (F7 adds it). Links to routes that do not exist yet (Activity, All bookings, Utilisation) go
   to the paths `_preamble.md` gives them.
2. Sign out per web-architecture C6: clear the session store and `sessionStorage` (`aries.session`), clear the
   session cache, then navigate to `/sign-in`.
3. `app.html` / `app.ts`: draw the shell only on signed-in routes (not `/sign-in`, not `/kit`); those keep their
   own page.
4. **Every signed screen's root stops being a `<main>`** (design-system C7): find, book, my-bookings, booking,
   admin-users, admin-resources, admin-resource, not-found each have `<main class="s-page" id="main-<screen>">` now.
   Change each root to a non-landmark element that keeps its `s-page` class and its regions, so parity's region and
   class checks still match. sign-in and kit-sink keep their own `<main>`. Three parity tests use
   `page.locator('main')` (admin-resource:144, admin-resources:163, booking:149) and need exactly one main: the
   shell's.
5. The shell's host or root carries `k-app-shell` so the kit CSS applies. The kit's `body:has(> .k-app-shell)` and
   `body > .k-app-shell` rules (kit/css/data-assistant.css:130-135) expect the shell as a child of `body`; in Angular it
   sits in `app-root`. You may not edit `src/app/kit/**`. If the page needs those rules to look right, say so in
   `notes` (the orchestrator dispatches the designer); do not work around them with component styles.

Pages without a shell still change shape only where the shell is added: David has ruled baselines for the eight
signed screens (`tests/ratchet.rulings.txt`), covering the shell's header only. Do not touch snapshot PNGs.

Gate under `npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run lint`, `npm run build` and `npm test` (all
pass). Then in `tests/Aries.Bookings.Web.UiCheck` `npm run e2e -- --ignore-snapshots` and report its counts. Nothing
staged or committed. List refactor candidates if any.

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

## Reply: one JSON object as your agent file says
