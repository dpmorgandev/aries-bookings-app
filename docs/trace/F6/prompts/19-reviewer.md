# 19 · reviewer · F6 · review · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 9ee2427)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`.

## Task

Review round 1 of F6 from the packet `docs/trace/F6/packet-1.md` (rule rows, the node's DAG entry, David's rulings,
findings, lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
9ee2427684bfbe0e42d9da97a4b1f46f47748bb3 (the packet commit; the prompt commit after it touches `docs/trace/` only).
The diff leaves out the copied run logs in `docs/trace/F6/findings/<k>-evidence/`; read them in place if you need them.

Points the orchestrator wants judged, not answered: (1) the earlier `SeededBookingsTests` booking.created test was
changed on David's "Yes" to compare each entry's channel and reason with seed.json (commit 3eb7d95), with a count of
the System "Seeded demo data" entries kept; (2) `DemoSeed` saves the audit entries in a second save inside one
transaction so identity ids follow seed.json's order; (3) the UiCheck reds for F6-3.x and F6-5.3 were deferred to g4,
and F6-2.3's valueWords pins and F6-5.2 passed in red (gates.log rulings); (4) F6-5.3 was appended to
`journeys/app-shell.spec.ts` with two import lines changed; (5) every roles check fell back to the whole tree (no
`--since` baseline); (6) the initial web bundle is about 756 kB against the 650 kB warning budget; (7) the right-size
nudge edge (at most half the seats, or under half), peakHours `dayOfWeek` as an ISO number, the activity `entityId`
filter also matching `resource_id`, and the history-link query (`?resourceId=` or `entityId`): say for each whether
the contract decides it and whether the code follows; (8) my-bookings' Past pager keeps the signed name "Pages" beside
"Upcoming pages". Write your verdict to `docs/trace/F6/verdicts/1-reviewer.json` with `head_sha` as above.

## Lessons from earlier features

The lessons of `docs/trace/F6/prompts/05-api-builder.md` § Lessons, as in the packet's `## Lessons from earlier
features`, and the five F6 lessons in `docs/trace/F6/findings/1.json` to `5.json`.

## Reply: one JSON object as your agent file says
