# 06 · api-builder · F2 · refactor · round 1

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD adcd5fe)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Acceptance

As in prompt 04 (docs/trace/F2/prompts/04-api-builder.md).

## Task

Refactor step for your green (b5b00f2). Your candidates were:
1. `AuthServiceCollectionExtensions.AddAuth` also registers the Demo and Seed options; move them to `Configuration/`.
2. `ProblemCatalog.RuleProblem` hard-codes USER-2 (when a second 401/403 rule appears).
3. `StrictQueryFilter` handles only simple `[FromQuery]` parameters (when a complex query type appears).
4. The three repositories repeat the `ToDomain` projection (on the third use with a different shape).

Do 1 now. 2–4 each name a trigger that has not happened in F2: leave them, and do not add code for a future node.
Behaviour does not change and no test changes. Then `dotnet build Aries.Bookings.sln -warnaserror`, `dotnet format
--verify-no-changes`, and all four test projects with `dotnet run --project …` must pass.

## Lessons from earlier features

- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect
  them to pass on stubs that follow the architecture, and name them in the red commit.

## Reply: one JSON object as your agent file says
