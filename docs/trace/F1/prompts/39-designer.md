# 39 · designer · F1 · screens member booking (review fix)

Stage: screens, wave member, the fix pass after design-review round 5 (FAIL): docs/design/reviews/screens-member.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment", docs/trace/F1/findings/5.json): re-read your screen's screens.json entry and docs/contracts/ui-research.md C6 (new states `invalid`, `already-cancelled`).

Inputs:
- docs/design/reviews/screens-member.md (findings R2, R5, R7)
- docs/design/screens.json (`booking`, amended), docs/design/flows.md (FL-8 step 5)
- docs/design/fixture/variants/already-cancelled-409.json, seed.json (booking …0820)
- docs/design/stylekit/components/skeleton/, inline-alert/

Task:
- R2: booking · loading shows `skeleton` in booking-detail, shaped like the booking card it stands for.
- R5: draw the new state booking · already-cancelled (docs/design/screens/booking/already-cancelled.html) from
  variants/already-cancelled-409: booking …0820 is already cancelled; the 409's detail shows as an inline alert in
  booking-detail above the cancelled card, not an error page. Regions exactly as screens.json gives the state.
- R7: "Try again" on booking · error names its object ("Load the booking again").
- Nothing else changes. Write only inside docs/design/screens/booking/.
- `node .claude/scripts/design/audit-screens.mjs --screens booking --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
