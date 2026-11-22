// api-contract C2.8 "Signed words" (F3/10; David, 2026-11-18): every problem body a web spec mocks is one of these
// rows, word for word, filled with seed.json's values (docs/design/fixture/seed.json). Web specs mock a refusal only
// from here. A new row is added here only after api-contract C2.8 has it. Test data only: no app code imports this.
// The F4 rows' seed rows (bookings, resources) come from f4-bookings.ts, which imports nothing from here.

import { bookings, ids, resources } from './f4-bookings';

const priya = '00000000-0000-4000-8000-100000000001';
const ben = '00000000-0000-4000-8000-100000000007';
const hampstead = '00000000-0000-4000-8000-200000000004';

/** C2.4: a 422 with one violation carries it at the top level and in `violations[]`. */
const oneViolation = (ruleId: string, detail: string, instance: string, traceId: string) => ({
  type: `/problems/${ruleId.toLowerCase()}`, title: 'Rule not met', status: 422, detail, instance, ruleId,
  violations: [{ ruleId, detail }], traceId,
});

/** C2.5: one item of BOOK-9's `alternatives[]`. */
const alternative = (kind: 'SameResourceOtherTime' | 'OtherResourceSameTime', r: { id: string; name: string; seats: number },
  start: string, end: string) => ({ kind, resourceId: r.id, resourceName: r.name, start, end, seats: r.seats });

