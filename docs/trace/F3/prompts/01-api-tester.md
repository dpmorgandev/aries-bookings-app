# 01 · api-tester · F3 · red-api · round 1

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD dc9fa53)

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

USER-2 and UX-1 are touched, not owned: keep their existing tests green. UX-2, UX-3 and A11Y-1 are web-side.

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

Red on the API side for F3, following docs/contracts/testing.md (C1–C8, C10), api-contract C8.2 (users), C8.3
(the resource routes; blocks are F4), C9 with its AC amendment (2026-11-18), C11 (Idempotency-Key), data-model
(users, resources, activity entries, idempotency keys) and the architecture contract's audit and unit-of-work rules.

- **Domain.Tests:** the F3 rules at their boundaries: unique email, case-insensitive (USER-1); deactivation
  (USER-3); unique resource name per type (RES-1) and type-specific attributes; retirement (RES-2).
- **Services.Tests:** the F3 use cases against hand-written fake ports: list, create, get, update and deactivate
  users; create, get, update and retire resources (retirement returns the affected future bookings); each write
  records one activity entry with actor, action, entity, changes, reason and channel in the same unit of work
  (AUDIT-1); idempotent replay and key reuse (API-5).
- **Api.Tests** (real Postgres): `GET/POST /api/users`, `GET/PUT /api/users/{id}`, `POST
  /api/users/{id}/deactivation`, `GET /api/resources/{id}`, `POST /api/resources`, `PUT /api/resources/{id}`,
  `POST /api/resources/{id}/retirement`. Each success and each listed failure (400, 401, 403 for a Member on an
  Admin route, 404, 409 USER-1/USER-3/RES-1/RES-2, 422 API-5) with problem details naming the rule. A deactivated
  user can't sign in (401) or write (403) (USER-3). A write that fails leaves no activity entry (AUDIT-1). The
  Idempotency-Key behaviour of C11 on both POSTs. Response shapes as C9.
- **Architecture.Tests:** keep A1–A12 green; extend only where a contract names a new guard for F3.
- **Postman:** the folder `F3 users and resources`, request names starting with the rule ID.
- Leave `tests/rule-coverage.pending.txt` alone; the orchestrator removes F3's IDs in the red commit.
- Throwing stubs only where a test needs a type to compile. Every rule test carries `[Trait("Rule", "<ID>")]`.
- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; every Rule-traited test must fail on the stubs.
  Guards may pass; list them in your notes.
- Passwords and other secrets in tests are generated at run time (`TestSecrets.NewPassword()`), never literals.
- The orchestrator owns csproj, props and package files: a package or reference you need is a `requests[]` item.

## Lessons from earlier features

- F2/3: Set the API launch profile and the web proxy to http://localhost:5080 together, as web-architecture C9 says, and quote C9 in any API-side brief, because architecture names no port.
- F2/1: Require only Rule-traited tests to fail at red; run Arch guards and the coverage typo guard at red, expect them to pass on stubs that follow the architecture, and name them in the red commit.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.
- F1/7: The third wave with the same gap (F1/5, F1/6): check the catalogue entry and the fixture against every state before the wave, including the shell and the page under an overlay.

## Reply: one JSON object as your agent file says
