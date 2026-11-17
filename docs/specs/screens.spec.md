---
spec: screens
status: decided
written: 2026-11-17
depends-on: [ui-research, design-system, data-model, api-contract, web-architecture, testing, harness, planning, traceability, e2e]
rules: [USER-1, USER-2, USER-3, RES-1, RES-2, RES-3, RES-4, RES-5, CON-6, CON-9, CON-10, CON-11, BOOK-1, BOOK-2, BOOK-4, BOOK-5, BOOK-6, BOOK-7, BOOK-8, BOOK-9, BOOK-10, UTIL-1, UTIL-2, UTIL-3, UTIL-4, AGENT-1, AGENT-3, AGENT-4, AGENT-5, AGENT-6, AGENT-7, AUDIT-1, AUDIT-2, AUDIT-3, AUDIT-4, API-2, API-4, DATA-2, UX-1, UX-2, A11Y-1]
---

# screens.spec.md

Stage 5 of F1 (ui-research C1), after the kit is signed at D3. Every screen of the app is drawn before the API
exists. A screen is **static HTML** built only from the kit's markup, filled from a design fixture that matches the
seed, with every region tagged with its requirement IDs. Each screen is shown at 1440 and 390, in every state it
lists. Designers draw them in waves by flow group; scripts are the gate; David signs them at gate **D4**. After
that the signed screens do two jobs:
- they confirm the api-contract (which screen data comes from which response field);
- each has a `screen.json` that the Angular screens in F3+ are tested against, feature by feature.

## Dependencies

- **ui-research C6.** `docs/design/screens.json` is the manifest: per screen `id`, `route`, `roles`, `flows`,
  `group`, `states`, `data`, `components`; per region (in reading order) `id`, `req`, `could`, `components`,
  `states`, `shows`, `actions`. `notOnScreens` lists the IDs no region shows. Every screen draws every state it
  lists, `loading`, `empty`, `error` and `overflow` included (O1).
- **ui-research C5, C8.** The 13 screens (`sign-in`, `find`, `book`, `my-bookings`, `booking`, `assistant` (a
  panel), `activity`, `admin-resources`, `admin-resource`, `admin-users`, `admin-bookings`, `admin-utilisation`,
  `not-found`) and each one's entry in `docs/design/page-directions.md`.
- **ui-research C13.** The picked direction and the `D2` line in `docs/design/signoff.md`; its canary mockup
  (`book`) is reference for that screen, not contract. Their shots use this spec's
  `shots.mjs`.
- **design-system.** The kit CSS in `src/Aries.Bookings.Web/src/app/kit/`, the snippets in
  `docs/design/stylekit/components/<id>/<state>.html`, the `app-shell` and `assistant-panel` markup, the voice
  rules (its C9), `audit-kit.mjs`, and the `D3` line.
- **data-model C9, C10.** Entity and field names; the UTIL formulas and the right-size threshold
  (`attendees ÷ seats < 0.5`); the seed's named rows (Priya Shah (Admin), Sam Okafor, Maya Chen and the other
  Members, Lucy Evans (deactivated); Board Room, Thames, Kew, Hampstead, Focus Pods 1–2; Pool Cars 1–2 and the Van;
  the five catering items; the type-default constraints; Thames tomorrow 14:00–15:00; the Kew block "Refit: new
  screen"); the past-booking shape (8 weeks; pods about 70%, Board Room about 55% with 2–4 attendees, Hampstead
  about 10%; peaks 10:00–12:00 and 14:00–16:00; about 10% cancelled with reasons). The seed is C# with
  `new Random(20261123)`, so its generated rows can't be copied exactly (O2).
- **api-contract C8, C9.** The routes and field lists the confirm step checks. Only C8's route lists and C9's fields
  may change at the confirm step; C1–C7 may not without David. Agents read `docs/contracts/api-contract.md`.
