# 11 · security · F10 · review · round 2

Node: F10 · Skeleton live
Worktree: .claude/worktrees/F10 (HEAD 9b26fab)
head_sha: 9b26fab32008ead1feabfdf79a613b7ccda5b619 (code HEAD; the packet and prompt commit after it touches docs/trace only)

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

Security review round 2 of F10 from the packet `docs/trace/F10/packet-2.md` (diff, commits, gates.log, rule rows)
against `docs/contracts/` (deployment C7, C8, C14, C14a; e2e C3, C4). Round 1's verdict is
`docs/trace/F10/verdicts/1-security.json`. In scope: the CI workflow (triggers, permissions, secrets, the trusted
Postgres service, third-party actions, the new setup-node step and npm cache), the Postman collection's sign-in script
and live folder (tokens, keys or passwords in files or logs, the bundle check), and the new repository checks. Write
your verdict to `docs/trace/F10/verdicts/2-security.json` with `head_sha` as above.

## Reply: one JSON object as your agent file says
