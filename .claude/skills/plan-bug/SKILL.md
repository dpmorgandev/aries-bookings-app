---
name: plan-bug
description: Turns a defect found after a node was signed off into a bug node whose first criterion is a failing test that reproduces it, approved by David. Use for a broken rule in merged code; a defect before sign-off goes through FAIL-1 inside its node instead.
argument-hint: "\"<the symptom, in David's words>\""
---

# /plan-bug "<symptom>"

Main session, in the main checkout on `main`. Planning C11. Run by David, or by the orchestrator when CI on `main`
goes red after a merge (branching C5 step 5).

## Refuse first

- The symptom is in a node that is not yet `done` → `This goes through FAIL-1 inside <node>` and stop.
- `dotnet run tools/trace/trace.cs -- plan-check` fails → print its output and stop.

## Steps

1. **Intake.** ID: the highest `bug<n>` in the DAG plus 1 (`bug1` if none). Append to `docs/plans/build.plan.md`
   a section `## bug<n>` holding the symptom verbatim in a quote block and today's date. When the orchestrator
   opened it from CI, quote the failing CI step and run URL instead, and say so.
2. **Name the broken rule.** Find the rule ID in requirements.md whose requirement or interpretation the symptom
   breaks. If none fits, the behaviour was never a rule: refuse with
   `No rule covers this. It is a new feature (/plan-feature), or a spec was wrong (B4).` and stop.
   **Check existing** before taking the new ID:
   - a bug node with `fixes` holding this ID and `status` not `done` → no new node: delete the `## bug<n>` section
     step 1 wrote, and under the existing node's section in
     `build.plan.md` append `### Also reported <date>` with the symptom verbatim, and add one acceptance line
     `"t<n>: a failing test reproduces this symptom too, tagged Rule <ID>"`; show the approval screen (step 5) for
     that node and stop after step 7;
   - a `done` bug node that fixed this ID → carry on, and name it in the plan section as a **regression** of
     `bug<k>` (its fix commit from `git log --grep '^Node: bug<k>$'`);
   - `grep -l -i '<key words>' docs/trace/*/findings/*.json docs/plans/inv*.md` → cite any hit in the plan section.
   Print `EXISTING: <what was found>` or `EXISTING: none`.
3. **Find the owner and the introducing commit.**
   - Owner: the DAG node whose `rules` or `cuttable` holds the ID.
   - `git log --format='%h %s %(trailers:key=Node,valueonly)' --grep '^Rule: <ID>$'` lists its commits.
   - `git blame -L <start>,<end> <file>` on the lines the symptom points at, then
     `git show -s --format='%(trailers:key=Node,valueonly)' <sha>` gives the node that wrote them.
   Record both in the plan section.
4. **Draft the node**, placed before `F9` in file order (and added to F9's `depends_on`):

   ```yaml
   - id: bug<n>
     title: <short symptom>
     kind: bug
     owner: loop
     depends_on: [<owning node>]
     rules: []
     cuttable: []
     touches: [<ID>]
     fixes: [<ID>]
     design: false
     screens: [<the screen it shows on, if the symptom is visible there>]
     regions_in_scope: [<regions of those screens tagged with ID>]
     gates: []
     release: false
     parallel_safe: false
     migrations: <true only if the fix needs a migration>
     budget: 45m
     status: pending
     attempts: 0
     signed_off: null
     cut: []
     acceptance:
       - "t1: a failing test reproduces the symptom, tagged Rule <ID>"
       - "<Given … When … Then … for the corrected behaviour>"
   ```

   Say which tester writes t1: `web-tester` when the broken rule shows only in the Angular app, else `api-tester`.
5. **Show the approval screen** (planning C8):

   ```text
   PLAN bug<n> <title>
   symptom  "<David's words>" · <date>
   rule     <ID> (owned by <node>) · introduced in <sha7> (<node>)
   t1       <the reproduction, one line> · written by <api-tester|web-tester>
   node     depends on <node> · budget 45m · picked before pending features
   Type approve, or tell me what to change.
   ```

6. **Wait.** Only `approve` approves; any other message is applied and the screen shown again; a `?` is answered
   and the screen shown again.
7. **On approve:** write the node into the DAG; `dotnet run tools/trace/trace.cs -- plan-check` must exit 0; then
   `git add docs/plans/build.dag.yaml docs/plans/build.plan.md` and
   `git commit -m "plan(bug<n>): <title>" --trailer "Node: bug<n>" --trailer "Step: plan" --trailer "Rule: <ID>"`.
8. Print `PLANNED bug<n> · <sha7> · next: /feature bug<n>`. The loop picks bug nodes before pending features.

## In the loop (for /feature)

- t1 is always first: the tester's red step writes the reproduction, and the red gate requires it to fail **for the
  reported reason** (its failure message matches the symptom), before any builder runs.
- Then the same loop as any node: green, gates, review, sync, QA, sign-off, merge on `feature/bug<n>`.

## Never

- Fix anything here. This skill only plans.
- Open a bug node for a node that is not `done`.
