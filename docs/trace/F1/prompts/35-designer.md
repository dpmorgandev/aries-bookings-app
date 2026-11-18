# 35 · designer · F1 · screens member my-bookings (redraw 1)

Stage: screens, wave member, redraw after the W1 look (docs/trace/F1/gates.log) and D3's re-sign (docs/design/signoff.md).

Inputs:
- your W1 pages docs/design/screens/my-bookings/*.html and their shots
- src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css: new `s-section-title` (a region's `h2`, figures in `k-num`)
- docs/design/stylekit/_shots/sink-1440-04.png (drawn under a page title)
- docs/design/stylekit/components/button/: each state now has variants, `<state>.html` = plain `k-button`, `.v2` = `k-button--danger`, `.v3` = `k-button--quiet`, `.v4` = `k-button--primary`; check 3 accepts any variant

Task:
- Redraw all nine my-bookings states:
  1. "Upcoming · N", "Past · N" and "Check in" are `<h2 class="s-section-title">` with the figure in `k-num`.
  2. Keep one filled button per state: "Check in to …" stays the primary.
- Nothing else changes. Write only inside docs/design/screens/my-bookings/.
- `node .claude/scripts/design/audit-screens.mjs --screens my-bookings --shots` must exit 0; open the shots and fix what they show.

Reply: one JSON object as your agent file says.
