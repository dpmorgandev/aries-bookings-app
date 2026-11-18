# 37 · reviewer · F1 · screens member design-review

Stage: screens, wave member (screens C5, C6; the review after each wave), after redraws 1 and 2

Inputs:
- docs/design/screens/{sign-in,find,book,my-bookings,booking,not-found}/*.html and their _shots/<state>-{1440,390}.png
- docs/design/screens/<id>/prompt.md for each of the six (what each designer was asked), and
  docs/trace/F1/prompts/33-designer.md … 36-designer.md (the redraws)
- docs/design/screens/audit.json (audit-screens over the wave: 9/9)
- docs/design/screens.json (the six entries), docs/design/page-directions.md, docs/design/flows.md
- docs/design/fixture/seed.json, derived.json, variants/, docs/design/screens/_fixed-copy.txt
- docs/design/directions.json (`dir-e`), docs/design/signoff.md (D2, D3)
- docs/contracts/screens.md, docs/contracts/design-system.md (C9 voice), docs/contracts/ui-research.md

Task:
- Run `design-review` over the member wave as one batch: node F1, round 5, head_sha
  4b16f418a7e34c8ad4d5478a9c3c0a6caad9db06.
- Check every state page of the six screens. Words: voice C9, buttons verb plus object, times and dates UX-1.
  Facts: every name, figure, time, date and email traces to the fixture or the fixed-copy list, and each
  violation really breaks that resource's seed constraint. States: each page holds exactly the regions
  screens.json gives that state. Coverage: every region's req and every flow step these screens own is visible.
- A finding names screen, state, file and line. Words, facts, states and coverage only; never taste.

Reply: one JSON object as your agent file says.
