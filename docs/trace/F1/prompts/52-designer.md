# 52 · designer · F1 · screens admin admin-resource (review fix)

Stage: screens, wave admin, the fix pass after design-review round 7 (FAIL): docs/design/reviews/screens-admin.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment" after W2, docs/trace/F1/findings/6.json): re-read your screen's screens.json entry.

Inputs:
- docs/design/reviews/screens-admin.md (findings R1, R11, R12)
- docs/design/screens.json (`admin-resource`, amended: skeleton on resource-form and utilisation-summary, inline-alert and error-summary on resource-form, error-summary on constraints, button and success-banner on retire, field on block)
- docs/design/fixture/variants/block-res5.json (detail now pluralised), retire-res2.json, and seed.json
- docs/design/stylekit/components/skeleton/, error-summary/, inline-alert/, success-banner/, field/

Task:
- R1: loading shows the skeleton snippet in resource-form and utilisation-summary, aria-busy on the region.
- R12: violation uses error-summary with links to the failing fields; error uses inline-alert.
- R11: the block impact lede uses block-res5's detail word for word (it now reads "1 booking on Board Room clashes…").
- Retire: preview shows the retire control as a button in the retire region (one filled button per state still holds);
  success uses success-banner for the retire result. Block labels use the field snippet.
- Nothing else changes. Write only inside docs/design/screens/admin-resource/.
- `node .claude/scripts/design/audit-screens.mjs --screens admin-resource --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
