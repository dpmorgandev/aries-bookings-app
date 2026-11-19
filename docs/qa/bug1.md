# QA · bug1 · CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
Commit: HEAD e2b1703 on main 0cba534 · Run: 2026-11-19 04:31 Europe/London · App: http://localhost:5080
Suite: build ✓ · domain 41/41 · services 84/84 · architecture 37/37 (rule coverage ✓) · integration 227/227 · web 159/159 · ratchet ✓
E2E: parity 86/86 · journeys 1/1 · runner 16/16 · shots 36 (new 0, changed 0) · Postman bug1: no folder (smoke of F2, F3, F10 below)

| Rule | What was tried | Result |
|---|---|---|
| A11Y-1 (t1) | 4 tests (`held writes and the shared database`): failed 2 of 4 on e1e54e9 for the reported reason (Hampstead already retired; Grace Owusu not in the seed), pass 4/4 on HEAD (gates.log red-t1, green-t1, g4) | pass |
| A11Y-1 (acceptance 2) | `E2E_SHOTS=admin-users,admin-resource npm run e2e -- --update-snapshots=missing` in the Linux Playwright image, against the committed baselines: 103/103, every admin-users state and every admin-resource state at 390 matched; no baseline written or changed (`git status` clean under `*-snapshots/`); ratchet with e2e.json PASS, A11Y-1 24 | pass |
| A11Y-1 (live) | Admin (Priya) `GET /api/users?pageSize=100` → 200, totalCount 8, the seeded users, Ben Carter active, no Grace Owusu; `GET /api/resources/00000000-0000-4000-8000-200000000004` → 200, Hampstead `retired: false` | pass |
| SPA | `/` → 200 text/html · `/index.html` → 200 text/html · `/login` → 200 text/html | pass |
| Postman | F2 skeleton 17 requests, 45/45 assertions · F3 users and resources 30 requests, 87/87 · F10 skeleton live 13 requests, 29/29 | pass |

Not reproduced here: CI runs the app and the browser in one Linux container with a postgres:17 service. QA ran the
browser in the Playwright image and the app as `scripts/e2e.mjs` starts it, with a throwaway postgres:17. The real
CI check is acceptance 3, the e2e job in the CI run on main after the bug1 merge: it cannot run before the merge and
David's push, so it has no row here; it is checked at the release step.

## Live API calls

In `docs/qa/bug1/calls.md`: each curl command as run, its status line and key fields (tokens shown as `$TOKEN`).

## E2E

```text
$ cd tests/Aries.Bookings.Web.UiCheck && npm ci
$ E2E_SHOTS=admin-users,admin-resource npm run e2e -- --update-snapshots=missing
103 passed (1.4m)
```

No new or changed baseline. The node's committed baselines at 1440 and 390 (18 per screen) are copied to
`docs/qa/bug1/`, e.g. `admin-users-ready-390-linux.png`, `admin-resource-busy-390-linux.png`.

## Postman smoke

In `docs/qa/bug1/calls.md` under "Postman smoke": each newman command, exit 0, and its summary.

## Sign-off
Waiting for David: type "sign off".
