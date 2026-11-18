# 14 · api-builder · F2 · green-api · round 3 · after F2/2, F2/3

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD 70449fc)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Acceptance

As in prompt 04 (docs/trace/F2/prompts/04-api-builder.md). Findings docs/trace/F2/findings/2.json and 3.json.

## Task

Make the red tests of commit 9ef2a10 pass, as findings F2/2 and F2/3 propose:
- **F2-2.1** (`Platform/AppConnectionStringRequiredTests`, 2 tests): `ConnectionStrings:Bookings` is checked at
  start-up (architecture C10: a missing secret stops the app at boot, not at first use), not lazily inside the
  `AddDbContext` lambda. An empty value counts as missing (the tester's note: `UseSetting(key, null)` leaves an empty
  string). The message names the setting and never its value. `/health` still answers 200 when Bookings is set but
  unreachable (`HealthEndpointTests`).
- **F2-3.1** (`Platform/LocalDevPortTests`, 2 tests): `src/Aries.Bookings.Api/Properties/launchSettings.json`, both
  profiles' http URL `http://localhost:5080`; `src/Aries.Bookings.Web/proxy.conf.json`, every target
  `http://localhost:5080`, `/api` kept (web-architecture C9 gives the file; the `/health` entry may stay at 5080 or
  go). The proxy file is web-side: if your write scope blocks it, make it a `requests[]` item with its exact content.
- **F2-2.2** (`Platform/UnofferedVerbTests`) already passes; it must still pass.

Change no test. Then `dotnet build Aries.Bookings.sln -warnaserror`, `dotnet format --verify-no-changes` and all four
test projects with `dotnet run --project …` (`dotnet test` exits 35) must pass, and `sh .githooks/pre-commit --all`
must report nothing under `src/`.

## Lessons from earlier features

- F2/2: In every red brief, name at least one failure row for each node rule by its ID, platform rules such as
  API-1 and DATA-1 included, not only the routes' error statuses.
- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says,
  and quote C9 in any API-side brief, because architecture names no port.
- F2/4: When a contract runs a harness script with a flag, check that the script implements the flag, and make the
  CI secrets scan read the tracked tree, not the staged diff.

## Reply: one JSON object as your agent file says
