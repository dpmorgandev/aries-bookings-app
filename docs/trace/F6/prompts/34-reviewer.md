# 34 · reviewer · F6 · review · round 3

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 5989dcf)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`.

## Task

Review round 3 of F6 from the packet `docs/trace/F6/packet-3.md` against `docs/contracts/`. The code reviewed is the
packet commit 5989dcf3d808dd9a2482896260983cb02c2c8b35. Write `head_sha` as `git rev-parse HEAD` at your start (the
stop hook requires HEAD). Your round-2 verdict is `docs/trace/F6/verdicts/2-reviewer.json` (PASS; its P2 is in
`docs/plans/build.plan.md` Backlog).

Since round 2, QA run 1 failed at its UI check and became finding F6/10 (`docs/trace/F6/findings/10.json`). Judge,
not answer: (1) whether F6/10 is closed: its red (ff22bfb, F6-10.1 in UiCheck and F6-10.2 in Vitest) and green
(55feae5, `isNudging` in `book.ts`), with F6-10.1 first run at g4 (gates.log, HEAD 55feae5); (2) whether the
nudge now shows in any signed book state it should not, or fails to show in its signed nudge state; (3) anything
else new in `git diff 18f28e5..5989dcf`. David's baseline ruling for admin-resource and booking is in
`tests/ratchet.rulings.txt` (c1c7b70). Write your verdict to `docs/trace/F6/verdicts/3-reviewer.json`.

## Lessons from earlier features

The lessons of `docs/trace/F6/prompts/05-api-builder.md` § Lessons, as in the packet's `## Lessons from earlier
features`, and the F6 lessons in `docs/trace/F6/findings/1.json` to `10.json`.

## Reply: one JSON object as your agent file says
