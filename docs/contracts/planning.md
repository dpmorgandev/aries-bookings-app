<!-- Copied verbatim from docs/specs/planning.spec.md (status: decided) by scripts/extract-contracts.mjs. Do not edit. -->

## Contract

**C1. Files.**
- `docs/plans/build.dag.yaml` is the only plan state. The orchestrator reads it and the main session writes it.
- `docs/plans/build.plan.md` holds the reasoning prose only. It has no status in it.
- `docs/plans/inv<n>.md` holds a by-hand investigation (C12).
- Nothing else holds plan state: no manifest and no per-feature plan files.

**C2. Node IDs.** IDs are never renamed and are used in trailers (`Node: F4`) and in `docs/trace/<node>/`.
- `S`, `F0`, `F1`, `F2`, `AC` (api-contract confirmed), `F3` to `F9` in the first DAG.
- Added features are `F10`, `F11` and so on.
- Bugs are `bug1`, `bug2` and so on.
- Investigations are `inv1`, `inv2` and so on. They are not DAG nodes.
- The next number is the highest existing one plus 1.

**C3. DAG schema.** The top level holds:
`plan: build`, `status`, `approved: {by, on, words}`, `deadline: 2026-11-23T14:00:00+00:00`,
`cut_order: [...]` and `nodes: [...]`.

Each node:

```yaml
- id: F4                       # C2
  title: Bookings, no double booking, alternatives
  kind: feature                # specs | harness | design | contract | feature | bug | docs
  owner: loop                  # loop = the feature loop; session = the main session with David, no tester or builder agents
  depends_on: [F3]
  rules: [BOOK-1, ...]         # rules this node owns: their tests are written here
  cuttable: []                 # owned rules that may be cut; built last in the node, in reverse cut order
  touches: []                  # rules owned elsewhere that this node extends (its tests carry those IDs too)
  fixes: []                    # bug nodes only: the broken rule IDs
  design: false                # true: the node starts with new screens (new features only)
  screens: []                  # UI nodes: signed screen ids this node builds or changes (parity specs, baselines)
  regions_in_scope: []         # UI nodes: region ids of those screens this node must make real; written at AC (C5)
  gates: []                    # design nodes only: David's gates inside the node, in order (F1: D1..D4)
  release: false               # true: after it lands, offer David a release of main to live (branching C8)
  parallel_safe: false         # may run beside one other parallel_safe node (C6)
  migrations: false            # true: this node adds EF migrations (C6)
  budget: 3h                   # B8 time box; overrunning pings David and never stops the loop
  status: pending              # C4
  attempts: 0                  # behavioural FAIL cycles (B1 mechanical failures don't count)
  signed_off: null             # {on: <ISO instant>, words: "<David's words, verbatim>"}
  cut: []                      # [{rule, on, words}] (C7)
  acceptance: ["..."]          # 1 or more checkable lines
```

**C4. Statuses.**
- **Plan:**
  - `draft`
  - `approved`, set when David approves (C8);
  - `active`, set when the first loop node starts;
  - `done`, set when every node is `done`.
- **Node (stored):**
  - `pending`;
  - `in_progress`;
  - `done`, which is set only by David's sign-off (SIGN-1);
  - `cut`, for a whole node. Only David cuts, and the first DAG never needs it.
- **Node (shown, never stored; derived by orchestration C9):**
  - `waiting`, when David must answer under B3, B4 or B5: the node has a finding with `status: waiting`. The
    question goes in that finding.
  - `signoff`, when the node's last commit is `Step: qa` and there is no `Step: signoff` yet: the QA table has
    been shown and the node waits for David's "sign off".
- Changes: `pending → in_progress → (waiting ⇄ in_progress) → signoff → done`. Only `pending → in_progress` and
  `in_progress → done` are written. Anything David types at `signoff` other than "sign off" goes back into the loop
  (SIGN-1).

**C5. Who writes what, and when.**
- `approved`: the main session, only after David types approval, with his words verbatim.
- `status`, `attempts` and `signed_off`: the orchestrator (the main session).
  - It writes them in the node's **start commit** (`Step: start`).
  - `attempts` is updated in the working tree and lands with the node's next commit.
  - At sign-off it writes them in the **sign-off commit** (`Step: signoff`), which also carries the
    regenerated matrix and time files (traceability C7).
  - There are no separate status commits.
- `cut`: the main session, only on David's words (C7).
- `rules`, `cuttable`, `touches`, `depends_on`, `screens`, `release`, `acceptance` and `budget`: only through C8
  (approval) or C10/C11 (a new node), each with David's yes.
