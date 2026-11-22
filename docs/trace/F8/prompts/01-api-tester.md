# 01 · api-tester · F8 · red-api · round 1

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 35b2b5d)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

Touched: AUDIT-1 (the `booking.checked_in` and `booking.released` entries), BOOK-6 (the list shows released rows).

## Acceptance

- `docs/contracts/api-contract.md` C8.6's check-in and calendar-invite rows, **C8.6.1** (window, check-in, the
  auto-release job, the wire) and **C8.6.2** (the `.ics` body), and C9's `Booking.checkedInAt` and
  `Booking.releasedAt`: each success and each listed failure is its own test.
- Every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state (DAG; the
  web side's, after you).

## Task

Red on the API side for F8, following `docs/contracts/api-contract.md` (C1–C5 errors and the status table, C5.2
one-time actions, C8.6 with C8.6.1 and C8.6.2 — decided today, read them in full — and C9 shapes),
`docs/contracts/data-model.md` (C2 Active and the slot, the `bookings` table, C8 audit entries and actions incl.
`booking.checked_in` and `booking.released`, channel `System`), `docs/contracts/architecture.md` (layers,
`TimeProvider`, hosted services if it names them) and `docs/contracts/testing.md` (C1–C8, C10).

In scope:

- **Domain.Tests:** check-in on `Booking` — inside the window at both edges (start − 15 min and start + 15 min,
  inclusive) succeeds; one minute outside either edge, a car, a Block, a Pending/Cancelled/Released booking, and a
  second check-in each refuse with BOOK-7 (the second as the conflict kind, the rest as business-rule). Release on
  `Booking` — a Confirmed unchecked room booking at start + 15 min is releasable and becomes `Released`; checked in,
  a car, a Block or not Confirmed is not. Use the domain's own clock argument, as the existing tests do.
- **Services.Tests:** the check-in use case (owner = `forUser` or booker; another member → BOOK-4 forbidden; admin
  who is neither → BOOK-4 forbidden, the row says Owner) writes one `booking.checked_in` entry in the same unit of
  work; the release use case run at a given instant releases exactly the due bookings, cancels their open catering,
  writes one `booking.released` entry each with channel `System` and no actor, and a second run releases nothing.
- **Api.Tests** (real Postgres, `FakeTimeProvider`): `POST /api/bookings/{id}/check-in` 200 with `checkedInAt`,
  403, 404, 409 BOOK-7, each 422 BOOK-7 case, all `application/problem+json` with `ruleId`; the background job
  advanced with the fake clock (or its run method invoked once, whichever architecture allows) releases a due
  booking, the slot is bookable again (`POST /api/bookings` for the same slot → 201), `GET /api/bookings/{id}`
  shows `status: Cancelled`, `releasedAt` set, `cancelledAt`/`cancelledBy`/`cancelReason` null, and the activity
  route shows the `booking.released` entry; `GET /api/bookings/{id}/calendar-invite` 200 `text/calendar` with the
  `Content-Disposition` filename and a body matching C8.6.2 field by field (UID, DTSTART/DTEND in UTC, SUMMARY with
  and without a title, LOCATION, STATUS for Confirmed, Pending and a cancelled one, RFC 5545 escaping, CRLF), 403 for
  another member, 200 for an admin, 404 for a Block and for an unknown id. Seeded Released bookings answer
  `releasedAt` (the seed's release instant) on `GET /api/bookings/{id}`.
- **OpenAPI route table (api-contract C7, C10.2):** add or extend the route-table test so both routes are listed
  with exactly their C8.6 statuses, problems as `application/problem+json`, and the invite's 200 as `text/calendar`.
- **Postman:** a folder `F8 check-in and invite`, request names starting with the rule ID (`BOOK-8 · `), using the
  collection's sign-in path; seeded data only (check-in's 422 "too early" on a future seeded booking is enough there).
- **Storage:** data-model's `bookings` table has `checked_in_at` and no release column. Whether the release instant
  is a new column or comes from an existing one is the builder's choice; test only the wire. Any package or
  project reference you need goes in `requests[]` (the orchestrator owns csproj and props).
- Leave `tests/rule-coverage.pending.txt` alone.
- Throwing stubs only where a test needs a type to compile. Every rule test carries `[Trait("Rule", "<ID>")]`.
- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; every Rule-traited test must fail on the stubs. Guards
  may pass; list them in your notes, and name any rule test on already-built behaviour that passes at HEAD.
- Secrets in tests are generated at run time, never literals.
- Nothing staged or committed.

## Lessons from earlier features

- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
- F4/7: Have every e2e journey find its own write by the id the API returned, never by a title, name or slot that another journey on the one shared seeded database may also write, and prove it with a --workers=1 journeys-only run.
- F4/5: Before you brief or rule on a node's seed scope, list every in-scope state's screen.json fixture sources and match each one to what the node's seed and API serve. Fill a later node's field (catering) from seed.json on the real read rather than dropping the state.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.

## Reply: one JSON object as your agent file says
