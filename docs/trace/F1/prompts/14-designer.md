# 14 · designer · F1 · directions dir-c

Stage: directions (ui-research C12; gate D2)

Inputs:
- docs/design/directions.json: direction `dir-c` only (written by the creative-director, checked by check.mjs)
- docs/design/screens.json (entry `book`), docs/design/page-directions.md (entry `book`), docs/design/flows.md
  (FL-2, FL-3): signed at D1
- docs/design/fixture/seed.json, derived.json, variants/clash-409.json: every name, time and number comes from these
- docs/contracts/ui-research.md (C12), docs/contracts/design-system.md (C2 token names, C4 pairs)

Task:
- Run `interface-craft` with direction `dir-c` and draw the canary screen `book` in its `clash` state: the rules
  panel, the clash named (resource and interval), and the alternatives that `variants/clash-409.json` returns.
  Every region of `book` that `screens.json` lists for the `clash` state, in its order, each with `data-region`
  and `data-req` as in `screens.json`.
- Write only docs/design/mockups/dir-c/book.html and docs/design/mockups/dir-c/mockup.css. Static: no script, no
  external URL, no image. Dark theme only, colours from `dir-c`'s `derivedStyle.palette` as custom properties.
  Dates dd/mm/yyyy, times 24-hour (UX-1).
- Drawn for 1440 wide; it must not break at narrower widths, but only 1440 is shot.
- Make `dir-c`'s `signatureMove` visible, its `toneRegister` heard in the copy, and its `excludes` absent.

Reply: one JSON object as your agent file says.
