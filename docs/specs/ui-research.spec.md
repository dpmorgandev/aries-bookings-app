---
spec: ui-research
status: decided
written: 2026-11-17
depends-on: [harness, data-model, api-contract, design-system, screens, traceability, branching]
rules: [USER-1, USER-2, USER-3, RES-1, RES-2, RES-3, RES-4, RES-5, CON-1, CON-2, CON-3, CON-4, CON-5, CON-6, CON-7, CON-8, CON-9, CON-10, CON-11, BOOK-1, BOOK-2, BOOK-3, BOOK-4, BOOK-5, BOOK-6, BOOK-7, BOOK-8, BOOK-9, BOOK-10, UTIL-1, UTIL-2, UTIL-3, UTIL-4, AGENT-1, AGENT-2, AGENT-3, AGENT-4, AGENT-5, AGENT-6, AGENT-7, AUDIT-1, AUDIT-2, AUDIT-3, AUDIT-4, API-2, API-4, UX-1, UX-2, A11Y-1]
---

# ui-research.spec.md

The first three stages of F1 design, and the order of the whole stage. It produces cited research, the
catalogues (flows, screens, components, page directions), five directions each mocked on one screen, and
David's pick. It ends at gate **D2**. design-system (stage 4, gate D3) and screens (stage 5, gate D4) start
from what D1 and D2 sign.

## Dependencies

- `requirements.md`: every ID in §2 and §3, D2 (catering as an add-on), D3 (demo picker), UX-1 (dd/mm/yyyy,
  24-hour), UX-2 (busy writes), OUT-5 (no drag-to-book timeline), §7's last ruling (the design order).
- ASSUMES (harness): the agents `researcher` (WebSearch and WebFetch; writes only `docs/design/research/**`),
  `creative-director` (writes only `docs/design/directions.json`), `designer` (mockups, kit, screens) and
  `reviewer`, which in F1 runs the `design-review` skill (words, facts, states, coverage; never taste) and
  returns its verdict for the main session to save. The skills `interface-craft` (designer) and
  `creative-direction` (creative-director) hold the methods this spec names; harness lists them.
- ASSUMES (harness): the main session runs F1 through one design skill whose steps follow C1's order and stop at
  gates D1–D4.
- ASSUMES (branching): F1 is one node, worked on `feature/F1` in its own worktree, merged to `main` after D4.
- ASSUMES (data-model): the DATA-2 seed (user names, rooms, cars, catering items, past bookings) is in its
  contract. Mockups use those exact names and numbers, through screens' fixture (C4 there).
- ASSUMES (api-contract): it is confirmed after F1 against the signed screens, by reading the `shows` and
  `actions` fields of `docs/design/screens.json` (C6). This spec names data, not routes.
- ASSUMES (design-system): it builds the kit from the direction picked at D2 and from `components.md`.
- ASSUMES (screens): it owns `fixture.mjs`, the fixture, `shots.mjs`, the screens waves and the review page, and
  re-runs this spec's check at its own gate.
- ASSUMES (traceability): the requirements matrix reads `screens.json` for its "screen" column.

## Research

Fetched 2026-11-17. These seed the research files (C2) under the new IDs shown.

**Booking products (seed for CP).**
- **CP-1 Skedda features** (skedda.com/features). Rules are a fixed, named set: booking "conditions",
  "permissions", booking windows that "limit how far in advance users can book", "quotas", "buffer time" to
  "set gaps between two successive bookings", and "booking requests" for approval. Views: Day, Month, List,
  Grid, Map. CON-3, CON-6, CON-7, CON-8, CON-9 almost one for one: a typed set, not a rules engine. The page
  doesn't show rules to the booker before they submit; CON-10 does.
- **CP-2 Skedda activity feed** (support.skedda.com, "The activity feed"). "A detailed log of booking activity -
  new, cancelled, updated, charged, and check-in events", filtered by time range, type and search, CSV export,
  admins only. Bookings only; AUDIT-1 also covers users, resources, constraints and blocks, with why and channel.
- **CP-3 Robin room scheduling** (robinpowered.com/room-scheduling). "Space matching" by need, "prevents double
  bookings", "abandoned meeting protection" where "rooms nobody checks into are released" (BOOK-7),
  "repurpose underutilized rooms" (UTIL-3, UTIL-4). No clash workflow is described.
