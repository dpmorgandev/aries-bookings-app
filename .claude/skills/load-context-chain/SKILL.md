---
name: load-context-chain
description: Reads the docs/context/ snapshot chain on the current branch, checks it against live git, summarises where the work stands and stops for David's confirmation. Read-only. Use from /orient, and after a compact reload.
argument-hint: "[--node <id>] [--max-depth <n>]"
---

# /load-context-chain [--node N] [--max-depth 5]

Main session only. **Read-only**: no writes, no commits, no dispatches, until David answers the last step's question.

## Steps

1. **Parse arguments.** `--node <id>` filters the chain to snapshots whose frontmatter `node` equals `<id>` (two
   parallel nodes make two chains). `--max-depth <n>` defaults to 5.
2. **List snapshots** on this branch: `ls docs/context/*.md` (filenames are `<YYYYMMDD-HHMMSS>-<slug>.md`, so name
   order is time order). With `--node`, keep only files whose frontmatter line `node:` is that id. None found →
   print `no context snapshots on <branch>` plus the output of `git log --oneline -5`, and go to step 7 asking
   `No snapshot. Start from /orient's next node?`.
3. **Walk the chain.** Start at the newest file. Read its frontmatter (`timestamp`, `previous-context`,
   `checkpoint`, `node`, `step`, `branch`, `head`, `tests`, `next-action`). Then follow `previous-context` to the
   named file, and repeat. Stop at the first of:
   - a snapshot with `checkpoint: true` (include it);
   - depth `--max-depth` (count includes the newest);
   - `previous-context: null`;
   - a broken link (the named file does not exist): record `broken link: <name>` and stop there. Not fatal.
4. **Check age.** Compare the newest `timestamp` with `date -u +%Y-%m-%dT%H:%M:%SZ`. Older than 24 hours → flag
   `STALE: newest snapshot is <h> h old`.
5. **Check against git. Git wins.** Run `git branch --show-current`, `git rev-parse --short HEAD`,
   `git status --porcelain | wc -l` and `git worktree list`. If the newest snapshot's `branch` or `head` differs
   from live git, print `MISMATCH: snapshot says <branch>@<head>, git says <branch>@<head>; using git` and run
   `git log --oneline <snapshot head>..HEAD` (or `-10` if that SHA is unknown) to show what happened since. Every
   fact you report about the present comes from git, not the snapshot.
6. **Summarise, oldest → newest, in at most 40 lines.** For each snapshot, one or two lines: time, node, step and
   its Summary. Then:
   - **Now:** branch, HEAD, uncommitted count, tests from the newest snapshot (labelled as of its time).
   - **Open decisions:** copied from the newest snapshot's `## Open decisions`.
   - **Pointers:** copied from its `## Pointers`.
   - Any STALE, MISMATCH or broken-link line from steps 3–5.
7. **Ask and stop.** End with exactly one question:

   ```text
   Resume with: `<next-action of the newest snapshot>`?
   ```

   (With a MISMATCH, add one line naming what git shows instead.) Then stop. Do nothing until David answers.
   His "yes" means run that next action; anything else is his instruction.

## Never

- Write, commit or dispatch before David answers.
- Trust a snapshot's `branch`, `head` or `tests` over live git.
- Read more than the chain's files and the git commands above.
