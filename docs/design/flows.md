# Flows (ui-research C4)

One task per flow. `Screens:` is the chain; steps include the failure branches. Each flow cites the research entries it draws on.

## FL-1 Sign in

Who: Any
Goal: Sign in with one click as a demo user, or with email and password, and land on the right home.
Rules: USER-2, USER-3
Screens: sign-in → find → not-found

1. Open the app signed out; the sign-in screen shows the two demo buttons (Admin, Member) above the form (DT-3).
2. Click "Sign in as Member": the button is busy, then the app lands on find.
3. Failure, wrong password: the form shows one message that does not say whether the email exists (DT-4); focus moves to the error summary (PA-1).
4. Failure, deactivated account: the same message as a wrong password (DT-4); a deactivated user already signed in is sent back to sign-in on the next call (DT-5).
5. Failure, a Member opens an /admin route: not-found shows its forbidden state, with the way back to find (DT-6).

## FL-2 Find a room and book it

Who: Member
Goal: Find a free room that fits the need at a time, see its rules, and book it.
Rules: RES-3, CON-10, BOOK-2, BOOK-3, CON-1..5, UX-1, UX-2
Screens: find → book → booking

1. On find, choose type Room, a date as dd/mm/yyyy, start and end in 24-hour time, attendees and features (UX-1, PA-4, PA-8).
2. Search: results show only rooms that are free and that this member may book, each with its rules in words (DT-11, DT-12).
3. Choose a room and slot: book opens with the request filled in and the rules panel beside the form.
4. Enter a title and press Book: the button is disabled and busy until the reply (UX-2, DT-45).
5. Success: the success banner names the room and time, with a link to the booking.
6. Failure, a field invalid (end before start, off the 15-minute grid): the error summary and the field both say what to fix (PA-1, PA-9, DT-23).
7. Failure, too long, too soon, too far ahead, out of hours or over capacity: the violation list names each rule with its fix (DT-21, DT-22, DT-24, DT-25).
8. Failure, the search finds nothing: the empty state says which filter to loosen (DT-47).

## FL-3 Double booking refused

Who: Member
Goal: When the slot is taken, see the clash and book an offered alternative in one click.
Rules: BOOK-1, BOOK-9
Screens: find → book → booking

1. Press Book on a slot someone else holds: book shows its clash state (DT-19).
2. The clash panel names the resource and the taken interval; the alternatives sit under it, nearest first (DT-20).
3. Click one alternative: it is booked as a new request, busy until the reply; success opens the booking.
4. Failure, the alternative was taken meanwhile: that card turns to gone and the panel shows the alternatives returned with the new clash.

## FL-4 Several rules broken at once

Who: Member
Goal: See every broken rule at once, each with its fix, and a nearby slot that passes.
Rules: BOOK-3, BOOK-9, API-2
Screens: book → booking

1. Submit a request that breaks three rules (too long, too soon, over capacity): book shows its violation state (DT-21).
2. The error summary at the top lists all three, each linked to its field; the rules panel marks the same rules (PA-1, PA-2).
3. An alternative slot that passes every rule is offered when there is one (DT-20).
4. Fix the fields and book again: success.

## FL-5 Right-size nudge

Who: Member
Goal: Booking 2 people into a 12-seat room, take or ignore a smaller free room.
Rules: UTIL-4
Screens: find → book → booking

1. Find with 2 attendees and choose the Board Room: the result and the form show the nudge naming a smaller free room (DT-29).
2. Switch: the request moves to the smaller room and the rules panel updates.
3. Or keep: the nudge closes and the booking goes ahead unchanged; nothing blocks.

## FL-6 Add catering

Who: Member
Goal: Add catering to a room booking within its notice and headcount limits.
Rules: RES-4, CON-2, CON-5
Screens: book → booking

1. On book for a room, open the catering add-on: choose items, headcount and notes (DT-28).
2. Book: the booking card shows the catering.
3. Failure, too late: the violation names the catering notice rule and the earliest time that passes (DT-21).
4. Failure, too many: the violation says the headcount is over the room seats (DT-25).

## FL-7 Book a car

Who: Member
Goal: Book a car as a driver, within the turnaround buffer and the quota.
Rules: CON-6, CON-7, CON-8
Screens: find → book → booking

1. Find with type Car: results show car plate and the rules, including driver only and the buffer (DT-26, DT-27).
2. Book a car with the driver flag set: success.
3. Failure, not a driver: the violation names the driver rule; no car result offers a slot this user may not take.
4. Failure, inside the buffer of another booking: shown as a clash naming the buffer, with alternatives (DT-27).
5. Failure, quota reached: the violation names the quota and the count (DT-26).

