# 20 · designer · F1 · directions fix dir-e (round 1)

Stage: directions (ui-research C12: a failing batch goes back to its producers once)

Inputs:
- docs/design/reviews/directions.md (round 1 verdict; finding R3 and the main session's look are yours)
- docs/design/mockups/dir-e/book.html and mockup.css (your files, as committed)
- docs/design/mockups/shots/dir-e-book-1440.png (the shot the main session looked at)
- docs/design/directions.json (`dir-e`), docs/design/screens.json (`book`, state `clash`)
- docs/contracts/design-system.md (C3), docs/contracts/ui-research.md (C12)

Task:
- Fix only docs/design/mockups/dir-e/book.html and mockup.css. Keep the direction, the regions and their order.
- R3: give each form field its own `field · pattern` instance (`data-comp` and `k-field` on the wrapper of label,
  control and hint), separate from the control's own `data-comp`.
- Look: the four alternative buttons read only "Book Thames" / "Book Kew"; give each a name that says the time
  ("Book Thames 13:00–14:00"), visible or as its accessible name, so no two buttons share a name.
- Look: a stray "—" ends the Booked row (the action cell); remove it or give the cell a meaning.
- Then shoot it: `node .claude/scripts/design/shots.mjs --page docs/design/mockups/dir-e/book.html --out
  docs/design/mockups/shots/dir-e-book-1440.png --width 1440`, and look at the shot.

Reply: one JSON object as your agent file says.
