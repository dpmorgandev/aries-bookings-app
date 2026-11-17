---
name: design
description: Runs one stage of F1, the design node (orchestration C11) - research, catalogues, directions, kit or screens - dispatching researchers, the creative-director, designers and the reviewer with design-review, and stopping at David's gates D1-D4. Dark theme only. Run by David as /design <stage>.
argument-hint: "research | catalogues | directions | kit | screens"
---

# /design <stage>

Main session = the orchestrator for node F1, on `feature/F1` in `.claude/worktrees/F1`. Stage content is owned
by `docs/contracts/{ui-research,design-system,screens}.md`; this skill is the dispatch. **Dark theme only**: every
token, mockup, page and shot is the dark theme; there is no light set.

## Rules for every stage

- **Order.** research → catalogues (D1) → directions (D2) → kit (D3) → screens (D4). Refuse a stage whose previous
  gate has no dated line in `docs/design/signoff.md` (research needs none).
- **Session.** Launched in the main checkout. First stage only: `git worktree add .claude/worktrees/F1 -b feature/F1
  main`, `EnterWorktree`, DAG F1 `status: in_progress`, commit `plan(F1): start` (`Node: F1`, `Step: start`), print
  `START F1 design · .claude/worktrees/F1 · box 90 min`. Later stages: `EnterWorktree` into it. At the start of
  directions, kit and screens: `git merge main` (never a rebase; commit `merge(F1): sync main`, `Step: work`;
  conflict rule as /feature step 8).
- **Prompts first (B4).** Every dispatch prompt is saved to `docs/trace/F1/prompts/<nn>-<agent>.md` and sent
  exactly as saved (`subagent_type: researcher | creative-director | designer | reviewer`). Shape:
  `# <nn> · <agent> · F1 · <stage> <batch>` · `Stage:` · `Inputs:` (paths of signed artefacts) · `Task:` (IDs, states,
  output files) · `Reply: one JSON object as your agent file says`. No spec text; agents read `docs/contracts/`.
- **Parallel = one role at a time**, all Agent calls **in one message**, on a clean tree (`git status --porcelain`
  empty). When every agent has stopped: `node .claude/hooks/lib/roles.mjs check <agent>` passes, then
  `git add <paths>` and `git commit -m "design(F1): <stage> <batch>" --trailer "Node: F1" --trailer "Step: work"`.
  Every commit this skill names with `Node:`/`Step:` uses that `--trailer` form (one trailer block).
- **design-review.** One `reviewer` dispatch, after the batch commit (round = verdict count + 1, `head_sha` =
  HEAD). The stop hook writes `docs/trace/F1/verdicts/<r>-reviewer.json`; copy its content into the review file the
  stage names. FAIL → back to that batch's producers once with the verdict path; a second FAIL for the same batch →
  stop and show David both verdicts.
- **Look before fanning out.** No batch or wave starts until the main session has opened (Read) the previous
  batch's screenshots and compared them with the signed or picked artefact before it. A script PASS is not a look.
  A mismatch goes back to that batch's designer with the screenshot path before anything else is dispatched.
  Record each look in `docs/trace/F1/gates.log`: `<ISO> · look · <shots> vs <artefact> · <ok|mismatch: …>`.
- **Gates.** Print the gate shape, wait. David's words go verbatim into `docs/design/signoff.md` as
  `<D-n> · <date> · David: "<words>" · <sha7>`, committed (`Step: work`). Only his `sign off` (D1, D3, D4) or his pick
  (D2) passes; Claude never types or assumes it. A `?` is answered and the gate shown again. Other words are
  changes: they go back to the batch that owns them, then the gate is shown again.
- **B8.** Past the stage's budget row (ui-research C1), or 90 min since F1's start commit at the first boundary,
  print `PING F1 at <m> min · stage <s> · carrying on` once, then every 30 min. Never stop for it.
- Run `/save-context` after each gate.

## research

1. Four `researcher`s in one message, one per group, each writing one file under `docs/design/research/`:
   (a) `competitors.md`, IDs `CP-<n>`: teardown of 4–6 booking products;
   (b) `component-inventory.md`, `CI-<n>`: screen-by-screen component inventory across them;
   (c) `patterns-accessibility.md`, `PA-<n>`: pickers with dd/mm/yyyy entry and 24-hour times, dense tables, charts
   from observed values, assistant conventions, busy and loading states, WCAG 2.2 AA;
   (d) `data-states.md`, `DT-<n>`: data shapes and every domain state (sources: requirement IDs, data-model contract).
   Each prompt names its output file and entry-ID prefix and says: every entry cited, no design proposed.
2. Meanwhile (stage 1b) the main session writes `.claude/scripts/design/check.mjs`, `shots.mjs`, `fixture.mjs` and
   runs `node .claude/scripts/design/fixture.mjs` to write `docs/design/fixture/` (seed, derived, variants).
3. Commit the batch; one `reviewer` with `design-review` over the four files → `docs/design/reviews/research.md`.
   A failing file goes back to its researcher once.
4. Print `research done · <n> entries · review <PASS|FAIL>`. No gate.

## catalogues

