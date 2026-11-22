---
client: aries
project: resource booking app (engineering case study)
status: all decisions ruled (D1–D6, 2026-11-17); ready for specs.
written: 2026-11-17 by the main session
deadline: 2026-11-23 14:00 Europe/London (D6, ruled 2026-11-17)
sources:
  - docs/brief/engineering-case-study-add-on-v3.pdf (the task, 2 pages)
  - David's instructions, 2026-11-17 (quoted in §1)
  - uInsure.Policies, an earlier project of David's (its requirements format, src/ layering, Result and RuleViolation,
    and problem-details error path), plus a study of what its build loop cost. Neither ships in this repo.
next: specs (Research → Options → Decision → Contract), then the build DAG (planning.spec C9), approved by David. Agents never read this file's prose, only contracts.
---

# Requirements: Aries resource booking

The **single input** for the work, in the uInsure shape: ID, priority, requirement (the brief's or David's words),
agreed interpretation. Specs come next and settle everything marked "spec decides".

## 1. Context

**The task (verbatim, from the PDF).** "build a simple web app that lets employees book meeting rooms and other
resources (cars, catering, etc.)". Estimated 1–3 hours. Admins add users and resources, set constraints on
resources and on bookings, and see utilisation and usage history; users book; all data in a db. "these are just
suggestions, not a checklist. you're encouraged to add more features and tell us how each one benefits the
company/customer". External systems may be mocked.

**What they judge (verbatim list).** product sense · product design and UX · REST API design · data modelling for
resources, constraints and bookings · booking rules: enforcing constraints, preventing double bookings. Closing
line: "how you approach the problem, balance architecture, and execute cleanly under a short time constraint".

**Hard constraints from the brief.**
- AI tools encouraged, **but the next round is a no-AI live coding session in this codebase**. Every line must be
  something David can explain, change and extend by hand.
- An OpenAI key with access to `gpt-6-luna` is provided; model choice and output quality are not judged.
- Hosted anywhere (Vercel, Railway, Render suggested); needn't be publicly reachable by everyone.
- Handover: GitHub repo (if private, invite `nicholas-greenwood`, `mohammad-chaudry`, `thaiaries`), live app
  link, short walkthrough video.

**David's instructions (2026-11-17, verbatim).** "Personally I am best with angular ui and .NET backend. I think we
should look at uninsure and build api first like we did there having same DDD design and I think if we can build
much of the functionailty with their own harnesses so we can drive the ui with text to agent that would be
impressive." Also: "bear in mind we will be creating specs in the next phase".

**Agreed reading of that (confirmed by David, D5, 2026-11-17).** Two things:
1. **The build:** port the uInsure way of working (requirements → specs → plan DAG → outside-in TDD features,
   producer ≠ judge) and its DDD layering. API first, UI second.
2. **The product:** an in-app **booking assistant**. A user types ("a room for 6 tomorrow 2–3pm with a screen") and
   the agent drives the app through the **same application services** the UI and REST API use, so it can never
   break a rule a human couldn't.

**Principles (carried from uInsure).** Code that can be explained beats clever code · done beats perfect · written
assumptions beat silent guesses · the database is the last line of defence for invariants · every rule has an ID,
a test and a named error.

**Friction to name now.** The brief says 1–3 hours. uInsure's API took about 37 h through its full loop, and its UI
nodes ran 11 h+ each. We have until 23 Nov, but the reviewers will read the repo as a short-timebox piece. The specs
must choose a **lean** version of the loop (D4), and the README must say honestly how the time was spent.

## 2. Functional requirements

All times are stored as UTC instants. Display and rules use **one office time zone, Europe/London** (multi-site is
out of scope). "Now" comes from an injected `TimeProvider`, as in uInsure. A booking occupies the half-open interval
**[start, end)**, so 10:00–11:00 and 11:00–12:00 do not overlap.

### Users and roles (brief: "admins can add users")

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-1 | MUST | Admins add users | Name, email (unique, case-insensitive, else **409**), role `Admin` or `Member`. |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| USER-3 | SHOULD | Deactivate, never delete | A deactivated user can't sign in (401) or make any change (403); their history stays. *Benefit:* utilisation history stays true. |

