# 10 · reviewer · F10 · review · round 2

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

Review round 2 of F10 from the packet `docs/trace/F10/packet-2.md` (diff, commits with trailers, gates.log, rule
rows, lessons) against `docs/contracts/` (deployment C7, C8; e2e C1, C3, C4; testing). Round 1's verdict is
`docs/trace/F10/verdicts/1-reviewer.json`; findings F10/1 and F10/2 are in `docs/trace/F10/findings/`. e2e C3 was
changed on David's yes for F10/2. F10-1.3 and F10-2.1 to 2.3 are runs recorded at QA. The release, the live checks
and the README are later steps of this node and are not in this diff. Write your verdict to
`docs/trace/F10/verdicts/2-reviewer.json` with `head_sha` as above.

## Lessons from earlier features

- F10/2: When a fix changes how a tool works beyond what its contract says, offer the contract change to David before review, and check any script-order assumption against the tool's documented run order.
- F10/1: When you pin a CI job's steps, also list what the script it runs needs: every folder it runs npm or dotnet in gets its toolchain and its install.
- F0/1: Compute every time.md duration over the same start-to-end window so active can never exceed wall clock.

## Reply: one JSON object as your agent file says
