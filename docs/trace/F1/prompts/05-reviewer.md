# 05 · reviewer · F1 · research design-review

Stage: research (ui-research C1 stage 1; the research review, ui-research C3)

Inputs:
- docs/design/research/competitors.md (CP)
- docs/design/research/component-inventory.md (CI)
- docs/design/research/patterns-accessibility.md (PA)
- docs/design/research/data-states.md (DT)
- docs/contracts/ui-research.md (C2 scope rows and entry format, C3 the review, C6 the states vocabulary)
- docs/contracts/data-model.md, docs/contracts/api-contract.md, docs/contracts/assistant.md (the DT sources)

Task:
- Run `design-review` over the four files as one batch: node F1, round 1, head_sha
  19fa44634344a2c7cb47360f76e501a00a1b5016.
- Check, per ui-research C3: every C2 scope row covered by its file; every entry has a source, a `Fetched:` date
  where required (not for DT), a quote or plain observation under `Seen:`, and a `→` implication naming requirement
  IDs; IDs match `^(CP|CI|PA|DT)-\d+$` and are unique per file; the seeds CP-1…6 and PA-1…5 are present; no
  invented fact (a fact not seen must be marked `search-only` or `NEEDS CLARIFICATION`); no direction, style,
  palette, type face or mood named. For DT, check each `Seen:` against the cited contract item or requirement ID.
  Every CI entry cites the CP entries it compares; a CI citing a product with no CP entry is a finding.
- Findings name the file and line. `rules_checked` lists the requirement IDs whose implications you checked.

Reply: one JSON object as your agent file says.
