# 08 · investigator · F6 · fail-1 · round 1

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD a71ba43)

## Rules

The rule rows are those of `docs/trace/F6/prompts/01-api-tester.md` § Rules and the touched rows of
`docs/trace/F6/prompts/05-api-builder.md`, unchanged.

## Acceptance

Unchanged from 01.

## Task

Finding F6/3, the same g4 event as F6/1 (evidence `docs/trace/F6/findings/1-evidence.md` and
`docs/trace/F6/findings/1-evidence/`). F6/1 (`docs/trace/F6/findings/1.json`) ends `root_cause` with "Also: two web
test-reach causes, which can share one finding". This finding is that cause:

1. `tests/Aries.Bookings.Web.UiCheck/parity/admin-bookings.spec.ts:131-135` reaches reject through the Pending
   filter, which leaves one row, so no pagination shows; the signed reject page is the unfiltered last page.
2. `tests/Aries.Bookings.Web.UiCheck/parity/admin-resource.spec.ts:61-65` holds only GET /api/resources/<id>; the
   utilisation summary's own read answers, so its skeleton never shows in loading.

Confirm or correct each (is it the test's reach, or the screen?), say whether they share one finding, and return it.
Do not cover group A or the two web code causes; those are F6/1 and F6/2. Say whether the brief (prompt 02 barred the
UiCheck run in red) is the root cause kind here.

## Lessons from earlier features

- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.

## Reply: one JSON object as your agent file says