- `regions_in_scope`: the main session at AC, once the screens are signed. For each UI node it lists the regions of
  its `screens` whose `data-req` is one of the node's `rules` or `touches`, shown on the C8 screen, with David's
  `approve`. A node added later (C10) gets them when its screens are signed.
- Agents never edit the DAG.

**C6. Picking the next node.**
1. Run `dotnet run tools/trace/trace.cs -- plan-check`. Refuse to run if it fails or the plan is `draft`.
2. Resume any `in_progress` node (shown `waiting` or `signoff` included).
3. Otherwise take the first `pending` bug node whose dependencies are `done`. Failing that, take the first
   `pending` node in file order whose dependencies are `done`. File order is the schedule.
4. Run two nodes at once only when all of these hold:
   - both are `parallel_safe: true`;
   - neither depends on the other, directly or not;
   - at most one has `migrations: true`. One migration owner at a time; the other regenerates its migration after
     merging.

   There are never more than two.
5. `owner: session` nodes are done by the main session with David. They have no tester or builder agents, and
   David's sign-off still closes them. F1 dispatches `researcher`, `creative-director`, `designer` and the `reviewer`
   (running `design-review`) from the main session.

**C7. Cut order and cuts.**
- `cut_order: [HAND-5, BOOK-7, CON-9, BOOK-8, CON-11, BOOK-10, AGENT-7, AGENT-5]`. These are exactly the `cuttable`
  rules. HAND-5 goes first: it is made outside the repo, saves no code, and is the last thing built (ASSUMES a
  requirements change to the cut order; until David rules it, plan-check fails on this line).
- **Cut checkpoint.** At the start of every loop node, the main session works out the hours left:
  `deadline − now − 4 h reserve` (F9 and the video). It compares them with the sum of the `budget` of every node not
  yet `done`.
  - If the budgets don't fit, it proposes the first unbuilt rule in `cut_order`, with the hours it saves.
  - David rules. Nothing is cut silently.
- **Recording a cut.** When David says to cut:
  1. Append `{rule, on, words}` to that node's `cut`. Words are David's, verbatim.
  2. Append a dated ruling line to requirements.md §7.
  3. Commit with `Step: plan` and `Rule: <id>`.
- The matrix shows the rule as `cut <date>`, and the README lists it as a next step (HAND-4).
- A cut rule's code is never started. Code already written for it is left out of the build, never half-merged.

**C8. How David approves a plan.** At the end of S, the main session does this:
1. Copy C9 into `docs/plans/build.dag.yaml` with `status: draft`, and write `build.plan.md` from the C13
   template.
2. Run `plan-check`.
3. Show David one screen: the node order, the rule map, the parallel pair, the budgets against the deadline, and
   the cut order.
4. David types `approve`, or types changes. Changes are applied and the screen is shown again.
5. On `approve`, set `status: approved` and `approved: {by: david, on, words}`. Append the ruling to
   requirements.md §7. Commit with `Node: S` and `Step: plan`.

The same screen and the same "approve" are used for every added node (C10, C11). Claude never approves for David.

**C9. The first build DAG.** The main session copies it verbatim. Every node starts with `status: pending`,
`attempts: 0`, `signed_off: null`, `cut: []`, `fixes: []`, `design: false`, `screens: []`, `regions_in_scope: []`,
`gates: []` and `release: false`. Only the fields that differ are shown here. Every rule ID in the requirements
tables appears exactly once, in `rules` or `cuttable`. That is 60 IDs (A11Y-1 included, on F3).

