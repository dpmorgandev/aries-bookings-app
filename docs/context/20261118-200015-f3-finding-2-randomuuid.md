---
timestamp: 2026-11-18T20:00:15Z
previous-context: 20261118-191251-f3-finding-1-e2e-boot.md
checkpoint: false
node: F3
step: fail-1
branch: feature/F3
head: c7ebcf0
tests: 316/316
next-action: Dispatch the investigator on F3/2 (UiCheck sign-in click throws crypto.randomUUID is not a function)
---
## Summary
F3/1 (SPA fallback served bundle files as index.html) fixed in ee977f2; .NET 316/316. UiCheck rerun: the app now
renders, but 71 of 71 still fail: the demo sign-in click throws "crypto.randomUUID is not a function" because the
Docker-run tests reach the app at http://host.docker.internal, not a secure context. F3/2 opened. Also seen: an
empty E2E_SHOTS still takes shots; 4 toBeVisible and 5 long timeouts unexplained. F3/1's criterion 1.3 waits on F3/2.
## Done since last
c7ebcf0 plan(F3): finding 2 evidence
ee977f2 fix(F3): SPA fallback skips file paths
a6100c6 plan(F3): finding 1 green prompt
cce0ce9 test(F3): red for finding 1
7911f44 plan(F3): finding 1 red prompt
dc1a9c3 plan(F3): finding 1
199f978 plan(F3): investigator prompt for finding 1
## State
branch feature/F3 · head c7ebcf0 · tests 316/316 · uncommitted 0 · blockers F3/2 (g4: UiCheck 0/71) · 265 min on F3
## Next action
Dispatch the investigator on F3/2 (UiCheck sign-in click throws crypto.randomUUID is not a function)
## Open decisions
- F10 Skeleton live (planned dba4f12 on main, not pushed): CI fix, then David's Render Blueprint, then RELEASE
- Harness: roles.mjs --since finds no baseline after an agent stops
- CI has no trace check-commits step though traceability C4 says it does
## Pointers
docs/plans/build.dag.yaml
docs/trace/F3/findings/1.json
docs/trace/F3/findings/2-evidence.md
