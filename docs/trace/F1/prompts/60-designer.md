# 60 · designer · F1 · screens assistant assistant (redraw after the look)

Stage: screens, wave assistant, one redraw after the main session's look and the D1 amendment (F1/7). The audit
gaps you named in your reply were real; David approved the fix.

Inputs:
- docs/trace/F1/findings/7.json (what was amended); docs/design/signoff.md (the D1 amendment after the W3 look)
- docs/design/screens.json (`assistant`, amended): components now include app-shell, clash-panel and
  alternative-card; region chat-log lists clash-panel and alternative-card and shows problem.alternatives[]
- docs/design/fixture/variants/assistant-clash.json (new), assistant-answer.json and assistant-member-own.json
  (refs now U1 and A1)
- docs/design/stylekit/components/clash-panel/default.html, alternative-card/*.html

Task:
- Every state: wrap the page drawn under the panel in one element carrying `data-under="<screen id>"` (find,
  admin-utilisation or my-bookings). audit check 3 now checks the components inside it against that screen's
  entry. The shell stays outside it; the panel's regions stay outside it.
- clash: draw assistant-clash as given. Sam's message, the reply, and the Thames proposal card in its refused state.
  Quote the confirmation problem's detail once, word for word. Show its alternatives in chat-log as the kit's
  clash-panel with alternative-card rows (FL-10 step 4). A 409 is a clash, not a rule: don't label it "Refused by a
  rule". The page under is find with Thames at 14:00–15:00 as W1 drew it, if a W1 page shows that. If none does,
  use find/ready and say so in `notes`.
- answer and member-own: the reply and citation refs are the variants' new text ([U1], [A1]), word for word.
- Nothing else changes. Write only inside docs/design/screens/assistant/.
- `node .claude/scripts/design/audit-screens.mjs --screens assistant --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
