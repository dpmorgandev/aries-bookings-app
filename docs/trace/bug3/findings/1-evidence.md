# bug3 finding 1 · evidence

Source: gate g2, HEAD 33f0564, 2026-11-22. Command, in `src/Aries.Bookings.Web`:
`npx -y -p node@24 npm test -- --reporters=default --reporters=json --output-file=../../artifacts/test-results/web.json`

```text
2026-11-22T14:34:46Z · g1 · npm run build (node@24) · exit 0 · HEAD 33f0564
2026-11-22T14:34:57Z · g2 · dotnet test --project tests/Aries.Bookings.Architecture.Tests (  total: 43  failed: 0  succeeded: 43 ) · exit 0 · HEAD 33f0564
2026-11-22T14:35:23Z · g2 · npm test -- --reporters=json (node@24) ( Tests  7 failed | 640 passed (647) ) · exit 1 · HEAD 33f0564
```

The seven failures, each `Error: Test timed out in 5000ms.`:

- USER-2 · an unknown resource id shows the not-found message (10351ms), app.routes.spec.ts
- A11Y-1 · F6-5.1 · with 6 upcoming and 111 past, two pagers… (8987ms), my-bookings.spec.ts
- AGENT-4 · in the signed proposal state's data, exactly one [data-region="proposal"] exists… (8244ms), assistant-panel.follow.spec.ts
- UTIL-4 · a failed nudge read, then a 409 BOOK-1… (10098ms), book.nudge-states.spec.ts
- BOOK-4 · a 422 BOOK-4 (an admin's cancel with no reason)… (5588ms), booking.spec.ts
- USER-2 · on /admin/resources only Resources carries aria-current="page" (6059ms), shell.spec.ts
- UTIL-2 · Status Confirmed asks for the API's Active… (8041ms), admin-bookings.spec.ts

Context, from gates.log:
- `npm test` (no reporter flags) passed 647/647 on node 24 at 14:26:49Z (green-web) and at about 14:31Z (refactor-web).
- The refactor commit 33f0564 changed only `features/assistant/assistant-chat.ts`.
- Five of the seven failing files were not changed by this node.

Reports: `findings/1-evidence/webtest.log`, `findings/1-evidence/web.json`.
