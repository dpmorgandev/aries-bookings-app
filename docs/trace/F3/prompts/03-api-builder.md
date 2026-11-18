# 03 · api-builder · F3 · green-api · round 1

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD 9b68d42)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-1 | MUST | Admins add users | Name, email (unique, case-insensitive, else **409**), role `Admin` or `Member`. |
| USER-3 | SHOULD | Deactivate, never delete | A deactivated user can't sign in (401) or make any change (403); their history stays. *Benefit:* utilisation history stays true. |
| RES-1 | MUST | Admins add resources | Name (unique per type), type (`Room`, `Car`, `Catering`, extensible), location, description, and type-specific attributes: rooms have seats and features (screen, VC, whiteboard); cars have seats and a plate. |
| RES-2 | MUST | Admins edit and retire resources | Retiring blocks new bookings; existing future bookings are listed for the admin to cancel or keep. History stays. |
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |
| UX-3 | SHOULD | Reference data is cached in the session | Signed-in user, resources, rules and catering items are held in memory and cleared on any write; availability, bookings and activity are always fetched fresh. No server-side cache. |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |

USER-2 and UX-1 are touched: keep their tests green. UX-2, UX-3 and A11Y-1 are web-side.

## Acceptance

- Every write in F3 records an AUDIT-1 entry in the same transaction.
- The one en-GB time helper shows dd/mm/yyyy and 24-hour time under an en-US browser locale (web side).
- Every write control is disabled and busy while in flight; the list shows the new row only after the server
  confirms (web side).
- The signed-in user and the resources list are cached in the session and cleared on any write (web side).
- `POST /api/users` and `POST /api/resources`: the same `Idempotency-Key` and body returns the first response; a
  different body is 422 `idempotency-key-reused`.
- The UI check's axe pass (WCAG 2.2 AA) is clean on every F3 screen (web side).

## Task

Green on the API side for F3, outside-in in one dispatch: domain → services → persistence → api, per
docs/contracts/architecture.md (audit, unit of work, idempotency: C16/C17), api-contract (C3.6 channel, C8.2 users,
C8.3 resource routes, C9 with its 2026-11-18 amendment, C11 Idempotency-Key), data-model (activity entries with
their append-only trigger, idempotency keys, the unique indexes for USER-1 and RES-1) and testing C5.

Make every test in red commit 8c1f028 pass and replace every `NotImplementedException` under
`src/Aries.Bookings.{Domain,Services,Persistence,Api}`. The failing tests: Domain.Tests 32, Services.Tests 63,
Api.Tests 98 (`git show 8c1f028 --stat` lists the files). The F2 tests (Domain 9, Services 16, Api 74) and
Architecture.Tests 16/16 must stay green. F3 has `migrations: true` and owns this node's migration: add one with
`dotnet ef migrations add <Name> --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api`.

Run tests with `dotnet run --project tests/<project> -- --filter-trait "Rule=<ID>"` (or `--filter-class`);
`dotnet test` exits 35 on this SDK. If the run crashes with "A new handshake ... doesn't match", run the built
`bin/Debug/net10.0/<project>.exe` directly. Api.Tests need Docker (it is up).

The testers' notes, for you to check against the tests, not to take on trust:
- The `idempotency_keys` table and its configuration exist (F2's InitialSchema); the store, `IdempotencyService`
  and the filter don't. Build them, with the filter on `POST /api/users` and `POST /api/resources` only.
- `audit_entries`, its append-only trigger, `IAuditLog` and its registration don't exist. UserService and
  ResourceService each have an F2 constructor and an audit-aware one that throws; once `IAuditLog` is registered DI
  picks the wider one, so implement it and drop the narrow one if nothing needs it.
- AuditSameTransactionTests hold an uncommitted row and expect 409 with no audit row: map Postgres 23505 on save to
  the USER-1 or RES-1 conflict.
- Channel is `Ui` when the request carries `X-Client: web`, else `Api` (AUDIT-1).
- At F3 retirement returns `affectedBookings: []`; bookings are F4.
- For the UI check (e2e C1, architecture C7 test-only keys): an `E2e` environment that reads `Clock:FixedNow` into
  the `TimeProvider`, JWT lifetime checked on that same clock, and a sign-in rate limit the e2e run can live with in
  `E2e` only. No UI check test runs yet; build these to the contract and say what you built.

Open questions David has not ruled on yet; build as the tests have them and don't decide beyond them: whether the
422 `idempotency-key-reused` carries `ruleId: API-5` (the tests assert status and type only); whether a
deactivation reason is required (untested; keep it optional as AUDIT-1 says).

Packages, csproj and props are the orchestrator's: a package, reference or tool you need is a `requests[]` item.
No secret in any file. List refactor candidates in your JSON if you see any.

## Lessons from earlier features

- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says, and quote C9 in any API-side brief, because architecture names no port.
- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.
- F1/7: The third wave with the same gap (F1/5, F1/6): check the catalogue entry and the fixture against every state before the wave, including the shell and the page under an overlay.

## Reply: one JSON object as your agent file says