- **CP-4 Outlook Room Finder** (support.microsoft.com, "Use the Scheduling Assistant and Room Finder"). Pick a
  building, then filter by type, capacity, floor, features (RES-3). Busy is dark blue, tentative a "light blue
  hashed block", outside hours light grey: state carried by pattern as well as colour.
- **CP-5 Google Calendar, autoreplace declined rooms** (knowledge.workspace.google.com). A replacement must be
  "in the same building", "with the same equipment" and "of a reasonable size"; an "unreasonably large" room
  isn't used. BOOK-9's criteria and UTIL-4's "fits, not oversized". Google replaces silently; ours offers.
- **CP-6 Google room insights** (knowledge.workspace.google.com, "Track room and resource use"). "Booking and
  occupancy rates", "under-utilized or over-utilized", "most popular rooms". Capacity is a filter, not a metric:
  UTIL-4's attendees ÷ seats is a differentiator for the README (HAND-4).

**Practice and accessibility (seed for PA).**
- **PA-1 GOV.UK error summary** (design-system.service.gov.uk). Top of `main`, takes focus, each error links to
  its field, wording matches the inline message, shown even for one error, title prefixed "Error: " (BOOK-3).
- **PA-2 WCAG 2.2 SC 3.3.3 Error Suggestion** (w3.org). When a correction is known, offer it: BOOK-9's
  alternatives and the nudge.
- **PA-3 WCAG 2.2 SC 2.5.8 Target Size** (w3.org). At least 24×24 CSS px, or spaced: slot chips at 390.
- **PA-4 NN/g date input** (nngroup.com/articles/date-input). Pickers suit dates "within less than a year";
  still "allow users to type"; grey out unavailable dates and "block illogical choices" (BOOK-2, CON-3, CON-4).
- **PA-5 MDN `role="log"`**. "Examples include chat logs"; implicit `aria-live="polite"`.

**From uInsure** (its ui-research, design-system and screens specs, in words).
- Coverage belongs at stage 1: its first catalogue left out half the brief, because nothing checked that every
  requirement reached a screen. A script closes that here (C9).
- Its mood sentence named the previous winning direction and biased the next round. Research files carry no
  direction names; directions cite research, not the reverse.
- No LLM taste judge; David's eye on rendered screenshots is the gate. `design-review` checks words, facts,
  states and coverage only.
- Its three-territory round cost a validator for divergence; here `check.mjs` checks the two fields that must
  differ (layout archetype, tone) and David judges the rest by eye.

**Changes on 2026-11-17 (round 2).**
- David, 2026-11-17: the design order is "mockups for the directions of one we choose then the
  stylesheets/primitives then all the screens" (C1).
