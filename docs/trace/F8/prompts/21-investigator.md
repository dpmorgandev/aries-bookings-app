# 21 · investigator · F8 · fail-1 · round 2 · finding 5

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD after "docs(context): f8-review-2-finding-5")

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

One finding JSON for finding 5 (`docs/trace/F8/findings/5.json`), with the root cause from the evidence, its kind,
its key, the fix in words and Given/When/Then criteria.

## Task

Review round 2 FAILed on packet commit 3ae59f5 (code at 7a448de). Evidence: `docs/trace/F8/findings/5-evidence.md`
(the reviewer's R1 and security's S1, verbatim) and `docs/trace/F8/verdicts/2-reviewer.json`. Prompts so far:
`docs/trace/F8/prompts/` (the green brief is 18, the red brief 17).

The per-run catch in `src/Aries.Bookings.Api/Background/BookingReleaseService.cs` passes the raw exception to
`LogError` without `SecretRedactor`, where `UnexpectedExceptionHandler` redacts `exception.ToString()` before it logs.
The F8-2.2 test checks only the message template.

- Confirm this from the code and architecture C10 (Redaction).
- Settle the tension the reviewer names: F8-2.2 says "carrying the thrown exception", but C10 says no raw exception
  text is logged. Say which one the test must pin.
- Say whether the cause is in my briefs (17 and 18 both said "the exception itself") or in the finding F8/2 that
  wrote them.
- Give criteria a tester can write as failing tests: an exception whose message holds a secret-shaped value, and
  every captured line and exception text for that run free of it.

Earlier finding with a related key, to compare (B3): F8/2 `hosted-release-job-run-failure-not-isolated-or-briefed`.
If this is the same cause, say so and give a `different_approach`.

## Lessons from earlier features

- F8/2: In every red and green brief for a hosted or timed job, ask for a run that throws and a run whose save is stale, each followed by a next run that still works, and tell the builder to catch and log each run so one failure never stops the host.

## Reply: one JSON object as your agent file says
