# 21 · web-builder · F5 · green · round 2 (FAIL-1: finding 4, web side)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD eef0bf0)

## Rules

The rule rows are those of `docs/trace/F5/prompts/06-web-builder.md` § Rules, unchanged. This round touches CON-4 and
CON-10 on the find screen.

## Acceptance

The web-side criteria of `docs/trace/F5/findings/4.json` → `acceptance[]` (F5-4.6, 4.7, 4.8) and reviewer R3
(`docs/trace/F5/verdicts/1-reviewer.json`), now tests in red commit `eef0bf0` (`git show eef0bf0 --stat`).

## Task

Make the 4 failing Vitest tests from `eef0bf0` pass, and its UiCheck changes (find out-of-hours reach, CON-10 parity,
F5-4.8) pass when the orchestrator runs g4, per api-contract C8.5 as changed today (David) and web-architecture C4.3
and C7. The API is green for it at `0507b21`.

- `ConstraintsService.typeRules` sends the asked `start` and `end` (UTC instants) when Find has a slot; the CON-4
  `RuleText` type gains optional `outside`, `opens`, `closes`.
- Find shows the out-of-hours line only when the availability search is empty and the CON-4 item says
  `outside: true`. It draws the strip and the "rooms open 08:00–19:00" sub-line from `opens`/`closes`; on a closed
  day (both null) it shows the line with no bar and no sub-line. With `outside: false` it shows the plain empty state.
- Delete the browser's own CON-4 check: `openHoursOf` and `runsOutside` in `open-hours.ts`, and any regex over CON-4
  words. `stripHours` may stay as a drawing helper fed by the API's `opens`/`closes`.
- R3: a failed rules read shows the C7 problem treatment (inline error alert with the trace ID), never only the empty
  state as if nothing were wrong.

The other 387 Vitest tests stay green; `npm test` (read `numFailedTests`), `npm run lint`, `npm run build` pass. Do
**not** run the UiCheck e2e suite (the host's network filter is on). No spec edits. Nothing staged or committed.

## Lessons from earlier features

- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.

## Reply: one JSON object as your agent file says