- **harness.** ASSUMES (harness): `designer` writes `docs/design/**`; `reviewer` runs `design-review` and returns
  its verdict; scripts live in `.claude/scripts/design/`; every dispatch prompt is saved (B4).
- **e2e.** ASSUMES (e2e): per UI node the `web-tester` writes one Playwright parity spec per screen the node
  builds, reading that screen's `screen.json` (C10); e2e owns the spec's path, its runner, the ~6 journeys, and
  the pixel baselines taken from the built app (only the node's own screens, on Linux, a worker cap, built once per
  run; a changed baseline needs David's `baseline: <screen>` ruling).
- **planning.** ASSUMES (planning): each UI node in `build.dag.yaml` lists `screens` (screen ids) and
  `regions_in_scope` (region ids); a signed screen changes only through `/plan-feature` with `design: true` (C9).
- **web-architecture.** ASSUMES (web-architecture): feature components use Angular's view encapsulation for their
  own layout CSS, and no global class exists beyond the kit's.
- **traceability.** ASSUMES (traceability): the matrix's screen column reads `screens.json` regions and the signed
  SHA in `docs/design/signoff.md`.

## Research

- **uInsure's screens spec.** Static HTML styled only by a stylekit; every region carried `data-req`; an audit
  checked tags, states, markup against the stylekit, hygiene and render; a review page showed every screen × state
  × width × theme; David signed at G4; a parity audit held the built routes to the signed pages.
- **The same spec, amended after wave 2.** Loading, error and empty were drawn once, by the kit, which cut 112
  pages to 67. Here David has ruled every screen × every state (below): each screen's empty and error carry its
  own words and next step, and one dispatch draws all of a screen's states, so the cost is pages, not dispatches.
- **Lessons from earlier projects.** S1: parallel works when each agent writes only its own files and gets the kit
  pasted as bytes. S2: prose like "consult the kit" gave 86% drift. S3: one agent per screen; packing 12 screens
  into one dispatch thinned each. S6: signed screens are immutable. S7: parity must compare regions, not only
  component tags. S8: invented sample data is the failure to avoid.
- **The same spec, C5.** Comparing whole DOM trees failed on real data, so the audit compares component roots and
  the class vocabulary.
- **uInsure's screens Decision, SC1 (b).** A screen is the plan, not the build: it gives a UI slice a red step, and
  gives the reviewer something other than the code to judge against.
- **The uInsure study, §6.** A page passed every gate and David's sign-off and was still "boring, like a pdf". A
  check pass is not quality, so the main session looks at the pixels before each wave fans out.
- **David, 2026-11-17 (round 2).** "mockups for the directions of one we choose then the stylesheets/primitives then
  all the screens": the canary exemplars move to D2's direction mockups, the kit gets its own gate D3, and the
  screens are drawn in waves by flow group, 4–6 designers at once, one `design-review` per wave, every screen ×
  every state (C1, O1, O3).
- **David, 2026-11-17 (screens testable feature by feature).** Each signed screen gets `screen.json`; UI nodes list `screens` and
  `regions_in_scope`; the web-tester writes a parity spec per screen; redraws only via `/plan-feature` (C7, C9, C10).

## Options

**O1. State pages.** Ruled (David, 2026-11-17): a page for every state a screen lists, `loading`, `empty`, `error`
and `overflow` included.

**O2. The fixture's rows, given the seed is C# with a random history.**
- (a) Every named row in the fixture is data-model C10's row, exactly. The past-booking history is generated by
  `fixture.mjs` in C10's shape, from a fixed seed. Parity compares structure and named rows, not generated figures.
- (b) Change data-model so the seeder loads a committed `seed.json`, which is also the fixture. Then parity can
  compare every value.
- (c) The designer types sample values per screen.
- → (a). It keeps data-model and F2 as decided, and invents nothing. (b) is the upgrade, not taken now (Q16). (c) is S8's failure.

**O3. Look before fanning out.** Ruled (David, 2026-11-17): the direction mockups (D2) and the kit (D3) are seen
first; then waves by flow group, and no wave starts until the main session has looked at the last wave's shots.

## Recommendation

O2 (a). Waves of up to 6, one designer per screen, retries only for screens that fail the audit or the review.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

O1 and O3 ruled by David, 2026-11-17. O2 (a) decided by David, 2026-11-17 (Q16).

## Contract

### C1 The stage (F1 stage 5, after gate D3)

| Phase | Work | Who | At once |
|---|---|---|---|
| 0 Setup | `audit-screens.mjs` (written during stage 4), `check-api-map.mjs`; `fixture.mjs`, `shots.mjs` and the fixture already exist from stage 1b (ui-research C1) | main session | — |
| W1 Member | `sign-in`, `find`, `book`, `my-bookings`, `booking`, `not-found` | designer, one per screen | 6 |
| W2 Admin | `admin-resources`, `admin-resource`, `admin-users`, `admin-bookings`, `admin-utilisation`, `activity` | designer, one per screen | 6 |
| W3 Assistant | `assistant`: every state, drawn open over `find`, `booking`, `admin-utilisation` and `activity` as its flows say | designer ×1–2 (member states, admin states) | 2 |
| After each wave | `audit-screens.mjs --screens <wave> --shots`; then one `reviewer` running `design-review` over the wave; then the main session looks at every shot | scripts, reviewer, main session | — |
| Review | `audit-screens.mjs --shots` writes `docs/design/review.html` | main session | — |
| D4 | C7 | David | — |
| API map | C8 | main session, then David | — |

- The wave a screen joins is its `screens.json` `group`. A new screen joins its group's wave.
- A screen that fails the audit or the review is redrawn with that output as its feedback, up to 2 times. After
  that it goes to David at D4 with its failures listed. The stage carries on.
- The next wave starts only after the main session has looked at the last wave's shots and fixed or redrawn what
  is wrong. A pattern mistake found in a wave goes into the shared preamble before the next.

### C2 The artifact

- **Pages.** `docs/design/screens/<id>/<state>.html`, one per state in the screen's `states`. A page is responsive:
  the same file is shot at 1440 and at 390, dark theme only (Q9). The assistant's states (`thinking`, `proposal`, `answer`,
  `misunderstood`, `no-key`, `member-own`) are pages of `assistant`, drawn open over the page its flow names.
