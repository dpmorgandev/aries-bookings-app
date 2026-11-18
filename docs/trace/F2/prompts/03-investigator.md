# 03 · investigator · F2 · fail-1 · round 1

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD 44b4585, the api-tester's red work uncommitted on top)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Task

Evidence: docs/trace/F2/findings/1-evidence.md. Prompts so far: docs/trace/F2/prompts/ (01, 02 to the
api-tester). Earlier findings with root_cause_keys: none in F2; F1's are docs/trace/F1/findings/*.json.

The red gate failed twice: five architecture tests (A1, A2, A8, A12 and the coverage typo guard) pass on the
stubs. Find the root cause of the gate failure: is it the tests (`test`), the dispatch prompts (`brief`), the
contracts (`spec`), or the /feature gate itself (`harness`)? The evidence also names a contract conflict
(architecture C14 vs testing C7 on the architecture-test trait). If it is a second, distinct cause, say so in
notes. Write the finding as your agent file says.

## Reply: one JSON object as your agent file says
