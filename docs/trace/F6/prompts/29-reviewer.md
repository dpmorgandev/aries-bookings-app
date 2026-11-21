# 29 · reviewer · F6 · review · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 9a50074)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`.

## Task

Review round 2 of F6 from the packet `docs/trace/F6/packet-2.md` against `docs/contracts/`. The code reviewed is the
packet commit 9a500740197d0ca201d1ed1af004ef3506bd3270; the commit after it (this prompt and the security prompt)
touches `docs/trace/` only. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook requires HEAD).
Your round-1 verdict is `docs/trace/F6/verdicts/1-reviewer.json`; its P1s became findings F6/7 (R1) and F6/8 (R2),
its P2s are in `docs/plans/build.plan.md` Backlog.

Judge, not answer: (1) whether R1 and R2 are closed: F6/7's SPEC FIX (commit 79bf7f2, David's words in requirements.md
§7) and its edge tests (7f58d35, passing at HEAD as guards, no green step), and F6/8's fix (42480d1, with F6-8.1 and
F6-8.2); (2) F6/6's formatIfInstant change (42480d1) and its tests (283a830); (3) F6/9's correction of F6-8.2
(1933e16, `filtersOf` in UiCheck support) after it first ran at g4; (4) anything new in the diff since round 1
(`git diff 9559eb4..9a50074`). Write your verdict to `docs/trace/F6/verdicts/2-reviewer.json`.

## Lessons from earlier features

The lessons of `docs/trace/F6/prompts/05-api-builder.md` § Lessons, as in the packet's `## Lessons from earlier
features`, and the F6 lessons in `docs/trace/F6/findings/1.json` to `9.json`.

## Reply: one JSON object as your agent file says
