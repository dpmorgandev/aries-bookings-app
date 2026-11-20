# 01 · api-tester · F5 · red-api · round 1

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD e54dea7)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| CON-1 | MUST | Maximum duration | e.g. rooms 4 h, cars 3 days. |
| CON-2 | MUST | Minimum notice (lead time) | e.g. catering 24 h before the room booking starts. |
| CON-3 | MUST | Booking horizon | No booking further ahead than N days (e.g. 60). |
| CON-4 | MUST | Availability window | Days of the week and hours the resource can be booked (e.g. rooms Mon–Fri 08:00–19:00). Outside → 422. |
| CON-5 | MUST | Capacity | Attendees ≤ seats (rooms, cars). |
| CON-6 | SHOULD | Who may book | Restrict to roles or flagged users (e.g. cars need a "driver" flag). *Benefit:* compliance without manual checks. |
| CON-7 | SHOULD | Buffer between bookings | e.g. a car needs 30 min turnaround. The buffer counts in the overlap check (BOOK-1). |
| CON-8 | SHOULD | Booking-level quota (a constraint "on bookings") | Max active future bookings per user per resource type (e.g. 2 cars), **guarded in the database** so two simultaneous requests can't leave a user over the quota (ruled Q14, 2026-11-17). *Benefit:* stops hoarding. |
| CON-10 | MUST | Rules shown before you submit (N2) | While choosing a resource and slot, the UI shows the constraints that apply in plain words ("max 4 h · book 24 h ahead · Mon–Fri 08:00–19:00"), read from the same typed constraints the domain checks. *Benefit:* the user avoids the error instead of being told about it. |
| BOOK-3 | MUST | All constraints apply | CON-1..8 checked on create and on change; every violation listed. |
| RES-4 | MUST | How catering is modelled | **Ruled D2 (2026-11-17):** catering is an **add-on to a room booking** (headcount, menu item, notes), not a time-exclusive resource. Admins manage the catering menu items. It has its own notice rule (CON-2, e.g. 24 h before the meeting starts), headcount ≤ the room's seats (CON-5), and it is cancelled with its room booking. *Benefit:* matches how offices order food, and adds a second kind of rule beyond "no overlaps". |

Cuttable in this node, built because nothing is cut (the cut checkpoint fits):

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| CON-9 | COULD | Requires approval | Booking starts `Pending`; an admin approves or rejects. Pending bookings hold the slot. |
| CON-11 | COULD | Preview a constraint change (N4) | Before an admin saves a tightened constraint, list the future active bookings it would break; the admin saves anyway (they stand) or cancels the change. *Benefit:* policy changes are safe, and constraints visibly apply to existing bookings, not only new ones. |
| BOOK-10 | COULD | Book on behalf of someone (N6) | An admin books for another user. The booking records who it is **for** (rules such as CON-5, CON-6, CON-8 apply to them) and who **made** it. *Benefit:* matches how PAs and office managers work. |

Touched (already built, extended here): RES-3 (availability now drops resources a CON rule refuses), BOOK-1 (CON-7
buffer enters the range), BOOK-5 (a change re-checks every constraint), AUDIT-1 (constraint, catering-item and
catering-order writes), UX-3 (web).

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| RES-3 | MUST | Users find a resource by need and time | Search by type, time slot, seats and features; results show only resources **free and allowed** for that slot. *Benefit:* the user's question is "what can I have at 2pm", not "is room 3 free". |
| BOOK-1 | MUST | No double booking | Two active bookings on the same resource may not overlap (including CON-7 buffers). Checked in the domain **and enforced by the database** (Postgres exclusion constraint on resource + time range, active bookings only), so two simultaneous requests can't both succeed. A clash returns **409** naming the conflicting slot. |
| BOOK-5 | SHOULD | Change a booking | Reschedule or change attendees; all rules re-checked as if new, ignoring the booking itself. |
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |

## Acceptance

- One 422 lists every violated constraint (BOOK-3: a booking breaking CON-1 and CON-4 at once returns both in
  `violations[]`).
- CON-10's text is read from the same typed constraints the domain checks (`GET /api/resources/{id}/rules` and the
  availability results' `rules` come from `ConstraintSet.Describe()`, never a second copy of the words).

## Task

