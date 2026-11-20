# 22 · security · F11 · review · round 3

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 3d6533a)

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

Security review round 3 of F11 from the packet `docs/trace/F11/packet-3.md` against `docs/contracts/`. The code under
review is at 3d6533a0c07ca9644309fae265a9708f93f242aa (the packet commit). The prompts commit right after it touches
`docs/trace/` only, and the stop hook checks HEAD, so write HEAD's sha as `head_sha`. Check
`docs/trace/F11/findings/<k>-evidence/` in place too.

New since round 2 (PASS): the UiCheck probe (`scripts/probe.mjs`, `scripts/probe-worker.mjs`, `scripts/e2e.mjs`):
a loopback HTTP server of its own and `probe.log` lines in each run folder; no token, seed password, signing key or
connection string may reach a line, the console or a committed file; the server listens on loopback only and stops on
every exit path. `support/app.ts`'s sign-in errors name request paths (no query, no token, no body). The kit CSS
change (selectors only). Still in scope: Sign out, the guarded routes, the role nav, the Find-to-Book state, XSS, and
the committed trail (no machine name, OS user name, local path, secret or token; do not write any you find into the
verdict, describe it with file and line). Write your verdict to `docs/trace/F11/verdicts/3-security.json`.

## Reply: one JSON object as your agent file says
