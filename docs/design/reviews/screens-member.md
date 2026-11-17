# Screens review · member wave (W1)

Round 5 · reviewer prompt docs/trace/F1/prompts/37-reviewer.md · verdict docs/trace/F1/verdicts/5-reviewer.json

```json
{
  "schema_version": 1,
  "agent": "reviewer",
  "node": "F1",
  "round": 5,
  "head_sha": "4b16f418a7e34c8ad4d5478a9c3c0a6caad9db06",
  "verdict": "FAIL",
  "rules_checked": [
    "USER-2",
    "USER-3",
    "UX-2",
    "RES-3",
    "UX-1",
    "CON-10",
    "UTIL-4",
    "AGENT-4",
    "BOOK-3",
    "API-2",
    "BOOK-2",
    "CON-1",
    "CON-2",
    "CON-3",
    "CON-4",
    "CON-5",
    "CON-6",
    "CON-7",
    "CON-8",
    "BOOK-1",
    "BOOK-9",
    "RES-4",
    "BOOK-10",
    "CON-9",
    "BOOK-6",
    "BOOK-4",
    "API-4",
    "BOOK-7",
    "BOOK-5",
    "BOOK-8",
    "AUDIT-2"
  ],
  "rules_missing": [
    "CON-6",
    "CON-7",
    "CON-8"
  ],
  "findings": [
    {
      "id": "R1",
      "rule_id": "CON-6",
      "severity": "P1",
      "file": "docs/design/screens/book/ready.html",
      "line": 90,
      "what": "book · rules-panel is tagged CON-6 CON-7 CON-8, but no book or find page shows a car or any car rule text (Drivers only, 30 min turnaround, car quota).",
      "why": "Coverage check (design-review §4; screens C3): every region's req must be visible on the page. Flow FL-7 (find → book → booking: driver rule, buffer clash, quota) has no drawn step on either screen. CON-7 and CON-8 are missing the same way. Root: every find and book state is drawn with a room, and the fixture has no car variant."
    },
    {
      "id": "R2",
      "rule_id": "UX-2",
      "severity": "P1",
      "file": "docs/design/screens/booking/loading.html",
      "line": 42,
      "what": "booking · loading: booking-detail shows only a plain <p role=status> 'Loading the booking…'. There is no skeleton and no spinner; the shot is an empty page with one line of text.",
      "why": "States check: loading must use skeleton in each loading region (screens C2; ui-research C6; web-architecture UX-2 asks for a skeleton or spinner). Root: screens.json booking-detail components (booking-card, status-tag, inline-alert) leave both out, so a redraw cannot fix this. Fixing it needs a screens.json change that David approves."
    },
    {
      "id": "R3",
      "rule_id": "UX-2",
      "severity": "P2",
      "file": "docs/design/screens/book/loading.html",
      "line": 46,
      "what": "book · loading: booking-form shows a spinner, not a skeleton.",
      "why": "screens C2 says loading uses skeleton. web-architecture allows a skeleton or a spinner, but screens.json booking-form lists spinner and not skeleton. This is a conflict between the docs, not a designer error."
    },
    {
      "id": "R4",
      "rule_id": "BOOK-2",
      "severity": "P2",
      "file": "docs/design/screens/_fixed-copy.txt",
      "line": 5,
      "what": "FL-2 step 6 (400 field error: end before start, off the 15-min grid) is drawn on no page; fixed copy 'Times are on the quarter hour' and 'Enter a date as dd/mm/yyyy' is unused.",
      "why": "Coverage check: every flow step these screens own should be visible. The screens.json state vocabulary has no 400 state, so this goes to the main session or David rather than a redraw."
    },
    {
      "id": "R5",
      "rule_id": "BOOK-4",
      "severity": "P2",
      "file": "docs/design/screens/booking/cancelled.html",
      "line": 47,
      "what": "FL-8 step 5 (cancel twice: an inline alert saying it is already cancelled) is not drawn. The cancelled state shows only the first cancel's 'Booking cancelled' notice.",
      "why": "Coverage check: flow steps owned by booking should be visible (flows.md FL-8). No listed state carries it, so this is P2."
    },
    {
      "id": "R6",
      "rule_id": "BOOK-3",
      "severity": "P2",
      "file": "docs/design/screens/book/violation.html",
      "line": 77,
      "what": "Field-level errors say only what failed ('Fails Max 4 h · Mon–Fri 08:00–19:00'), with no fix. The same wording is in out-of-hours.html:77 and overflow.html:80,87.",
      "why": "Voice, design-system C9: errors say what went wrong, then how to fix it. FL-2 says the field also says what to fix. The fix appears only in the error summary and the violation list."
    },
    {
      "id": "R7",
      "rule_id": "USER-2",
      "severity": "P2",
      "file": "docs/design/screens/sign-in/ready.html",
      "line": 45,
      "what": "Some buttons have a verb but no object: 'Sign in' (sign-in, all states) and 'Try again' (find/error.html:107, my-bookings/error.html:50, booking/error.html:49).",
      "why": "Voice, design-system C9: buttons start with a verb and name the object."
    },
    {
      "id": "R8",
      "rule_id": "BOOK-6",
      "severity": "P2",
      "file": "docs/design/screens/my-bookings/empty.html",
      "line": 44,
      "what": "my-bookings · empty says 'No bookings yet.' to Sam Okafor, who holds 114 bookings in seed.json. No active seed user has zero bookings.",
      "why": "Facts check: the page contradicts the fixture (screens C4). This is a fixture gap, since there is no empty variant or empty user, so it is not a redraw item."
    },
    {
      "id": "R9",
      "rule_id": "CON-4",
      "severity": "P2",
      "file": "docs/design/screens/find/out-of-hours.html",
      "line": 103,
      "what": "find · out-of-hours: the query 24/11 18:00–20:00 and its CON-4 message come from no fixture source. The breach itself is real against the 08:00–19:00 window.",
      "why": "Facts check: every time comes from seed, derived or the page's variant (screens C4), and find's data lists no out-of-hours variant. The audit's honesty check passes only because those times appear somewhere in the seed."
    },
    {
      "id": "R10",
      "rule_id": "BOOK-7",
      "severity": "P2",
      "file": "docs/design/screens/my-bookings/ready.html",
      "line": 201,
      "what": "my-bookings · ready: 'Check in to Hampstead' is an active button for a booking starting Wed 25/11/2026 09:00, two days after design now (23/11 10:00).",
      "why": "Facts and flows: FL-8 step 6 allows check-in only near the start. No seed booking for Sam starts near now, so the fixture cannot show this truthfully."
    },
    {
      "id": "R11",
      "rule_id": "RES-3",
      "severity": "P2",
      "file": "docs/design/screens/find/empty.html",
      "line": 112,
      "what": "The raw enum 'VideoConference' appears in visible copy: the empty-state sentence, the filter chips, the checkbox labels and the resource meta.",
      "why": "Voice, design-system C9: sentence case in the domain's words. A wording nit within the rules."
    }
  ],
  "notes": [
    "States: every listed state has its page on all six screens, and each page holds exactly the regions screens.json gives that state, in order, with matching data-req. I checked all 49 pages.",
    "Facts: I traced every name, seat count, title, time, date, catering item, plate, page count, cancel reason and release time to seed.json, derived.json or the variants. These include Sam 114 / Aisha 109 / Maya 111 / Tom 136 bookings, the past-list order, booking 820's catering and booking 740's cancellation. book/clash and booking/clash match clash-409 exactly, and each alternative is free in the seed. Every violation shown breaks its resource's seed constraint: Thames 5 h > 4 h, 16:00–21:00 past 19:00; Kew 7 h, 8 h notice < 24 h, 9 > 6 seats, 18:00–01:00 outside the window, crosses midnight.",
    "booking · ready: the ownership check holds (Jordan Lee views his own booking 820). Changes to someone else's booking appear only under the Admin shell (Priya), and the Member case is the forbidden state.",
    "book · out-of-hours reuses violations-422 and differs from violation only by leaving out catering. That is honest, since the fixture has only that one CON-4 variant.",
    "find · overflow shows all 6 rooms, the most the seed allows. A 60-result list is not possible for find with 9 resources.",
    "book · ready pre-fills the clash request (Thames 24/11 14:00–15:00), which find would not have offered; it is not a rule breach.",
    "Fixture gaps for the main session to rule on, not for a redraw: no car variant (R1), no out-of-hours query (R9), no user with zero bookings (R8), no 400 field-error state (R4), no booking near check-in (R10). R2 and R3 need a screens.json component change.",
    "I used audit.json only to locate pages; every check above comes from reading the pages, the fixture and two shots (book/clash-390, booking/loading-1440)."
  ]
}
```
