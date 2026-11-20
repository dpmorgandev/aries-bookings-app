# bug2 finding 4 · evidence

Source: QA step 2 (full suite), gate g4 after green, HEAD 7e03eb6. Under FAIL-1 step 1 (harness evidence-redaction)
the run was copied raw to `artifacts/bug2-evidence/4-raw/` (uncommitted, includes the two `trace.zip` files) before any
other command. The committed copy in `findings/4-evidence/` holds the text files only (`e2e.log`, both
`error-context.md`, `api.stdout.log`, `api.stderr.log`), with path prefixes, machine name and OS user name replaced
and searched for both names (none left). Run folder: `artifacts/e2e-runs/2026-11-20T00-18-37-572Z/`.

## The failed gate

```text
2026-11-20T00:21:52Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 183 passed (2.9m) ) · exit 1 · HEAD 7e03eb6
```

e2e.json stats: expected 183, unexpected 2, flaky 0, duration 171 s.

| Test | Status | Start (UTC) | Duration | Worker |
|---|---|---|---|---|
| RES-5 · an admin blocks Board Room 02/12/2026 13:00–16:00 … the room is no longer offered (`journeys/admin-block.spec.ts:26`) | timedOut | 00:20:51.941 | 30100 ms | 4 |
| RES-2 · saving Pool Car 1 unchanged through the real API answers 200 and shows Saved Pool Car 1. (`journeys/admin-resource-save.spec.ts:10`) | timedOut | 00:20:51.952 | 30091 ms | 5 |

Both: `Test timeout of 30000ms exceeded.` then `browserContext.close: Target page, context or browser has been closed` at
`support/app.ts:44` (the `finally` of a sign-in helper). Both page snapshots show the sign-in page with
**"Loading the demo accounts"** and an empty list: the demo-accounts request had not been answered.

The two tests started 11 ms apart on different workers and both stalled for the whole 30 s; the other 183 passed.
`api.stdout.log` holds only the start-up lines (logging is at Warning) and `api.stderr.log` is empty, so the API
logged no error.

## Earlier in this node

The g4 run at 22:26 (finding bug2/1) had two 30 s timeouts (book clash 409, booking ready at 1440) whose evidence was
lost; bug2/1 recorded the cause as unproven. Full runs at e58c4e5 and 5adf411 passed 185/185. This is the first
stall with its evidence kept.

Code at HEAD is unchanged since 5adf411 (passed 185/185): the commits between are `docs/trace/` and `docs/context/` only.

## Trace network timings (added after the first investigation)

Unpacked from both raw `trace.zip` files (context 3, the sign-in page opened by `signInThroughPicker`); host and
port dropped. Times UTC; `wait` = time to first byte from the server, `recv` = body transfer.

| Test | Request | Sent | Status | Time | wait | recv |
|---|---|---|---|---|---|---|
| RES-5 admin-block | GET /sign-in | 00:20:52.289 | 200 | 20 ms | 12 | 1 |
| | GET /main-3RCZTPOI.js | 00:20:52.310 | 200 | 20033 ms | 20027 | 6 |
| | GET /styles-GU2LGW4T.css | 00:20:52.314 | 200 | 20047 ms | 10022 | 10022 |
| | GET /media/inter-latin-wght-normal-NRMW37G5.woff2 | 00:21:12.364 | no response | | | |
| | GET /api/demo-accounts | 00:21:12.396 | no response | | | |
| RES-2 admin-resource-save | GET /sign-in | 00:20:52.284 | 200 | 22 ms | 13 | 1 |
| | GET /styles-GU2LGW4T.css | 00:20:52.312 | 200 | 10029 ms | 10017 | 9 |
| | GET /main-3RCZTPOI.js | 00:20:52.308 | 200 | 10018 ms | 10012 | 6 |
| | GET /media/inter-latin-wght-normal-NRMW37G5.woff2 | 00:21:02.344 | no response | | | |
| | GET /api/demo-accounts | 00:21:02.386 | no response | | | |

Static files from the same API process (Kestrel serving wwwroot) stalled too, in steps of about 10 s, from
00:20:52.3; the `Frame.goto('/sign-in', load)` at 00:20:52.28 never finished before the 30 s timeout. So the stall was
not on the `/api` path or the database alone: the whole API process stopped answering both workers.
