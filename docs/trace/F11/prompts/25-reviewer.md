# 25 · reviewer · F11 · review · round 4

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 7bdce8a)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
`app/shell/`, as ruled on finding F4/6 (requirements §7, 2026-11-19).

## Acceptance

The node's acceptance lines are in the packet (its DAG entry). Findings F11/1 to F11/5 are all fixed in this branch;
the packet lists each with its criteria.

## Task

Review round 4 of F11 from the packet `docs/trace/F11/packet-4.md` against `docs/contracts/`. The code under review
is at 7bdce8a6b63ae8f650385c59180bb71877aae212 (the packet commit). The prompts commit right after it touches
`docs/trace/` only, and the stop hook checks HEAD, so write HEAD's sha as `head_sha`.

Since round 3 (FAIL on R1, the design audits): finding F11/5 (kind harness) was answered by the orchestrator running
gate gD at 768b86e (gates.log: audit-kit 11/11 and 26/26 contrast, audit-screens 9/9 over 13 screens; text files equal
HEAD ignoring line endings; spinner-only PNG diffs; one Chrome-drift shot, find/empty-390, shown to David, who ruled
to leave it signed; all regenerated files restored); the kit and docs/design are unchanged since (gD-carry line). The
round 3 P2s were folded into refactor 6d62080, which also routes e2e-evidence.test.mjs's nested runs away from
e2e.json. g1-g6 pass at 6d62080. The harness change for a gD gate in /feature is deferred by David until after F11.
Judge these, not answer them. Write your verdict to `docs/trace/F11/verdicts/4-reviewer.json`.

## Lessons from earlier features

- F11/5: When a node changes tokens.css, kit CSS or the fonts after D3, the orchestrator itself installs .claude/scripts/design from its lockfile and runs audit-kit.mjs and then audit-screens.mjs --shots over every screen as a gate; an audit that could not run is a FAIL, never exit 0.
- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.

## Reply: one JSON object as your agent file says
