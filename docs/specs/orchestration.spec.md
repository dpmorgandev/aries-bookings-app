---
spec: orchestration
status: decided
written: 2026-11-17
depends-on: [harness, planning, traceability, testing, architecture, deployment, branching, ui-research, design-system, screens, e2e]
rules: [SIGN-1, FAIL-1, B1, B2, B3, B4, B5, B6, B7, B8, HAND-4, UX-1]
---

# orchestration.spec.md

The feature loop for one DAG node, run by the `/feature` skill in the main session: the steps, the failure route,
David's sign-off, two nodes at once, the verdict and finding schemas, the F1 design stage's dispatches, releases,
and what David sees at each touchpoint.

## Dependencies

- harness (sibling, same writer): the ten agents, their write scopes, the protected files (G11), the hooks that
  validate receipts, the context snapshots. This spec says when each is used.
- ASSUMES (planning): a node in `docs/plans/build.dag.yaml` has `id`, `title`, `depends_on`, `rules`, `acceptance`
  (Given/When/Then lines with IDs), `has_ui: true|false`, `migrations: true|false`, `tags` (layers and topics) and
  an optional `timebox_min`; the stored `status` is `pending | in_progress | done | cut`. `waiting` and `signoff`
  are shown, never stored (C9). The DAG is written only in the node's start commit (`Step: start`) and its sign-off
  commit (`Step: signoff`); there are no status commits.
- ASSUMES (traceability): per node, `docs/trace/<node>/` holds `prompts/<nn>-<agent>.md`, `gates.log`,
  `packet-<round>.md`, `verdicts/<round>-<agent>.json`, `findings/<n>.json`; commit trailers `Node:`,
  `Step:` (start, red, green, refactor, qa, signoff, plan, work, merge), `Rule:` and optional
  `Finding: <node>/<n>`; time per feature is computed from the
  node's `Step: start` commit to its `Step: signoff` commit, with waiting for David shown apart (traceability C7).
  Traceability owns the formats and the matrix.
