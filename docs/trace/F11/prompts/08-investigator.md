# 08 · investigator · F11 · fail-1 finding 3 · round 1

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD dbe3da3)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is in `docs/trace/F11/prompts/01-web-tester.md` (F4-6.2, F4-6.3, F4-6.4 are the journeys
here); findings 1 and 2 are in `docs/trace/F11/findings/`.

## Task

FAIL-1 for F11, finding 3. Evidence: `docs/trace/F11/findings/3-evidence.md` and its folder `3-evidence/`. Also read
`docs/trace/F11/gates.log` and the prompts in `docs/trace/F11/prompts/` (01 and 04 web-tester wrote the journeys).

In g4's retry at 0bd42ea every parity test passed, but two of F11's own journeys
(`tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts:98` and `:133`) failed on a reach step that expects
Sam's nine booking cards in the booking-list region and saw ten. The builder saw `:133` fail the same way once.
Find why there are ten (which journey or test writes a booking for Sam to the shared seeded app, and in what order
the journeys run: `playwright.config.ts`, `journeys/*.spec.ts`, `support/`, `docs/contracts/e2e.md`), and decide the
kind (test, brief, code, environment, harness). If the journeys' own count is the fault, say what the journeys should
wait for instead so they hold whatever earlier journeys booked, without weakening what F4-6.2/6.3/6.4 check. Earlier
root_cause_keys: `grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as your agent file
says.

## Reply: one JSON object as your agent file says
