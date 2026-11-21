# 31 · investigator · F6 · fail-1 · round 3

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 7d10435)

## Rules

The rule rows are those of `docs/trace/F6/prompts/01-api-tester.md` § Rules (the node's rules and touches), unchanged.

## Acceptance

Unchanged from 01.

## Task

Finding F6/10: QA step 6 (the UI check with shots for F6's screens) failed at HEAD 18f28e5: 249 passed, 24 failed,
every failure a `toHaveScreenshot` diff against a baseline committed before F6, on admin-resource (12 states),
book · violation (2) and booking (10). Evidence: `docs/trace/F6/findings/10-evidence.md`, the diff images in
`docs/trace/F6/findings/10-evidence/diffs/`, and the actual and expected images in
`artifacts/e2e-runs/2026-11-21T14-00-49-319Z/test-results/` (expected baselines are under
`tests/Aries.Bookings.Web.UiCheck/parity/<screen>.spec.ts-snapshots/`). Behaviour passed at the same HEAD
(g4 `--ignore-snapshots`, 320 passed).

For each screen, say what the diff shows and whether it is (a) the F6 regions in scope for that screen drawn as their
signed `docs/design/screens/<screen>/screen.json` says (an expected change that needs only David's
`baseline: <screen>` ruling), or (b) anything else: a region drawn wrongly, a shift or change outside F6's regions,
or a state reached differently. Look closely at book · violation (232 px taller at 1440, 306 px at 390: is a nudge or
other region showing in a state where the signed screen does not show it?), and the same-size diffs
(admin-resource · loading · 390, booking · confirm · 390, booking · already-cancelled · 390). Return one finding.
Earlier findings and their keys: `docs/trace/F6/findings/1.json` to `9.json`.

## Lessons from earlier features

- F6/9: When a test asks for a read's query exactly, leave out API-4's paging defaults (page=1, pageSize=25) first, as src/testing/requests.ts queryOf does, so that paging never counts as a filter.
- F6/8: When a node makes a route live, find every existing link to it across the app (not only the regions in scope) and test each link's path and query exactly against the contract's parameter names.
- F6/3: Reach each signed state on the same page, filters and rows its signed page draws, and when a region with its own read enters scope, make every loading reach of that screen hold that read too.
- bug2/1: Copy a failed e2e run's reports, error contexts, traces and API log into the finding's evidence before running anything else, and never re-run a gate after green until the investigator says environment.

## Reply: one JSON object as your agent file says
