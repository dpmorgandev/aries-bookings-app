---
name: plan-investigation
description: A time-boxed, read-only investigation of one falsifiable question, written up as docs/plans/inv<n>.md with one recommendation for David. Only David runs it by hand; FAIL-1 and the loop never open one.
argument-hint: "\"<a falsifiable question>\" [<minutes>]"
disable-model-invocation: true
---

# /plan-investigation "<question>" [minutes]

Main session, in the main checkout on `main`. Planning C12. Investigations are notes, not DAG nodes, and have no
branch.

## Steps

1. **The question must be falsifiable.** Accept "Why does X happen when Y?", "Does X hold when Y?", "Which of A
   or B causes Z?". Bounce "Fix X", "Improve X" or "Look into X" with a rewording:
   `Not a question I can answer true or false. Try: "Why does <X> happen when <Y>?"` and stop.
2. **Number and clock.** `<n>` = the highest `docs/plans/inv<n>.md` plus 1. Time box = David's minutes, else 30.
   Note the start: `date -u +%Y-%m-%dT%H:%M:%SZ`.
3. **Hypothesis.** Write one sentence the evidence could prove wrong.
4. **Save the dispatch prompt first** to `docs/trace/inv<n>/prompts/01-investigator.md`, then send it exactly as
   saved with the Agent tool, `subagent_type: investigator`:

   ```markdown
   # 01 · investigator · inv<n> · question
   Question: <David's question, verbatim>
   Hypothesis: <one sentence>
   Time box: <m> min from <start>
   Where to look: <files, folders, commands' outputs already saved as evidence files>
   Earlier findings that may bear on it: <docs/trace/<node>/findings/<k>.json with root_cause_key, or none>
   Rule rows (pasted from requirements.md): <| ID | Pri | Requirement | Interpretation | rows, or none>
   Task: answer the question from the evidence only, with file:line for every claim. Return your finding JSON
   with "node": "inv<n>", "k": 1, "source": "david", "source_ref": "\"<the question>\"". Put the answer in
   "root_cause" and the recommendation in "proposed_fix". "acceptance" holds the criteria a fix would need (at least
   one; testable or not). Never write code.
   ```

   The stop hook validates the finding and writes `docs/trace/inv<n>/findings/1.json`.
5. **Time box.** Before the dispatch and after it, compare now with start. At or past the box, print once
   `PING inv<n> at <m> min · carrying on` and again every 30 min. The box never stops the work.
6. **Write `docs/plans/inv<n>.md`:**

   ```markdown
   # inv<n>: <question>
   Asked by David, <date> · box <m> min · took <m> min
   ## Question
   <verbatim>
   ## Hypothesis
   <one sentence>
   ## Evidence
   <files and lines; each command run (git, dotnet, grep) with its output, trimmed>
   ## Answer
   <the answer, and whether the hypothesis held>
   ## Recommendation
   <exactly one of: none · a finding for running node <id> · /plan-bug "<symptom>" · /plan-feature "<request>" · a
   spec amendment to <spec> C<k>>
   ```

7. **Show David** the Answer and the Recommendation in at most 10 lines, ending
   `Decide the recommendation, or tell me what to do instead.` Nothing follows from it on its own.
8. **Commit:** `git add docs/plans/inv<n>.md docs/trace/inv<n>` then
   `git commit -m "plan(inv<n>): <question, short>" --trailer "Node: inv<n>" --trailer "Step: plan"`.
9. On David's decision: run what he chose (for example `/plan-bug "<his words>"`), or nothing.

## Never

- Run automatically, from `/feature`, from FAIL-1, or from any other skill.
- Change code, tests, specs or the DAG here.
- State an answer without a file:line or a command output behind it.
