# 13 · investigator · F11 · fail-1 finding 4 · round 1

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD b262c8d)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is in `docs/trace/F11/prompts/01-web-tester.md`; findings 1-3 are in
`docs/trace/F11/findings/`.

## Task

FAIL-1 for F11, finding 4. Evidence: `docs/trace/F11/findings/4-evidence.md` (review round 1's R1, P1, verbatim,
and the P2s R2 and R3), the verdict `docs/trace/F11/verdicts/1-reviewer.json` and packet `docs/trace/F11/packet-1.md`.
Also read the prompts in `docs/trace/F11/prompts/` (02-web-builder.md item 4 is the line R1 names).

Confirm or correct R1 against the kit CSS (`src/Aries.Bookings.Web/src/app/kit/css/`), the signed shell pages under
`docs/design/screens/*/` and `docs/design/screens/_preamble.md`, and the eight screen templates. Decide the kind
(brief, code, spec, ...). Say what each screen root should become (element, classes, whether the `main-<screen>` ids
go), and what the parity checks and existing tests need so they still hold. In notes, say whether R3 (kit selectors
`body:has(> .k-app-shell)` / `body > .k-app-shell` with the shell inside `app-root`) changes what the QA shots will
show and so must be fixed before QA (it is the designer's file), and whether R2's router options are needed by any
acceptance line. Earlier root_cause_keys: `grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding
JSON as your agent file says.

## Reply: one JSON object as your agent file says
