# 09 · investigator · F2 · fail-1 · round 1

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD 94c4473)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Task

Evidence: docs/trace/F2/findings/2-evidence.md (review round 1; verdicts docs/trace/F2/verdicts/1-reviewer.json and
1-security.json). Prompts so far: docs/trace/F2/prompts/ (01–08). Earlier findings with root_cause_keys:
docs/trace/F2/findings/1.json (red-gate-demands-guard-tests-fail).

Five P1s fail the node: R1 and R2 (no failure test for DATA-1 and API-1), R3 (a missing connection string is not
refused at boot), R4 (the web proxy port; written by the orchestrator in SETUP), S1 (the CI secrets scan scans
nothing; `.githooks/` is harness). They may not share one cause. Write the finding for the cause you judge most
decisive; name each other distinct cause in `notes` (one line each, with its kind and the P1s it explains) so the
orchestrator can dispatch you again for it.

## Reply: one JSON object as your agent file says
