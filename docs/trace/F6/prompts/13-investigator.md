# 13 · investigator · F6 · fail-1 · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD a98f079)

## Rules

The rule rows are those of `docs/trace/F6/prompts/09-web-tester.md` § Rules (UTIL-1, UTIL-2, AUDIT-2, API-4; touched
CON-9, CON-10), unchanged.

## Acceptance

Unchanged from 01.

## Task

Finding F6/4: gate g4 failed at HEAD dd6adde, after the FAIL-1 re-entry for F6/1-F6/3. Evidence:
`docs/trace/F6/findings/4-evidence.md` and `docs/trace/F6/findings/4-evidence/` (e2e.json, e2e.log, error contexts,
probe.log, api logs). Six tests, both widths: admin-bookings · confirm and busy fail `cancel-any has a button
component`; admin-bookings · reject fails `approvals has a button component` (parity.ts:210). These checks first ran
in this event: at F6/1's g4 these states stopped earlier (status tag, pagination).

Earlier findings in this event chain, with their keys: `docs/trace/F6/findings/1.json`
(`seed-audit-c10-narrower-than-signed-activity-fixture-no-catering-orders`), `2.json`
(`f6-web-admin-bookings-block-row-ignores-kind-and-instant-regex-outside-core-time`), `3.json`
(`f6-uicheck-reach-reject-via-pending-filter-and-loading-holds-only-resource-read`). Prompts:
`docs/trace/F6/prompts/`.

Say whether the cause is the screen (the region's dialog or action buttons not drawn with the kit button and its
data-comp), the test's reach (the state not reached as its signed page draws it), or the signed screen.json; whether
the three states share one cause; and return one finding. If a second distinct cause shows, name it in notes.

## Lessons from earlier features

- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.

## Reply: one JSON object as your agent file says
