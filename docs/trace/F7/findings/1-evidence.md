# F7 finding 1 (and 2) · evidence

Source: blind review round 1 at head_sha f2bc9f3 (the packet commit 472892b plus trace files; packet
`docs/trace/F7/packet-1.md`, prompts 12 and 13).

- `docs/trace/F7/verdicts/1-reviewer.json`: FAIL, P1 **R1**, **R2**; P2 R3 to R10.
- `docs/trace/F7/verdicts/1-security.json`: PASS, P2 S1 to S5.

P2s never fail a node; they go to `docs/plans/build.plan.md` Backlog. The two P1s are this event's findings, one
investigator each, in this order:

| k | Verdict item | Verbatim `what` |
|---|---|---|
| 1 | reviewer R1 (AUDIT-4), `src/Aries.Bookings.Persistence/Migrations/BookingsDbContextModelSnapshot.cs:444` | The snapshot and the new Designer store ck_constraints_values with CRLF; the earlier migrations use LF, so on an LF checkout the model and the snapshot differ. |
| 2 | reviewer R2 (API-1), `src/Aries.Bookings.Api/Assistant/AssistantController.cs:28` | No OpenAPI route-table test covers the five assistant routes and their statuses; every earlier node added one. |

Each item's `why` is in its verdict file. g1-g6 passed at a4ddf0c (gates.log 19:27-19:36); the review diff's
patch-id is d43222a7a477f2e4950f014ed87ddc9469432e3f. The gates ran only on this Windows checkout (CRLF), which is
why R1 could not show there.

No QA row. No words from David.
