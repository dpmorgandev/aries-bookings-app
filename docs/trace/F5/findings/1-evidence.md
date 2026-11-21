# F5 finding 1 · evidence

Source: gate g4 (`/feature` step 6), HEAD e239e9a.

## Gate output (gates.log)

```text
2026-11-20T19:00:40Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 223 passed (2.9m) ) · exit 1 · HEAD e239e9a
```

Summary from `1-evidence/e2e.log`: 2 failed, 27 did not run, 223 passed. Run folder
`artifacts/e2e-runs/2026-11-20T18-57-26-003Z` (raw copy with traces in `artifacts/F5-finding-1-raw/`).

## The two failures, verbatim

```text
1) [1440] › support\suite.ts:19:7 › admin-resource · ready · 1440
   Error: signing in as Admin through the demo picker: the /sign-in page load did not finish within 10 s at http://127.0.0.1:56652/sign-in (page.goto: Timeout 10000ms exceeded.); same-origin requests
     GET /main-5TX63OOF.js · sent, no answer after 10.0 s
     GET /styles-6XMSCCLT.css · sent, no answer after 10.0 s
2) [1440] › support\suite.ts:19:7 › admin-resources · ready · 1440
   (the same error, the same two requests)
```

e2e.json: `admin-resource · ready · 1440` started 18:57:33.523Z, 10288 ms; `admin-resources · ready · 1440` started
18:57:33.525Z, 10296 ms. They were the first two tests of the run.

## Probe log (`1-evidence/probe.log`), the same window

The app (`:56652/health`) and the probe's own server (`:56653/probe`) both answer in 5–9 ms up to 18:57:33.522Z.
Every request sent from 18:57:34.033Z waits until about 18:57:43.86Z (9826 ms, 9317 ms … 606 ms) on both ports; from
18:57:43.770Z they answer in ~100 ms again. The probe server serves no app code.

## Earlier occurrences named in this node

The web-tester's prompt-07 reply records loopback stalls of 10.5–30.5 s on both probe targets in runs
`…T18-40-58-275Z`, `…T18-43-11-197Z` and `…T18-45-00-778Z`, with each test that failed inside a stall passing elsewhere.
The web-builder's runs reported the same flaky pattern; F4/F11 context notes "flaky axe tests on my-bookings and
admin-resources (host stalls)".

Verdicts: none yet (review not run). No QA row. No words from David.

## Retry (FAIL-1 environment, once), HEAD c6f0189

```text
2026-11-20T19:11:17Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 221 passed (3.0m) ) · exit 1 · HEAD c6f0189
```

Run `artifacts/e2e-runs/2026-11-20T19-07-56-158Z`, text copy in `1-evidence/retry/`. 4 failed, 27 did not run, 221
passed. g1–g3 passed at c6f0189 (build, format, lint, Domain 222, Services 218, Architecture 37, web 388, Api 473).

| Test (1440) | Started | Took | Probe hold (both :58593/health and the probe's own :58594/probe) |
|---|---|---|---|
| admin-resources · ready | 19:08:04.572Z | 10257 ms | 19:08:04.8 – 14.9 |
| admin-resource · ready | 19:08:04.577Z | 10261 ms | 19:08:04.8 – 14.9 |
| admin-resources · overflow | 19:08:18.428Z | 5289 ms (table still `aria-busy`, "Loading") | 19:08:18.6 – 28.7 |
| A11Y-1 · admin-resources · axe | 19:08:34.107Z | 13765 ms (the same table wait) | 19:08:41.3 – 51.8 |

Every failure falls inside a hold on the probe's own server; tests between the holds passed.
