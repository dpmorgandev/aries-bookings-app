# bug3 finding 2 · evidence

Source: gate g4, HEAD 88e769c (code as 33f0564), 2026-11-22. Command, in `tests/Aries.Bookings.Web.UiCheck`:
`npx -y -p node@24 npm run e2e -- --ignore-snapshots`

```text
g4 · npm run e2e -- --ignore-snapshots (node@24) ( 3 failed 313 passed (3.6m) ) · exit 1
```

The 3 failures:
- [1440] parity/admin-users.spec.ts:112 · A11Y-1 · admin-users · axe: `browserContext.close: ENOSPC: no space left on device, write`
- [1440] support/suite.ts:19 · assistant · member-own · 1440: `ENOSPC: no space left on device, mkdir '<repo>/artifacts/e2e-runs/…'`
- [1440] parity/sign-in.spec.ts:51 · A11Y-1 · sign-in · axe: `browserContext.close: ENOSPC: no space left on device, write`

56 tests did not run.

Host state, read by the orchestrator right after the run:
- C: had 0.5 GB free of about 950 GB (`Get-PSDrive C`: Free 534761472).
- The bug3 worktree is 790 MB, and its artifacts/ folder is 28 MB.
- npm's download cache (`npm-cache/_cacache`) held 26.74 GB.

What the orchestrator did, with David's choice "Clear rebuildable caches (Recommended)":
- `docker builder prune -f`: reclaimed 2.658 GB inside Docker's disk, with no change on C:.
- `docker image prune -f`: reclaimed 0 B.
- `npm cache clean --force`: C: free rose to 27.32 GB.

The same full disk is a likely cause of finding 1 (g2's late timers, environment).

Raw log: `findings/2-evidence/e2e.log`.
