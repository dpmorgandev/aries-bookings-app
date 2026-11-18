---
timestamp: 2026-11-18T21:17:16Z
previous-context: 20261118-200757-f3-findings-2-3-wait-david.md
checkpoint: false
node: F3
step: fail-1
branch: feature/F3
head: 959326f
tests: 318/318
next-action: Dispatch the investigator on F3/7 (admin-resources forbidden has nothing focusable; signed Back to find link missing)
---
## Summary
F3/2-F3/6 fixed: UiCheck on loopback (secure context), gate runs no shots, Tab check from the top, check 4 inside
the k-data-table frame, refused sign-in says "Email or password not recognised" with no trace ID. David ruled the
spec fixes ("proceed with the fixes", "yes to all"). Full gates at 843e745: g1-g3 pass, g4 UiCheck 91/92. The one
fail is F3/7: admin-resources forbidden state has nothing focusable. Host Chromium installed on David's yes.
## Done since last
959326f plan(F3): finding 7 evidence
843e745 fix(F3): sign-in 401 shows no trace ID
a10015c fix(F3): refused sign-in says 'Email or password not recognised'
d453705 fix(F3): Tab check from the top; check 4 measures inside a scrolling frame
18d8d63 test(F3): red for finding 4 (api)
66488dd test(F3): red for findings 6 and 4 (web)
dddb03b plan(F3): spec fixes for findings 4 and 6, F3/2 mechanism
bdd4208 test(F3): red for finding 5; demo-session tests expect 201
8fc546e plan(F3): finding 5
71442e8 plan(F3): finding 6
055fa27 plan(F3): finding 4
d2ab2d6 plan(F3): findings 4-6 evidence
d46a20f fix(F3): UiCheck sees a secure context; gate runs write no shots
8c055ec test(F3): red for findings 2 and 3
90258d1 plan(F3): spec fixes for findings 2 and 3
(plus 10 prompt commits)
## State
branch feature/F3 · head 959326f · tests 318/318 .NET, 149/149 web, UiCheck 91/92 · uncommitted 0 · blockers F3/7 (g4) · 350 min on F3
## Next action
Dispatch the investigator on F3/7 (admin-resources forbidden has nothing focusable; signed Back to find link missing)
## Open decisions
- HARNESS (queued, after F3): /feature g4 runs the UiCheck --ignore-snapshots; roles.mjs --since no-baseline; CI check-commits step
- QA note: admin-users ready-390 shot will show the table frame scrolled to the Driver column (check 4 scrolls it)
- Flake watch: admin-users ready-390 timed out once closing the context on the host path; not reproduced
- F10 Skeleton live (planned on main, not pushed)
## Pointers
docs/plans/build.dag.yaml
docs/trace/F3/findings/7-evidence.md
docs/trace/F3/findings/5.json
