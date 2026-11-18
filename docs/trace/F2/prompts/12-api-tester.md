# 12 · api-tester · F2 · red-api · round 3 · after F2/2, F2/3

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD df58d14)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Acceptance

Review round 1 found API-1 and DATA-1 with success-path tests only (findings docs/trace/F2/findings/2.json, 3.json).
Each rule needs at least one traited failure test.

## Task

Write each `testable` criterion of findings F2/2 and F2/3 as a failing test, exactly as its given/when/then says:
- **F2-2.1** (DATA-1): the host refuses to start without `ConnectionStrings:Bookings`; the message names the setting
  and holds no connection-string text; `/health` never answers 200. In `tests/Aries.Bookings.Api.Tests/Platform/`.
- **F2-2.2** (API-1): a signed-in demo Member's `DELETE /api/resources` is 405, `Allow` lists GET, a problem+json
  body with status 405, instance `/api/resources` and a traceId; a following GET returns the same seeded resources.
  In `tests/Aries.Bookings.Api.Tests/Platform/`. Add the Postman request `API-1 · DELETE /api/resources → 405` to the
  F2 skeleton folder.
- **F2-3.1** (API-1): every `target` in `src/Aries.Bookings.Web/proxy.conf.json` and every profile's http URL in
  `src/Aries.Bookings.Api/Properties/launchSettings.json` is exactly `http://localhost:5080` (web-architecture C9),
  read from the directory that holds `Aries.Bookings.sln`.

Each carries `[Trait("Rule", "<ID>")]`. Run them with `dotnet run --project tests/Aries.Bookings.Api.Tests --
--filter-class <class>` (`dotnet test` exits 35 here). Each must fail on HEAD on an assertion. The investigator
warned that F2-2.2 may already pass (the app may already answer 405 as a problem). If it does, keep it exactly as the
criterion says, do not bend it to fail, and say so in `notes[]`; the orchestrator records it. Change no existing test
and nothing in `src/`.

## Lessons from earlier features

- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect
  them to pass on stubs that follow the architecture, and name them in the red commit.
- F2/2: In every red brief, name at least one failure row for each node rule by its ID, platform rules such as
  API-1 and DATA-1 included, not only the routes' error statuses.
- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says.

## Reply: one JSON object as your agent file says
