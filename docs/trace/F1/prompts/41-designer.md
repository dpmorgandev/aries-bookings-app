# 41 · designer · F1 · screens member my-bookings (review fix)

Stage: screens, wave member, the fix pass after design-review round 5 (FAIL): docs/design/reviews/screens-member.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment", docs/trace/F1/findings/5.json): re-read your screen's screens.json entry and docs/contracts/ui-research.md C6 (new states `invalid`, `already-cancelled`).

Inputs:
- docs/design/reviews/screens-member.md (findings R7, R8, R10)
- docs/design/screens.json (`my-bookings`, amended)
- docs/design/fixture/seed.json: Sam's new booking, Focus Pod 1, Mon 23/11/2026 10:15–11:15 ("Interview prep"),
  15 min after design now; variants/empty-bookings.json

Task:
- R10: ready and busy draw check-in for Sam's Focus Pod 1 booking at 10:15 today (starts in 15 min), not Hampstead on
  Wednesday. Upcoming now holds this booking too: recount from the seed on every state that shows Sam's list.
- R8: empty draws from variants/empty-bookings (design-only: a member with no bookings is not in the seed); keep the
  empty-state copy, and name no figure that contradicts the seed.
- R7: "Try again" on error names its object ("Load my bookings again").
- Nothing else changes. Write only inside docs/design/screens/my-bookings/.
- `node .claude/scripts/design/audit-screens.mjs --screens my-bookings --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
