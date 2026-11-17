# 38 · designer · F1 · screens member book (review fix)

Stage: screens, wave member, the fix pass after design-review round 5 (FAIL): docs/design/reviews/screens-member.md. The catalogue and the fixture were amended first (docs/design/signoff.md "D1 amendment", docs/trace/F1/findings/5.json): re-read your screen's screens.json entry and docs/contracts/ui-research.md C6 (new states `invalid`, `already-cancelled`).

Inputs:
- docs/design/reviews/screens-member.md (findings R1, R3, R4, R6, R7, R11)
- docs/design/screens.json (`book`, amended), docs/design/flows.md (FL-2 step 6, FL-7 step 3)
- docs/design/fixture/variants/car-422.json, field-400.json, and seed.json (Jordan Lee, Pool Car 2, the car constraints)
- docs/design/stylekit/components/skeleton/, error-summary/, field/ (the invalid snippets), rules-preview/
- docs/design/screens/_fixed-copy.txt ("Times are on the quarter hour, e.g. 14:15", "Enter a date as dd/mm/yyyy")

Task:
- R1: redraw book · violation from variants/car-422: Jordan Lee (Member shell) asks for Pool Car 2, Tue 24/11/2026
  09:00–13:00 for 2, and is refused by CON-6. The rules panel shows Pool Car 2's rules from derived.rules, including
  Drivers only, 30 min turnaround and Up to 2 future car bookings each. The plate shows where the car is named.
- R4: draw the new state book · invalid (docs/design/screens/book/invalid.html) from variants/field-400: the 400
  errors keyed by `$.start` and `$.end`, in the error summary and on the Start and End fields; no rule chip
  (a 400 has no ruleId). Regions exactly as screens.json gives `invalid`.
- R3: book · loading shows `skeleton` in booking-form; the spinner stays only where a control is busy.
- R6: every field-level error says what failed, then how to fix it (as the violation details do), in violation,
  out-of-hours, overflow and invalid.
- R7 and R11 where they occur on book: buttons name their object; feature names in words ("Video conference"),
  never the enum.
- Nothing else changes. Write only inside docs/design/screens/book/.
- `node .claude/scripts/design/audit-screens.mjs --screens book --shots` must exit 0; open the shots you changed.

Reply: one JSON object as your agent file says.
