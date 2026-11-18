# Research review (ui-research C3)

Round 1 · reviewer · head 19fa446 · verdict **FAIL** · receipt `docs/trace/F1/verdicts/1-reviewer.json`, copied
verbatim below. Each failing file goes back to its researcher once (prompts 06–09).

```json
{
  "schema_version": 1,
  "agent": "reviewer",
  "node": "F1",
  "round": 1,
  "head_sha": "19fa44634344a2c7cb47360f76e501a00a1b5016",
  "verdict": "FAIL",
  "rules_checked": [
    "USER-1",
    "USER-2",
    "USER-3",
    "RES-1",
    "RES-2",
    "RES-3",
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
    "CON-10",
    "CON-11",
    "BOOK-1",
    "BOOK-2",
    "BOOK-3",
    "BOOK-4",
    "BOOK-5",
    "BOOK-6",
    "BOOK-7",
    "BOOK-8",
    "BOOK-9",
    "BOOK-10",
    "UTIL-1",
    "UTIL-2",
    "UTIL-3",
    "UTIL-4",
    "AGENT-1",
    "AGENT-2",
    "AGENT-3",
    "AGENT-4",
    "AGENT-5",
    "AGENT-6",
    "AGENT-7",
    "AUDIT-1",
    "AUDIT-2",
    "AUDIT-3",
    "AUDIT-4",
    "API-2",
    "API-4",
    "API-5",
    "UX-1",
    "UX-2",
    "A11Y-1",
    "DATA-2",
    "HAND-4"
  ],
  "rules_missing": [],
  "findings": [
    {
      "id": "R1",
      "rule_id": "RES-3",
      "severity": "P1",
      "file": "docs/design/research/component-inventory.md",
      "line": 38,
      "what": "CI-5, CI-14, CI-17, CI-22 and CI-28 say Envoy has no CP entry and cite CP-1, CP-3 or CP-6 instead. CP-8 and CP-9 are the Envoy entries, so these Envoy comparisons cite no Envoy CP entry.",
      "why": "Facts check (design-review 2) and ui-research C2 component-inventory row: each CI entry cites the CP entries it compares. The same miss is at lines 98, 118, 150 and 190."
    },
    {
      "id": "R2",
      "rule_id": "RES-3",
      "severity": "P1",
      "file": "docs/design/research/component-inventory.md",
      "line": 44,
      "what": "CI-6, CI-18 and CI-26 compare fleetster, say 'no CP entry yet' and cite no CP entry. CP-11 is fleetster (fleetster.net/corporate-carsharing).",
      "why": "ui-research C2 component-inventory row and design-review 2: each CI entry cites the CP entries it compares. The same miss is at lines 124 and 176."
    },
    {
      "id": "R3",
      "rule_id": "RES-3",
      "severity": "P1",
      "file": "docs/design/research/component-inventory.md",
      "line": 64,
      "what": "CI-9, CI-12 and CI-23 compare EROAD BookIt, which has no CP entry in competitors.md. The header (line 4) still lists it as a compared product.",
      "why": "Prompt and design-review 2: a CI entry citing a product with no CP entry is a finding. C2 scopes the inventory to 'those products', meaning the CP set. Also at lines 84 and 156."
    },
    {
      "id": "R4",
      "rule_id": "RES-1",
      "severity": "P1",
      "file": "docs/design/research/component-inventory.md",
      "line": 52,
      "what": "CI-7 compares Microsoft Places Finder and CI-28 (line 190) covers Microsoft Places, but both cite only CP-4 (Outlook Room Finder). CP-10, the Places entry, is not cited.",
      "why": "ui-research C2 component-inventory row: each entry cites the CP entries it compares. design-review severity: a missing citation is P1."
    },
    {
      "id": "R5",
      "rule_id": "RES-3",
      "severity": "P1",
      "file": "docs/design/research/component-inventory.md",
      "line": 44,
      "what": "CI-6 gives the fleetster corporate-carsharing category-availability text as a verbatim quote. CP-11 (competitors.md line 70) says the same URL gave only a page summary, not a verbatim quote.",
      "why": "ui-research C2: a fact not seen on a fetched page is marked, never stated. The two files contradict each other on one URL, so the quote stays unverified until it is re-fetched or marked."
    },
    {
      "id": "R6",
      "rule_id": "BOOK-1",
      "severity": "P1",
      "file": "docs/design/research/data-states.md",
      "line": 74,
      "what": "The → lines of DT-14 (line 74), DT-19 (line 99), DT-29 (line 149) and DT-36 (line 184) name no requirement ID. They cite only contract items, FL-3 or data-model references.",
      "why": "ui-research C2 entry format: the → line is one implication naming requirement IDs. design-review 2 Facts: every entry has an implication naming requirement IDs."
    },
    {
      "id": "R7",
      "rule_id": "CON-10",
      "severity": "P2",
      "file": "docs/design/research/competitors.md",
      "line": 88,
      "what": "The scope asks for strengths and weaknesses per product. No CP entry states them, and CP-14 defers them to 'what the entries above show'.",
      "why": "Coverage, ui-research C2 competitors row. Strengths and weaknesses are analysis of facts already seen, not an unseen fact, so NEEDS CLARIFICATION does not fit. P2 because the implications already imply some of them."
    },
    {
      "id": "R8",
      "rule_id": "RES-1",
      "severity": "P2",
      "file": "docs/design/research/competitors.md",
      "line": 5,
      "what": "The header calls CP-11 and CP-12 'a fleet and car-pool booker', but they are two vendors (fleetster and GPS Fleet). That makes seven products against the 4–6 in scope.",
      "why": "Coverage, ui-research C2 competitors row: 4–6 booking products, one of them a fleet or car-pool booker."
    },
    {
      "id": "R9",
      "rule_id": "UX-1",
      "severity": "P2",
      "file": "docs/design/research/patterns-accessibility.md",
      "line": 28,
      "what": "PA-4 says the fetch returned a paraphrase with one verbatim quote, yet it shows three quoted strings. A reader cannot tell which one is verbatim.",
      "why": "ui-research C2: Seen holds quoted observations, and a fact not seen verbatim must be marked. The quote marks overstate what was seen."
    },
    {
      "id": "R10",
      "rule_id": "AUDIT-3",
      "severity": "P2",
      "file": "docs/design/research/patterns-accessibility.md",
      "line": 141,
      "what": "PA-23 has Source 'NEEDS CLARIFICATION' but still gives Fetched 2026-11-17, though the entry says nothing was fetched on the topic.",
      "why": "ui-research C2 entry format: Source is a URL and Fetched is the date that URL was read. A gap entry should not claim a fetch date."
    },
    {
      "id": "R11",
      "rule_id": "BOOK-7",
      "severity": "P2",
      "file": "docs/design/research/component-inventory.md",
      "line": 118,
      "what": "CI-17 says Robin releases rooms with no check-in ('page description'). CP-3 (competitors.md line 22) says that wording was not seen on Robin's room-scheduling page and marks it search-only.",
      "why": "ui-research C2: an unseen fact is marked search-only. The two files disagree about the same product claim. The URLs differ slightly, so this is not proven invented."
    },
    {
      "id": "R12",
      "rule_id": "CON-6",
      "severity": "P2",
      "file": "docs/design/research/component-inventory.md",
      "line": 39,
      "what": "CI-5's implication cites CON-6 for hiding meeting names, a privacy control. CON-6 is who may book (roles and flags), not privacy.",
      "why": "ui-research C2: the → line names the requirement IDs the implication bears on. A mismatched ID misleads anyone tracing it later."
    },
    {
      "id": "R13",
      "rule_id": "RES-5",
      "severity": "P2",
      "file": "docs/design/research/data-states.md",
      "line": 54,
      "what": "DT-10 cuts for_user_id out of its quote of the data-model C6 Block check, then calls a block's for-user NEEDS CLARIFICATION. The check reads 'for_user_id, attendees null'.",
      "why": "design-review 2 Facts: each DT Seen is checked against its cited contract item. The elided quote raises a question the source already answers."
    },
    {
      "id": "R14",
      "rule_id": "CON-9",
      "severity": "P2",
      "file": "docs/design/research/data-states.md",
      "line": 79,
      "what": "DT-15 says Rejected is 'shown to the booker and admin after CON-9'. None of its cited sources (data-model C2, C7) says where Rejected is shown.",
      "why": "ui-research C2: a fact not in the source is marked, never stated. DT-16 (line 84) itself marks whether the booker sees the rejection as NEEDS CLARIFICATION."
    }
  ],
  "notes": [
    "Web facts in CP, CI and PA were not re-fetched (the reviewer has no web tool). They were checked for presence of Source, Fetched, Seen and →, for marking, and for agreement between files. R5 and R11 are where two files disagree about the same page.",
    "The seeds CP-1 to CP-6 and PA-1 to PA-5 are present by ID, and the CP titles match the seed list in the component-inventory.md header. Verbatim match to the seeds in the spec was not checked, because docs/specs is off-limits.",
    "IDs match ^(CP|CI|PA|DT)-\\d+$ and are unique in every file: CP-1..14, CI-1..28, PA-1..23, DT-1..48. No direction, style, palette, typeface or mood is proposed; colour words appear only as observations of competitors (CP-4, CI-2, CI-5).",
    "Scope coverage: CI covers all eight component types. PA covers typed dd/mm/yyyy (PA-4, PA-6, PA-7) and 24-hour time (PA-8), tables, charts, assistant conventions (cite and undo marked NEEDS CLARIFICATION in PA-23), busy and loading, and WCAG 2.2 AA. DT covers all twelve named states.",
    "Every DT Seen quote was checked against data-model C2-C10, api-contract C1-C11, assistant C4-C11, screens C4 and ui-research C5-C7, and matched apart from R13 and R14.",
    "Likely cause of R1-R4: the component-inventory.md header (lines 3-7) shows CI was written in parallel with CP, without CP's final product list. The fix pass should map the CI entries onto CP-8 to CP-12, and either add an EROAD CP entry or drop EROAD.",
    "Real contract gaps that DT surfaced for the main session (not defects in the research): the wire Booking status Active|Pending|Cancelled differs from the domain statuses (DT-14, DT-15); Rejected is missing from the status-tag roster (DT-15); the nudge threshold is '< 0.5' in data-model C9 but '≤ 50%' in api-contract C8.4 (DT-29); the assistant UI routes /search and /utilisation differ from ui-research C5's /find and /admin/utilisation (DT-42)."
  ]
}
```

