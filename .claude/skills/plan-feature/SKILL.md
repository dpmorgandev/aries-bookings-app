---
name: plan-feature
description: Turns David's request for a new feature (or a redraw of a signed screen) into a new DAG node with rules, acceptance and a budget, approved by David on one screen. Use when David asks for new behaviour after the plan was approved; never for a change inside the node now running (that goes back into that node through SIGN-1).
argument-hint: "\"<David's request, verbatim>\""
---

# /plan-feature "<request>"

Main session, in the main checkout on `main`. Planning C10. Claude never approves for David.

## Refuse first

- No request text → ask David for it, stop.
- The request is about the node now at `signoff` or `in_progress` and changes what that node is building → say
  `This goes back into <node> as a change request (SIGN-1)` and stop.
- `dotnet run tools/trace/trace.cs -- plan-check` fails → print its output and stop.

## Steps

1. **Intake.** Pick the ID: the highest `F<n>` in `docs/plans/build.dag.yaml` plus 1 (at least `F10`). Append to
   `docs/plans/build.plan.md` a section `## F<n>: <short title>` holding David's request verbatim in a quote block
   and today's date (`date -u +%Y-%m-%d`).
2. **Check existing.** Search for overlap:
   - `grep -n -i '<key words>' requirements.md` (rule rows and §7 rulings);
   - the DAG's `rules`, `cuttable`, `touches` and `acceptance` lines;
   - `grep -l -i '<key words>' docs/trace/*/findings/*.json`;
   - `grep -n -i '<key words>' docs/plans/build.plan.md` (earlier `## F<n>` requests and their rejected alternatives);
   - `grep -l -i '<key words>' docs/plans/inv*.md` (an investigation may already answer it);
   - the DAG's `cut` entries: a request for a cut rule **revives** that rule in its owning node (or this node when the
     owner is `done`), with David's yes; it never gets a new ID.
   Print what was found (`EXISTING: <file:line> · <one line>`, or `EXISTING: none`) before drafting anything.
   If it changes an existing rule, that part is a B5 change: it needs David's yes and goes into the rule's owning
   node, or into this new node when the owner is `done`. Say which, in the plan section.
3. **Rules.** Draft one row per new rule for the right requirements.md table:
   `| <ID> | <MUST|SHOULD|COULD> | <David's words> | <interpretation> |` with the next free ID of that table's prefix
   (the highest `<PREFIX>-<n>` plus 1), and under it a `*Benefit:*` line (HAND-4 needs one). In the plan section add
   one rejected alternative with its reason. A COULD rule also goes into the node's `cuttable` and at the end of
   `cut_order` (plan-check requires both).
4. **Specs.** List every spec whose `## Contract` changes. Draft for each a section
   `## Amendment <date> (F<n>)` with Options and a recommendation for David to decide. Do not apply them yet.
5. **Node.** Draft `F<n>` with every C3 key: `kind: feature`, `owner: loop`, `rules`, `cuttable`, `touches`,
   `depends_on` (the nodes whose code it extends), `design: true` when it adds or changes UI (then name the
   `screens`), `migrations`, `release: false` unless David asks, `parallel_safe: false`, `budget`,
   `status: pending`, `attempts: 0`, `signed_off: null`, `cut: []`, and `acceptance` as Given/When/Then lines. Place
   it before `F9` in file order and add `F<n>` to F9's `depends_on`, so handover stays last.
6. **Fit (cut checkpoint).** Hours left = `deadline` − now − 4 h. Sum the `budget` of every node not `done`,
   including the new one. If it doesn't fit, name the first unbuilt rule in `cut_order` it would push out and the
   hours that saves. Nothing is cut here; that is David's separate ruling.
7. **Show the approval screen** (planning C8), one screen:

   ```text
   PLAN F<n> <title>
   request  "<David's words>" · <date>
   rules    <ID> <PRI> <one line> · benefit: <one line>   (one line each)
   changes  <existing rule IDs it changes, via B5, or none>
   specs    <spec: amendment one-liner>   (or none)
   node     after <deps> · before F9 · design <true|false> · migrations <bool> · budget <b>
   fit      <hours left> h left vs <sum> h of budgets · <fits | pushes out <rule> (saves <h>)>
   Type approve, or tell me what to change.
   ```

8. **Wait.** Only David's `approve` (trimmed, lower-cased) approves. Anything else is a change: apply it to the
   drafts and show the screen again. A message ending in `?` is answered, then the screen is shown again.
9. **On approve, one commit** (the requirements.md and spec edits will raise an `ask` prompt David approves):
   - append the rule rows to the right requirements.md table;
   - append to requirements.md §7: `- <date> · F<n> · David: "<his approve words>" · <one-line summary>`;
   - apply each spec amendment, then `node scripts/extract-contracts.mjs`;
   - write the node into the DAG;
   - `dotnet run tools/trace/trace.cs -- plan-check` must exit 0 (fix and re-show the screen if not);
   - `git add requirements.md docs/plans/build.dag.yaml docs/plans/build.plan.md docs/specs/<changed> docs/contracts/<changed>`
   - `git commit -m "plan(F<n>): <title>" --trailer "Node: F<n>" --trailer "Step: plan" --trailer "Rule: <ID>"` (one `Rule:` per new ID).
10. Print `PLANNED F<n> · <sha7> · runs with /feature F<n>` (or, with `design: true`, `· screens first: /design
    screens` for the named screens, redrawn and signed by David before any API work).

## Never

- Edit a node that is `in_progress` or `done` to add this work.
- Approve, or treat silence or "ok" as approve.
- Write rule rows without a Benefit line.
