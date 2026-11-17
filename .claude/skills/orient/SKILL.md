---
name: orient
description: Session-start orientation for this repo. Prints a short picture of the plan, the specs, git and the worktrees, then runs /load-context-chain verbatim. Use at the start of every session, before any other work.
---

# /orient

Main session only. Read-only until David answers the question that `/load-context-chain` asks.

## Steps

1. **Refuse outside the repo root.** Run `git rev-parse --show-toplevel` and compare it with the current
   directory. If they differ, or `CLAUDE.md` or `docs/plans/build.dag.yaml` is missing, print
   `orient: run me from the repo root` and stop.
2. **Read, in this order, and nothing more:**
   - `CLAUDE.md` in full.
   - `requirements.md` headings only: `grep -n '^#' requirements.md`.
   - Each spec's status line only: `grep -H '^status:' docs/specs/*.spec.md`.
   - The DAG's plan status and each node's `id` and `status`: read `docs/plans/build.dag.yaml` and keep only the
     top-level `status` and, per node, `id`, `status`, `depends_on`.
   - `git status -s`
   - `git log --oneline -5`
   - `git worktree list`, with every path shown relative to the repo root (`.claude/worktrees/F2`), never absolute.
   - `git config --get core.hooksPath` (expected: `.githooks`).
3. **Work out, without writing anything:**
   - the node(s) `in_progress` and, for each, whether its worktree `.claude/worktrees/<node>` exists;
   - the next node by planning's rule: any `in_progress` node first, then the first `pending` bug node whose
     `depends_on` are all `done`, then the first `pending` node in file order whose `depends_on` are all `done`;
   - specs whose status is not `decided`.
4. **Print at most 40 lines**, in this shape:

   ```text
   ORIENT  <branch> @ <short sha> · dirty <n> · plan <status>
   specs   16 · decided <n> · other: <spec: status, …|none>
   nodes   done <ids> · in progress <ids> · next <id> (<title>)
   wt      <relative worktree paths|none>
   hooks   core.hooksPath=<value>   (or: MISSING — run: git config core.hooksPath .githooks)
   log     <the five one-line commits>
   status  <git status -s lines, at most 10, then "+<n> more">
   ```

   If `core.hooksPath` is not `.githooks`, say so on its own line. Do not set it yourself.
5. **Run `/load-context-chain` verbatim** with the Skill tool (no arguments, or `--node <id>` when exactly one node
   is `in_progress` and David named it). Follow that skill's steps exactly. It ends by asking David to confirm the
   next action and stopping.
6. Make no writes, commits or dispatches until David answers.

## Never

- Read spec bodies, `docs/contracts/` or `docs/trace/` here. Orientation is headings, statuses and git.
- Print an absolute filesystem path.
- Skip step 5 or summarise the chain yourself instead of running the skill.
