# 08 · web-tester · F8 · red-web · round 1 · B1 after green web

Node: F8 · Polish, check-in, calendar invite
Worktree: .claude/worktrees/F8 (HEAD 33c38dc)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance

`booking.invite.spec.ts` can pass on a correct build: a test reaches each state through inputs the component
actually reacts to.

## Task

Green web is at 33c38dc; `npm test` is 615/616. The one failure, raw:

```text
× BOOK-8 · moving from 820 to its cancelled read takes the invite link away (signed cancelled state: no calendar-invite)
```

Its `show(f8.boardMeetingCancelled)` calls `setInput('id', <820's id>)` on a component already showing 820. An
unchanged input fires nothing, so there is no second read and no cancelled state to render; no build can pass it.
Fix only this test in `src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.invite.spec.ts`: reach the
cancelled 820 from a fresh component (`openAs` on the cancelled read), or move through another id first, keeping
its assertions (`Cancelled` shown, no invite link, no calendar-invite region). Do not weaken any assertion or touch
another test. `npx -y -p node@24 npm test` in `src/Aries.Bookings.Web` should then pass in full on 33c38dc; say so.
Nothing staged or committed.

## Lessons from earlier features

- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.

## Reply: one JSON object as your agent file says
