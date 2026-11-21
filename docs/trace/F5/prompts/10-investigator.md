# 10 · investigator · F5 · fail-1 · round 1

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 5393531)

## Rules

The rule rows are those of `docs/trace/F5/prompts/01-api-tester.md` § Rules and the touched rows of
`docs/trace/F5/prompts/05-api-builder.md`, unchanged. The failing tests check the admin-resource and admin-resources
screens (UX-3, A11Y-1 parity) and sign in through the demo picker.

## Acceptance

Unchanged from 01.

## Task

Finding F5/1. Gate g4 (`npm run e2e -- --ignore-snapshots`) exited 1 at HEAD e239e9a: 223 passed, 2 failed, 27 did
not run. Evidence: `docs/trace/F5/findings/1-evidence.md` and `docs/trace/F5/findings/1-evidence/` (e2e.log, e2e.json,
probe.log, api logs, both error contexts). Prompts for this node: `docs/trace/F5/prompts/`.

Earlier findings with a related `root_cause_key`: `e2e-host-cross-process-stall-on-10s-grid-not-api-code`
(`docs/trace/F11/findings/2.json`, `docs/trace/bug2/findings/5.json`) and
`e2e-parallel-worker-api-stall-unattributed-no-request-db-log-unbounded-signin-click` (grep `docs/trace/*/findings/`).
Read them and say whether this is the same cause, and if it is, what that means for routing (B3).

Find the root cause and return one finding. If the cause is the host and not the code, tests or brief, say
`environment`.

## Lessons from earlier features

- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.

## Reply: one JSON object as your agent file says
