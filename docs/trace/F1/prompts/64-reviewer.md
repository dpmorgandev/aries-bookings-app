# 64 · reviewer · F1 · screens assistant design-review

Stage: screens, wave assistant (screens C5, C6; the review after each wave), the fix pass after round 9 (FAIL)

Inputs:
- docs/design/reviews/screens-assistant.md (round 9 verdict, findings R1–R8)
- docs/trace/F1/findings/8.json and docs/design/signoff.md (the D1 amendment after round 9): what was amended
- docs/design/screens/assistant/*.html (13 states, `change` new) and their _shots/<state>-{1440,390}.png (the chat
  log scrolls inside the panel; read the HTML for what is below a shot's fold)
- docs/trace/F1/prompts/63-designer.md (the fix pass); docs/trace/F1/gates.log (the look after it)
- docs/design/screens/audit.json (audit-screens over the wave: 9/9)
- docs/design/screens.json (the `assistant` entry, amended), docs/design/page-directions.md, docs/design/flows.md
- docs/design/fixture/seed.json, derived.json, variants/ (assistant-confirmed, assistant-change and the rest),
  docs/design/screens/_fixed-copy.txt
- docs/design/directions.json (`dir-e`), docs/design/signoff.md (D2, D3)
- docs/contracts/screens.md, docs/contracts/design-system.md (C9 voice), docs/contracts/ui-research.md (C6 states,
  `change`), docs/contracts/assistant.md

Task:
- Run `design-review` over the assistant wave as one batch: node F1, round 10, head_sha
  932deb9018061303652830532b2390219f35ac0d.
- First say, for each of R1, R2 and R6, fixed, partly fixed or not fixed, with file and line. R3, R4, R5, R7 and R8
  were sent to D4 by David: do not raise them again unless the fix pass made them worse.
- Then check every state page as before, `change` included. Words: voice C9, buttons verb plus object, times and
  dates UX-1. Facts: every reply, summary, label, name, time and figure traces to the fixture or the fixed-copy
  list. States: each page holds exactly the regions screens.json gives that state. Coverage: every region's req and
  every flow step this screen owns is visible.
- A finding names state, file and line. Words, facts, states and coverage only; never taste.

Reply: one JSON object as your agent file says.
