# 26 · web-builder · bug3 · fail-1 green · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 8777c71)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |

## Acceptance

- `src/Aries.Bookings.Web/src/app/features/activity/activity/activity.booking-chip.spec.ts` passes. Opened for an id that is not in the cached resources list, the record chip reads `Record` with the first listed entry's `entityLabel`, or `Record one record` when there is no entry.
- `activity.resource-chip.spec.ts` stays green: a resource id still reads `Resource: <name>` from the cached list.

## Task

Change `recordChip()` in `src/Aries.Bookings.Web/src/app/features/activity/activity/activity.ts` (about line 241) so its non-resource branch uses the first entry's `entityLabel`, as main did, and correct its summary comment. Change no test. Then run `npx -y -p node@24 npm test` (the whole web suite), `npm run lint` and `npm run build`, and report the counts.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.

## Reply: one JSON object as your agent file says
