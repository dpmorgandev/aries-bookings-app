<!-- Copied verbatim from docs/specs/screens.spec.md (status: decided) by scripts/extract-contracts.mjs. Do not edit. -->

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
