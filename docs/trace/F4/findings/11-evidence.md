# F4 · finding 11 · evidence

Source: qa (`/qa F4`, step 6, the UI check in Docker on Linux, which makes and compares the baselines). QA row: find ·
empty · 390. HEAD 288f490 on main 8e78c5d.

## The failure

```text
$ E2E_SHOTS=find,book,my-bookings,booking,admin-resource npm run e2e -- --update-snapshots=missing
  (tests/Aries.Bookings.Web.UiCheck, node@24, Playwright in Docker, linux)

  13) [390] › support/suite.ts:19:7 › find · empty · 390

    Error: no sideways scroll

    expect(received).toBeLessThanOrEqual(expected)

    Expected: <= 390
    Received:    394

       at parity.ts:145
    > 145 |   expect(scrollWidth, 'no sideways scroll').toBeLessThanOrEqual(viewportWidth);
```

The same spec passed on Windows Chromium in gate g4 at the same HEAD (`npm run e2e -- --ignore-snapshots`, 182/182,
gates.log 19:50:50Z). The Docker run (Linux Chromium and fonts) is the one CI and the baselines use.

## The page at the failure (Playwright page snapshot, abridged)

```yaml
- region "Results":
  - heading "Results" [level=2]
  - region "No room with Screen and Video conference is free 14:00–15:00 for 6. Untick a feature or try another time.":
    - heading "No room with Screen and Video conference is free 14:00–15:00 for 6. Untick a feature or try another time." [level=2]
    - button "Find rooms without VideoConference"
```

Note: the button's label carries the wire value `VideoConference` as one unbroken word, where the heading above it
says "Video conference".

## Same run, not part of this finding

- 12 admin-resource shots differ from their F3 baselines because F4 built the block form and retire preview on that
  screen (F3's baseline shows the block heading with nothing under it). That is a baseline ruling for David
  (`baseline: admin-resource`), not a defect.
- 9 tests did not run (after the failures in the same worker); 160 passed.
