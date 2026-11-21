# 22 · reviewer · F5 · review · round 2

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD f1f4961)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`, and the fixed findings' criteria in
`docs/trace/F5/findings/{2,3,4}.json`.

## Task

Review round 2 of F5 from the packet `docs/trace/F5/packet-2.md` (rule rows, the node's DAG entry, David's rulings,
findings, lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
f1f4961aa9d8220ad68f2074a71ea73fdb610aff (the packet commit; the prompt commit after it touches `docs/trace/` only).
Round 1's verdicts are `docs/trace/F5/verdicts/1-*.json`. The diff leaves out the copied run logs in
`docs/trace/F5/findings/1-evidence/`.

Judge the whole node again, not only the fixes. Points the orchestrator wants judged, not answered: (1) F5-2.3 ×2 and
F5-2.4 passed at HEAD in red and were kept as guards (gates.log 23:21); (2) audit before/after for CON-4 and CON-6 are
now stored values, not CON-10 words; (3) the 3-argument `GetTypeRulesAsync` is kept beside the slot method because
Services tests call it; (4) Find's rules-read failure alert title "The opening hours didn't load." is not pinned by
any contract; (5) the round-1 P2s left open (packet § Findings), and whether any is now a P1. Write your verdict to
`docs/trace/F5/verdicts/2-reviewer.json` with `head_sha` as above.

## Lessons from earlier features

The lessons in the packet's `## Lessons from earlier features`, and the three from this node:

- F5/2: Bound every per-request loop by a constant or a contract cap, never by a client-sent value such as end − start, and test each rule check with a year-9999 end.
- F5/3: Decide whether a write changed anything by comparing the stored typed values, sets by their contents, never display words, and test each write with a non-whole-hour value.
- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.

## Reply: one JSON object as your agent file says
