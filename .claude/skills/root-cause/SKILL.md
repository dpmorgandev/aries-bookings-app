---
name: root-cause
description: How the investigator finds one root cause from evidence and writes it as a finding in the orchestration finding schema (v1). Preloaded into investigator.
user-invocable: false
---

# root-cause

A finding is the only thing FAIL-1 acts on. The tester turns its criteria into failing tests; the builder
makes them pass. A vague finding costs a whole round. Write it so they can act without asking.

## Method

1. **Evidence only.** Read the evidence file, then the files it names. Do not reason from what the code
   "probably" does. If you have not read the line, you cannot cite it.
2. **Symptom vs cause.** The symptom is what was seen ("POST returned 500"). The cause is why
   ("`BookingRepository.cs:88` lets `23P01` escape instead of rethrowing `PersistenceConflictException`").
   `what_failed` holds the symptom; `root_cause` holds the cause.
3. **Ask why until you reach something a change would fix.** Stop at the first place where a code, test,
   prompt, contract or requirement change makes the symptom impossible.
4. **One cause per finding**, with `file:line` at HEAD. Two different causes are two findings.
5. **Check the brief.** Read the saved prompt of the agent whose work failed
   (`docs/trace/<node>/prompts/<nn>-<agent>.md`). If it lacked what the agent needed, or said something
   wrong, the cause is the brief, not the agent.
6. **Same cause, same key.** Compare with the earlier findings' `root_cause_key`s in your prompt. Reuse the
   key when it is the same cause. A new key for an old cause hides a repeat (B3).
7. **A repeat must say why the last fix failed.** When the key was seen before in this node, fill
   `different_approach`: what the earlier fix did, why it did not hold, and what is different now.

## Root-cause kinds

| Kind | Means | Needs |
|---|---|---|
| `code` | the production code is wrong | `files` with lines |
| `test` | a test is wrong, weak, or tests the wrong thing | `files` with lines |
| `brief` | the orchestrator's prompt was wrong or missing something ("the brief was wrong") | `brief_fix {prompt_file, what_was_missing}` |
| `spec` | a contract says the wrong thing or nothing | `spec_fix {file, quote, new_wording}` |
| `requirement` | the requirement itself is unclear or conflicts | `spec_fix {file, quote, new_wording}` |
| `harness` | an agent, skill or hook made it fail | the harness file and line |
| `environment` | Docker, network, a hosted service | the evidence line that shows it |

For `spec_fix`, `file` and `quote` come from the `docs/contracts/<spec>.md` copy, quoted exactly.
For David's change at sign-off (`source: david`), quote his words in `source_ref` and decide whether it
`tightens`, `adds` or `changes` a rule.

## Acceptance criteria

- At least one. Each has an `id` `<node>-<k>.<n>`, the `rule_id` it serves, and Given/When/Then a tester can
  write as a failing test on current HEAD.
- `effect`: `tightens` (narrows what an existing rule already requires), `adds` (new behaviour), `changes`
  (different behaviour). Only all-`tightens` applies without David (B5). Be honest: if it is new, say `adds`.
- Use concrete values: times on the 15-minute grid, London time named, real statuses and rule IDs.
  "Given Room 3 booked 10:00–11:00 tomorrow, When a Member books 10:30–11:30, Then 409 with ruleId BOOK-1."
- `testable: false` only for a finding no test can show (naming, duplication); `untestable_reason` says why.

## Fields to get right

- `layer`: where the fix goes (`domain`, `services`, `persistence`, `api`, `web`, `tests`, `harness`,
  `docs`). It picks the tester and builder: `web` → web side; any other code layer → API side.
- `files`: `path:line` strings.
- `proposed_fix`: in words, no code. Say what changes and where.
- `tags`: layers and topics (`persistence`, `time-range`, `ux-2`), used to feed later nodes.
- `lesson`: one imperative line a later brief can carry ("Map 23P01 to BOOK-1 in the repository save").
- `status`: always `open` from you. Only the orchestrator changes it.
- `brief_fix`, `spec_fix`, `different_approach`: `null` unless the schema rules below need them.

## The finding schema (orchestration C8, byte-identical)

```json
{ "schema_version": 1, "id": "F4/3", "node": "F4", "k": 3, "rules": ["BOOK-1"], "status": "open|waiting|fixed",
  "source": "gate|reviewer|security|qa|david", "source_ref": "g3 | R2,S1 | qa row 4 | \"<David's words>\"",
  "what_failed": "…", "root_cause": "… with file:line",
  "root_cause_kind": "code|test|brief|spec|requirement|harness|environment",
  "root_cause_key": "kebab-case, reused when it is the same cause",
  "layer": "domain|services|persistence|api|web|tests|harness|docs",
  "files": ["src/...:42"], "proposed_fix": "in words, no code",
  "different_approach": null,
  "acceptance": [{ "id": "F4-3.1", "rule_id": "BOOK-1", "effect": "tightens|adds|changes",
                   "given": "…", "when": "…", "then": "…", "testable": true, "untestable_reason": null }],
  "brief_fix": null, "spec_fix": null,
  "tags": ["persistence", "time-range"], "lesson": "one imperative line for later briefs" }
```

Rules: `acceptance` has at least one item; `testable: false` needs `untestable_reason`; `root_cause_kind: brief`
needs `brief_fix {prompt_file, what_was_missing}`; `spec` or `requirement` needs `spec_fix {file, quote,
new_wording}`; a repeat (key seen before in this node) needs `different_approach`. B3 compares `root_cause_key`.
The investigator writes `status: open`. After that only the orchestrator changes it, and only that key: `waiting`
when it stops for David (B3, B4, B5), `open` again on his answer, `fixed` when the finding's criteria pass.

## Output

Your final message is one finding JSON object in this schema and nothing else: no prose, no code fence.
The stop hook validates it and writes `docs/trace/<node>/findings/<k>.json`. An invalid finding is sent
back; restate the **complete** JSON.
