---
spec: harness
status: decided
written: 2026-11-17
depends-on: [orchestration, planning, traceability, testing, architecture, web-architecture, design-system, screens, ui-research, deployment, branching, e2e]
rules: [HAND-1, HAND-4, SIGN-1, FAIL-1, B4, B6, B7, UX-1, UX-2, UX-3]
---

# harness.spec.md

The `.claude/` folder and root `CLAUDE.md` that build this app: who the agents are, what each may touch, which
skills exist, which few guards are mechanical, how sessions remember, and how much time the harness may cost.

## Dependencies

- orchestration (sibling, same writer): the `/feature` loop, FAIL-1, the verdict and finding schemas. This spec
  only names the agents and skills the loop dispatches and the hooks that check their receipts.
- ASSUMES (planning): `docs/plans/build.dag.yaml` holds nodes with `id`, `title`, `depends_on`, `rules`,
  `acceptance` (Given/When/Then), `status`, `migrations: true|false` and an optional `timebox_min`. The
  `plan-feature`, `plan-bug` and `plan-investigation` skills follow planning's contract; this spec only
  lists them and sets who may run them.
- ASSUMES (traceability): commit trailers are `Node:`, `Step:`, `Rule:` and, when a commit answers a finding,
  `Finding: <node>/<n>`;
  verdicts live at `docs/trace/<node>/verdicts/`, findings at `docs/trace/<node>/findings/<n>.json`, saved dispatch
  prompts at `docs/trace/<node>/prompts/`. Traceability owns the formats; the hooks here write to those paths.
- ASSUMES (testing): the gate commands are `dotnet build Aries.Bookings.sln -warnaserror`, `dotnet format
  --verify-no-changes`, `dotnet test` per test project, and in `src/Aries.Bookings.Web` `npm run lint`,
  `npm test`, `npm run build` (web-architecture C9). Angular unit tests are `*.spec.ts` files beside the code.
- ASSUMES (design-system, screens, ui-research): the kit is Angular code in `src/Aries.Bookings.Web/src/app/kit/`
  with a kitchen-sink route in `features/kit-sink/` (web-architecture C3); research, catalogues, mockups and the
  screen review page live in `docs/design/`. Those specs own what the design skills say.
- ASSUMES (ui-research): research files sit under `docs/design/research/` with cited entry IDs; the directions are
  `docs/design/directions.json`, written only by the `creative-director`.
- ASSUMES (e2e): the Playwright parity specs and e2e journeys live in `tests/Aries.Bookings.Web.UiCheck/`; the
  Postman collection is `tests/postman/aries-bookings.postman_collection.json` with its environments beside it.
- ASSUMES (branching): `main` is the integration branch and holds only merged nodes, so "exists on `main`" (G11)
  means "belongs to an already-merged node".
- ASSUMES (architecture): migrations live in `src/Aries.Bookings.Persistence/Migrations/`; architecture tests A1–A12
  live in `tests/Aries.Bookings.Architecture.Tests/`.

## Research

- **Requirements.** HAND-1: the harness ships in this repo and is written fresh for it. §4 lean loop (D4): keep rule
  IDs tied to tests, red → green → refactor, a fresh-context reviewer, context snapshots; drop PRs, trace trails and
  activity logs. FAIL-1 and B1–B8, SIGN-1, two parallel worktrees. The no-AI round: every guard must be explainable.
- **uInsure's agents-skills spec** (contract: roster, universal rules, frontmatter template, skills table, line
  caps). Kept: one job per agent, a write scope per role, final message is one JSON receipt, no agent spawns agents
  or loads skills, agents never read specs, producer ≠ judge. Changed: no `git` agent (uInsure's own amendment
  A6 moved mechanical git to the orchestrator because the agent spent 2–6 minutes per run fighting hooks).
- **uInsure's guardrails spec** (guard manifest G1–G14, 830 lines with amendments; `guard-bash` 899 lines). The
  study of its build: 48% of PRs were harness work, 741 bookkeeping commits against 154 green ones, and "every novel
  situation became a new route, guard and test". The guards that paid were the cheap ones: per-role write scope
  (G1/G3), read-only judges (G12), no force push or `--no-verify` (G5/G11), the privacy scan (G10) and the verdict
  schema check at `SubagentStop`. The expensive ones (stub grammar G2, trailer checks G9, the PR gate G14, dispatch
  byte-matching G15, `main-locked` markers) guarded steps we no longer have (PRs, a git agent) or cost more than
  they caught.
- **uInsure's context spec** (C1–C9: snapshot file, body, `/save-context`, `/load-context-chain`, `/orient`,
  privacy denylist, SessionStart hook). Ported in shape; cut from 15 frontmatter keys to 9 and 200 lines to 120.
