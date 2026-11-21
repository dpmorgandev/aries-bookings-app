# 16 · api-tester · F7 · red-api · round 4 · after F7/1, F7/2

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD ae96fb6)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |

Touched: API-1.

## Acceptance

The criteria of findings `docs/trace/F7/findings/1.json` (F7-1.1, F7-1.2, F7-1.3) and
`docs/trace/F7/findings/2.json` (F7-2.1 to F7-2.5), each its own test. Read both findings in full.

## Task

Two findings from review round 1, both on the tests side, in one round.

**F7/1 (red).** The `ck_constraints_values` check-constraint SQL in the EF model is a raw string that takes the
source file's line endings, so the model, the snapshot and the new migration's Designer disagree between a CRLF and an
LF checkout. Write F7-1.1, F7-1.2 and F7-1.3 as tests in `tests/Aries.Bookings.Architecture.Tests` or
`tests/Aries.Bookings.Api.Tests` (your call; the model and snapshot need no database: build the design-time model with
the Npgsql provider and no connection, and use EF's migrations model differ for F7-1.3, as `dotnet ef migrations
has-pending-model-changes` does). Each carries `[Trait("Rule", "AUDIT-4")]` and a `Finding` trait or a title naming
F7-1.x. F7-1.1 and F7-1.2 must fail at HEAD on this checkout for the reason the finding names (a carriage return in
the model's or the snapshot's SQL); F7-1.3 may pass here (both sides are CRLF on Windows): say so in your notes.

**F7/2 (guards, brief fix).** My red brief (prompt 01) left out api-contract C7 and C10.2 and lesson F3/12. Read
`docs/contracts/api-contract.md` C7, C8.9 and C10.2 and `docs/contracts/assistant.md` C6, and the existing route-table
tests (`tests/Aries.Bookings.Api.Tests/Platform/OpenApi*.cs`,
`tests/Aries.Bookings.Api.Tests/Utilisation/OpenApiUtilisationAndActivityTests.cs`). Add
`tests/Aries.Bookings.Api.Tests/Assistant/OpenApiAssistantTests.cs`: F7-2.1 to F7-2.5, reading `/openapi/v1.json`
through ApiFactory, with the HTTP method as a parameter of the helper (four routes are POST), the statuses of
assistant C6 plus 401, `application/problem+json` on the problem statuses, and the two over-declaration guards (no 503
on status, no 422 on rejection). Traits: `Rule` API-1 plus the AGENT rule each serves. These are expected to pass at
HEAD (the controller declares the statuses): they are guards; name each in your notes. If one fails, say which
status is missing; do not change the controller.

`dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0. Run
each new class with `dotnet run --project tests/<project> -- --filter-class <Class>` (Docker is up). No production
change. Nothing staged or committed.

## Lessons from earlier features

- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
- F3/12: When a fix adds or removes a status on a route, brief the tester to update the C10.2 OpenAPI route-table test and the builder to update that action's [ProducesResponseType] list (C7) in the same round.

## Reply: one JSON object as your agent file says
