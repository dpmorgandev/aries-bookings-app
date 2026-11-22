# 15 · investigator · F8 · fail-1 · round 1 · finding 3

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 711bfd2)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

One finding JSON for finding 3 (`docs/trace/F8/findings/3.json`), with the root cause from the evidence, its kind,
its key, the fix in words and Given/When/Then criteria.

## Task

Review round 1 FAILed on packet commit 5e018e3 (code at 15574dc). Evidence: `docs/trace/F8/findings/3-evidence.md`
(the reviewer's finding verbatim) and `docs/trace/F8/verdicts/1-reviewer.json`. Prompts so far:
`docs/trace/F8/prompts/`. Findings 2, 3 and 4 are investigated separately; judge only this one.

Finding R2 (P1): no .NET test pins the C2.8 check-in rows (the titles `Already checked in`, `Check-in not open
yet`, `Check-in closed`, `Rule not met`, `Not allowed`, the details with London HH:mm, and the invite 403's verb
`download the invite for`). `CheckInEndpointTests` only checks the detail is not empty or that details differ;
`Problem.AssertWords` is unused in F8. Confirm from the tests and api-contract C2.8 and C8.6.1.2, say whether the
words were signed after the red step (David's ruling 2026-11-22) and so never reached a tester brief, and give
criteria that pin every row's exact title and detail, including a BST date for the London times.

Earlier findings with related keys, to compare: F5's `constraint-put-change-detected-by-con-10-words-not-typed-values`
and `find-out-of-hours-verdict-absent-from-api-contract-web-parses-con-4-words` (problem words).

## Lessons from earlier features

- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.

## Reply: one JSON object as your agent file says
