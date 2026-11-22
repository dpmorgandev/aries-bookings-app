# 09 · investigator · F8 · fail-1 · round 1 · finding 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD after "docs(context): f8-finding-1")

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

The failing test belongs to an earlier node's rule (F5's CON-1/CON-4 far-future-end tests, api-contract F5_2_5).

## Acceptance

One finding JSON for finding 1 (`docs/trace/F8/findings/1.json`), with the root cause from the evidence, its kind,
its key, the fix in words and Given/When/Then criteria.

## Task

Gate g3 failed at HEAD 8a626b2. Evidence: `docs/trace/F8/findings/1-evidence.md` and
`docs/trace/F8/findings/1-evidence/` (the xunit XML and the run log). Prompts so far: `docs/trace/F8/prompts/`.

`Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests.F5_2_5_A_Room_search_ending_in_year_9999_is_200_with_an_empty_array_in_under_2_s`
expects 6 rooms in its warm-up search and gets 7. Find why it fails now, when the same class passed in F7's g3:
read the test class, its fixture (`IClassFixture<ApiFactory>`), how xunit v3 orders tests within a class here, and
whether anything in F8's diff (`git diff main...HEAD -- src tests`) changes the room count, the order, or the
fixture (for example a hosted service, the API's clock, the seeded rooms, or the test assembly's tests). Say
whether the defect predates F8 and only surfaced now, and what made it surface.

Earlier findings with related keys, to compare: F11/3 `journey-reach-counts-shared-list-against-seed-total-on-shared-db`,
F4/7 `journeys-identify-own-write-by-shared-title-on-shared-db`.

## Lessons from earlier features

- F4/7: Have every e2e journey find its own write by the id the API returned, never by a title, name or slot that another journey on the one shared seeded database may also write, and prove it with a --workers=1 journeys-only run.

## Reply: one JSON object as your agent file says
