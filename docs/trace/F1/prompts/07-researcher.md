# 07 · researcher · F1 · research b-component-inventory (fix, round 1)

Stage: research (ui-research C2 row `component-inventory.md`, C3: a failing file goes back to its researcher once)

Inputs:
- docs/design/reviews/research.md (the round 1 verdict; findings R1, R2, R3, R4, R5, R11, R12 are yours)
- docs/design/research/component-inventory.md (your file, as committed)
- docs/design/research/competitors.md (now complete: CP-1…CP-14; read it first)
- docs/contracts/ui-research.md (C2)

Task:
- Rewrite docs/design/research/component-inventory.md (Write the whole file; you have no Edit). Keep every ID.
- R1, R2, R4: each CI entry cites the CP entries for the products it compares. Map Envoy to its CP entries
  (CP-8, CP-9), fleetster to CP-11, Microsoft Places to CP-10, and so on, from competitors.md. Remove every
  "no CP entry yet" line.
- R3: EROAD BookIt has no CP entry and stays out of the product set. Remove its comparisons from CI-9, CI-12,
  CI-23 and the header (use fleetster, CP-11, where a fleet comparison is needed and was seen), or mark the remaining
  claim `NEEDS CLARIFICATION`.
- R5 and R11: where your entry and the CP entry disagree about one page (CI-6 vs CP-11 on the fleetster quote; CI-17
  vs CP-3 on Robin's auto-release), re-fetch the page with WebFetch and write what it shows. If you can't fetch it,
  remove the quote marks and mark the claim `search-only`.
- R12: CI-5's implication names the wrong rule (CON-6 is who may book). Name the right IDs, or none.
- No design proposed. Every entry keeps Source, Fetched, Seen, →.

Reply: one JSON object as your agent file says.
