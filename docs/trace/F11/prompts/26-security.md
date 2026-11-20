# 26 · security · F11 · review · round 4

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 7bdce8a)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

F11 owns no rule; it touches A11Y-1 and USER-2. It builds the `app-shell` (skip link, nav by role, name · role,
Sign out, the one main) in the Angular app.

## Acceptance

The node's acceptance lines are in the packet (its DAG entry).

## Task

Security review round 4 of F11 from the packet `docs/trace/F11/packet-4.md` against `docs/contracts/`. The code under
review is at 7bdce8a6b63ae8f650385c59180bb71877aae212 (the packet commit). The prompts commit right after it touches
`docs/trace/` only, and the stop hook checks HEAD, so write HEAD's sha as `head_sha`.

New since round 3 (PASS): refactor 6d62080: `scripts/e2e.mjs` reads `E2E_LATEST_REPORT` (a path for its report copy;
default unchanged) and the two `scripts/*.test.mjs` files set it to an `os.tmpdir()` folder they remove; the dead sink
left `runner/sign-in-hold.spec.ts`. Check the new variable cannot write a report outside a place the runner chooses in
a way that matters, and that the temp folders hold nothing secret. Also the trail added since round 3 (gates.log gD
lines, findings/5*, the context file): no machine name, OS user name, local path, secret or token; do not write any
you find into the verdict, describe it with file and line. Write your verdict to
`docs/trace/F11/verdicts/4-security.json`.

## Reply: one JSON object as your agent file says
