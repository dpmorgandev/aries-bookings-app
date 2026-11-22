# 24 · api-builder · bug3 · fail-1 green · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 5b44115)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |

## Acceptance

- Finding bug3/4 (`docs/trace/bug3/findings/4.json`): bug3-4.1 to bug3-4.4.
- Finding bug3/6 (`docs/trace/bug3/findings/6.json`): bug3-6.1 to bug3-6.4.
- Finding bug3/8 (`docs/trace/bug3/findings/8.json`): bug3-8.1 to bug3-8.3. For bug3-8.3, use the tested ending (201 for 13:00–14:00), not the contradictory 422 wording.

## Task

Make the failing tests pass, following each finding's proposed_fix:

- `tests/Aries.Bookings.Api.Tests/Assistant/AssistantExtremeDateToolTests.cs` (bug3/4): guard the to-date edge in BookingRepository.ListAsync (Persistence), as ActivityRepository does: no upper bound when To is the calendar's last day. Also check that From = DateOnly.MinValue stays safe. Add no tool-only guard. Leave the REST 400 unchanged.
- `tests/Aries.Bookings.Api.Tests/Assistant/AssistantConfirmationWriteFailureTests.cs` (bug3/6): when the confirmation's write throws (OperationCanceledException included), release the proposal's claim and leave it Pending, then rethrow unchanged. Do not mark it Failed, and queue no developer note. Correct the Claim and TryClaim summaries.
- `tests/Aries.Bookings.Api.Tests/Idempotency/BookingWriteFailureIdempotencyTests.cs` (bug3/8):
  - IdempotencyStore runs each statement on its own short-lived context from an EF Core context factory registered beside the scoped context. This is the package already referenced, so it is not a new package.
  - UnderUserLockAsync rolls back on every exception, using CancellationToken.None, and the rollback's own failure never replaces the original exception.
  - UnitOfWork.RollbackAsync clears its transaction even when the rollback throws.

Change no test. When done, run each class above with `--filter-class`, then the whole of `tests/Aries.Bookings.Api.Tests`, and report the counts. The existing race tests (AssistantConfirmationRaceTests) and idempotency tests must stay green.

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
