# 18 · investigator · F2 · fail-1 · round 5

Node: F2 · Skeleton deployed and working
Worktree: main checkout (HEAD 579471e; F2 merged at 9a6e88b, its worktree removed)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Task

Evidence: docs/trace/F2/findings/5-evidence.md. It holds three distinct causes (A, B, C). Write the finding for
**B only**: the trace tool (`tools/trace/trace.cs`) fails NU1008 under the root `Directory.Packages.props`.
Read `tools/trace/trace.cs`, `Directory.Packages.props`, `Directory.Build.props` and every place that names
`dotnet run tools/trace/trace.cs` yourself. Earlier findings: docs/trace/F2/findings/1.json to 5.json. David has raised the harness cap to 4 h for this session.

## Reply: one JSON object as your agent file says
