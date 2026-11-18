# 09 · researcher · F1 · research d-data-states (fix, round 1)

Stage: research (ui-research C2 row `data-states.md`, C3: a failing file goes back to its researcher once)

Inputs:
- docs/design/reviews/research.md (the round 1 verdict; findings R6, R13, R14 are yours)
- docs/design/research/data-states.md (your file, as committed)
- docs/contracts/ui-research.md (C2), docs/contracts/data-model.md, docs/contracts/api-contract.md,
  docs/contracts/assistant.md (your sources)

Task:
- Rewrite docs/design/research/data-states.md (Write the whole file; you have no Edit). Keep every ID. Make no web
  calls. Change only what the findings need, plus the one line you flagged yourself.
- R6: the `→` lines of DT-14, DT-19, DT-29 and DT-36 must name requirement IDs (e.g. BOOK-4, CON-9, BOOK-7 for the
  statuses; UTIL-4 for the nudge threshold; AUDIT-1, AUDIT-2 for the System actor). Your requirement rows are in
  docs/trace/F1/prompts/04-researcher.md.
- R13: DT-10 quotes data-model C6's Block check with `for_user_id` cut out. Quote it in full ("`kind='Block'` ⇒
  for_user_id, attendees null and reason not null") and drop the NEEDS CLARIFICATION it no longer needs.
- R14: DT-15 states where Rejected is shown, which no cited source says. Mark that part `NEEDS CLARIFICATION`.
- Your own note: DT-46's words "BST in summer" have no source. Remove them.
- No design proposed.

Reply: one JSON object as your agent file says.
