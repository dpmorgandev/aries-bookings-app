# F11 finding 1 · evidence

Source: gate g4 (`npm run e2e -- --ignore-snapshots` in `tests/Aries.Bookings.Web.UiCheck`), HEAD 9d5973f
(`feat(F11): green web`), run folder `artifacts/e2e-runs/2026-11-20T01-57-24-481Z` (raw copy kept, ignored).

```text
2026-11-20T01:59:54Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 173 passed (2.1m) ) · exit 1 · HEAD 9d5973f
  ✘   41 [1440] › support\suite.ts:19:7 › book · loading · 1440 (854ms)
  ✘  142 [390] › support\suite.ts:19:7 › book · loading · 390 (685ms)
  2 failed
  16 did not run
```

Both failures are the same parity line (`parity.ts:180`, check 6, a field the signed page shows from seed.json):

```text
Error: page-header shows seed.resources[thames].name
Expected substring: "Thames"
Received string:    "Back to resultsBook Times are UK time."
```

The loading reach (`parity/book.spec.ts:71-78`) signs in as Member, opens Find with the Thames search, holds
`GET /api/resources/<thames id>` and `GET /api/resources`, clicks "Book Thames" in the results and waits for the held
read to be sent. `book.html:31` renders `{{ resource()?.name ?? 'Book' }}`.

Before F11 the same test passed: bug2's QA run on main's code (fd6284b, merged as d034451, F11's base) passed e2e
185/185 including `book · loading` at 1440 and 390 (`docs/qa/bug2.md`). The web builder's report for green
(prompt `02-web-builder.md`) saw the same two failures in two full runs, and in one earlier run also
`admin-resource · ready · 1440` and `admin-resources · ready · 1440`, which passed alone and in the next full run.

What F11's green changed that the book screen goes through (commit 9d5973f): the shell is a pathless parent route
holding every signed screen as a child; `app.config.ts` sets `onSameUrlNavigation: 'reload'`; the guarded child
routes set `runGuardsAndResolvers: 'always'`; `book.html`'s root went from `<main>` to `<div class="s-page">`.

16 tests did not run after the two failures (the run's failure limit), so this run's other counts are not final.

Files: `1-evidence/e2e.log`, `1-evidence/parity-book-book-·-loading-·-{1440,390}-*.error-context.md`,
`1-evidence/api.stdout.log`, `1-evidence/api.stderr.log` (paths as `<repo>`, `<home>`; machine and user names
searched for, none present).
