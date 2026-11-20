# 23 · investigator · F11 · fail-1 finding 5 · round 1

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD f9cbc62)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is in `docs/trace/F11/prompts/01-web-tester.md`; findings 1-4 are in `docs/trace/F11/findings/`.

## Task

FAIL-1 for F11, finding 5. Evidence: `docs/trace/F11/findings/5-evidence.md` (review round 3's R1, P1, verbatim, the
P2s R2 and R3), the verdict `docs/trace/F11/verdicts/3-reviewer.json`, packet `docs/trace/F11/packet-3.md`, and the
prompts in `docs/trace/F11/prompts/` (20-designer.md is the kit change's brief).

Confirm or correct R1 against `docs/contracts/` (design-system C11, C12; screens C9) and the audit scripts under
`.claude/scripts/design/` (how each runs, what it needs installed, what it writes, whether running it changes tracked
files). Decide the kind (brief, harness, environment, ...). Say exactly which audits must run, with which commands,
where they write, and what result counts as a pass, so the orchestrator can run them as a gate. Say whether installing
that folder's locked dependencies (its own lockfile, no new package) is in scope or is a package request. In notes,
say whether the P2s R2 and R3 should be folded into this round and how. Earlier root_cause_keys:
`grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as your agent file says.

## Reply: one JSON object as your agent file says
