# 14 · investigator · F7 · fail-1 · round 1

Node: F7 · The booking assistant
Worktree: .claude/worktrees/F7 (HEAD 841fb6e)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |

## Acceptance

- The node's acceptance is unchanged (`docs/trace/F7/prompts/01-api-tester.md`).

## Task

Finding F7/1, from blind review round 1: reviewer item **R1** (P1) in `docs/trace/F7/verdicts/1-reviewer.json`.
Evidence: `docs/trace/F7/findings/1-evidence.md`. Prompts for this node: `docs/trace/F7/prompts/`.

R1 says the migration snapshot (`src/Aries.Bookings.Persistence/Migrations/BookingsDbContextModelSnapshot.cs:444`)
and the new migration's Designer store `ck_constraints_values` with CRLF while the earlier migrations use LF, so on
an LF checkout (ubuntu CI, the Render build) the model and the snapshot differ, and the CI step
`dotnet ef migrations has-pending-model-changes` (`.github/workflows/ci.yml`) and EF's PendingModelChangesWarning at
start-up would fail. The gates ran only on this Windows checkout. Judge whether this is real (read the configuration
that writes the check constraint, the snapshot, the earlier Designer files, `.gitattributes`, and how git stores the
file), find where the line endings enter, and propose the fix in words with Given/When/Then criteria that would catch
it on any checkout. This is one cause; F7/2 (R2) is investigated separately.

No earlier findings in this node. Earlier keys worth checking for reuse: grep `root_cause_key` in
`docs/trace/*/findings/*.json`.

## Lessons from earlier features

- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.
- F3/12: When a fix adds or removes a status on a route, brief the tester to update the C10.2 OpenAPI route-table test and the builder to update that action's [ProducesResponseType] list (C7) in the same round.

## Reply: one JSON object as your agent file says
