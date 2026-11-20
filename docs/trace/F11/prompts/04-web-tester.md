# 04 · web-tester · F11 · red · round 2 (finding F11/1)

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 9c3aa9c)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is unchanged (see `01-web-tester.md`). This round adds finding F11/1's criteria, both
`tightens` A11Y-1:

- F11-1.1: Given the seeded e2e app with Sam (Member) on Find with the Thames search (Room, Tue 24/11/2026
  15:00–16:00 London time, 6 people, Screen), and GET /api/resources/<thames id> and GET /api/resources both held at
  the sink, When he clicks 'Book Thames' in the results region at 1440 and at 390, and the held resource read has been
  sent, Then the page-header region's h1 reads 'Thames', its fit reads '6 / 8 people / seats', its meta reads
  'Room · London office · L4 · Times are UK time.', the booking-form region still shows its loading state, and parity
  `book · loading · 1440` and `book · loading · 390` pass
- F11-1.2: Given Book created for
  /book?resourceId=<thames id>&start=2026-11-24T15:00:00.000Z&end=2026-11-24T16:00:00.000Z&attendees=6, with
  ResourcesService.get not yet answered, When it is opened (a) with navigation state carrying Find's Thames resource,
  (b) with state carrying Kew's resource, (c) with no state, and then the GET answers with the API's Thames, Then (a)
  the h1 reads 'Thames' before the answer; (b) and (c) the h1 reads 'Book' before the answer; in every case exactly
  one GET /api/resources/<thames id> is sent, and after the answer the header shows the API's name and meta

## Task

Red for finding F11/1 (`docs/trace/F11/findings/1.json`, evidence `1-evidence.md`). Write each criterion as a
failing test, named `A11Y-1 · …`:

1. F11-1.2 as Vitest in `src/Aries.Bookings.Web/src/app/features/bookings/book/book.spec.ts` (cases a, b, c, with
   the GET held and then answered). Navigation state is the router's (`history.state` / `Router.getCurrentNavigation()
   ?.extras.state`); the test decides how it is set, the builder reads it.
2. F11-1.1 in the UiCheck: the existing `book · loading` parity states already check the header name; add the fit and
   meta lines and the booking-form loading state to a test in `parity/book.spec.ts` if parity does not already compare
   them for loading.
3. **Sweep (lesson from F11/1):** F11 put `page-header` in parity's scope for all eight signed screens. Run every
   parity state of find, book, my-bookings, booking, admin-users, admin-resources, admin-resource and not-found at both
   widths with no failure limit (`npm run e2e -- --ignore-snapshots --max-failures=0 --project=1440 --project=390`, or
   what the config needs), and list every state that fails a page-header field, with its line. Do not write tests for
   those other failures; just list them so the orchestrator can route them.

Only test files change. Gate under `npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run build` exits 0 and
`npm test` shows the new book specs failing (cases a must fail; b and c may pass today, say which). Nothing staged or
committed.

## Lessons from earlier features

- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.

## Reply: one JSON object as your agent file says
