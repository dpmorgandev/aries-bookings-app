---
timestamp: 2026-11-19T02:08:58Z
previous-context: 20261119-013826-f3-signed-off-merged.md
checkpoint: false
node: F10
step: fail-1
branch: feature/F10
head: fb08229
tests: 642/642
next-action: Dispatch the investigator on docs/trace/F10/findings/1-evidence.md
---
## Summary
F10 Skeleton live started. Red (d3c1e41): CiWorkflowTests pins ci.yml (5 failing, 11 guards), Postman F10 folder,
and the Postman 429 cascade fixed (one sign-in path, per-role token cache). Green (7da68b6): e2e if is push to main
only, no job-level hashFiles; E2E_DATABASE Host=postgres;Username=aries. Gates g1-g5 pass, 642/642.
FAIL-1 finding 1 (source orchestrator): the e2e job installs no packages in src/Aries.Bookings.Web, but e2e.mjs builds it.
Harness queue refused by /harness-change's own rule (no harness finding or repeat for any of the six).

## Done since last
fb08229 plan(F10): finding 1 evidence (e2e job installs no web packages)
1a8e0a9 plan(F10): gates g1-g5 pass
7da68b6 feat(F10): green api
1ff0f77 plan(F10): green api prompt
d3c1e41 test(F10): red api
ef411f0 plan(F10): red api prompt
fbed49e plan(F10): start

## State
branch feature/F10 · head fb08229 · tests 642/642 · uncommitted 0 · blockers none · 27 min on F10

## Next action
Dispatch the investigator on docs/trace/F10/findings/1-evidence.md, then route the finding (red, green, gates, review).

## Open decisions
David's one-time C21 set-up (Neon, Render Blueprint on branch live, UptimeRobot) before the release step.
e2e C3 says a folder sets role in its own pre-request script; folder scripts run after the collection's (spec fix to offer).
admin-users 403 read shows the API detail; no signed forbidden line exists (contract gap, F3 reviewer R5).

## Pointers
docs/plans/build.dag.yaml
docs/trace/F10/findings/1-evidence.md
docs/trace/F10/gates.log
