---
spec: traceability
status: decided
written: 2026-11-17
depends-on: [planning, orchestration, harness, testing, deployment, branching, e2e]
rules: [B6, B7, HAND-4, SIGN-1, FAIL-1]
---

# traceability.spec.md

The lean trail: rule → tests → commits → QA row → David's sign-off, plus findings and time per node. Everything
comes from git, the test reports and a few files written by hand. There are no hook logs.

## Dependencies

- planning: node IDs and the DAG (`docs/plans/build.dag.yaml`), `signed_off`, `cut`, `cut_order`. This spec's tool
  also runs planning's `plan-check` (planning C14).
- ASSUMES (testing): tests carry `[Trait("Rule", "<ID>")]`. The full suite writes xUnit XML reports to
  `artifacts/test-results/*.xml` with
  `dotnet test -- --report-xunit --results-directory artifacts/test-results`. Angular tests, if any carry rules,
  start their title with `<ID> · ` and write JUnit XML to `artifacts/test-results/web.junit.xml`. The rule-coverage
  check that requirements §4 asks for is testing's C8 (a test in Architecture.Tests, run by `dotnet test`), with
  `tests/rule-coverage.pending.txt` and `tests/rule-coverage.exempt.txt`. This tool doesn't repeat it; the matrix
  reads those two files to show a rule's status.
- ASSUMES (orchestration): the QA table for a node is `docs/qa/<node>.md` with the header
  `| Rule | What was tried | Result |`, and Result is `pass` or `fail`.
- ASSUMES (orchestration, harness): orchestration owns the finding record's schema. This spec reads only its keys
  `id`, `node`, `rules`, `source`, `root_cause_key`, `tags` and `status` (C8). The investigator is read-only;
  harness's `stop.mjs` writes its final message verbatim as `findings/<n>.json`, as it does the verdicts.
- ASSUMES (orchestration, harness): per node, orchestration writes every dispatch prompt to
  `docs/trace/<node>/prompts/<nn>-<agent>.md`, each gate result to `gates.log` and each review packet to
  `packet-<round>.md`. Harness's `stop.mjs` (SubagentStop) schema-checks each reviewer and security verdict and
  writes it to `verdicts/<round>-<agent>.json`. They are kept: the verdicts are the receipt that producer ≠ judge.
  The sign-off commit body also quotes each verdict in one line.
- ASSUMES (harness): `settings.json` denies `git commit --no-verify` and `git push --force`, so the commit-msg hook
  can't be skipped quietly. CI is the backstop either way (C4).
- ASSUMES (deployment): the GitHub Actions workflow can run one extra step, `trace check-commits`, after the
  tests.
- ASSUMES (testing): the test ratchet is testing's alone (`scripts/test-ratchet.mjs`, `tests/rule-counts.json`,
  `tests/ratchet.rulings.txt`, testing C10a). This tool doesn't repeat it.
- ASSUMES (e2e): the Postman collection `tests/postman/aries-bookings.postman_collection.json` has one folder
  per node and request names that start with the rule ID; QA's smoke run of it writes rows to the node's QA table.
- ASSUMES (branching): every node lands on `main` by a merge commit (`Step: merge`), so every branch commit's SHA
  survives; releases are `live-<node>` tags and make no commit.

## Research

- **D4 (ruled).** It drops "trace trails and activity logs". It keeps "rule IDs tied to tests". B7 asks for time
  per feature from commits, for HAND-4.
- **uInsure's traceability spec.** It had:
  - three trails per node: `activity.jsonl` from a PostToolUse hook, `loop.jsonl` from orchestrator events, and
    `verdicts/*.json` from a SubagentStop hook;
  - a generated node README, `walkthrough.md` and PR body;
  - a completeness check that compared the hook records against git;
  - a `chore(trace)` commit per node;
  - six trailers: `Agent, Plan, Node, Rule, TDD, Fixes-Finding`, with `Agent/Plan/Node` checked by a PreToolUse
    guard.

  It then needed four amendments in four days (merge-commit backfill, gates-stage check, ui PR body, harness and
  amendments JSON). In the harness study §6, 741 `plan(`/`chore(trace)` commits stand against 154 green ones.
