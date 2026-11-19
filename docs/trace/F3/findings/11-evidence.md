# F3 finding 11 · evidence

Source: review (round 1), the same event as F3/8. `docs/trace/F3/verdicts/1-reviewer.json`; verbatim findings in
`docs/trace/F3/findings/8-evidence.md`.

## The cause to investigate

R4 (P1): ResourcesService.futureBookings filters and counts in the browser, sends from as a browser-clock instant, and turns a 404 into '0 affected'.

## Second distinct cause named by F3/8's investigator (`docs/trace/F3/findings/8.json`, root_cause "Also")

Also (R4, brief, new key retire-preview-reads-unbuilt-bookings-route-404-as-empty): ResourcesService.futureBookings (resources.service.ts:104-113) has three faults. It drops cancelled bookings and recomputes totalCount in the browser, against web-architecture C4.3 'If the UI needs a number, the API computes it' (docs/contracts/web-architecture.md:72-75), when C8.6 already has a status= filter (api-contract.md:192). It sends from as a browser-clock instant (:105); C1.4 (api-contract.md:12-13) names YYYY-MM-DD office dates for history, activity and utilisation, and whether that covers bookings is my reading. It turns a 404 into '0 affected' (:111-112). The builder was told to do exactly that: 'GET /api/bookings is F4's … make that read, and show an empty list when it 404s' (docs/trace/F3/prompts/04-web-builder.md:55-56). So a failed read tells the admin that nothing is affected.
