---
name: harness-change
description: Makes one timed, David-approved change to the harness (.claude/, .githooks/, CLAUDE.md, tools/trace/) on main, under the 2 h post-F0 cap, with the self-test re-run before commit. Use only when a finding has root-cause kind harness or the same failure happened twice, and David says yes.
argument-hint: "<kebab-slug>"
---

# /harness-change <slug>

Main session only, in the **main checkout on `main`** (harness C13, branching C7). Never on a feature branch.

## Refuse first

1. **Reason.** Name the evidence: a finding with `"root_cause_kind": "harness"`
   (`grep -l '"root_cause_kind": "harness"' docs/trace/*/findings/*.json`), or two findings naming the same
   failure (same `root_cause_key`). Neither → refuse: `A one-off is fixed in the brief or the prompt, not the
   harness.`
2. **New guard?** A new hook rule, deny pattern or check needs **two real occurrences** of the failure, named by
   finding ID. One → refuse the guard; fix the brief or prompt instead.
3. **Budget.** Harness time used = for each past change (commits whose subject starts `harness: <slug>`, grouped
   by slug): last commit time − first commit time + 10 min. List with
   `git log main --format='%aI %s' --grep='^harness: '`. At 2 h or more, refuse unless David has raised the cap in
   this session; print `harness: <used> of 2 h`.
4. **Location.** If this session is inside `.claude/worktrees/<node>`, `ExitWorktree` (keep the worktree) and work
   in the main checkout; return with `EnterWorktree` afterwards. `git status --porcelain` must be empty and the
   branch `main`.

## Ask

Print one screen and wait:

```text
HARNESS <slug> · because <finding IDs>: <one line>
        change: <files> · <what changes, one line each>
        guard: <none | new: <rule>, occurrences <finding IDs>>
        box 30 min · harness <used> of 2 h
        Type yes to make it, or tell me what to do instead.
```

Only `yes` proceeds. Anything else is applied to the plan and the screen shown again; a `?` is answered and the
screen shown again.

## Make it (box: 30 min from David's yes)

1. Note the start time (`date -u +%Y-%m-%dT%H:%M:%SZ`).
2. Edit only the files named on the screen. Edits to `.claude/agents/**`, `.claude/skills/**`, `.claude/hooks/**`,
   `.claude/settings*.json`, `.githooks/**` and `CLAUDE.md` raise an `ask` prompt David approves.
3. Keep the caps (a change that breaks one cuts something else): `CLAUDE.md` ≤ 60 lines, agent body ≤ 80, skill
   body ≤ 150 (`feature` and `design` ≤ 200), hook scripts ≤ 350 lines together (lib and test excluded). Nothing
   copied from another project; no absolute path; no name other than David's.
4. If a spec's `## Contract` changed (with David's yes): `node scripts/extract-contracts.mjs`.
5. **Self-test:** `node --test .claude/hooks/hooks.test.mjs` must pass (it also checks the caps and that
   `settings.json` references every hook file). A new guard gets a fixture for each of its two occurrences. Fail →
   fix within the box.
6. At 30 min without a green self-test: stop, revert only the files you changed
   (`git restore --staged <paths>`, then `git restore <paths>`; delete any new file you added), and print `HARNESS <slug> over its box · reverted · tell me: extend or drop`.

## Commit and land

1. `git add <each changed path>` (never `-A`).
2. `git commit -m "harness: <slug>" -m "<what and why, one line per file>" --trailer "Node: <the node whose finding
   triggered it>" --trailer "Step: work" --trailer "Finding: <node>/<k>"` (one `Finding:` per finding named). A larger change may
   take a few commits, each with subject `harness: <slug>`.
3. `git push origin main` (David approves the prompt). Every node in flight picks the change up at its next sync
   (`git merge main`); never copy harness files onto a feature branch.
4. Print `HARNESS <slug> · <sha7> · <m> min · harness <used> of 2 h`, then `/save-context`.
5. Return to the node's worktree if step 4 of "Refuse first" left it, and continue the loop.

## Never

- Change the harness without David's yes, or from a subagent.
- Add a guard for a single occurrence.
- Make the change on `feature/<node>`, or skip the self-test before committing.
