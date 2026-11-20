# 06 · web-builder · F11 · green · round 2 (finding F11/1)

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD c5c1c2d)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/1
(`docs/trace/F11/findings/1.json`), criteria F11-1.1 (meta amended to the API's words, f1ced7a) and F11-1.2.

## Task

Make the red tests of `c5c1c2d` pass without changing any spec:

- Vitest `src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts`: the three `A11Y-1 · Finding F11/1 · …`
  cases (a fails today).
- UiCheck `tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts`: the four `A11Y-1 · book · Finding F11/1 · …` tests
  and `book · loading · 1440` / `· 390` (run with `npm run e2e -- --ignore-snapshots --project=1440 --project=390 -g
  "book · "`).

The finding's proposed fix: on Find's "Book <name>" result link (`features/bookings/find/find.html:188`) pass that
result's `Resource` from the availability answer as router navigation state `{ resource }`, next to the existing
query parameters. In Book, read it when the component is created (`router.currentNavigation()?.extras.state` or
`Location.getState()`, not `window.history.state`; the tester notes TestBed's MockPlatformLocation does not set the
global). If its id equals the `resourceId` query parameter, seed the `resource` signal with it; otherwise ignore it.
Book still sends its one `GET /api/resources/{id}`, keeps the booking-form region loading until that read answers,
and replaces the seeded value with the API's answer. No session cache for this (availability is never cached,
web-architecture C5a). Keep the 'Book' fallback when the page is opened with no state.

Gate under `npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run lint`, `npm run build`, `npm test` all pass.
Then in `tests/Aries.Bookings.Web.UiCheck` the full `npm run e2e -- --ignore-snapshots`; report its counts. Nothing
staged or committed.

## Lessons from earlier features

- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.

## Reply: one JSON object as your agent file says
