# 62 · reviewer · F1 · screens assistant design-review

Stage: screens, wave assistant (screens C5, C6; the review after each wave)

Inputs:
- docs/design/screens/assistant/*.html and their _shots/<state>-{1440,390}.png (the chat log scrolls inside the
  panel, so a shot shows only its top; read the HTML for the rest)
- docs/trace/F1/prompts/wave-assistant-preamble.md, 59-designer.md and 60-designer.md (what the designer was told)
- docs/trace/F1/findings/7.json and docs/design/signoff.md (the D1 amendments before and after W3, D3 re-signed after W3)
- docs/trace/F1/gates.log (the main session's looks at W3)
- docs/design/screens/audit.json (audit-screens over the wave: 9/9)
- docs/design/screens.json (the `assistant` entry, amended), docs/design/page-directions.md, docs/design/flows.md
- docs/design/fixture/seed.json, derived.json, variants/ (proposal, misunderstood, no-key, clash-409 and the six
  assistant-* variants), docs/design/screens/_fixed-copy.txt
- docs/design/directions.json (`dir-e`), docs/design/signoff.md (D2, D3)
- docs/design/reviews/screens-member.md and screens-admin.md (the W1 and W2 lessons this wave was told to carry)
- docs/contracts/screens.md, docs/contracts/design-system.md (C9 voice), docs/contracts/ui-research.md (C6 states),
  docs/contracts/assistant.md (replies, proposals, citations, uiActions, AGENT-6), docs/contracts/api-contract.md

Task:
- Run `design-review` over the assistant wave as one batch: node F1, round 9, head_sha
  8d99fd8e25487abb371f94593b4757534ebbc081.
- Check all 12 state pages. Words: voice C9 (the assistant says what it will do, then asks), buttons verb plus
  object, times and dates UX-1, no enum or code value in visible copy. Facts: every reply, proposal summary, citation
  label, problem detail, name, time and figure traces word for word to its variant, seed.json or derived.json, or to
  the fixed-copy list; the shell user is the variant's actor. States: each page holds exactly the regions
  screens.json gives that state; the page under the panel (`data-under`) is that screen as W1 or W2 drew it.
  Coverage: every region's req and every flow step this screen owns (FL-9, FL-10, FL-17 step 4, FL-19) is visible,
  or named as a gap.
- Say where a page states copy as the API's or assistant's words that no fixture variant holds.
- A finding names state, file and line. Words, facts, states and coverage only; never taste.

Reply: one JSON object as your agent file says.
