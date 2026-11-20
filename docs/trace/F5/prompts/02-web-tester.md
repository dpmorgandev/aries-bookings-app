# 02 · web-tester · F5 · red-web · round 1

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 63bbdeb)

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

- One 422 lists every violated constraint: book's violation-list shows each `violations[]` entry with its rule and
  how to fix it (BOOK-3).
- CON-10's text is read from the same typed constraints the domain checks: book's rules-panel and find's results show
  the API's `RuleText[]` words exactly (`GET /api/resources/{id}/rules`, availability `rules`), never words of the
  web's own.

## Task

Red on the Angular side for F5, following `docs/contracts/testing.md` (C9, C10), `docs/contracts/e2e.md` (C1 parity,
pixel baselines, axe; C2 naming), `docs/contracts/web-architecture.md` (C2–C7, C5a, C11; UX-3's session cache),
`docs/contracts/screens.md` and the signed screens.

- **Screens and regions in scope** (DAG `regions_in_scope`): find, book, admin-resource, admin-resources. Regions:
  search-form, results, error-summary, booking-form, rules-panel, violation-list, clash-panel, catering, book-for,
  success, constraints, constraint-preview, catering-items. Each screen's signed `docs/design/screens/<id>/screen.json`
  lists its states, regions, `req` tags, components and fixture fields; `docs/design/fixture/` holds the seed. Take a
  state into F5 when its `req` tags are F5's rules, cuttables or touches, or it is a structural state that a new
  region changes (lesson F11/1: run every existing parity state of these four screens in red and name each newly
  checked fixture field the app cannot yet show). Leave later-node states (nudge, proposal, utilisation-summary,
  history-link) to their nodes. Name in your notes which states you took and which you left, and why.
- **Existing parity specs** for find, book, admin-resource and admin-resources: extend them for the new regions
  without changing earlier tests or baselines.
- **Parity:** one test per state × width titled `<screen> · <state> · <width>`, reaching each state on the seeded
  app, calling `expectParity`, ending with the `toHaveScreenshot` call e2e C1 names. Reach busy states with
  `support/app.ts` `hold()`.
- **e2e journeys** under `journeys/`, against the real API: a Member sees a room's rules before submitting, breaks two
  rules at once and sees both listed, fixes them and books (BOOK-3, CON-10); a Member books a room with catering and
  cancelling the booking cancels the catering (RES-4); an Admin edits a room's constraints, previews the bookings a
  tighter limit would break, then saves (CON-11); an Admin books for a Member (BOOK-10).
- **Vitest specs** beside the code in `src/Aries.Bookings.Web`: rules-panel shows the API's rule words for the chosen
  resource (CON-10); a 422 lists every violation, labelled, naming its rule (BOOK-3); catering add-on sends
  `catering {itemId, headcount, notes}` and shows the item on success (RES-4); book-for appears for an Admin only and
  sends `forUserId` (BOOK-10); a Pending result reads as pending (CON-9); constraints form round-trips the
  `ConstraintSet` and the preview lists broken bookings without saving (CON-11); catering-items lists, adds, renames
  and retires items (RES-4); every F5 write control is `disabled` with `aria-busy="true"` in flight and sends once
  (UX-2); rules and catering items are held in the session cache and cleared on any write (UX-3); request bodies
  checked with exact equality against api-contract C8.3, C8.5, C8.6 (F3/8); mocks use the API's real problem bodies.
- The API side is red (commit 63bbdeb); read routes and shapes from api-contract C2, C8.3, C8.4, C8.5, C8.6, C9 and
  from the red api tests under `tests/Aries.Bookings.Api.Tests/Constraints/`. The red tests' `ConstraintSet` wire is
  `{maxDurationMinutes, minNoticeMinutes, horizonDays, availabilityWindow {days, opens, closes}, whoMayBook
  {allowedRoles, requiredFlag}, bufferMinutes, quota, requiresApproval}`.
- Every test title for a rule starts `<ID> · `. Throwing shells only: components, services and routes a spec needs to
  compile, with no behaviour.
- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` must exit 0; `npm test` must show each new rule spec
  failing. Run web commands as `npx -y -p node@24 npm …`. Run the new UiCheck specs once with
  `npx -y -p node@24 npm run e2e -- --ignore-snapshots <paths>` and report them failing; never write a baseline.
- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.
- No secrets or passwords as literals. Nothing staged or committed.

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