- ASSUMES (testing, e2e): the commands in C4; xUnit v3 trait filtering selects a rule's tests; the Postman collection (e2e C3)
  `tests/postman/aries-bookings.postman_collection.json` (one folder per node, `local` and `live` environments)
  and the runner that needs no login (newman or the Postman CLI) with its command; the UI check
  (`tests/Aries.Bookings.Web.UiCheck/`, e2e C1, C2) runs the node's parity specs, the e2e journeys and the pixel baselines
  (built app, the node's screens only, Linux, worker cap) and saves screenshots at 1440 and 390; the test ratchet
  `scripts/test-ratchet.mjs` with `tests/rule-counts.json` (per rule, the count of tests carrying that rule never
  drops below `main`'s; a deleted test file fails); the ratchet and the baseline check read David's rulings from
  `tests/ratchet.rulings.txt` (C5 writes them).
- ASSUMES (planning): a UI node also lists `screens` (signed screen IDs) and `regions_in_scope`; e2e C2 assigns
  each e2e journey to one node.
- ASSUMES (screens): each signed screen has `docs/design/screens/<id>/screen.json` (route, regions in order with
  `data-req`, components, states, fixture fields); a signed screen changes only through `/plan-feature` with
  `design: true`.
- ASSUMES (ui-research, design-system, screens): the F1 artefacts, scripts and audits named in C11 (the coverage
  script, `audit-kit.mjs`, `audit-screens.mjs`, the direction review page), under `.claude/scripts/design/`.
- ASSUMES (branching): `main` is the integration branch; each node works on `feature/<node>` cut from `main`; a
  feature branch syncs by merging `main` into it (never a rebase), so the SHAs David signs at QA land on `main`
  unchanged; merges to `main` are merge commits; `live` only ever fast-forwards to `main`.
- ASSUMES (deployment): Render deploys from `live` (`render.yaml` branch `live`, `checksPass`); CI runs only on
  pushes to `main` (full suite + e2e), with `live` added only if F2's proof shows Render needs it; F2 proves `checksPass` accepts a `live` commit whose
  checks ran on `main`.

## Research

- **Requirements §4:** the lean loop (D4), FAIL-1 and B1–B8 as ruled, SIGN-1 ("You run the qa and i say sign off in
  claude terminal"), parallel work (≤ 2 worktrees, DAG-independent, merged locally, no PRs, one migration owner;
  "the reviewer still runs on every feature"). §7 David on FAIL-1: "the investigator should be tasked with finding
  the problem recording it and proposing the solution new acceptance criteria and that enters the build loop again".
- **uInsure's orchestration spec**, state machine (17 states with a git agent, PRs, two pauses, a trace render),
  retry ladder (attempt 3 opens an investigation, attempt 5 escalates, a repeated fingerprint jumps the ladder),
  verdict schema v1 (13 required keys) and findings schema. Its amendments A5 and A6 are the lesson: U2 and U3
  ran 11 h+ each; the fixes were one red and one green per node, agents running only the tests they turn, the
  orchestrator doing mechanical git, only P0/P1 reopening a node. This spec starts where A5/A6 ended.
- **uInsure's orchestration R2:** a workflow script "has no mid-run user input" and no shell, so gates inside a
  workflow become agent self-reports; a skill in the main session runs gates itself via Bash. Decided there as a
  skill; the same holds here.
- **The study's investigation patterns:** defects that start in the orchestrator's own brief while prompts weren't
  recorded (hence B4's saved prompts); code and tests sharing the same omission (hence criteria written by the
  investigator, not the builder).
- **Claude Code worktrees doc** (https://code.claude.com/docs/en/worktrees, fetched 2026-11-17): `EnterWorktree`
  into `.claude/worktrees/` needs no approval prompt; every subagent spawned afterwards inherits the isolation;
  inside a worktree, git redirected into the main checkout (`git -C`) is blocked, so the merge runs after
  `ExitWorktree`; "Run the command again with a different name in another terminal to start a second isolated
  session".
- **David, 2026-11-17 ("apply"):** RED split into `api-tester` and `web-tester`, GREEN into `api-builder` and
  `web-builder`; parity specs and `baseline:` rulings; the test ratchet; Postman as QA's smoke (replacing the
  `.http` files) and e2e run locally at QA; F1 in the order "mockups for the directions of one we choose then the
  stylesheets/primitives then all the screens" with parallel researchers and designers; feature branches from
  `main`, QA after syncing, merge commits, releases to `live` at F2, F4, F6, F7, F9 on his yes.
- **uInsure's build:** a long-lived `ui` integration branch needed 18 syncs and its harness drifted (hence `main`
  as the integration branch); its architecture seams came after its first feature and cost a node (hence C3's F2
  note); its Postman collection caught nothing the integration tests didn't (hence a smoke, not a gate).

## Options

**O1. Vehicle:** A. `/feature` skill in the main session, dispatching named agents and running gates via Bash
(recommended; uInsure's decision) · B. a workflow script (no mid-run input, gates become self-reports).

**O2. Where a node works:** A. every node in its own worktree `.claude/worktrees/<node>`, so the main checkout
stays on `main` and a merge never disturbs a node in flight (recommended; see OQ1, it amends D4's "drop per-feature
worktrees") · B. a lone node works on its branch in the main checkout; only a second parallel node gets a
worktree (as ruled, but merging the second node means switching the first node's checkout).

**O3. Two nodes at once:** A. one session per node, two terminals, each running `/feature <node>` (recommended:
each session is the simple single-node loop) · B. one session scheduling both (uInsure's amendment A3; needed a
scheduler script and per-worktree agent pinning).

## Recommendation

O1-A, O2-A, O3-A. One node is one session, one worktree, one branch, one loop. FAIL-1 has one route for every
behavioural failure and David's changes. Nothing counts attempts; repeats are counted by root cause.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

## Contract

### C1. The loop on one page

```text
/feature F4
 SETUP ─ RED api(api-tester) ─ RED web(web-tester) ─ GREEN api(api-builder) ─ GREEN web(web-builder)
   ─ REFACTOR(the builder that listed candidates, optional)
   ─ GATES: build+lint+format → domain/unit → Postgres integration → rule coverage → test ratchet
   ─ REVIEW: reviewer ∥ security (blind) ─ SYNC (merge main in) ─ QA (one table) ─ David types "sign off"
   ─ MERGE (merge commit) ─ RELEASE to live (F2, F4, F6, F7, F9; branching C8)
 any mechanical failure → back to the producer once
 any behavioural failure or David's change → investigator → finding (fix + Given/When/Then)
   → the layer's tester makes them failing tests → the layer's builder makes them pass → GATES → REVIEW → QA
```

### C2. Invocation and names

- `/feature <node>` in a session **launched in the main checkout**. It refuses unless the node is `pending` with
  every `depends_on` `done`, or is `in_progress` (then it resumes, C9). F0 and F1 don't run
  this loop (F0 is built by hand; F1 runs `/design`, C11). F2 is the first `/feature` run.
- **Protected files (harness G11)** are changed only by the orchestrator: it creates projects and references
  (`dotnet new`, `dotnet sln add`, `dotnet add reference`) as architecture lists them, and applies a producer's
  `requests[]` item only after printing REQUEST (C10) and getting David's `yes`; commit `build(<n>): <what>`,
  `Step: work`.
- Branch `feature/<node>`; worktree `.claude/worktrees/<node>`; trail `docs/trace/<node>/`.
- The orchestrator never writes `src/` or `tests/` itself, except generated files from commands it runs (C7). It
  never takes an agent's JSON as proof: it runs every gate itself and writes each result to `gates.log` with the
  command, exit code and HEAD. **A gate with no result is a FAIL, never a PASS.**
- **Every dispatch prompt is written to `docs/trace/<node>/prompts/<nn>-<agent>.md` first** and sent exactly as
  saved (B4). Prompts carry the node, step, the node's rule rows pasted from `requirements.md`, acceptance criteria,
  file paths and lessons; never spec text.
- The orchestrator commits after each producer step, after running the scope check
  (`node .claude/hooks/lib/roles.mjs check <agent>`), with explicit `git add <paths>` and the trailers.
- Agents run only the tests they are turning; the orchestrator runs the full gates.

### C3. Steps for one node

| # | Step | Who | What | Gate (run by the orchestrator) | Commit |
|---|---|---|---|---|---|
| 1 | SETUP | orchestrator | `git worktree add .claude/worktrees/<n> -b feature/<n> main`; `EnterWorktree`; DAG `pending → in_progress` (starts B7's clock); build the lessons block (C6); note the migration owner (C7); print START (C10) | branch and worktree exist; `git rev-parse --show-toplevel` is the worktree | `plan(<n>): start`, `Step: start` |
| 2a | RED api | api-tester | Failing tests for every node rule and acceptance line on the API side: domain and services unit tests, API integration tests against Postgres; the node's Postman folder (request names start with the rule ID); plus the throwing C# stubs (signatures, routes) the tests need to compile | scope check; `dotnet build` exits 0; the node's new .NET tests run and **every one fails**. A test that passes on a stub is weak: back to the api-tester once (mechanical) | `test(<n>): red api`, `Step: red` |
| 2b | RED web | web-tester (only `has_ui`), after 2a's commit | Angular `*.spec.ts`; per screen in the node's `screens`, a Playwright parity spec: the `regions_in_scope` present **in order**, their components present, visible and not a placeholder, text matching the fixture; the e2e journeys testing gives this node; plus component and service shells that render nothing or throw | scope check; `npm run build` exits 0; the node's new `*.spec.ts` fail. Parity specs and journeys need the running app, so they are first run at QA | `test(<n>): red web`, `Step: red` |
| — | red gate | orchestrator | after 2a and 2b | every node rule ID appears in at least one `[Trait("Rule", …)]` test, Angular test name or parity spec (grep) | — |
| 3 | GREEN api | api-builder | Domain → services → persistence → api, one dispatch | build; the node's domain, services and API tests pass | `feat(<n>): green api`, `Step: green` |
| 4 | GREEN web | web-builder (only `has_ui`) | Screens from the kit and the node's signed `screen.json`, wired to the API; view encapsulation, no global classes beyond the kit | `npm run build`; the node's `*.spec.ts` pass | `feat(<n>): green web`, `Step: green` |
| 5 | REFACTOR | api-builder or web-builder (only the one whose green JSON listed candidates) | Behaviour-preserving clean-up | same tests still pass | `refactor(<n>): …`, `Step: refactor` |
| 6 | GATES | orchestrator | B2 order, cheapest first, stop at the first failure (C4) | all exit 0 | — |
| 7 | REVIEW | reviewer ∥ security | Two `Agent` calls in one message. Each gets the packet `packet-<round>.md` (code diff `main...HEAD`, `git log` with trailers, `gates.log`, rule rows, lessons). Neither prompt mentions the other | both verdicts valid (the stop hook writes them) and `head_sha` = HEAD. Both PASS → 8; any FAIL → FAIL-1 | — |
| 8 | SYNC | orchestrator | If `main` moved since the branch point: `git merge main` into the feature branch (never a rebase, ASSUMES branching); regenerate a migration if C7 says so; a conflict only in `build.dag.yaml` takes main's file and re-applies this node's status line; any other conflict → `git merge --abort` and print CONFLICT (C10). QA always runs after this step, so David signs the code that will land | after a sync that changed anything, step 6 re-runs. Review stands if this node's own diff is unchanged (`git diff main...HEAD \| git patch-id --stable` equal to the reviewed one); otherwise step 7 re-runs | `merge(<n>): sync main`, `Step: work` |
| 9 | QA | orchestrator, `/qa <n>` | C5 | every row passes; any failed row → FAIL-1 with `source: qa` | `qa(<n>): table`, `Step: qa` |
| 10 | SIGN-OFF | David | C5; the node shows `signoff` while it waits (C9) | David's message, trimmed and lower-cased, is exactly `sign off` | `signoff(<n>): <title>`, `Step: signoff`: the DAG's `signed_off` and `status: done`, the regenerated matrix and `time.md`, in one commit (quotes David and each verdict in one line, records HEAD) |
| 11 | MERGE | orchestrator | If `main` moved since sign-off (a parallel node merged): `git merge main` into the branch and the full suite (g1–g5). The sign-off carries only when the sync had no conflicts, the suite is green and the node's own diff is unchanged (branching C5); then the merge commit body says "synced with <sha>, suite green, sign-off carried". Otherwise QA re-runs (a red suite goes to FAIL-1 first) and David signs again; the fresh sign-off commit overwrites `signed_off`, the matrix and `time.md` (time then runs start → the latest sign-off). Then `ExitWorktree`; in the main checkout `git merge --no-ff feature/<n>` (a merge commit, so every branch SHA survives); `git worktree remove`; `git branch -d`; `git push origin main` (an `ask` prompt David approves; CI on `main` runs the full suite and e2e; nothing deploys); print MERGED; `/save-context --checkpoint` | merge clean; `main` HEAD is the merge commit | merge commit `merge(<n>): <title>`, `Step: merge` |
| 12 | RELEASE | orchestrator, only after a `release: true` node | Branching C8, which owns every detail (the question, the CI check, the tag, the push, the checks after deploy) | branching C8 | — |

### C4. Gates (B2: cheapest first)

| Gate | Command (ASSUMES testing for exact strings) | Failure kind |
|---|---|---|
| g1 build | `dotnet build Aries.Bookings.sln -warnaserror`; `dotnet format --verify-no-changes`; in `src/Aries.Bookings.Web`: `npm run lint`, `npm run build` | mechanical |
| g2 unit | `dotnet test` on Domain, Services and Architecture test projects; `npm test` | behavioural |
| g3 integration | `dotnet test tests/Aries.Bookings.Api.Tests` (Testcontainers Postgres; needs Docker running) | behavioural (Docker down = environment) |
| g4 coverage | testing C8's rule-coverage check scoped to this node's rules: they have tests and the tests pass | behavioural |
| g5 ratchet | testing's ratchet command against `main`: per rule, the test count never drops; a deleted test file fails unless `tests/ratchet.rulings.txt` holds David's `drop test: <path>` for it | mechanical (back to the api-tester or web-tester that dropped it) |

**F2 builds the seams before any feature:** the four layers, the ports in Services, internal Persistence records
and mappers, `Result`/`RuleViolation`/problem details, and architecture tests A1–A12 (architecture owns them). In F2 the orchestrator creates the projects and
references (C2) straight after SETUP; the api-tester then writes A1–A12 in F2's RED (they are frozen once on `main`).
`/feature` refuses F3 and later while `tests/Aries.Bookings.Architecture.Tests/` is not on `main`.

### C5. QA and sign-off (SIGN-1)

- `/qa <n>` runs, on the feature branch after step 8's sync: the full suite (g1–g5 on HEAD); the app locally
  against its own throwaway Postgres container, API on port `5080 + slot` (slot 0 or 1, so two nodes don't clash);
  the Postman collection with the `local` environment as a **smoke** (every folder so far, ASSUMES testing's
  runner); and, when `has_ui`, the UI check: the node's parity specs, the pixel baselines for the node's screens
  only, and every e2e journey written so far, with screenshots at 1440 and 390 saved to `docs/qa/<n>/`. Then it
  stops the app and the container.
- It writes `docs/qa/<n>.md`: one row per thing tried, `| Rule | What was tried | Result |`, where result is
  `pass`, `fail: <one line>` or, for the Postman smoke only, `warn: <one line>`. A row cites the test count for
  that rule, or the request and status, or the screenshot.
- A failed row never reaches David as a sign-off request: it goes to FAIL-1 first. The Postman smoke is not a
  gate: a failed request is a `warn` row David reads at sign-off. A changed pixel baseline is a `fail` row unless
  David has typed `baseline: <screen>` for that screen in this node.
- **Rulings.** Three kinds are rulings, not change requests: a changed baseline, a dropped test file and a lower
  rule count. David may type the short forms `baseline: <screen>` and `drop test: <path>`. The orchestrator writes
  each to `tests/ratchet.rulings.txt` in testing C10a's format exactly,
  `<RULE-ID | path | baseline:<screen>> · David, <date> · <words>`, commits it (`Step: work`), re-runs the
  affected check and re-prints SIGN-OFF. The sign-off commit quotes the node's rulings.
- When every row passes, the orchestrator prints SIGN-OFF (C10) and waits; the node shows `signoff` (C9).
- **"sign off"** (case and surrounding spaces ignored) is the gate. Claude never types it, infers it or signs for
  David. **Anything else is a change request** and goes to FAIL-1 with `source: david`, quoting him verbatim,
  except a ruling (above) or a message ending in `?`, which the orchestrator answers and then re-prints the
  sign-off line (Q8, decided).
- David's steers take the same route as any failure and are never counted (they are excluded from B3's repeat
  count).

### C6. FAIL-1: the failure route

**Mechanical failures (B1):** g1 (compile, lint, format), g5 (ratchet), a scope-check failure, a test passing on
a stub. The
raw output goes straight back to the producer that caused it, once, with no investigator. If the same step fails
mechanically again, it becomes behavioural.

**Behavioural failures:** g2–g4 after green, a reviewer or security FAIL, a failed QA row, David's change at
sign-off. Then:

1. Save the evidence to `docs/trace/<n>/findings/<k>-evidence.md` (gate output, verdict files, QA row, or David's
   words).
2. Dispatch `investigator` with: the evidence path, `docs/trace/<n>/prompts/`, the earlier findings for this node
   with their `root_cause_key`s, and the node's rule rows.
3. The stop hook validates the finding JSON (C8) and writes `findings/<k>.json`. One failure event may yield up to
   three findings when the causes differ.
4. Route by `root_cause_kind`:
   - `code` or `test`: go to step 5.
   - `brief` (the orchestrator's own prompt was wrong or missing something, B4): the orchestrator fixes the prompt
     as the finding says, notes the change in the finding, and re-dispatches. Automatic.
   - `spec` or `requirement` (B4): stop (the finding's `status: waiting`); print SPEC FIX (C10). David rules; the
     spec or `requirements.md` is edited only with his yes; the finding goes back to `open`; the loop for this node
     then continues from step 5 with the corrected criteria.
   - `harness`: stop; print the finding; the harness change rule applies (harness C13).
   - `environment` (Docker, network, a hosted service): print it; retry the gate once; then stop for David.
5. **Criteria check (B5):** each acceptance criterion has `effect`. All `tightens` (narrows behaviour an existing
   rule already requires) → apply automatically. Any `adds` or `changes` → print RULE CHANGE (C10) and wait
   (the finding's `status: waiting`; David's answer sets it back to `open`). `yes` applies
   them; anything else is a steer that goes back to step 2 with David's words.
6. **Repeat check (B3):** count earlier non-steer findings in this node with the same `root_cause_key`.
   - First time: normal.
   - Second time: the investigator's prompt already carried the earlier finding; the new finding must fill
     `different_approach` (what is different and why the last fix failed), and the finding's builder (item 7) is dispatched on `opus`.
   - Third time: stop (the finding's `status: waiting`) and print REPEAT (C10), one screen. David picks; his pick
     is a steer.
7. **Re-enter the loop:** the tester writes each testable criterion as a failing test (`Finding: <n>/<k>`); gate:
   the new tests fail on current HEAD. The builder makes them pass. An untestable criterion (`testable: false`, reason
   required, e.g. a naming or duplication finding) goes to the builder directly. Then step 6 (gates) from g1, then
   step 7 (both judges, round + 1), then 8–10. A finding from QA or David always re-runs QA.
   "The tester" and "the builder" here mean the finding's side: `layer: web` → `web-tester` and `web-builder`;
   any other code layer → `api-tester` and `api-builder`; a finding touching both sides runs api first, then web.
8. **Feed forward (B6):** each finding has `tags` and a one-line `lesson`. At every later node's SETUP the
   orchestrator collects lessons from `docs/trace/*/findings/*.json` whose tags meet the node's `tags` or rule
   prefixes, newest first, at most 10, and puts them in both testers', both builders' and the reviewer's prompts
   as "Lessons from earlier features" with their finding IDs.
9. **Time (B7, B8):** elapsed = now − the node's `Step: start` commit time. At each step boundary, if
   elapsed ≥ the box (`timebox_min`, default 90; David can say `timebox <n> <min>`), print PING (C10) once, then
   again every 30 min. The loop never stops for the box. At merge, time per feature (start commit → `Step: signoff`
   commit, with waiting for David shown apart, traceability C7) is printed and recorded for HAND-4.

P2 review findings never fail a node; they are listed in the verdict and collected for F8 polish (ASSUMES planning).

### C7. Parallel work

- At most **two** nodes `in_progress`. A second node may start only when neither node is in the other's
  `depends_on` chain (transitively) in `build.dag.yaml`. `/feature` checks both and refuses otherwise.
- Each runs in its own terminal, its own session, its own worktree. Each session drives only its node.
- Merges are local, one at a time: the main checkout is only ever on `main`, and only step 11 touches it.
- **One migration owner:** the in-flight node with `migrations: true` that started first owns migrations. A second
  node with `migrations: true` may add its migration on its branch, but it cannot merge before the owner merges
  (or is cut). At its step 8, if `main` gained migration files since its branch point, the orchestrator
  regenerates: delete this node's migration files, take main's model snapshot, run
  `dotnet ef migrations add <Name> --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api`,
  commit `build(<n>): regenerate migration` (`Step: work`), re-run gates.
- **How the second node catches up:** at each step boundary it checks whether `main` moved. It merges `main` in only at
  step 8 (and before merge), never mid-step, so producers never see the ground shift under them.
- Both sessions share `.git`; the second session learns of the first merge from `git log main`.

### C8. Receipts: verdict and finding schemas (v1)

The stop hook validates both and writes them; the `verdict-format` and `root-cause` skills carry them byte-identical.

```json
{ "schema_version": 1, "agent": "reviewer|security", "node": "F4", "round": 1,
  "head_sha": "<40 hex>", "verdict": "PASS|FAIL",
  "rules_checked": ["BOOK-1", "API1:2023"], "rules_missing": [],
  "findings": [{ "id": "R1|S1", "rule_id": "BOOK-1|API1:2023", "severity": "P0|P1|P2",
                 "file": "src/...", "line": 42, "what": "≤ 200 chars", "why": "…" }],
  "notes": [] }
```

Rules: `PASS` ⇔ no P0 or P1 finding and `rules_missing` empty. The reviewer's `rules_checked` must include every
node rule; security's lists the OWASP IDs it marked In. `head_sha` must equal HEAD. Findings are `R<n>` (reviewer)
or `S<n>` (security).

```json
{ "schema_version": 1, "id": "F4/3", "node": "F4", "k": 3, "rules": ["BOOK-1"], "status": "open|waiting|fixed",
  "source": "gate|reviewer|security|qa|david", "source_ref": "g3 | R2,S1 | qa row 4 | \"<David's words>\"",
  "what_failed": "…", "root_cause": "… with file:line",
  "root_cause_kind": "code|test|brief|spec|requirement|harness|environment",
  "root_cause_key": "kebab-case, reused when it is the same cause",
  "layer": "domain|services|persistence|api|web|tests|harness|docs",
  "files": ["src/...:42"], "proposed_fix": "in words, no code",
  "different_approach": null,
  "acceptance": [{ "id": "F4-3.1", "rule_id": "BOOK-1", "effect": "tightens|adds|changes",
                   "given": "…", "when": "…", "then": "…", "testable": true, "untestable_reason": null }],
  "brief_fix": null, "spec_fix": null,
  "tags": ["persistence", "time-range"], "lesson": "one imperative line for later briefs" }
```

Rules: `acceptance` has at least one item; `testable: false` needs `untestable_reason`; `root_cause_kind: brief`
needs `brief_fix {prompt_file, what_was_missing}`; `spec` or `requirement` needs `spec_fix {file, quote,
new_wording}`; a repeat (key seen before in this node) needs `different_approach`. B3 compares `root_cause_key`.
The investigator writes `status: open`. After that only the orchestrator changes it, and only that key: `waiting`
when it stops for David (B3, B4, B5), `open` again on his answer, `fixed` when the finding's criteria pass.

### C9. Resume

State is derived, not stored: the newest commit on `feature/<n>` (its `Step:` trailer), plus the newest verdict
and finding files. The node shows `waiting` when it has a finding with `status: waiting` (B3, B4, B5), and
`signoff` when its newest commit is `Step: qa` and there is no `Step: signoff` yet.
`/feature <n>` on a node with a worktree calls `EnterWorktree` and continues from the derived step. A gate result
is reused only if its HEAD equals the current HEAD. A sign-off wait survives a session end: re-running prints
SIGN-OFF again.

### C10. What David sees (plain text, these shapes)

```text
START   F4 bookings · rules BOOK-1..6, BOOK-9 · .claude/worktrees/F4 · box 90 min
        lessons: F3-2, F3-4 · in parallel: F5 (review) · migrations: owner

PING    F4 at 90 min · step review, round 2 · findings 2 · carrying on

RULE CHANGE  F4 finding 3 adds to BOOK-9:
        Given … When … Then …
        Type yes to add it, or tell me what to do instead.

SPEC FIX     F4 finding 4: the brief or spec was wrong
        docs/specs/api-contract.spec.md says "…"; proposed: "…"
        Type yes to change it, or tell me what to do instead.

REPEAT  F4: the same cause a third time (overlap-buffer-ignored)
        1. finding 2: <fix tried> · failed because …
        2. finding 5: <different approach> · failed because …
        3. finding 7: … 
        Options: A … (recommended) · B … · C cut BOOK-x to the backlog
        58 min on this node. Pick A, B, C or say something else.

CONFLICT F4 sync with main hit src/…; aborted. Tell me how to proceed.

SIGN-OFF F4 bookings, QA on <short sha>
        | Rule  | What was tried                               | Result |
        | BOOK-1| 9 tests; POST overlapping slot → 409 BOOK-1  | pass   |
        …
        tests 212/212 · reviewer PASS · security PASS · findings 2, closed · 74 min · harness 0.5 of 2 h
        Type "sign off", or tell me what to change.

MERGED  F4 merged to main <short sha> · 81 min · approve the push prompt (CI runs; nothing deploys)

RELEASE  branching C8's question and its RELEASED line, verbatim.

REQUEST F4 api-builder asks: package <name> <version> in <project> · why: …
        Type yes to add it, or tell me what to do instead.

GATE D2 directions review page: docs/design/directions.html (3 directions × book, admin-utilisation × 1440, 390)
        Pick one (A, B or C), and name any parts of another to borrow.
```

Nothing else interrupts David. Every other step reports one line as it finishes (`RED done · 14 tests · 0 pass`).

### C11. The design stage (F1, `/design`)

F1 runs on `feature/F1` in its own worktree (one of the two parallel slots, beside F2), with prompts saved first
(B4) under `docs/trace/F1/prompts/`, and merges like any node (C3 step 11) after D4. Content of each stage is owned
by ui-research, design-system and screens; this is the dispatch.

| # | `/design` stage | Dispatch | Check | Gate |
|---|---|---|---|---|
| 1 | `research` | **4 `researcher`s in one message**, one per group: (a) competitor teardown of 4–6 booking products; (b) screen-by-screen component inventory across them; (c) patterns and accessibility (pickers with dd/mm/yyyy entry, dense tables, charts from observed values, assistant conventions); (d) data shapes and every domain state. Each writes its own file under `docs/design/research/` with cited entry IDs | then **one `reviewer` with `design-review`** over the four files | — |
| 2 | `catalogues` | none: the main session writes `flows.md`, `screens.json`, `components.md`, `page-directions.md` and runs the coverage script | coverage script exits 0 | **D1: David signs the catalogues** |
| 3 | `directions` | one `creative-director` writes 3 directions to `directions.json`; then **6 `designer`s in one message**: each of the 3 directions on the 2 canary screens (`book`, `admin-utilisation`), each mockup at 1440 and 390; a script renders the 6 onto one review page | `design-review` over the directions and mockups | **D2: David picks one direction** (he may name parts of another to borrow; recorded verbatim) |
| 4 | `kit` | tokens, `kit.css` and the components of `components.md` (including UX-1's `date-field`, dd/mm/yyyy whatever the browser locale), split into component batches, **3–4 `designer`s in one message**; then one `designer` for the kitchen sink (every component in every state) | `audit-kit.mjs` exits 0 | **D3: David signs the kit** from screenshots |
| 5 | `screens` | **waves by flow group** (member, then admin, then assistant), **4–6 `designer`s in one message** per wave; every prompt starts with the wave's shared preamble `docs/trace/F1/prompts/wave-<group>-preamble.md` verbatim (signed direction, kit path, the screen rules), then that screen's IDs and states; every screen × every state at 1440 and 390, from the kit only | `audit-screens.mjs` exits 0; **one `design-review` per wave**; the main session looks at every screen's screenshots | **D4: David signs the screens** |

- **Parallel dispatches are one role at a time** and start on a clean tree; the orchestrator commits the batch
  once every agent has stopped and the scope check passes (`design(F1): <stage> <batch>`, `Step: work`).
- **Look before fanning out.** No batch or wave starts until the main session has opened the previous batch's
  screenshots and compared them with the signed (or picked) artefact before it: the picked direction before the
  kit batches, the signed kit before the first wave, the previous wave before the next. A script PASS is not a
  look. A mismatch goes back to that batch's designer with the screenshot path, before anything else is dispatched.
- **A `design-review` FAIL** goes back to the producers of the batch once with the verdict; a second FAIL for the
  same batch stops and shows David both verdicts.
- At each gate the orchestrator prints the gate shape (C10) with the review page path and waits. David's words are
  written verbatim to `docs/design/signoff.md` (ASSUMES screens). Only his explicit sign-off (or, at D2, his pick)
  passes a gate.

## Open questions

- OQ1: settled by David, 2026-11-17 (R-I: "branch `feature/<node>` + worktree cut from `main`"): every node in its
  own worktree (O2-A).
- Decided by David, 2026-11-17 (Q8): at sign-off, a message ending in `?` is answered and the sign-off prompt is
  shown again (SIGN-1, C5).
