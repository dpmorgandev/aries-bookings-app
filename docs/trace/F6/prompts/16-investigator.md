# 16 · investigator · F6 · fail-1 · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 03abe77)

## Rules

The rule rows are those of `docs/trace/F6/prompts/09-web-tester.md` § Rules (UTIL-1, UTIL-2, AUDIT-2, API-4; touched
CON-9, CON-10), unchanged. The failing journey is tagged A11Y-1:

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

Unchanged from 01.

## Task

Finding F6/5: gate g4 failed at HEAD d96f6cd. Every parity state passed; the journeys ran for the first time in F6 and
one failed: `journeys/app-shell.spec.ts:166` (Sam on /bookings at 1440), axe `landmark-unique` on
`section[aria-labelledby="mb-upcoming"] > .k-pagination[aria-label="Pages"]`. Evidence:
`docs/trace/F6/findings/5-evidence.md` and `docs/trace/F6/findings/5-evidence/`.

Earlier findings in this node, with their keys: `docs/trace/F6/findings/1.json` to `4.json`. Prompts:
`docs/trace/F6/prompts/`.

Say what F6 changed that makes the page draw two navigation landmarks with the same name (which commit and file),
whether the fix belongs in the screen, the kit pagination, or the signed design (what the signed my-bookings page
names each pager), and return one finding. Say also whether any other F6 screen draws two pagers on one page with the
same name, and whether the green briefs barring the UiCheck run (prompts 04 and 10) let this through.

## Lessons from earlier features

- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.
- F6/4: Give every kit button inside a confirm dialog the data-comp its signed page gives it, default or disabled from the write state, and test each dialog button's data-comp in Vitest.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.

## Reply: one JSON object as your agent file says
