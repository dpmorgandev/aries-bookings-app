# 56 · reviewer · F1 · screens admin design-review

Stage: screens, wave admin (screens C5, C6; the review after each wave), the fix pass after round 7 (FAIL)

Inputs:
- docs/design/reviews/screens-admin.md (round 7 verdict, findings R1–R13)
- docs/trace/F1/findings/6.json and docs/design/signoff.md (the "D1 amendment" after W2): what was amended
- docs/design/screens/{activity,admin-resources,admin-resource,admin-users,admin-bookings,admin-utilisation}/*.html
  and their _shots/<state>-{1440,390}.png
- docs/trace/F1/prompts/51-designer.md … 55-designer.md (the fix pass)
- docs/design/screens/audit.json (audit-screens over the wave: 9/9)
- docs/design/screens.json (the six entries, amended), docs/design/page-directions.md, docs/design/flows.md
- docs/design/fixture/seed.json, derived.json, variants/, docs/design/screens/_fixed-copy.txt
- docs/design/directions.json (`dir-e`), docs/design/signoff.md (D2, D3)
- docs/contracts/screens.md, docs/contracts/design-system.md (C9 voice), docs/contracts/ui-research.md (C6 states),
  docs/contracts/api-contract.md (C8: halfEmpty)

Task:
- Run `design-review` over the admin wave as one batch: node F1, round 8, head_sha
  646c77c2f870eb4efe050420c38a6816d5351e2c.
- First say, for each of R1–R13, fixed, partly fixed or not fixed, with file and line. R9 was not acted on: say
  whether api-contract C8 settles it.
- Then check every state page of the six screens as before. Words: voice C9, buttons verb plus object, times and
  dates UX-1. Facts: every name, figure, time, date and email traces to the fixture or the fixed-copy list. States:
  each page holds exactly the regions screens.json gives that state. Coverage: every region's req and every flow
  step these screens own is visible.
- A finding names screen, state, file and line. Words, facts, states and coverage only; never taste.

Reply: one JSON object as your agent file says.
