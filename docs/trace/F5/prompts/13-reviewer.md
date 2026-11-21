# 13 · reviewer · F5 · review · round 1

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 5f7b9da)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`.

## Task

Review round 1 of F5 from the packet `docs/trace/F5/packet-1.md` (rule rows, the node's DAG entry, David's rulings,
findings, lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
5f7b9dae06f638ac2981da56bffda3e9bc0ba277 (the packet commit; the prompt commit after it touches `docs/trace/` only).
The diff leaves out the copied run logs in `docs/trace/F5/findings/1-evidence/`; read them in place if you need them.

Points the orchestrator wants judged, not answered: (1) `BookingService` keeps its old 6-argument constructor, chained
through `NoConstraintsOrCatering`, because existing Services tests call it; (2) `IUnitOfWork.RollbackAsync` was added
as a default interface method for the CON-8 lock's transaction; (3) the seed gives the Board Room CON-9 (data-model
C10, "only if CON-9 ships"); (4) the web-tester added `ParityOptions.ruledLines` to parity check 7 for C2.8's ruled
lines, beyond its dispatch; (5) Find decides out-of-hours in the browser by reading `HH:mm–HH:mm` out of the API's
CON-4 words; (6) step 5 refactor ran after a first g1–g5 pass, and g1–g5 then ran again at 7643397; (7) every roles
check fell back to the whole tree (no `--since` baseline), and `tests/rule-counts.json` is left uncommitted for the QA
commit; (8) the initial web bundle is 669 kB against the 650 kB warning budget; (9) the C2.8 placeholder choices
(`{type}` the wire value, `{status}` lower case, `3.5 h`, `18:00–01:00`). Write your verdict to
`docs/trace/F5/verdicts/1-reviewer.json` with `head_sha` as above.

## Lessons from earlier features

The lessons of `docs/trace/F5/prompts/05-api-builder.md` § Lessons, as in the packet's `## Lessons from earlier
features`.

## Reply: one JSON object as your agent file says
