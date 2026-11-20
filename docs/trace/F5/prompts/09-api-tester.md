# 09 · api-tester · F5 · red-api · round 3 (B1: g1 format)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 71a10b8)

## Rules

The rule rows are those of `docs/trace/F5/prompts/01-api-tester.md` § Rules, unchanged.

## Acceptance

Unchanged from 01.

## Task

Gate g1 `dotnet format --verify-no-changes` exits 2 at HEAD 71a10b8 (gates.log 18:51:54) on test files from your red
commits. Raw output (paths shortened to `<repo>`, the escapes as printed: `\r\n` then eight spaces):

```text
<repo>/tests/Aries.Bookings.Api.Tests/Constraints/BookingCateringEndpointTests.cs(83,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'.
<repo>/tests/Aries.Bookings.Api.Tests/Constraints/BookingCateringEndpointTests.cs(212,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'.
<repo>/tests/Aries.Bookings.Api.Tests/Constraints/BookingDecisionEndpointTests.cs(37,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'.
<repo>/tests/Aries.Bookings.Api.Tests/Constraints/ConstrainedBookingEndpointTests.cs(222,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'.
<repo>/tests/Aries.Bookings.Api.Tests/Constraints/ConstrainedBookingEndpointTests.cs(243,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'.
<repo>/tests/Aries.Bookings.Api.Tests/Constraints/ConstrainedBookingEndpointTests.cs(331,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'.
<repo>/tests/Aries.Bookings.Api.Tests/Constraints/RulesAndPreviewEndpointTests.cs(161,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'.
<repo>/tests/Aries.Bookings.Api.Tests/Constraints/TypeRulesAndPreviewEndpointTests.cs(144,17): error WHITESPACE: Fix whitespace formatting. Replace 1 characters with '\r\n\s\s\s\s\s\s\s\s'.
```

Fix the whitespace in these five files only (`dotnet format whitespace --include <path>` is fine), with no change to
any test's meaning. Then `dotnet format --verify-no-changes` must exit 0 and
`dotnet run --project tests/Aries.Bookings.Api.Tests` must still pass 473/473. Nothing staged or committed.

## Lessons from earlier features

(none for this step)

## Reply: one JSON object as your agent file says
