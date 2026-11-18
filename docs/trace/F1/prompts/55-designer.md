# 55 · designer · F1 · screens admin admin-utilisation (review fix)

Stage: screens, wave admin, the fix pass after design-review round 7 (FAIL): docs/design/reviews/screens-admin.md. The catalogue was amended first (docs/design/signoff.md "D1 amendment" after W2, docs/trace/F1/findings/6.json): re-read your screen's screens.json entry.

Inputs:
- docs/design/reviews/screens-admin.md (finding R2; R9 is not acted on: api-contract C8 defines halfEmpty)
- docs/design/screens.json (`admin-utilisation`, amended: skeleton on insights)
- docs/design/stylekit/components/skeleton/

Task:
- R2: loading shows the skeleton snippet in insights, aria-busy on the region, in place of the empty ranking lists.
- Nothing else changes. Write only inside docs/design/screens/admin-utilisation/.
- `node .claude/scripts/design/audit-screens.mjs --screens admin-utilisation --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
