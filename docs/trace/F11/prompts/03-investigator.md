# 03 · investigator · F11 · fail-1 finding 1 · round 1

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 2505887)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 builds the `app-shell` (design-system C7) as ruled on finding F4/6; it owns no rule and touches A11Y-1 and
USER-2.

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

FAIL-1 for F11, finding 1. Evidence: `docs/trace/F11/findings/1-evidence.md` and its folder `1-evidence/` (e2e log,
the two error contexts, the API log). Also read `docs/trace/F11/gates.log` and the prompts in
`docs/trace/F11/prompts/` (01 web-tester, 02 web-builder; the builder's report is summarised in the evidence).

After green at 9d5973f, gate g4's full UiCheck run failed `book · loading` at 1440 and 390: parity check 6 expected
the page-header to show seed.resources[thames].name ("Thames") and it read "Back to resultsBook Times are UK time."
The same test passed on main before F11 (bug2's QA, e2e 185/185). Compare F11's green diff
(`git diff 278bc2e 9d5973f`) with how the book screen gets the resource's name while its reads are held
(`src/Aries.Bookings.Web/src/app/features/bookings/book/`, `core/cache/session-cache.ts`, the Find screen, the routes
and `app.config.ts`), and with the loading reach (`tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts:71-78`) and
the signed loading page (`docs/design/screens/book/loading.html`). Decide the kind: code (F11's change, e.g. the
parent route, `onSameUrlNavigation: 'reload'`, `runGuardsAndResolvers: 'always'` or a re-created component or cache),
test, brief, spec, environment or harness. If there is a second distinct cause, name it in notes. Earlier
root_cause_keys to check for repeats: `grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as
your agent file says.

## Reply: one JSON object as your agent file says
