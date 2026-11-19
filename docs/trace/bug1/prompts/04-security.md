# 04 · security · bug1 · review · round 1

Node: bug1 · CI e2e: admin screens at 390 px differ from their baselines; admin-resource clicks time out
Worktree: .claude/worktrees/bug1 (HEAD 3931485)
head_sha: 393148556b9d9cc9321779e6f05337d5f5092c8c (code HEAD; the packet and prompt commit after it touches docs/trace only)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- t1: a failing test reproduces the symptom, tagged Rule A11Y-1.
- Given the UiCheck run in CI's setup (app and browser in one Linux container, E2E_DATABASE to a postgres:17 service),
  When npm run e2e runs against the committed baselines, Then all its tests pass, admin-users at 390 matches its
  baselines and the admin-resource clicks complete.
- Given the e2e job in the CI run on main, When the bug1 merge is pushed, Then it ends green.

## Task

Security review round 1 of bug1 from the packet `docs/trace/bug1/packet-1.md` (diff, commits, gates.log, rule rows)
against `docs/contracts/` (e2e C1, C3, C4). The change is test support only: `support/app.ts` `hold()` now sends each
held request to a local sink server in the test worker (127.0.0.1, an ephemeral port, never answered) instead of
leaving it paused, and two parity specs gain tests. In scope: what the sink listens on and accepts, what reaches it
(request bodies and headers such as the bearer token), whether anything is logged or written to disk, and that no
key, token or password lands in a file. Write your verdict to `docs/trace/bug1/verdicts/1-security.json` with
`head_sha` as above.

## Reply: one JSON object as your agent file says