### Resources (brief: "meeting rooms, cars, catering, etc.")

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| RES-1 | MUST | Admins add resources | Name (unique per type), type (`Room`, `Car`, `Catering`, extensible), location, description, and type-specific attributes: rooms have seats and features (screen, VC, whiteboard); cars have seats and a plate. |
| RES-2 | MUST | Admins edit and retire resources | Retiring blocks new bookings; existing future bookings are listed for the admin to cancel or keep. History stays. |
| RES-3 | MUST | Users find a resource by need and time | Search by type, time slot, seats and features; results show only resources **free and allowed** for that slot. *Benefit:* the user's question is "what can I have at 2pm", not "is room 3 free". |
| RES-4 | MUST | How catering is modelled | **Ruled D2 (2026-11-17):** catering is an **add-on to a room booking** (headcount, menu item, notes), not a time-exclusive resource. Admins manage the catering menu items. It has its own notice rule (CON-2, e.g. 24 h before the meeting starts), headcount ≤ the room's seats (CON-5), and it is cancelled with its room booking. *Benefit:* matches how offices order food, and adds a second kind of rule beyond "no overlaps". |
| RES-5 | MUST | Maintenance blocks (N3) | Admins close a resource for a period, with a reason. A block is stored as a booking of kind `Block`, so BOOK-1's exclusion constraint covers it with no extra code; future bookings that clash are listed for the admin first, and creating the block cancels them in the same transaction with the block's reason (ruled Q6, 2026-11-17). *Benefit:* nobody books a room being refitted or a car in for service. |

### Constraints (brief: "set constraints on resources and on bookings")

A small **typed** set, not a rules engine. Each constraint has a rule ID, lives on a resource (or as a default on a
resource type), and is checked in the domain. **All violated constraints are reported at once** (one 422 with
`violations[]`, as uInsure).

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
| CON-9 | COULD | Requires approval | Booking starts `Pending`; an admin approves or rejects. Pending bookings hold the slot. |
| CON-10 | MUST | Rules shown before you submit (N2) | While choosing a resource and slot, the UI shows the constraints that apply in plain words ("max 4 h · book 24 h ahead · Mon–Fri 08:00–19:00"), read from the same typed constraints the domain checks. *Benefit:* the user avoids the error instead of being told about it. |
| CON-11 | COULD | Preview a constraint change (N4) | Before an admin saves a tightened constraint, list the future active bookings it would break; the admin saves anyway (they stand) or cancels the change. *Benefit:* policy changes are safe, and constraints visibly apply to existing bookings, not only new ones. |

