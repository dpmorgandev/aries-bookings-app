# 16 · reviewer · F11 · review · round 2

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD e34c160)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
`app/shell/`, as ruled on finding F4/6 (requirements §7, 2026-11-19).

## Acceptance

The node's acceptance lines are in the packet (its DAG entry). Findings F11/1 (code), F11/3 (test) and F11/4
(brief, from round 1's R1) are fixed in this branch; F11/2 (environment) is `waiting` on David for criterion
F11-2.2. The packet lists each with its criteria.

## Task

Review round 2 of F11 from the packet `docs/trace/F11/packet-2.md` (rule rows, the node's DAG entry, findings,
lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
e34c160dd72d3c194b097af30eb8a9d0e81e7ef5 (the packet commit; the prompt commit after it touches `docs/trace/` only).
The diff leaves out the copied run logs in `docs/trace/F11/findings/<k>-evidence/`; read them in place if you need
them.

Points the orchestrator wants judged, not answered: (1) step 5 refactor was skipped (gates.log `refactor-skip`);
(2) the roles check ran on the whole tree each time because `--since` had no baseline (gates.log); (3) F11-1.1's
meta was amended by the orchestrator to the API's words (`findings/1.json`, `orchestrator_notes`); (4) round 1's R2
router options were removed and app.spec's session-ends case now goes /find then /bookings (89c8759, 322ea74);
(5) round 1's R3, the kit's `body:has(> .k-app-shell)` / `body > .k-app-shell` selectors, is left untouched for
David, because a fix moves every page beyond his header-only baseline rulings (`findings/4.json` notes); (6) a gates
run was stopped part way and its lines removed from gates.log (the `note` line; e44db8b). Write your verdict to
`docs/trace/F11/verdicts/2-reviewer.json` with `head_sha` as above.

## Lessons from earlier features

- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.

## Reply: one JSON object as your agent file says
