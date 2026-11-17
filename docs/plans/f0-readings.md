# F0 readings: where the specs disagreed, and the reading the harness took

Written while building F0 (2026-11-17). Each line names the clash and what the skills, agents or hooks now do.
Revisit a line only when a node trips on it; a change goes through a spec amendment or `/harness-change`.

## Design stage (F1)

1. Direction mockups: orchestration C11 says 6 designers, ui-research C1/C12 says 3. Taken: **3**, one per direction,
   each drawing both canary screens, so no file has two writers.
2. Kit: orchestration says 3–4 batch designers plus a sink designer; design-system C13 says a tokens designer, then 3
   batches, and `audit-kit.mjs` joins the sink. Taken: design-system's.
3. Screens preamble: written to both `docs/trace/F1/prompts/wave-<group>-preamble.md` and
   `docs/design/screens/_preamble.md`, byte for byte.
4. Wave size: 4–6 designers per wave, but 1–2 for the assistant wave (screens C1).
5. D2 review page: `docs/design/mockups/review.html` (ui-research), not `docs/design/directions.html`.
6. Failed review: a design-review FAIL gets one retry, then stops for David (orchestration). An audit failure gets 2
   redraws, listed at D4 (screens).
7. The API map (screens C1 stage 6) is left to the AC node.
8. F1's sign-off: David's "sign off" at D4, after a `docs/qa/F1.md` check table.
9. Design-review verdicts: the stop hook writes `docs/trace/F1/verdicts/`; ui-research's `docs/design/reviews/*.md`
   summaries are written by the main session too.
10. The design scripts in `.claude/scripts/design/` are written on `feature/F1`, although branching C7 treats
    `.claude/` as main-only.
11. Three wordings exist for the assistant's no-key message (design-system C9, web-architecture C8, assistant C8).
    Settle one at AC.

## The loop

12. Time box: orchestration's `timebox_min` isn't in the DAG. Taken: 90 min, or David's `timebox <n> <min>`, logged
    in `gates.log`. Planning's `budget` stays the B8 box.
13. A node "has UI" when its `screens` list isn't empty. Lessons match on rule prefixes.
14. `attempts` goes up by one for each behavioural finding.
15. `tests/rule-coverage.pending.txt` is outside the testers' scope, so the orchestrator edits it in the red commit
    and the testers report it in `notes[]`.
16. Gate g4 (coverage for the node's rules) greps the xUnit reports for each rule's trait and needs no failure.
17. Gate g1 keeps `dotnet format --verify-no-changes` (orchestration, harness), which testing C10 leaves out.
18. A FAIL-1 brief fix is recorded in the new prompt file's header. A finding is never edited except `status`.
19. Up to three causes per failure: the investigator returns one finding per dispatch and adds an "Also:" line, and
    the orchestrator dispatches again.
20. `spec_fix` quotes `docs/contracts/` (agents can't read specs). The orchestrator maps it to the spec.
21. B5: when David says yes to an adds or changes criterion, a dated ruling is appended to requirements §7.
22. An investigation's finding lands at `docs/trace/inv<n>/findings/1.json`.
23. save-context, plan-feature, plan-bug and plan-investigation commit on `main` (their specs), although branching
    says `main` changes only by merges and harness commits after F1.
24. A snapshot whose `node` is null takes the Node trailer of the branch's newest commit.
25. The cut checkpoint at each node's start prints a `CUT?` line and waits for David's ruling.
26. QA results are lowercase `pass`, `fail:` and `warn:`. QA runs every parity spec, with screenshots only for the
    node's screens.
27. The live URL comes from `baseUrl` in `tests/postman/live.postman_environment.json`.

## Agents and tests

28. Architecture tests use `[Trait("Arch","A1")]` (testing C7), not `[Trait("Rule","ARCH-n")]` (architecture C14).
    ARCH-n isn't a requirement ID.
29. The web-tester may write the kit's `*.spec.ts` (design-system C8). The rest of the kit is still closed to it (the
    guard allows it).
30. The designer asks for packages in `notes[]`. Its final JSON has no `requests[]` field.
31. The designer's hook scope covers all of `kit/**`, which is wider than design-system C1 needs. Not wrong.
32. The three judges' `disallowedTools` also list `PowerShell`.

## Spec fixes made in F0 (committed)

- Merge commits carry `Node` and `Step` in one paragraph: `-m "$(printf 'Node: F2\nStep: merge')"`. Two separate
  `-m` lines lose `Node` (branching C5, traceability C2).
- The DAG titles with commas are quoted (planning C9).
- Planning C7's note that plan-check "fails on this line" is out of date: the cut order is ruled and plan-check
  passes.
