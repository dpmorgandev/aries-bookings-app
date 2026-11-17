{
  "schema_version": 1,
  "agent": "reviewer",
  "node": "F1",
  "round": 7,
  "head_sha": "caff4f6b422069fecf9972ccc15f68bf37e3b6db",
  "verdict": "FAIL",
  "rules_checked": [
    "AUDIT-1",
    "AUDIT-2",
    "AUDIT-4",
    "API-4",
    "UX-1",
    "UX-2",
    "RES-1",
    "RES-2",
    "RES-4",
    "RES-5",
    "CON-1",
    "CON-2",
    "CON-3",
    "CON-4",
    "CON-5",
    "CON-6",
    "CON-7",
    "CON-8",
    "CON-9",
    "CON-11",
    "UTIL-1",
    "UTIL-2",
    "UTIL-3",
    "UTIL-4",
    "AGENT-5",
    "USER-1",
    "USER-3",
    "BOOK-4"
  ],
  "rules_missing": [],
  "findings": [
    {
      "id": "R1",
      "rule_id": "RES-1",
      "severity": "P1",
      "file": "docs/design/screens/admin-resource/loading.html",
      "line": 46,
      "what": "admin-resource · loading: resource-form (line 46) and utilisation-summary (line 70) are aria-busy with no skeleton, only disabled fields and 'Loading…' text.",
      "why": "States check: a loading page must show a skeleton (W1 round 5 R2/R3, round 6 note). Root cause: screens.json lists no skeleton for these regions, the same gap W1 R2 closed by amending screens.json."
    },
    {
      "id": "R2",
      "rule_id": "UTIL-3",
      "severity": "P1",
      "file": "docs/design/screens/admin-utilisation/loading.html",
      "line": 148,
      "what": "admin-utilisation · loading: the insights region is aria-busy but has no skeleton, only empty lists with '· Loading' text. The table (line 78) does use the data-table loading pattern.",
      "why": "States check: loading must use a skeleton, as in W1. screens.json gives insights no skeleton component, a kit and screens gap that gates.log line 17 also names."
    },
    {
      "id": "R3",
      "rule_id": "USER-1",
      "severity": "P2",
      "file": "docs/design/screens/admin-users/violation.html",
      "line": 49,
      "what": "admin-users · violation: 'This email is already used by another user. Enter a different email.' (lines 49 and 61) is shown as the API's 409 words, but no fixture variant holds them.",
      "why": "API words check: copy stated as the API's words must trace to a variant or _fixed-copy.txt. This is a fixture gap: there is no USER-1 conflict variant."
    },
    {
      "id": "R4",
      "rule_id": "RES-1",
      "severity": "P2",
      "file": "docs/design/screens/admin-resources/violation.html",
      "line": 50,
      "what": "admin-resources · violation: 'A room called Thames already exists. Give this room another name.' (lines 50 and 57) is shown as an API refusal that no variant holds.",
      "why": "API words check: no fixture variant carries a duplicate-name refusal. Thames is a real seed room, but the error wording and the rule behind it are the designer's, not the fixture's."
    },
    {
      "id": "R5",
      "rule_id": "USER-3",
      "severity": "P2",
      "file": "docs/design/screens/admin-users/deactivated.html",
      "line": 42,
      "what": "admin-users · deactivated shows Ben Carter deactivated and '6 of 8 can sign in' (lines 42, 49-50, 109-113). In seed.json Ben is active; the only deactivated user is Lucy Evans.",
      "why": "Facts check: every name and count must trace to the seed or a variant. No variant holds Ben's deactivation, so this post-write state is a fixture gap."
    },
    {
      "id": "R6",
      "rule_id": "UX-2",
      "severity": "P2",
      "file": "docs/design/screens/admin-users/overflow.html",
      "line": 119,
      "what": "admin-users · overflow reads '1–8 of 8 users · page 1 of 1'. Nothing overflows: there is no second page and no long value beyond ready.",
      "why": "States check: the overflow state should show overflow. With 8 seed users and no user overflow variant, the fixture cannot drive this state."
    },
    {
      "id": "R7",
      "rule_id": "BOOK-4",
      "severity": "P2",
      "file": "docs/design/screens/admin-bookings/cancelled.html",
      "line": 117,
      "what": "admin-bookings · cancelled shows booking 828 cancelled by Priya with reason 'Client postponed' (lines 117-124 and 275). In seed.json 828 is Confirmed, and no variant holds the cancel.",
      "why": "Facts check: this post-write state has no fixture source. The reason text is reused from seed booking 005, not from a variant for 828."
    },
    {
      "id": "R8",
      "rule_id": "UX-2",
      "severity": "P2",
      "file": "docs/design/screens/admin-bookings/overflow.html",
      "line": 117,
      "what": "admin-bookings · overflow: 60 rows in variant ID order (778-838 less 818), dates jumping 20/11, 02/10, 30/09, yet line 101 says '1–60 of 838 · page 1 of 14' of a start-sorted list.",
      "why": "Facts check: rows and pagination must agree. Page 1 of a start-sorted list cannot hold these rows; ready sorts page 1 by start. The order comes from overflow.json, not from a sort."
    },
    {
      "id": "R9",
      "rule_id": "UTIL-3",
      "severity": "P2",
      "file": "docs/design/screens/admin-utilisation/ready.html",
      "line": 193,
      "what": "The half-empty definition 'Booked half their open hours or more, with under half the seats used' is stated as fact. Neither the contracts nor derived.json define the threshold.",
      "why": "Facts check: every figure must trace to the fixture. derived.json lists the halfEmpty resources but not the rule that picks them, so the copy states a threshold no source gives."
    },
    {
      "id": "R10",
      "rule_id": "CON-9",
      "severity": "P2",
      "file": "docs/design/screens/admin-bookings/pending.html",
      "line": 147,
      "what": "FL-16 reject-with-reason is not drawn: no page shows the reason dialog after 'Reject Board Room booking'. Line 143 also gives CON-9 as plain text, not as a rule chip.",
      "why": "Coverage check: every flow step these screens own should be visible. The rejection-reason step is named only in prose ('A rejection asks for a reason'), so it is a missing flow step (P2, as in W1)."
    },
    {
      "id": "R11",
      "rule_id": "RES-5",
      "severity": "P2",
      "file": "docs/design/screens/admin-resource/preview.html",
      "line": 307,
      "what": "The block impact lede '1 booking on Board Room clashes with this block…' rewrites the variants/block-res5 detail, which says '1 booking(s)…'. The page shows wording the API will not send.",
      "why": "API words check: what the API says must match the variant. Either the variant's wording changes, or the page is not the API's words. gates.log lines 17-18 carry this for D4."
    },
    {
      "id": "R12",
      "rule_id": "RES-1",
      "severity": "P2",
      "file": "docs/design/screens/admin-resource/violation.html",
      "line": 48,
      "what": "admin-resource · violation: '2 fields to fix' is a plain role=alert line with no links to the fields; admin-resources · violation (line 47) uses error-summary with links.",
      "why": "States check: the same violation state should hold the same summary on both resource pages. This one cannot move focus to the failing fields. The likely root is the kit and screens gap gates.log line 17 names (admin regions lack error-summary)."
    },
    {
      "id": "R13",
      "rule_id": "RES-4",
      "severity": "P2",
      "file": "docs/design/screens/admin-resources/success.html",
      "line": 100,
      "what": "admin-resources · success shows Fruit bowl retired and the caption '5 · 1 retired' (line 103), and line 47 shows Van added. busy shows 'none retired'. No variant holds either write.",
      "why": "Facts check: post-write states must trace to a variant. Two different successes on one page also leave it unclear which single write this state shows."
    }
  ],
  "notes": [
    "States: every region tag on all pages of the six screens matches screens.json for its state, in order, with matching data-req. Shells: Priya Shah · Admin everywhere except activity/member-own, admin-resources/forbidden and admin-resource/forbidden, which show Sam Okafor · Member, as they should. admin-resource has no aria-current, which is right because it is not in the nav. Busy pages show the write control disabled with aria-busy: Adding resource…, Retiring…, Cancelling…, Setting driver flag for Jordan Lee…, Adding user…, Deactivating Ben Carter….",
    "Facts recounted from seed.json. Activity: 969 entries, '1–25 of 969 · page 1 of 39'. Overflow: Priya 151, '51–75 of 151 · page 3 of 7'. member-own: Sam 135, '1–25 of 135 · page 1 of 6', and all 25 sentences are Sam Okafor's. admin-bookings: 838 bookings, '1–25 of 838 · page 1 of 34'; the last page 826–838 holds the last 13 by start; Pending 1 (821). admin-users: '7 of 8 can sign in · 2 drivers'. admin-resources: '9 resources · 6 rooms, 3 cars'. admin-utilisation ready matches derived.json in every percentage, hour and count, and in the peak-hours grid. The empty period 21–22/11 really has no bookings.",
    "admin-resource: the preview CON-1 rows (822 3.5 h, 826 3 h, 831 Thames 4 h) match preview-con11. The retire list of 5 future Board Room bookings (820, 821, 822, 826, 833) matches the seed. confirm, busy and success match retire-res2: Hampstead, 819 and 830, 'Floor L3 closing for refurbishment'. The block clash on 826 matches block-res5.",
    "Words: buttons are a verb plus an object (Save the rules anyway, Retire Hampstead, Keep Hampstead, Load users again, Load utilisation again, Filter activity). 'Try again' appears only inside alert sentences. 'VideoConference' and 'Admin' appear only in value attributes. The visible channel label 'UI' renders the seed value 'Ui' and is not an enum leak.",
    "Kit gaps from gates.log line 17 stand for D4: filter-bar has no primary submit, and admin regions lack skeleton, error-summary and success-banner. R1, R2 and R12 are the visible effect. The 'of 837' snippet text does not reach these pages, which say 838.",
    "I took evidence only from the pages, seed.json, derived.json, the variants and _fixed-copy.txt. I did not use audit.json 9/9 as evidence. I did not trace FL-18/19 step by step beyond the regions and states that carry them."
  ]
}
