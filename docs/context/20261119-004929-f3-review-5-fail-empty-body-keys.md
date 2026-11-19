---
timestamp: 2026-11-19T00:49:29Z
previous-context: 20261119-001626-f3-qa-row-7-fail-reason-casing.md
checkpoint: true
node: F3
step: fail-1
branch: feature/F3
head: acece44
tests: not-run
next-action: Dispatch the investigator on F3/14 (review 5 R1: empty or null body 400 is keyed ["$.","request"])
---
## Summary
F3/13 (QA row 7, 400s keyed by C# names) fixed: Api/Errors/ValidationProblems.cs added (red 163e81d, green 9e14b08);
gates g1-g5 green on 9e14b08 (Api 208/208, UiCheck 99/99). Review 5: security PASS (P2s), reviewer FAIL on R1 (P1).
R1 reproduced live on adf437f: an empty or `null` body on deactivation, retirement, PUT and POST users gives
errors{} keys ["$.","request"]; `[]` and `"x"` give ["$"] correctly. 66 QA baselines from 0fa6be3 are parked
outside the repo; QA must re-run (a QA finding always re-runs QA) after F3/14.

## Done since last
acece44 plan(F3): review 5 FAIL (reviewer R1); finding 14 evidence
adf437f plan(F3): gates g1-g5 pass after finding 13
9e14b08 fix(F3): every 400 keyed by JSON path through ValidationProblems
34e3f23 plan(F3): finding 13 api green prompt
163e81d test(F3): red for finding 13 (api)
8026415 plan(F3): finding 13 api red prompt
ca1a433 plan(F3): finding 13
3ff4b2b plan(F3): investigator prompt for finding 13

## State
branch feature/F3 · head acece44 · tests not-run (g1-g5 green on 9e14b08) · uncommitted 0 · blockers none · 555 min on F3

## Next action
Dispatch the investigator on F3/14 (review 5 R1: empty or null body 400 is keyed ["$.","request"]), route by kind,
then red, green, gates, review round 6, /qa F3 again, and the SIGN-OFF block.

## Open decisions
(none)

## Pointers
docs/plans/build.dag.yaml
docs/trace/F3/findings/14-evidence.md
docs/trace/F3/findings/13.json
docs/trace/F3/verdicts/5-reviewer.json
docs/trace/F3/verdicts/5-security.json
docs/qa/F3.md