- David, 2026-11-17: three directions, each mocked on `book` and `admin-utilisation` at 1440 and 390 (old OQ1
  closed; C11–C13). Amended at D1 (David, 2026-11-17 17:05, "Drop the 2 screen and different views 1 screen is
  enough for direction and let's make 5 directions"): five directions, each mocked on `book` (clash) at 1440 only.
- David, 2026-11-17: a research morning with four parallel researchers and one design review (C2, C3); the
  catalogues are written by the main session and gain `page-directions.md` and a derived `components.md` (C7, C8).
- David, 2026-11-17 (UX-1): dd/mm/yyyy entry and 24-hour times are research scope (C2) and catalogue states (C6).

## Options

**O1. Who writes the catalogues.** Ruled (David, 2026-11-17): the main session, from the checked research; the
check script and David judge them. The researchers never design, so they can't write them.

**O2. The direction step.** Ruled (David, 2026-11-17): five directions, each mocked on the one canary screen (`book`,
clash) at 1440 (amended at D1 from three directions on two screens at two widths).

**O3. Where the screen data list lives.** (a) In `screens.json`, per region (`shows`, `actions`), so
api-contract confirms against one file. (b) A separate data inventory. → (a).

## Recommendation

O3 (a). O1 and O2 are ruled.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

O1 and O2 ruled by David, 2026-11-17 (above). O3 pending.

## Contract

**C1. The F1 stage order and budget.** F1 runs beside F2. Stages run in this order; no stage's parallel
dispatches start until the main session has looked at the previous gate's screenshots (look before fanning out).

| # | Stage | Who (at once) | Writes | Ends at |
|---|---|---|---|---|
| 1 | Research (morning) | `researcher` ×4 (4); then `reviewer` running `design-review` once over the four files | `docs/design/research/*.md` (C2) | review passes (C3) |
| 1b | In the same hours | main session | `check.mjs`, `shots.mjs`; screens' `fixture.mjs` and fixture | — |
| 2 | Catalogues | main session | `flows.md`, `screens.json`, `components.md`, `page-directions.md` | **gate D1** (C10) |
| 3 | Directions with mockups | `creative-director` ×1; then `designer` ×3 (3), one per direction; then `reviewer` (`design-review`) once | `directions.json`, `mockups/**` | **gate D2** (C13) |
| 4 | Kit | `designer` ×1 (tokens), then ×3 (batches) | design-system C1 | **gate D3** (design-system C12) |
| 5 | Screens | `designer` 4–6 per wave; `reviewer` (`design-review`) once per wave | screens C2 | **gate D4** (screens C7) |
| 6 | API map | main session, then David | screens C8 | David rules the mismatches |

Budget (caps include retries; a retry is fed the script or review output):

| Stage | Dispatches | Wall (h) | David |
|---|---|---|---|
| 1 Research + 1b scripts and fixture | 4 + 1 review (+2) = 7 | 2.0 | — |
| 2 Catalogues and check | — | 1.5 | D1: 20 min |
| 3 Directions and 5 mockups | 1 + 5 + 1 review (+1 +5) = 13 | 2.0 | D2: 20 min |
| 4 Kit (design-system C13) | 4 (+3) = 7 | 2.5 | D3: 20 min |
| 5 Screens (screens C11) | 13–14 + 3 reviews (+8) = 25 | 4.5 | — |
| D4 and 6 API map | — | 1.5 | D4: 30 min; map: 15 min |
| **F1 total** | **cap 48** | **about 14 h (likely 12–18)** | **about 1 h 45 min** |

- That is 17 dispatches and about 40 minutes of David's time more than the single-direction plan (31 dispatches;
  David about 65 min, with D1 unbudgeted), for the research morning, the six direction mockups and gate D3. Wall time stays near it (was about 15 h), because
  scripts now overlap the dispatches instead of running first.
- F1 is on the critical path: F3 waits for the API map. B8 pings David when a stage passes its row; nothing stops.

**C2. Research files** (`docs/design/research/`, one `researcher` each, in parallel).

| File | IDs | Scope |
|---|---|---|
| `competitors.md` | `CP-<n>` | 4–6 booking products, e.g. Robin, Envoy, Skedda, Microsoft Places, Google Workspace room booking, one fleet or car-pool booker. Per product: its screens, key flows, booking-form fields, how availability is shown, admin dashboards, any AI assistant, visual style, strengths and weaknesses |
| `component-inventory.md` | `CI-<n>` | screen by screen across those products: availability grid or timeline, resource card, booking form, add-on picker, clash and hold states, utilisation chart, activity log, chat panel; each entry cites the `CP` entries it compares |
| `patterns-accessibility.md` | `PA-<n>` | date and time pickers incl. typed dd/mm/yyyy entry and 24-hour times (UX-1), dense tables, charts drawn from observed values, assistant conventions (propose → confirm, cite sources, undo), busy and loading states (UX-2), WCAG 2.2 AA |
| `data-states.md` | `DT-<n>` | the data shapes each screen shows and every domain state: clash, violation, pending, cancelled, released, out-of-hours, block, retired, deactivated, no key, assistant misunderstood, overflow. Sources are requirement IDs and data-model's contract, not the web |

- **Entry format.** `### <ID> <title>`, ID matching `^(CP|CI|PA|DT)-\d+$`, unique within its file. Then lines
  `Source:` (URL, or a requirement ID / spec contract item for `DT`), `Fetched:` (date; `DT` omits it), `Seen:`
  (quoted observations), and `→` one implication naming requirement IDs.
- The seeds in Research are copied in first (CP-1…6, PA-1…5); each file adds what its scope still lacks.
- A fact not seen on a fetched page is marked `search-only` or `NEEDS CLARIFICATION`, never stated. No
  direction, style or palette is proposed in a research file.

**C3. The research review.** One `reviewer` dispatch running `design-review` over the four files: every scope
row in C2 covered; every entry has a source, a date where required, a quote and an implication; no invented
fact; no direction named. The main session saves the verdict to `docs/design/reviews/research.md`. A failing file
goes back to its researcher once.

