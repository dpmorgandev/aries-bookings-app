# bug3 finding 3 · evidence

Source: gate g4 (the rerun after finding 2), HEAD 88e769c (code as 33f0564), 2026-11-22T15:00:09Z. Command, in
`tests/Aries.Bookings.Web.UiCheck`: `npx -y -p node@24 npm run e2e -- --ignore-snapshots`.

```text
g4 · C: free before the run · 27.31 GB
g4 · npm run e2e -- --ignore-snapshots (node@24), finding bug3/2 rerun ( 1 failed 371 passed (3.5m) · ENOSPC lines 0 · run folder 5.5M · C: free after 27.31 GB ) · exit 1
```

The one failure is in `[journeys] journeys/assistant-composer.spec.ts:94`, "A11Y-1 · at 1440 × 540 the message box and
Send message are inside the viewport without scrolling the page, before and after five turns":

```text
Error: Send message (before any message, the conversation scrolled to its start): bottom edge inside the viewport (1440 × 540)
Expected: <= 540
Received:    573
  at journeys/assistant-composer.spec.ts:63
```

This journey came in with red web (cf873bf, from the web tester), and the briefs said not to run the e2e before g4. So
this is its first run. Green web (81d8d87) changed `assistant-panel.html` and `.ts` (cards inside the chat log), and
the web builder ran no e2e.

Raw: `findings/3-evidence/e2e.log`, and `findings/3-evidence/error-context.md` (Playwright's page snapshot). The
trace is at `artifacts/e2e-runs/2026-11-22T14-56-18-228Z/test-results/journeys-assistant-compose-c0ac4-before-and-after-five-turns-journeys/trace.zip`
(not committed).