- **David, 2026-11-17 ("apply").** The agents are now `api-tester`, `web-tester`, `api-builder`, `web-builder`,
  `reviewer`, `security`, `investigator`, `researcher`, `creative-director`, `designer`; a test ratchet gate (per
  rule, the count of tests never goes down from `main`); Postman restored for QA's by-hand and smoke calls; merge
  commits on `main` for every node.
- **What to keep from it:**
  - trailers queried with plain git;
  - `[Trait("Rule", …)]`;
  - a matrix row for every rule;
  - "generated" kept apart from "written";
  - a check that fails loudly.
- **git (fetched git-scm.com/docs/githooks, 2026-11-17).**
  - `commit-msg` "takes a single parameter, the name of the file that holds the proposed commit log message".
  - "Exiting with a non-zero status causes the command to abort".
  - It is invoked by `git commit` and `git merge`.
  - It "can be bypassed with the `--no-verify` option".
  - `core.hooksPath` moves the hooks directory, and worktrees share it.
  - Trailers parse with `git interpret-trailers --parse`, and query with `git log --format='%(trailers:key=Rule,valueonly,separator=%x2C)'`
    (uInsure's traceability spec R2, verified there on git 2.49).
- **xUnit v3 on Microsoft Testing Platform (fetched xunit.net, 2026-11-17).**
  - `--report-xunit` writes the xUnit XML v2 format.
  - That format carries `<traits><trait name="…" value="…"/></traits>` on each `<test>`, with
    `result="Pass|Fail|Skip|NotRun"` (fetched xunit.net/docs/format-xml-v2).
  - So rule → pass/total comes straight from the report. The source-grep-plus-TRX join that uInsure needed is not
    needed here.
- **The tool language.** Node with no npm dependencies has no YAML parser, and the DAG is YAML.
  - .NET 10 runs a single `.cs` file with `dotnet run file.cs`, and pulls a package with `#:package Name@version`.
    Builds are cached. A `Directory.Build.props` in a parent folder applies to it, so the tool gets its own
    (fetched learn.microsoft.com/dotnet/core/sdk/file-based-apps, 2026-11-17).
  - YamlDotNet's latest version is 18.1.0, dated 2026-06-26 (fetched nuget.org/packages/YamlDotNet, 2026-11-17).
  - One C# file in the language of the rest of the backend is the simplest tool David can explain.

## Options

**A. Trailer check**
- A1 A `commit-msg` git hook (sh, about 40 lines), with CI re-checking every commit since `trailers-start`.
  **Recommended.**
- A2 A PreToolUse guard on `git commit`, as uInsure did. It only sees Claude's commits, it parses heredocs badly,
  and it is harness weight the interview would have to explain.

**B. The tool**
- B1 One C# file-based app, `tools/trace/trace.cs`, with YamlDotNet. **Recommended.**
- B2 Node with no dependencies. It would need a hand-written YAML subset parser.
- B3 A dotnet tool project. A `.csproj` and packaging for about 300 lines is more than the file-based app needs.

**C. Time per node**
- C1 From commit author dates, using the node's `start` and `signoff` commits, with a capped "active" figure beside
  wall clock. **Recommended.**
- C2 Timestamps logged by hooks. That is exactly the activity log D4 dropped.

## Recommendation

A1, B1, C1. The trail is git trailers plus test reports plus two hand-written file types (QA tables and
David's words in the DAG), plus the recorded files (C10). One script turns them into two generated pages. The
pages are regenerated in the sign-off commit, so there are no trace commits.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

## Contract

**C1. Layout.**

```text
docs/trace/
  README.md                   written once in F0: how to read the trail, the git commands in C9
  requirements-matrix.md      generated (C6)
  time.md                     generated (C7)
  <node>/prompts/<nn>-<agent>.md   recorded: every dispatch prompt, as sent (orchestration B4)
  <node>/gates.log            recorded: each gate's command, exit code and HEAD (orchestration)
  <node>/packet-<round>.md    recorded: the review packet for that round (orchestration)
  <node>/verdicts/<round>-<agent>.json   recorded: reviewer and security verdicts, schema-checked (harness stop.mjs)
  <node>/findings/<n>.json    recorded: one per FAIL-1 finding (C8, harness stop.mjs)
docs/qa/<node>.md             written: the SIGN-1 QA table (orchestration)
tools/trace/trace.cs          the tool (C5)
tools/trace/Directory.Build.props   contains only <Project />, so the root build settings don't apply to the tool
tools/trace/Directory.Packages.props   sets ManagePackageVersionsCentrally to false, so the root central versions (architecture C12) don't apply and the tool keeps its own `#:package` pin (C5); `dotnet run tools/trace/trace.cs -- <cmd>` works unchanged in the plain form
.githooks/commit-msg          the trailer check (C3)
```

**C2. Trailers.** Every commit after the `trailers-start` tag carries these:

| Trailer | Values | Required | Checked by |
|---|---|---|---|
| `Node` | a node ID in the DAG (`S`, `F0`…`F9`, `F10`…, `bug<n>`), or `inv<n>` with `docs/plans/inv<n>.md` present | always, exactly one | commit-msg hook; CI |
| `Step` | `start`, `red`, `green`, `refactor`, `qa`, `signoff`, `plan`, `work`, `merge` | always, exactly one | commit-msg hook; CI |
| `Rule` | a rule ID in a requirements.md table; repeatable | at least one on `red` and `green` | commit-msg hook (the ID exists); CI |
| `Finding` | `<node>/<n>`, the finding the commit answers; repeatable | when a commit answers a finding | CI (the file exists) |

- `work` covers commits that aren't TDD: specs, harness, design, docs.
- `merge` is the merge commit that lands a node's branch on `main` (branching C5), for every node from F1 on.
- `<agent>` in prompt file names is the dispatched agent's name, for example `03-api-builder.md`,
  `05-web-tester.md`, `02-researcher.md`.
- The existing `Co-Authored-By:` line is kept.
- Example:

  ```text
  feat(BOOK-1): refuse an overlapping booking with 409

  Node: F4
  Step: green
  Rule: BOOK-1
  Co-Authored-By: ...
  ```

- Merges are written as `git merge --no-ff feature/F2 -m "merge(F2): <title>" -m "$(printf 'Node: F2\nStep: merge')"`
  (branching C5).

What the trailers don't prove: whether a `red` commit really failed, or a `green` one really passed. The gates
check that, by running the rule's filter (ASSUMES orchestration B2). The trailer only says what the commit claims.

**C3. `.githooks/commit-msg`** (POSIX sh, LF line endings). F0 installs it with
`git config core.hooksPath .githooks` and then tags `trailers-start`. On the message file `$1`, it:
1. Parses with `git interpret-trailers --parse "$1"`.
2. Requires exactly one `Node`. The node must match `^  - \{id: <Node>,` or `^  - id: <Node>$` in the DAG, or
   `docs/plans/<Node>.md` must exist for `inv<n>`.
3. Requires exactly one `Step` from the C2 set.
4. For each `Rule`, requires `grep -qE "^\| <ID> \| (MUST|SHOULD|COULD) \|" requirements.md`.
5. Requires at least one `Rule` when `Step` is `red` or `green`.
6. Exits 1 with one line per problem, for example `commit-msg: Step 'fix' is not one of start|red|…`.

It never rewrites the message.

**C4. CI backstop.** After the tests, the workflow runs `dotnet run tools/trace/trace.cs -- check-commits`.
Failing it fails the build, as a rule-coverage failure in `dotnet test` (testing C8) already does, so Render's `autoDeployTrigger: checksPass` doesn't deploy it. This
catches `--no-verify`, a hook that was never installed in a fresh clone, and anything committed outside Claude.

**C5. `tools/trace/trace.cs`.**
- It is a .NET 10 file-based app: `#:package YamlDotNet@18.1.0`, with
  `System.Xml.Linq` and `System.Diagnostics.Process` for `git`.
- About 300 lines, plain top-level code with one method per subcommand.
- It is run as `dotnet run tools/trace/trace.cs -- <cmd>`.

| Command | Does | Exit |
|---|---|---|
| `plan-check` | planning C14 | 1 on any problem |
| `check-commits` | C2's rules on every commit in `trailers-start..HEAD`, plus `Finding` files exist | 1 on any problem |
| `matrix` | writes `docs/trace/requirements-matrix.md` (C6) | 0 |
| `time` | writes `docs/trace/time.md` (C7) | 0 |

- **Inputs:**
  - requirements.md tables: ID and priority;
  - the DAG;
  - `artifacts/test-results/*.xml`, the latest full-suite run;
  - `git log trailers-start..HEAD --format=%H%x09%aI%x09%s%x09%(trailers:key=Node,valueonly)…`;
  - `docs/qa/*.md`;
  - `tests/rule-coverage.pending.txt` and `tests/rule-coverage.exempt.txt` (testing C8);
  - the C8 keys of `docs/trace/*/findings/*.json`.
- A missing input is reported in the output's first line and never skipped silently. For example: `no test
  reports found: tests columns are blank`.

**C6. `requirements-matrix.md`.** One row for every rule ID in the requirements tables, in table order:

```text
# Requirements matrix
Generated by tools/trace/trace.cs from requirements.md, build.dag.yaml, artifacts/test-results, git and docs/qa
at <instant> (HEAD <sha7>). Do not edit.
| Rule | Pri | Node | Tests (pass/total) | Commits | QA | Findings | Signed off |
|---|---|---|---|---|---|---|---|
| BOOK-1 | MUST | F4 | 9/9 | 4 (red a1b2c3d → green d4e5f6a) | pass | 1 (F4/1) | David 2026-11-20 |
| CON-9 | COULD | F5 | — | — | — | — | cut 2026-11-21 |
| AGENT-5 | SHOULD | F7 | not built yet | | | | |
```

- **Tests** counts xUnit and JUnit tests whose trait or title carries the ID, including tests from nodes that touch
  the rule or fix it.
- **Commits** counts commits with that `Rule:` trailer, and names the first `red` and the first `green`.
- **QA** is the rule's row in the owning node's QA table, linked to `docs/qa/<node>.md`. `fail` wins over `pass`
  when there are several rows. A row from the Postman smoke run names its request, which starts with the rule ID,
  so a reader can re-run it from `tests/postman/aries-bookings.postman_collection.json`.
- **Signed off** is `David <date>` from the owning node's `signed_off`. A cut rule shows `cut <date>` from the
  DAG.
- **Tests** shows `not built yet` for a rule in testing's pending file, and `exempt: <reason>` for one in its
  exempt file. Whether a rule has a test is testing C8's check, not this page's.

**C7. `time.md` (B7, for HAND-4).** Times come from commit author dates (`%aI`, which survive merges), shown in
Europe/London.

| Column | How it's worked out |
|---|---|
| start | the node's `Step: start` commit; if there is none, its first commit |
| end | `signed_off.on` in the DAG (the latest, if a sync at merge forced a fresh sign-off, orchestration C3 step 11); if there is none, its last commit (marked `in progress`) |
| wall clock | end − start |
| active | the sum of the gaps between the node's consecutive commits that fall between start and end (a gap that crosses end counts only up to end), each gap capped at 60 min; active is never larger than wall clock (F0/1) |
| waiting for David | `signed_off.on` minus the last `Step: qa` commit |
| commits | the total, then by Step (red, green, refactor, other) |
| findings, attempts | the count of the node's finding files, and the DAG's `attempts` |
| budget | from the DAG, with `over` when wall clock is larger |

- A footer line gives:
  - the calendar span from the first commit to the last;
  - the overlap of F1 and F2, counted once in the span;
  - the totals for specs (`S`), harness (`F0`), design (`F1`, `AC`), build (`F2`–`F8`, bugs) and handover (`F9`).
- Commits from before `trailers-start` count as `S`.
- It states its limits in its header: commit time is not effort; "active" is a heuristic with a 60-minute cap;
  token and money costs are not measured.
- The README's "how the time was spent" is written by hand from this table and links to it.

**C8. Findings.** Each finding is a raw JSON file at `docs/trace/<node>/findings/<n>.json`, with n = 1, 2… per node.
- Its schema is orchestration's (ASSUMES).
- This spec needs these keys of the finding JSON:
  - `id: <node>/<n>`;
  - `node`;
  - `rules: [...]`;
  - `source`: one of `gate`, `reviewer`, `security`, `qa` or `david`;
  - `root_cause_key`, which B3 compares;
  - `tags: [...]` (B6);
  - `status`: `open`, `waiting` or `fixed`.
- The commits that answer it carry `Finding: <node>/<n>`.
- The matrix counts findings per rule. `check-commits` fails a `Finding` trailer whose file doesn't exist.
- How tags feed the briefs of later features (B6) is orchestration's.

**C9. When things run.**
- Every commit runs the commit-msg hook.
- At SIGN-1, after David types "sign off", the main session:
  1. writes `signed_off` and `status: done` in the DAG;
  2. runs `matrix` and `time`;
  3. commits the DAG and both pages in **one** `Step: signoff` commit (the QA table is already in the `Step: qa`
     commit), whose body quotes his words and the one-line verdict summary.
- CI runs `check-commits` on every push.
- `docs/trace/README.md` gives a reader with no harness these commands:
  - `git log --grep '^Rule: BOOK-1$'` for a rule's commits;
  - `git log --format='%h %(trailers:key=Node,valueonly,separator=%x2C) %(trailers:key=Step,valueonly,separator=%x2C) %s' trailers-start..`
    for the TDD story of every node;
  - `git blame` followed by the commit's `Node:` for where a line came from.

**C10. Generated, recorded and written.**

| Generated (the tool; never edited by hand or by an agent) | Recorded (written as it happens; never edited, except a finding's `status`) | Written (labelled by who) |
|---|---|---|
| `requirements-matrix.md`, `time.md` | `prompts/<nn>-<agent>.md` (orchestrator, before each dispatch) | QA tables (Claude runs QA and writes the results; David's "sign off" is the gate) |
| | `gates.log` (orchestrator, each gate) | `signed_off.words` and `cut[].words` in the DAG (David's words, verbatim) |
| | `packet-<round>.md` (orchestrator, before review) | commit subjects and bodies; `docs/trace/README.md`; the README's time section |
| | `verdicts/<round>-<agent>.json` (harness `stop.mjs`, schema-checked) | |
| | `findings/<n>.json` (harness `stop.mjs`, the investigator's final message verbatim; only `status` is changed later, by the orchestrator) | |

Every generated file starts with its `Generated by … Do not edit.` line.

What the trail doesn't prove:
- **Who typed "sign off".** The terminal transcript does; the DAG holds a copy of the words.
- **Which agent wrote a commit.** There is no `Agent` trailer, because a trailer nobody checks is self-report.
- **That the tests are good tests.** The reviewer judges that.

**C11. Dropped from uInsure, and why.**

| Dropped | Why |
|---|---|
| `activity.jsonl` (PostToolUse hook, every tool call) | D4 drops activity logs. Git already records what changed; the hook needed spikes, privacy rules and backfills |
| `loop.jsonl` (orchestrator events and gate receipts) | Gate results show in the QA table and in CI. A second event log has to be kept consistent with git |
| The completeness check over hook records | With no hook logs there is nothing to reconcile. `check-commits` tests the trailers; testing C8 tests rule coverage |
| Squash or rebase merges | Each loses the branch's SHAs, which uInsure then had to backfill. Merge commits keep them (branching C5) |
| `chore(trace)` and `plan(...)` commits | 741 bookkeeping commits against 154 green in uInsure. Here the pages ride the sign-off commit, and DAG status rides the start and sign-off commits |
| Node README, `walkthrough.md`, generated PR body | No PRs. The C9 `git log` command prints the walkthrough on demand |
| `Agent`, `Plan`, `TDD`, `Fixes-Finding` trailers; the PreToolUse trailer guard | There is one plan, so `Plan` adds nothing. `Step` replaces `TDD` and also covers non-TDD work. `Finding` replaces `Fixes-Finding`. `Agent` was only trustworthy because a hook checked it |
| `harness.json`, `amendments.json`, hash chain | They were for uInsure's UI trail explorer, which this repo doesn't have |

## Open questions

None. C5 picks C# over Node because Node with no dependencies can't read the YAML DAG. If David would rather have
the DAG as JSON and the tool in Node, only C5 and the DAG's file name change.
