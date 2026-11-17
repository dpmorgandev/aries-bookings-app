---
name: save-context
description: Writes one session snapshot to docs/context/ and commits it on its own, so work can resume across sessions. Main session only. Use at the boundaries the loop names (sign-off and merge, each FAIL-1 finding, a B3/B4/B5 stop, the B8 ping, a confirmed compact reload) or when David asks.
argument-hint: "[--checkpoint] [--slug <kebab-slug>]"
---

# /save-context [--checkpoint] [--slug s]

Main session only. Never run it inside a TDD step: the tree must hold no uncommitted producer work. If
`git status --porcelain` lists anything outside `docs/context/`, finish or commit that step first.

## Steps

1. **Read the clock.** `date -u +%Y%m%d-%H%M%S` → `<stamp>`; `date -u +%Y-%m-%dT%H:%M:%SZ` → `timestamp`.
2. **Slug.** `--slug` if given, else a kebab-case phrase for what just happened (`f4-review-round-2`). Lower case,
   `[a-z0-9-]`, at most 40 characters. File: `docs/context/<stamp>-<slug>.md`.
3. **Find the tail.** The newest `docs/context/*.md` on this branch (name order). If two nodes run in parallel,
   the tail is the newest snapshot whose `node` is this session's node. Its basename is `previous-context`; none →
   `null`.
4. **Gather facts from git and the DAG only:**
   - `branch`: `git branch --show-current`; `head`: `git rev-parse --short HEAD`.
   - uncommitted count: `git status --porcelain | wc -l`.
   - `node`: the node this session drives (`F0`…`F9`, `F10`…, `bug<n>`, `inv<n>`), else `null`.
   - `step`: orchestration's step name the node is at (`setup`, `red-api`, `red-web`, `green-api`, `green-web`,
     `refactor`, `gates`, `review`, `sync`, `qa`, `signoff`, `merge`, `release`, `fail-1`, or the `/design` stage
     name), else `null`.
   - `tests`: `X/Y` from the newest full-suite run recorded in `docs/trace/<node>/gates.log` for the current HEAD,
     else `not-run`.
   - Done since last: `git log --oneline <tail's head>..HEAD` (or `-10` with no tail).
   - Minutes on this node: now minus the author time of the node's `Step: start` commit
     (`git log -1 --format=%aI --grep='^Step: start$' --grep='^Node: <node>$' --all-match`).
   - Blockers and open decisions: findings with `"status": "waiting"` under `docs/trace/<node>/findings/`, an
     unanswered REQUEST, SPEC FIX, RULE CHANGE, REPEAT, CONFLICT or gate.
5. **Checkpoint?** `true` when `--checkpoint` was passed, or a `Step: merge` commit for this node lies between the
   tail's `head` and HEAD, or the last four snapshots in the chain are all `checkpoint: false` (so this is the 5th).
   Else `false`.
6. **Compose** exactly this, `(none)` under any empty heading, at most **120 lines** in all:

   ```markdown
   ---
   timestamp: <ISO UTC>
   previous-context: <basename|null>
   checkpoint: <true|false>
   node: <id|null>
   step: <step|null>
   branch: <branch>
   head: <short sha>
   tests: <X/Y|not-run>
   next-action: <one line, at most 120 characters>
   ---
   ## Summary
   <at most 5 lines>
   ## Done since last
   <one line per commit: short sha + subject>
   ## State
   branch <b> · head <sha> · tests <X/Y> · uncommitted <n> · blockers <list|none> · <m> min on <node>
   ## Next action
   <the next concrete step, matching next-action>
   ## Open decisions
   <each naming its spec or question, e.g. "B5 RULE CHANGE F4/3 (BOOK-9)">
   ## Pointers
   <paths only: docs/plans/build.dag.yaml, docs/trace/<node>/findings/<k>.json, docs/qa/<node>.md>
   ```

7. **Refuse over 120 lines.** Count with `wc -l`. Over → shorten Summary and Done since last, never drop a heading.
8. **Privacy scan the draft** (harness C12). Write the draft, then:
   `grep -v -E '^(#|!|$)' .claude/hooks/privacy.txt` → deny patterns; `grep -E '^!' … | cut -c2-` → allow patterns;
   the same for `.githooks/privacy.local.txt` when it exists. Run `grep -n -i -E -f <deny>` on the draft and drop
   lines matched by `grep -i -E -f <allow>`. Any hit → delete the draft, print `save-context: refused, <line>:
   <pattern>`, and stop. Never print the matched secret itself.
9. **Commit on its own**, on the current branch, only that file:

   ```text
   git add docs/context/<stamp>-<slug>.md
   git commit -m "docs(context): <slug>" --trailer "Node: <node>" --trailer "Step: work"
   ```

   When `node` is `null`, use the `Node:` trailer of the newest commit on this branch
   (`git log -1 --format='%(trailers:key=Node,valueonly)'`), because the commit-msg hook needs one.
10. Print one line: `CONTEXT <file> · checkpoint <true|false> · next: <next-action>`.

## Never

- Put an absolute path, a secret, or a name other than David's in a snapshot.
- Commit a snapshot together with any other file.
- Write a snapshot from an agent; this is the main session's job.
