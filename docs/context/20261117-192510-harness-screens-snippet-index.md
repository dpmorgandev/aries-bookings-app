---
timestamp: 2026-11-17T19:25:10Z
previous-context: 20261117-182310-harness-leftovers-active-time.md
checkpoint: false
node: F1
step: screens
branch: main
head: 4c212c2
tests: not-run
next-action: In F1 worktree, merge main, write the W1 member preamble with the snippet index, dispatch six designers
---
## Summary
Harness change screens-preamble-snippet-index (finding F1/2): with every kit snippet as bytes, each W1 designer
prompt was ~320 KB and the wave ~2 MB, which cannot be dispatched. The screens preamble now carries the app-shell
snippets as bytes and a linked index of every other snippet path; designers paste from the files and
audit-screens check 3 enforces the copy. Self-test 15/15. Not pushed: David's call.
## Done since last
4c212c2 harness: screens-preamble-snippet-index
## State
branch main · head 4c212c2 · tests not-run · uncommitted 0 · blockers none · 171 min on F1
## Next action
In F1 worktree, merge main, write the W1 member preamble with the snippet index, dispatch six designers
## Open decisions
- Push main (4c212c2) and feature/F1: David's call
## Pointers
docs/trace/F1/findings/2.json
docs/contracts/screens.md
docs/plans/build.dag.yaml
