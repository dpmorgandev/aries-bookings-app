# 14 · web-tester · F11 · red · round 4 (finding F11/4) · after F11/4

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD f3ae924)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/4
(`docs/trace/F11/findings/4.json`, kind `brief`), criteria both `tightens` A11Y-1:

- F11-4.1: on the seeded app at 1440 and 390, Sam on /find, /bookings, /bookings/<one of his ids>, Book for Thames
  from Find, /no-such-page, and Priya on /admin/users, /admin/resources, /admin/resources/<Board Room id>: no element
  has class `s-page`; no element has id main-find, main-book, main-booking, main-my-bookings, main-not-found,
  main-admin-users, main-admin-resources or main-admin-resource; the routed screen's first element inside
  `main.k-app-shell__main` (through its host) is a div whose classes are exactly `s-stack-loose` (`s-stack-loose
  s-measure` on not-found); exactly one main, id main-member or main-admin. /sign-in and /kit still have exactly one
  main, with `s-page` and id main-sign-in or main-kit, and no app-shell.
- F11-4.2: Sam on /bookings ready and Priya on /admin/resources ready, at 1440 and 390: the page-header region's left
  edge equals main's left edge plus main's padding-left (24 px at 1440, 16 px at 390) within 0.5 px, and its right
  edge equals main's right edge minus main's padding-right within 0.5 px (doubled today, so it fails on HEAD).

## Task

Red for finding F11/4. Write both criteria as failing tests named `A11Y-1 · …`, in
`tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts` (or a new `journeys/app-shell-frame.spec.ts`; keep the
shared-database rules of F11/3: no card totals, find your own writes by id). Run them alone and say how they fail at
HEAD (F11-4.1 on the s-page root and ids; F11-4.2 on the doubled offset).

Also, folded in from review round 1's P2 R2: `src/Aries.Bookings.Web/src/app/app.spec.ts:59-72` reopens /find after
clearing the session, which made the builder add `onSameUrlNavigation: 'reload'` and `runGuardsAndResolvers:
'always'`. No acceptance line needs those. Change that case to go to a different guarded URL after the session ends
(e.g. /bookings) and expect `/sign-in?returnUrl=%2Fbookings` with no shell, keeping what it checks. It may pass at
HEAD; say whether it does.

Only test files change. Run every npm command as `npx -y -p node@24 npm …`. Nothing staged or committed.

## Lessons from earlier features

- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.

## Reply: one JSON object as your agent file says