### Bookings (brief: "users can book", "preventing double bookings")

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-1 | MUST | No double booking | Two active bookings on the same resource may not overlap (including CON-7 buffers). Checked in the domain **and enforced by the database** (Postgres exclusion constraint on resource + time range, active bookings only), so two simultaneous requests can't both succeed. A clash returns **409** naming the conflicting slot. |
| BOOK-2 | MUST | Valid interval | End after start, both on a 15-minute grid, start not in the past. Else 422. |
| BOOK-3 | MUST | All constraints apply | CON-1..8 checked on create and on change; every violation listed. |
| BOOK-4 | MUST | Cancel | The booker cancels their own; an admin cancels any, with a reason. A cancelled booking frees its slot and stays in history. Cancelling twice → 409. |
| BOOK-5 | SHOULD | Change a booking | Reschedule or change attendees; all rules re-checked as if new, ignoring the booking itself. |
| BOOK-6 | MUST | My bookings | A user sees their upcoming and past bookings. |
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
| BOOK-9 | MUST | Alternatives on a clash (N1) | A 409 (BOOK-1) or a 422 that a nearby slot or similar resource would avoid comes back with `alternatives[]`: the nearest free slots on the same resource that day, and free resources of the same type that meet the seats and features asked for (RES-3's search). The UI offers them as one-click bookings. *Benefit:* a refusal becomes a booking. |
| BOOK-10 | COULD | Book on behalf of someone (N6) | An admin books for another user. The booking records who it is **for** (rules such as CON-5, CON-6, CON-8 apply to them) and who **made** it. *Benefit:* matches how PAs and office managers work. |

### Utilisation and history (brief: "see resource utilisation and usage history")

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UTIL-1 | MUST | Utilisation per resource over a period | Booked hours ÷ **available** hours (inside CON-4's window), so a room open 55 h a week that's booked 22 h is 40%. Cancelled bookings excluded. |
| UTIL-2 | MUST | Usage history | All bookings, filterable by resource, user, type and date range, including cancelled ones with who and why. |
| UTIL-3 | SHOULD | Insight, not just numbers | Most and least used resources, peak hours. *Benefit:* the real decision is "do we need more rooms or fewer cars". |
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms for big meetings. |

### Booking assistant (David: "drive the ui with text to agent")

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-2 | MUST | The agent has no extra powers | Its tools call the same application services, as the signed-in user, under the same rules. A violation comes back as the same rule IDs, explained in words. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |
| AGENT-5 | SHOULD | Admin questions | "Which rooms were least used last month?" answered from UTIL-1..3 data. |
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |
| AGENT-7 | COULD | Change and cancel by text (N9) | "Move my 2pm to Thursday", "cancel tomorrow's car": the agent calls BOOK-4 and BOOK-5's services, confirms first (AGENT-3), and reports violations by rule ID (AGENT-2). *Benefit:* the assistant covers the whole lifecycle, not only new bookings. |

### Activity history (David, 2026-11-17: "who did what when why")

UTIL-2 is the history of **bookings**. This is the history of **every change** anyone makes: users, resources,
constraints, blocks and bookings.

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| AUDIT-3 | MUST | Admins ask the chat about it | Through the assistant panel an admin asks "who cancelled bookings on Room 3 last week, and why?" or "what did Sam change yesterday?". The agent answers from AUDIT-2's queries **read-only**, as the signed-in admin (AGENT-2), cites the entries it used, and opens the filtered activity page so the answer can be checked (AGENT-4). Members asking get only their own activity. *Benefit:* oversight without learning a filter screen; the answer is always backed by the real entries. |
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |

### Interface behaviour (David, 2026-11-17)

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |
| UX-3 | SHOULD | Reference data is cached in the session | Signed-in user, resources, rules and catering items are held in memory and cleared on any write; availability, bookings and activity are always fetched fresh. No server-side cache. |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## 3. API and data requirements

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |
| DATA-2 | MUST | Seed data | Demo users (an admin, members), rooms, cars, catering items, and some past bookings so utilisation has something to show. |

## 4. Delivery requirements

### Stack (David: Angular and .NET)

- **Backend:** .NET 10, ASP.NET Core Web API with controllers, EF Core with Npgsql (Postgres).
- **Layering, as uInsure:** `Aries.Bookings.Domain` (entities, value objects, rules, `Result<T>`, `RuleViolation`)
  → `.Services` (use cases, `TimeProvider`, repository interfaces) → `.Persistence` (EF, records, mappers) →
  `.Api` (controllers, contracts, problem details). The agent sits behind the Services layer as a caller, like the
  controllers. Architecture tests enforce the direction.
- **Frontend:** Angular (current version, pinned in the spec), served as a static build.
- **Tests:** xUnit v3, domain unit tests per rule (`[Trait("Rule", ...)]` and a rule-coverage check, as uInsure),
  API integration tests against **real Postgres** (Testcontainers), so the tests prove the database production runs on, BOOK-1's exclusion constraint included.
  Angular tests: spec decides how much.
- **Hosting (ruled 2026-11-17):** one Render free web service (Docker: the API also serves the Angular build) plus
  Neon free Postgres. £0 with no expiry; Render's free Postgres expires after 30 days, Railway's free plan is $1/month
  of usage, Vercel can't run .NET. Known costs: a cold start after 15 min idle, and a keep-warm ping that must not
  touch the database (Neon's 100 CU-hours a month run the smallest compute for only about 400 hours, so the database
  scales to zero and is never kept awake). How it deploys: `deployment.spec.md`.
  Deploy the walking skeleton **first**, so hosting risk is gone on day one.

### How it's built (uInsure, lean)

- Requirements (this file) → specs → `/plan-dag` → one feature at a time, outside-in TDD (red → green → refactor),
  a fresh-context reviewer that never wrote the code, David signs off each feature.
- **The lean loop (D4, ruled 2026-11-17).** Keep: rule IDs tied to tests, red → green → refactor one feature at a
  time, a fresh-context reviewer that didn't write the code, context snapshots. Drop: per-feature worktrees and
  PRs, trace trails and activity logs, the three-territory design round and the React kit pipeline (Angular gets
  one stylesheet and a handful of components).
- **Parallel work (amends D4, ruled 2026-11-17).** Up to **two** features at once, each in its own worktree, only
  where the plan DAG shows them independent. Merged locally, no PRs. One feature at a time owns EF migrations; the
  other regenerates its migration after merging. The reviewer still runs on every feature.
- **Failure route (FAIL-1, ruled 2026-11-17).** No automatic `/plan-investigation`. On any behavioural failure (test,
  gate, reviewer, security, or David's defect at sign-off) the read-only investigator writes one finding record (what
  failed, root cause, layer and files, proposed fix, **new acceptance criteria** as Given/When/Then), and it re-enters
  the same feature's loop: tester makes the criteria failing tests, builder makes them pass, review re-runs.
  `/plan-investigation` stays only as a tool David calls by hand. With it, B1–B8:
  B1 mechanical failures (compile, lint, format) go straight back to the builder once, no investigator ·
  B2 gates run cheapest first: build → domain tests → Postgres integration → review ·
  B3 a repeated root cause forces a different approach with the reason the last failed; the third time David gets a
  one-screen summary and picks · B4 "the brief or spec was wrong" is an allowed root cause; every dispatch prompt is
  saved; spec or requirement fixes go to David · B5 criteria that tighten an existing rule apply automatically;
  ones that add or change a rule need David's yes · B6 findings are tagged and fed into later features' briefs ·
  B7 time per feature is recorded from its commits (for HAND-4) · B8 a per-feature time box (90 min, adjustable)
  pings David and doesn't stop the loop.
- **Specs (ruled 2026-11-17), 16** (branching added in round 2; e2e split from testing, Q21): product: architecture · data-model · api-contract · assistant · web-architecture ·
  testing (API and Angular) · design: ui-research (flows, screen and component catalogues) · design-system (tokens,
  Angular kit, kitchen sink) · screens (every screen and state, review page) · delivery: deployment (hosting, CI,
  secrets, handover) · branching (branches, worktrees, sync, releases to `live`) · harness: harness (agents, skills, guardrails, context) · orchestration (feature loop, FAIL-1,
  parallel work, SIGN-1) · planning (DAG, new features, bugs) · traceability (rule → tests → commits → QA →
  sign-off matrix, findings, time per feature). Design comes first: screens before the API contract, then each
  feature built as a vertical slice (its API test-first, then its screen).
- **Sign-off (SIGN-1, David's words: "You run the qa and i say sign off in claude terminal").** At the end of each
  feature Claude runs the QA itself (the full test suite, plus the feature's API calls against the running app,
  plus a UI check where the feature has UI) and reports the results as one short table: rule ID, what was tried,
  pass or fail. David replies "sign off" in the terminal, and that is the gate. A message ending in "?" is answered and the sign-off prompt shown again (ruled Q8);
  anything else he types is a change request that goes back into the same feature. Claude never signs off for him.
- **Working order (ruled 2026-11-17):**
  S all 14 specs (api-contract's routes and response shapes confirmed after F1) → **F0 the harness** →
  **F1 design** (ui research, mockups, stylesheet and kit, screens) **∥ F2 the skeleton, deployed and working**
  (four layers, CI, `render.yaml`, live on Render + Neon, one real slice: sign in with the demo picker, list the
  seeded resources) → confirm api-contract against the signed screens → **F3 onwards, the full build**, one vertical
  slice each: F3 users and resources → F4 bookings, BOOK-1 and alternatives → F5 constraints and the rules preview →
  F6 utilisation and activity history → F7 the assistant → F8 polish → F9 handover (README, live link, video).
  AUDIT-1 is written from F3 onwards (every feature's writes record their entry); AUDIT-2 lands in F6 and AUDIT-3/4 in F7.
  Cut order: HAND-5, BOOK-7, CON-9, BOOK-8, CON-11, BOOK-10, AGENT-7, then AGENT-5.

### Handover (brief)

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| HAND-1 | MUST | GitHub repo | Its **own** repo, `github.com/dpmorgandev/aries-bookings-app` (D1; David created it as `aries-bookings-app`), not inside another repo. Private (done 2026-11-17); David invites the three reviewers named in the brief when it's ready. **The `.claude/` harness ships in it** (D1): a fresh, small harness written for this repo only, with nothing from David's other projects in it. |
| HAND-2 | MUST | Live app link | With demo credentials in the README. |
| HAND-3 | MUST | Walkthrough video | A **product demo film** of the real app, one chapter per user flow, made from scripted browser captures of the running app with written copy per chapter and motion framing (RULE CHANGE 2026-11-22, David "yes"; music bed dropped 2026-11-22, David "Yes, drop the music bed (Recommended)"). Voiceover: Claude writes the script, ElevenLabs voices it (ruled Q19; spend-gated, David's yes before generating; cap 10,000 credits). Built in its own git-ignored `motion/` project with its own tooling and its own requirements (`motion/requirements.md`), never shipped with the app. Absorbs HAND-5. |
| HAND-5 | COULD | Motion-graphic intro | Absorbed into HAND-3 (RULE CHANGE 2026-11-22): the film's own titles and motion stand in for a separate intro. |
| HAND-4 | MUST | README says why | Each feature beyond the brief names its benefit to the company or the user (the brief asks for this). Plus how AI was used and how the time was spent. |

## 5. Out of scope

| ID | What | Why |
|---|---|---|
| OUT-1 | Multiple offices and time zones | One office keeps the rules explainable. Named as a next step. |
| OUT-2 | Real SSO, real calendar or email integration | The brief allows mocks. |
| OUT-3 | Recurring bookings | Real value, but they multiply the rule cases. A next step in the README. |
| OUT-4 | Payments, cost centres, billing | Not asked. |
| OUT-5 | Waitlist (N7) and a drag-to-book day timeline (N8) | Considered 2026-11-17; each costs a feature node. Named as next steps in the README. |

## 6. Open decisions (each has a recommendation; approving takes it)

| # | Decision | Recommendation |
|---|---|---|
| ~~D1~~ | ~~Repo name, and does the `.claude/` harness ship?~~ | **Ruled 2026-11-17: `aries-bookings-app` (`github.com/dpmorgandev/aries-bookings-app`), harness kept** (see HAND-1 and §7). |
| ~~D2~~ | ~~Catering model (RES-4)~~ | **Ruled 2026-11-17: add-on to a room booking** (see RES-4 and §7). |
| ~~D3~~ | ~~Sign-in mechanism (USER-2)~~ | **Ruled 2026-11-17: seeded accounts, a role token, the demo picker** (see USER-2 and §7). |
| ~~D4~~ | ~~How much of the uInsure loop to port~~ | **Ruled 2026-11-17: the lean loop**, with a one-word sign-off (see §4 and §7). |
| ~~D5~~ | ~~Is §1's reading of "drive the ui with text to agent" right?~~ | **Ruled 2026-11-17: yes** (see §7). |
| ~~D6~~ | ~~Deadline time on 23 Nov~~ | **Ruled 2026-11-17: 14:00 on 2026-11-23** (see §7). |

**All six decisions are ruled. Nothing is open.**

## 7. Rulings (David's decisions, dated and verbatim, appended as given)

- 2026-11-17: Client created as `aries`. Stack: "angular ui and .NET backend". Approach: "look at uninsure and build
  api first like we did there having same DDD design".
- 2026-11-17 (D5): asked whether "drive the ui with text to agent" means a chat assistant inside the app, using
  the `gpt-6-luna` key, following the same rules as the UI, confirming before it books or cancels: "yes".
  §1's reading and AGENT-1..6 stand.
- 2026-11-17 (D4): "lean loop, go with your recommendation and lets make sign off on each feature as simple as
  possible. You run the qa and i say sign off in claude terminal". Recorded in §4 as the lean loop and SIGN-1.
- 2026-11-17 (D1): "yes, aries-bookings and keep the harness". Recorded in HAND-1.
- 2026-11-17 (D2): "yes, catering as an add-on". Recorded in RES-4.
- 2026-11-17 (D3): "yes, seeded accounts with the demo picker". Recorded in USER-2.
- 2026-11-17 (D6): "2pm on the 23rd". Deadline 2026-11-23 14:00 Europe/London, in the frontmatter.
- 2026-11-17 (D1, repo): David created `github.com/dpmorgandev/aries-bookings-app` and made it private: "I have made it
  private. Will send invites when its ready". Recorded in HAND-1.
- 2026-11-17 (location): the repo sits on its own, not inside another project's folder, so the harness is proven
  standalone: "move it please". `requirements.md` at the repo root is the master copy.
- 2026-11-17 (extra features): from a shortlist N1–N9, "go with your pick, N4 N6 N9 as could and lets have a history
  feature with the ai chat enabled so admins have an overview of who did what when why and can easily interogate it via
  the chat or filters". N1 → BOOK-9, N2 → CON-10, N3 → RES-5, N5 → UTIL-4 (MUST); N4 → CON-11, N6 → BOOK-10,
  N9 → AGENT-7 (COULD); history → AUDIT-1..4. N7 (waitlist) and N8 (timeline grid) are README next steps.
- 2026-11-17 (build process): "approve", given to the failure route (FAIL-1) and B1–B8, the 14 specs including
  traceability and the three design specs, screens first then vertical slices, and up to two parallel worktrees
  (amends D4). David's words for FAIL-1: "If something fails the investigator should be tasked with finding the
  problem recording it and proposing the solution new acceptance criteria and that enters the build loop again".
- 2026-11-17 (hosting): asked "what does deployability look like with sqllite? why was this not considered?", then
  "yes, correct the wording and keep Postgres on Neon". The earlier claim that SQLite can't enforce BOOK-1 was
  overstated and is corrected in DATA-1. Hosting: Render free web service + Neon free Postgres.
- 2026-11-17 (working order): David proposed F0 harness, F1 design, F2 skeleton and basic working app, F3 simple
  deploy, F4+ full build. Amended on the main session's suggestion (deploy inside the skeleton; F1 ∥ F2; api-contract
  confirmed after F1): "yes record it and start the specs".
- 2026-11-17 (build quality, design and delivery): David raised builder skills, OWASP/SOLID/clean code, architecture
  enforcement, UK dates, testable screens per feature, key secrecy, design craft and creative direction, parallel
  designers, deploy at key stages, branching, passwords, a motion video, caching, UI before writes, busy buttons and
  concurrency, design research, Postman, e2e, and the API architecture ("the onion/hexagional pattern" of uInsure).
  The main session's answers were applied: "apply". Added UX-1..3, API-5, HAND-5; HAND-3 reworded. Design order
  (David): "we need to make sure we have mockups for the directions of one we choose then the stylesheets/primitives
  then all the screens".
- 2026-11-17 (open decisions Q1–Q21, one at a time): F0 3 h, later harness cap 2 h (Q1); `docs/contracts/` (Q2);
  builders on Sonnet, Opus on a repeat (Q3); JWT in sessionStorage (Q4); **Mapperly, as uInsure** (Q5, against the
  hand-written recommendation); a block cancels its clashes (Q6, RES-5); A11Y-1 MUST (Q7); "?" answered at sign-off
  (Q8, SIGN-1); **dark theme only** (Q9: "dark only"); api-contract confirmed in its own step before F3 (Q10);
  OpenAPI published on live with a Scalar page at /docs (Q11); OpenAI 30-day storage accepted (Q12); OpenAI SDK
  despite its experimental marker (Q13); **CON-8 guarded in the database** (Q14, against the accept
  recommendation); no Seed:Reset (Q15); no shared seed.json (Q16); Render and Neon in Frankfurt (Q17); keep-warm on
  until reviewers reply (Q18); **ElevenLabs voiceover from Claude's script** (Q19: "write the script and eleven labs
  to voiceover"); budgets accepted with a cut check per node (Q20); e2e split into its own spec (Q21).
- 2026-11-17 15:45, plan approved (planning C8). David: "approve lets make a start on the build". Per his ruling
  "approve counts for all specs", this also approves all 16 specs. The build starts at F0.
- 2026-11-18, F3 rulings. David: "0yes to all", taking every recommendation on one screen. (1) The 422
  `idempotency-key-reused` carries `ruleId` API-5, so every refusal names its rule (api-contract C11.5 now agrees
  with testing C6). (2) A deactivation reason is required, as the signed screen shows, the same as a retirement
  (400 naming `reason`). (3) Until F4 seeds bookings, F3's specs answer the retire preview's `GET /api/bookings` from
  the design fixture; F4 replaces that answer with the real read. (4) A Member on an admin route sees the not-found
  screen's forbidden state naming the path (web-architecture C5 now says so). (5) Users an admin adds have no
  password and can't sign in yet; a later node gives them one, and the README says so. (6) Angular kit components
  and an app shell are not built in F3; they become their own node after F3. (7) The UiCheck packages
  (@playwright/test 1.65.1, @axe-core/playwright 4.14.0) are added.
- 2026-11-18, F3 findings 2 and 3. David: "proceed with the fixes", on the screen asking yes to all. (1) e2e C1: the
  UI check's browser sees the app as a secure context on the Docker path too (Chromium treats the BASE_URL origin
  as secure), and the run stops at once naming the origin when a page reports isSecureContext false (adds F3-2.4,
  A11Y-1). (2) testing C10: for a node with screens, g4 runs `npm run e2e -- --ignore-snapshots`; a gate takes no
  shots and writes no snapshot; baselines only at QA; an empty E2E_SHOTS shoots none (adds F3-3.3, A11Y-1).
- 2026-11-18, F3 findings 4 and 6 and the F3/2 mechanism. David: "yes to all", on one screen. (1) e2e C1: the Docker
  path forwards 127.0.0.1:<port> in the container to the app on the host, so the browser is on loopback (the
  Chromium switch has no effect in the image). (2) api-contract C3.5: a refused sign-in (unknown email, wrong
  password, deactivated) answers detail "Email or password not recognised", the signed screen's words. (2b)
  web-architecture C7: a sign-in 401 shows those words and the screen's line, with no traceId. (3) e2e C1 check 4: a
  component inside a sideways-scrolling frame (k-data-table at 390) is checked inside that frame after scrolling it
  into view; the page itself still may not scroll sideways (changes F3-6.1, F3-6.2, USER-3 admin-users at 390).
- 2026-11-18, F3 findings 8 to 11 (review 1) and David's change request. David, on the change request: "admin cannot
  deactivate or demote themselves they can to another admin". David, on the one screen: "yes to all". (1) api-contract
  C8.3: PUT /api/resources/{id} takes {name, location, description, seats, features, plate}, no type (a type is a
  400); POST lists its body (F3/8). (2) api-contract C8.2: an admin's own deactivation is 422 USER-3 and an admin's own
  change from Admin to Member is 422 USER-1; other self-edits stay 200, and an admin may deactivate or demote another
  admin (adds F3-9.1 to F3-9.6, USER-3, USER-1). (3) api-contract C2.8: every problem title and detail a signed screen,
  a variant or a web mock shows is pinned in one table and sent word for word; web-architecture C7: a 403 on a
  screen's own read shows the title "You don't have access to this." and that screen's signed line (changes F3-10.6,
  USER-2); e2e C1 check 7: parity compares each signed message line exactly (F3/10). (4) The admin-resource retire
  region shows its error alert when the future-bookings read fails, takes counts from the API, and keeps "Retire
  <name>" reachable after a failed read, with a confirm line that gives no count (adds F3-11.3, RES-2).
- 2026-11-18 · F10 · David: "approve" · Skeleton live: CI green on main and F2 released to Render + Neon, finishing F2's unproven live acceptance lines.
- 2026-11-19 · F10 · David: "yes" · Postman sign-in (F10/2): e2e C3 describes the collection's one sign-in path (per-role token cache, disabled X-Sign-In-As pin, no stored refusal, one Retry-After retry then signInBlockedUntil); a repository check pins its variables and pins (changes F10-2.4, HAND-2).
- 2026-11-19 · F10 · David: "the database says neondb, use that" · Neon database is neondb (deployment C17). David: "and yes agree" · e2e C4 job sets up Node and installs the web packages (F10/1).
- 2026-11-19 · F11 · David: "approve" · App shell node before F5 (finding F4/6): skip link, header, nav by role with aria-current, name · role, Sign out, the one main landmark; design-system C7 names F11 as its builder; no new rule.
- 2026-11-19 · bug2/1 · David: "a" · Harness finding: /feature g4 runs the full UiCheck suite and FAIL-1 copies a failed run's output before anything else (harness e2e-g4-evidence, cap raised for it, then "yes"); criterion bug2-1.1 adds that each UiCheck run keeps its reports, error contexts, traces and API log in its own folder; bug2-1.2 (a trace-tool check) dropped, one occurrence.
- 2026-11-19 · bug2/2 · David: "proceed with reocmmendations" · Criteria bug2-2.1/2.2 change the e2e C4 CI evidence check: CiWorkflowTests requires the e2e job to upload artifacts/e2e-runs (where scripts/e2e.mjs writes each run's test-results/ and HTML report), not Playwright's old default folders; e2e C4 unchanged.
- 2026-11-20 · F11/2 · David: "Yes, add it (Recommended)" · Criterion F11-2.2 adds to USER-2: every e2e run writes probe.log in its run folder, one timed line per sign-in and API request, so a stall names its layer (also answers bug2/5 criterion 5.2).
- 2026-11-20 · F11/1 · David: "Keep 'L4, 8 seats' (Recommended)" · Book's page header shows the API's location text ("L4, 8 seats"); the signed page's "L4" came from the seed and is a known difference, not a defect.
- 2026-11-20 · bug2/5 · David: "Yes, answered by F11/2 (Recommended)" · bug2/5 criteria 5.1 and 5.2 are answered by F11-2.1 and F11-2.2; bug2/5 closes when F11/2 is fixed.
- 2026-11-20 · F5 · David: "Amend C4 to 409 (Recommended)" · api-contract C4: approving or rejecting a booking that is not pending (CON-9) and retiring a catering item already retired (RES-4) are 409 state conflicts, like BOOK-4 and RES-2; CON-9 leaves the 422 row.
- 2026-11-20 · F5 · David: "Yes" · SPEC FIX: api-contract C2.8 pins the F5 problem words (CON-1..6, CON-8, RES-4, 409 CON-9 and RES-4); CON-4 says "ends outside it"; one violation keeps its own detail; overflow's BOOK-2 line is dropped; C8.5 adds the type-level preview and rules routes; C8.3 makes a catering retirement's reason optional.
- 2026-11-20 · F5/4 · David: "Yes" · SPEC FIX: api-contract C8.5's type-rules route takes an optional slot (`start`, `end`); with one, the CON-4 item carries `outside`, `opens` and `closes` from the domain's own check, and Find's out-of-hours line shows only on `outside: true` (web-architecture C4.3).
- 2026-11-20 · F5/4 · David: "Yes approve" · RULE CHANGE CON-4: criteria F5-4.1–4.4 add the type-rules slot verdict (closed day, BST, midnight close, cross-midnight); F5-4.6–4.7 change Find to show out-of-hours only on the API's `outside: true`.
- 2026-11-21 · F5/6 · David: "Yes" · SPEC FIX: data-model C8 says a Constraint audit entry's `entity_id` is the `constraints.id` of the (scope, kind) row, adds `audit_entries.resource_type_code` (set on a type-default entry), and Services makes the row ids and the one now; C6 lets a PUT delete a removed kind's row.
- 2026-11-21 · F5/6 · David: "Yes approve" · RULE CHANGE AUDIT-1: criteria F5-6.1 and 6.3 add the type-default entry naming its row (entity_id the constraints.id) and its type (resource_type_code); F5-6.4 changes a resource's own constraint entry to carry the row id, with resource_id the resource.
- 2026-11-21 · F6/1 · David: "Yes approve" · RULE CHANGE DATA-2 and AUDIT-2: criteria F6-1.1–1.3 add the seed's catering orders (seed.json `bookings[].catering`) and its whole activity log (969 entries, newest first, Ui, Assistant and System channels) on a fresh database; F6-1.4 tightens the activity parity states.
- 2026-11-21 · F6/7 · David: "procced with recomendations" · SPEC FIX: api-contract C8.4 sets smallerAlternative when `attendees ÷ seats < 0.5`, as data-model C9 step 5; at exactly half it is null (the rule row's "leaves most seats empty"). The signed find nudge screen's Hampstead 2 / 4 line will not show when that state is built.
- 2026-11-21 · F7 · David: "Yes" · SPEC FIX: assistant C5.2 proposal summaries write the date as dd/mm/yyyy per UX-1 and the signed screens ("Room 3 · 20/11/2026 14:00–15:00 · 6 people · catering: sandwiches ×6"), not "Thu 20 Nov".
- 2026-11-21 · F8 · David: "Yes, as proposed (Recommended)" · SPEC FIX: api-contract C8.6 decides BOOK-7 and BOOK-8. Check-in (owner, room, Confirmed) is open from 15 min before to 15 min after start, 409 BOOK-7 twice, 422 BOOK-7 outside the window, a car or not Confirmed; a once-a-minute hosted job releases unchecked Confirmed room bookings 15 min after start (status Released, slot freed, catering cancelled, one booking.released entry, channel System; cars never); Booking gains releasedAt beside checkedInAt (the signed "Released 10:30" line; added by Claude to serve the signed screens, named to David). The .ics invite: one VEVENT per C8.6.2, Block 404, another member's 403 BOOK-4.
- 2026-11-21 · F8 · David: "Only bookings still running (Recommended)" · SPEC FIX: api-contract C8.6.1.3 releases only a Confirmed unchecked room booking that is still running (start + 15 min < now < end, strict), so an ended booking is never released (seed and live history keep their rows) and a check-in at exactly start + 15 min wins; the job never runs at host start-up. Raised by the F8 api-tester (711 seeded past bookings would have been released).
- 2026-11-22 · F8 · David: "Yes, as proposed (Recommended)" · SPEC FIX: api-contract C2.8 gains the check-in rows (409 BOOK-7 twice, 422 BOOK-7 too early, too late, a car, not Confirmed; 403 BOOK-4 another user's check-in), and the 403 BOOK-4 {verb} list adds "download the invite for". Claude added one detail beyond the preview: a Block on check-in uses the not-Confirmed row with "a block" as {status}. Raised by the F8 web-tester.
- 2026-11-22 · F8 · David: "Data decides (Recommended)" · SCREEN RULING: my-bookings check-in shows on every row that qualifies (owner, Confirmed room booking, inside the window) in every state, the signed cancelled state included; booking calendar-invite shows on every loaded Booking page except a Block, cancelled, released, loading, error and forbidden. The baselines this changes need a baseline: ruling at QA.
- 2026-11-22 · F9 · David: "yes" · RULE CHANGE HAND-3: the walkthrough becomes a full per-user-flow product demo film from real browser captures, replacing the single voiced screen recording and absorbing HAND-5; built in its own git-ignored motion/ project ("here and git ignored"; "we will create our own motion tooling for this project … as its a product demo"); one full film, music bed, one flow on a phone screen, eight chapters, ElevenLabs cap 10,000 credits.
- 2026-11-22 · bug3 · David: "Yes proceed agree" · SPEC FIX: assistant C2 find_resources returns {ref, id, name, type, seats, location, features} (ref = R1…, valid for this conversation) and propose_booking takes resource (a ref or the id, resolved by the toolbox), so the model never copies a 36-character id and can answer which rooms have a screen.
- 2026-11-22 · bug3 · David: "Cards under replies; signed states unchanged (Recommended)" · SCREEN RULING assistant: each proposal card sits directly after the reply that made it, inside the chat log, keeping its data-region="proposal" wrapper; every signed state keeps its one proposal and its baseline.
- 2026-11-22 · bug3 · David: "\"Resource: Board Room\" (Recommended)" · SIGNED WORDS activity: when entityId is a resource, the filter chip reads "Resource: <resource name>" (e.g. "Resource: Board Room"), in the User and Channel chips' style.
- 2026-11-22 · bug3 · David: "Panel = window minus bar (Recommended)" · DESIGN RULING finding bug3/3: at 48rem and wider the assistant panel is the viewport height minus the header bar, so its foot (Send message) is always in view; the bar stays edge to edge. The changed assistant shots go to David to re-sign inside bug3 (design-system C12).
- 2026-11-22 · bug3 · David: "No age limit, owner only (Recommended)" · SPEC FIX finding bug3/7: the bug3 acceptance drops "released or open in the last day"; the my-bookings check-in region lists the caller's own bookings with no age limit, as the signed released state shows.
- 2026-11-22 · F9 · David: "Yes, drop the music bed (Recommended)" · RULE CHANGE HAND-3: the film has no music bed (after "Skip music", when Wikimedia refused the CC0 download with HTTP 429); voice and captions only.
