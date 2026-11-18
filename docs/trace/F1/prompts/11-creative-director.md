# 11 · creative-director · F1 · directions

Stage: directions (ui-research C11; gate D2 follows the mockups, C12–C13)

Inputs:
- docs/design/research/competitors.md (CP), docs/design/research/component-inventory.md (CI),
  docs/design/research/patterns-accessibility.md (PA), docs/design/research/data-states.md (DT): reviewed, round 2 PASS
- docs/design/flows.md, docs/design/screens.json, docs/design/components.md, docs/design/page-directions.md: signed at
  D1 (docs/design/signoff.md)
- docs/contracts/ui-research.md (C11), docs/contracts/design-system.md (C2 token names, C4 contrast pairs)

Task:
- Run `creative-direction` and write docs/design/directions.json with exactly five directions, ids `dir-a`, `dir-b`,
  `dir-c`, `dir-d`, `dir-e` (David at D1: five directions, each mocked on one screen).
- Concept before layout: five governing ideas first, five different answers, then the rest of each direction.
- `layoutArchetype` and `toneRegister` distinct across all five; they must also differ in idea, not only in palette.
- Dark theme only: every palette sets every colour token of design-system C2 for the dark theme, and `aaPairs`
  covers every design-system C4 pair at its minimum on the dark backgrounds, with the ratio computed from the hex.
- Each direction will be drawn on one canary screen only: `book` in its `clash` state at 1440 (the rules panel,
  the clash named, the alternatives). Make each `signatureMove` visible on that screen.
- Every claim cited to research IDs (at least four per direction); at least three excludes each. No vendor's look,
  name or branding; the app gets a plain product name.

Reply: one JSON object as your agent file says.
