# 23 · api-tester · bug3 · fail-1 red · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD b062e5a)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |

## Acceptance

- Finding bug3/8 (`docs/trace/bug3/findings/8.json`): criteria bug3-8.1 to bug3-8.3.

## Task

Write each criterion of finding bug3/8 as a test in `tests/Aries.Bookings.Api.Tests` (real Postgres) for POST /api/bookings, each tagged Rule API-5 and named for its criterion id. Read the finding for the root cause. Use the same lock-hold technique as `tests/Aries.Bookings.Api.Tests/Assistant/AssistantConfirmationWriteFailureTests.cs`: hold the owner's users row FOR NO KEY UPDATE, wait for the lock waiter, then use pg_terminate_backend or a client cancel. Share its helpers rather than copying them.

- bug3-8.1 and bug3-8.2 must fail on HEAD, because the key stays in progress.
- bug3-8.3's then-clause contradicts itself. Use its corrected ending: after the 409 BOOK-1 the key row is gone, so the second request with the same key reserves it anew and answers 201 for 13:00–14:00, with one completed row for b3 holding status_code 201. It is a guard (a Result refusal already frees the key), so it may pass on HEAD: name it as a guard in your notes.
- Change no src/ file. Weaken no existing assertion.

Gate after you stop: `dotnet build Aries.Bookings.sln -warnaserror` exits 0, and the new test class run with `--filter-class` fails on bug3-8.1 and bug3-8.2.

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
