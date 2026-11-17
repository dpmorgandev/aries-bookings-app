---
name: verdict-format
description: The verdict schema (v1) every reviewer and security verdict must match, and the finding schema it feeds. Preloaded into reviewer and security.
user-invocable: false
---

# verdict-format

Your final message is one JSON object in this schema and nothing else: no prose before or after it, no
code fence. The stop hook parses it, checks it, and writes it to
`docs/trace/<node>/verdicts/<round>-<agent>.json`. An invalid verdict is sent back to you; restate the
**complete** JSON. A missing verdict is a FAIL for the node.

## The verdict schema (orchestration C8, byte-identical)

```json
{ "schema_version": 1, "agent": "reviewer|security", "node": "F4", "round": 1,
  "head_sha": "<40 hex>", "verdict": "PASS|FAIL",
  "rules_checked": ["BOOK-1", "API1:2023"], "rules_missing": [],
  "findings": [{ "id": "R1|S1", "rule_id": "BOOK-1|API1:2023", "severity": "P0|P1|P2",
                 "file": "src/...", "line": 42, "what": "≤ 200 chars", "why": "…" }],
  "notes": [] }
```

## Rules

- `PASS` ⇔ no P0 or P1 finding and `rules_missing` empty. Anything else is `FAIL`.
- `schema_version` is `1`.
- `agent` is exactly `reviewer` or `security`.
- `node` and `round` are the ones in your prompt.
- `head_sha` is the 40-hex SHA in your prompt. It must equal HEAD, or the hook blocks.
- `rules_checked`: the reviewer lists **every** node rule (in F1, every requirement ID checked);
  security lists the OWASP IDs it marked In (`API1:2023`, `LLM01:2025`).
- `rules_missing`: a rule you were asked to check and could not show is met (no test, no evidence).
- Finding ids: `R1`, `R2`, … for the reviewer; `S1`, `S2`, … for security. Unique in the verdict.
- `rule_id`: the requirement ID or OWASP ID the finding breaks.
- `severity`:
  - `P0`: a rule is broken, a test proves nothing, a secret or another user's data is exposed.
  - `P1`: a contract item is broken, a required test is missing, a required control is missing.
  - `P2`: polish. Never fails a node; collected for F8.
- `file` is a repo-relative path at HEAD; `line` is a number (use the first line of the problem).
- `what` is ≤ 200 characters: what is wrong. `why` names the rule or contract item it breaks.
- No patch, no code in `what` or `why`.
- `notes` holds anything else worth saying, one string each (security: each Out item with its reason).
- Every key in the schema is present, even when its array is empty.

## A minimal PASS

```json
{ "schema_version": 1, "agent": "reviewer", "node": "F4", "round": 1,
  "head_sha": "0123456789abcdef0123456789abcdef01234567", "verdict": "PASS",
  "rules_checked": ["BOOK-1", "BOOK-9"], "rules_missing": [], "findings": [], "notes": [] }
```

## The finding schema (orchestration C8, byte-identical)

A FAIL sends the node to FAIL-1, where the investigator turns your verdict into findings in this schema.
Write `what` and `why` so an investigator can act on them without asking you.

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