**C4. Flows** (`docs/design/flows.md`). One task per flow: `## FL-<n> <title>`, then lines `Who:`, `Goal:`
(one sentence), `Rules:` (IDs), `Screens:` (the chain, `find → book → booking`), then numbered steps including
the failure branches. It ends with `## Coverage`, a table `| Rule | Flows |` over every requirement ID in C9.1.
The minimum set (the main session may add, never drop):

| ID | Who | Flow | Rules |
|---|---|---|---|
| FL-1 | Any | Sign in with the demo picker; wrong password; deactivated account; 403 on an admin page | USER-2, USER-3 |
| FL-2 | Member | Find a room by need and time, see its rules, book it | RES-3, CON-10, BOOK-2, BOOK-3, CON-1..5, UX-1, UX-2 |
| FL-3 | Member | Double booking refused: the clash named, alternatives offered, one click books one; the alternative is taken meanwhile | BOOK-1, BOOK-9 |
| FL-4 | Member | Several rules broken at once: all listed, each with its fix; a nearby slot offered | BOOK-3, BOOK-9, API-2 |
| FL-5 | Member | Right-size nudge: 2 people in a 12-seat room, a smaller free room suggested, accept or ignore | UTIL-4 |
| FL-6 | Member | Add catering to a room booking; too late (notice) or too many (seats) | RES-4, CON-2, CON-5 |
| FL-7 | Member | Book a car: driver flag, turnaround buffer, quota reached | CON-6, CON-7, CON-8 |
| FL-8 | Member | My bookings: change (re-checked), cancel, cancel twice, check in, released, download .ics, see pending | BOOK-4..8, CON-9 |
| FL-9 | Member | Assistant books: a request, a proposal highlighted in the normal UI, confirm; a refusal by rule ID; misunderstood; no key | AGENT-1..4, AGENT-6 |
| FL-10 | Member | Assistant moves or cancels a booking, confirming first | AGENT-7, AGENT-3 |
| FL-11 | Admin | Add a user (duplicate email 409), set the driver flag, deactivate | USER-1, USER-3, CON-6 |
| FL-12 | Admin | Add and edit a resource; retire it, seeing its future bookings to cancel or keep | RES-1, RES-2 |
| FL-13 | Admin | Set constraints on a resource or type; tighten one and see the bookings it would break | CON-1..9, CON-11 |
| FL-14 | Admin | Block a resource for maintenance, with a reason; clashing bookings listed first, then cancelled with the block's reason on confirm | RES-5 |
| FL-15 | Admin | Manage catering menu items | RES-4 |
| FL-16 | Admin | Usage history: filter bookings incl. cancelled with who and why; cancel any with a reason; approve or reject pending | UTIL-2, BOOK-4, CON-9, API-4 |
| FL-17 | Admin | Utilisation: booked ÷ available, seats used, most and least used, peak hours; ask the assistant the same | UTIL-1, UTIL-3, UTIL-4, AGENT-5 |
| FL-18 | Admin | Activity history: filter, open an entry (before → after, why, channel, the message that caused it) | AUDIT-1, AUDIT-2, AUDIT-4 |
| FL-19 | Admin, Member | Ask the assistant about activity; it cites entries and opens the filtered page; a member gets only their own | AUDIT-3, AUDIT-2 |
| FL-20 | Admin | Book on behalf of someone; their rules apply | BOOK-10 |

Each flow's group (member, admin or assistant) is its `Who:` and whether it uses the assistant; screens' waves
follow these groups.

**C5. Screens, minimum set** (the main session may split or add; dropping one needs David at D1):

