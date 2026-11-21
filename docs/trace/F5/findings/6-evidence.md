# F5 finding 6 · evidence

Source: review round 2, `docs/trace/F5/verdicts/2-reviewer.json` (FAIL), head_sha 08b4e1d (code as at packet commit
f1f4961, packet `docs/trace/F5/packet-2.md`). patch-id acb48586e0506db43ce88b562844fe4e775d5e87 (gates.log 00:20:39).

## The P1, verbatim

```json
{"id": "R2", "rule_id": "AUDIT-1", "severity": "P1", "file": "src/Aries.Bookings.Services/ConstraintService.cs", "line": 83, "what": "A type-default constraint.set/removed entry gets a fresh random entity_id and no resource id, and nothing in it names the type. The history can't say whose default changed.", "why": "AUDIT-1 'what' needs the entity, and data-model C8 says entity_id identifies it. Take an entry with changes {CON-2: 1440 min to 1441 min}, resource_id null and a random uuid. It could be the Room's or the Catering default. Round 1 rated this R7 at P2. The code is unchanged, but I now rate it P1. The contract already has a uuid to use, constraints.id (data-model C6). The cause is the port: IConstraintRepository.SetForType takes no ids, and ConstraintRepository.cs:46,54 make the ids and a second now. The same port change would close round-1 R8."}
```

## Related P2 in the same verdict, verbatim

```json
{"id": "R10", "rule_id": "AUDIT-1", "severity": "P2", "file": "src/Aries.Bookings.Persistence/Repositories/ConstraintRepository.cs", "line": 46, "what": "Round-1 R8 is still open. Replace reads the clock a second time and makes constraint row ids in Persistence.", "why": "architecture Time: read now once per use case; new ids are made in Services. Same port cause as R2."}
```

Round 1: reviewer R7 and R8 (`1-reviewer.json`) and security S5 (`1-security.json`) named the same defect. F5/3's
investigator named it a separate cause and said it "may also need a contract answer, because a type has a text key,
not a uuid (data-model C6), and C8 does not say what entity_id names for a type-default constraint"
(`findings/3.json`, root_cause, Also).

No gate output: all gates passed at e411fa6. No QA row. No words from David.