```yaml
plan: build
status: draft
deadline: 2026-11-23T14:00:00+00:00
cut_order: [HAND-5, BOOK-7, CON-9, BOOK-8, CON-11, BOOK-10, AGENT-7, AGENT-5]
nodes:
  - {id: S,  title: The 16 specs, kind: specs, owner: session, depends_on: [], rules: [], budget: 6h,
     acceptance: ["16 specs in docs/specs/, each decided by David", "this DAG approved (C8)"]}
  - {id: F0, title: The harness, kind: harness, owner: session, depends_on: [S], rules: [], budget: 3h,
     acceptance: ["CLAUDE.md, the ten agents, the skills and hooks per harness spec (protected files included)",
                  "commit-msg hook installed, tag trailers-start made (traceability C3)",
                  "plan-check passes on this DAG", "SIGN-1 and FAIL-1 runnable per orchestration spec"]}
  - id: F1
    title: Design (research, catalogues, directions, kit, screens)
    kind: design
    owner: session
    depends_on: [F0]
    rules: []
    gates: [D1, D2, D3, D4]
    parallel_safe: true
    migrations: false
    budget: 10h
    acceptance:
      - "research: 4 parallel researchers (competitor teardown; component inventory; patterns and accessibility; data shapes and every domain state), cited entries in docs/design/research/, one design-review over the batch"
      - "D1: David signed flows.md, screens.json, components.md, page-directions.md; the coverage script passes"
      - "D2: creative-director wrote 3 directions; parallel designers mocked each on book and admin-utilisation at 1440 and 390 (6 mockups, one review page); David picked one"
      - "D3: tokens, kit.css and every components.md primitive and pattern (the dd/mm/yyyy date-field and the busy button included), built in batches by 3-4 parallel designers; kitchen sink with every component in every state, audited by script; David signed the kit"
      - "D4: every screen x every state at 1440 and 390 from the kit only, in waves by flow group (member, admin, assistant), one design-review per wave; each has screens/<id>/screen.json; David signed the screens"
      - "no stage started before the previous gate's pixels were checked"
  - {id: F2, title: Skeleton deployed and working, kind: feature, owner: loop, depends_on: [F0],
     rules: [USER-2, API-1, API-2, API-3, DATA-1], parallel_safe: true, migrations: true, release: true,
     budget: 3h,
     acceptance: ["the seams before any feature: four layers, the ports in Services, internal Persistence records and mappers, Result, RuleViolation and problem details, architecture tests A1-A12 green",
                  "CI green on main, render.yaml on branch live, released to live on Render + Neon",
                  "on the live URL: demo-picker sign-in as Admin and as Member, list the seeded resources",
                  "/health answers 200 without touching the database",
                  "deployment C20 proofs pass, #9 included: Render deploys a live commit whose checks ran on main (or the fallback is applied)"]}
  - {id: AC, title: api-contract confirmed against signed screens, kind: contract, owner: session,
     depends_on: [F1, F2], rules: [], budget: 30m,
     acceptance: ["every signed screen's data has a route and response shape in api-contract",
                  "regions_in_scope written for every UI node (C5) and approved by David",
                  "changes made as a dated amendment and approved by David"]}
  - {id: F3, title: Users and resources, kind: feature, owner: loop, depends_on: [AC],
     rules: [USER-1, USER-3, RES-1, RES-2, AUDIT-1, UX-2, UX-3, API-5, A11Y-1], touches: [USER-2, UX-1],
     screens: [sign-in, admin-users, admin-resources, admin-resource, not-found], migrations: true, budget: 150m,
     acceptance: ["every write in F3 records an AUDIT-1 entry in the same transaction",
                  "the one en-GB time helper shows dd/mm/yyyy and 24-hour time under an en-US browser locale",
                  "every write control is disabled and busy while in flight; the list shows the new row only after the server confirms",
                  "the signed-in user and the resources list are cached in the session and cleared on any write",
                  "POST /api/users and /api/resources: same Idempotency-Key and body returns the first response; a different body is 422 idempotency-key-reused",
                  "the UI check's axe pass (WCAG 2.2 AA) is clean on every F3 screen, and every later node keeps it clean (A11Y-1)"]}
  - {id: F4, title: "Bookings, no double booking, alternatives", kind: feature, owner: loop, depends_on: [F3],
     rules: [BOOK-1, BOOK-2, BOOK-4, BOOK-5, BOOK-6, BOOK-9, RES-3, RES-5, UX-1],
     touches: [RES-2, AUDIT-1, UX-2, API-5], screens: [find, book, my-bookings, booking, admin-resource],
     migrations: true, release: true, budget: 3h,
     acceptance: ["two concurrent creates on one slot: exactly one 201, one 409 (real Postgres)",
                  "the kit's date-field shows and takes dd/mm/yyyy, and its time-field 24-hour time, under an en-US browser locale"]}
  - {id: F5, title: "Constraints, catering and the rules preview", kind: feature, owner: loop, depends_on: [F4],
     rules: [CON-1, CON-2, CON-3, CON-4, CON-5, CON-6, CON-7, CON-8, CON-10, BOOK-3, RES-4],
     cuttable: [BOOK-10, CON-11, CON-9], touches: [RES-3, BOOK-1, BOOK-5, AUDIT-1, UX-3],
     screens: [find, book, admin-resource, admin-resources], migrations: true, budget: 3h,
     acceptance: ["one 422 lists every violated constraint", "CON-10 text read from the same typed constraints"]}
  - {id: F6, title: Utilisation and activity history, kind: feature, owner: loop, depends_on: [F5],
     rules: [UTIL-1, UTIL-2, UTIL-3, UTIL-4, AUDIT-2, API-4, DATA-2],
     screens: [admin-utilisation, admin-bookings, activity], migrations: true, release: true, budget: 2h,
     acceptance: ["seeded past bookings give non-zero utilisation on the live app"]}
  - {id: F7, title: The booking assistant, kind: feature, owner: loop, depends_on: [F6],
     rules: [AGENT-1, AGENT-2, AGENT-3, AGENT-4, AGENT-6, AUDIT-3, AUDIT-4], cuttable: [AGENT-5, AGENT-7],
     touches: [AUDIT-1, API-5, UX-2], screens: [assistant], migrations: true, release: true, budget: 3h,
     acceptance: ["with no key set, the panel says so and every other test passes",
                  "the daily cap and the per-user limit refuse further calls with a plain message"]}
  - {id: F8, title: "Polish, check-in, calendar invite", kind: feature, owner: loop, depends_on: [F7],
     rules: [], cuttable: [BOOK-8, BOOK-7], screens: [my-bookings, booking], migrations: true, budget: 2h,
     acceptance: ["every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state"]}
  - {id: F9, title: Handover, kind: docs, owner: session, depends_on: [F8],
     rules: [HAND-1, HAND-2, HAND-3, HAND-4], cuttable: [HAND-5], release: true, budget: 2h,
     acceptance: ["README: benefits per extra feature, how AI was used, time from docs/trace/time.md, cuts, two logins, the key not included",
                  "live link with demo credentials; walkthrough video (live screen recording, voiced by ElevenLabs from Claude's script after David's yes) linked; reviewers invited by David",
                  "HAND-5 intro only if the buffer survived; made outside the repo"]}
```