- **Links.** A page links only `../../../../src/Aries.Bookings.Web/src/app/kit/tokens.css` and `kit.css`. No
  `<script>`, no `<style>`, no `style=` attribute and no external URL.
- **Composition.** A page starts from the `app-shell` snippet with that role's nav (`primaryNav`). Every component
  instance is pasted from its snippet for that state; only the text and the repeated children change. Elements
  outside components use only `s-*` layout classes. A page in the `busy` state shows the write's control in its
  kit `busy` snippet (UX-2); `loading` uses `skeleton` in each loading region.
- **One shared preamble** per wave, `docs/design/screens/_preamble.md`: the `app-shell` snippets as bytes and a
  linked index of every other snippet (id · state · path under `docs/design/stylekit/components/`), which the
  designer reads and pastes byte for byte (C5 check 3 fails any root or `k-*` class that differs; F1/2: all snippets
  as bytes made each prompt ~320 KB, too large to dispatch), design-system C9's voice rules, the picked direction (with D2's borrows), the fixture rules (C4), the composition
  rules above, and what the main session's look at the last wave found.
- **Per-screen prompt** `docs/design/screens/<id>/prompt.md` (saved, B4): the preamble by reference, the screen's
  `screens.json` entry, its `page-directions.md` entry, its flows, the fixture slice it shows, and for `book` the
  picked direction's canary mockup. The designer runs `interface-craft`.
- **No second manifest** while drawing. `screen.json` is generated at D4 (C7), never hand-written.

