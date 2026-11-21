# 25 · web-builder · F6 · green · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 283a830)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |

## Acceptance

- Findings F6/6 (`docs/trace/F6/findings/6.json`) and F6/8 (`docs/trace/F6/findings/8.json`): every criterion holds.

## Task

Green for findings F6/6 and F6/8. Read both in full. The failing tests are the `AUDIT-2 · F6-6.x · …` and
`AUDIT-2 · F6-8.1 · …` cases in `core/time/london-time.spec.ts`, `activity/activity/activity-words.spec.ts`,
`activity/activity/activity.spec.ts` and `resources/admin-resource/admin-resource.spec.ts` (F6-8.2 in UiCheck runs
at g4).

- **F6/6:** in `src/Aries.Bookings.Web/src/app/core/time/london-time.ts`, formatIfInstant returns the text unchanged
  unless it matches the instant shape **and** parses to a valid Date; never call the formatter on an invalid one.
  Keep the check inside core/time. valueWords needs no change beyond calling the safe helper.
- **F6/8:** in `admin-resource.html`, the retire success banner's 'See every change to {name}' link sends
  `entityId` set to the retired resource's id, as `resource-use.html` and `booking.html` already do. Keep its words
  and data-comp. Do not make the activity page read resourceId.
- No test file changes; no reach, parity spec, screen.json, signed page or baseline change. No API, contract or
  package change; `package.json`, lockfiles, `angular.json` and tsconfig files are the orchestrator's.
- Gate the orchestrator runs: `npm run build`, `npm run lint`, `npm test` in `src/Aries.Bookings.Web` (as
  `npx -y -p node@24 npm …`), all passing. Run them yourself first. **Do not run the UiCheck e2e.** Nothing staged
  or committed.

## Lessons from earlier features

- F6/6: Format a stored value as a time only when it parses to a valid instant (better still, only for fields known to be instants), and test text that is shaped like an instant but is not a real date.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/2: Draw every list row from Booking.kind as well as status (a Block gets the kit's block tag, no person, both ends in full), and keep every date or time pattern, recognising included, in core/time.
- F6/5: Give each landmark a screen can draw more than once (one pager per list) a name unique on the page, and test the page with every list over its page size.

## Reply: one JSON object as your agent file says
