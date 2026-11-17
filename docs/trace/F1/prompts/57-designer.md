# 57 · designer · F1 · screens admin admin-bookings (review fix, round 8)

Stage: screens, wave admin, the fix after design-review round 8 (FAIL): docs/design/reviews/screens-admin.md. David chose to fix only R1 on this screen.

Inputs:
- docs/design/reviews/screens-admin.md (finding R1)
- docs/design/fixture/seed.json (the Kew block, row 0818: its start and end display forms)

Task:
- R1: the Kew block row reads as one day, "Mon 30/11/2026 · 08:00–19:00", but the seed runs it to 02/12/2026 19:00.
  On every page that shows that row (busy, confirm, cancelled, reject and any other), show its real start and end
  dates and times, in UX-1 form, so the row says it spans three days.
- Nothing else changes. Write only inside docs/design/screens/admin-bookings/.
- `node .claude/scripts/design/audit-screens.mjs --screens admin-bookings --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
