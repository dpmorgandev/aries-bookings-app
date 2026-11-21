# 20 · web-tester · F5 · red · round 5 (FAIL-1: finding 4, web side)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 0507b21)

## Rules

The rule rows are those of `docs/trace/F5/prompts/02-web-tester.md` § Rules, unchanged. This round touches CON-4 and
CON-10 on the find screen.

## Acceptance

The web-side criteria of `docs/trace/F5/findings/4.json` → `acceptance[]`: F5-4.6, F5-4.7 (Vitest) and F5-4.8
(UiCheck parity), per api-contract C8.5 as changed today (David): the type-rules read takes the asked `start` and
`end`, and its CON-4 item carries `outside`, `opens`, `closes`. The API is green for it at `0507b21`.

## Task

Write failing tests in `src/Aries.Bookings.Web` (Vitest) and `tests/Aries.Bookings.Web.UiCheck`, traited and titled
with the rule and criterion id (`'CON-4 · F5-4.6 · …'`):

- **F5-4.6**: Saturday 28/11/2026 10:00–11:00, availability `[]`, the rules read carries the asked instants in its
  query and answers CON-4 `outside: true`, `opens`/`closes` null → the out-of-hours lines with CON-4, no strip bar.
- **F5-4.7**: Tuesday 24/11/2026 18:00–20:00, availability `[]`, CON-4 `outside: false` → the plain empty state, no
  out-of-hours line: the words alone never decide.
- **F5-4.8**: the find out-of-hours parity state and the CON-10 parity test reach the signed state with the rules read
  carrying start and end; the strip's sub-line reads `Tue 24/11/2026 · rooms open 08:00–19:00` from the API's opens
  and closes; and a test that `src/Aries.Bookings.Web/src` holds no regex or compare over CON-4 words (no
  `openHoursOf` or `runsOutside` in `open-hours.ts`).
- **Reviewer R3** (`docs/trace/F5/verdicts/1-reviewer.json`, web-architecture C7, lesson F3/11): when the rules read
  fails, Find shows that it failed (the C7 problem treatment) and never the plain empty state as if nothing were wrong.

Update the existing find tests that answered the rules read with no query (find.spec.ts ~201–226 and the UiCheck
reaches) so they match the read with its query string; their assertions on the signed words stay. Each new test
must fail at HEAD for the reason its criterion names. The 388 Vitest tests stay green apart from the ones you update.
Run `npx -y -p node@24 npm test` and read `numFailedTests`. Do **not** run the UiCheck e2e suite: the host's network
filter is on; type-check the UiCheck files with the web project's tsc (strict, noEmit), as in round 3. Never write a
baseline. Nothing staged or committed.

## Lessons from earlier features

- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.

## Reply: one JSON object as your agent file says
