# 11 · reviewer · F11 · review · round 1

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD d49785b)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
`app/shell/`, as ruled on finding F4/6 (requirements §7, 2026-11-19).

## Acceptance

The node's acceptance lines are in the packet (its DAG entry). Findings F11/1 (code, fixed in this branch), F11/2
(environment, `waiting` on David for criterion F11-2.2) and F11/3 (test, fixed in this branch) are listed in the
packet with their criteria.

## Task

Review round 1 of F11 from the packet `docs/trace/F11/packet-1.md` (rule rows, the node's DAG entry, findings,
lessons, commits with trailers, gates.log, the diff) against `docs/contracts/`. head_sha is
d49785b3e88a5646932eef97d0e50269e9a18136 (the packet commit; the prompt commit after it touches `docs/trace/` only).
The diff leaves out the copied run logs in `docs/trace/F11/findings/<k>-evidence/`; read them in place if you need
them.

Points the orchestrator wants judged, not answered: (1) step 5 refactor was skipped (gates.log `refactor-skip` gives
why); (2) the roles check ran on the whole tree each time because `--since` had no baseline for any dispatch
(gates.log); (3) F11-1.1's meta was amended by the orchestrator to the API's words (`findings/1.json`,
`orchestrator_notes`); (4) the shell is a pathless parent route, with `onSameUrlNavigation: 'reload'` and
`runGuardsAndResolvers: 'always'` added; (5) the kit's `body > .k-app-shell` selectors do not match a shell inside
`app-root`. Write your verdict to `docs/trace/F11/verdicts/1-reviewer.json` with `head_sha` as above.

## Lessons from earlier features

- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
- F4/3: When a brief has a node build a route or region that an earlier node's test calls missing or not found, name that test in the tester's brief and allow updating its expectation in the same round.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.

## Reply: one JSON object as your agent file says
