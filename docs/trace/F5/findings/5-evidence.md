# F5 finding 5 · evidence

Source: review round 2, `docs/trace/F5/verdicts/2-reviewer.json` (FAIL), head_sha 08b4e1d (code as at packet commit
f1f4961, packet `docs/trace/F5/packet-2.md`). patch-id acb48586e0506db43ce88b562844fe4e775d5e87 (gates.log 00:20:39).
Security round 2 PASS (`2-security.json`).

## The P1, verbatim

```json
{"id": "R1", "rule_id": "CON-6", "severity": "P1", "file": "src/Aries.Bookings.Domain/Constraints/Constraint.cs", "line": 88, "what": "SameValueAs trims the CON-6 flag, but the row stores it and ConstraintChecks.cs:89 checks it untrimmed. A PUT of 'driver' over a stored 'driver ' saves nothing yet answers 200 with 'driver'.", "why": "Lesson F5/3 and finding F5/3's fix: decide a change by the stored typed values. This compares a normalised flag instead, which is the same defect as round-1 R1 in a narrower form. api-contract C8.5 says PUT answers 200 with the set it stores. Here the reply can differ from the stored row. A padded flag reaches storage on a first CON-6 save, or when another kind changes, because Replace writes every row and no CON-6 entry is made (AUDIT-1). After that the untrimmed Contains refuses real drivers with 'is not marked as a driver', while IsDriversOnly (ConstraintChecks.cs:118) trims. No test covers CON-6 change detection, neither roles in another order nor the flag."}
```

Earlier finding in this node with a likely related cause: F5/3 (`findings/3.json`,
`constraint-put-change-detected-by-con-10-words-not-typed-values`, fixed in 0507b21).

No gate output: all gates passed at e411fa6 (gates.log 23:39–00:11). No QA row. No words from David.
