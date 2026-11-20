# 10 · web-tester · F11 · red · round 3 (finding F11/3) · phase 2

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD bdd4cd5)

## Task

Phase 1 is committed as `bdd4cd5` (the orchestrator ran it on a fresh build: the four Sam app-shell journeys fail
on expected 9, received 10; the other journeys pass). Go on with phase 2 of `09-web-tester.md`: in
`tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts` only, replace the exact counts in `samOnMyBookings` and
the sign-out test's reach with the finding's anchors (both GET /api/bookings reads answer 200 within READ_LIMIT, each
with its own named error; the first upcoming card links to /bookings/00000000-0000-4000-8000-400000000838; the first
past card links to /bookings/00000000-0000-4000-8000-400000000774). Keep the Hampstead write and every later
assertion; correct the header comment at :7-11.

Your REQUEST for Node 24 is not needed: run every npm command as `npx -y -p node@24 npm …` (the gates do), so the
build works. Prove with the full `npx -y -p node@24 npm run e2e -- --ignore-snapshots` in
`tests/Aries.Bookings.Web.UiCheck` (workers 2) and report its counts. Nothing staged or committed.

## Reply: one JSON object as your agent file says