## FL-8 My bookings

Who: Member
Goal: See, change, cancel and check in to my own bookings.
Rules: BOOK-4..8, CON-9
Screens: my-bookings → booking

1. My bookings lists upcoming then past, each with its status as a word (DT-32, DT-15).
2. Open one: the booking screen shows its detail and the change form.
3. Change the time: it is re-checked as a new request, so violation and clash states can follow (DT-21, DT-19).
4. Cancel: the confirm dialog asks first, busy until the reply; the card then says Cancelled (DT-17).
5. Cancel twice (a second tab): the reply says it is already cancelled, shown as an inline alert, not an error page.
6. Check in near the start: the status changes; a booking not checked in in time shows Released (DT-18).
7. Download the .ics invite from the booking.
8. A booking that needs approval shows Pending until an admin decides (DT-16).

## FL-9 Assistant books

Who: Member
Goal: Ask the assistant for a booking and confirm its proposal.
Rules: AGENT-1..4, AGENT-6
Screens: assistant → find → booking

1. Open the assistant panel and type "a room for 6 tomorrow at 10": the log shows thinking, then the answer (DT-38).
2. The answer carries a proposal card with the server summary and Confirm / Dismiss; find highlights the same slot (DT-39, DT-42).
3. Confirm: busy, then success with a link to the booking; nothing was booked before Confirm (PA-21).
4. Failure, the proposal breaks a rule: the reply names the rule ID; nothing is booked (DT-21).
5. Failure, not understood: the misunderstood message asks one question back (DT-40).
6. Failure, no key configured: the panel says the assistant is off and the rest of the app works (DT-37).

## FL-10 Assistant moves or cancels

Who: Member
Goal: Ask the assistant to move or cancel a booking, confirming first.
Rules: AGENT-7, AGENT-3
Screens: assistant → booking

1. Ask "move my 10:00 to 14:00": the proposal card names the booking, old and new times.
2. Confirm: the booking screen opens on the moved booking; Dismiss leaves it as it was.
3. Ask to cancel: the proposal names the booking; confirm cancels it.
4. Failure, the new time clashes: the reply shows the clash and the alternatives.

## FL-11 Manage users

Who: Admin
Goal: Add a user, set the driver flag and deactivate a user.
Rules: USER-1, USER-3, CON-6
Screens: admin-users

1. Add a user with name, email and role: success adds the row.
2. Failure, duplicate email: the field says the email is already used (DT-2).
3. Set the driver flag on a row: one click, busy until saved.
4. Deactivate: the confirm dialog asks first; the row then shows Deactivated (DT-5).

## FL-12 Manage resources

Who: Admin
Goal: Add and edit a resource, and retire it knowing its future bookings.
Rules: RES-1, RES-2
Screens: admin-resources → admin-resource

1. Add a room or car on admin-resources; the table shows it.
2. Open it: edit name, location, seats, features or plate and save.
3. Retire: its future bookings are listed first; for each, cancel or keep; confirm retires it (DT-9).
4. Failure, invalid fields: the error summary and the fields say what to fix.

## FL-13 Set constraints

Who: Admin
Goal: Set the rules on a resource and see what a tighter rule would break before saving it.
Rules: CON-1..9, CON-11
Screens: admin-resource

1. On admin-resource, set max duration, notice, horizon, open hours, who may book, buffer, quota and approval (DT-13).
2. Save: the rules in words update (DT-12).
3. Tighten one: the preview lists the future bookings it would break, with who and why (DT-30).
4. Save anyway: the rule applies to new bookings and the listed ones stand; or cancel the change.

## FL-14 Block for maintenance

Who: Admin
Goal: Block a resource for a period with a reason, cancelling the bookings it clashes with.
Rules: RES-5
Screens: admin-resource

1. On admin-resource, open Block: dates as dd/mm/yyyy, times 24-hour, and a reason (DT-10).
2. The bookings it clashes with are listed first, with who holds them.
3. Confirm: the block is placed and those bookings are cancelled with the block reason.
4. Failure, no reason: the field says a reason is required.

## FL-15 Catering menu

Who: Admin
Goal: Add and retire catering menu items.
Rules: RES-4
Screens: admin-resources

1. On admin-resources, the catering items table lists the menu (DT-8).
2. Add an item by name; retire one, which stays on past bookings.

## FL-16 Usage history

Who: Admin
Goal: Filter every booking, see cancellations with who and why, cancel any, and decide pending ones.
Rules: UTIL-2, BOOK-4, CON-9, API-4
Screens: admin-bookings → booking

