# 58 · designer · F1 · screens admin admin-resource (review fix, round 8)

Stage: screens, wave admin, the fix after design-review round 8 (FAIL): docs/design/reviews/screens-admin.md. David chose to fix only R6 on this screen.

Inputs:
- docs/design/reviews/screens-admin.md (finding R6)
- docs/design/stylekit/components/inline-alert/error.html; docs/design/screens/admin-resources/forbidden.html (how the sibling page draws its 403)

Task:
- R6: forbidden.html draws its 403 with the inline-alert error snippet in resource-form, as admin-resources/forbidden does,
  in place of the plain role="alert" paragraph.
- Nothing else changes. Write only inside docs/design/screens/admin-resource/.
- `node .claude/scripts/design/audit-screens.mjs --screens admin-resource --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
