# 17 · reviewer · F1 · directions design-review

Stage: directions (ui-research C11–C12; the review before gate D2)

Inputs:
- docs/design/directions.json (dir-a … dir-e)
- docs/design/mockups/dir-{a,b,c,d,e}/book.html and mockup.css; shots docs/design/mockups/shots/dir-{a..e}-book-1440.png
- docs/design/screens.json (entry `book`, state `clash`), docs/design/page-directions.md (entry `book`): signed at D1
- docs/design/fixture/seed.json, derived.json, variants/clash-409.json
- docs/contracts/ui-research.md (C11, C12), docs/contracts/design-system.md (C2, C4)

Task:
- Run `design-review` over the five directions and the five mockups as one batch: node F1, round 3, head_sha
  093b45d8b6140e4f9379f950b83ba33698ab409e.
- Per ui-research C12: voice against each direction's `toneRegister` and `excludes`; every name, time and figure
  from the fixture; the `clash` state drawn as `variants/clash-409.json` says; every region `screens.json` lists for
  `book` in `clash` present, in order, with `data-region` and `data-req`; static, dark only, dd/mm/yyyy and 24-hour.
- Name each finding by direction, file and line. Two mockups that treat the server's `problem.detail` differently
  (shown word for word, or rewritten) is a question to record in `notes[]`, with which one the contracts support.
- Words, facts, states and coverage only; never taste.

Reply: one JSON object as your agent file says.
