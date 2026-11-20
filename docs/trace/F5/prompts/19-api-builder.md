# 19 · api-builder · F5 · green · round 3 (FAIL-1: findings 2, 3, 4)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 23fbf5f)

## Rules

The rule rows are those of `docs/trace/F5/prompts/05-api-builder.md` § Rules, unchanged. This round touches CON-1,
CON-2, CON-4, CON-10, BOOK-3, RES-3 and AUDIT-1.

## Acceptance

The criteria of `docs/trace/F5/findings/{2,3,4}.json` → `acceptance[]` on the API side (F5-2.1–2.5, F5-3.1–3.4,
F5-4.1–4.5), now tests in red commit `23fbf5f` (`git show 23fbf5f --stat`).

## Task

Make the 15 failing tests from `23fbf5f` pass, keeping its 3 passing guards (F5-2.3 ×2, F5-2.4) and every existing
test green: Domain 222, Services 218, Api 473, Architecture 37, `dotnet build -warnaserror`, `dotnet format
--verify-no-changes`. Each finding's `proposed_fix` says how; check it against the code and the contracts yourself.

- **F5/2** (`findings/2.json`): bound `ConstraintChecks.IsInsideOpenHours` by a constant, not by `end`: an all-week
  00:00–midnight window is inside at once; otherwise walk only from the start's London date − 1 to + 8, and an end
  past that is outside, with today's CON-4 words. Keep the run building and the midnight join as they are. Keep the
  availability path from overflowing on a far-future end plus the longest buffer (`BookingService` near the query
  end): never a 500.
- **F5/3** (`findings/3.json`): decide which kinds changed by comparing typed values in one Domain place (window days
  and roles as sets by content), on both the resource and type paths; write the audit before/after from the stored
  values. A PUT with nothing changed writes nothing and still answers 200. Do not change the audit entity id, the
  clock read or where row ids are made (R7, R8, S5: not this round).
- **F5/4** (`findings/4.json`, api-contract C8.5 as changed today by David): `GET /api/resource-types/{type}/rules`
  takes optional `start` and `end`, both or neither (one alone is 400 naming the missing one; validated as C8.4's).
  With a slot, the CON-4 item carries `outside` from the domain's own CON-4 check (the one bounded under F5/2) of
  `[start, end)` against the type's default window, and `opens`/`closes` (London `HH:mm` of the start's London day,
  both serialised as `null` on a closed day). Items other than CON-4, and every item with no slot, stay exactly
  `{ruleId, text}`. Update the route's OpenAPI and `[ProducesResponseType]` (400 added).

Do not run the UiCheck e2e suite (the host's network filter is on). Nothing staged or committed.

## Lessons from earlier features

- F5/2: Bound every per-request loop by a constant or a contract cap, never by a client-sent value such as end − start, and test each rule check with a year-9999 end.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F3/13: Build every 400 through the one Api/Errors/ValidationProblems.cs factory (errors{} keyed `$.<camelCase>` for body fields, wire names for query and header), and assert the exact errors{} key set, never a case-insensitive substring.
- F3/12: Update the OpenAPI route statuses and each new action's `[ProducesResponseType]` list.

## Reply: one JSON object as your agent file says
