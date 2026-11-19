---
timestamp: 2026-11-19T01:38:26Z
previous-context: 20261119-004929-f3-review-5-fail-empty-body-keys.md
checkpoint: true
node: F3
step: merge
branch: main
head: b9444b7
tests: not-run
next-action: David's call on pushing main (F10 plan + F3, not pushed); then the queued harness changes, then F10 Skeleton live
---
## Summary
F3 Users and resources signed off by David ("sign off", 2026-11-19 01:36 UTC) and merged to main (b9444b7, --no-ff).
QA second run on c715098: 14 rows pass, Postman warn (the collection trips the 10/min demo sign-in limit; paced, both
folders pass). Review 6 PASS from both agents. 14 findings, all fixed; 598 min on F3 against a 150 min budget.
main is not pushed: origin/main is at a2e3579, so main carries the F10 plan commit and all of F3. Pushing is David's call.
The worktree is unregistered and its branch deleted; a git-ignored leftover folder (UiCheck, a busy file) remains.

## Done since last
b9444b7 merge(F3): Users and resources
d66022f signoff(F3): Users and resources
b35d931 plan(F3): QA suite run logged
94e2c10 qa(F3): table
c715098 plan(F3): review 6 PASS (reviewer, security); findings 13, 14 fixed
98f9a53 plan(F3): gates g1-g5 pass after finding 14
2bd9c79 fix(F3): an empty or null body is a 400 keyed $
5b8d408 test(F3): red for finding 14, fixture feature VideoConference (B1)
e8e7abb plan(F3): finding 14 red fixture prompt (B1)
e935eb7 plan(F3): finding 14 api green prompt
58ca435 test(F3): red for finding 14 (api)
52575ff plan(F3): finding 14 api red prompt
746a823 plan(F3): finding 14
6071a3c plan(F3): investigator prompt for finding 14

## State
branch main · head b9444b7 · tests not-run (626/626 on c715098) · uncommitted 0 · blockers none · 598 min on F3

## Next action
David's call on pushing main (F10 plan + F3, not pushed); then the queued harness changes through /harness-change on
his yes, then /feature F10 (Skeleton live, the deployment).

## Open decisions
Push main to origin (David's call).
Harness queue, each on David's yes: g4 --ignore-snapshots in /feature; roles.mjs --since baseline; CI check-commits
step; /feature step 6 dotnet test form; patch-id excludes docs/trace and docs/context; QA start script pid capture.
Postman collection signs in per request and trips the demo sign-in limit (fix or rule it a warn for good).
admin-users 403 read shows the API detail; no signed forbidden line exists (contract gap, reviewer R5).
Security P2s for F4: stale role claim after demotion; idempotency take-over race; replay after deactivation; no field length caps; 400 messages name CLR types.

## Pointers
docs/plans/build.dag.yaml
docs/qa/F3.md
docs/trace/F3/verdicts/6-reviewer.json
docs/trace/F3/verdicts/6-security.json
docs/trace/F3/findings/14.json
docs/trace/time.md
