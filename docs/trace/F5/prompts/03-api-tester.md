# 03 · api-tester · F5 · red-api · round 2

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD c4004e0)

## Rules

The rule rows are those of `docs/trace/F5/prompts/01-api-tester.md` § Rules, unchanged: CON-1..8, CON-10, BOOK-3,
RES-4; cuttable CON-9, CON-11, BOOK-10; touched RES-3, BOOK-1, BOOK-5, AUDIT-1, UX-3.

## Acceptance

- One 422 lists every violated constraint (BOOK-3).
- CON-10's text is read from the same typed constraints the domain checks.

## Task

Bring the red API tests (commit 63bbdeb) in line with David's two contract rulings since then. Read
`docs/contracts/api-contract.md` again: C4 (commit cfd916b) and C2.8, C8.3, C8.5 (commit c4004e0).

- **C2.8 words.** Every F5 problem a test asserts uses C2.8's new rows word for word: CON-1, CON-2 (booking and
  catering), CON-3, CON-4 ("ends outside it"), CON-5 (attendees and catering headcount), CON-6, CON-8, RES-4 (retired
  item; catering not on a room), 409 CON-9, 409 RES-4. Put each in `Support/SignedWords.cs` and assert titles and
  details exactly where a test checks a problem. A single violation's top-level `detail` is its own message (C2.4).
- **C8.3:** a catering-item retirement's `reason` is optional. Replace
  `A_retirement_without_a_reason_is_400_keyed_by_its_path` with a test that a retirement without a reason is 200, and
  keep the audit entry (reason null).
- **C8.5, new routes:** `POST /api/resource-types/{type}/constraint-previews` (Admin; lists every resource of the
  type that takes the type default for a kind, checked with the proposed set; nothing saved) and
  `GET /api/resource-types/{type}/rules` (Any; `RuleText[]` of the type defaults). Add Services and Api tests for
  each: success, 401, 403 for a Member on the preview, 404 for an unknown type, 422 for an invalid preview value;
  and the OpenAPI route-table test (lesson F3/12).
- Every new or changed test must fail on HEAD's stubs. Leave the rest of the red suite as it is.
- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0. Nothing staged or committed.

## Lessons from earlier features

- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
- F3/12: When a fix adds or removes a status on a route, brief the tester to update the C10.2 OpenAPI route-table test and the builder to update that action's [ProducesResponseType] list (C7) in the same round.
- F3/13: Build every 400 through the one Api/Errors/ValidationProblems.cs factory (errors{} keyed `$.<camelCase>` for body fields, wire names for query and header), and assert the exact errors{} key set, never a case-insensitive substring.

## Reply: one JSON object as your agent file says
