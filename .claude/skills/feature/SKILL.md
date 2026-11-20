---
name: feature
description: The feature loop for one DAG node (orchestration contract) - setup, red, green, refactor, gates, blind review, sync, QA, David's "sign off", merge and release - with FAIL-1 for every behavioural failure. Run by David as /feature <node>, from a session launched in the main checkout.
argument-hint: "<node>"
---

# /feature <node>

Main session = the orchestrator. One node, one session, one worktree, one branch. Agents: `api-tester`,
`web-tester`, `api-builder`, `web-builder`, `reviewer`, `security`, `investigator`. Not for F0 (by hand) or F1 (`/design`).

## Rules for every step

- **Prompts (B4).** Before each dispatch write `docs/trace/<n>/prompts/<nn>-<agent>.md` (`<nn>` = file count + 1,
  two digits) and send it **exactly as saved** with the Agent tool, `subagent_type: <agent>`. Shape:
  `# <nn> · <agent> · <n> · <step> · round <r>` · `Node:` id and title · `Worktree: .claude/worktrees/<n> (HEAD
  <sha7>)` · `## Rules` (the node's rule rows pasted from requirements.md: `| ID | Pri | Requirement |
  Interpretation |`) · `## Acceptance` · `## Task` (this step, its file paths, failing test names, gate output or
  finding path) · `## Lessons from earlier features` (testers, builders, reviewer) · `## Reply: one JSON object as
  your agent file says`. Never spec text; agents read `docs/contracts/`.
- **Gates.** The orchestrator runs every check itself and appends to `docs/trace/<n>/gates.log` one line:
  `<ISO time> · <gate> · <command> · exit <code> · HEAD <sha7>`. An agent's JSON is never proof. **A gate with no
  result is a FAIL.**
- **Producers are judged on what they changed** (harness C8 baseline; one role at a time per tree). After one stops:
  `node .claude/hooks/lib/roles.mjs check <agent> --since <agent_id>` must pass (else B1), then `git add <each path>`
  (never `-A` or `.`) and commit with one trailer block: `git commit -m "<subject>" --trailer "Node: <n>" --trailer
  "Step: <step>" --trailer "Rule: <ID>"` (one `Rule:` per rule the commit touches, required on red and green; add
  `--trailer "Finding: <n>/<k>"` when answering a finding; keep the `Co-Authored-By:` trailer). Every commit in this
  skill that names `Step: <x>` uses this form.
- **requests[].** Each item in a producer JSON is printed `REQUEST <n> <agent> asks: <kind> <what> · why: <why>`
  then `Type yes to add it, or tell me what to do instead.` Only `yes` applies it; the orchestrator makes the
  change itself and commits `build(<n>): <what>` with `Step: work`.
- **Report one line per finished step** (`RED done · 14 tests · 0 pass`). Only the C10 blocks below interrupt David.
- **B8.** At each step boundary: elapsed = now − author time of the `Step: start` commit. Box = 90 min, or
  David's `timebox <n> <min>` (logged in gates.log). At or past it print once, then every 30 min,
  `PING <n> at <m> min · step <step>, round <r> · findings <k> · carrying on`. Never stop for the box.

## 0. Refuse or resume

1. Launched in the main checkout: `git rev-parse --show-toplevel` is the first path of `git worktree list` and
   the branch is `main`; else refuse. `dotnet run tools/trace/trace.cs -- plan-check` must exit 0.
2. Node `in_progress` → **resume** (end of this file). Node `pending` needs every `depends_on` `done`; F3 and later
   also need `git cat-file -e main:tests/Aries.Bookings.Architecture.Tests` to exit 0. Else refuse with the reason.
3. Another node `in_progress` → both `parallel_safe: true`, neither in the other's `depends_on` chain, at most one
   with `migrations: true`; else refuse. Never more than two.
