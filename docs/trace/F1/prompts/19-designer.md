# 19 · designer · F1 · directions fix dir-d (round 1)

Stage: directions (ui-research C12: a failing batch goes back to its producers once)

Inputs:
- docs/design/reviews/directions.md (round 1 verdict; findings R1, R2 and R4 are yours)
- docs/design/mockups/dir-d/book.html and mockup.css (your files, as committed)
- docs/design/directions.json (`dir-d`), docs/design/screens.json (`book`, state `clash`)
- docs/design/fixture/variants/clash-409.json
- docs/contracts/design-system.md (C3), docs/contracts/ui-research.md (C12)

Task:
- Fix only docs/design/mockups/dir-d/book.html and mockup.css. Keep the direction, the regions and their order.
- R1: show the server's `problem.detail` from clash-409.json word for word in the clash panel. A heading of the
  screen's own may stay, but it must not replace or reword the detail.
- R2: mark every component that `screens.json` lists for each clash-state region with `data-comp="<id> · <tier> ·
  <state>"` and its `k-<id>` root class (design-system C3), so each region's components can be traced.
- R4: the label over the alternatives must match the order shown (the API's order, by kind); drop or reword
  "Nearest first".
- Then shoot it: `node .claude/scripts/design/shots.mjs --page docs/design/mockups/dir-d/book.html --out
  docs/design/mockups/shots/dir-d-book-1440.png --width 1440`, and look at the shot.

Reply: one JSON object as your agent file says.