| id | Route | Roles | Carries |
|---|---|---|---|
| `sign-in` | `/sign-in` | any | USER-2 demo picker, USER-3 |
| `find` | `/find` | both | RES-3 search, results free and allowed, CON-10 per result, AGENT-4 highlight, UX-1 date and time entry |
| `book` | `/book` | both | the booking form: rules panel CON-10, BOOK-2/3, violation list, clash + alternatives BOOK-1/9, nudge UTIL-4, catering RES-4, book-for BOOK-10, UX-2 busy submit |
| `my-bookings` | `/bookings` | both | BOOK-6, BOOK-4, BOOK-7, CON-9 pending badge |
| `booking` | `/bookings/:id` | both | BOOK-5 change, BOOK-8 .ics, catering, link to its history (AUDIT-2), AGENT-4 opened card |
| `assistant` | panel, no route | both | AGENT-1..7, AUDIT-3, AUDIT-4 |
| `activity` | `/activity` | both | AUDIT-1/2/4; members see their own only |
| `admin-resources` | `/admin/resources` | Admin | RES-1, catering items RES-4 |
| `admin-resource` | `/admin/resources/:id` | Admin | RES-1/2, CON-1..9, CON-11, RES-5, UTIL-1 summary, history link |
| `admin-users` | `/admin/users` | Admin | USER-1, USER-3, CON-6 flag |
| `admin-bookings` | `/admin/bookings` | Admin | UTIL-2, BOOK-4 admin cancel, CON-9 approvals, API-4 |
| `admin-utilisation` | `/admin/utilisation` | Admin | UTIL-1, UTIL-3, UTIL-4 |
| `not-found` | `/**` | any | 404 and 403 states |

The assistant is a side panel at 1440 and a full-screen sheet at 390, opened from the app shell on every screen.
Availability is read-only free/busy; drag-to-book is out (OUT-5). `book` is the canary screen (C12).

**C6. `docs/design/screens.json` schema.**

```json
{
  "version": 1,
  "primaryNav": { "Member": ["find", "my-bookings", "activity"],
                  "Admin": ["find", "my-bookings", "admin-bookings", "admin-resources",
                            "admin-users", "admin-utilisation", "activity"] },
  "screens": [{
    "id": "book", "title": "Book", "route": "/book", "roles": ["Member", "Admin"],
    "flows": ["FL-2", "FL-3"], "group": "member",
    "states": ["ready", "busy", "violation", "clash", "nudge", "success", "loading", "empty", "error", "overflow"],
    "data": ["seed.resources", "seed.constraints", "variants/clash-409", "variants/violations-422"],
    "components": ["…the union of its regions' components"],
    "requirements": ["…the union of its regions' req"],
    "regions": [{
      "id": "clash-panel", "req": ["BOOK-1", "BOOK-9"], "could": false,
      "components": ["clash-panel", "alternative-card"],
      "states": ["clash"],
      "shows": ["clash.resourceName", "clash.start", "clash.end", "alternatives[].resourceName",
                "alternatives[].start", "alternatives[].end", "alternatives[].seats"],
      "actions": ["book an alternative (one click)"]
    }]
  }],
  "notOnScreens": [{ "id": "DATA-1", "reason": "storage, no UI", "verifiedBy": "Api.Tests on real Postgres" }]
}
```

- **Regions are in reading order**; screens' pages and parity keep that order.
- **`group`** is `member`, `admin` or `assistant`: the wave the screen is drawn in (screens C1).
- **`data`** names the fixture sources the screen reads (`seed.<table>`, `derived.<figure>`, `variants/<name>`).
- **States vocabulary.** Every screen draws every state it lists (David, 2026-11-17: every screen × every state).
  `ready` (populated), `loading` (a read in flight), `empty`, `error` (a read failed), `overflow` (long names,
  many rows, many violations), `busy` (a write in flight: its control disabled and busy, UX-2), `violation` (422,
  all violations), `clash` (409 with alternatives), `nudge`, `success`, `confirm` (a dialog open), `preview`
  (CON-11, RES-2, RES-5 impact list), `pending`, `cancelled`, `released` (BOOK-7), `out-of-hours` (CON-4),
  `forbidden`, `deactivated`, `no-key`, `thinking`, `proposal`, `answer`, `misunderstood` (the assistant asks
  again), `member-own`, `invalid` (400: a field's shape is wrong; the field and the error summary say how to fix
  it), `already-cancelled` (409 BOOK-4: the booking was cancelled before, shown as an inline alert; F1/5), `reject` (CON-9:
  the rejection dialog open, its reason required; F1/6), `change` (AGENT-7: the assistant's proposal to move or
  cancel an existing booking, naming the booking and its old and new times; F1/8). A new
  state is added here first, with a one-line meaning.
- **`could: true`** marks a region carrying only COULD IDs (BOOK-7, BOOK-8, BOOK-10, CON-9, CON-11, AGENT-7). If
  the cut order removes a feature, its region is deleted and its IDs move to `notOnScreens` with reason
  `cut (requirements §4 cut order)`; no other region changes.
