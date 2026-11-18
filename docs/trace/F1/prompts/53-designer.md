# 53 · designer · F1 · screens admin admin-users (review fix)

Stage: screens, wave admin, the fix pass after design-review round 7 (FAIL): docs/design/reviews/screens-admin.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment" after W2, docs/trace/F1/findings/6.json): re-read your screen's screens.json entry.

Inputs:
- docs/design/reviews/screens-admin.md (findings R3, R5, R6)
- docs/design/screens.json (`admin-users`, amended: success-banner on add-user and deactivate, add-user on `empty`, user-table on `success`, the `overflow` state removed)
- docs/design/fixture/variants/user-201.json, user-409.json, deactivate-ben.json, and seed.json
- docs/design/stylekit/components/success-banner/

Task:
- R3: violation draws variants/user-409: the 409 USER-1 detail word for word on Email and in the error summary.
  busy shows that same add (Grace Owusu, maya.chen@example.com) in flight, or the user-201 add; say which.
- success draws variants/user-201: Grace Owusu added, in a success-banner, with her new row in user-table.
- R5: confirm, busy and deactivated draw variants/deactivate-ben (reason "Left the company"); deactivated uses a
  success-banner and recounts "can sign in" from the seed plus that one write.
- R6: delete overflow.html and its shots; the state is gone from screens.json.
- empty shows the add form. Nothing else changes. Write only inside docs/design/screens/admin-users/.
- `node .claude/scripts/design/audit-screens.mjs --screens admin-users --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
