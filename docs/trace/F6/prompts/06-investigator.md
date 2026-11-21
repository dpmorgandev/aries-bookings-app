# 06 · investigator · F6 · fail-1 · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 7aa6fb7)

## Rules

The rule rows are those of `docs/trace/F6/prompts/01-api-tester.md` § Rules and the touched rows of
`docs/trace/F6/prompts/05-api-builder.md`, unchanged. The failing tests are the activity, admin-bookings and
admin-resource parity specs (signed screens, AUDIT-2, API-4, UTIL-2, UTIL-1 history link) and the F5-4.8 guard in
`parity/find.spec.ts`.

## Acceptance

Unchanged from 01.

## Task

Finding F6/1. Gate g4 (`npm run e2e -- --ignore-snapshots`) exited 1 at HEAD 7aa6fb7: 255 passed, 17 failed, 46 did
not run. Evidence: `docs/trace/F6/findings/1-evidence.md` and `docs/trace/F6/findings/1-evidence/` (e2e.log, e2e.json,
probe.log, api logs, one error context per failure). Prompts for this node: `docs/trace/F6/prompts/`.

The evidence groups the failures A-D by first error. They may be up to four distinct causes. Return the finding for
the cause you judge first; end `root_cause` with `Also: <cause, file:line>` for each other distinct cause, and you
will be dispatched again for them (at most three findings for this event: say which causes, if any, share one).

No earlier findings in this node. Earlier keys worth checking for reuse: grep `root_cause_key` in
`docs/trace/*/findings/*.json` (seed rows the e2e specs read, lesson F4/1; parity component counts).

## Lessons from earlier features

- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.
- F4/1: Before you brief a node whose e2e specs read seed.json rows, check that the app's seed writes those rows by then. If DATA-2 puts them in a later node, get David's yes to bring that part forward.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.

## Reply: one JSON object as your agent file says
