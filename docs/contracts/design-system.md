<!-- Copied verbatim from docs/specs/design-system.spec.md (status: decided) by scripts/extract-contracts.mjs. Do not edit. -->

## Contract

### C1 Files

| Path | What | Written by |
|---|---|---|
| `src/Aries.Bookings.Web/src/app/kit/tokens.css` | the only token source: one `:root` block, plus one reduced-motion block (C6) | designer (tokens dispatch) |
| `src/Aries.Bookings.Web/src/app/kit/kit.css` | `@import` lines only, one per batch file, in C13's order | main session |
| `src/Aries.Bookings.Web/src/app/kit/css/<batch>.css` | that batch's component classes; `var(--…)` only | that batch's designer |
| `src/Aries.Bookings.Web/src/app/kit/fonts/inter-latin-wght-normal.woff2`, `OFL.txt` | the self-hosted face and its licence | main session, from `@fontsource-variable/inter@5.3.0` |
| `docs/design/stylekit/sections/<batch>.html` | that batch's sink section, every component × every state | that batch's designer |
| `docs/design/stylekit/kitchen-sink.html` | the sections joined in C13's order | `audit-kit.mjs` |
| `docs/design/stylekit/components/<id>/<state>.html` | each instance's exact markup, cut from the sink | `audit-kit.mjs` |
| `docs/design/stylekit/audit.json`, `_shots/sink-{1440,390}.png` | the audit result and the shots | `audit-kit.mjs` |
| `src/Aries.Bookings.Web/src/app/kit/<id>/<id>.ts` (+ `.html`), `kit/index.ts` | the Angular kit components (C8) | designer, in the slice that needs it |
| `src/Aries.Bookings.Web/src/app/features/kit-sink/` | the `/kit` route: every built `ab-*` in every state | designer, with each component |

- `styles.css` imports `kit/tokens.css`, then `kit/kit.css`. Static pages link the same two files by relative
  path. The font URL in `tokens.css` is relative (`./fonts/…`).
- In F1, designers write only the CSS and font files under `src/`. F2 owns everything else in the workspace.
- A batch's designer writes only its own two files; no two dispatches write the same file.

### C2 Tokens (`tokens.css`)

- Names are fixed here. The picked direction's `derivedStyle.palette` sets the colour values (or the borrowed
  palette, per the `D2` line). Every other value below is the default; the direction may change a value, not a name.
- **Colour.** Every colour has a `/* source: directions.json <id> */` comment, or "proposed: adjusted for
  contrast, design-system C4".

  | Group | Tokens |
  |---|---|
  | surfaces | `--c-bg`, `--c-surface`, `--c-surface-sunken` |
  | text | `--c-text`, `--c-text-muted` |
  | lines | `--c-border` (decorative), `--c-border-strong` (input edges) |
  | brand | `--c-primary`, `--c-on-primary`, `--c-focus` |
  | status | `--c-danger`, `--c-on-danger`, `--c-success`, `--c-warning`, `--c-info` |

