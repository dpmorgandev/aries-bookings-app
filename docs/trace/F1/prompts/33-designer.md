# 33 · designer · F1 · screens member sign-in (redraw 1)

Stage: screens, wave member, redraw after the W1 look (docs/trace/F1/gates.log) and D3's re-sign (docs/design/signoff.md).

Inputs:
- your W1 pages docs/design/screens/sign-in/*.html and their shots
- docs/trace/F1/findings/3.json (why every button snippet looked filled)
- docs/design/stylekit/components/button/: each state now has variants, `<state>.html` = plain `k-button`, `.v2` = `k-button--danger`, `.v3` = `k-button--quiet`, `.v4` = `k-button--primary`; check 3 accepts any variant
- src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css: new `s-page` (the frame of a page without app-shell, on its `<main>`, a child of `<body>`, holding `s-measure`) and `s-section-title` (a region's `h2`)
- docs/design/stylekit/_shots/sink-1440-04.png (both drawn)

Task:
- Redraw all four sign-in states:
  1. The page sits in `<main class="s-page">` with your content in an `s-measure` inside it.
  2. One filled button per state: the demo picker's "Sign in as Member" stays the primary; the form's "Sign in" becomes the plain `button/default.html` (its busy and disabled variants as the state needs).
  3. If a region needs a visible title, use `s-section-title`.
- Nothing else changes. Write only inside docs/design/screens/sign-in/.
- `node .claude/scripts/design/audit-screens.mjs --screens sign-in --shots` must exit 0; open the shots and fix what they show.

Reply: one JSON object as your agent file says.
