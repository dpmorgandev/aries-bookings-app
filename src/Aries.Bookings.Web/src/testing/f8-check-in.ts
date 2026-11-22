// F8 web test data (BOOK-7 check-in and auto-release, BOOK-8 calendar invite): seed.json rows
// (docs/design/fixture/seed.json) as api-contract C9 shapes them, with C9's two F8 fields, `checkedInAt` and
// `releasedAt` (null unless set). Test data only: no app code imports this.
//
// "Now" is the design now, Mon 23/11/2026 10:00 London (GMT, so 10:00Z). BOOK-7's window (api-contract C8.6.1.1) is
// from 15 min before a booking's start to 15 min after it, both inclusive. The rows that are not seed rows carry ids
// shaped like the seed's booking ids (…4000000f8xxx) and are seed rows moved in time or status, each said below.
//
// Problem words: api-contract C2.8 has no row for BOOK-7's 409 (already checked in) or 422 (outside the window, not a
// room, not Confirmed), and the red Api.Tests at f1e5972 pin only that each 422 kind has its own `detail`. So the
// bodies below have C2.4's shape (status, type, title, ruleId, violations[], traceId) and test-chosen `detail` words;
// the specs check that the screen shows whatever `detail` the API sent, word for word, with BOOK-7. When C2.8 gains
// the rows, these words become those rows and move to pinned-problems.ts.

import { bookings, ids, people } from './f4-bookings';

/** api-contract C9 `Booking` with F8's two fields: `checkedInAt` and `releasedAt` null unless given. */
const wire = <T extends object>(row: T, extra: Record<string, unknown> = {}) => ({ ...row, checkedInAt: null, releasedAt: null, ...extra });

const thames = { id: ids.thames, name: 'Thames', type: 'Room', seats: 8, plate: null };
const poolCar1 = { id: '00000000-0000-4000-8000-200000000007', name: 'Pool Car 1', type: 'Car', seats: 5, plate: 'AR24 BKA' };

/** The design now: Mon 23/11/2026 10:00 London. */
export const DESIGN_NOW = '2026-11-23T10:00:00Z';

