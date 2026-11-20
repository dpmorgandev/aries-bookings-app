# 17 · security · F11 · review · round 2

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD e34c160)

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

Security review round 2 of F11 from the packet `docs/trace/F11/packet-2.md` (rule rows, commits, gates.log, the
diff) against `docs/contracts/`. head_sha is e34c160dd72d3c194b097af30eb8a9d0e81e7ef5 (the packet commit; the prompt
commit after it touches `docs/trace/` only). The diff leaves out the copied run logs in
`docs/trace/F11/findings/<k>-evidence/`; check those in place too.

In scope: Sign out (web-architecture C6: the session store, `sessionStorage` key `aries.session` and the session cache
all cleared; nothing left that a later visitor can use); the routes under a pathless Shell parent, now without
`runGuardsAndResolvers: 'always'` or `onSameUrlNavigation: 'reload'` (every guarded route keeps `authGuard`, admin
routes keep `roleGuard('Admin')`, `/sign-in` and `/kit` stay public, the `**` route's reach); the role-based nav
(links shown are UI only; the API still refuses); router navigation state carrying a `Resource` from Find to Book (no
trust placed in it beyond the header, the GET still decides); XSS through templates; and the committed trail
(evidence, prompts, gates.log, context files): no machine name, OS user name, local path, secret or token. Do not
write any machine or user name you find into the verdict: describe it and give file and line. Write your verdict to
`docs/trace/F11/verdicts/2-security.json` with `head_sha` as above.

## Reply: one JSON object as your agent file says
