# 04 · web-tester · F5 · red-web · round 2

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 936cd2e)

## Rules

The rule rows are those of `docs/trace/F5/prompts/02-web-tester.md` § Rules, unchanged: CON-1..8, CON-10, BOOK-3,
RES-4; cuttable CON-9, CON-11, BOOK-10; touched RES-3, BOOK-1, BOOK-5, AUDIT-1, UX-3.

## Acceptance

- One 422 lists every violated constraint: book's violation-list shows each `violations[]` entry (BOOK-3).
- CON-10's text is the API's `RuleText[]` words exactly, never words of the web's own.

## Task

Bring the red web tests (commit 916f328) in line with David's contract rulings since then. Read
`docs/contracts/api-contract.md` again: C4 (commit cfd916b) and C2.8, C8.3, C8.5 (commit c4004e0). The red API's
words are in `tests/Aries.Bookings.Api.Tests/Support/SignedWords.cs` (commit 936cd2e).

- **C2.8 words.** Every F5 problem a web test or parity reach mocks uses C2.8's rows word for word (web tests mock
  only these words). CON-4 says "ends outside it". A single violation's top-level `detail` is its own message, so
  the car-422 state's mock is a one-violation 422 whose detail is CON-6's. The overflow state drops BOOK-2 "ends on
  another day" (it has no rule); the state keeps CON-1, CON-2 (catering), CON-4 and CON-5. Where a signed state shows
  the fixture's other words, that is a known difference David ruled; parity compares what the API sends.
- **C8.5 type routes.** The signed admin-resource preview is scoped to every room: it previews with
  `POST /api/resource-types/{type}/constraint-previews`, not the resource route, when the admin edits the type
  defaults. Find's out-of-hours line reads `GET /api/resource-types/{type}/rules` for the window words. Point the
  parity reaches and Vitest specs that depend on either at the real routes.
- **C8.3:** a catering-item retirement's reason is optional; the signed catering-items region has no reason field,
  so Retire sends `{}` (or no reason) and the tests say so exactly.
- Every new or changed test must fail on HEAD. Leave the rest of the red suite as it is; no baseline written.
- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` must exit 0. Run web commands as
  `npx -y -p node@24 npm …`. Nothing staged or committed.

## Lessons from earlier features

- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.

## Reply: one JSON object as your agent file says