### C3 Region tagging

- Each region is one element carrying `data-region="<region id>"` and `data-req="<its req, space separated>"`,
  exactly as in `screens.json`, in `screens.json` order. Every component root keeps its `data-comp`.
- On each state's page, the regions are exactly those whose `states` include that state.
- COULD regions (`could: true`) are drawn and tagged like any other. If the cut order removes one, it is deleted
  through C9, and its IDs move to `notOnScreens` (ui-research C6).

### C4 The design fixture (`docs/design/fixture/`, written in stage 1b)

- **`seed.json`** is written by `fixture.mjs` from data-model C10: every named user, resource, type-default and
  override constraint, catering item, and named future booking, with C10's names, seats, features, plates, flags
  and reasons; 8 past weeks of bookings in C10's shape from a fixed seed (20261123), each on the 15-minute grid and
  inside the resource's CON-4 window, about 10% cancelled with C10's reasons; the activity entries for every created
  and cancelled booking (channel `System` for seeded rows); and a few entries showing the channels: one `Ui`, one
  `Assistant` with its message (AUDIT-4), one on-behalf booking (BOOK-10).
- **Design "now"** is Mon 23/11/2026 10:00 Europe/London, `2026-11-23T10:00:00Z`. "Tomorrow" is Tue 24/11/2026.
- **`derived.json`** holds the figures, computed with data-model C9's formulas over the 4 weeks before "now":
  utilisation, seat utilisation, most and least used, peak hours by weekday × hour, the right-size nudge. CON-10
  lines are in the API's `text` form. Labelled "design estimate: the API is the truth".
- **`variants/<name>.json`** hold the non-ready states: `violations-422`, `clash-409` (Thames tomorrow 14:00–15:00
  with `alternatives[]`), `preview-con11`, `retire-res2`, `block-res5`, `proposal` (AGENT-3), `misunderstood`,
  `no-key` (AGENT-6), `overflow` (long names, 60 results, five violations). Each has api-contract C2's shape and
  refers only to seed rows. `fixture.mjs` checks a clash really overlaps a seed booking and each alternative is
  really free; the reviewer checks each violation really breaks that resource's seed constraint.
- **`fixture.mjs` fails if** an id reference doesn't resolve; two active bookings (Blocks included) on one resource
  overlap, counting CON-7 buffers; an instant is off the 15-minute grid; a named C10 row is missing or differs.
- **Display form (UX-1).** `fixture.mjs` also writes each date as dd/mm/yyyy and each time as 24-hour `HH:mm` in
  Europe/London; pages use only those forms.
- **Nothing on a screen is typed in by hand.** Every name, number, time, date and email comes from `seed.json`,
  `derived.json` or the cited variant, or is fixed UI copy.

### C5 The screens audit (`node .claude/scripts/design/audit-screens.mjs [--screens a,b] [--shots] [--sign]`)

It serves the repo root on localhost and renders every page in Chromium at 1440 and 390, in the dark theme only
(design-system O3, Q9); its contrast, axe and target checks are A11Y-1's for the screens. It **fails** on:

1. **Tags.** A `data-region` that isn't that screen's region; a region listed for that state missing from the
   page; regions out of `screens.json` order; a `data-req` that differs from the region's `req`.
2. **States.** A listed state with no page, or a page that isn't a listed state.
3. **Consistency.** A `data-comp` root whose tag and class list differ from that state's snippet; a `k-*` class the
   component's snippets don't use, or one outside any `data-comp`; a class that is neither `k-*` nor `s-*`; a
   component that isn't in the region's `components`.
4. **Hygiene.** A script, a style element or attribute, an external URL, or a literal colour.
5. **Render.** A console error, a failed request or a blank page; sideways scroll at 390 or 1440; an axe violation
   (WCAG 2.2 AA tags); a pointer target under 24 × 24 px.