- **Claude Code docs, fetched 2026-11-17.** Sub-agents (https://code.claude.com/docs/en/sub-agents): `tools`,
  `disallowedTools`, `model` (`sonnet|opus|haiku|fable|<id>|inherit`), `effort`, `skills` (full text injected at
  start); unknown fields silently ignored; `tools` has no path scoping ("use PreToolUse hooks"); subagents can spawn
  subagents unless `Agent` is removed; `permissionMode` is ignored under a bypass, acceptEdits or auto parent.
  Hooks (https://code.claude.com/docs/en/hooks): `agent_id`/`agent_type` and `cwd` in the input; PreToolUse denies
  by exit 2; `SubagentStop` can block and should read `last_assistant_message`. Permissions and modes
  (https://code.claude.com/docs/en/permissions, …/permission-modes): deny → ask → allow; "Deny rules block in every
  mode, including bypassPermissions"; ask rules still prompt; "Allow rules have no effect in bypassPermissions";
  PreToolUse hooks run for every tool before the prompt. Worktrees (https://code.claude.com/docs/en/worktrees):
  `${CLAUDE_PROJECT_DIR}` stays at the main checkout, `cwd` follows; isolation "doesn't track which files a shell
  command writes", hence the `git status` check at stop.
- **OWASP**, fetched 2026-11-17: API Security Top 10 latest is **2023** (https://api-security.owasp.org/, API1–API10);
  Top 10 for LLM Applications latest listed is **2025** (https://genai.owasp.org/llm-top-10/, LLM01–LLM10). The
  security checklist cites these IDs.
- **David, 2026-11-17 ("apply"):** ten agents (testers and builders split by API and web side; `researcher` and
  `creative-director` added for F1), the new skills in C5, protected files (C7 G11), and design review by the
  `reviewer` in F1. **uInsure's build:** its builders changed project files and references freely, and its
  architecture seams were added after its first feature, costing a node; hence G11 and the F2 seams (orchestration).

## Options

**H1. How write scope is enforced**
- A. One PreToolUse path hook for file tools, plus a `git status` check when a producer stops (catches shell
  writes). Judges get no write tools at all. (recommended)
- B. Tool lists and prose only. Cheapest, but a builder can still edit a test through Bash.
- C. uInsure's full set (stub grammar, trailer checks, PR gate). Not worth it without PRs.

**H2. Who runs git**
- A. The orchestrator commits after each dispatch, with the trailers; agents may only read git. (recommended)
- B. Each producer commits its own step. Needs git write in three agents and a trailer guard.

**H3. How spec contracts reach agents** (agents never read specs)
- A. A script copies each spec's `## Contract` section verbatim into `docs/contracts/<spec>.md`; agents read those.
  No retelling, so no drift. (recommended)
- B. Hand-written skill digests of each contract (uInsure). Slow to write and they drift.

## Recommendation

H1-A, H2-A, H3-A. Ten agents, ten main-session skills, fourteen preloaded skills, three Claude hooks and one git
hook, one self-test. F0 is time-boxed to 3 h (Q1). After F0 the harness changes only through the rule in C13.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

## Contract

### C1. Files

```text
CLAUDE.md                              ≤ 60 lines
.claude/settings.json                  C10
.claude/agents/<name>.md               ten agents, body ≤ 80 lines each
.claude/skills/<name>/SKILL.md         C5, C6; body ≤ 150 lines (feature and design ≤ 200)
.claude/hooks/guard.mjs                C8 (PreToolUse)
.claude/hooks/stop.mjs                 C8 (SubagentStop)
.claude/hooks/session-start.mjs        C11
.claude/hooks/lib/roles.mjs            the role table in C3, read by both hooks and by the orchestrator
.claude/hooks/hooks.test.mjs           C9 self-test (node:test, no npm packages)
.claude/hooks/privacy.txt              C12 generic patterns (committed)
.githooks/pre-commit                   C12 privacy scan
scripts/extract-contracts.mjs          H3-A: copies each spec's ## Contract to docs/contracts/<spec>.md
```

Hook scripts are Node, built-ins only, ≤ 350 lines together (lib and test excluded; raised from 300 on
2026-11-17 for the ten-role table and G11). Nothing in `.claude/` is
copied from another project; it is written for this repo in F0.

### C2. CLAUDE.md (outline, in this order; contract only, no rationale; every agent loads it)

1. What this is: Aries resource booking, .NET 10 API + Angular, one line; `requirements.md` is the single input.
2. Layout: `src/` projects, `tests/` projects, `docs/specs`, `docs/contracts`, `docs/plans`, `docs/trace`,
   `docs/qa`, `docs/design`, `docs/context`.
3. Session ritual: `/orient` first; `/save-context` at each step boundary the loop names.
4. Commands David uses: `/feature <node>`, `/qa <node>`, `/plan-feature`, `/plan-bug`, `/plan-investigation`,
   `/design <stage>`.
5. Hard rules: Claude never types or assumes "sign off"; no force push, no `--no-verify`, explicit `git add <paths>`;
   agents never read `docs/specs/` or `requirements.md`; harness files change only under C13; a new package or
   project reference is a request in a receipt, applied by the orchestrator only on David's yes (G11).
6. Build and test commands (testing's list).

### C3. Agent roster

Every agent: `Agent` and `Skill` absent from `tools` and listed in `disallowedTools`; no `WebFetch`/`WebSearch`
except the `researcher`; `permissionMode` and `isolation` not set (the session's worktree carries them). Final
message is one JSON object. Producer JSON is a report: the orchestrator runs every gate itself. The orchestrator is
the main session, not an agent. Every write scope below is minus the protected files (C7 G11).

Short names in the table: **API code** = `src/Aries.Bookings.{Domain,Services,Persistence,Api}/**`; **web code** =
`src/Aries.Bookings.Web/**` outside `src/app/kit/**`; **API tests** =
`tests/Aries.Bookings.{Domain,Services,Api}.Tests/**`, plus `tests/Aries.Bookings.Architecture.Tests/**` for files
not yet on `main` (G11).

| Agent | Model / effort | `tools` | Job | Inputs (from the saved dispatch prompt) | Write scope (hook) | Final JSON |
|---|---|---|---|---|---|---|
| `api-tester` | opus / high | Read, Grep, Glob, Edit, Write, Bash | Red on the API side: failing domain, services, integration and architecture tests for the node's rules and criteria, plus throwing C# stubs they need to compile; keeps the node's Postman folder current; in FAIL-1, the finding's criteria as failing tests | node, step, rule rows, acceptance criteria, finding path (FAIL-1), lessons | API tests; `tests/postman/**`; API code for throwing stubs only (bodies throw `NotImplementedException`; the reviewer checks this) | `{agent, node, step, tests[{name, file, rule_id}], requests[], notes[]}` |
| `web-tester` | opus / high | Read, Grep, Glob, Edit, Write, Bash | Red on the Angular side: `*.spec.ts`, a Playwright parity spec per node screen, the e2e journeys testing gives the node, plus throwing component and service shells | as api-tester, plus the node's `screens` and `regions_in_scope` | web code `*.spec.ts`; `tests/Aries.Bookings.Web.UiCheck/**`; web code for shells only (render nothing or throw) | as api-tester |
| `api-builder` | sonnet / medium | Read, Grep, Glob, Edit, Write, Bash | Green and refactor on the API side, outside-in: domain → services → persistence → api; fixes its own mechanical failures | node, step, failing test names, gate output or finding path | API code except tests; `.editorconfig`, `.gitignore`, `Dockerfile`, `.dockerignore`, `render.yaml`, `.github/workflows/**`; `README.md` in F9 only | `{agent, node, step, layer, files[], tests_run[], requests[], notes[]}` |
| `web-builder` | sonnet / medium | Read, Grep, Glob, Edit, Write, Bash | Green and refactor on the Angular side: screens from the kit, wired to the API | as api-builder, plus the node's signed `screen.json` paths | web code except `*.spec.ts`; never API code | as api-builder |
| `reviewer` | opus / high | Read, Grep, Glob | Fresh-context judge: rules met, TDD order from the commit log, test strength, code quality, slop; in F1, runs `design-review` | node, round, head_sha, rule rows, review packet path | none | verdict JSON (orchestration) |
| `security` | sonnet / high | Read, Grep, Glob | OWASP API 2023, web security and LLM 2025 checks on the diff | as reviewer; never the reviewer's verdict | none | verdict JSON (orchestration) |
| `investigator` | opus / high | Read, Grep, Glob | Root cause of one behavioural failure; proposes a fix and new Given/When/Then criteria; never writes code | node, failure evidence path, saved prompts path, previous findings | none | finding JSON (orchestration) |
| `researcher` | sonnet / medium | Read, Grep, Glob, Write, WebFetch, WebSearch | F1 only: one research question group; every entry cited (fetched URL or file) with an entry ID; never designs | question group, output file, entry-ID prefix | `docs/design/research/**` | `{agent, stage, files[], entries[], notes[]}` |
| `creative-director` | opus / high | Read, Grep, Glob, Write | F1 only: the 5 directions, concept before layout, each citing research entry IDs | signed catalogues, research files | `docs/design/directions.json` | `{agent, stage, files[], directions[], notes[]}` |
| `designer` | opus / high | Read, Grep, Glob, Edit, Write, Bash | F1: direction mockups, tokens and kit, kitchen sink, screens; later, kit changes a feature needs | stage, screen or component IDs, signed artefacts so far | `docs/design/**` except `research/**` and `directions.json`; `src/Aries.Bookings.Web/src/app/kit/**`; `src/Aries.Bookings.Web/src/app/features/kit-sink/**` | `{agent, stage, files[], screenshots[], rule_ids[], notes[]}` |

`requests[]` is how a producer asks for a protected change: `{kind: "package|reference|protected-file", what,
why}`. The orchestrator shows each to David; only his yes applies it, and the orchestrator makes the change itself.

Frontmatter template:

```markdown
---
name: api-builder
description: Green and refactor on the API side for one node, outside-in. Dispatched by /feature only.
tools: Read, Grep, Glob, Edit, Write, Bash
disallowedTools: Agent, Skill, NotebookEdit, WebFetch, WebSearch
model: sonnet
effort: medium
skills: [architecture, tdd, dotnet-api, owasp-api, code-quality]
---
<!-- body: role · inputs · steps · output JSON · never-list -->
```

Never-lists (in each body): testers never weaken, skip or delete an existing assertion or test file and never use
random test data; builders never edit a test, never catch-and-swallow to go green, never use
`DateTime.Now`/`UtcNow`, never add a package or reference (they put it in `requests[]`); the web builder never
touches API code and the API builder never touches web code; judges never propose patches, never take producer JSON
or commit messages as evidence; the investigator never claims a cause without `file:line`; the researcher never
proposes a design; the creative-director never draws layout before the concept.

### C4. How agents get contracts

- `node scripts/extract-contracts.mjs` copies the `## Contract` section of every `docs/specs/*.spec.md` verbatim to
  `docs/contracts/<spec>.md`, with a header line naming the source spec and its `status`. It runs in F0 and after
  any spec change; the output is committed. Agents read `docs/contracts/` and never `docs/specs/` (C8).
- The orchestrator pastes the node's rule rows (ID, requirement, interpretation) into each dispatch prompt.
  Agents never open `requirements.md`.

### C5. Skills preloaded into agents (`user-invocable: false`, never `disable-model-invocation`)

| Skill | Loaded by | Content |
|---|---|---|
| `architecture` | api-tester, web-tester, api-builder, web-builder, reviewer, investigator | Points to `docs/contracts/{architecture,data-model,api-contract,assistant}.md`; the four layers and their direction; `Result<T>`, `RuleViolation`, problem details; `TimeProvider`; UTC instants, Europe/London rules, half-open [start, end) |
| `tdd` | api-tester, web-tester, api-builder, web-builder, reviewer | The node order red (tests plus throwing stubs) → green → refactor; red fails for the right reason; one `[Trait("Rule", "<ID>")]` per rule test; sentence test names; builders with valid defaults; Testcontainers Postgres for API tests; `FakeTimeProvider`; agents run only the tests they are turning; parity specs per testing and screens |
| `dotnet-api` | api-builder, api-tester, reviewer | SOLID applied pragmatically: one job per class, interfaces only at real seams, no speculative abstraction, rule of three; async with `CancellationToken` all the way down; EF reads `AsNoTracking`; no N+1 (one query per list, `Include` or projection); structured logging with message templates; the banned APIs (`BannedSymbols.txt`); Mapperly mappers (`[Mapper] internal static partial`; `Restore` stays hand-written; architecture C15), never AutoMapper; ports declared in Services only |
| `angular-web` | web-builder, web-tester, reviewer, designer | Points to `docs/contracts/web-architecture.md`; standalone components, signals, `OnPush`, typed reactive forms; no business logic in components; UX-1 en-GB dates and 24-hour times only through the one time helper; UX-2 a write's control is disabled and busy until the server answers, nothing shown before it confirms; UX-3 reference data through the session cache service, cleared on any write; accessibility (labels, focus, keyboard, never colour alone); never `innerHTML`; kit-only screens, props in and markup out |
| `owasp-api` | api-builder, security | Prevention side of API1–API10:2023: object- and function-level authorisation on every endpoint, no mass assignment (DTOs only), input bounds, rate limits, no excess data in responses, safe server-side calls |
| `web-security` | web-builder, security | XSS (Angular escaping, no `innerHTML`, no `bypassSecurityTrust*`), token storage as web-architecture says, CSP, no secrets or keys in the bundle |
| `code-quality` | api-builder, web-builder, reviewer | Small functions, intention-revealing names, no dead code, no comments restating code, guard clauses, one level of abstraction per function, no catch-all handlers |
| `review-checklist` | reviewer | Every node rule has a success and a failure test; red commit before green (from the `Step:` trailers in the packet); no assertion weakened after red; the testers' `src/` changes are throwing stubs only and none is left after green (a review check, not a guard: G1 lets the testers write stubs); status codes match api-contract; slop list (dead code, comments restating code, speculative generality, invented requirements, catch-all handlers) |
| `security-checklist` | security | API1–API10:2023 each marked In or Out for this app with the grep that checks it; for F7, LLM01, LLM02, LLM05, LLM06, LLM07:2025 (prompt injection, key exposure, output handling, excessive agency, system prompt leakage) against AGENT-2/3/6; secrets in the diff; raw SQL |
| `verdict-format` | reviewer, security | The verdict schema from orchestration, byte-identical (the self-test diffs it) |
| `root-cause` | investigator | Work from the evidence only; symptom vs cause; one cause per finding with `file:line`; the root-cause kinds (incl. "the brief was wrong"); reuse an earlier `root_cause_key` when it is the same cause; a repeat must say why the last fix failed; the finding schema |
| `interface-craft` | designer | The application-surface method, in this order: name the screen's one question; establish place (entry and empty states only); draw the data's own shape once at feature scale from observed values only (a gap is information); make the answer the loudest thing (tabular numerals, glyph + word, never colour alone); one static signature per screen; every state (populated, empty, loading, error, overflow, and the domain states: clash, violation, pending, cancelled, released, out-of-hours, assistant misunderstood); one primary action; then cut the weakest 10%, never a state. Points to `docs/contracts/{ui-research,design-system,screens}.md`: 1440 and 390, regions tagged with requirement IDs, screenshots from a script, kit-only composition |
| `creative-direction` | creative-director | Each direction carries `governingIdea`, `singleMindedProposition`, `interfaceEmphasis` (which interface-craft levers it leans on), `excludes` (≥ 3), `layoutArchetype` and `toneRegister` (distinct across directions), `signatureMove`, `world`, `derivedStyle` (palette with WCAG AA pairs, type, density), `voiceSample`, `citations` (research entry IDs; an uncited claim is slop) |
| `design-review` | reviewer (F1) | Checks words (real copy, no lorem, the voice), facts (every claim cites a research entry), states (every state each screen lists is drawn), coverage (every screen, region and requirement ID in the catalogues is present); never judges taste; same verdict schema, `rules_checked` = the requirement IDs checked |

### C6. Main-session skills

| Skill | Who runs it | What it does |
|---|---|---|
| `orient` | David, at session start | C11 steps, then runs `/load-context-chain` verbatim |
| `load-context-chain` | `/orient`, after a compact | C11; read-only; stops for David's confirmation |
| `save-context` | orchestrator at boundaries, David | C11; writes one snapshot |
| `plan-feature` | David | Adds a new feature as DAG node(s) with rules and acceptance (planning). This is how the harness takes new features: the new node then runs through `/feature` like any other, with no harness change |
| `plan-bug` | David, orchestrator | A defect found after a merge becomes a node whose first criterion reproduces it (planning) |
| `plan-investigation` | **David by hand only** (`disable-model-invocation: true`) | A time-boxed question (planning). FAIL-1 never opens one |
| `feature` | David: `/feature <node>` | The loop (orchestration contract) |
| `qa` | `/feature`, or David: `/qa <node>` | SIGN-1's QA run and table, with the Postman smoke and the e2e journeys (orchestration) |
| `design` | David: `/design research\|catalogues\|directions\|kit\|screens` | Runs F1 (orchestration C11): `researcher` ×4, the catalogues, `creative-director` and `designer`s, kit batches, screen waves, `reviewer` with `design-review`, gates D1–D4 (design specs own the stage content) |
| `harness-change` | David | C13: a timed, approved change to `.claude/` |

### C7. Guardrails kept (and nothing else)

| ID | Law | Enforced by |
|---|---|---|
| G1 | Each agent writes only its scope (C3) | `guard.mjs` on Edit/Write/NotebookEdit (hook) + `stop.mjs` `git status` check at stop (hook) + orchestrator re-runs the same check before each commit |
| G2 | Judges are read-only | `tools: Read, Grep, Glob` only (frontmatter) + G1 gives them an empty scope |
| G3 | No agent reads specs or `requirements.md` | `guard.mjs` denies Read/Grep/Glob on `docs/specs/**` and `requirements.md` for any call with `agent_id` (hook) |
| G4 | Agents don't run git writes or `gh` | `guard.mjs` on Bash/PowerShell for subagents: allow only `git status\|diff\|log\|show\|rev-parse\|ls-files\|blame`; deny `gh` (hook) |
| G5 | No force push, no `--no-verify`, no hook bypass, nobody merges on GitHub | settings `deny` (holds in bypass) + `guard.mjs` catches wrapped forms (`sh -c`, `-f`, `--force-with-lease`, a refspec starting with `+` such as `+main:live`, `git -c core.hooksPath`, `commit -n`) for everyone |
| G6 | Agents can't disarm the harness | `guard.mjs` denies subagent writes to `.claude/{agents,skills,hooks}/**`, `.claude/settings*.json`, `.githooks/**`, `CLAUDE.md`, `docs/specs/**`, `requirements.md`; the main session gets `ask` rules for the same paths |
| G7 | Verdicts and findings are schema-valid and pinned to HEAD | `stop.mjs` validates the judge's last message, blocks until it conforms, then writes the receipt file (hook) |
| G8 | Nothing private or secret is committed | `.githooks/pre-commit` scans the staged diff (C12) |
| G9 | Every push to GitHub is David's call | settings `ask` on `git push *` |
| G10 | Producer ≠ judge; judges blind to each other | the loop (orchestration): reviewer and security dispatched in one message, neither prompt names the other's verdict (prose, checked by reading the saved prompts) |
| G11 | Protected files: no agent changes the build graph, the packages or the architecture tests | `guard.mjs` denies Edit/Write for **every** `agent_id` on: `**/*.csproj`, `Aries.Bookings.sln`, `Directory.Packages.props`, `Directory.Build.props`, `global.json`, `BannedSymbols.txt`, `src/Aries.Bookings.Web/package.json`, `src/Aries.Bookings.Web/package-lock.json`, `tests/ratchet.rulings.txt`, `tests/rule-counts.json`, `scripts/test-ratchet.mjs` and the Playwright `tests/Aries.Bookings.Web.UiCheck/**/*-snapshots/**` files (the orchestrator writes them; testing C10a, e2e C1), any file under `tests/Aries.Bookings.Architecture.Tests/` that exists on `main`, and any file under `src/Aries.Bookings.Persistence/Migrations/` that exists on `main` except `*ModelSnapshot.cs` ("exists on `main`" = `git cat-file -e main:<path>` exits 0, so a merged node's migrations and tests are frozen while the node in flight can add its own). `stop.mjs` treats the same paths as outside every scope. The main session is not denied: it creates new projects (`dotnet new`, `dotnet sln add`, `dotnet add reference`) and applies a package David said yes to |

Hooks fail closed for subagent calls (any exception → deny) and fail open for main-session calls, except G5,
so a hook bug can never lock David out. Paths are matched relative to `git rev-parse --show-toplevel` of the
hook's `cwd`, so the same rule works in the main checkout and in `.claude/worktrees/<node>`.

Not kept, on purpose: test-stub grammar, trailer validation hooks, a PR gate, dispatch byte-matching, activity
logs, `main` lock markers, a generic loop breaker. The reviewer checks trailers and TDD order from the log.

### C8. Hook behaviour

- `guard.mjs` (PreToolUse, matcher `Edit|Write|NotebookEdit|Read|Grep|Glob|Bash|PowerShell`): no `agent_id` → G5
  only. With `agent_id`: role = `agent_type`; a role not in `lib/roles.mjs` (the ten names in C3) → deny; then G3,
  G6, G11, G1 (file tools), G4, G5 and G11's shell form (deny `dotnet add|remove … package|reference`,
  `dotnet new`, `npm install|uninstall|i <name>`) for shell. Deny = exit 2 with a one-line reason naming the rule
  ID (`G1: web-builder may not write src/Aries.Bookings.Api/…`, `G11: protected file; put it in requests[]`).
- Parallel dispatches (F1's researchers and designers) are always one role at a time, so every path left at stop
  is still inside that role's scope.
- `stop.mjs` (SubagentStop): producers → `git status --porcelain` in `cwd`; any path outside the role's scope →
  `decision: block` listing the files. Judges and the investigator → parse `last_assistant_message` as JSON,
  validate with the verdict or finding schema in orchestration (hand-written checks, no packages), and for a verdict
  check `head_sha` = `git rev-parse HEAD`; invalid → block, asking for the **complete** JSON restated. Valid → write the receipt to traceability's path. After two blocks
  (`stop_hook_active`), let the agent stop; the orchestrator then finds no receipt, and a missing receipt is a FAIL.
- G1 at stop is attributed. On a producer's first tool call `guard.mjs` records a baseline for its `agent_id`: the
  tree's top level and a content hash of every path `git status --porcelain` lists. At stop, `stop.mjs` judges only
  the paths that are new since the baseline or whose hash changed, in the tree the baseline recorded. A path dirty
  at dispatch and untouched by the agent is never blamed and never asked to be reverted.
  `node .claude/hooks/lib/roles.mjs check <agent> --since <agent_id>` applies the same rule for the orchestrator's
  re-check before a commit. A tree may be dirty at dispatch (a retry round's uncommitted work, files the
  orchestrator wrote); different roles still never run at the same time in one tree.

### C9. Self-test

`node --test .claude/hooks/hooks.test.mjs`: fixtures feed hook stdin JSON and assert the decision. At least:
- api-builder → `tests/Aries.Bookings.Api.Tests/X.cs` deny, `src/Aries.Bookings.Services/X.cs` allow,
  `src/Aries.Bookings.Web/src/app/features/book/book.ts` deny;
- web-builder → `src/Aries.Bookings.Web/src/app/features/book/book.ts` allow, `src/Aries.Bookings.Domain/X.cs`
  deny, `…/book.spec.ts` deny, `app/kit/button/button.ts` deny;
- api-tester → `tests/Aries.Bookings.Domain.Tests/X.cs` allow, `src/Aries.Bookings.Domain/Booking.cs` allow (stubs),
  `tests/postman/aries-bookings.postman_collection.json` allow, `…/book.spec.ts` deny;
- web-tester → `…/book.spec.ts` allow, `tests/Aries.Bookings.Web.UiCheck/book.parity.spec.ts` allow,
  `tests/Aries.Bookings.Api.Tests/X.cs` deny, `app/kit/button/button.ts` deny;
- designer → `app/kit/button/button.ts` allow, `features/bookings/…` deny, `docs/design/research/x.md` deny,
  `docs/design/directions.json` deny; researcher → `docs/design/research/x.md` allow, `docs/design/screens.json`
  deny; creative-director → `docs/design/directions.json` allow, any other path deny;
- G11, for every role above: `src/Aries.Bookings.Api/Aries.Bookings.Api.csproj` deny, `Directory.Packages.props`
  deny, `global.json` deny, `BannedSymbols.txt` deny, `src/Aries.Bookings.Web/package.json` deny; a fixture file
  under `Architecture.Tests/` that the fixture's `main` has → deny, one it lacks → allow; a migration on `main` →
  deny, a new migration → allow, `BookingsDbContextModelSnapshot.cs` → allow; shell `dotnet add package X` → deny,
  `npm install lodash` → deny; the main session editing a csproj → allow;
- reviewer Write → deny; unknown `agent_type` (including the old `tester` and `builder`) → deny; subagent Read
  `docs/specs/x.spec.md` → deny; subagent `git commit` → deny; anyone `git push --force` → deny; anyone `git push origin +main:live` → deny; same paths under
  `.claude/worktrees/F3/` behave the same; an invalid verdict → block; a verdict with a stale `head_sha` → block;
  settings.json references every hook file and every referenced file exists.

The `main` lookups use a throwaway fixture repo the test creates. Run in F0 and after every harness change.

### C10. `.claude/settings.json`

```jsonc
{
  "permissions": {
    "deny": [
      "Bash(git push --force*)", "Bash(git push -f*)", "Bash(git push --force-with-lease*)",
      "Bash(git * --no-verify*)", "Bash(git commit -n*)", "Bash(git -c core.hooksPath*)",
      "Bash(gh repo *)", "Bash(gh api *)", "Bash(gh auth *)", "Bash(gh pr merge *)",
      "Read(./.env)", "Read(./**/.env)"
    ],
    "ask": [
      "Bash(git push *)",
      "Edit(//**/.claude/agents/**)", "Edit(//**/.claude/skills/**)", "Edit(//**/.claude/hooks/**)",
      "Edit(//**/.claude/settings*.json)", "Edit(//**/.githooks/**)", "Edit(//**/CLAUDE.md)",
      "Edit(//**/docs/specs/**)", "Edit(//**/requirements.md)"
    ]
  },
  "hooks": {
    "SessionStart":  [{ "matcher": "startup|resume|clear|compact", "hooks": [{ "type": "command", "command": "node \"$CLAUDE_PROJECT_DIR/.claude/hooks/session-start.mjs\"", "timeout": 10 }] }],
    "PreToolUse":    [{ "matcher": "Edit|Write|NotebookEdit|Read|Grep|Glob|Bash|PowerShell", "hooks": [{ "type": "command", "command": "node \"$CLAUDE_PROJECT_DIR/.claude/hooks/guard.mjs\"", "timeout": 10 }] }],
    "SubagentStop":  [{ "hooks": [{ "type": "command", "command": "node \"$CLAUDE_PROJECT_DIR/.claude/hooks/stop.mjs\"", "timeout": 30 }] }]
  }
}
```

No `allow` rules carry security weight (they do nothing in bypass). The `ask` paths name `.claude/` subfolders,
never `.claude/**`, so edits inside `.claude/worktrees/<node>/src/` don't prompt. No plugins, no MCP servers.
`.gitignore` gains `.claude/worktrees/`, `.claude/settings.local.json`, `.githooks/privacy.local.txt`, `.env`.
Install once per clone: `git config core.hooksPath .githooks`; `/orient` reports it if missing.

### C11. Context: snapshots and the chain (main session only)

- **File:** `docs/context/<YYYYMMDD-HHMMSS>-<slug>.md`, time from `date -u +%Y%m%d-%H%M%S`; slug kebab-case,
  ≤ 40 chars. Hard cap **120 lines**.
- **Frontmatter (all keys, `null` where not applicable):** `timestamp` (ISO UTC), `previous-context` (basename of
  the prior snapshot on this branch, or `null`), `checkpoint` (`true|false`), `node` (`F0`…`F9`|`null`), `step`
  (orchestration's step name|`null`), `branch`, `head` (short SHA), `tests` (`X/Y` or `not-run`), `next-action`
  (one line, ≤ 120 chars).
- **Body, in order, `(none)` when empty:** `## Summary` (≤ 5 lines) · `## Done since last` (with SHAs) ·
  `## State` (branch, head, tests, uncommitted count, blockers, minutes on this node) · `## Next action` ·
  `## Open decisions` (each naming its spec or question) · `## Pointers` (plan, findings, QA table; pointers only).
- **`/save-context [--checkpoint] [--slug s]`:** read the clock; find the tail; gather facts from git and the
  DAG; checkpoint is true when asked, when the node was merged since the tail, or every 5th snapshot; compose;
  refuse over 120 lines; run the C12 scan on the draft and refuse on any hit; write; commit on its own as
  `docs(context): <slug>` on the current branch. Never inside a TDD commit.
- **When the orchestrator saves:** after sign-off and merge, after each FAIL-1 finding, at a B3/B4/B5 stop for
  David, at the B8 ping, and after a confirmed compact reload.
- **`/load-context-chain [--node N] [--max-depth 5]`:** list snapshots (filtered by `node` when given, since two
  parallel nodes make two chains); from the newest, follow `previous-context` to the first checkpoint, depth 5, or
  a broken link (reported, not fatal); flag if the newest is > 24 h old; compare `branch`/`head` with live git
  and **git wins** on any mismatch; summarise oldest → newest in ≤ 40 lines; ask "Resume with: `<next-action>`?"
  and stop. No writes or dispatches until David answers.
- **`/orient`:** refuse outside the repo root; read `CLAUDE.md`, `requirements.md` headings, each spec's
  `status:` line only, the DAG node statuses, `git status -s`, `git log --oneline -5`, `git worktree list`
  (paths relativised), whether `core.hooksPath` is set; print ≤ 40 lines; run `/load-context-chain` verbatim.
- **`session-start.mjs`:** stdout one JSON `{"hookSpecificOutput":{"hookEventName":"SessionStart",
  "additionalContext":"…"}}` with lines `[context] branch=<b> dirty=<n>`, `latest snapshot: <file> (<age>h)`,
  `next-action: …`, `worktrees: <relative paths>`, then `Run /orient before any work.` (or, for `compact`,
  `Run /load-context-chain and confirm with David before resuming.`). Built-ins only, no writes, always exit 0.

### C12. Privacy and secrets scan

- `.claude/hooks/privacy.txt` (committed, generic patterns only, POSIX ERE, case-insensitive, `#` comments, `!`
  allow lines): absolute user paths (a Windows drive path under the users folder, its Git Bash and WSL forms, `/home/<name>`; each needs a real segment after the root, so `<user>` placeholders don't match); key shapes (OpenAI
  `sk-` keys of 20+ chars, `OPENAI_API_KEY=` with a value, `ghp_`/`github_pat_`, PEM private-key headers,
  a password with a literal value: `Password=` in a connection string or env file, a quoted value after `=` or `:`
  in code or JSON, a bare value after `:` in YAML; placeholders `${…}`, empty values and identifiers pass); email
  addresses, allowing `example.com` and the commit co-author address. An allow line passes a hit only when it
  matches the hit itself.
- `.githooks/privacy.local.txt` (gitignored, optional): private terms, such as names of David's other projects
  (HAND-1). Absent → committed file only.
- `.githooks/pre-commit` greps the staged diff against both files and rejects the commit on a hit, printing
  `file:line: pattern`. With `--all` (CI, deployment C8) it greps every tracked file instead; any other argument
  is an error. `privacy.txt` itself is excluded. `/save-context` runs the same scan on its draft.

### C13. Harness budget and the change rule

- **F0 is time-boxed to 3 h** (start and end from F0's first and last commit; Q1). It builds C1–C12, runs C9 and
  one smoke dispatch per agent (ten). At 3 h the orchestrator stops F0 and prints what is unbuilt; David chooses cut or
  extend. F0 is built in-session by hand, not through `/feature`.
- **After F0, a cap of 2 h of harness work in total across F1–F9** (Q1) (about 10% of the build). A harness change is
  allowed only when (a) a FAIL-1 finding has root-cause kind `harness`, or the same failure has happened twice,
  and (b) David says yes. It runs as `/harness-change <slug>`: one commit (or a few) with subject
  `harness: <slug>`, each change time-boxed to 30 min, C9 re-run before commit.
- **One rule against creep:** a new guard needs two real occurrences of the failure it prevents, named by finding
  ID. A one-off is fixed in the brief or the prompt, not with a guard.
- Harness time is measured from `harness:` commits (first to last per change, plus 10 min for the first) and
  printed at every sign-off as `harness: <used> of 2 h`. At 2 h, further changes need David to raise the cap.
- Line caps (CLAUDE.md 60, agent body 80, skill 150, feature 200, design 200, hooks 350 total) are checked by C9. A change
  that breaks a cap cuts something else.

## Open questions

- Decided by David, 2026-11-17 (Q2): `docs/contracts/` holds verbatim `## Contract` copies, and agents read only
  these.
- Decided by David, 2026-11-17 (Q3): both builders run on `sonnet`; a B3 repeat is re-dispatched with
  `model: opus`.
- Decided by David, 2026-11-17 (Q1): F0 is boxed at 3 h and the post-F0 harness cap is 2 h (5 h in all).
