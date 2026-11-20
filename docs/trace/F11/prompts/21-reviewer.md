# 21 · reviewer · F11 · review · round 3

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 3d6533a)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` layout of design-system C7 in
`app/shell/`, as ruled on finding F4/6 (requirements §7, 2026-11-19).

## Acceptance

The node's acceptance lines are in the packet (its DAG entry). Findings F11/1 to F11/4 are all fixed in this branch;
the packet lists each with its criteria.

## Task

Review round 3 of F11 from the packet `docs/trace/F11/packet-3.md` against `docs/contracts/`. The code under review
is at 3d6533a0c07ca9644309fae265a9708f93f242aa (the packet commit). The prompts commit right after it touches
`docs/trace/` only, and the stop hook checks HEAD, so write HEAD's sha as `head_sha` (the hook names it if asked).
The diff leaves out `docs/trace/F11/findings/<k>-evidence/`; read them in place if needed.

Since round 2 (PASS at 313c8d7), David ruled on 2026-11-20 (requirements §7, `tests/ratchet.rulings.txt`): R3 fixed
now with wider baselines; F11-2.2 yes; Book's meta stays 'L4, 8 seats'; bundle warning raised to 650 kB; bug2/5
answered by F11/2. Points to judge, not answer: (1) F11/2's red spec was changed after red on David's yes
(a856137: the held route is left paused, since Chromium fails a request from the server-less stand-in sent on to a
loopback sink); the commit leaves `sinkOrigin` unused; (2) the fix (751829b) was written by the web-tester, as the
finding's layer is `tests`; (3) the kit change ee7ee3d (designer) has no red test of its own; QA's shots are its
check, and audit-kit was not run in this worktree; (4) the orchestrator's extra gate g6 (`node --test` over
`scripts/*.test.mjs`, which no /feature gate runs) first ran before g5 and broke it (gates.log note), now runs last;
(5) the probe's first version caught a live 10 s stall on both targets with its own thread held (751829b body).
Write your verdict to `docs/trace/F11/verdicts/3-reviewer.json`.

## Lessons from earlier features

- F11/4: When a screen moves inside the app-shell's main, copy the signed shell page's structure (s-stack-loose straight inside main.k-app-shell__main) and drop the page's own frame and id; never tell a builder to keep a class for a test without citing the line of the test that reads it.
- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
- F4/6: When a contract defines a shared layout (the app-shell) that signed screens rely on, give it an owning node in the DAG before the first screen that needs it, and never let a finding defer it to 'a later node' that does not exist.
- F3/7: Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.

## Reply: one JSON object as your agent file says