- **`shows`** names data as `entity.field`; **`actions`** names what a click does. api-contract confirms these.
- **`notOnScreens`, the starting list:** API-1 (route shape; OpenAPI test), API-3 (strict input; Api.Tests), API-5
  (idempotency; Api.Tests), DATA-1 (storage; Api.Tests on Postgres), DATA-2 (seed; a seed test, and every mockup
  uses it), UX-3 (session cache; web unit tests), HAND-1..5 (handover; the F9 checklist), A11Y-1 (WCAG 2.2 AA
  across every screen; the kit and screens audits and the UI check's axe pass). API-2 stays on screens:
  each violation shows its rule ID as a chip. API-4 stays: pagination on history lists. UX-1 and UX-2 stay: the
  date and time fields and every `busy` state.

**C7. Components** (`docs/design/components.md`), derived from `screens.json`. Three sections, `## Primitives`,
`## Patterns`, `## Layouts`, each one table:

| Component | States | Seed | Uses | Screens |
|---|---|---|---|---|
| `date-field` | default, focus, invalid, disabled, open | CI-3, PA-4 | 4 | find, book, admin-resource, admin-bookings |

- **Component** is the id design-system uses for `k-<id>`. **States** are the component's own states.
  **Seed** names the research entries it is grounded in (`CI`, `PA`, `CP`), or `new: <reason>`.
- **Uses** (count of regions naming it) and **Screens** are recomputed by `check.mjs --write`; a hand edit that
  disagrees fails the check.
- The minimum roster. Primitives: `button` (default, hover, focus, disabled, busy), `text-field`,
  `number-field`, `select`, `checkbox`, `textarea` (each: default, focus, invalid, disabled), `date-field`
  (UX-1: typed dd/mm/yyyy and a calendar, whatever the browser locale; past and beyond-horizon disabled),
  `time-field` (UX-1: 24-hour, 15-minute steps, BOOK-2), `status-tag` (Confirmed, Pending, Cancelled, Released,
  Block, Retired, Deactivated; a word, never colour alone), `rule-chip`, `spinner`, `skeleton` (UX-2 reads), `link`.
  Patterns: `field`, `error-summary`, `violation-list`, `rules-preview`, `resource-card`, `availability-strip`,
  `clash-panel`, `alternative-card` (default, busy, booked, gone), `nudge`, `catering-addon`, `booking-card`
  (upcoming, past, cancelled, pending, released, block), `impact-list`, `confirm-dialog` (plain,
  reason-required, busy), `data-table`, `filter-bar`, `pagination`, `success-banner`, `empty-state`, `meter`,
  `ranking-list`, `hour-bars`, `activity-entry`, `demo-picker`, `chat-log`, `chat-message`, `proposal-card`
  (proposed, confirming, confirmed, declined, refused), `citation-list`. Layouts: `app-shell`, `page-header`,
  `form-with-aside`, `assistant-panel`.

**C8. Page directions** (`docs/design/page-directions.md`), one entry per screen, written with `screens.json`:
`## <screen id>`, then `Question:` (the one question the screen answers), `Regions:` (region ids in
`screens.json` order), `Signature:` (one static move drawn from the data), `Primary action:` (one),
`Excludes:` (at least two things the screen refuses). These are application-screen directions
(interface-craft), not a marketing story. Every direction in C11 lays out these regions; none adds a region.

**C9. The check.** `node .claude/scripts/design/check.mjs [--write]`, plain Node with no packages, exits 0 only if:
1. every ID matching `^\| (USER|RES|CON|BOOK|UTIL|AGENT|AUDIT|API|DATA|HAND|UX|A11Y)-\d+ \|` in `requirements.md` is
   on at least one region's `req` or in `notOnScreens`, not both, and no unknown ID is used;
2. each screen's `requirements` and `components` equal the unions of its regions';
3. every region state is in its screen's `states`, and every state is in the vocabulary (C6);
4. every screen is in some flow's `Screens:` chain, every flow names only existing screens, and `## Coverage`
   equals the rule → flows map computed from the `Rules:` lines;
5. `components.md` has exactly one row per component any region names, with Uses and Screens as computed
   (`--write` rewrites those two columns);
6. `page-directions.md` has one entry per screen, its `Regions:` equal to that screen's region order;
7. every research heading matches C2's ID format, IDs are unique, and every `Seed` and `citations` ID resolves;
8. `directions.json`, once present, holds exactly five directions that meet C11, with distinct
   `layoutArchetype` and `toneRegister`, and every `aaPairs` ratio recomputed from the hex values on the dark
   backgrounds (Q9);
9. every `notOnScreens` entry has a non-empty `reason` and `verifiedBy`;
10. any input file missing or empty fails.

It prints one table (check, pass or fail, the offending IDs). The main session runs it; OUT-* IDs are excluded.

**C10. Gate D1.** The main session reports one table: the check's lines, the count of flows, screens, states and
components, `notOnScreens` with reasons, and the research review verdict. David types **"sign off"** or names
changes. At sign-off the main session adds a dated `D1` line to `docs/design/signoff.md`, and research,
`flows.md`, `screens.json`, `components.md` and `page-directions.md` are frozen. A later change is a commit naming
the reason and the IDs changed, approved by David at the next gate, and the check re-runs.

**C11. Directions** (`docs/design/directions.json`), one `creative-director` dispatch running
`creative-direction`, after D1. It reads the research files, the signed catalogues and design-system C2's token
names. Concept before layout.

```json
{ "version": 1, "directions": [{
  "id": "dir-a", "name": "…",
  "governingIdea": "one sentence", "singleMindedProposition": "one sentence a member would repeat",
  "interfaceEmphasis": ["loudest-answer", "data-shape"],
  "excludes": ["…", "…", "…"],
  "layoutArchetype": "…", "toneRegister": "…", "signatureMove": "…", "world": "…",
  "derivedStyle": {
    "palette": { "--c-bg": "#…", "--c-text": "#…" },
    "aaPairs": [{ "fg": "--c-text", "bg": "--c-bg", "ratio": 12.6 }],
    "type": { "face": "Inter", "licence": "OFL-1.1", "tnum": true },
    "density": "compact | regular | airy" },
  "voiceSample": ["a button", "an error with its fix", "the assistant proposing"],
  "citations": ["CP-2", "CI-4", "PA-4", "DT-3"] }] }
```

- Exactly five directions; ids `dir-a`, `dir-b`, `dir-c`, `dir-d`, `dir-e`.
- `interfaceEmphasis` uses interface-craft's levers: `question`, `place`, `data-shape`, `loudest-answer`,
  `signature`, `states`, `primary-action`.
- `excludes` at least three; `citations` at least four, each a research ID (uncited is slop).
- `palette` sets every colour token of design-system C2 (dark only, Q9); `aaPairs` covers every pair in
  design-system C4 at its minimum, measured on the dark backgrounds.
- `layoutArchetype` and `toneRegister` differ across the five. The app gets a plain product name; no direction
  copies a vendor's look or branding.

**C12. Direction mockups.** Five `designer` dispatches in parallel, one per direction, each running
`interface-craft` with that direction and the C8 entry for the canary screen.

- Files: `docs/design/mockups/<direction id>/book.html` and one `mockup.css`. Static, no script, no external
  URL. Each page is shot at 1440: five mockups, five shots.
- `book` is drawn in its `clash` state (rules panel, the clash named, alternatives). Regions carry `data-region` and `data-req` as in `screens.json`.
- Every name and number comes from screens' fixture (`seed.json`, `derived.json`, `variants/clash-409.json`).
- `node .claude/scripts/design/shots.mjs --mockups` writes `docs/design/mockups/shots/<dir>-<screen>-<width>.png`
  and `docs/design/mockups/review.html`: one row per direction with its idea, proposition, excludes and its shot.
- Then one `reviewer` dispatch runs `design-review` over the directions and the five mockups (voice against the
  direction, every figure from the fixture, the clash state drawn as the variant says, every region present).
  The main session saves it to `docs/design/reviews/directions.md`; a failing mockup goes back once.

**C13. Gate D2.** The main session looks at every shot, then gives David the review page and the verdicts. David
picks one direction and may borrow named parts of another: `pick dir-b, borrow dir-a.signatureMove`. A borrow
names a direction field (`signatureMove`, `derivedStyle.palette`, `derivedStyle.type`, `derivedStyle.density`,
`voiceSample`) or one region's treatment in its mockup. The main session adds a dated `D2` line to `signoff.md` with the
pick, the borrows and David's words. If he picks none, one more round of five is written that excludes what he
rejected (outside C1's cap, his call). After D2 the mockups are reference, not contract; the picked direction's
mockup goes into the screens waves' preamble.

## Open questions

None. O3 (a) is the recommendation and is stated in C6.