1. Filter by resource, user, type, status and dates; cancelled rows stay with who cancelled and why.
2. Page through long results (DT-47).
3. Cancel any booking: the reason is required in the confirm dialog.
4. Approve or reject a pending booking; a rejection takes a reason.
5. Open a row: the booking screen.

## FL-17 Utilisation

Who: Admin
Goal: See booked against available hours and seats used per resource, and ask the assistant the same.
Rules: UTIL-1, UTIL-3, UTIL-4, AGENT-5
Screens: admin-utilisation → admin-resource → assistant

1. Open admin-utilisation for the period: the table shows available hours, booked hours, utilisation and seat use (DT-33).
2. Insights list most and least used, peak hours and the rooms booked but half empty (DT-34).
3. Open a resource: its utilisation summary on admin-resource.
4. Ask the assistant "which rooms sit half empty?": it answers from the same figures (DT-38).
5. Failure, no bookings in the period: the empty state says so.

## FL-18 Activity history

Who: Admin
Goal: Filter the activity history and open an entry to see what changed, why and how.
Rules: AUDIT-1, AUDIT-2, AUDIT-4
Screens: activity

1. Filter by user, entity, action, channel and dates (DT-36).
2. Each entry reads who did what, when; open one for before → after, the reason and the channel (DT-35).
3. An assistant-made change carries the message that caused it (DT-43).

## FL-19 Ask about activity

Who: Admin, Member
Goal: Ask the assistant what happened and follow its cited entries.
Rules: AUDIT-3, AUDIT-2
Screens: assistant → activity

1. Ask "who cancelled the Board Room on Thursday?": the answer cites entries (DT-42, PA-23).
2. Open the filtered activity page from the answer.
3. A member asking about others gets only their own entries (DT-36).

## FL-20 Book on behalf

Who: Admin
Goal: Book for someone else, with that person's rules applied.
Rules: BOOK-10
Screens: find → book → booking

1. On book, an admin chooses the person to book for (DT-31).
2. The rules panel and checks use that person's rules (driver, quota).
3. The booking shows booked for and booked by.

## Coverage

Every requirement ID; `—` means it is not a user task (see `screens.json` `notOnScreens`).

| Rule | Flows |
|---|---|
| USER-1 | FL-11 |
| USER-2 | FL-1 |
| USER-3 | FL-1, FL-11 |
| RES-1 | FL-12 |
| RES-2 | FL-12 |
| RES-3 | FL-2 |
| RES-4 | FL-6, FL-15 |
| RES-5 | FL-14 |
| CON-1 | FL-2, FL-13 |
| CON-2 | FL-2, FL-6, FL-13 |
| CON-3 | FL-2, FL-13 |
| CON-4 | FL-2, FL-13 |
| CON-5 | FL-2, FL-6, FL-13 |
| CON-6 | FL-7, FL-11, FL-13 |
| CON-7 | FL-7, FL-13 |
| CON-8 | FL-7, FL-13 |
| CON-9 | FL-8, FL-13, FL-16 |
| CON-10 | FL-2 |
| CON-11 | FL-13 |
| BOOK-1 | FL-3 |
| BOOK-2 | FL-2 |
| BOOK-3 | FL-2, FL-4 |
| BOOK-4 | FL-8, FL-16 |
| BOOK-5 | FL-8 |
| BOOK-6 | FL-8 |
| BOOK-7 | FL-8 |
| BOOK-8 | FL-8 |
| BOOK-9 | FL-3, FL-4 |
| BOOK-10 | FL-20 |
| UTIL-1 | FL-17 |
| UTIL-2 | FL-16 |
| UTIL-3 | FL-17 |
| UTIL-4 | FL-5, FL-17 |
| AGENT-1 | FL-9 |
| AGENT-2 | FL-9 |
| AGENT-3 | FL-9, FL-10 |
| AGENT-4 | FL-9 |
| AGENT-5 | FL-17 |
| AGENT-6 | FL-9 |
| AGENT-7 | FL-10 |
| AUDIT-1 | FL-18 |
| AUDIT-2 | FL-18, FL-19 |
| AUDIT-3 | FL-19 |
| AUDIT-4 | FL-18 |
| UX-1 | FL-2 |
| UX-2 | FL-2 |
| UX-3 | — |
| A11Y-1 | — |
| API-1 | — |
| API-2 | FL-4 |
| API-3 | — |
| API-4 | FL-16 |
| API-5 | — |
| DATA-1 | — |
| DATA-2 | — |
| HAND-1 | — |
| HAND-2 | — |
| HAND-3 | — |
| HAND-4 | — |
| HAND-5 | — |
