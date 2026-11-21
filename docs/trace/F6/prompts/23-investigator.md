# 23 · investigator · F6 · fail-1 · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 84ef89c)

## Rules

The rule rows are those of `docs/trace/F6/prompts/09-web-tester.md` § Rules (UTIL-1, UTIL-2, AUDIT-2, API-4; touched
CON-9, CON-10), unchanged.

## Acceptance

Unchanged from 01.

## Task

Finding F6/8, from blind review round 1 (head_sha 9559eb4). Evidence: `docs/trace/F6/findings/6-evidence.md` (row
k 8) and reviewer R2 in `docs/trace/F6/verdicts/1-reviewer.json`: the admin-resource retire banner's "See every
change to {name}" links `/activity?resourceId=…`
(`src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html:234`), the activity page reads
only `entityId` (`activity.ts:40`), so the link opens everyone's unfiltered activity; no test covers it. The reviewer
says api-contract C8.8 has a booking or resource page link with entityId set, while the signed admin-resource pages
(ready.html:277, success.html:223) write `?resourceId=`.

Confirm or correct it: quote C8.8 and web-architecture's routes for /activity exactly, list every history link in the
app and on the signed pages with its query, and say whether the fix is the screen (use entityId as resource-use and
booking already do), the activity page (also read resourceId), or the contract or signed href. Whether a signed href
differs from the app is not a parity check; say whether any parity check reads it. Return one finding. Do not cover
S1 (F6/6) or R1 (F6/7). Earlier findings and their keys: `docs/trace/F6/findings/1.json` to `7.json`.

## Lessons from earlier features

- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.

## Reply: one JSON object as your agent file says