4. **Cut checkpoint.** Hours left = `deadline` − now − 4 h vs the sum of `budget` over nodes not `done`. If short,
   print `CUT? <first unbuilt rule in cut_order> saves <h> · <left> h left vs <sum> h` and wait for David's ruling
   (a cut is recorded per planning C7: his words in the node's `cut`, a §7 line, `Step: plan`, `Rule: <id>`).

## 1. SETUP

`git worktree add .claude/worktrees/<n> -b feature/<n> main`, then `EnterWorktree` into `.claude/worktrees/<n>`;
check `git rev-parse --show-toplevel` ends in `.claude/worktrees/<n>`. (Worktrees fail → work on `feature/<n>` in
the main checkout; no second node starts.) In `docs/plans/build.dag.yaml` set the node's `status: in_progress`.
Lessons (B6): from `docs/trace/*/findings/*.json`, those whose `tags` meet the node's rule prefixes in lower case
(`book`, `con`) or whose `rules` meet its `rules` or `touches`; newest first, at most 10, as `- <id>: <lesson>`.
Migration owner: the first-started `in_progress` node with `migrations: true`. Commit
`plan(<n>): start` (`Step: start`). F2 only: now create the projects and references architecture lists
(`dotnet new`, `dotnet sln add`, `dotnet add reference`) and commit `build(F2): projects` (`Step: work`). Print:
`START <n> <title> · rules <ids> · .claude/worktrees/<n> · box <m> min` and
`lessons: <ids|none> · in parallel: <node (step)|none> · migrations: <owner|second|none>`.

## 2. RED

- **2a api-tester:** failing tests for every node rule and acceptance line on the API side (domain, services,
  Postgres integration), the node's Postman folder (names start with the rule ID), throwing stubs. In the same
  commit the orchestrator removes the node's IDs from `tests/rule-coverage.pending.txt`. Gate: scope check;
  `dotnet build Aries.Bookings.sln -warnaserror` exits 0; each new test (from `git diff --name-only HEAD~1`)
  run with `dotnet test --project <proj> -- --filter-class <class>` and **every `Rule`-traited one fails** (no
  `Pass` in its report). Guards (`Arch`-traited, the untraited coverage and RuleIds checks) run and may pass on
  stubs that follow the architecture; the red commit body names each passing guard; at g2 all pass (testing C7,
  C8). A rule test passing on a stub → back to api-tester once (B1). Commit `test(<n>): red api` (`Step: red`).
- **2b web-tester** (only when the node has `screens`), after 2a's commit: `*.spec.ts`, a parity spec per screen
  for its `regions_in_scope`, the node's e2e journeys, throwing shells. Gate: scope check; `npm run build` exits 0
  in `src/Aries.Bookings.Web`; `npm test` shows the new specs failing. Commit `test(<n>): red web` (`Step: red`).
- **Red gate:** each node rule ID is found by `git grep -n -F -e 'Trait("Rule", "<ID>")' -e "'<ID> · "
  -e '"<ID> · ' -- tests src/Aries.Bookings.Web`; a missing one → back to the tester of its side once.

## 3–5. GREEN and REFACTOR

- **3 api-builder:** domain → services → persistence → api, one dispatch. Gate: build; the node's tests pass
  (`dotnet test --project <each touched test project> -- --filter-trait "Rule=<ID>"` per rule). Commit
  `feat(<n>): green api` (`Step: green`).
- **4 web-builder** (has `screens`): screens from the kit and each signed `docs/design/screens/<id>/screen.json`.
  Gate: `npm run build`; `npm test` passes. Commit `feat(<n>): green web` (`Step: green`).
  **Kit change (design-system C12):** when `git diff main...HEAD --name-only` touches `kit/tokens.css`, `kit/css/**`
  or the fonts, the orchestrator runs gD before review, each command in gates.log: `npm ci` in
  `.claude/scripts/design` (its own lockfile), `audit-kit.mjs`, then `audit-screens.mjs --shots` (never `--sign`).
  Text output must equal HEAD; a PNG that differs visibly goes to David to sign again; then restore what they wrote.
- **5 refactor:** only the builder whose green JSON listed candidates; same tests still pass. Commit
  `refactor(<n>): <what>` (`Step: refactor`).

## 6. GATES (B2, cheapest first, stop at the first failure)

Every `dotnet test` adds `-- --report-xunit --report-xunit-filename <project>.xml --results-directory artifacts/test-results`.

| Gate | Commands (repo root) | Kind |
|---|---|---|
| g1 | `dotnet build Aries.Bookings.sln -warnaserror`; `dotnet format --verify-no-changes`; in the web folder `npm run lint`, `npm run build` | mechanical |
| g2 | `dotnet test --project tests/Aries.Bookings.Domain.Tests`, then `tests/Aries.Bookings.Services.Tests`, then `tests/Aries.Bookings.Architecture.Tests` (rule coverage); in the web folder `npm test -- --reporters=default --reporters=json --output-file=../../artifacts/test-results/web.json` | behavioural |
| g3 | `dotnet test --project tests/Aries.Bookings.Api.Tests` (Docker down = environment) | behavioural |
| g4 | in `tests/Aries.Bookings.Web.UiCheck` `npm run e2e -- --ignore-snapshots` (all parity, axe and journeys pass); then for each node rule, `grep -l 'name="Rule" value="<ID>"' artifacts/test-results/*.xml` (or its `'<ID> · '` title in web.json or e2e.json) finds a test and none of its tests is `result="Fail"` | behavioural |
| g5 | `node scripts/test-ratchet.mjs artifacts/test-results` | mechanical, to the tester that dropped it |

g1 failures go to the builder of the side whose files fail.

## 7. REVIEW (blind)

Round `r` = count of `docs/trace/<n>/packet-*.md` + 1. Write `packet-<r>.md`: `git diff main...HEAD`,
`git log main..HEAD --format='%h %s%n%(trailers)'`, `gates.log`, the rule rows, the lessons. Save both prompts
(node, round, `head_sha` = `git rev-parse HEAD`, rule rows, packet path; neither names the other), then send
**two Agent calls in one message**: `reviewer` and `security`. Gate: `verdicts/<r>-reviewer.json` and
`verdicts/<r>-security.json` exist, their `head_sha` = HEAD (missing = FAIL). Record
`git diff main...HEAD | git patch-id --stable` in gates.log. Both PASS → 8; any FAIL → FAIL-1.

## 8. SYNC

If `git merge-base HEAD main` ≠ `git rev-parse main`: `git merge main` (never a rebase). Conflict only in
`docs/plans/build.dag.yaml` → `git checkout --theirs docs/plans/build.dag.yaml`, re-apply this node's
`status: in_progress`, `git add`, commit. Any other conflict → `git merge --abort`, print
`CONFLICT <n> sync with main hit <paths>; aborted. Tell me how to proceed.` and wait. If C7 regeneration is due
(this node is not the migration owner and `main` gained migrations): delete this node's migrations, take main's
snapshot, `dotnet ef migrations add <Name> --project src/Aries.Bookings.Persistence --startup-project
src/Aries.Bookings.Api`, commit `build(<n>): regenerate migration`. Commit `merge(<n>): sync main` (`Step: work`).
Anything changed → step 6 again; patch-id differs from the reviewed one → step 7 again.

## 9–10. QA and SIGN-OFF (SIGN-1)

Run `/qa <n>` verbatim with the Skill tool. A fail row → FAIL-1. All pass → print and wait:

```text
SIGN-OFF <n> <title>, QA on <sha7>
        <the QA table rows>
        tests <p>/<t> · reviewer PASS · security PASS · findings <k>, closed · <m> min · harness <used> of 2 h
        Type "sign off", or tell me what to change.
```

David's next message, trimmed and lower-cased:
- exactly `sign off` → the gate passes. Write the DAG's `signed_off: {on: <ISO now>, words: "<his words>"}` and
  `status: done`; run `dotnet run tools/trace/trace.cs -- matrix` and `-- time`; one commit `signoff(<n>): <title>`
  (`Step: signoff`) of the DAG, `docs/trace/requirements-matrix.md` and `docs/trace/time.md`, body quoting his words,
  each verdict in one line, this node's rulings, and HEAD.
- ends with `?` → answer it, then print the SIGN-OFF block again (Q8).
- `baseline: <screen>` or `drop test: <path>` (or a ruling on a rule's count) → append
  `<baseline:<screen> | path | RULE-ID> · David, <date> · <his words>` to `tests/ratchet.rulings.txt`, commit
  (`Step: work`), re-run the affected check, print SIGN-OFF again.
- anything else is a **change request** → FAIL-1 with `source: david`, his words verbatim as the evidence.

Claude never types, infers or assumes "sign off", and never signs for David.

## 11. MERGE

If `main` moved since sign-off: `git merge main`, g1–g5. Sign-off carries only if no conflict, suite green and
patch-id unchanged; else `/qa <n>` again (red suite → FAIL-1 first) and David signs again. `ExitWorktree`; in the
main checkout `git merge --no-ff feature/<n> -m "merge(<n>): <title>" -m "$(printf 'Node: <n>\nStep: merge')"`
(when it carried, add `-m "synced with <sha7>, suite green, sign-off carried"` before the trailer `-m`); `git worktree remove .claude/worktrees/<n>`;
`git branch -d feature/<n>`; `git push origin main` (David approves the prompt). Print
`MERGED <n> merged to main <sha7> · <m> min · approve the push prompt (CI runs; nothing deploys)`, then
`/save-context --checkpoint`.

## 12. RELEASE (only `release: true`; branching C8)

`gh run list --branch main --commit <sha> --json status,conclusion` until every run is `completed`/`success`
(red or missing → no release; `/plan-bug`). Ask `RELEASE <n> <sha7> to live? (release / not now)`. On `release`:
`git tag -a live-<n> <sha> -m "<his words>"`; `git push origin main:live live-<n>` (never forced); then the
`baseUrl` of `tests/postman/live.postman_environment.json`: `/health` is 200 and the demo sign-in works; print
`RELEASED <n> <sha7> · health ok · sign-in ok`. `not now` is recorded nowhere.

## FAIL-1

**B1 mechanical** (g1, g5, scope check, a test passing on a stub): raw output to the producer that caused it,
once. The same step failing mechanically again is behavioural. **Behavioural** (g2–g4 after green, a FAIL
verdict, a QA fail row, David's change):
1. `<k>` = count of `findings/*.json` + 1. A gate failed: before any other command, copy that run's reports, `test-results/` (error contexts, traces) and API log raw to `artifacts/`, and into `findings/<k>-evidence/` with path prefixes, the machine name and the OS user name (e.g. xunit `computer=`, `user=`) as `<repo>`, `<machine>`, `<user>`, searched for both names before commit; no gate runs again until the investigator returns `environment`. Write `findings/<k>-evidence.md` (gate output, verdict paths, QA row or
   David's words verbatim). Increment the DAG's `attempts` in the working tree. Run `/save-context`.
2. Dispatch `investigator`: evidence path, `docs/trace/<n>/prompts/`, earlier findings with `root_cause_key`s,
   rule rows. The stop hook writes `findings/<k>.json`; none written = FAIL, dispatch once more. If its notes name a
   second distinct cause, dispatch again for it (at most three findings per event).
3. Route by `root_cause_kind`: `code`/`test` → 4. `brief` → fix the prompt as `brief_fix` says, save it as a new
   prompt file headed `after <n>/<k>`, re-dispatch. `spec`/`requirement` → set `status: waiting`, print
   `SPEC FIX <n> finding <k>: the brief or spec was wrong` / `<file> says "<quote>"; proposed: "<new_wording>"` /
   `Type yes to change it, or tell me what to do instead.`; on `yes` edit it, run `node scripts/extract-contracts.mjs`,
   commit (`Step: work`), `status: open`, go to 4. `harness` → print it; `/harness-change` rules apply.
   `environment` → print it, retry the gate once, then stop for David.
4. **B5:** all criteria `tightens` → apply. Any `adds`/`changes` → `status: waiting`, print
   `RULE CHANGE <n> finding <k> <adds to|changes> <rule>:` / `Given … When … Then …` / `Type yes to add it, or tell
   me what to do instead.` `yes` → `status: open`, append a dated §7 ruling with his words; else his words are a
   steer: back to 2.
5. **B3:** earlier non-steer findings here with the same `root_cause_key`: one → the finding must carry
   `different_approach`; dispatch its builder with `model: opus`. Two → `status: waiting`, print `REPEAT <n>: the
   same cause a third time (<key>)`, one line per finding (`finding <k>: <fix tried> · failed because …`),
   `Options: A … (recommended) · B … · C cut <rule> to the backlog`, `<m> min on this node. Pick A, B, C or say
   something else.` His pick is a steer.
6. **Re-enter.** Side: `layer: web` → web-tester/web-builder; else api-tester/api-builder; both → api first. The
   tester writes each `testable` criterion as a failing test (commit `Step: red`, `Finding: <n>/<k>`); gate: they
   fail on HEAD. The builder makes them pass (untestable ones go to it directly). Then 6 from g1, 7 (round + 1),
   8–10. Criteria pass → `status: fixed`. P2 review findings never fail a node.

## Resume

`EnterWorktree` into `.claude/worktrees/<n>`. Derive the step from the newest commit's `Step:` and subject, plus
the newest verdicts and findings: `start` → 2a · `red api` → 2b or red gate · `red web` → 3 · `green api` → 4 or 5
· `green web`/`refactor`/`work` → 6 · `qa` → print SIGN-OFF again · `signoff` → 11. A finding `waiting` → print
its block again; `open` with no `Finding:` commit → FAIL-1 step 3. Reuse a gate result only when its HEAD = HEAD.
