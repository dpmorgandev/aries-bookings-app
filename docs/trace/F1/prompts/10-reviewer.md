# 10 · reviewer · F1 · research design-review round 2

Stage: research (ui-research C1 stage 1; the research review, ui-research C3), after the fix pass

Inputs:
- docs/design/research/competitors.md (CP), docs/design/research/component-inventory.md (CI),
  docs/design/research/patterns-accessibility.md (PA), docs/design/research/data-states.md (DT)
- docs/design/reviews/research.md (round 1 verdict, findings R1–R14)
- docs/contracts/ui-research.md (C2, C3, C6), docs/contracts/data-model.md, docs/contracts/api-contract.md,
  docs/contracts/assistant.md (the DT sources)

Task:
- Run `design-review` over the four files as one batch: node F1, round 2, head_sha
  75ce968cd02c4007190ce27579930401cdd220c8.
- The same checks as round 1 (ui-research C3): every C2 scope row covered; every entry has a source, `Fetched:`
  where required (not DT, not a gap entry), `Seen:`, and a `→` naming requirement IDs; IDs well formed and unique;
  seeds CP-1…6 and PA-1…5 present; no invented fact; no direction, style, palette, type face or mood.
- For each round 1 finding R1–R14, say in `notes[]` whether it is fixed. Any new finding names file and line.
  Two files that disagree about one fetched page is a finding.

Reply: one JSON object as your agent file says.
