# 02 · api-tester · bug3 · red-api · round 1 (follow-up)

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD a6ecd26)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |

## Acceptance

- t1: a failing test reproduces each symptom below, tagged Rule AGENT-1, failing for the reported reason.

## Task

Your red api commit is 54d06eb. David has since approved a SPEC FIX (commit a6ecd26), and `docs/contracts/assistant.md`
C2 now reads:

- `find_resources` returns ≤ 20 `{ref, id, name, type, seats, location, features}`, where `ref` = `R1…`, valid for
  this conversation.
- `propose_booking` takes `resource, startLocal, endLocal, attendees, title, catering?`, where `resource` is a ref
  `R1…` from this conversation or the resource id, and the toolbox resolves it.

Re-read C2 (and C12, testing without OpenAI). Add red tests for two more items:

- **8a · resource refs.** The model once copied a wrong 36-character id and got RES-1 (an unknown resource). Test:
  - `find_resources` (and `search_availability`, if C2 gives it refs; check the row) returns a `ref` per item;
  - `propose_booking` with `resource: "R2"` proposes that resource;
  - with the resource's id it still works;
  - an unknown ref answers the tool's `{ok: false, …}` with RES-1 words and writes nothing;
  - a ref from another conversation does not resolve.
  The strict tool schema's property is `resource`, not `resourceId`.
- **8b · features.** `find_resources` items carry `features`, so "which rooms have a screen?" can be answered. Test
  that the items list each resource's features as the resources route gives them.

Same rules as before: throwing stubs only where needed to compile, `[Trait("Rule", "AGENT-1")]`, the build exits 0,
each new test fails on HEAD for its symptom, nothing staged or committed. If the OpenAPI or tool-schema snapshot
tests pin the old `resourceId` property, update their expectations to the new contract and say so in `notes`.

## Lessons from earlier features

- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.

## Reply: one JSON object as your agent file says
