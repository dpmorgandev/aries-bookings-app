# 63 · designer · F1 · screens assistant assistant (review fix, round 9)

Stage: screens, wave assistant, the fix after design-review round 9 (FAIL): docs/design/reviews/screens-assistant.md. David chose to fix the two P1s (R1, R2; R6 goes with R1) through a D1 amendment (F1/8); the other P2s go to D4.

Inputs:
- docs/design/reviews/screens-assistant.md (findings R1, R2, R6)
- docs/trace/F1/findings/8.json and docs/design/signoff.md (the D1 amendment after round 9)
- docs/design/screens.json (`assistant`, amended): new state `change` after `proposal`, on panel-header, chat-log,
  proposal and composer; proposal shows proposal.bookingId
- docs/design/fixture/variants/assistant-confirmed.json (booking id now set, page `booking`) and
  assistant-change.json (new)
- docs/design/screens/booking/*.html (how W1 drew the booking screen) and my-bookings/ready.html
- docs/contracts/ui-research.md (C6: `change`)

Task:
- R1, R6 (success): the page under the panel is the booking screen (`data-under="booking"`), drawn as W1 drew
  booking/ready but showing the booking in assistant-confirmed's response (Kew, its times, 6 people, Sam Okafor,
  its title). The confirmed card's link opens that booking (`/bookings/<its id>`), naming it. No page under says
  Kew is free.
- R2 (new page change.html): draw assistant-change over my-bookings/ready (`data-under="my-bookings"`). Show
  Sam's message, the reply, and the proposal card with the ChangeBooking summary word for word, naming the booking
  and its old and new times, with Confirm and Dismiss as on proposal.html. The highlighted slot follows the
  variant's highlightSlot if my-bookings can show it; if it can't, say so in `notes`.
- Nothing else changes. Write only inside docs/design/screens/assistant/.
- `node .claude/scripts/design/audit-screens.mjs --screens assistant --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
