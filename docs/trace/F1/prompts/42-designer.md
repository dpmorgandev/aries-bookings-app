# 42 · designer · F1 · screens member sign-in (review fix)

Stage: screens, wave member, the fix pass after design-review round 5 (FAIL): docs/design/reviews/screens-member.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment", docs/trace/F1/findings/5.json).

Inputs:
- docs/design/reviews/screens-member.md (finding R7)

Task:
- R7: the form's "Sign in" names its object ("Sign in with email") on all four states; busy reads "Signing in…".
- Nothing else changes. Write only inside docs/design/screens/sign-in/.
- `node .claude/scripts/design/audit-screens.mjs --screens sign-in --shots` must exit 0.

Reply: one JSON object as your agent file says.
