# 15 · reviewer · F2 · review · round 2

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD f739f26)
head_sha: f739f262599a982aca82f14cf2c9c822ae84a66b

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Acceptance

- The seams before any feature: four layers, the ports in Services, internal Persistence records and mappers, Result,
  RuleViolation and problem details, architecture tests A1–A12 green.
- CI green on main, render.yaml on branch live, released to live on Render + Neon.
- On the live URL: demo-picker sign-in as Admin and as Member, list the seeded resources.
- `/health` answers 200 without touching the database.
- Deployment C20 proofs pass, #9 included (the orchestrator and David run these at release; not tests).

## Task

Review packet: docs/trace/F2/packet-2.md (the diff main...HEAD, the commit log with trailers, gates.log, the rule
rows and lessons). Round 2. Judge the node against your checklist and the contracts; write the verdict as your
agent file says, with `head_sha` above.

## Lessons from earlier features

- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect
  them to pass on stubs that follow the architecture, and name them in the red commit.
- F2/2: In every red brief, name at least one failure row for each node rule by its ID, platform rules such as
  API-1 and DATA-1 included, not only the routes' error statuses.
- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says,
  and quote C9 in any API-side brief, because architecture names no port.
- F2/4: When a contract runs a harness script with a flag, check that the script implements the flag, and make the
  CI secrets scan read the tracked tree, not the staged diff.

## Reply: one JSON object as your agent file says