6. **Honesty.** A name, email, time, date, number or percentage in the visible text that isn't in `seed.json`,
   `derived.json`, the page's variant or the fixed-copy list; a date not in dd/mm/yyyy form or a time not in
   24-hour form (UX-1).
7. **Busy (UX-2).** A `busy` page whose write control isn't disabled with `aria-busy="true"`.
8. **Inputs.** A missing or empty input fails closed.

ui-research C9's `check.mjs` must also still pass. `--sign` writes the `screen.json` files (C7).

### C6 The review page (`docs/design/review.html`, generated)

- **Top.** Screens still failing after 3 attempts, with their failures; every requirement ID with the screens and
  regions that carry it; each wave's design-review verdict.
- **Reference.** The picked direction's canary mockup; the sink's shots and `audit.json`'s contrast table.
- **Each screen, in flow order, each state.** The 1440 and 390 shots side by side
  (`docs/design/screens/<id>/_shots/<state>-{1440,390}.png`), its regions with their IDs, the audit verdict, a link
  to the page.
- **Format.** One static file with no script. David reads it in a browser.

### C7 Gate D4 and `screen.json`

- The main session has looked at every screen before David does. David reads the review page and types **"sign
  off"**, as SIGN-1. Claude never signs for him. Anything else is a change naming the screens; they are redrawn.
- On sign-off, the main session runs `audit-screens.mjs --sign` and writes the `D4` line of `docs/design/signoff.md`:
  the date and David's words, the commit SHA covering `docs/design/**` and the kit CSS, the screens with their states.
- **`docs/design/screens/<id>/screen.json`**, one per signed screen, generated from `screens.json` and the signed
  pages:

  ```json
  { "id": "book", "route": "/book", "roles": ["Member", "Admin"], "signedAt": "<SHA>",
    "states": ["ready", "busy", "clash", "…"],
    "regions": [{ "id": "rules-preview", "dataReq": ["CON-10"], "components": ["rules-preview", "rule-chip"],
                  "states": ["ready", "clash"] }],
    "fixtureFields": [{ "state": "clash", "region": "clash-panel", "text": "Thames",
                        "source": "seed.resources[thames].name" }] }
  ```

  `regions` are in page order. `fixtureFields` lists only named seed values (names, seats, plates, rule text,
  reasons), never generated figures (O2).
- From then on, `screens.json`, the pages, the `screen.json` files, the fixture and the kit CSS are the build
  contract.

### C8 Confirming the api-contract (the ruled step after F1)

- **`docs/design/api-map.md`.** The main session writes one row for every `shows` item of every region.

  | Screen · region | Shows | API call (api-contract C8) | Response field (C9) |
  |---|---|---|---|
  | find · results | resource name, seats, features | `GET /api/availability?type&start&end&attendees&features` | `AvailabilityResult[].…` |
  | find · results, book · rules | the rules in words | `GET /api/resources/{id}/rules` | `[].ruleId`, `[].text` |
  | book · clash-panel | clash slot, alternatives | `POST /api/bookings` → 409 | `conflict.start/end`, `alternatives[].resourceName/start/end/seats` |
  | book · violations | every violation | `POST /api/bookings` → 422 | `violations[].ruleId`, `violations[].detail` |
  | admin-utilisation | booked, available, seats used; most, least, peaks | `GET /api/utilisation`, `GET /api/utilisation/insights` | `availableHours`, …; `mostUsed`, `leastUsed`, `peakHours` |
  | activity · list | who, when, what, why, how, message | `GET /api/activity-entries?…&page&pageSize` | `Page<ActivityEntry>` |

- **The UI computes no rule and no figure** (web-architecture C4.3). The browser only formats times (Europe/London,
  dd/mm/yyyy, 24-hour) and numbers.
- **`node .claude/scripts/design/check-api-map.mjs`** fails if a `shows` item has no row, or a row names a route
  that isn't in `docs/contracts/api-contract.md`.
