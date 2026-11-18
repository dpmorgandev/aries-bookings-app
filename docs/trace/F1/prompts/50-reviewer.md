# 50 · reviewer · F1 · screens admin design-review

Stage: screens, wave admin (screens C5, C6; the review after each wave)

Inputs:
- docs/design/screens/{activity,admin-resources,admin-resource,admin-users,admin-bookings,admin-utilisation}/*.html
  and their _shots/<state>-{1440,390}.png
- docs/trace/F1/prompts/wave-admin-preamble.md and 44-designer.md … 49-designer.md (what the designers were told)
- docs/trace/F1/gates.log (the main session's looks at W2, including the redraw after the first look)
- docs/design/screens/audit.json (audit-screens over the wave: 9/9)
- docs/design/screens.json (the six entries), docs/design/page-directions.md, docs/design/flows.md
- docs/design/fixture/seed.json, derived.json, variants/, docs/design/screens/_fixed-copy.txt
- docs/design/directions.json (`dir-e`), docs/design/signoff.md (D2, D3)
- docs/design/reviews/screens-member.md (round 6: the W1 lessons this wave was told to carry)
- docs/contracts/screens.md, docs/contracts/design-system.md (C9 voice), docs/contracts/ui-research.md (C6 states)

Task:
- Run `design-review` over the admin wave as one batch: node F1, round 7, head_sha
  caff4f6b422069fecf9972ccc15f68bf37e3b6db.
- Check every state page of the six screens. Words: voice C9, buttons verb plus object, times and dates UX-1, no
  enum or code value in visible copy. Facts: every name, figure, count, time, date and email traces to the fixture
  or the fixed-copy list (recount the table and pagination counts, utilisation figures and activity counts from
  seed.json and derived.json). States: each page holds exactly the regions screens.json gives that state, and the
  shell's signed-in user matches who the page says is acting. Coverage: every region's req and every flow step
  these screens own (FL-11 … FL-17, and the activity flows) is visible, or named as a gap.
- Say for each where a page states copy as the API's words that no fixture variant holds.
- A finding names screen, state, file and line. Words, facts, states and coverage only; never taste.

Reply: one JSON object as your agent file says.
