# F11 finding 2 · evidence

Source: gate g4 (`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`), HEAD 514bfea
(`feat(F11): green for finding 1`), run folder `artifacts/e2e-runs/2026-11-20T02-28-16-936Z` (raw copy kept,
ignored). The host's Avast Web Shield has David's exception for `127.0.0.1` (bug2/5).

```text
2026-11-20T02:31:57Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 177 passed (3.3m) ) · exit 1 · HEAD 514bfea
  ✘    2 [1440] › support\suite.ts:19:7 › admin-resources · ready · 1440 (30.1s)
  ✘    1 [1440] › support\suite.ts:19:7 › admin-resource · ready · 1440 (31.2s)
  2 failed
  16 did not run      (the journeys project, which depends on 1440 and 390)
```

Both are 30 s test timeouts. Test 2's stack ends in `signInThroughPicker` (`support/app.ts:44`, via `signedInAs`,
`parity/admin-resources.spec.ts:28`). Tests 1 and 2 were the first tests of the run's first workers.

The same two tests failed once in the web builder's first full run in green round 1 (`02-web-builder.md`'s report,
summarised in `1-evidence.md`), passed alone and in the next run, and passed in the sweep of 02:11 (179 run, only
book · loading failed).

## Host network filter in the window (read-only, Avast logs; no machine details)

StreamFilter.log logs each request to the app as `URL excluded from scanning: http://127.0.0.1:53913/<path>` (the
exception works for scanning). Requests in the first minute, in 10 s steps:

| Time (UTC) | Request |
|---|---|
| 02:28:23.503–.607 | /sign-in, main.js, styles.css, /api/demo-accounts, font |
| 02:28:25.758–.778 | /sign-in (×2), main.js (×2), styles.css |
| 02:28:35.783 | styles.css, font |
| 02:28:45.793–46.019 | /api/demo-accounts, font, /api/demo-sessions |
| 02:28:55.798–.927 | /api/demo-accounts, /admin/resources/<id>, main.js, styles.css, font, /api/resources/<id> |

FilterEngine.log (NsfFE) in the same window: `NsfDC:PWB Write Inject command for connection … failed with code`
at 02:28:24.262 (0x4d4), 02:28:35.809 (0x40), 02:28:45.795 (0x4d4), 02:28:45.816 (0x40), 02:28:55.954 (0x4d4),
02:29:20.674 (0x4d4). The passing sweep window (02:11:40–02:13:30) has five of the same lines (02:11:54.700,
02:12:05.649, 02:12:05.672, 02:12:56.279, 02:13:18.323).

The 10 s steps match bug2/5's "shared 10 s clock" (`docs/trace/bug2/findings/5.json`).

Files: `2-evidence/e2e.log`, `2-evidence/parity-admin-resource{,s}-…-ready-·-1440-1440.error-context.md`,
`2-evidence/api.stdout.log`, `2-evidence/api.stderr.log` (paths as `<repo>`; machine and user names searched for,
none present).
