---
timestamp: 2026-11-19T22:54:56Z
previous-context: 20261119-211211-f4-merged.md
checkpoint: false
node: bug2
step: fail-1
branch: main
head: af14e9b
tests: not-run
next-action: Ask David to push main (af14e9b); in bug2, sync main, then web-tester red for bug2-1.1 and reviewer P2s R2-R4
---
## Summary
Harness change e2e-g4-evidence landed on main (af14e9b), approved by David ("a", then "yes"), cap raised for it:
/feature g4 now runs the full UiCheck suite, and FAIL-1 copies a failed run's output before anything else.
bug2 finding 1 (harness) stays waiting until bug2 syncs main. Then bug2-1.1 (per-run UiCheck output folder) goes
red, then green, together with reviewer P2s R2-R4. Then gates, review round 2, QA.
David asked about running F11 in parallel: no (both parallel_safe false, both touch app.routes.ts).
## Done since last
af14e9b harness: e2e-g4-evidence
26d28f8 plan(F11): App shell
## State
branch main · head af14e9b · tests not-run · uncommitted 0 · blockers none · 41 min on bug2
## Next action
Ask David to push main (af14e9b); in bug2, sync main, then web-tester red for bug2-1.1 and reviewer P2s R2-R4.
## Open decisions
- Push main af14e9b (David's call).
- RULE CHANGE bug2/1 criterion bug2-1.1 (per-run UiCheck output): approved by David's "a"; bug2-1.2 (trace check) dropped.
## Pointers
.claude/skills/feature/SKILL.md
docs/plans/build.dag.yaml