Red on the API side for F5, following `docs/contracts/testing.md` (C1–C8, C10; C6's CON-8 concurrency row and the
AUDIT-1 same-transaction row), `docs/contracts/api-contract.md` (C2 errors incl. the 422 example and C2.5's
alternatives list, C4 status table and evaluation order, C8.3 catering items, C8.4 availability, C8.5 rules and
constraints, C8.6 bookings with `catering` and `forUserId`, approval and rejection, C9 shapes, C11 Idempotency-Key)
and `docs/contracts/data-model.md` (C2 types incl. `ConstraintSet`, `CateringOrder`, `CateringItem`; C3 typed
constraints and the effective set; C4 buffers in BOOK-1's range; C6 tables; C7 booking fields and CON-8 in the
database; C8 audit actions; the seed's type defaults).

In scope: every C8.5 route; C8.3's catering-item routes; `catering` and `forUserId` on `POST /api/bookings` and
`catering` on `PUT`; `POST /api/bookings/{id}/approval` and `/rejection`; availability now filtering by every CON
rule and carrying `rules`. Out of scope (later nodes): check-in (BOOK-7), calendar invite (BOOK-8), utilisation and
the activity feed (F6), the assistant (F7).

- **Domain.Tests:** each CON kind at its boundary (CON-1 exactly the max passes, one grid step over fails; CON-2 and
  CON-3 by the test clock; CON-4 inside, touching the edges, across closing, a closed weekday, a DST change day in
  Europe/London; CON-5 attendees and catering headcount against seats; CON-6 role and flag for the **for** user;
  CON-7 `OccupiedUntil = End + BufferMinutes`; CON-8 counts only active future bookings of the type, excluding this
  one; CON-9 starts `Pending`); the effective set (resource row over type default over none); `Check` returns every
  violation, not the first (BOOK-3); `Describe()` gives the CON-10 words for each kind; RES-4 catering rules (notice
  from the room booking's start, headcount ≤ seats, a retired item refused, cancelled with its booking).
- **Services.Tests:** the F5 use cases against hand-written fake ports: create and change run every constraint
  (BOOK-3, BOOK-5 ignoring itself); constraint get and put per resource and per type, 422 on an invalid value; the
  rules read only those that apply to this user (CON-10); the preview lists the future active bookings the proposed
  set would break and writes nothing (CON-11); approval and rejection (CON-9); booking for another user as Admin,
  refused for a Member (BOOK-10); catering-item create, update, retire, members see active only (RES-4); each write
  records one activity entry in the same unit of work (AUDIT-1, with the for user on BOOK-10).
- **Api.Tests** (real Postgres): every in-scope route, each success and each listed failure (400, 401, 403 role, 403
  ownership, 404, 409, 422 listing every violated rule) with problem details naming the rule; the CON-8 concurrency
  row of testing C6 (two simultaneous creates for a Member at quota − 1: one 201, one 422 `CON-8`, none 500); a
  buffer (CON-7) clashing in the database; a write refused by a constraint leaves no activity entry; availability
  dropping a resource that a CON rule refuses for this user (RES-3); response shapes as C9.
- **Architecture.Tests:** keep the current guards green; extend only where a contract names a new guard for F5.
- **Postman:** a folder `F5 constraints and catering`, request names starting with the rule ID (`CON-1 · `), using the
  collection's sign-in path (e2e C3).
- Leave `tests/rule-coverage.pending.txt` alone; the orchestrator removes F5's IDs in the red commit.
- Throwing stubs only where a test needs a type to compile. Every rule test carries `[Trait("Rule", "<ID>")]`.
- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; every Rule-traited test must fail on the stubs. Guards
  may pass; list them in your notes.
- Secrets in tests are generated at run time (`TestSecrets.NewPassword()`), never literals.
- The orchestrator owns csproj, props and package files: a package or reference you need is a `requests[]` item.
- Nothing staged or committed.

## Lessons from earlier features

- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.
- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
- F1/6: The same gap as F1/5 for the other group: before a wave, give every write a region shows a fixture variant for its success and its refusal.
- F1/7: The third wave with the same gap (F1/5, F1/6): check the catalogue entry and the fixture against every state before the wave, including the shell and the page under an overlay.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F3/13: Build every 400 through the one Api/Errors/ValidationProblems.cs factory (errors{} keyed `$.<camelCase>` for body fields, wire names for query and header), and assert the exact errors{} key set, never a case-insensitive substring.
- F3/14: Map the empty ModelState key (an empty or null body) to the root path `$`, count it as a refused body so `request` is dropped, and test 400 keys with a raw empty body and a literal null as well as with objects.
- F3/2: Have every e2e browser see the app on a secure-context origin (localhost, 127.0.0.1 or HTTPS, or a Chromium flag that treats the origin as secure), the same as CI and live, and fail fast when window.isSecureContext is false.

## Reply: one JSON object as your agent file says
