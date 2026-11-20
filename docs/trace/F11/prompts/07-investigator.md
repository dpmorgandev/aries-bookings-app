# 07 · investigator · F11 · fail-1 finding 2 · round 1

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 4d5532c)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is in `docs/trace/F11/prompts/01-web-tester.md`; finding F11/1's criteria are in
`docs/trace/F11/findings/1.json`.

## Task

FAIL-1 for F11, finding 2. Evidence: `docs/trace/F11/findings/2-evidence.md` and its folder `2-evidence/` (e2e log,
two error contexts, API log), with a table of the host network filter's log lines in the stall window. Also read
`docs/trace/F11/gates.log`, the prompts in `docs/trace/F11/prompts/`, and bug2's findings 4 and 5
(`docs/trace/bug2/findings/4.json`, `5.json`, `6-evidence.md`), whose cause was the host's network filter and whose
fix was a Web Shield exception for 127.0.0.1, now in place.

After green for F11/1 at 514bfea, g4's full UiCheck failed `admin-resource · ready · 1440` and
`admin-resources · ready · 1440`: 30 s test timeouts in `signInThroughPicker`, the run's first two tests. The same two
failed once in round 1's first full run and passed in later runs. Decide the kind: environment (the host filter still
holding loopback connections despite the scan exclusion), test (the sign-in helper or its waits), code (F11's shell,
routing or the router options it added, e.g. `onSameUrlNavigation: 'reload'`, `runGuardsAndResolvers: 'always'`,
on the first sign-in of a worker), or harness. Check whether F11 changed anything on the sign-in path those two tests
use (`git diff main...HEAD`). If more than one cause, name the main one and put the second in notes. Earlier
root_cause_keys: `grep -h root_cause_key docs/trace/*/findings/*.json`. Write the finding JSON as your agent file
says.

## Reply: one JSON object as your agent file says
