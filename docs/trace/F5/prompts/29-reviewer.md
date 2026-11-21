# 29 · reviewer · F5 · review · round 3

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 955a83c)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`, and the fixed findings' criteria in
`docs/trace/F5/findings/{2,3,4,5,6}.json`.

## Task

Review round 3 of F5 from the packet `docs/trace/F5/packet-3.md` against `docs/contracts/` (data-model C6 and C8
changed today by David). head_sha is 955a83ca49a1743084aa36350ed55ac183cf19ed (the packet commit; the prompt
commit after it touches `docs/trace/` only, so write the HEAD the hook requires). Earlier verdicts:
`docs/trace/F5/verdicts/{1,2}-*.json`.

Judge the whole node again. Points the orchestrator wants judged, not answered: (1) F5-5.3 passed at HEAD in red
and was kept as a guard (gates.log 01:03); (2) CON-10's words no longer lower-case the CON-6 flag (green 1482c2c);
(3) the Services fake was changed in a separate `Step: work` commit after green because the port changed; (4) the
round-2 P2s left open (packet § Findings), and whether any is now a P1. Write your verdict to
`docs/trace/F5/verdicts/3-reviewer.json`.

## Lessons from earlier features

The lessons in the packet's `## Lessons from earlier features`, and those from this node:

- F5/2: Bound every per-request loop by a constant or a contract cap, never by a client-sent value such as end − start, and test each rule check with a year-9999 end.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F5/5: Make each stored value canonical once on write, compare exactly what is stored with no further normalising, and answer a PUT with the stored set, never the request echoed back.
- F5/6: Before auditing a write to something with no uuid of its own, have the contract say what entity_id names and how the entry names its scope. Make row ids and now once in Services and pass them to the repository.

## Reply: one JSON object as your agent file says
