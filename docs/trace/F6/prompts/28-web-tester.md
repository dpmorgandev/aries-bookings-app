# 28 · web-tester · F6 · red · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 13d380c)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |

## Acceptance

- Finding F6/9 (`docs/trace/F6/findings/9.json`): F6-9.1 holds.

## Task

Correct the F6-8.2 test for finding F6/9. Read the finding in full. Tests only; no production code.

- In `tests/Aries.Bookings.Web.UiCheck/parity/admin-resource.spec.ts`, F6-8.2's last assertion (line 147): before
  the exact comparison, leave out API-4's paging defaults from the read's query (page only when '1', pageSize only
  when '25', as `src/Aries.Bookings.Web/src/testing/requests.ts` queryOf does), then compare what is left exactly
  with `{ entityId: <Hampstead's id> }`. A shared defaults-dropping helper in UiCheck support is fine; leave the
  existing `queryOf` in `support/utilisation.ts` unchanged for its callers.
- Keep the URL check and the one-read check. Change no reach, parity check, fixture, baseline, screen.json or other
  test. It must type-check.
- The screen is correct, so the corrected test is expected to pass at g4; the orchestrator runs it with David's web
  guard off. **Do not run the UiCheck e2e.** `npm run lint` and `npm test` in `src/Aries.Bookings.Web` (as
  `npx -y -p node@24 npm …`) must still pass. Nothing staged or committed.

## Lessons from earlier features

- F6/9: When a test asks for a read's query exactly, leave out API-4's paging defaults (page=1, pageSize=25) first, as src/testing/requests.ts queryOf does, so that paging never counts as a filter.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.

## Reply: one JSON object as your agent file says
