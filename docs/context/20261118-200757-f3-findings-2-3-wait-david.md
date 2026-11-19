---
timestamp: 2026-11-18T20:07:57Z
previous-context: 20261118-200015-f3-finding-2-randomuuid.md
checkpoint: false
node: F3
step: fail-1
branch: feature/F3
head: 099f9cb
tests: 316/316
next-action: On David's yes: apply e2e C1 and testing C10 fixes, harness g4 change, then red/green for F3/2 and F3/3
---
## Summary
F3/2 (spec): the Docker e2e path serves http://host.docker.internal, not a secure context, so crypto.randomUUID
is undefined and every sign-in throws (all 71 UiCheck fails). Fix in the runner: Chromium treats that origin as
secure, fail fast on isSecureContext false. F3/3 (spec): g4 has no named UiCheck command; empty E2E_SHOTS shot
everything and Playwright wrote 2 unreviewed baselines (deleted). Both waiting: SPEC FIX x2, RULE CHANGE x2, harness.
## Done since last
099f9cb plan(F3): finding 3
bdcf5e2 plan(F3): investigator prompt for finding 3
eb13bc6 plan(F3): finding 2
26f1d3a plan(F3): investigator prompt for finding 2
92de809 docs(context): f3-finding-2-randomuuid
## State
branch feature/F3 · head 099f9cb · tests 316/316 · uncommitted 0 · blockers F3/2, F3/3 waiting · 273 min on F3
## Next action
On David's yes: apply e2e C1 and testing C10 fixes, harness g4 change, then red/green for F3/2 and F3/3
## Open decisions
- SPEC FIX F3/2 e2e C1: Docker origin must be a secure context (Chromium flag), fail fast otherwise
- RULE CHANGE F3/2 adds F3-2.4 (A11Y-1): run stops within 60 s naming the insecure origin
- SPEC FIX F3/3 testing C10: g4 runs npm run e2e -- --ignore-snapshots for nodes with screens; empty E2E_SHOTS shoots none
- RULE CHANGE F3/3 adds F3-3.3 (A11Y-1): the g4 UiCheck command, no snapshot written, axe results counted
- HARNESS g4 in .claude/skills/feature/SKILL.md reads e2e.json and web.json, names the UiCheck command
- F10 Skeleton live (planned on main, not pushed)
## Pointers
docs/plans/build.dag.yaml
docs/trace/F3/findings/2.json
docs/trace/F3/findings/3.json
