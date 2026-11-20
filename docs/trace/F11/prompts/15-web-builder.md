# 15 · web-builder · F11 · green · round 4 (finding F11/4) · after F11/4

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 89c8759)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/4
(`docs/trace/F11/findings/4.json`), criteria F11-4.1 and F11-4.2, and review round 1's P2 R2.

## Task

This brief corrects item 4 of `02-web-builder.md`, which was wrong (finding F11/4, kind `brief`): it told you to keep
`s-page` on each screen's root "so parity's region and class checks still match". Parity reads no class on the root
(`tests/Aries.Bookings.Web.UiCheck/parity.ts:108-173`), and `s-page` is the kit's frame for a page drawn without the
shell (`kit/css/data-assistant.css:92-106`), the same frame as `k-app-shell__main` (`:290-297`), so it nested.

1. **Item 4, corrected.** Remove each screen's `div.s-page` root and its `main-<screen>` id in find, book, booking,
   my-bookings, not-found, admin-resource, admin-resources and admin-users (`features/**/<screen>.html`; e.g.
   `my-bookings.html:39`). The `s-stack-loose` div that is already the next line (`s-stack-loose s-measure` on
   not-found) becomes the template's root, straight inside the shell's main, as on the signed shell pages
   (e.g. `docs/design/screens/my-bookings/ready.html:29-30`). Nothing inside it changes but its indent. `s-page` stays
   only on sign-in and kit-sink, which keep their own `main`. No frame on the component host, no component styles.
2. **R2.** Remove `withRouterConfig({ onSameUrlNavigation: 'reload' })` from `app.config.ts` and
   `runGuardsAndResolvers: 'always'` from the routes in `app.routes.ts`, back to web-architecture C5's
   `provideRouter(routes, withComponentInputBinding())`. `app.spec.ts`'s session-ends case now goes /find then
   /bookings (commit 89c8759), so it no longer needs them.
3. Do not touch `src/app/kit/**` (the body margin, review R3, is left for David).

Make pass without changing any spec: the four failing `A11Y-1 · app-shell frame · …` journeys in
`journeys/app-shell.spec.ts` (run with `npx -y -p node@24 npm run e2e -- --ignore-snapshots --project=journeys
--no-deps -g "app-shell frame"`), with the /sign-in and /kit one still passing, and all of Vitest.

Gate under `npx -y -p node@24` in `src/Aries.Bookings.Web`: `npm run lint`, `npm run build`, `npm test` all pass.
Then the full `npx -y -p node@24 npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`; report its
counts. Nothing staged or committed.

## Lessons from earlier features

- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.

## Reply: one JSON object as your agent file says
