---
timestamp: 2026-11-19T00:16:26Z
previous-context: 20261118-234706-f3-review-3-fail-openapi-422.md
checkpoint: false
node: F3
step: fail-1
branch: feature/F3
head: 11dfdd9
tests: not-run
next-action: Dispatch the investigator on F3/13 (QA row 7: a missing or blank reason is a 400 keyed Reason, not reason)
---
## Summary
F3/12 fixed (users PUT and deactivation declare 422; red 307aff7, green f5ea7ba); review 4 PASS from both agents (P2s only).
main had not moved, so no sync. /qa F3 ran on 0fa6be3: full suite 593/593, UiCheck 99/99, 66 new baselines.
QA row 7 fails: deactivation and retirement 400s key the error `Reason`, not the JSON path `reason` (C1.2, C2.6, C8.2);
the Api test helper Problem.NamesField matches case-insensitively by substring. Unknown-field 400s also carry a stray `request` key.
Postman row is warn: the collection trips the 10/min demo sign-in limit; paced at 6.5 s both folders pass in full.

## Done since last
11dfdd9 plan(F3): QA row 7 fails; finding 13 evidence
0fa6be3 plan(F3): review 4 PASS (reviewer, security); finding 12 fixed
b0f28e1 plan(F3): gates g1-g5 pass after finding 12
f5ea7ba fix(F3): users PUT and deactivation declare their 422
905c479 plan(F3): finding 12 api green prompt (after F3/12)
307aff7 test(F3): red for finding 12 (api)
81f714b plan(F3): finding 12 api red prompt (after F3/12)
bb1fec6 plan(F3): finding 12
72fad95 plan(F3): investigator prompt for finding 12
d5223da docs(context): f3-review-3-fail-openapi-422

## State
branch feature/F3 · head 11dfdd9 · tests not-run (593/593 on 0fa6be3) · uncommitted 0 · blockers none · 521 min on F3

## Next action
Dispatch the investigator on F3/13 (QA row 7: a missing or blank reason is a 400 keyed Reason, not reason), then route
by kind; after the fix, gates, review round 5, and /qa F3 again (a QA finding always re-runs QA).

## Open decisions
(none)

## Pointers
docs/plans/build.dag.yaml
docs/qa/F3.md
docs/trace/F3/findings/13-evidence.md
docs/trace/F3/findings/12.json
docs/trace/F3/verdicts/4-reviewer.json
docs/trace/F3/verdicts/4-security.json
