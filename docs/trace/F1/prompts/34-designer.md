# 34 · designer · F1 · screens member booking (redraw 1)

Stage: screens, wave member, redraw after the W1 look (docs/trace/F1/gates.log) and D3's re-sign (docs/design/signoff.md).

Inputs:
- your W1 pages docs/design/screens/booking/*.html and their shots
- docs/trace/F1/findings/3.json (why every button snippet looked filled and the Thames 6 / 8 rows failed check 3)
- docs/design/stylekit/components/button/: each state now has variants, `<state>.html` = plain `k-button`, `.v2` = `k-button--danger`, `.v3` = `k-button--quiet`, `.v4` = `k-button--primary`; check 3 accepts any variant
- docs/design/stylekit/components/alternative-card/default.v2.html … default.v5.html: the signed Thames 6 / 8 rows with empty seats
- src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css: new `s-section-title` (a region's `h2`)

Task:
- Redraw the booking states that these touch:
  1. One filled button per state. "Save change" is the primary only where it is the page's one action; "Cancel booking" is the danger variant (and its confirm-dialog stays as its snippet has it). In clash, the clash panel's first free row is the one filled button, so "Save change" is plain or disabled.
  2. In clash, put `data-comp` back on the three Thames 6 / 8 rows, pasted from the alternative-card variants. Stripping it to pass the audit is not allowed.
  3. Where a region needs a visible title, use `s-section-title` in place of a visually hidden `h2`.
- Nothing else changes. Write only inside docs/design/screens/booking/.
- `node .claude/scripts/design/audit-screens.mjs --screens booking --shots` must exit 0; open the shots and fix what they show.

Reply: one JSON object as your agent file says.
