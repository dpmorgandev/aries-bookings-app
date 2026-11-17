# 32 · designer · F1 · kit data-assistant (change after W1)

Stage: kit, a change to the signed batch `data-assistant` (design-system C13). David, after the W1 look: "Fix kit, then redraw (Recommended)" and "Proceed with recommendations". D3 is shown to him again after this.

Inputs:
- docs/trace/F1/prompts/25-designer.md (your batch's prompt: the kit preamble, the class grammar and the component rows; all of it still holds)
- src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css and docs/design/stylekit/sections/data-assistant.html (your signed batch)
- src/Aries.Bookings.Web/src/app/kit/tokens.css
- docs/trace/F1/gates.log (the line "look · W1 member shots")
- docs/design/screens/sign-in/_shots/ready-1440.png, ready-390.png (a page without the app-shell, today)
- docs/design/screens/my-bookings/_shots/ready-1440.png (bare `h2` section titles, today)
- docs/design/mockups/dir-e/book.html and docs/design/mockups/shots/dir-e-book-1440.png (the picked direction)
- docs/contracts/design-system.md

Task:
- Two layout gaps the W1 screens hit. Screens may use only kit snippets and `s-*` classes outside components, so both
  are `s-*` layout classes in your batch, with no new `data-comp` and no change to components.md:
  1. `s-page`: the frame for a page drawn without `app-shell` (sign-in, not-found). Today such a page sits 8px from the
     left edge at 1440 with the rest empty. Frame it like `k-app-shell__main` does for shell pages (same max width,
     gutters at 1440 and 390, centred), with the browser's default body margin not showing. Sign-in's content is a
     narrow form: say in your reply whether `s-page` holds `s-measure` inside it or centres the measure itself.
  2. `s-section-title`: the title of a region inside `<main>` (an `h2`, under the page-header's `h1`). Today a bare
     `h2` renders at the `h1`'s size with browser margins on top of the `s-stack` gaps. One step below
     `k-page-header__title` on the token type scale, margin 0, dry and numerate like dir-e (figures in it stay
     tabular with `k-num`).
- Add one instance of each to docs/design/stylekit/sections/data-assistant.html, in the layout part of the section,
  drawn with fixture data. Change nothing else in the batch: no existing class, selector or snippet changes.
- Write only `src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css` and
  `docs/design/stylekit/sections/data-assistant.html`.
- Run `node .claude/scripts/design/audit-kit.mjs` until it exits 0, open docs/design/stylekit/_shots/sink-1440.png and
  sink-390.png where your two additions are, and fix what they show.

Reply: one JSON object as your agent file says.
