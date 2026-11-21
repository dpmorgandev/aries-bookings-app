# 20 · security · F6 · review · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 9ee2427)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`.

## Task

Security review round 1 of F6 from the packet `docs/trace/F6/packet-1.md` (rule rows, commits, gates.log, the diff)
against `docs/contracts/`. head_sha is 9ee2427684bfbe0e42d9da97a4b1f46f47748bb3 (the packet commit; the prompt commit
after it touches `docs/trace/` only). The diff leaves out the copied run logs in `docs/trace/F6/findings/<k>-evidence/`;
check those in place too.

In scope: object and function authorisation on every new route (utilisation, its insights and per-resource summary,
activity entries, the usage-history reads) and who may call each; a Member reading another user's activity through
`userId`, `entityId`, `resourceId` or any other filter; input bounds on the date ranges, page and pageSize, and the
filter values (unknown action, channel or entity type); any raw SQL or interpolated query; lean responses (what an
activity entry's `changes`, labels and actor fields expose, and to whom); the demo seed's audit rows (no real
personal data, no secret); XSS through entity labels, changes values and reasons drawn in the activity and
admin-bookings templates; and the committed trail (evidence folders 1 and 4 and 5, prompts, gates.log, context files,
the packet): no machine name, OS user name, local path, secret or token. Do not write any machine or user name you
find into the verdict: describe it and give file and line. Write your verdict to
`docs/trace/F6/verdicts/1-security.json` with `head_sha` as above.

## Reply: one JSON object as your agent file says
