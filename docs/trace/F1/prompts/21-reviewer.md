# 21 · reviewer · F1 · directions design-review round 2

Stage: directions (ui-research C12; the review before gate D2), after the fix pass

Inputs:
- docs/design/reviews/directions.md (round 1 verdict, findings R1–R5)
- docs/design/directions.json (dir-a … dir-e; dir-b changed for R5)
- docs/design/mockups/dir-{a,b,c,d,e}/book.html and mockup.css; shots docs/design/mockups/shots/dir-{a..e}-book-1440.png
  (dir-d and dir-e changed)
- docs/design/screens.json (entry `book`, state `clash`), docs/design/page-directions.md (entry `book`)
- docs/design/fixture/seed.json, derived.json, variants/clash-409.json
- docs/contracts/ui-research.md (C11, C12), docs/contracts/design-system.md (C2, C3, C4, C9)

Task:
- Run `design-review` over the five directions and five mockups as one batch: node F1, round 4, head_sha
  130ce17603c586b6f9e25a15e6db829bc7ebca1c.
- The same checks as round 1 (ui-research C12). For each round 1 finding R1–R5, say in `notes[]` whether it is
  fixed. Any new finding names direction, file and line.
- Words, facts, states and coverage only; never taste.

Reply: one JSON object as your agent file says.
