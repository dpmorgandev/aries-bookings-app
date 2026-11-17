# Directions review (ui-research C12)

## Round 1

Round 1 (verdict 3) · reviewer · head 093b45d · verdict **FAIL** (R1 P1; R2–R5 P2) · receipt
`docs/trace/F1/verdicts/3-reviewer.json`, copied verbatim below. Back to the producers once: dir-d (R1, R2, R4), dir-e
(R3, and the main-session look: four alternative buttons share one name), the creative-director for dir-b (R5).

```json
{
  "schema_version": 1,
  "agent": "reviewer",
  "node": "F1",
  "round": 3,
  "head_sha": "093b45d8b6140e4f9379f950b83ba33698ab409e",
  "verdict": "FAIL",
  "rules_checked": [
    "BOOK-1",
    "BOOK-9",
    "BOOK-2",
    "BOOK-3",
    "CON-1",
    "CON-2",
    "CON-3",
    "CON-4",
    "CON-5",
    "CON-6",
    "CON-7",
    "CON-8",
    "CON-10",
    "UX-1",
    "UX-2"
  ],
  "rules_missing": [],
  "findings": [
    {
      "id": "R1",
      "rule_id": "BOOK-1",
      "severity": "P1",
      "file": "docs/design/mockups/dir-d/book.html",
      "line": 119,
      "what": "dir-d clash panel never shows problem.detail; lines 119-120 show a sentence the screen wrote ('Nothing was booked … your details are kept') where the server's detail belongs.",
      "why": "api-contract C2.4: every detail says what went wrong and how to fix it, and the UI shows it word for word. web-architecture C7: a 409 shows conflict and detail, and a screen never invents a rule's error message. DT-21. ui-research C12: clash drawn as the variant says."
    },
    {
      "id": "R2",
      "rule_id": "BOOK-9",
      "severity": "P2",
      "file": "docs/design/mockups/dir-d/book.html",
      "line": 46,
      "what": "dir-d has no data-comp and no k-* class in any region (m-* only). None of the 15 components screens.json lists for page-header, booking-form, rules-panel and clash-panel can be traced.",
      "why": "design-review coverage: every component a region lists sits inside it with data-comp (design-system C3). Without it, a D2 borrow of a dir-d region treatment (ui-research C13) cannot be mapped to kit components."
    },
    {
      "id": "R3",
      "rule_id": "BOOK-3",
      "severity": "P2",
      "file": "docs/design/mockups/dir-e/book.html",
      "line": 45,
      "what": "dir-e booking-form has no 'field · pattern' data-comp: k-field is merged onto the date, time, number and text field instances, so the listed field component is unmarked.",
      "why": "design-review coverage: every component the booking-form region lists (field among them) is inside it with data-comp, as screens.json lists."
    },
    {
      "id": "R4",
      "rule_id": "BOOK-9",
      "severity": "P2",
      "file": "docs/design/mockups/dir-d/book.html",
      "line": 135,
      "what": "'Nearest first.' heads all four alternatives, but Kew 14:00–15:00, the same time as the request, comes last, after Thames 12:45–13:45. The label claims an order the list does not follow.",
      "why": "api-contract C2.5 orders alternatives by kind (nearest same-resource slots, then other resources). The words have to match what is shown (design-review: Words and Facts)."
    },
    {
      "id": "R5",
      "rule_id": "API-2",
      "severity": "P2",
      "file": "docs/design/directions.json",
      "line": 99,
      "what": "dir-b signatureMove puts each rule and refusal ID first in a left gutter; on 422 violations that puts the ID before the words. The mockup draws it ID-first on the 409 (book.html:99).",
      "why": "design-system C9: violations give the rule in words first, then its ID as a rule-chip. web-architecture C7: every violation is shown as 'detail · RULE-ID'. If dir-b is picked, its signature conflicts with both for the violation state."
    }
  ],
  "notes": [
    "problem.detail question (ui-research C12): dir-a (book.html:126), dir-b (:104), dir-c (:114) and dir-e (:97) show the server's detail word for word. dir-d (:119-120) replaces it with a sentence the screen wrote. The contracts support word for word: api-contract C2.4 ('the UI shows it verbatim'), web-architecture C7 (409 shows conflict and detail; 'A screen never invents an error message for a rule'), research DT-21 ('no screen writes its own'), and dir-b's own excludes. Recorded as R1.",
    "The voiceSample error lines of dir-a, dir-c, dir-d and dir-e are clash sentences written by the screen. Under web-architecture C7 the 409 sentence comes from the server. A D2 borrow of a voiceSample sets the register for screen copy only, never the clash or violation text. dir-b's sample follows the server's detail form.",
    "Rules panel: all five list one rule per line with its chip. design-system C9 says CON-10 rules join the API text values with ' · '. DT-12 supports a list of (ID, text) pairs. The five agree with each other, so this is for the kit (D3) to rule on, not a mockup finding.",
    "Components: no mockup draws a spinner, which is right because nothing is being saved in the clash state. app-shell wraps the page-header region in all five. form-with-aside wraps all three content regions in dir-a, dir-b and dir-e, and sits inside booking-form only in dir-c. Layout components cannot sit inside one region, but screens.json lists them on regions. The screens-wave parity specs need a ruling on this.",
    "dir-a's clash panel shows no BOOK-1 rule-chip. The clash-panel region in screens.json lists no rule-chip, and web-architecture C7 gives no chip for a 409, so this is not a finding. The book page-direction exclude ('an error that names no rule') is met in words only ('Thames is booked 14:00–15:00').",
    "Checked in all five mockups: the four clash-state regions (page-header, booking-form, rules-panel, clash-panel) appear in screens.json order with data-req exactly as listed. No region outside the clash state is drawn. Every name, time and seat count comes from seed.json, derived.json or clash-409.json. Sam Okafor is the variant's forUser. Thames is L4 with 8 seats; Kew has 6. The alternatives are 13:00, 15:00, 12:45 and Kew 14:00, in variant order. Counts '4 slots' and '5 rules apply' match the fixture. Tue 24/11/2026 is the seed's now + 1 day.",
    "UX-1 in all five: dates dd/mm/yyyy, times 24-hour, ranges with an en dash, 'Times are UK time' said once, and no native date or time inputs. In the clash state the Book control is not busy, which is correct for UX-2.",
    "All five are static: no script, no external URL, no font CDN. Each sets color-scheme dark with no light set, and each mockup.css palette equals its direction's derivedStyle.palette. No placeholder text, no exclamation marks, buttons start with a verb.",
    "Excludes checked against the drawn page. dir-a: the rail cannot be dragged, booked time is hatched and carries the word Booked, one day only, no buffer drawn. dir-b: rules printed rather than in tooltips, detail shown as sent, no pass ticks. dir-c: no dialog, nothing booked for the member, targets at least 24 px. dir-d: no optimistic Booked, the request stays filled in, links underlined, the outcome stays on the page. dir-e: rows rather than cards, every seat figure beside its boxes. Tone registers are met in the copy.",
    "directions.json: five directions, each with every field. layoutArchetype and toneRegister differ across all five. excludes 4-5 each. All 15 colour tokens set. 26 aaPairs each, covering design-system C4. Every citation and tension ID exists in research. Spot-checked one ratio by hand: dir-d --c-focus on --c-bg is 8.82 against 8.8 claimed. The rest are left to check.mjs C9.8.",
    "Harness: the design-review skill says directions are 'exactly three'. ui-research C11 and check.mjs C9.8 say five, so I reviewed against C11. The skill text is out of date; changing it is a /harness-change for David.",
    "Words, facts, states and coverage only. No taste judged."
  ]
}

```
