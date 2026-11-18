---
timestamp: 2026-11-18T14:57:30Z
previous-context: 20261118-141801-f2-merged.md
checkpoint: false
node: F2
step: fail-1
branch: main
head: 389938c
tests: not-run
next-action: David: push main; answer SPEC FIX F2/6, F2/7 and HARNESS qa-start-and-trace-shield, then g1-attribution
---
## Summary
F2 merged locally (9a6e88b); the push is blocked on the token's missing workflow scope, David is remote for about
2 h. Three post-merge harness causes are findings: F2/5 (qa step 3 content root, harness), F2/6 (trace tool not
shielded from root central packages, spec), F2/7 (stop hook G1 blames pre-existing dirty paths, spec). Harness cap
raised to 4 h by David; 109 min used.
## Done since last
579471e plan(F2): harness evidence after merge
a5594f3 plan(F2): finding 5, prompt for cause B
0aadc02 plan(F2): finding 6, prompt for cause C
389938c plan(F2): finding 7
## State
branch main · head 389938c · tests not-run · uncommitted 0 · blockers push, SPEC FIX F2/6, F2/7, HARNESS · 846 min on F2
## Next action
David: push main; answer SPEC FIX F2/6, F2/7 and HARNESS qa-start-and-trace-shield, then g1-attribution
## Open decisions
- Push of main: needs a token with workflow scope
- SPEC FIX F2/6 traceability C1: add tools/trace/Directory.Packages.props
- SPEC FIX F2/7 harness C8: attributed G1 baseline replaces the clean-tree premise
- HARNESS qa-start-and-trace-shield (F2/5, F2/6) and g1-attribution (F2/7)
- Not yet a finding: CI has no trace check-commits step although traceability C4 says it does
- RELEASE F2 after CI is green on main
## Pointers
docs/trace/F2/findings/5.json
docs/trace/F2/findings/6.json
docs/trace/F2/findings/7.json
