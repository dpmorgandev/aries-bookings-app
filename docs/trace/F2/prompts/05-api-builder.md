# 05 · api-builder · F2 · green-api · round 2

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD 367d220; your green work is staged, not committed: the pre-commit privacy scan
rejected it)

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

David ruled on your REQUEST for a privacy allow line, verbatim: "we dont want any password ending up in github im
leaning towards c", where c was: read the local values from configuration so no credential string is in the repo.
This overrides deployment C14/C18's committed `aries`/`aries` (a spec fix to follow; not yours).

1. `src/Aries.Bookings.Api/appsettings.Development.json`: no connection-string password, no `Auth:SigningKey`
   value, no `Seed:DemoPassword` value. They come from `dotnet user-secrets` (the Api has its `UserSecretsId`) or
   environment variables. Keep non-secret settings (`Seed:Enabled`, `Demo:PickerEnabled`). When a required value is
   missing at start, the app refuses with a message naming the setting (never its value).
2. `src/Aries.Bookings.Persistence/BookingsDbContextFactory.cs`: no literal connection string. Read
   `ConnectionStrings__Migrations` (environment) and fail with a message naming it when unset.
3. `.github/workflows/ci.yml`: no fixed `POSTGRES_PASSWORD`. If the CI jobs need a database only through
   Testcontainers (Api.Tests), drop the service; otherwise generate a per-run value in the job, never a literal.
4. Do not change any test. Test-only values in `tests/` (made-up user passwords, `ApiFactory.TestSigningKey`) stay;
   David has not ruled on them.
5. Re-run: `dotnet build Aries.Bookings.sln -warnaserror`, all four test projects with `dotnet run --project …`
   (`dotnet test` exits 35), `dotnet format --verify-no-changes`, and the privacy scan over your files with the deny
   patterns of `.claude/hooks/privacy.txt`.

The orchestrator wrote `docker-compose.yml`, `.env.example` (values empty), the `.env` line in `.gitignore` and
`dotnet-tools.json` (dotnet-ef 10.0.15; it sits at the repo root, not `.config/`): leave them. Compose passes
`ConnectionStrings__Bookings`, `ConnectionStrings__Migrations`, `Auth__SigningKey`, `Seed__DemoPassword` and
`OpenAI__ApiKey` as environment variables; your names must match. Update ci.yml if it names `.config/`.

## Lessons from earlier features

- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect
  them to pass on stubs that follow the architecture, and name them in the red commit.

## Reply: one JSON object as your agent file says
