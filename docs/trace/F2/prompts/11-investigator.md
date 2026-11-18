# 11 · investigator · F2 · fail-1 · round 3

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD a7af2f9)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Task

Same event as findings F2/2 and F2/3 (evidence docs/trace/F2/findings/2-evidence.md, verdict
docs/trace/F2/verdicts/1-security.json S1). The third distinct cause: S1, the CI step `sh .githooks/pre-commit --all`
in `.github/workflows/ci.yml` scans nothing because the hook reads only the staged diff; the security verdict adds
that the `password=` deny pattern misses spaced C# and JSON forms. David's standing ruling for this node: "we dont
want any password ending up in github". Write the finding for S1 only, reading `.githooks/pre-commit` and
`.claude/hooks/privacy.txt` yourself. Earlier findings: docs/trace/F2/findings/1.json, 2.json, 3.json.

## Reply: one JSON object as your agent file says
