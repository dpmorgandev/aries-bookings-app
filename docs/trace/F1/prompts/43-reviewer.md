# 43 · reviewer · F1 · screens member design-review

Stage: screens, wave member (screens C5, C6; the review after each wave), the fix pass after round 5 (FAIL)

Inputs:
- docs/design/reviews/screens-member.md (round 5 verdict, findings R1–R11)
- docs/trace/F1/findings/5.json and docs/design/signoff.md ("D1 amendment" after W1 review): what was amended
- docs/design/screens/{sign-in,find,book,my-bookings,booking,not-found}/*.html and their _shots/<state>-{1440,390}.png
- docs/trace/F1/prompts/38-designer.md … 42-designer.md (the fix pass)
- docs/design/screens/audit.json (audit-screens over the wave: 9/9)
- docs/design/screens.json (the six entries, amended), docs/design/page-directions.md, docs/design/flows.md
- docs/design/fixture/seed.json, derived.json, variants/, docs/design/screens/_fixed-copy.txt
- docs/design/directions.json (`dir-e`), docs/design/signoff.md (D2, D3)
- docs/contracts/screens.md, docs/contracts/design-system.md (C9 voice), docs/contracts/ui-research.md (C6 states)

Task:
- Run `design-review` over the member wave as one batch: node F1, round 6, head_sha
  8a0b7e9fb1eb44aa09328e8591fb8d8192bcd248.
- First say, for each of R1–R11, fixed, partly fixed or not fixed, with file and line.
- Then check every state page of the six screens as before. Words: voice C9, buttons verb plus object, times and
  dates UX-1. Facts: every name, figure, time, date and email traces to the fixture or the fixed-copy list, and each
  violation really breaks that resource's seed constraint. States: each page holds exactly the regions
  screens.json gives that state. Coverage: every region's req and every flow step these screens own is visible.
- A finding names screen, state, file and line. Words, facts, states and coverage only; never taste.

Reply: one JSON object as your agent file says.
