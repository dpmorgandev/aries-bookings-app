# F5 finding 4 · evidence

Source: review round 1, `docs/trace/F5/verdicts/1-reviewer.json` (FAIL), head_sha 5ece15e (code as at packet commit
5f7b9da, packet `docs/trace/F5/packet-1.md`). patch-id 6f6b6c851bd653632aba8ef8969eb640eb9a3911 (gates.log 21:27:32).

## The P1, verbatim

```json
{"id":"R2","rule_id":"CON-4","severity":"P1","file":"src/Aries.Bookings.Web/src/app/features/bookings/find/find.ts","line":166,"what":"Find decides 'outside hours' in the browser by parsing HH:mm–HH:mm from the CON-4 words (open-hours.ts:32). It ignores the open days and is wrong across midnight (18:00–01:00) and for a 00:00 close.","why":"web-architecture C4.3: the UI never checks constraints and shows only what the API returns. This is a CON-4 check, and a wrong one. The cause may be the contract: the type-rules route gives words, not a verdict on the asked slot."}
```

## Related P2 on the same read, verbatim

```json
{"id":"R3","rule_id":"CON-10","severity":"P2","file":"src/Aries.Bookings.Web/src/app/features/bookings/find/find.ts","line":168,"what":"A failed GET /api/resource-types/{type}/rules is swallowed (error: () =&gt; undefined). The user sees the plain empty state with no sign the rules read failed.","why":"Lesson F3/11 and code-quality Errors: problems reach the user (C7). No empty error handler may hide a problem."}
```

Background: the web-builder's green reply (prompt 06) named this as "the one place the browser classifies; an API field
would remove it". The web-tester's note in prompt 02/04 said "Find's out-of-hours line words its window with the CON-4
text from `GET /api/resource-types/Room/rules`". The trigger for Find's out-of-hours state was listed as unspecified
among the testers' open points.

No gate output: all gates passed at 7643397. No QA row. No words from David.
