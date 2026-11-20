# F5 finding 2 · evidence

Source: review round 1, `docs/trace/F5/verdicts/1-security.json` (FAIL), head_sha 5ece15e (code as at packet commit
5f7b9da, packet `docs/trace/F5/packet-1.md`). patch-id 6f6b6c851bd653632aba8ef8969eb640eb9a3911 (gates.log 21:27:32).

## The P1, verbatim

```json
{ "id": "S1", "rule_id": "API4:2023", "severity": "P1", "file": "src/Aries.Bookings.Domain/Constraints/ConstraintChecks.cs", "line": 124, "what": "CON-4 check loops once per calendar day between start and end, with no cap on end minus start. A far-future end makes one request cost millions of timezone conversions.", "why": "api-contract C2/owasp-api API4: cost must be bounded. Any signed-in user, including an anonymous demo session, can send an end up to year 9999 to POST /api/bookings, PUT /api/bookings/{id} or GET /api/availability. BOOK-3 runs every rule together, so CON-1 does not stop it, and the seeded rooms carry a Mon-Fri window. The result is CPU and memory exhaustion." }
```

## Related P2s in the same verdict (input bounds), verbatim

```json
{ "id": "S2", "rule_id": "API4:2023", "severity": "P2", "file": "src/Aries.Bookings.Domain/Constraints/ConstraintSet.cs", "line": 93, "what": "Constraint values have only a lower bound; a huge horizon is accepted and stored, then the CON-3 date arithmetic throws, so every booking and search on that scope returns 500.", "why": "Input bounds on ConstraintSetBody are missing: horizon days, minutes, buffer and quota accept int.MaxValue. It is admin-only, so this is hardening: the fix is a 422 with an upper limit. A saved bad value poisons booking and availability for the whole resource or type." }
{ "id": "S3", "rule_id": "API4:2023", "severity": "P2", "file": "src/Aries.Bookings.Api/Contracts/CateringRequest.cs", "line": 9, "what": "No length limit on catering notes, title, reasons, item name and description, or the who-may-book flag; each can be up to the 64 KB body cap and is stored and audited.", "why": "owasp-api API4 and API3: free-text request fields should be bounded per field. The only limit is the 64 KB body cap, so large strings land in the notes column, the audit before/after values and the lists shown to admins." }
```

No gate output: all gates passed at 7643397 (gates.log 20:26–21:17). No QA row. No words from David.
