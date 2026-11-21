# 24 · web-tester · F6 · red · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD cdc2922)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |

## Acceptance

- Finding F6/6 (`docs/trace/F6/findings/6.json`): F6-6.1 to F6-6.3 hold.
- Finding F6/8 (`docs/trace/F6/findings/8.json`): F6-8.1 and F6-8.2 hold.

## Task

Red for findings F6/6 and F6/8. Read both in full. Tests only; no production code.

- **F6-6.1 (Vitest, `src/Aries.Bookings.Web/src/app/core/time/london-time.spec.ts`):** formatIfInstant on
  '9999-99-99T99:99Z', '2026-13-01T10:00:00Z' and '2026-12-03T25:00:00+01:00' does not throw and returns each input
  unchanged; the two well-formed cases (GMT and BST) still format as the criterion says.
- **F6-6.2 (Vitest, `activity-words.spec.ts`):** valueWords('9999-99-99T99:99Z') returns it unchanged, no throw.
- **F6-6.3 (Vitest, the activity component spec):** the two-entry page the criterion describes renders both
  entries newest first, Jordan Lee's Title change reading '— → 9999-99-99T99:99Z' (before's screen-reader text
  'none') and Start '→ 03/12/2026 10:00', Priya Shah's entry after it, pager page 1 of 2 with Next.
- **F6-8.1 (Vitest, `admin-resource.spec.ts` retire specs):** after a confirmed retirement of Hampstead answers 200,
  the banner link named exactly 'See every change to Hampstead' has pathname /activity and search params exactly
  `{ entityId: '00000000-0000-4000-8000-200000000004' }`.
- **F6-8.2 (UiCheck):** in `tests/Aries.Bookings.Web.UiCheck/parity/admin-resource.spec.ts`, after the success
  state's existing reach (banner visible) and its parity check, follow the link and assert the URL and the one
  GET /api/activity-entries request as the criterion says. **This edit is allowed** as an exception to "never change
  earlier tests": it adds checks after an existing reach and weakens nothing. Change no parity check, reach, fixture,
  baseline or screen.json. It must type-check.
- Each must fail at HEAD (F6-6.2 and the well-formed F6-6.1 cases may pass; say which, they guard). Titles start
  `AUDIT-2 · F6-6.x · ` or `AUDIT-2 · F6-8.x · `.
- `npm run build`, `npm run lint` and `npm test` in `src/Aries.Bookings.Web` (as `npx -y -p node@24 npm …`).
  **Do not run the UiCheck e2e**: the orchestrator runs it with David's web guard off. The orchestrator owns
  `package.json`, lockfiles, `angular.json` and tsconfig files. Nothing staged or committed.

## Lessons from earlier features

- F6/6: Format a stored value as a time only when it parses to a valid instant (better still, only for fields known to be instants), and test text that is shaped like an instant but is not a real date.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/5: Give each landmark a screen can draw more than once (one pager per list) a name unique on the page, and test the page with every list over its page size.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.

## Reply: one JSON object as your agent file says
