# 17 · investigator · F2 · fail-1 · round 4

Node: F2 · Skeleton deployed and working
Worktree: main checkout (HEAD b692f38; F2 merged at 9a6e88b, its worktree removed)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Task

Evidence: docs/trace/F2/findings/5-evidence.md. It holds three distinct causes (A, B, C). Write the finding for
**A only**: /qa step 3 starts the published app from the repo root, so it serves no SPA. Read
`.claude/skills/qa/SKILL.md`, `Dockerfile` and `docs/qa/F2.md` yourself. Earlier findings:
docs/trace/F2/findings/1.json to 4.json. David has raised the harness cap to 4 h for this session.

## Reply: one JSON object as your agent file says