- **Type.** `--font-sans: "Inter", system-ui, sans-serif` (or the direction's face). `--fs-1`…`--fs-6` = 12 / 14 /
  16 / 20 / 24 / 32 px, as rem; body 16. Line height 1.5 body, 1.2 headings. Weights 400 / 500 / 600. Times,
  dates, counts and percentages use `tabular-nums` (class `k-num`, and every `k-data-table`).
- **Space.** `--sp-1`…`--sp-8` = 4 / 8 / 12 / 16 / 24 / 32 / 48 / 64 px.
- **Density.** `--row-h` (table rows, list items, control height) = 32 / 40 / 48 px for the direction's
  `compact` / `regular` / `airy`; never under 24 px (2.5.8).
- **Radius.** `--r-s` 4, `--r-m` 8, `--r-pill` 999 px.
- **Shadow.** One, `--shadow-overlay`, for the dialog, the date-field calendar and the assistant panel only.
- **Motion.** `--dur-fast` 120 ms, `--dur-base` 200 ms, `--ease: cubic-bezier(.2,0,0,1)`.
- **Layout.** One breakpoint, 48rem: two columns at or above it, stacked below. Content max width 75rem. `48rem`
  appears literally in the batch CSS and nowhere else.
- **Theme.** Dark only: `color-scheme: dark`, and every colour token is a dark-theme value. No light set; light
  mode is a README next step (O3, Q9).

### C3 Class grammar and snippets

- **Names.** Root `k-<id>`, part `k-<id>__<part>`, variant `k-<id>--<variant>`. `<id>` is the `components.md` id.
- **States** use native attributes and ARIA wherever one exists: `disabled`, `aria-invalid="true"`,
  `aria-busy="true"`, `aria-current`, `aria-expanded`, `[open]`. No `is-*` classes.
- **Layout classes** are `s-<name>`, defined only in the layouts batch. Static screens add no CSS.
- **`data-comp`.** Every sink instance carries `data-comp="<id> · <tier> · <state>"`. `audit-kit.mjs` cuts each
  instance to `components/<id>/<state>.html`. Those bytes are what screen prompts paste (`screens` C2).

### C4 Colour contrast (WCAG 2.2 AA, A11Y-1), checked by the audit on the dark tokens

| Pair | Minimum |
|---|---|
| `--c-text`, `--c-text-muted`, `--c-primary` (as link text), `--c-danger`, `--c-success`, `--c-warning` on each of `--c-bg`, `--c-surface`, `--c-surface-sunken` | 4.5:1 |
| `--c-on-primary` on `--c-primary`; `--c-on-danger` on `--c-danger` | 4.5:1 |
| `--c-border-strong`, `--c-focus`, `--c-primary` (button and meter fills) on `--c-bg` and `--c-surface` | 3:1 (1.4.11) |

- `--c-border` is decorative. No control may rely on it to be seen.
- If a direction value fails, the designer changes its lightness only, as little as it takes; the `source`
  comment says so, and `audit.json` keeps the before and after ratios.

### C5 Icons, fonts, images

- **Icons.** Lucide only, **1.67.0**: `@lucide/angular@1.67.0` inside `ab-icon`; in static pages the same glyph's
  SVG from `lucide-static@1.67.0` in `<span class="k-icon" data-icon="<name>" aria-hidden="true">…</span>`. Every
  icon name used must exist in lucide-static 1.67.0. An icon is never the only label; icon-only buttons carry
  `aria-label`.
- **Fonts.** Inter variable, self-hosted, no font CDN. Another face only if the direction names it, it is OFL and
  self-hostable, and the sink's specimen shows its `tnum`.
- **Images.** None.

### C6 Motion

- Motion only marks a change of state: a dialog or calendar opens, a banner arrives, the slot or card the
  assistant proposes is outlined once (AGENT-4), a busy control spins.
- `tokens.css` sets both durations to `0ms` under `@media (prefers-reduced-motion: reduce)`; the spinner then shows
  a static glyph, and the label still says what is happening.
- Nothing loops except the spinner. Nothing needs dragging (2.5.7; OUT-5).

### C7 The roster (`components.md` ids)

Every catalogue entry is a `k-<id>` class with every listed state in the sink. A new entry is CSS-only unless C8's
test says otherwise.

| Tier | CSS only (a class on native HTML) | Angular (`ab-<id>`, C8) |
|---|---|---|
| primitive | `button` (default, hover, focus, disabled, busy), `text-field` and `number-field` (one class), `select`, `checkbox`, `textarea`, `status-tag`, `rule-chip`, `spinner`, `skeleton`, `link` | `icon`, `date-field` (C14), `time-field` (C14) |
| pattern | `resource-card`, `availability-strip`, `clash-panel`, `nudge`, `catering-addon`, `impact-list`, `data-table`, `filter-bar` (a GET form), `pagination` (`?page=` links), `success-banner`, `empty-state`, `meter`, `ranking-list`, `hour-bars`, `activity-entry`, `demo-picker`, `chat-log`, `chat-message`, `citation-list` | `field`, `error-summary`, `violation-list` (API-2), `rules-preview` (CON-10), `alternative-card` (BOOK-9), `booking-card`, `confirm-dialog` (plain, reason-required), `proposal-card` (AGENT-3) |
| layout | `app-shell` (built in `app/shell/` by F11: the skip link, the header with the product link, `primaryNav` for the session's role with `aria-current`, the user's name and role, Sign out (web-architecture C5, C5a), and the one `main` landmark every signed-in screen renders inside, so a screen's own root is not a `main`; not drawn on `/sign-in` or `/kit`; F7 adds the Assistant opener and the `assistant-panel` host), `page-header`, `form-with-aside`, `assistant-panel` (side panel at 1440, sheet at 390) | — |

The sink also holds a type specimen (digits row `08:00 10:45 19:00 24/11/2026 1,234 40%`), every colour token as a
named swatch, and every icon by name.

### C8 Angular kit components (at most eleven)

- **When something is a component.** Only if it has behaviour (focus, a dialog, emitting a choice, parsing typed
  dates, 15-minute steps), or it renders one API shape on three or more screens (`booking-card`,
  `violation-list`). Everything else stays a class. A twelfth needs David's yes.
- **Shape.** Standalone, Angular's default view encapsulation, and **no `styles` or `styleUrl`**: all CSS lives in
  the kit's global files, the only global classes in the app. The host carries the root class
  (`host: { class: 'k-<id>' }`). The template emits the sink snippet for each state: same parts, order, classes,
  ARIA. `input()` and `output()` only (web-architecture C4.2).
- **Build order (O4):**

  | Slice | Components |
  |---|---|
  | F3 | `icon`, `field`, `error-summary`, `violation-list`, `confirm-dialog` |
  | F4 | `date-field`, `time-field`, `booking-card`, `alternative-card` |
  | F5 | `rules-preview` |
  | F7 | `proposal-card` |

- **How each is built.** The `web-tester` writes its tests first: each state's root class and ARIA; for busy
  controls, disabled plus `aria-busy` plus no second emit (C15); for the date and time fields, C14's cases. The
  designer then builds it and adds it to `/kit`.

### C9 Voice and microcopy

- **Case and tone.** Sentence case; the domain's words: book, slot, seats, rule, block. No exclamation marks, no
  praise, no "Oops". The picked direction's `voiceSample` sets the register inside these rules.
- **Buttons** start with a verb and name the object: "Book Thames", "Cancel booking", "Add user". Busy labels use
  the same verb: "Booking…", "Cancelling…" (C15).
- **Times and dates (UX-1).** Times 24-hour, joined with an en dash: "14:00–15:00". Dates dd/mm/yyyy, with a short
  weekday where it helps: "Tue 24/11/2026". Everything is Europe/London, said once ("Times are UK time").
  Durations "4 h", "30 min".
- **Errors say what went wrong, then how to fix it.** "Thames is booked 14:00–15:00. Pick another time or one of
  the free rooms below."
- **Violations name the rule in words first, then its ID as a `rule-chip`**: "Rooms can be booked for at most
  4 h. Shorten the booking to 4 h or less. `CON-1`". ASSUMES (api-contract): each violation `detail` ends with
  its fix.
- **Rules up front (CON-10)** join the API's `text` values with " · ": "Max 4 h · Book 24 h ahead · Mon–Fri
  08:00–19:00".
- **Empty states** say what to do next: "No bookings yet. Find a room."
- **Destructive confirmations** state the consequence, and ask for a reason where a rule needs one.
- **The assistant** says what it will do, then asks: "I'll book Thames, Tue 24/11/2026, 14:00–15:00, for 6.
  Confirm?" Misunderstood: "I didn't follow that. Which day, and for how many people?"
- **With no key (AGENT-6):** "The assistant is off: no API key is set. Everything else works."

### C10 Accessibility floor (WCAG 2.2 AA, A11Y-1)

- Every C4 pair passes. **Status** is always a word, a glyph and a colour.
- **Focus.** A 2 px `--c-focus` outline with an offset, never removed; never hidden under the top bar or the
  assistant panel (2.4.11).
- **Targets.** Every pointer target is at least 24 × 24 px (2.5.8).
- **Forms and errors.** Every input has a visible label, its error linked with `aria-describedby`. After a failed
  submit, `error-summary` takes focus and links to each field. `success-banner` is `role="status"`; `chat-log` is
  `role="log"`.
- **Landmarks.** `app-shell` has a skip link and `header`, `nav`, `main`, and `aside` for the assistant.
- **Sign-in (3.3.8, USER-2).** Works with paste and password managers; `demo-picker` signs in with one click.
- **Motion.** `prefers-reduced-motion` is honoured (C6).

### C11 The audit (`node .claude/scripts/design/audit-kit.mjs`; it checks A11Y-1 for the kit)

It joins the sections into `kitchen-sink.html`, serves the repo root on localhost with Node's `http` module, and
renders the sink in Chromium at 1440 and 390, with the browser locale set to `en-US`. It **fails** (exit 1) if:

1. the `data-comp` ids are not exactly the `components.md` ids, or any listed state is missing;
2. an icon name is missing from lucide-static 1.67.0;
3. any kit CSS file has a literal colour (`#…`, `rgb(`, `hsl(`, a named colour), or a `tokens.css` colour has no
   `source` comment;
4. a C4 pair is under its minimum (WCAG relative luminance; every pair is written to `audit.json`);
5. axe (`wcag2a wcag2aa wcag21aa wcag22aa`) reports a violation;
6. an interactive element is under 24 × 24 px, or the page scrolls sideways at 390;
7. with reduced motion emulated, a transition or animation lasts longer than 0 ms;
8. a request leaves localhost, a request fails, or the console shows an error;
9. the kit uses `input type="date"`, `type="time"` or `type="datetime-local"`, or a `date-field` / `time-field`
   instance shows a value or placeholder not in `dd/mm/yyyy` / `HH:mm` form under the `en-US` locale (UX-1);
10. a write control's `busy` instance lacks `disabled` and `aria-busy="true"` (UX-2);
11. two batch files define the same `k-<id>` root, or an input is missing or empty. It fails closed.

It also writes the snippets (C3) and the shots. In F3+, the web-tester's parity specs run `/kit` through the same
root and class comparison against the snippets (`screens` C10).

### C12 Gate D3, and change after it

- The kit is ready for D3 when `audit-kit.mjs` exits 0 and the main session has looked at both sink shots.
- The main session gives David the sink shots and `audit.json`'s contrast table. David types **"sign off"** or
  names changes, which go back to the batch that owns them. At sign-off the main session adds a dated `D3` line to
  `docs/design/signoff.md`. No screens wave starts before it.
- After D3, any change to `tokens.css`, the kit CSS or the fonts is a design change. It follows `screens` C9: both
  audits re-run, David sees every screen whose shot changed, and he signs again.

### C13 Batches and budget

- **Order.** One tokens dispatch first (`tokens.css`, `sections/tokens.html`: swatches, type specimen, icons),
  then `audit-kit.mjs` checks the C4 pairs. Then three batch dispatches in parallel, each given the same
  preamble (`tokens.css` as bytes, C3, C9, C10, the picked direction) and its rows of `components.md`:

  | Batch | Components |
  |---|---|
  | `forms` | button, text-field, number-field, select, checkbox, textarea, date-field, time-field, field, error-summary, status-tag, rule-chip, spinner, skeleton, link, icon |
  | `booking` | resource-card, availability-strip, rules-preview, violation-list, clash-panel, alternative-card, nudge, catering-addon, booking-card, impact-list, confirm-dialog, success-banner, empty-state |
  | `data-assistant` | data-table, filter-bar, pagination, meter, ranking-list, hour-bars, activity-entry, demo-picker, chat-log, chat-message, proposal-card, citation-list, and the layouts |

  A component added to `components.md` joins the batch whose screens use it most. If the roster passes 55 rows, a
  fourth batch takes the layouts.

  | Item | Dispatches | Hours (wall) |
  |---|---|---|
  | `audit-kit.mjs` (about 180 lines), written by the main session during stage 3 | — | (inside stage 3) |
  | Font copy and licence (main session) | — | 0.1 |
  | Tokens, then 3 batches in parallel, plus up to 3 retries fed the audit's output | 4 (+3) | 2.4 |
  | David at D3 | — | 20 min |
  | The 11 Angular kit components, inside F3/F4/F5/F7 | in each slice's budget | about 0.4 each, 4.4 in all |

### C14 The date and time fields (UX-1)

- **`date-field`.** A text input with `inputmode="numeric"`, placeholder and hint "dd/mm/yyyy", and a calendar
  button that opens a month grid (`k-date-field__calendar`, a dialog). It shows dd/mm/yyyy whatever the browser
  locale. Typing accepts `24/11/2026` and `24/11/26`; anything else is `invalid` with "Enter a date as dd/mm/yyyy".
  Past days and days beyond the CON-3 horizon are disabled in the grid and refused when typed (PA-4); the screen
  gives `min` and `max`. The grid is keyboard-operable (arrows, Page Up/Down, Escape) and starts on Monday.
- **`time-field`.** 24-hour `HH:mm` only, offered on the 15-minute grid (BOOK-2) as a listbox inside the CON-4
  window the screen gives; typing `1400` or `14:00` is accepted; off-grid times are `invalid` with "Times are on
  the quarter hour, e.g. 14:15".
- Both parse and format only through `core/time/london-time.ts`; turning London date and time into a UTC instant
  is that helper's job. The domain still validates.
- **Tests (C8).** Under an `en-US` locale the field shows dd/mm/yyyy; `13/01/2027` is 13 January; `31/02/2027` is
  invalid; the past and beyond-horizon days are disabled; `02:30` is offered and `02:20` is not.

### C15 Busy and loading (UX-2)

- **Writes.** Every control that sends a write (`button`, `alternative-card`, `confirm-dialog`'s confirm,
  `proposal-card`'s confirm, `nudge`'s accept) has a `busy` state: `disabled`, `aria-busy="true"`, the spinner, and
  the busy label (C9). A second click while busy does nothing. The new state shows only after the server confirms;
  there is no optimistic state in the kit.
- **Reads.** `skeleton` draws a region's shape while it loads (`aria-busy="true"` on the region, a visually hidden
  "Loading" text); a region keeps its size, so nothing jumps when data arrives.