Notes on the map:
- F2's demo picker and resource list are plain, so F2 has no `screens`. They take the kit's look when F3 builds on
  the signed screens.
- UX-2, UX-3 and API-5 are owned by **F3**, not F2: F2's screens are plain and pre-kit, with one write
  (sign-in) and no dates. F3 is the first node built from the signed kit, so the busy button gets its Angular
  form, with tests, there; F3 also has the first create calls (`/api/users`, `/api/resources`) and the first
  reference data to cache. Later nodes touch them.
- UX-1 is owned by **F4**: the kit's `date-field` (design-system C8) is built there, for the first date entry (a
  booking). The en-GB time helper already exists from F2/F3 (web-architecture), and F3 touches UX-1.
- AUDIT-1 is owned by F3, which builds the table and writes its entries. Every later node touches it.
- A11Y-1 is owned by F3, the first node built from the signed kit; its axe check then runs on every later UI node's
  screens (e2e C1).
- BOOK-3 sits with the constraints it applies (F5). F4's create and change go through it from F5 on.
- HAND-5 is F9's only cuttable rule and is first in `cut_order`.
- Only F1 ∥ F2 is parallel. Every pair after AC shares a dependency (see Research).
- Releases to `live`: F2, F4, F6, F7, F9 (`release: true`).
- Critical path from F0: 3 + 10 + 0.5 + 2.5 + 3 + 3 + 2 + 3 + 2 + 2 = **31 h**, against about 3½ days. F1 is on
  it: F2 (3 h) finishes long before F1 (10 h).

**C10. Adding a feature later: `/plan-feature "<request>"`.** This is a change request. It is not for a change
inside the node now running: SIGN-1 sends that back to the same node. The steps:
1. **Intake.** Quote David's request verbatim with its date as a new section, `## F<n>: <title>`, in
   `build.plan.md`.
2. **Check existing.** Search requirements.md, the DAG and `docs/trace/*/findings/` for overlap.
   - If it changes an existing rule, it goes through B5: a criterion that changes a rule needs David's yes and goes
     into that rule's owning node, or into a new node if that one is `done`.
3. **Rules.** Draft new rows for the right requirements.md table. Each row has:
   - the next free ID (for example BOOK-11);
   - a priority;
   - David's words;
   - an interpretation;
   - a *Benefit* (HAND-4 needs one);
   - one rejected alternative in the plan section.
4. **Specs.** List every spec whose Contract changes. Each gets `## Amendment <date> (F<n>)` with Options and a
   recommendation for David to decide.
