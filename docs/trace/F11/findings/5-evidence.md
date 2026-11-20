# F11 finding 5 · evidence

Source: blind review round 3, `docs/trace/F11/verdicts/3-reviewer.json` (FAIL), head_sha
d5d634fce6e6922a06765d5dab8ec0db7ea8afb7, packet `docs/trace/F11/packet-3.md`. Security round 3 passed
(`verdicts/3-security.json`).

```text
2026-11-20T12:27:04Z · review-3 · verdicts/3-reviewer.json FAIL (P1 R1 kit CSS changed without audit-kit or the screens audit; P2 R2 dead sink code in sign-in-hold.spec, R3 e2e-probe.test overwrites e2e.json) · verdicts/3-security.json PASS · head_sha d5d634f · patch-id 413f821314dd041733335a3b938d60a7ae37ec68 · exit 1 · HEAD d5d634f
```

R1 (P1, A11Y-1), verbatim from the verdict:

> what: Kit CSS changed after D3 (ee7ee3d: s-page and app-shell body rules, :98 and :134-139) without audit-kit.mjs or
> the screens audit re-run, and no test in the suite checks the new rules.
>
> why: design-system C12 and screens C9: after D3 any kit CSS change is a design change and both audits re-run. C11
> calls audit-kit A11Y-1's check for the kit, and the A11Y-1 row names the kit and screens audits. gates.log 12:07:32
> says it was not run (no node_modules). Reading the diff, the old selectors are kept and no colour is added, so I
> expect both audits to pass. The fix is to run them, not to change code.

The gates.log line it cites:

```text
2026-11-20T12:07:32Z · kit-R3 · roles check designer (whole tree) ok; designer's e2e 203/203 and build 609.65 kB reported, re-run in g1-g4 next; audit-kit not run (its node_modules are not installed in this worktree) · exit 0 · HEAD 751829b
```

P2s in the same verdict (they do not fail the node):

- R2 (USER-2, `runner/sign-in-hold.spec.ts:99`): after a856137, `serveStandIn`'s `sinkOrigin` is unused and `openSink`
  (:67-94, opened :117) holds nothing; comments :14-15 and :113 still describe a sink; :9 cites `support/app.ts:44`,
  now :131.
- R3 (USER-2, `scripts/e2e-probe.test.mjs:134`): its two runs go through `e2e.mjs:218-221`, which copies a 1-2 test
  report over `artifacts/test-results/e2e.json`, the file the ratchet and QA read; only gate order keeps it safe.

The orchestrator's own note: the designer reported audit-kit could not run, and the orchestrator logged it and went on
to the gates without running either audit itself.