export const f8 = {
  /** Seed 838: Focus Pod 1, Mon 23/11/2026 10:15–11:15, Sam Okafor's Interview prep. At 10:00 its window has just
   * opened (start − 15 min, the first instant). */
  interviewPrep: wire(bookings.interviewPrep),
  /** 838 as `POST /api/bookings/838/check-in` returns it at the design now (C8.6: 200 with `checkedInAt` set). */
  interviewPrepCheckedIn: wire(bookings.interviewPrep, { checkedInAt: DESIGN_NOW }),

  /** Seed 819 (Sam Okafor's 1:1 on Hampstead) moved to Mon 23/11/2026 09:45–10:45: at 10:00 its window is at its last
   * instant (start + 15 min). */
  oneToOneNow: wire({ ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8001', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z' }),
  /** The same, checked in at its start, 09:45. */
  oneToOneCheckedIn: wire(
    { ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8001', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z' },
    { checkedInAt: '2026-11-23T09:45:00Z' },
  ),
  /** Seed 819 moved to 10:30–11:30: at 10:00 it is 30 min before the start, the first grid start outside the window. */
  oneToOneTooEarly: wire({ ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8002', start: '2026-11-23T10:30:00Z', end: '2026-11-23T11:30:00Z' }),
  /** Seed 819 moved to 09:30–10:30: at 10:00 it is 30 min after the start, the first grid start outside the window. */
  oneToOneTooLate: wire({ ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8003', start: '2026-11-23T09:30:00Z', end: '2026-11-23T10:30:00Z' }),

  /** Seed 836 (Sam Okafor's Budget review, Pool Car 1, AR24 BKA) moved to 09:45–15:45: inside the window, but a car. */
  carNow: wire({
    ...bookings.interviewPrep, id: '00000000-0000-4000-8000-4000000f8004', resource: poolCar1,
    start: '2026-11-23T09:45:00Z', end: '2026-11-23T15:45:00Z', attendees: 2, title: 'Budget review', createdAt: '2026-11-22T10:00:00Z',
  }),
  /** The 09:45 Hampstead booking above as a Pending booking (CON-9): inside the window, but not Confirmed. */
  oneToOnePending: wire({
    ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8005', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z', status: 'Pending',
  }),
  /** The 09:45 Hampstead booking above, cancelled by Sam Okafor at 09:00: inside the window, but not Confirmed. */
  oneToOneCancelled: wire({
    ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8006', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z',
    status: 'Cancelled', cancelledAt: '2026-11-23T09:00:00Z', cancelledBy: people.sam, cancelReason: 'Plans changed',
  }),
  /** The 09:45 Hampstead booking above as Priya Shah's own (for her, booked by her): inside the window. */
  priyaNow: wire({
    ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8007', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z',
    title: 'Planning', bookedFor: people.priya, bookedBy: people.priya,
  }),
  /** Seed 740 (Sam Okafor's Retrospective, cancelled 17/11/2026 23:15) with F8's fields: cancelled, never released. */
  cancelledRetro: wire(bookings.cancelledRetro),

  /** Seed 770: Thames, Fri 20/11/2026 10:15–12:15, Maya Chen's Sprint planning, released by the job at 10:30 (its
   * `booking.released` entry, seed activity 957). On the wire: status Cancelled, `releasedAt` set, no cancellation
   * fields (C8.6.1.4). */
  sprintPlanningReleased: wire({
    id: '00000000-0000-4000-8000-400000000770', kind: 'Booking', status: 'Cancelled', resource: thames,
    start: '2026-11-20T10:15:00Z', end: '2026-11-20T12:15:00Z', attendees: 4, title: 'Sprint planning', catering: null,
    bookedFor: people.maya, bookedBy: people.maya, cancelledAt: null, cancelledBy: null, cancelReason: null,
    createdAt: '2026-11-14T10:15:00Z',
  }, { releasedAt: '2026-11-20T10:30:00Z' }),

  /** Seed 820 (Board Room, Thu 03/12/2026 10:00–12:00, for Jordan Lee, booked by Priya Shah) with F8's fields. */
  boardMeeting: wire(bookings.boardMeeting),
  /** 820 cancelled by Jordan Lee at the design now (signed booking cancelled state). */
  boardMeetingCancelled: wire(bookings.boardMeetingCancelled),
};

/** The check-in route of booking `id` (api-contract C8.6). */
export const checkInUrl = (id: string) => `/api/bookings/${id}/check-in`;
/** The calendar-invite route of booking `id` (api-contract C8.6, C8.6.2). */
export const inviteUrl = (id: string) => `/api/bookings/${id}/calendar-invite`;

/** C2.4 problems for BOOK-7 (see the note at the top: no C2.8 row yet, so the `detail` words are the test's). */
export const checkInProblems = {
  /** 409 BOOK-7: 838 checked in a second time (C5.2). */
  alreadyCheckedIn: {
    type: '/problems/book-7', title: 'Conflict', status: 409,
    detail: 'This booking is already checked in, so nothing changed.',
    instance: checkInUrl(bookings.interviewPrep.id), ruleId: 'BOOK-7', traceId: '00-f8-book-7-409',
  },
  /** 422 BOOK-7: 838 checked in too late (one violation, at the top level and in `violations[]`, C2.4). */
  tooLate: {
    type: '/problems/book-7', title: 'Rule not met', status: 422,
    detail: 'Check-in for Focus Pod 1 closed at 10:30, 15 min after the start. Book the room again if you still need it.',
    instance: checkInUrl(bookings.interviewPrep.id), ruleId: 'BOOK-7',
    violations: [{ ruleId: 'BOOK-7', detail: 'Check-in for Focus Pod 1 closed at 10:30, 15 min after the start. Book the room again if you still need it.' }],
    traceId: '00-f8-book-7-422',
  },
};