5. **Node.** Append `F<n>` with:
   - `rules`;
   - `depends_on` (the nodes whose code it extends);
   - `design: true` if it adds or changes UI;
   - `migrations`;
   - a `budget`.

   Insert it before F9 and add it to F9's `depends_on`, so handover stays last.
6. **Fit.** Run the cut checkpoint (C7). If the new node doesn't fit, the screen says what it pushes out.
7. **Approve (C8 screen).** On David's `approve`, in one commit (`Node: F<n>`, `Step: plan`, `Rule:` for each new
   ID):
   - the rows are appended to requirements.md;
   - his ruling is appended to §7;
   - the amendments are applied;
   - `plan-check` passes.
8. The node then runs the same loop as any other: design first if `design: true`, then red → green → refactor,
   review, QA, sign-off.

**C11. A defect after sign-off: `/plan-bug "<symptom>"`.** A defect found before sign-off is not a bug node: it
goes through FAIL-1 inside its node. The steps:
1. Quote David's symptom verbatim and dated in `build.plan.md` under `## bug<n>`.
2. Name the broken rule ID.
   - If there is none, the behaviour was never a rule. Refuse and route it to `/plan-feature`, or to B4 if a spec was
     wrong.
3. Find the owning node in the DAG. Find the introducing commit with `git log --grep "^Rule: <id>$"` and
   `git blame`, then read its `Node:` trailer.
4. Append the node `bug<n>`:
   - `kind: bug`;
   - `fixes: [<id>]`;
   - `depends_on: [<owning node>]`;
   - `budget: 45m`;
   - acceptance whose first line is `"t1: a failing test reproduces the symptom, tagged Rule <id>"`.
5. The node is approved on the C8 screen. It is picked before pending feature nodes (C6.3).
6. **t1 is always the reproduction.** The `api-tester` (or the `web-tester`, when the broken rule shows only in the
   Angular app) writes it first, and it must fail for the reported reason before
   any fix. Then the same loop runs.

**C12. A by-hand investigation: `/plan-investigation "<question>"`.** Only David calls it. Nothing calls it
automatically: FAIL-1 removed the attempt-3 trigger.
1. The question must be falsifiable. "Why does X happen when Y?" is accepted. "Fix X" is bounced back, with a
   suggested rewording.
2. The time box is 30 minutes unless David gives another. Overrunning pings him.
3. The read-only `investigator` does the digging. The main session writes `docs/plans/inv<n>.md`:
   - the question;
   - the hypothesis;
   - the evidence (files and lines, commands run and their output);
   - the answer;
   - one recommendation: `none`, a finding for a running node, `/plan-bug`, `/plan-feature`, or a spec amendment.
4. David decides the recommendation. Nothing follows from it on its own. Commit with `Node: inv<n>` and
   `Step: plan`.

**C13. `build.plan.md` template.**
```markdown
# Build plan
## Why this order          <!-- the ruled working order, one line per node -->
## Rule map notes          <!-- the C9 notes: why each odd placement -->
## Cut order and checkpoints
## Risks                   <!-- hosting cold start, Neon CU-hours, the deadline -->
## Rulings                 <!-- David's approvals and cuts, verbatim, dated -->
## F<n> / bug<n>           <!-- one section per added node: request verbatim + date, rejected alternative -->
```

**C14. `plan-check` (in `tools/trace/trace.cs`, traceability C5).** It exits 1, naming every problem, when any of
these hold:
- a node ID is duplicated;
- a dependency doesn't resolve, or there is a cycle;
- a status is outside C4;
- a requirements-table rule ID (`^\| ([A-Z][A-Z0-9]*-\d+) \| (MUST|SHOULD|COULD) \|`, so `A11Y-1` counts) is in no node, or in two, across
  `rules` and `cuttable`;
- a `rules`, `cuttable`, `touches` or `fixes` ID isn't in requirements.md;
- a COULD rule is outside `cuttable`;
- the `cuttable` set doesn't equal `cut_order`;
- more than two nodes are `in_progress`;
- two `in_progress` nodes aren't both `parallel_safe`;
- two `in_progress` nodes both have `migrations: true`;
- a `done` node has no `signed_off`;
- a node has no `acceptance`;
- a `screens` id isn't in `docs/design/screens.json` (checked once that file exists);
- a `regions_in_scope` id isn't a region of one of that node's `screens`, or a node with `screens` past AC has
  none;
- `gates` is set on a node that isn't `kind: design`;
- F9 isn't last in dependency order.

It runs at approval, after every DAG edit, at the start of each node (C6) and in CI.