## Round 2

Round 2 · reviewer · head 75ce968 · verdict **PASS** (four P2 findings, none blocking) · receipt
`docs/trace/F1/verdicts/2-reviewer.json`, copied verbatim below. The P2s (CP-11 vs CI-6 on one fleetster quote,
CP-4 vs CI-2 on a legend, CI's header claim about URLs, DT-47's → line) are left as found: C3 sends a file back
once, and round 2 passed.

```json
{
  "schema_version": 1,
  "agent": "reviewer",
  "node": "F1",
  "round": 2,
  "head_sha": "75ce968cd02c4007190ce27579930401cdd220c8",
  "verdict": "PASS",
  "rules_checked": [
    "USER-1",
    "USER-2",
    "USER-3",
    "RES-1",
    "RES-2",
    "RES-3",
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
    "CON-10",
    "CON-11",
    "BOOK-1",
    "BOOK-2",
    "BOOK-3",
    "BOOK-4",
    "BOOK-5",
    "BOOK-6",
    "BOOK-7",
    "BOOK-8",
    "BOOK-9",
    "BOOK-10",
    "UTIL-1",
    "UTIL-2",
    "UTIL-3",
    "UTIL-4",
    "AGENT-1",
    "AGENT-2",
    "AGENT-3",
    "AGENT-4",
    "AGENT-5",
    "AGENT-6",
    "AGENT-7",
    "AUDIT-1",
    "AUDIT-2",
    "AUDIT-3",
    "AUDIT-4",
    "API-2",
    "API-4",
    "API-5",
    "UX-1",
    "UX-2",
    "A11Y-1",
    "DATA-2",
    "HAND-4"
  ],
  "rules_missing": [],
  "findings": [
    {
      "id": "R1",
      "rule_id": "RES-3",
      "severity": "P2",
      "file": "docs/design/research/competitors.md",
      "line": 72,
      "what": "CP-11 calls the fleetster category-availability text a page summary, not verbatim. CI-6 (line 43) and CI-9 (line 63) quote the same URL word for word after a re-fetch.",
      "why": "Facts check (design-review 2), ui-research C2, and the prompt: two files that disagree about one fetched page is a finding. P2 because the stale side (CP-11) claims less than was seen, so no unmarked fact is stated."
    },
    {
      "id": "R2",
      "rule_id": "A11Y-1",
      "severity": "P2",
      "file": "docs/design/research/competitors.md",
      "line": 30,
      "what": "CP-4 calls the Outlook colour text a 'Scheduling Assistant legend'. CI-2 (component-inventory.md line 19) says the same page has no separate legend component.",
      "why": "Prompt: two files that disagree about one fetched page is a finding. It matters to the inventory because whether a legend exists is a component fact. P2 because the colour facts agree."
    },
    {
      "id": "R3",
      "rule_id": "RES-3",
      "severity": "P2",
      "file": "docs/design/research/component-inventory.md",
      "line": 6,
      "what": "The header says entries note a URL that differs from the CP entry's. CI-3, CI-7, CI-11, CI-14, CI-18, CI-22, CI-26 and CI-27 use other URLs and do not say so.",
      "why": "ui-research C2: each CI entry cites the CP entries it compares, and the file's own claim about that is untrue. P2 because the citations are there; only the promised note on the URL is missing."
    },
    {
      "id": "R4",
      "rule_id": "API-4",
      "severity": "P2",
      "file": "docs/design/research/data-states.md",
      "line": 239,
      "what": "DT-47's → line names no ID of its own. Its only ID, AUDIT-2, is inside a data-model C10 quote. API-4, the entry's source and subject, is not named.",
      "why": "ui-research C2 entry format: the → line is one implication naming requirement IDs. This is the same kind of miss as round 1 R6. P2 because an ID string is present."
    }
  ],
  "notes": [
    "R1 fixed: CI-5, CI-14, CI-17, CI-22 and CI-28 now cite the Envoy entries CP-8 and CP-9.",
    "R2 fixed: CI-6, CI-18 and CI-26 now cite CP-11 for fleetster.",
    "R3 fixed: EROAD BookIt is gone from the header and from every entry. CI-9, CI-12 and CI-23 are now fleetster entries citing CP-11.",
    "R4 fixed: CI-7 cites CP-4 and CP-10, and CI-28 cites CP-10.",
    "R5 fixed on the CI side: CI-6 records a re-fetch of the corporate-carsharing URL and quotes the exact words. CP-11 was not updated, so the two files still disagree. That is new finding R1 (P2).",
    "R6 fixed: the → lines of DT-14, DT-19, DT-29 and DT-36 now name requirement IDs (BOOK-4, BOOK-10, CON-7, CON-9, BOOK-7; BOOK-1, BOOK-9; UTIL-4; AUDIT-2, BOOK-10, AUDIT-1, USER-2).",
    "R7 fixed: CP-15 adds strengths and weaknesses per product, each resting on named CP entries.",
    "R8 fixed: the header now counts six products, with fleetster (CP-11) as the one fleet booker. CP-12 is marked as extra evidence and not counted.",
    "R9 fixed: PA-4 now puts quote marks only on verbatim words. The paraphrase is labelled, and the unseen points are marked search-only.",
    "R10 fixed: PA-23 no longer has a Fetched line.",
    "R11 fixed: CI-17 records the re-fetch of the /platform/room-scheduling URL and says CP-3 fetched a different URL where that sentence was not seen. The files now agree.",
    "R12 fixed: CI-5 no longer cites CON-6. It marks the privacy control NEEDS CLARIFICATION, with no matching requirement ID.",
    "R13 fixed: DT-10 quotes the data-model C6 Block check in full. It matches data-model.md line 98: for_user_id, attendees null and reason not null.",
    "R14 fixed: DT-15 no longer says where Rejected is shown. It marks where and to whom as NEEDS CLARIFICATION.",
    "Re-checked across the batch: IDs match ^(CP|CI|PA|DT)-\\d+$ and are unique (CP-1..15, CI-1..28, PA-1..23, DT-1..48). Seeds CP-1..6 and PA-1..5 are present by ID. Every entry has Source, Seen and →. Fetched is present wherever it is required and absent from DT and from PA-23. No direction, style, palette, typeface or mood is proposed.",
    "C2 scope coverage: CP has six products, with screens, flows, availability, admin, assistant and strengths and weaknesses. Booking-form fields and visual style are marked NEEDS CLARIFICATION in CP-14. CI covers all eight component types. PA covers typed dd/mm/yyyy (PA-4, PA-6, PA-7), 24-hour time (PA-8), tables, charts, propose and confirm, busy and loading, and WCAG 2.2 AA; cite and undo are marked NEEDS CLARIFICATION in PA-23. DT covers all twelve named states.",
    "The DT quotes changed this round (DT-10, DT-14, DT-15, DT-19, DT-29, DT-36) were checked against data-model.md and api-contract.md, and they match. DT-14 drops '(aggregate root)' from the data-model C2 row without an ellipsis, which does not change the meaning.",
    "CP-15's Seen line holds no quote ('No new fact'), because the entry is analysis of CP-1 to CP-13. It has every required line, so it is not raised as a finding.",
    "Web facts were not re-fetched (the reviewer has no web tool). Agreement between files was checked by reading every CP and CI entry that shares a product or URL. R1 and R2 are the disagreements left.",
    "The contract gaps from round 1 are still open for the main session and are carried in DT-14, DT-15, DT-29 and DT-42: the wire status list differs from the domain list; Rejected is missing from the status-tag roster; the nudge threshold is < 0.5 in one contract and <= 50% in another; and the assistant routes differ from ui-research C5's."
  ]
}
```
