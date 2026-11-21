# 27 · investigator · F6 · fail-1 · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 9b6e9a6)

## Rules

The rule rows are those of `docs/trace/F6/prompts/24-web-tester.md` § Rules (AUDIT-2, API-4), unchanged.

## Acceptance

Unchanged from 01.

## Task

Finding F6/9: gate g4 failed at HEAD 7f58d35 on the new UiCheck test F6-8.2
(`tests/Aries.Bookings.Web.UiCheck/parity/admin-resource.spec.ts:127`, red 283a830). Evidence:
`docs/trace/F6/findings/9-evidence.md` and `docs/trace/F6/findings/9-evidence/`. Its last assertion (line 147)
expects the GET /api/activity-entries query to equal exactly `{ entityId }`; the app also sends `page: "1"`.

Say whether the cause is the test (the criterion in `docs/trace/F6/findings/8.json` says "no other filter", and page
is paging, not a filter: what does api-contract C8.8 call each query parameter, and does the activity page always
send page?), the screen, or the criterion's wording; and return one finding. Earlier findings and their keys:
`docs/trace/F6/findings/1.json` to `8.json`.

## Lessons from earlier features

- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.
- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.

## Reply: one JSON object as your agent file says