- **Each mismatch** is one of: add or rename the field in api-contract C9; drop it from the screen through C9's
  redraw; mark it browser-only with a reason. The main session lists them in one table; David rules them in one reply.
- **After that,** api-contract's banner reads "confirmed against `signoff.md` <SHA>", and F3 can start.

### C9 Change after sign-off (redraw)

- No agent changes `docs/design/screens/**`, `fixture/**`, `stylekit/**`, `screens.json` or the kit CSS on its own.
- A signed screen changes only through a redraw route: `/plan-feature` with `design: true`, started by David naming
  the screens and the change. A cut feature counts, and so does an F8 polish item.
- The designer redraws only those screens; `audit-screens.mjs --screens <ids> --shots` runs; a kit CSS change
  re-runs `audit-kit.mjs` and the audit over every screen, and every screen whose shot changed goes on the review
  page. David signs again, `--sign` regenerates those `screen.json` files, and `signoff.md` gains a dated line.

### C10 Parity in F3+ (signed screen → Angular screen)

- **Scope.** Each UI node lists `screens` and `regions_in_scope` (ASSUMES planning). Nav entries for screens not
  built yet are left out.
- **Tests first.** For each screen in the node, the `web-tester` writes a Playwright **parity** spec from its
  `screen.json`, plus red tests from the node's rules and the regions' states and actions. For each state the node
  reaches, on the seeded database, it runs e2e C1's six checks. e2e owns them; in short:
  1. present, in `screen.json` order;
  2. tags: each region's `data-req` matches;
  3. components: each listed component's `data-comp` is inside its region;
  4. visible: non-zero box, inside the viewport width;
  5. not a placeholder: settled, text not empty, no placeholder words, images loaded;
  6. text vs fixture: each `fixture[]` field appears in the region's text; generated figures are not compared (O2).
- **Build.** The `web-builder` builds each route in `features/` from kit classes and `ab-*` components only, with
  Angular's view encapsulation for its own layout CSS and no other global class. The built DOM carries
  `data-region`, `data-req` and `data-comp` exactly as the signed pages do.
- **The `/kit` route** goes through the same root check against every snippet once its components exist.
- **Pixels.** Baselines come from the built app, not the static pages (ASSUMES testing). At SIGN-1 the node's QA
  table, `docs/qa/<node>.md`, puts the built 1440 and 390 shots next to the signed ones for David's eye.
- **Boundaries.** `src/` never reads `docs/`. Tests read both.

### C11 Budget (stage 5; the F1 total is ui-research C1)

| Item | Dispatches | Hours (wall) | David |
|---|---|---|---|
| Scripts: `audit-screens.mjs` ~280 (with the review page and `--sign`), `check-api-map.mjs` ~60, written during stage 4 | — | (inside stage 4) | — |
| W1 Member, 6 screens | 6 (+3) | 1.5 | — |
| W2 Admin, 6 screens | 6 (+3) | 1.5 | — |
| W3 Assistant | 1–2 (+2) | 1.0 | — |
| One design-review per wave | 3 | (inside each wave) | — |
| Main session's look after each wave | — | 0.5 in all | — |
| Review page and D4 | — | 0.5 | 30 min |
| API map | — | 1.0 | 15 min |
| **Stage 5 total** | **cap 25** | **about 6 h** | **45 min** |

- Each page is a state, not a dispatch: a screen's designer draws all its states in one dispatch.
- If `screens.json` grows past 16 screens, or a wave sends more than half its screens back, the main session stops
  and gives David a one-screen summary to cut or simplify (B3's form).
- Past the stage's row, David gets a ping (B8); the stage does not stop.
- For scale: uInsure's stage ran to about 40 dispatches for 24 screens in two themes. This one has 13 screens in
  one theme.

## Open questions

- Decided by David, 2026-11-17 (Q16): no shared `seed.json` now (O2 (a)); parity checks structure and named rows.
