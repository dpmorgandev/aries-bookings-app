# 21 · api-tester · bug3 · fail-1 red · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD b285170)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |

## Acceptance

- Finding bug3/4 (`docs/trace/bug3/findings/4.json`): criteria bug3-4.1 to bug3-4.4.
- Finding bug3/6 (`docs/trace/bug3/findings/6.json`): criteria bug3-6.1 to bug3-6.4.

## Task

Write each testable criterion of findings bug3/4 and bug3/6 as a test in `tests/Aries.Bookings.Api.Tests` (real Postgres), each tagged with its Rule trait and named for its criterion id. Read both finding files for the root cause and the proposed test shape.

- bug3/4: drive the assistant through its scripted fake model (assistant C12), one turn per tool call, and call IBookingService.ListAsync directly for bug3-4.2. bug3-4.1 and bug3-4.2 must fail on HEAD (the 500, or the ArgumentOutOfRangeException). bug3-4.3 and bug3-4.4 pin guards that already hold, so they may pass on HEAD: name each such test in your reply's notes as a guard.
- bug3/6: make the confirmation's write fail for real, as the finding says. Hold the owner's users row FOR NO KEY UPDATE as AssistantConfirmationRaceTests does, and wait until the confirmation is a lock waiter. Then end its backend (pg_terminate_backend) for the 500 case, or cancel the client's request for the cancelled case. Then release the hold and retry. All four must fail on HEAD (the retry or the rejection gets 409 AGENT-3).
- Change no src/ file, except for a throwing stub if a test needs a member that does not exist. Weaken no existing assertion.

Gate after you stop: `dotnet build Aries.Bookings.sln -warnaserror` exits 0, and each new test class run with `--filter-class` fails on every criterion test that is not a named guard.

## Lessons from earlier features

- F8/5: When a brief or criterion asks for a caught exception to be logged, name architecture C10. Tell the builder to log SecretRedactor.Redact(exception.ToString()) with no exception object attached, and the tester to throw a message that holds a secret and check every captured line and exception text for it.
- F8/4: When a route answers 404 for a kind (a Block), check the kind before the owner-or-admin check, and test that 404 as a Member, another Admin and the maker.
- F8/3: When a C2.8 words row is signed after a red step, re-brief that side's tester to assert each title and detail exactly with Problem.AssertWords, with a BST date for any London HH:mm, before the builder is dispatched.
- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.
- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
- F6/9: When a test asks for a read's query exactly, leave out API-4's paging defaults (page=1, pageSize=25) first, as src/testing/requests.ts queryOf does, so that paging never counts as a filter.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/7: When two contracts give the same threshold differently, take the edge case to David before red and pin it with a test; never let a brief pick a side and leave the edge unpinned.

## Reply: one JSON object as your agent file says
