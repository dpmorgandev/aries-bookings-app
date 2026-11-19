---
timestamp: 2026-11-19T18:17:16Z
previous-context: 20261119-171119-f4-finding-1-e2e-seed.md
checkpoint: false
node: F4
step: fail-1
branch: feature/F4
head: f475d13
tests: not-run
next-action: Dispatch investigator for F4 finding 7 (docs/trace/F4/findings/7-evidence.md), then route by root_cause_kind
---
## Summary
Findings 1-6 handled. F4/1 seed writes seed.json's 838 bookings. F4/4 C8.6 status takes a list (spec fix, David's
yes "Proceed with recommendations"); API and web green. F4/5 catering filled at the cancelled read (brief; ruling
note corrected, David told). F4/6 app-shell goes to a new node before F5; A11Y-1 leaves out the my-bookings loading
focus line (LEFT_TO_THE_APP_SHELL_NODE). e2e at 7fa2ef7: 178 passed, 1 failed (journeys share title "Team workshop").
## Done since last
f475d13 plan(F4): finding 7 evidence, e2e 1 failed (journeys share a title)
7fa2ef7 feat(F4): finding 4, the retire preview asks for Active,Pending
9c14298 test(F4): findings 4-6, web specs
02fede2 feat(F4): finding 4, GET /api/bookings status takes a list of wire values
4ce324e plan(F4): finding 5, catering filled at the cancelled read (brief)
f25592d test(F4): finding 4, red for the status list
96d1b85 plan(F4): findings 4-6 ruled; C8.6 status takes a list of wire values
3feae92 plan(F4): finding 4, the bookings status filter's Active (spec, waiting on David)
e27b659 feat(F4): finding 1, the demo seed writes seed.json's bookings
0964416 test(F4): finding 1, red for the seeded bookings
3cb7fe5 test(F4): finding 3, F3's Back to find test expects the find screen
e13ad5d test(F4): finding 2, specs reach the states they test
(plus plan and prompt commits; git log c7d3816..f475d13)
## State
branch feature/F4 · head f475d13 · tests not-run · uncommitted 0 · blockers none · 300 min on F4
## Next action
Dispatch investigator for F4 finding 7 (docs/trace/F4/findings/7-evidence.md), then route by root_cause_kind
## Open decisions
- F4/6: David may still choose "shell in F4" over a new node before F5 (investigator recommended F4).
- F4/5: David may still choose deferring the cancelled state over the catering fill.
- The app-shell node is to be planned (/plan-feature) before F5; its brief removes LEFT_TO_THE_APP_SHELL_NODE.
- Refactor candidate: drop BookingQuery.Status once FakeBookingRepository reads Statuses.
## Pointers
docs/plans/build.dag.yaml
docs/plans/build.plan.md
docs/trace/F4/findings/4.json
docs/trace/F4/findings/5.json
docs/trace/F4/findings/6.json
docs/trace/F4/findings/7-evidence.md
docs/trace/F4/gates.log
