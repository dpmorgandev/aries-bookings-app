# 14 · investigator · F8 · fail-1 · round 1 · finding 2

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 711bfd2)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

One finding JSON for finding 2 (`docs/trace/F8/findings/2.json`), with the root cause from the evidence, its kind,
its key, the fix in words and Given/When/Then criteria.

## Task

Review round 1 FAILed on packet commit 5e018e3 (code at 15574dc). Evidence: `docs/trace/F8/findings/2-evidence.md`
(the reviewer's finding verbatim) and `docs/trace/F8/verdicts/1-reviewer.json`. Prompts so far:
`docs/trace/F8/prompts/`. Findings 2, 3 and 4 are investigated separately; judge only this one.

Finding R1 (P1): an exception in a release run escapes `BookingReleaseService.ExecuteAsync`, so the host's default
`BackgroundServiceExceptionBehavior.StopHost` stops the whole API and the job never runs again; no test covers a
throwing run, the stale-xmin branch of `BookingAttendance.ReleaseDueAsync` or its warning log. Confirm it from the
code and api-contract C8.6.1.3, say whether the brief (prompts 01 and 05) asked for a failing-run case, and give
criteria a tester can write as failing tests against the release job (a run that throws, then the next run still
releases; the stale-concurrency save).

Earlier findings with related keys, to compare: none closer than F6's
`e2e-host-cross-process-stall-on-10s-grid-not-api-code` (a different cause).

## Lessons from earlier features

- F8/1: In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database.

## Reply: one JSON object as your agent file says
