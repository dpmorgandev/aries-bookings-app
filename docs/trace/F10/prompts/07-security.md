# 07 · security · F10 · review · round 1

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD 46ba706)
head_sha: 46ba706f34a4f90ce570161b9e8d1768223255cf

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| HAND-2 | MUST | Live app link | With demo credentials in the README. |

F10 has no rules of its own; it touches HAND-2. It finishes F2's live acceptance lines (CI green on main, the
skeleton released to Render and Neon).

## Acceptance

- Given ci.yml on main, When pushed, Then every job in the CI run on main ends green (the e2e job's file check moves
  from the job-level if into a step).
- Given CI green on main, When David says release, Then branch live exists, Render deploys it from render.yaml, and
  deployment C20 proof #9 holds (a live commit whose checks ran on main deploys).
- Given the live URL, When /health is called with Neon idle, Then 200 without touching the database.
- Given the live URL, When the demo picker signs in as Admin and then as Member, Then each lands signed in and lists
  the 9 seeded resources.
- Given David's Neon and Render set-up (deployment C21), Then UptimeRobot watches /health every 5 min, and the
  onrender.com URL is recorded for the README.

## Task

Security review round 1 of F10 from the packet `docs/trace/F10/packet-1.md` (diff, commits, gates.log, rule rows)
against `docs/contracts/` (deployment C7, C8, C14, C14a; e2e C3, C4). In scope: the CI workflow (triggers,
permissions, secrets, the trusted Postgres service, third-party actions) and the Postman collection's sign-in script
and live folder (tokens, keys or passwords in files or logs, the bundle check). Write your verdict to
`docs/trace/F10/verdicts/1-security.json` with `head_sha` as above.

## Reply: one JSON object as your agent file says
