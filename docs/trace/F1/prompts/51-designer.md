# 51 · designer · F1 · screens admin admin-resources (review fix)

Stage: screens, wave admin, the fix pass after design-review round 7 (FAIL): docs/design/reviews/screens-admin.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment" after W2, docs/trace/F1/findings/6.json): re-read your screen's screens.json entry.

Inputs:
- docs/design/reviews/screens-admin.md (findings R4, R13)
- docs/design/screens.json (`admin-resources`, amended: success-banner on add-resource and catering-items, field on catering-items, add-resource on `empty`, resource-table on `success`, form.location)
- docs/design/fixture/variants/resource-201.json, resource-409.json, catering-retire.json, and seed.json
- docs/design/stylekit/components/success-banner/, field/

Task:
- R4: violation draws variants/resource-409: the 409 RES-1 detail word for word in the error summary and on Name.
- R13: success shows one write only: the room added from variants/resource-201 (Richmond), in a success-banner,
  with resource-table showing its new row. busy is that same add in flight. Draw the catering retire
  (variants/catering-retire, Fruit bowl retired) only where a state's regions allow it without a second write; if no
  state can hold it, say so in notes.
- The catering menu's "New menu item" uses the field snippet. The add form gains Location. empty shows the add form.
- Nothing else changes. Write only inside docs/design/screens/admin-resources/.
- `node .claude/scripts/design/audit-screens.mjs --screens admin-resources --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
