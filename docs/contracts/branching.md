<!-- Copied verbatim from docs/specs/branching.spec.md (status: decided) by scripts/extract-contracts.mjs. Do not edit. -->

## Contract

**C1. Branches.** Only these exist on GitHub: `main` and `live`.
- `main`: the integration branch. The main checkout is always on `main`. S and F0 commit on it directly (nothing
  runs beside them). From F1 on, `main` changes only by merge commits (C5) and harness commits (C7).
- `live`: what Render deploys. It only ever moves by fast-forward to a commit already on `main` (C8). Nobody
  commits to it.
- `feature/<node>`: one per node from F1 on, including bug nodes (`feature/bug3`). Local only, never pushed. Cut
  from `main`, deleted after it lands. Investigations (`inv<n>`) have no branch; their note is committed on `main`.
- No other long-lived branch: no `develop`, no `ui`, no release branches.

**C2. Worktrees.** `git worktree add .claude/worktrees/<node> -b feature/<node> main`, one per node in flight,
at most two (planning C6). The worktree is removed after the merge: `git worktree remove .claude/worktrees/<node>`,
then `git branch -d feature/<node>` (`-d` refuses an unmerged branch; never `-D`).

**C3. Sync.** A branch catches up with `main` by merging `main` into it (`git merge main`, commit
`merge(<node>): sync main` with `Step: work`), never by a rebase, so every commit David signed keeps its SHA. It
syncs at orchestration step 8 (before QA) and step 11 (before merge), and F1 also at the start of each of its
stages (C6). Conflicts follow orchestration step 8: a conflict only in `docs/plans/build.dag.yaml` takes main's
file and re-applies this node's status line; any other conflict is `git merge --abort` and a CONFLICT line for
David.

**C4. QA runs on the feature branch after the sync.** Precondition: `git merge-base --is-ancestor main HEAD` exits 0.
The QA table's header line records `HEAD <sha7> on main <sha7>`. What David signs is the code that will land: the
node's work on top of today's `main`.

**C5. One landing at a time.** Only the main checkout merges, one branch at a time.
1. If `main` moved since sign-off (the other node landed), sync (C3: `git merge main`), then the full suite.
2. The sign-off carries only when the sync had no conflicts, the suite is green and the node's own diff is
   unchanged (`git patch-id` of `main...feature/<node>` equal before and after). Otherwise QA re-runs and David
   signs again.
3. `git merge --no-ff feature/<node> -m "merge(<node>): <title>" -m "$(printf 'Node: <node>\nStep: merge')"`; the body
   says "synced with <sha7>, suite green, sign-off carried" when step 2 applied.
4. `git push origin main` (David approves the prompt). CI runs the full suite and e2e on the merge commit.
5. A red CI run on `main` blocks the next merge and the next release until a fix lands (a FAIL-1 finding on the
   node if it isn't merged yet, otherwise a bug node).

**C6. The parallel pair F1 ∥ F2.** F1 writes only `docs/design/**`, `docs/trace/F1/**` and `docs/qa/F1.md`; F2
writes `src/`, `tests/`, the root build and deploy files and `docs/trace/F2/**`. The only shared file is
`build.dag.yaml`, handled by C3's rule.
- F2 is expected to land first (3 h against F1's 10 h). F1 merges `main` in at the start of each stage (after
  D1, D2 and D3) so a harness fix from `main` reaches it within one stage, then lands once, after D4.
- Whichever lands second runs C5 step 1. Because the paths are disjoint, its patch-id is unchanged and its
  sign-off carries.
- AC starts on `main` once both have landed.

**C7. Harness changes land on `main` first.** A change to `.claude/**`, `.githooks/**`, `CLAUDE.md` or
`tools/trace/**` is never made on a feature branch. It is committed in the main checkout (harness C13's change
rule, `Step: work`) and pushed; each branch in flight picks it up at its next sync (C3). So there is one harness,
never two.

**C8. Releasing `live`.** After the merge of a node with `release: true` (F2, F4, F6, F7, F9):
1. Wait for CI on the merge SHA: `gh run list --branch main --commit <sha> --json status,conclusion` shows every run
   `completed` and `success`. Red or missing → no release; C5 step 5.
2. Ask David one line: `RELEASE F4 <sha7> to live? (release / not now)`.
3. On `release`: `git tag -a live-<node> <sha> -m "<David's words>"`, then
   `git push origin main:live live-<node>` (David approves the prompt). The push is a fast-forward or it fails;
   it is never forced.
4. Render deploys after the checks pass. The orchestrator checks `GET /health` is 200 and the demo sign-in works
   on the live URL and prints `RELEASED F4 <sha7> · health ok · sign-in ok`.
- David may also say `release` at any other time; the same steps run. "not now" is recorded nowhere and asked
  again at the next release point.
- The `live-<node>` tags are the release record (`git tag -l 'live-*' -n1`). No commit, no file.

**C9. CI triggers.** `.github/workflows/ci.yml` runs on `push` to `main` and `workflow_dispatch` (deployment C7).
`live` is added to the push branches only under C11's first fallback. Feature branches never run CI; the local
gates (orchestration C4) and QA cover them.

**C10. Undoing a release.** `live` never moves backwards (that would be a force push). Urgent: Render's dashboard
rollback (deployment C19). Then fix forward: a bug node, or `git revert -m 1 <merge sha>` committed on `main` as
that bug node's fix, and release again.

**C11. Fallbacks.**

| If | Then |
|---|---|
| F2 shows Render won't deploy a `live` commit whose checks ran on `main` | add `live` to `on.push.branches` in `ci.yml`; each release then costs one more CI run (~8 min, ~40 min for all five) |
| Render's Blueprint can't find branch `live` at setup | `git push origin main:live` first (deployment C21), then create the Blueprint |
| A sync merge conflicts outside the DAG file | `git merge --abort`, CONFLICT line, David decides; nothing lands meanwhile |
| Worktrees fail (`EnterWorktree` or `git worktree add`) | the node works on `feature/<node>` in the main checkout (orchestration O2-B); no second node starts until it lands |
| GitHub is unreachable at a release | the release waits; nothing deploys from anywhere else |
| `main` and `live` diverge (someone committed to `live` on GitHub) | stop; David decides; never force `live` |
