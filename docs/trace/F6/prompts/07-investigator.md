# 07 · investigator · F6 · fail-1 · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD a71ba43)

## Rules

The rule rows are those of `docs/trace/F6/prompts/01-api-tester.md` § Rules and the touched rows of
`docs/trace/F6/prompts/05-api-builder.md`, unchanged.

## Acceptance

Unchanged from 01.

## Task

Finding F6/2, the same g4 event as F6/1 (evidence `docs/trace/F6/findings/1-evidence.md` and
`docs/trace/F6/findings/1-evidence/`). F6/1 (`docs/trace/F6/findings/1.json`) covers group A and ends `root_cause`
with "Also: two web code causes, which can share one finding". This finding is that cause:

1. `src/Aries.Bookings.Web/src/app/features/bookings/admin-bookings/admin-bookings.html:35-47`: the statusTag
   template switches on booking.status only, so the Kew Block row shows Confirmed where the signed confirm, busy,
   cancelled and reject pages draw a block status tag (group B's status-tag failures).
2. `src/Aries.Bookings.Web/src/app/features/activity/activity/activity-words.ts:33`: a clock-time regex outside
   core/time trips the F5-4.8 guard (group D).

Confirm or correct each, say whether they share one finding, and return it. Do not cover group A or the test-reach
causes (admin-bookings reject's pagination, admin-resource loading's skeleton); those are F6/1 and F6/3.

## Lessons from earlier features

- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.

## Reply: one JSON object as your agent file says
