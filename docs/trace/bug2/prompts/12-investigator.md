# 12 · investigator · bug2 · fail-1 finding 3 · round 1

Node: bug2 · Signed-out visitor at / sees Not found instead of /sign-in
Worktree: .claude/worktrees/bug2 (HEAD d98ebc5)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

bug2 fixes USER-2's route rule (web-architecture C5: `/sign-in` is public, every other route has `authGuard`).

## Acceptance

- t1: a failing test reproduces the symptom, tagged Rule USER-2
- Given a signed-out visitor, When they open /, Then authGuard sends them to /sign-in (with returnUrl) and the
  not-found screen is not shown

## Task

FAIL-1 for bug2, finding 3. Evidence: `docs/trace/bug2/findings/3-evidence.md`, the verdicts
`docs/trace/bug2/verdicts/2-security.json` (FAIL, S1) and `2-reviewer.json` (PASS), and the earlier findings
`docs/trace/bug2/findings/1.json` and `2.json` with their `root_cause_key`s. Also read
`docs/trace/bug2/findings/2-evidence/` and `2-evidence.md`, `docs/trace/bug2/prompts/`, `.claude/hooks/privacy.txt`,
`.githooks/` (the pre-commit scan) and `.claude/skills/feature/SKILL.md` FAIL-1 step 1, and the harness contract
`docs/contracts/harness.md` (C12, the privacy scan).

The committed xunit report in `findings/2-evidence/` and `packet-2.md` carry xunit's `computer=` and `user=`
attributes (the machine name and the local OS user name). The orchestrator's redaction caught only path prefixes and
the pre-commit scan has no pattern for those attributes.

Decide the root cause kind (harness: FAIL-1 step 1 now copies raw run output into a committed folder with no
redaction rule, and the scan has no identity pattern; brief or code; or another). Note that a new hook or scan
pattern needs two real occurrences. Name any earlier finding with the same failure. Propose criteria for removing
the text from HEAD. Say plainly that the text also stays in commits 1e4303b and 1742cbe, which are unpushed, and
what keeping or removing it from history would mean under the repo's rules (no force push, merge with `--no-ff`).
That choice belongs to David: give it as options, not as a criterion. Write the finding JSON as your agent file says.

## Reply: one JSON object as your agent file says
