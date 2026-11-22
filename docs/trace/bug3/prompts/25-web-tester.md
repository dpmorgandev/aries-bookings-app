# 25 · web-tester · bug3 · fail-1 red · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 31c777f)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |

## Acceptance

- Review round 1, reviewer R4 (`docs/trace/bug3/verdicts/1-reviewer.json`): opened from a booking's history link (`/activity?entityId=<booking id>`, the booking page's history-link region), the record chip names the booking again, as it did before bug3. It reads `Record` with the first listed entry's `entityLabel`, the label main's activity page shows. Today it reads `Record one record`.
- The resource case is unchanged: `Resource: Board Room` (David's ruling), read from the cached resources list.

## Task

In `src/Aries.Bookings.Web/src/app/features/activity/activity/activity.resource-chip.spec.ts` (or a sibling `activity.booking-chip.spec.ts`), add tests with the same fixtures and helpers:

1. Opened for booking 820 (an id not in the resources list), the one filter chip's text and accessible name are exactly `Record` plus booking 820's `entityLabel` from the first entry. It must fail on HEAD, which shows `one record`.
2. Opened for an id that is neither a resource nor has any entry (an empty page), the chip reads `Record one record`. This is a guard, so it may pass on HEAD.

Tag each test `AUDIT-2 · ` in its title. Change no src/ file except a throwing shell if needed. Weaken no existing assertion. Gate: `npm run build` exits 0 and `npm test -- --include <your spec>` shows test 1 failing.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F6/9: When a test asks for a read's query exactly, leave out API-4's paging defaults (page=1, pageSize=25) first, as src/testing/requests.ts queryOf does, so that paging never counts as a filter.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/7: When two contracts give the same threshold differently, take the edge case to David before red and pin it with a test; never let a brief pick a side and leave the edge unpinned.

## Reply: one JSON object as your agent file says