1. No dispatch. The main session writes `docs/design/flows.md`, `screens.json`, `components.md`,
   `page-directions.md` from the research and the contracts (FL-1…FL-20 at least; the 13 screens at least; every
   region tagged with requirement IDs; each screen's `group` member, admin or assistant).
2. `node .claude/scripts/design/check.mjs --write`, then `node .claude/scripts/design/check.mjs` must exit 0. Commit.
3. **D1.** Print the check's table, counts of flows, screens, states and components, `notOnScreens` with reasons,
   the research verdict, then `GATE D1 catalogues: docs/design/flows.md, screens.json, components.md,
   page-directions.md` / `Type "sign off", or name the changes.` On sign-off, write the D1 line; the catalogues
   and research are frozen.

## directions

1. While drawing, the main session writes `.claude/scripts/design/audit-kit.mjs` for the kit stage.
2. One `creative-director` (running `creative-direction`): inputs the four research files and the signed
   catalogues; writes `docs/design/directions.json`, exactly `dir-a`, `dir-b`, `dir-c`. Commit. Then
   `node .claude/scripts/design/check.mjs` must exit 0 (distinct `layoutArchetype` and `toneRegister`, AA pairs on
   the dark backgrounds); else back to the creative-director once.
3. Designers in one message, one per direction (three), each running `interface-craft` and drawing both canary
   screens: `docs/design/mockups/<dir>/book.html` (the `clash` state) and `admin-utilisation.html` (`ready`), plus
   `mockup.css`, at 1440 and 390: six mockups. Commit.
4. `node .claude/scripts/design/shots.mjs --mockups` → `docs/design/mockups/shots/<dir>-<screen>-<width>.png` and
   `docs/design/mockups/review.html`. Look at all twelve shots. One `reviewer` with `design-review` over the
   directions and mockups → `docs/design/reviews/directions.md`. Commit.
5. **D2.** Print `GATE D2 directions review page: docs/design/mockups/review.html (3 directions × book,
   admin-utilisation × 1440, 390)` / `Pick one (A, B or C), and name any parts of another to borrow.` Write his pick
   and borrows verbatim as the D2 line (`pick dir-b, borrow dir-a.signatureMove`). If he picks none, one more
   round of three that excludes what he rejected, on his say-so.

## kit

1. Look at the picked direction's two mockups first. Copy the font and licence (`kit/fonts/`) and write
   `src/Aries.Bookings.Web/src/app/kit/kit.css` (`@import` lines only).
2. One `designer` for tokens: `kit/tokens.css` (dark only, `color-scheme: dark`, values from the picked
   `derivedStyle.palette` with D2's borrows) and `docs/design/stylekit/sections/tokens.html`. Commit;
   `node .claude/scripts/design/audit-kit.mjs` must pass the contrast pairs.
3. Look at the token shots. Then 3 `designer`s in one message, batches `forms`, `booking`, `data-assistant` (a
   fourth for the layouts if `components.md` passes 55 rows), each prompt opening with the same preamble
   (`tokens.css` as bytes, the class grammar, voice and accessibility rules, the picked direction) and then its
   rows of `components.md`. Each writes only `kit/css/<batch>.css` and `docs/design/stylekit/sections/<batch>.html`,
   every component in every state, including the dd/mm/yyyy `date-field` and the busy button. Commit.
4. `node .claude/scripts/design/audit-kit.mjs` joins `kitchen-sink.html`, cuts the snippets, writes `audit.json`
   and `_shots/sink-{1440,390}.png`; it must exit 0, else its output goes back to the failing batch (up to 3
   retries in all). Look at both sink shots against the picked mockups. Commit.
5. Meanwhile write `.claude/scripts/design/audit-screens.mjs` and `check-api-map.mjs`.
6. **D3.** Print the two sink shot paths and `audit.json`'s contrast table, then `GATE D3 kit:
   docs/design/stylekit/kitchen-sink.html` / `Type "sign off", or name the changes.` Write the D3 line.

## screens

1. Waves by `screens.json` `group`: W1 member, W2 admin, W3 assistant. Before each wave write the preamble
   `docs/design/screens/_preamble.md` (the shell and every snippet as bytes, the voice rules, the picked direction
   with borrows, the fixture rules, the composition rules, what the last look found) and copy it byte for byte to
   `docs/trace/F1/prompts/wave-<group>-preamble.md`.
2. Look first: the signed kit before W1, the previous wave's shots before W2 and W3.
3. 4–6 `designer`s in one message (W3: 1–2), one per screen; each prompt starts with the wave preamble verbatim,
   then that screen's IDs, its `screens.json` and `page-directions.md` entries, its flows, its fixture slice, its
   states, and for `book` and `admin-utilisation` the picked canary mockup. The same text is saved as
   `docs/design/screens/<id>/prompt.md`. Every screen × every state as `docs/design/screens/<id>/<state>.html`, from
   the kit only, shot at 1440 and 390. Commit.
4. `node .claude/scripts/design/audit-screens.mjs --screens <wave ids> --shots` must exit 0 (failures go back to
   their designer with the output, at most 2 redraws, then listed for David at D4). One `reviewer` with
   `design-review` over the wave → `docs/design/reviews/screens-<group>.md`. Look at every screen's shots. A pattern
   mistake goes into the next wave's preamble. Commit.
5. `node .claude/scripts/design/audit-screens.mjs --shots` writes `docs/design/review.html`. Write
   `docs/qa/F1.md` (`| Rule | What was tried | Result |`: check.mjs, audit-kit, audit-screens, each design-review
   verdict, each look) and commit it `qa(F1): table` (`Step: qa`).
6. **D4 = F1's sign-off.** Print `GATE D4 screens review page: docs/design/review.html (<n> screens × every state ×
   1440, 390)` / `Type "sign off", or name the screens to change.` On `sign off`: `node
   .claude/scripts/design/audit-screens.mjs --sign` writes each `docs/design/screens/<id>/screen.json`; write the D4
   line (date, words, SHA, screens and states); then /feature's sign-off commit (DAG `signed_off`, `status: done`,
   matrix, time; `Step: signoff`) and /feature step 11 (MERGE). The API map is the AC node's work.

## Never

- Draw or dispatch the next batch before looking at the last one's pixels.
- Write `directions.json` or research files yourself; dispatch their owners.
- Produce a light theme, or let a page use anything but the kit snippets and `s-*` layout classes.