export const PINNED_PROBLEMS = {
  /** 401 sign-in (C3.5). */
  signInRefused: {
    type: '/problems/unauthenticated', title: 'Not signed in', status: 401,
    detail: 'Email or password not recognised', instance: '/api/sessions', ruleId: 'USER-2', traceId: '00-c2-8-sign-in-401',
  },
  /** 409 USER-1, `POST /api/users` with seed Maya Chen's email. */
  duplicateEmail: {
    type: '/problems/user-1', title: 'Email already used', status: 409,
    detail: 'maya.chen@example.com is already used by another user. Enter a different email.',
    instance: '/api/users', ruleId: 'USER-1', traceId: '00-c2-8-user-1-409',
  },
  /** 409 RES-1, `POST /api/resources` (or `PUT`) with seed Thames's name. */
  duplicateName: {
    type: '/problems/res-1', title: 'Name already used', status: 409,
    detail: 'A resource called Thames already exists. Choose another name.',
    instance: '/api/resources', ruleId: 'RES-1', traceId: '00-c2-8-res-1-409',
  },
  /** 403 USER-2, wrong role (C3.4): one sentence for every route. */
  roleRefused: {
    type: '/problems/user-2', title: 'Not allowed', status: 403,
    detail: "Your role can't use this route. Sign in as an Admin to continue.",
    instance: '/api/resources', ruleId: 'USER-2', traceId: '00-c2-8-user-2-403',
  },
  /** 403 USER-3, a write by a deactivated user (C3.5). */
  deactivatedActor: {
    type: '/problems/user-3', title: 'Not allowed', status: 403,
    detail: "Your account is deactivated, so it can't make changes. Sign in with an active account to continue.",
    instance: '/api/users', ruleId: 'USER-3', traceId: '00-c2-8-user-3-403',
  },
  /** 409 USER-3, seed Ben Carter deactivated a second time. */
  alreadyDeactivated: {
    type: '/problems/user-3', title: 'Conflict', status: 409,
    detail: 'Ben Carter is already deactivated, so nothing changed. Pick an active user to deactivate.',
    instance: `/api/users/${ben}/deactivation`, ruleId: 'USER-3', traceId: '00-c2-8-user-3-409',
  },
  /** 422 USER-3, seed admin Priya Shah deactivating her own account (C8.2). */
  ownDeactivation: {
    type: '/problems/user-3', title: 'Rule not met', status: 422,
    detail: "You can't deactivate your own account, Priya Shah. Ask another admin to deactivate it.",
    instance: `/api/users/${priya}/deactivation`, ruleId: 'USER-3',
    violations: [{ ruleId: 'USER-3', detail: "You can't deactivate your own account, Priya Shah. Ask another admin to deactivate it." }],
    traceId: '00-c2-8-user-3-422',
  },
  /** 422 USER-1, seed admin Priya Shah changing her own role from Admin to Member (C8.2). */
  ownDemotion: {
    type: '/problems/user-1', title: 'Rule not met', status: 422,
    detail: "You can't change your own role from Admin to Member, Priya Shah. Ask another admin to change it.",
    instance: `/api/users/${priya}`, ruleId: 'USER-1',
    violations: [{ ruleId: 'USER-1', detail: "You can't change your own role from Admin to Member, Priya Shah. Ask another admin to change it." }],
    traceId: '00-c2-8-user-1-422',
  },
  /** 409 RES-2, seed Hampstead retired a second time. */
  alreadyRetired: {
    type: '/problems/res-2', title: 'Conflict', status: 409,
    detail: 'Hampstead is already retired, so nothing changed. Pick a resource that is still active.',
    instance: `/api/resources/${hampstead}/retirement`, ruleId: 'RES-2', traceId: '00-c2-8-res-2-409',
  },
  /** 422 RES-1 attributes, one violation: a Car with no plate. */
  carNeedsPlate: {
    type: '/problems/res-1', title: 'Rule not met', status: 422,
    detail: 'A Car needs a plate. Give its number plate.',
    instance: '/api/resources', ruleId: 'RES-1',
    violations: [{ ruleId: 'RES-1', detail: 'A Car needs a plate. Give its number plate.' }],
    traceId: '00-c2-8-res-1-422-one',
  },
  /** 422 RES-1 attributes, two violations of a Car (features, then plate: the domain's order). */
  carAttributes: {
    type: '/problems/res-1', title: 'Rule not met', status: 422, detail: '2 rules failed.',
    instance: '/api/resources', ruleId: 'RES-1',
    violations: [
      { ruleId: 'RES-1', detail: 'A Car has no features, but Screen was given. Remove the features.' },
      { ruleId: 'RES-1', detail: 'A Car needs a plate. Give its number plate.' },
    ],
    traceId: '00-c2-8-res-1-422-car',
  },
  /** 422 RES-1 attributes, two violations of a Room (seats, then plate: the domain's order). */
  roomAttributes: {
    type: '/problems/res-1', title: 'Rule not met', status: 422, detail: '2 rules failed.',
    instance: '/api/resources', ruleId: 'RES-1',
    violations: [
      { ruleId: 'RES-1', detail: 'A Room needs at least 1 seat; none was given. Give its seats as a whole number of 1 or more.' },
      { ruleId: 'RES-1', detail: 'A Room has no plate, but "AR24 BKA" was given. Remove the plate.' },
    ],
    traceId: '00-c2-8-res-1-422-room',
  },

  // --- F4 (commits 586ae5d, 99910a6; the API sends them from 7dc08cb). Instants in UX-1 form, London time. --------

  /** 409 BOOK-1, `POST /api/bookings` (fixture clash-409): Thames, Tue 24/11/2026 14:00–15:00 is taken; three other
   * times on Thames, and Kew. */
  bookingClash: {
    type: '/problems/book-1', title: 'Resource already booked', status: 409,
    detail: 'Thames is booked 14:00–15:00 on 24/11/2026 (including a 0 min buffer). Pick another time or another room.',
    instance: '/api/bookings', ruleId: 'BOOK-1', traceId: '00-c2-8-book-1-409',
    conflict: { start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z' },
    alternatives: [
      alternative('SameResourceOtherTime', resources.thames, '2026-11-24T13:00:00Z', '2026-11-24T14:00:00Z'),
      alternative('SameResourceOtherTime', resources.thames, '2026-11-24T15:00:00Z', '2026-11-24T16:00:00Z'),
      alternative('SameResourceOtherTime', resources.thames, '2026-11-24T12:45:00Z', '2026-11-24T13:45:00Z'),
      alternative('OtherResourceSameTime', resources.kew, '2026-11-24T14:00:00Z', '2026-11-24T15:00:00Z'),
    ],
  },
  /** 409 BOOK-1, `POST /api/resources/{id}/blocks` with `cancelClashes: false` (fixture block-res5): blocking Board
   * Room Tue 24/11/2026 08:00–19:00 clashes with Priya Shah's Supplier meeting. */
  blockClash: {
    type: '/problems/book-1', title: 'Bookings clash with the block', status: 409,
    detail: "1 booking on Board Room clashes with this block. Cancel it with the block's reason, or pick another period.",
    instance: `/api/resources/${ids.boardRoom}/blocks`, ruleId: 'BOOK-1', traceId: '00-c2-8-book-1-409-block',
    clashingBookings: [bookings.boardRoomSupplier],
  },
  /** 409 BOOK-4, booking 820 cancelled a second time (fixture already-cancelled-409). */
  alreadyCancelled: {
    type: '/problems/book-4', title: 'Booking already cancelled', status: 409,
    detail: 'This booking was already cancelled, so nothing changed.',
    instance: `/api/bookings/${bookings.boardMeeting.id}/cancellation`, ruleId: 'BOOK-4', traceId: '00-c2-8-book-4-409',
  },
  /** 422 BOOK-4, an admin cancelling Ben Carter's booking 828 with no reason. */
  cancelNeedsReason: oneViolation('BOOK-4', "A reason is needed to cancel someone else's booking. Add the reason and try again.",
    `/api/bookings/${bookings.thamesSupplier.id}/cancellation`, '00-c2-8-book-4-422'),
  /** 403 BOOK-4, a member reading another user's booking 820 ({verb} = view; the screen shows its own signed line). */
  notYours: {
    type: '/problems/book-4', title: 'Not allowed', status: 403,
    detail: 'This booking belongs to someone else, so only its booker or an admin can view it. Sign in as the booker, or as an Admin.',
    instance: `/api/bookings/${bookings.boardMeeting.id}`, ruleId: 'BOOK-4', traceId: '00-c2-8-book-4-403',
  },
  /** 422 BOOK-2, a start before now (the design now, Mon 23/11/2026 10:00). */
  startInPast: oneViolation('BOOK-2', 'The start 23/11/2026 09:00 has already passed. Choose a start from now on.',
    '/api/bookings', '00-c2-8-book-2-422-past'),
  /** 422 BOOK-2 on a block of Board Room: the end before the start. */
  blockEndsFirst: oneViolation('BOOK-2',
    'The block ends at 24/11/2026 08:00, which is not after its start at 24/11/2026 19:00. Choose an end after the start.',
    `/api/resources/${ids.boardRoom}/blocks`, '00-c2-8-book-2-422-block'),
  /** 422 RES-2, booking Thames once it is retired. */
  resourceRetired: oneViolation('RES-2', "Thames is retired, so it can't be booked. Pick a resource that is still active.",
    '/api/bookings', '00-c2-8-res-2-422'),

  // --- F5 (api-contract C2.8, commit c4004e0; the red API pins them in SignedWords.cs, commit 936cd2e). ----------

  /** 422 CON-1 and CON-4 at once (fixture violations-422): Thames, Wed 25/11/2026 16:00–21:00 for 6. Two violations,
   * so the top-level detail is "2 rules failed." and the title is the first rule's (C2.4); CON-1 is not in C2.5's
   * list, so no `alternatives`. */
  twoRulesBroken: {
    type: '/problems/con-1', title: 'Booking too long', status: 422, detail: '2 rules failed.', instance: '/api/bookings',
    ruleId: 'CON-1', traceId: '00-c2-8-con-1-con-4-422',
    violations: [
      { ruleId: 'CON-1', detail: '5 h asked; Thames allows at most 4 h. Shorten the booking or pick another room.' },
      { ruleId: 'CON-4', detail: 'Thames can be booked Mon–Fri 08:00–19:00; 16:00–21:00 ends outside it. Move it inside those hours.' },
    ],
  },
  /** 422 CON-6 alone (fixture car-422): Pool Car 2 for Jordan Lee, who is not a driver. One violation, so the
   * top-level detail is its own message (C2.4; the fixture's "1 rule failed." is the known difference C2.8 names).
   * Every violation is CON-6, so `alternatives` is present (C2.5); no car is allowed for a non-driver, so it is empty. */
  driversOnly: {
    type: '/problems/con-6', title: 'Drivers only', status: 422,
    detail: 'Pool Car 2 can be booked by drivers only, and Jordan Lee is not marked as a driver. Ask an admin to mark you as a driver, or book a room.',
    instance: '/api/bookings', ruleId: 'CON-6', traceId: '00-c2-8-con-6-422',
    violations: [
      { ruleId: 'CON-6', detail: 'Pool Car 2 can be booked by drivers only, and Jordan Lee is not marked as a driver. Ask an admin to mark you as a driver, or book a room.' },
    ],
    alternatives: [],
  },
  /** 409 RES-4, seed Fruit bowl retired a second time. */
  cateringItemAlreadyRetired: {
    type: '/problems/res-4', title: 'Conflict', status: 409, detail: 'Fruit bowl is already retired, so nothing changed.',
    instance: '/api/catering-items/00000000-0000-4000-8000-300000000004/retirement', ruleId: 'RES-4', traceId: '00-c2-8-res-4-409',
  },

  // --- F6 (api-contract C2.8; the red API pins the status word lower-case in SignedWords.NotPending, e.g. "active") --

  /** 409 CON-9, approving seed 821 once someone else has already approved it, so it is active. */
  notPending: {
    type: '/problems/con-9', title: 'Conflict', status: 409,
    detail: "This booking is active, so it can't be approved or rejected. Only a pending booking can.",
    instance: '/api/bookings/00000000-0000-4000-8000-400000000821/approval', ruleId: 'CON-9', traceId: '00-c2-8-con-9-409',
  },

  // --- F8 (api-contract C2.8, commit 3b9f505): check-in (BOOK-7) and the invite's 403 verb (BOOK-8). Seed 838 is Sam
  // Okafor's Focus Pod 1, Mon 23/11/2026 10:15–11:15 (opens 10:00, closes 10:30, London HH:mm); a 422 carries its one
  // violation at the top level and in `violations[]` (C2.4). --------------------------------------------------------

  /** 409 BOOK-7, 838 checked in a second time; it was checked in at 10:00. */
  alreadyCheckedIn: {
    type: '/problems/book-7', title: 'Already checked in', status: 409,
    detail: 'You checked in to Focus Pod 1 at 10:00, so nothing changed.',
    instance: `/api/bookings/${bookings.interviewPrep.id}/check-in`, ruleId: 'BOOK-7', traceId: '00-c2-8-book-7-409',
  },
  /** 422 BOOK-7, 838 checked in before 10:00. */
  checkInNotOpen: {
    type: '/problems/book-7', title: 'Check-in not open yet', status: 422,
    detail: 'Check-in for Focus Pod 1 opens at 10:00, 15 min before the start. Check in from then.',
    instance: `/api/bookings/${bookings.interviewPrep.id}/check-in`, ruleId: 'BOOK-7',
    violations: [{ ruleId: 'BOOK-7', detail: 'Check-in for Focus Pod 1 opens at 10:00, 15 min before the start. Check in from then.' }],
    traceId: '00-c2-8-book-7-422-early',
  },
  /** 422 BOOK-7, 838 checked in after 10:30. */
  checkInClosed: {
    type: '/problems/book-7', title: 'Check-in closed', status: 422,
    detail: 'Check-in for Focus Pod 1 closed at 10:30, 15 min after the start. Book it again if you still need it.',
    instance: `/api/bookings/${bookings.interviewPrep.id}/check-in`, ruleId: 'BOOK-7',
    violations: [{ ruleId: 'BOOK-7', detail: 'Check-in for Focus Pod 1 closed at 10:30, 15 min after the start. Book it again if you still need it.' }],
    traceId: '00-c2-8-book-7-422-late',
  },
  /** 422 BOOK-7, a check-in on a Pool Car 1 booking. */
  checkInCar: oneViolation('BOOK-7', 'Pool Car 1 is a car, and only room bookings are checked in. Nothing to do.',
    '/api/bookings/00000000-0000-4000-8000-4000000f8004/check-in', '00-c2-8-book-7-422-car'),
  /** 422 BOOK-7, a check-in on seed 770, which the job released. */
  checkInNotConfirmed: oneViolation('BOOK-7', "This booking is released, so it can't be checked in. Only a confirmed booking can.",
    '/api/bookings/00000000-0000-4000-8000-400000000770/check-in', '00-c2-8-book-7-422-status'),
  /** 403 BOOK-4, Priya Shah checking in to Sam Okafor's 838. */
  checkInNotYours: {
    type: '/problems/book-4', title: 'Not allowed', status: 403,
    detail: 'This booking belongs to someone else, so only its booker can check in to it.',
    instance: `/api/bookings/${bookings.interviewPrep.id}/check-in`, ruleId: 'BOOK-4', traceId: '00-c2-8-book-4-403-check-in',
  },
  /** 403 BOOK-4, a member asking for another user's invite, 820 ({verb} = download the invite for). */
  inviteNotYours: {
    type: '/problems/book-4', title: 'Not allowed', status: 403,
    detail: 'This booking belongs to someone else, so only its booker or an admin can download the invite for it. Sign in as the booker, or as an Admin.',
    instance: `/api/bookings/${bookings.boardMeeting.id}/calendar-invite`, ruleId: 'BOOK-4', traceId: '00-c2-8-book-4-403-invite',
  },
} as const;
