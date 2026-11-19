---
timestamp: 2026-11-19T12:24:42Z
previous-context: 20261119-043217-bug1-qa-waiting-sign-off.md
checkpoint: true
node: bug1
step: merge
branch: main
head: 30af157
tests: not-run
next-action: Watch CI on main for 30af157; green → ask David RELEASE F10 to live; red → /plan-bug
---
## Summary
bug1 signed off by David ("sign off", 2026-11-19 12:14 UTC), merged to main (30af157, --no-ff) and pushed with
David's approval. A held e2e write now goes to a local sink, never the shared database. QA on e2b1703 all pass,
651/651, shots 103/103 against the committed baselines. bug1 acceptance 3 and F10-1.3 wait on the CI run on main.
## Done since last
30af157 merge(bug1): CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
80119c3 signoff(bug1): CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
## State
branch main · head 30af157 · tests not-run (651/651 on e2b1703) · uncommitted 0 · blockers none · 526 min on bug1
## Next action
Watch CI on main for 30af157; green → ask David RELEASE F10 to live; red → /plan-bug.
## Open decisions
RELEASE F10 to live (David's word), then his Render Blueprint on branch live and the onrender.com URL.
bug1 review P2s: R1 unreachable sink guards; R2 hold() patches page.unrouteAll; R3 no test drives page.close().
F10 leftovers: DAG acceptance line 1 hashFiles wording; Postman names starting C20; CI permissions block; v4 tags.
admin-users 403 read shows the API detail (F3 reviewer R5).
## Pointers
docs/plans/build.dag.yaml
docs/qa/bug1.md
docs/trace/bug1/gates.log
docs/trace/F10/findings/1.json
