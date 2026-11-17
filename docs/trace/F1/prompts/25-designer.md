# 25 · designer · F1 · kit data-assistant

Stage: kit (design-system C13: three batches in parallel after tokens; gate D3 later)

Inputs:
- docs/design/signoff.md (D1, D2), docs/design/directions.json (`dir-e`), docs/design/components.md (signed at D1)
- src/Aries.Bookings.Web/src/app/kit/tokens.css and docs/design/stylekit/sections/tokens.html (the token batch, audited)
- docs/design/mockups/dir-e/book.html and mockup.css (the picked mockup)
- docs/design/fixture/seed.json, derived.json, variants/
- docs/contracts/design-system.md, docs/contracts/ui-research.md (C5 for app-shell)

## Kit preamble (the same in prompts 23, 24 and 25)

Picked direction: `dir-e` (Seat count), no borrows (docs/design/signoff.md, D2). Reference: docs/design/mockups/dir-e/book.html
and docs/design/mockups/shots/dir-e-book-1440.png. Read `dir-e` in docs/design/directions.json for its tone (dry and
numerate), its signature (people / seats beside every resource) and its excludes.

Rules you work to (read them in docs/contracts/design-system.md): C2 tokens, C3 class grammar and `data-comp`, C5 icons,
C6 motion, C7 roster, C9 voice, C10 accessibility, C11 what the audit fails, C14 date-field and time-field.

Decisions already made for this kit:
- Every sink instance carries `data-comp="<id> · <tier> · <state>"`, with `<id>` and `<state>` written exactly as in
  docs/design/components.md (for example `assistant-panel · layout · side (1440)`). Every listed state gets an instance.
- Icons: only the 32 names in docs/design/stylekit/sections/tokens.html, pasted as there
  (`<span class="k-icon" data-icon="<name>" aria-hidden="true">` and the lucide-static 1.67.0 SVG). `icon` is not a
  components.md row, so an icon carries no `data-comp`.
- tokens.css already sets the base canvas (background, text colour, font). The forms batch owns `.k-num` (tabular
  figures) and `.k-icon` sizing; the other batches use them.
- `48rem` is the one breakpoint. Colours only through `var(--c-*)`: no literal colour, no `!important`, no
  `input type=date|time|datetime-local`.
- A busy write control has `disabled` and `aria-busy="true"` and keeps its label.
- `app-shell` has an Assistant opener in its header (ui-research C5). The 409's BOOK-1 tag is a part of `clash-panel`
  (`k-clash-panel__rule`), not a `rule-chip`.
- Names and figures from docs/design/fixture/ only; dates dd/mm/yyyy, times 24-hour.
- Write only your two files: `src/Aries.Bookings.Web/src/app/kit/css/<batch>.css` and
  `docs/design/stylekit/sections/<batch>.html` (a fragment: no html, head or body). Nothing else.

`src/Aries.Bookings.Web/src/app/kit/tokens.css`, byte for byte:

