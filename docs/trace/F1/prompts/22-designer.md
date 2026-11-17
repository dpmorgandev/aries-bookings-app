# 22 · designer · F1 · kit tokens

Stage: kit (design-system C13: one tokens dispatch first; gate D3 later)

Inputs:
- docs/design/signoff.md (D2: pick dir-e, no borrows)
- docs/design/directions.json (`dir-e` only: `derivedStyle.palette`, `type`, `density`)
- docs/design/mockups/dir-e/book.html, mockup.css and shots/dir-e-book-1440.png (the picked mockup: reference)
- src/Aries.Bookings.Web/src/app/kit/fonts/inter-latin-wght-normal.woff2 and OFL.txt (already copied)
- docs/contracts/design-system.md (C1, C2, C4, C5, C6, C7's sink specimen, C11)

Task:
- Write src/Aries.Bookings.Web/src/app/kit/tokens.css: one `:root` block with every design-system C2 token, dark only,
  `color-scheme: dark`; colours from `dir-e`'s palette, each with a `/* source: directions.json dir-e */` comment (or
  "proposed: adjusted for contrast, design-system C4" if one must move); `--row-h` from dir-e's `compact` density;
  the Inter `@font-face` with a relative `./fonts/…` URL; plus the one reduced-motion block (C6).
- Write docs/design/stylekit/sections/tokens.html: a section fragment (no `<html>`, `<head>` or `<body>`) holding every
  colour token as a named swatch, the type specimen with the digits row `08:00 10:45 19:00 24/11/2026 1,234 40%`
  in tabular figures, the space, radius and row-height scales, and every icon the kit will use by name, each as
  `<span class="k-icon" data-icon="<name>" aria-hidden="true">` with the exact SVG from
  .claude/scripts/design/node_modules/lucide-static/icons/<name>.svg (lucide-static 1.67.0).
- The page loads tokens.css and kit.css itself (audit-kit joins the sections); only token classes and inline
  layout from tokens are allowed, no literal colour outside tokens.css.
- Write nothing else.

Reply: one JSON object as your agent file says.
