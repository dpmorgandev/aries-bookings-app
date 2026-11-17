---
name: tdd
description: The node's red-green-refactor order, how red must fail, test naming and rule traits, builders, the test clock, the Postgres harness, parity specs, and running only the tests you turn. Preloaded into testers, builders and reviewer.
user-invocable: false
---

# tdd

Full rules: `docs/contracts/testing.md` (C2-C10a) and `docs/contracts/e2e.md` (C1-C3).

## The order in one node

| Dispatch | Who | What | Commit `Step:` |
|---|---|---|---|
| RED api | api-tester | Api.Tests for every rule (success and failure rows), Domain.Tests at every boundary, Services.Tests where a service has logic, the node's Postman folder, throwing stubs | `red` |
| RED web | web-tester (UI nodes) | Vitest for new logic files, a parity spec per node screen, the node's journeys, shells | `red` |
| GREEN api | api-builder | Domain → Services → Persistence → Api; units first, acceptance last | `green` |
| GREEN web | web-builder | the screen from the kit, wired to the API | `green` |
| REFACTOR | the builder that listed candidates | no behaviour change; same tests pass | `refactor` |

The orchestrator commits after each dispatch. You never commit.

## Red fails, for the right reason

- Red compiles and fails **on an assertion**. A compile error, a missing type, a host that didn't start or
  a Docker error is not red.
- A new rule test that passes at red proves nothing. It goes back to the tester.
- Throwing stubs only: type headers, member signatures, bodies of exactly
  `throw new NotImplementedException();`. Web shells render nothing or throw. Green replaces every one.
- No test is weakened, skipped or deleted after its red commit. The reviewer reads the diff; the ratchet
  counts tests per rule against `main`.

## Names and traits

- Class = subject + `Tests` (`BookingIntervalTests`). Method = a sentence with underscores:
  `Booking_ending_exactly_at_19_00_inside_the_window_is_allowed`. One behaviour per test.
- Every .NET test that proves a rule carries `[Trait("Rule", "BOOK-1")]`: a string literal, one ID per
  attribute, the ID exactly as in the rule rows. A test may carry several. Plumbing tests carry none.
- Every Vitest, parity or Playwright test that proves a rule has a title starting `BOOK-1 · `.
  Parity tests: `<screen> · <state> · <width>`; axe: `A11Y-1 · <screen> · axe`.

## Test data

- `TestClock.Now = 2026-11-24T09:00:00Z` (a Tuesday, GMT). Every boundary is arithmetic from it.
- `FakeTimeProvider` wherever "now" matters. Tests never read the real clock.
- Builders in `tests/<project>/Builders/`. `Build()` with no overrides is **valid** at `TestClock.Now`; a
  test overrides only the field under test. No random data.
- Builder defaults never equal api-contract's example payloads. Every success test asserts at least one
  value it set itself.
- Full read-back: every create or change test reads the resource back with `GET` through one shared helper
  per resource and compares it to what it sent. Derived values are literals.
- Plain `Assert`. No FluentAssertions, Moq, AutoFixture, Bogus, SQLite or EF InMemory.
- Errors: status first, then `ruleId`, `traceId` present, for 422 the full `violations[]` rule-ID set, for
  BOOK-9 the `alternatives[]`.

## Domain boundaries

Test at, just inside and just outside each edge, on the 15-minute grid. Each row is its own test (no
`[Theory]` across a boundary). Example: CON-1 rooms 4 h 15 min fails, exactly 4 h passes. CON-4 in BST:
`2027-06-15T06:45Z` fails, `07:00Z` passes. Half-open: 11:00-12:00 after 10:00-11:00 passes.

## Integration (real Postgres)

- `PostgresFixture` is the assembly fixture (one `postgres:17` container per run). `ApiFactory` gives each
  class its own database and runs the real migrations.
- `factory.Clock` is a `FakeTimeProvider` at `TestClock.Now`; `IChatModel` is `ScriptedChatModel`.
- `await factory.SignInAs(Role.Admin)` signs in through the real `POST /api/sessions`. Never forge a token.
- Docker not reachable = an environment failure. Report it in `notes[]`; do not write around it.

## Run only what you turn

- One rule: `dotnet test --project tests/Aries.Bookings.Domain.Tests -- --filter-trait "Rule=CON-4"`.
- One class: `dotnet test --project tests/Aries.Bookings.Api.Tests -- --filter-class "*CreateBookingEndpointTests"`.
- Angular: `npm test -- --include <spec path>` in `src/Aries.Bookings.Web`.
- Parity and journeys (web-builder, app running): `npm run e2e -- --ignore-snapshots` in
  `tests/Aries.Bookings.Web.UiCheck`.
- Never run the full suite as your proof. The orchestrator runs every gate itself.

## Parity specs (web-tester)

`parity/<screen>.spec.ts` calls `expectParity(page, screenId, state, regionsInScope)`, which checks the six
things in e2e C1: regions present in `screen.json` order; `data-req` matches; listed components' `data-comp`
inside each region; visible inside the viewport; not a placeholder; fixture text present (dates and times in
`24/11/2026`, `14:00` form). The browser runs as `en-US`, `America/New_York` on purpose (UX-1).
Pixel baselines are written only by the orchestrator, on David's ruling.

## Coverage

Every node rule must appear in at least one traited .NET test or `RULE · ` title before green starts.
