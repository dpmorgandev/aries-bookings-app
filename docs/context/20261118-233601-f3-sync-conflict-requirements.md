---
timestamp: 2026-11-18T23:36:01Z
previous-context: 20261118-222855-f3-finding-9-david-self-admin.md
checkpoint: false
node: F3
step: sync
branch: feature/F3
head: a37a7ec
tests: not-run
next-action: David rules the requirements.md sync conflict (recommended: keep both, F3 rulings then F10); then g1-g5, /qa F3
---
## Summary
F3/8-F3/11 red and green (api on opus for F3/10), g1-g5 pass on a5b8ef6 (.NET 332/332, web 159/159, UiCheck 99/99).
Review 2: reviewer PASS (10 P2), security PASS (3 P2) at 532d87c. All findings F3/1-F3/11 fixed. Sync with main
(dba4f12, the F10 plan) conflicted in requirements.md §7 (both appended rulings); merge aborted, waiting for David.
## Done since last
a37a7ec plan(F3): findings 1-7 marked fixed
fba3277 plan(F3): review 2 PASS (reviewer, security); findings 8-11 fixed
532d87c plan(F3): gates g1-g5 pass after findings 8-11
a5b8ef6 fix(F3): edit sends no type; forbidden and shape lines are the signed words; retire preview shows a failed read
d279a6e fix(F3): admins can't remove their own admin access; 409s send the signed words
e4d1cd6 test(F3): red for findings 8-11 (web)
4e7bb6b test(F3): red for findings 9 and 10 (api)
08dfa42 spec(F3): spec fixes and rulings for findings 8-11
(plus prompt and evidence commits)
## State
branch feature/F3 · head a37a7ec · tests not-run (g1-g5 pass on a5b8ef6) · uncommitted 0 · blockers CONFLICT requirements.md · 481 min on F3
## Next action
David rules the requirements.md sync conflict (recommended: keep both, F3 rulings then F10); then g1-g5, /qa F3
## Open decisions
- CONFLICT F3 sync: requirements.md §7, both sides appended rulings
- For SIGN-OFF: review 2 P2s (R1/R2 C7 vs C2.4 on unsigned 404/403 states; C2.8 has no 401-token, 400, 404 rows), security S1-S3
- For SIGN-OFF: web builder's reading of C7 404 under the retire alert title
- HARNESS (queued, after F3): g4 --ignore-snapshots; roles.mjs --since no-baseline; CI check-commits; /feature step 6 dotnet test form
- F10 Skeleton live next (planned on main, not pushed)
## Pointers
docs/plans/build.dag.yaml
docs/trace/F3/verdicts/2-reviewer.json
docs/trace/F3/verdicts/2-security.json
