# F3 finding 12 · evidence

Source: review (round 3). Blind review of `docs/trace/F3/packet-3.md` at HEAD dd07425 (head_sha
dd074254c1cd1193b5dec4b75ada366d3bd12982), after g1-g5 passed on add80de (the sync with main).

## Verdicts

- `docs/trace/F3/verdicts/3-reviewer.json`: **FAIL**, P1 R1; P2 R2-R11 (carried from round 2).
- `docs/trace/F3/verdicts/3-security.json`: PASS (P2 S1, S2).

## The failing finding, verbatim from 3-reviewer.json

### R1 · P1 · USER-1 · src/Aries.Bookings.Api/Controllers/UsersController.cs:69

What: PUT /api/users/{id} (69-74) and POST /api/users/{id}/deactivation (82-87) return 422 since F3/9 but declare no 422. OpenApiUsersAndResourcesTests.cs:53-54 doesn't expect 422 on either route.

Why: api-contract C7: controllers declare ProducesResponseType for every problem status they return, so the document lists it. C8.2 gives these routes a 422 (own demotion USER-1, own deactivation USER-3). C10.2's route-table test must assert each C8 route's statuses, and it missed this. A contract item is broken and a required check is missing, which makes this P1.

Reviewer note: R1 is new in this round, but the code is not. It came in with F3/9 (red 4e7bb6b, green d279a6e) and round 2's PASS missed it. Round 3 code equals round 2's, so the gap was there at 532d87c too. It is narrow: the routes work and the Api tests assert the 422 bodies (UpdateUserEndpointTests.cs:162, DeactivateUserEndpointTests.cs:168). But C7 is explicit, and the C10.2 route-table test never caught it, so by this agent's severity rules it is P1. David may judge it worth a short FAIL-1 round, or not.

## Not yet shown by the orchestrator

R1's claim is not reproduced here; for the investigator to confirm against `UsersController.cs:69-87`,
`OpenApiUsersAndResourcesTests.cs:53-54`, api-contract C7, C8.2 and C10.2.
