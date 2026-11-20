# F5 finding 3 · evidence

Source: review round 1, `docs/trace/F5/verdicts/1-reviewer.json` (FAIL), head_sha 5ece15e (code as at packet commit
5f7b9da, packet `docs/trace/F5/packet-1.md`). patch-id 6f6b6c851bd653632aba8ef8969eb640eb9a3911 (gates.log 21:27:32).

## The P1, verbatim

```json
{"id":"R1","rule_id":"CON-1","severity":"P1","file":"src/Aries.Bookings.Services/ConstraintService.cs","line":48,"what":"PUT saves only if a kind's CON-10 words change. Hours() rounds to one decimal, so 100 to 102 min or 1440 to 1441 min writes nothing, yet the PUT answers 200 with the unsaved value.","why":"api-contract C8.5 says PUT replaces the scope's set and answers 200 ConstraintSet, and data-model C3 enforces the stored minutes. The API reports a CON-1/CON-2 value it never stored, while bookings are still checked against the old one. AUDIT-1 records lossy words, not the values. Same at line 84 for type defaults. The tests only use whole-hour values, so they miss it."}
```

## Related P2s on the same service (constraint writes and their audit), verbatim

```json
{"id":"R7","rule_id":"AUDIT-1","severity":"P2","file":"src/Aries.Bookings.Services/ConstraintService.cs","line":83,"what":"A type-default constraint change is logged with a fresh random UUID as its entity id. The id names nothing, so the type's constraint history can't be found by entityId.","why":"data-model C8: entity_id identifies the changed entity. AUDIT-1 'what' and AUDIT-2's entityId filter both depend on it."}
{"id":"R8","rule_id":"AUDIT-1","severity":"P2","file":"src/Aries.Bookings.Persistence/Repositories/ConstraintRepository.cs","line":46,"what":"Replace reads the clock again for updated_at and makes new constraint row ids in Persistence. This is a second GetUtcNow in the PUT use case.","why":"architecture Time: each use case reads now once and passes it down, and new ids are Guid.CreateVersion7(now) made in Services."}
```

Security S5 (`1-security.json`) is the same as R7: a type-level write is audited under a random entity id and never
names the type.

No gate output: all gates passed at 7643397. No QA row. No words from David.
