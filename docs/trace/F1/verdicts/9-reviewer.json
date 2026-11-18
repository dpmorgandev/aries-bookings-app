{
  "schema_version": 1,
  "agent": "reviewer",
  "node": "F1",
  "round": 9,
  "head_sha": "744c285daeab823d75e314205ea8601fb57ac436",
  "verdict": "FAIL",
  "rules_checked": [
    "AGENT-6",
    "AGENT-1",
    "AGENT-2",
    "AGENT-5",
    "AUDIT-3",
    "AGENT-3",
    "AGENT-4",
    "AGENT-7",
    "UX-2",
    "UX-1",
    "BOOK-1",
    "BOOK-9"
  ],
  "rules_missing": [
    "AGENT-7"
  ],
  "findings": [
    {
      "id": "R1",
      "rule_id": "AGENT-4",
      "severity": "P1",
      "file": "docs/design/screens/assistant/success.html",
      "line": 121,
      "what": "success: the find page under the panel says Kew is 'Free 14:00–15:00', '1 room free' (l.97) and offers 'Book Kew, 6 seats' (l.125). Beside it the card says Kew 14:00–15:00 is Booked (l.159-161).",
      "why": "Facts check (screens C4): the page contradicts assistant-confirmed, the variant it draws. Its response is a Confirmed booking plus openBooking, which assistant C7 says opens the booking card. The main session's look named this at gates.log:22 and it is still there at HEAD. The variant names no page and gives bookingId null, so this is a fixture gap that should have been named, not drawn as stale."
    },
    {
      "id": "R2",
      "rule_id": "AGENT-7",
      "severity": "P1",
      "file": "docs/design/screens/assistant/proposal.html",
      "line": 159,
      "what": "FL-10 steps 1-3 are on no page: no change or cancel proposal naming a booking with old and new times, no Dismiss outcome. Every card is 'New booking'; clash draws a new booking, not a move.",
      "why": "Coverage check (design-review 4): the screen owns FL-10 (screens.json assistant.flows). AGENT-7 shows only as a data-req tag; no page shows the assistant moving or cancelling anything. In W1 a missing step was P2 because its req still showed as rule text. Here nothing shows the req. Root cause: no variant holds a ChangeBooking or CancelBooking proposal."
    },
    {
      "id": "R3",
      "rule_id": "AGENT-3",
      "severity": "P2",
      "file": "docs/design/screens/assistant/proposal.html",
      "line": 164,
      "what": "proposal and busy (busy.html:164): the second proposal button is a bare 'Dismiss' with no object. The Confirm button beside it names its object ('Confirm booking').",
      "why": "Voice check (design-system C9: buttons start with a verb and name the object; the W1 lesson in the wave preamble). P2 because the signed kit snippet proposal-card/proposed and assistant C5.3 both say 'Dismiss'. That conflict is David's to settle at D4."
    },
    {
      "id": "R4",
      "rule_id": "AGENT-3",
      "severity": "P2",
      "file": "docs/design/screens/assistant/clash.html",
      "line": 220,
      "what": "clash (and violation.html:164): after a failed confirmation (409/422) the card's status reads 'Refused', the kit's word for an expired AGENT-3 proposal.",
      "why": "Facts check: assistant C5.4 says a confirmation rule failure leaves the proposal 'Failed'. Prompt 60 says a 409 is a clash, not a rule refusal. No variant gives the post-confirmation proposal status, and the kit has no failed state."
    },
    {
      "id": "R5",
      "rule_id": "AGENT-2",
      "severity": "P2",
      "file": "docs/design/screens/assistant/violation.html",
      "line": 152,
      "what": "violation: a second 'Assistant' bubble carries the API's CON-6 detail (l.155). No assistant turn in assistant-refused says it; the variant holds it only as the problem's words.",
      "why": "Facts check (the task asks where a page states copy as the assistant's words that no variant holds). Assistant C5.6 sends the confirmation outcome to the model only with the next user turn, so the assistant has not said this. The words themselves match the variant and are quoted once."
    },
    {
      "id": "R6",
      "rule_id": "AGENT-4",
      "severity": "P2",
      "file": "docs/design/screens/assistant/success.html",
      "line": 163,
      "what": "success: the confirmed card links 'Open in my bookings' to /bookings (the list). FL-9 step 3 asks for success with a link to the booking itself.",
      "why": "Coverage check: FL-9 step 3. assistant-confirmed gives booking id null and openBooking null, so no link to the booking can be drawn. This is a fixture gap to name, the same cause as R1."
    },
    {
      "id": "R7",
      "rule_id": "AUDIT-3",
      "severity": "P2",
      "file": "docs/design/screens/assistant/member-own.html",
      "line": 237,
      "what": "FL-19 step 3 not drawn as written: member-own asks 'What did I cancel last week?', so no page shows a member asking about others and getting only their own. Step 1 not drawn.",
      "why": "Coverage check: the screen owns FL-19. Step 1 (an admin asking who cancelled the Board Room) is on no page. Step 2 (the filtered Activity link, l.252) and the cited entry [A1] are drawn and trace to seed activity 933 and booking 740. The gap comes from the variant's message, not from the drawing."
    },
    {
      "id": "R8",
      "rule_id": "AUDIT-3",
      "severity": "P2",
      "file": "docs/design/screens/assistant/member-own.html",
      "line": 250,
      "what": "member-own: the [A1] citation links to /activity?entry=933. answer.html:428 links [U1] with a resourceId query param that no contract names.",
      "why": "Assistant C7.2: each ref links to its entry at /activity?entryId=, or to its utilisation row. The kit's citation-list snippet also uses ?entry=, so this is a kit/contract mismatch to settle at D4. It is not visible copy."
    }
  ],
  "notes": [
    "head_sha: the prompt gave 8d99fd8, but the stop hook says HEAD is 744c285 ('design(F1): W3 review prompt', a prompt-only commit after 8d99fd8). This verdict uses HEAD. The review read the design files, which that commit does not touch.",
    "I checked all 12 pages. Each listed state has its page and there are no extra pages. The regions on each page are exactly those screens.json gives that state, in order, with matching data-req: no-key = panel-header + composer; answer and member-own add citations; proposal, busy, success, violation and clash add proposal. chat-log is on every state except no-key. audit.json is 9/9.",
    "Page under the panel: ready, thinking, misunderstood, error, no-key, violation, clash and success use find/ready. proposal and busy use find/proposal, with the highlighted Kew card and 'Proposed by the assistant: 14:00–15:00' (AGENT-4 highlightSlot). answer uses admin-utilisation/ready and member-own uses my-bookings/ready. data-comp positions match the W1/W2 pages line for line. Region tags on the page under were removed, as data-under requires.",
    "Shell user matches the actor: Priya Shah · Admin on answer (actor U1), Jordan Lee · Member on violation (actor U4), Sam Okafor elsewhere (assistant-confirmed, assistant-clash and assistant-member-own name U2; proposal, misunderstood, no-key and error name no actor).",
    "Facts traced word for word: proposal, misunderstood, answer ([U1], label, 56%/27% = derived 0.557/0.269), member-own ([A1]), refused (summary, 2 / 5 seats, CON-6 detail; Jordan has no driver flag in seed, so CON-6 really fails), and clash (assistant-clash reply; the 409 detail appears once; four alternatives with seats 8, 8, 8, 6 as clash-409). no-key panelText and error detail match their variants, curly apostrophes included. 'Open until 10:10' = expiresAt 10:10Z (GMT).",
    "States: busy shows 'Confirming…' disabled with aria-busy, the same verb as 'Confirm booking'. thinking shows the thinking message with aria-busy and 'Sending…' on the busy send button. error is an inline-alert with 'Send message again'. no-key uses the off snippet and hides the input (AGENT-6). There is exactly one primary button per state.",
    "Not findings, for D4: (a) every page pastes assistant-panel 'side (1440)'. The 'sheet (390)' snippet is never used, because one file serves both widths. The 390 shots render it as a full sheet, but a parity spec keyed on data-comp will only ever see 'side'. (b) violation's page under is find with Sam's room search while Jordan asks for a car; assistant-refused names no page. (c) The proposal reply 'Shall I book it?' and the misunderstood reply are the fixture's words, a little off C9's 'I'll book…, Confirm?' register. (d) 'Sources · 1 entry' labels a utilisation row (kit wording). (e) /utilisation versus the shell's /admin/utilisation is already on the D4 list (F1/7). (f) panel-header lists app-shell and assistant-panel, which sit around the region rather than inside it, as page-header does on other screens; the audit accepts it.",
    "The F1/7 lesson was applied: refs U1/A1, data-under on every state, and assistant-clash drawn as given, with the clash-panel stacked inside the side panel at 1440 (clash-1440.png). The success page-under mismatch from the same look (gates.log:22) was left as it was (R1).",
    "The chat log scrolls inside the panel, so I read the HTML for everything below each shot's fold. I looked at three shots: clash-1440, clash-390 and success-1440."
  ]
}
