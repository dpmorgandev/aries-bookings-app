# bug3 finding 8 · evidence

Source: the red step for finding bug3/6 (commit at HEAD, `test(bug3): red for findings 4 and 6`). The api-tester's reply notes a second cause that finding 6 does not name. The tester's words, verbatim:

> STOP BEFORE GREEN: bug3/6 has a second root cause that the finding does not name. On HEAD the key is NOT freed after a write that throws. The finding says IdempotencyFilter.cs:82 'rightly frees the key'; that is true only for a Result failure. Server log from this run: after pg_terminate_backend, IdempotencyStore.DeleteAsync throws 'InvalidOperationException: Transaction is already completed'. After the client cancels, it throws 'PostgresException 25P02: current transaction is aborted'. The cause is the transaction UnitOfWork.BeginAsync (UnitOfWork.cs:18) opens on the request's DbContext. Nothing rolls it back when the lock statement throws before SaveChangesAsync, so the release runs inside a dead transaction and the key row stays in progress.

Gate run (gates.log): `--filter-class AssistantConfirmationWriteFailureTests` · 4 failed. bug3-6.1's same-key retry gets 409 /problems/idempotency-key-in-progress. bug3-6.2 times out waiting 10 s for the key row to be deleted.

Tests: `tests/Aries.Bookings.Api.Tests/Assistant/AssistantConfirmationWriteFailureTests.cs`. Report: `artifacts/test-results/red-AssistantConfirmationWriteFailureTests.xml` (not committed).