```css
/* Aries bookings kit tokens (design-system C1, C2). The only token source.
   Direction: dir-e "Seat count" (D2, no borrows). Dark only; no light set (O3, Q9).
   Colours: directions.json dir-e derivedStyle.palette. Type: Inter, tnum. Density: compact.
   Every other value is the design-system C2 default. */

@font-face {
  font-family: "Inter";
  font-style: normal;
  font-weight: 100 900;
  font-display: swap;
  src: url("./fonts/inter-latin-wght-normal.woff2") format("woff2");
  unicode-range: U+0000-00FF, U+0131, U+0152-0153, U+02BB-02BC, U+02C6, U+02DA, U+02DC, U+0304, U+0308, U+0329, U+2000-206F, U+20AC, U+2122, U+2191, U+2193, U+2212, U+2215, U+FEFF, U+FFFD;
}

:root {
  color-scheme: dark;

  /* surfaces */
  --c-bg: #121314; /* source: directions.json dir-e */
  --c-surface: #1b1c1e; /* source: directions.json dir-e */
  --c-surface-sunken: #0a0b0c; /* source: directions.json dir-e */

  /* text */
  --c-text: #ebeced; /* source: directions.json dir-e */
  --c-text-muted: #a2a5a9; /* source: directions.json dir-e */

  /* lines: --c-border is decorative; --c-border-strong edges controls */
  --c-border: #2b2d30; /* source: directions.json dir-e */
  --c-border-strong: #6c7076; /* source: directions.json dir-e */

  /* brand */
  --c-primary: #f4aa4a; /* source: directions.json dir-e */
  --c-on-primary: #1f1203; /* source: directions.json dir-e */
  --c-focus: #9fe7ff; /* source: directions.json dir-e */

  /* status: always with a word and a glyph, never colour alone */
  --c-danger: #ff8aa0; /* source: directions.json dir-e */
  --c-on-danger: #2a0710; /* source: directions.json dir-e */
  --c-success: #6fd3a8; /* source: directions.json dir-e */
  --c-warning: #e6d75c; /* source: directions.json dir-e */
  --c-info: #8cb4ff; /* source: directions.json dir-e */

  /* type: 12 / 14 / 16 / 20 / 24 / 32 px; body 16, line height 1.5 body and 1.2 headings, weights 400 / 500 / 600 */
  --font-sans: "Inter", system-ui, sans-serif;
  --fs-1: 0.75rem;
  --fs-2: 0.875rem;
  --fs-3: 1rem;
  --fs-4: 1.25rem;
  --fs-5: 1.5rem;
  --fs-6: 2rem;

  /* space: 4 / 8 / 12 / 16 / 24 / 32 / 48 / 64 px */
  --sp-1: 0.25rem;
  --sp-2: 0.5rem;
  --sp-3: 0.75rem;
  --sp-4: 1rem;
  --sp-5: 1.5rem;
  --sp-6: 2rem;
  --sp-7: 3rem;
  --sp-8: 4rem;

  /* density: dir-e is compact, 32 px (never under 24 px, WCAG 2.5.8) */
  --row-h: 2rem;

  /* radius */
  --r-s: 4px;
  --r-m: 8px;
  --r-pill: 999px;

  /* shadow: the dialog, the date-field calendar and the assistant panel only; drawn from the palette */
  --shadow-overlay: 0 0 0 1px var(--c-border), 0 12px 32px -4px var(--c-surface-sunken);

  /* motion: marks a change of state only */
  --dur-fast: 120ms;
  --dur-base: 200ms;
  --ease: cubic-bezier(.2, 0, 0, 1);

  /* the dark canvas every page sits on */
  background-color: var(--c-bg);
  color: var(--c-text);
  font-family: var(--font-sans);
  font-size: var(--fs-3);
  line-height: 1.5;
  font-weight: 400;
}

@media (prefers-reduced-motion: reduce) {
  :root {
    --dur-fast: 0ms;
    --dur-base: 0ms;
  }
}
```

Task:
- Batch `data-assistant`. Write `src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css` and
  `docs/design/stylekit/sections/data-assistant.html`: every component below in every state, each instance with its
  `data-comp`.

| Component | Tier | States |
|---|---|---|
| `data-table` | pattern | default, loading, empty, overflow |
| `filter-bar` | pattern | default, applied |
| `pagination` | pattern | first, middle, last |
| `meter` | pattern | default, low, high |
| `ranking-list` | pattern | default |
| `hour-bars` | pattern | default |
| `activity-entry` | pattern | default, expanded, assistant |
| `demo-picker` | pattern | default, busy |
| `chat-log` | pattern | empty, some |
| `chat-message` | pattern | user, assistant, thinking, misunderstood, refused |
| `proposal-card` | pattern | proposed, confirming, confirmed, declined, refused |
| `citation-list` | pattern | default |
| `inline-alert` | pattern | error, info |
| `app-shell` | layout | member, admin |
| `page-header` | layout | default |
| `form-with-aside` | layout | default, stacked |
| `assistant-panel` | layout | side (1440), sheet (390), off |

Reply: one JSON object as your agent file says.
