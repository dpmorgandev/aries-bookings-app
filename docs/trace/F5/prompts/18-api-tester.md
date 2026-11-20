# 18 · api-tester · F5 · red · round 4 (FAIL-1: findings 2, 3, 4)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 486a91a)

## Rules

The rule rows are those of `docs/trace/F5/prompts/01-api-tester.md` § Rules, unchanged. This round touches CON-1,
CON-2, CON-4, CON-10, BOOK-3, RES-3 and AUDIT-1.

## Acceptance

Each criterion below is the finding's own, in `docs/trace/F5/findings/<k>.json` → `acceptance[]`. Write each
`testable` one as a failing test, traited with its `rule_id` and named with its criterion id
(e.g. `F5-2.1 · …`).

## Task

Write failing tests on the API side (Domain, Services, Api on real Postgres) for these criteria, and nothing else:

- **F5/2** (`findings/2.json`), CON-4's open-hours walk is linear in end − start: F5-2.1, F5-2.2, F5-2.3 (Domain),
  F5-2.4 (Api, POST /api/bookings), F5-2.5 (Api, GET /api/availability). Time limits as the criteria give them
  (100 ms in Domain, 2 s over HTTP); make them robust, not flaky (e.g. a Stopwatch around the one call, no warm-up
  in the measured part).
- **F5/3** (`findings/3.json`), constraint PUT detects change by CON-10 words: F5-3.1 and F5-3.4 (Services),
  F5-3.2 and F5-3.3 (Api).
- **F5/4** (`findings/4.json`), the type-rules slot verdict, per api-contract C8.5 as changed today (David): F5-4.1,
  F5-4.2, F5-4.3, F5-4.4, F5-4.5 (Api). The new RuleText fields `outside`, `opens`, `closes` are present only on the
  CON-4 item and only when a slot is sent; add them to the C9 response shape the tests deserialise as the contract
  says. Any stub you need throws.

Each new test must fail at HEAD for the reason the criterion names (assertion, not a compile error or a timeout of the
test host); a test that passes at HEAD goes back to you. Existing tests stay green: Domain 222, Services 218, Api 473,
Architecture 37. Run with `dotnet run --project tests/<P> -- --filter-class <class>`. Do not add a Postman request
unless the folder for F5 already holds the route. Nothing staged or committed.

## Lessons from earlier features

- F5/2: Bound every per-request loop by a constant or a contract cap, never by a client-sent value such as end − start, and test each rule check with a year-9999 end.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F3/13: Build every 400 through the one Api/Errors/ValidationProblems.cs factory (errors{} keyed `$.<camelCase>` for body fields, wire names for query and header), and assert the exact errors{} key set, never a case-insensitive substring.
- F3/14: Map the empty ModelState key (an empty or null body) to the root path `$`, count it as a refused body so `request` is dropped, and test 400 keys with a raw empty body and a literal null as well as with objects.

## Reply: one JSON object as your agent file says
