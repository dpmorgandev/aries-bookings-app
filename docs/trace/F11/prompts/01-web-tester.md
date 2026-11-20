# 01 · web-tester · F11 · red · round 1

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 4d15991)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout that design-system C7 names
(`app/shell/`), as ruled on finding F4/6 (requirements §7, 2026-11-19). Contracts to read: design-system C7 and C10
(landmarks), web-architecture C3 (`shell/`), C5 (nav by role), C6 (sign-out), screens C3 composition and the
`app-shell` snippets in `docs/design/screens/_preamble.md` (member and admin, ids `main-member` / `main-admin`),
e2e C1 (the Tab-from-top check).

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

Red for F11 (web side only; F11 has no API work). Write failing tests, every test name starting `A11Y-1 · ` or
`USER-2 · ` (pick the rule the line checks: focus, landmarks, axe → A11Y-1; nav by role, sign-out, guards → USER-2),
and the throwing shell they need:

1. **Vitest** for the shell in `src/Aries.Bookings.Web/src/app/shell/` (e.g. `shell.spec.ts`): the skip link is the
   first focusable element and targets the main's id; one `header` with a `nav` named Primary; the exact link lists
   per role above, with `aria-current="page"` on the current route; the name · role line; Sign out clears the
   session store and `sessionStorage` (`aries.session`) and the session cache, then navigates to `/sign-in`; no shell
   on `/sign-in` or `/kit`. Plus an `app.spec.ts` / `app.routes.spec.ts` case for where the shell sits (e.g. the app
   draws it only for signed-in routes). Leave a throwing or empty `Shell` component the specs import so
   `npm run build` passes.
2. **UiCheck journey** in `tests/Aries.Bookings.Web.UiCheck/journeys/` for F4-6.2, F4-6.3 and F4-6.4 (the seeded app,
   Sam and Priya through the demo picker).
3. **Parity/axe** (F4-6.1, F4-6.5): remove the `LEFT_TO_THE_APP_SHELL_NODE` exception in
   `parity/my-bookings.spec.ts` (its comment says this node removes it), and make the Tab-from-top check in
   `support/app.ts` require the skip link ("Skip to main content") on every signed-in screen, not just any focusable
   element. Parity's region checks stay as they are: the `page-header` region is in scope; screens keep their regions,
   now inside the shell's main.
4. **Existing tests that the shell changes (F4/3):** a screen's own root stops being a `<main>` (design-system C7).
   Name every existing test whose expectation depends on that (for example `page.locator('main')` in
   `parity/admin-resource.spec.ts:144`, `parity/admin-resources.spec.ts:163`, `parity/booking.spec.ts:149`, and any
   Vitest spec asserting a component's `main`). You may update those expectations in this same round so they hold
   once there is exactly one `main`; list each in your reply. Do not change any snapshot PNG.

Do not change any non-test file other than the throwing `Shell` component (and its export). Gate under
`npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run build` exits 0 and `npm test` shows the new shell specs
failing (and only those, plus any you name). Run your new journey alone with
`npm run e2e -- --ignore-snapshots -g "<its name>"` in `tests/Aries.Bookings.Web.UiCheck` and say how it fails.
Nothing staged or committed.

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
