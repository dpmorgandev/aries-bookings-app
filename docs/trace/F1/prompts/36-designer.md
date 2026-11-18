# 36 · designer · F1 · screens member booking (redraw 2)

Stage: screens, wave member, redraw 2 after the main session's look at redraw 1.

Inputs:
- your redraw 1 pages docs/design/screens/booking/*.html and their shots
- docs/design/page-directions.md `booking`: "Primary action: Change the booking"

Task:
- Prompt 34 was wrong to make "Cancel booking" the danger variant on the page: in ready it became the one filled
  (red) button, the loudest thing on a page whose primary action is the change. Correct it:
  1. In ready, "Save change" is the primary (`button/default.v4.html`) and "Cancel booking" the plain
     `button/default.html`.
  2. In busy, "Cancel booking" is the plain disabled button (`button/disabled.html`), not the danger one.
  3. Red stays only where the destructive step is: the confirm-dialog's own "Cancel booking", exactly as its
     snippet has it.
  4. Close your look item: the lead paragraph under "Change this booking" loses the browser's default margin only by
     sitting inside the region's `s-stack` the way the other blocks do (no `style=`); if it can't, say so.
- Nothing else changes. Write only inside docs/design/screens/booking/.
- `node .claude/scripts/design/audit-screens.mjs --screens booking --shots` must exit 0; open the shots and fix what they show.

Reply: one JSON object as your agent file says.
