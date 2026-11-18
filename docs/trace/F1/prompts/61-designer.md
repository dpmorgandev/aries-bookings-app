# 61 · designer · F1 · kit booking (change after W3)

Stage: kit, a change to the signed batch `booking` (design-system C13). David, after the W3 look: "Fix kit, re-sign D3 (Recommended)". D3 is shown to him again after this.

Inputs:
- docs/trace/F1/prompts/24-designer.md (your batch's prompt: the kit preamble, the class grammar and the component rows; all of it still holds)
- src/Aries.Bookings.Web/src/app/kit/css/booking.css (your signed batch; sections/booking.html stays as it is)
- src/Aries.Bookings.Web/src/app/kit/css/data-assistant.css (`.k-assistant-panel`, `__body`: read only, not yours)
- src/Aries.Bookings.Web/src/app/kit/tokens.css
- docs/trace/F1/gates.log (the line "look · assistant clash-{1440,390} after redraw")
- docs/design/screens/assistant/_shots/clash-1440.png (cut off today) and clash-390.png (stacked, fits)
- docs/contracts/design-system.md

Task:
- `clash-panel` (and its `alternative-card` rows) picks the wide table or the stacked rows by the window width
  (`@media (width >= 48rem)` / `(width < 48rem)`). Inside the 24rem assistant side panel at 1440 it draws the wide
  table and is cut off. Make it pick by the space it sits in: inside `.k-assistant-panel` it uses the stacked layout
  at every width, exactly as it looks below 48rem today. Use a container query (declare the container in your batch
  on the clash-panel's own element or wrapper you own, or scope the stacked rules under `.k-assistant-panel`); do
  not edit data-assistant.css.
- Nothing else changes: same classes, same snippets, same look on the book screen at 1440 and 390. No new `data-comp`,
  no change to components.md.
- Don't add a new tile to the sink: the snippet cut would treat it as a new snippet. The assistant clash screen,
  re-shot after your change, is the proof.
- `node .claude/scripts/design/audit-kit.mjs` must exit 0; open the sink shots and check the book clash tiles look
  as they did.
- Write only booking.css.

Reply: one JSON object as your agent file says.
