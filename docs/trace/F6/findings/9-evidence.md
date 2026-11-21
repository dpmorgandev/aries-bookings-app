# F6 finding 9 · evidence

Source: gate g4 (`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`) exited 1 at HEAD 7f58d35
(gates.log 13:33:32): 272 passed, 1 failed, 47 did not run (the journeys, which depend on both parity projects).
g1-g3 passed at the same HEAD (13:27-13:28). Run folder: `artifacts/e2e-runs/2026-11-21T13-29-59-319Z`, copied
scrubbed to `docs/trace/F6/findings/9-evidence/`. This is the first g4 after the round-1 review findings' greens
(42480d1 web for F6/6 and F6/8; 7f58d35 F6/7 guards); F6-8.2 (red 283a830) runs here for the first time.

## The failure, verbatim

`[1440] › parity/admin-resource.spec.ts:127:1 › AUDIT-2 · F6-8.2 · admin-resource · success: See every change to
Hampstead opens /activity?entityId=<Hampstead>, read once with that filter alone`

```text
Error: GET /api/activity-entries query
expect(received).toStrictEqual(expected) // deep equality
  Object {
    "entityId": "00000000-0000-4000-8000-200000000004",
+   "page": "1",
  }
> 147 |   expect(query, 'GET /api/activity-entries query').toStrictEqual({ entityId: hampstead.id });
```

The URL and request-count assertions before line 147 passed. F6-8.2's criterion
(`docs/trace/F6/findings/8.json`) says the read "carries entityId=… with no other filter".

No QA row. No words from David.
