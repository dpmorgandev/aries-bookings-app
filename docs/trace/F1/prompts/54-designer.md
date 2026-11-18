# 54 · designer · F1 · screens admin admin-bookings (review fix)

Stage: screens, wave admin, the fix pass after design-review round 7 (FAIL): docs/design/reviews/screens-admin.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment" after W2, docs/trace/F1/findings/6.json): re-read your screen's screens.json entry and docs/contracts/ui-research.md C6 (new state `reject`).

Inputs:
- docs/design/reviews/screens-admin.md (findings R7, R8, R10)
- docs/design/screens.json (`admin-bookings`, amended: state `reject` on page-header, booking-table, approvals; approvals + confirm-dialog, textarea, rule-chip; cancel-any + success-banner)
- docs/design/fixture/variants/cancel-828.json, reject-pending.json, overflow.json, and seed.json
- docs/design/stylekit/components/confirm-dialog/, textarea/, rule-chip/, success-banner/

Task:
- R7: confirm, busy and cancelled draw variants/cancel-828 (Thames, Wed 25/11/2026 15:00–17:00, Ben Carter, reason
  "Client postponed"); cancelled uses a success-banner.
- R8: overflow's rows and its pagination line agree: sort the rows by start and label the page they really are.
- R10: draw the new state admin-bookings · reject (docs/design/screens/admin-bookings/reject.html) from
  variants/reject-pending: the reason-required dialog open over the table, its reason filled from the variant.
  CON-9 shows as a rule chip on approvals. Regions exactly as screens.json gives `reject`.
- One filled button per state; danger beside a plain safe action.
- Nothing else changes. Write only inside docs/design/screens/admin-bookings/; delete any helper script before you reply.
- `node .claude/scripts/design/audit-screens.mjs --screens admin-bookings --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
