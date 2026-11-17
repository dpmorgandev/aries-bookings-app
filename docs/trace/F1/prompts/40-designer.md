# 40 · designer · F1 · screens member find (review fix)

Stage: screens, wave member, the fix pass after design-review round 5 (FAIL): docs/design/reviews/screens-member.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment", docs/trace/F1/findings/5.json): re-read your screen's screens.json entry and docs/contracts/ui-research.md C6 (new states `invalid`, `already-cancelled`).

Inputs:
- docs/design/reviews/screens-member.md (findings R7, R9, R11)
- docs/design/screens.json (`find`, amended)
- docs/design/fixture/variants/find-out-of-hours.json

Task:
- R9: find · out-of-hours draws its query from variants/find-out-of-hours (Room, Tue 24/11/2026 18:00–20:00, 6,
  Screen; no results; the room window from `roomWindow`).
- R11: feature names in words ("Video conference") in visible copy: chips, checkbox labels, card meta, the
  empty-state sentence. `value` and `name` attributes may keep the enum.
- R7: "Try again" on find · error names its object ("Search again").
- Nothing else changes. Write only inside docs/design/screens/find/.
- `node .claude/scripts/design/audit-screens.mjs --screens find --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
