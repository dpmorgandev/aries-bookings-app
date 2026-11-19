// F4 web test data: seed.json rows (docs/design/fixture/seed.json) as api-contract C9 shapes, and the problem bodies
// the F4 screens are mocked with. Test data only: no app code imports this.
//
// Problem words (F3/4, api-contract C2.8). C2.8's first sentence: where a fixture variant shows a problem's title or
// detail, the API sends those words exactly. So the BOOK-1 clash, the block clash, the already-cancelled 409 and the
// 400 field errors below are the variants' words (clash-409, block-res5, already-cancelled-409, field-400), in the
// API's own shapes (C2.5 `alternatives[]`; the block 409's `clashingBookings[]` as `Booking[]`, as the red Api.Tests
// read it). C2.8's table has no rows for them yet, and none at all for the four bodies under UNPINNED: their words
// are this file's, in C2.4's form (what went wrong, then how to fix it, with the request's own values). The red
// step's receipt asks for the C2.8 rows; when they land, the words here change to them and every test follows,
// because each assertion reads the same constant.

export const ids = {
  priya: '00000000-0000-4000-8000-100000000001',
  sam: '00000000-0000-4000-8000-100000000002',
  maya: '00000000-0000-4000-8000-100000000003',
  jordan: '00000000-0000-4000-8000-100000000004',
  ben: '00000000-0000-4000-8000-100000000007',
  boardRoom: '00000000-0000-4000-8000-200000000001',
  thames: '00000000-0000-4000-8000-200000000002',
  kew: '00000000-0000-4000-8000-200000000003',
  hampstead: '00000000-0000-4000-8000-200000000004',
  focusPod1: '00000000-0000-4000-8000-200000000005',
} as const;

const person = (id: string, name: string) => ({ id, name });
export const people = {
  priya: person(ids.priya, 'Priya Shah'),
  sam: person(ids.sam, 'Sam Okafor'),
  maya: person(ids.maya, 'Maya Chen'),
  jordan: person(ids.jordan, 'Jordan Lee'),
  ben: person(ids.ben, 'Ben Carter'),
};

// --- resources (api-contract C9 `Resource`) ------------------------------------------------------------------------

export interface ApiResource {
  id: string; name: string; type: string; location: string; description: string; seats: number; features: string[];
  plate: string | null; retired: boolean;
}

export const resources: Record<'boardRoom' | 'thames' | 'kew', ApiResource> = {
  boardRoom: {
    id: ids.boardRoom, name: 'Board Room', type: 'Room', location: 'London office', description: 'L5, 12 seats', seats: 12,
    features: ['Screen', 'VideoConference', 'Whiteboard'], plate: null, retired: false,
  },
  thames: {
    id: ids.thames, name: 'Thames', type: 'Room', location: 'London office', description: 'L4, 8 seats', seats: 8,
    features: ['Screen', 'VideoConference'], plate: null, retired: false,
  },
  kew: {
    id: ids.kew, name: 'Kew', type: 'Room', location: 'London office', description: 'L4, 6 seats', seats: 6,
    features: ['Screen', 'Whiteboard'], plate: null, retired: false,
  },
};

interface SeedResource { id: string; name: string; type: string; seats: number; plate: string | null }

const summary = (r: SeedResource) => ({ id: r.id, name: r.name, type: r.type, seats: r.seats, plate: r.plate });

// --- bookings (api-contract C9 `Booking`; seed status Confirmed is the API's Active) --------------------------------

interface BookingRow {
  id: string;
  resource: SeedResource;
  start: string;
  end: string;
  attendees: number;
  title: string;
  bookedFor: { id: string; name: string };
  bookedBy: { id: string; name: string };
  createdAt: string;
  catering?: { itemId: string; itemName: string; headcount: number; notes: string | null; status: string } | null;
  cancelled?: { at: string; by: { id: string; name: string }; reason: string | null };
}

export const booking = (row: BookingRow) => ({
  id: row.id, kind: 'Booking', status: row.cancelled ? 'Cancelled' : 'Active', resource: summary(row.resource),
  start: row.start, end: row.end, attendees: row.attendees, title: row.title, catering: row.catering ?? null,
  bookedFor: row.bookedFor, bookedBy: row.bookedBy,
  cancelledAt: row.cancelled?.at ?? null, cancelledBy: row.cancelled?.by ?? null, cancelReason: row.cancelled?.reason ?? null,
  createdAt: row.createdAt,
});

const focusPod1: SeedResource = { id: ids.focusPod1, name: 'Focus Pod 1', type: 'Room', seats: 2, plate: null };
const hampstead: SeedResource = { id: ids.hampstead, name: 'Hampstead', type: 'Room', seats: 4, plate: null };

const sandwichPlatter = { itemId: '00000000-0000-4000-8000-300000000003', itemName: 'Sandwich platter', headcount: 10, notes: null, status: 'Active' };

export const bookings = {
  /** 826: Board Room, Tue 24/11/2026 13:00–16:00, Priya Shah's Supplier meeting (what block-res5 clashes with). */
  boardRoomSupplier: booking({
    id: '00000000-0000-4000-8000-400000000826', resource: resources.boardRoom, start: '2026-11-24T13:00:00Z', end: '2026-11-24T16:00:00Z',
    attendees: 3, title: 'Supplier meeting', bookedFor: people.priya, bookedBy: people.priya, createdAt: '2026-11-22T10:00:00Z',
  }),
  /** 820: Board Room, Thu 03/12/2026 10:00–12:00, for Jordan Lee, booked by Priya Shah, Sandwich platter for 10. */
  boardMeeting: booking({
    id: '00000000-0000-4000-8000-400000000820', resource: resources.boardRoom, start: '2026-12-03T10:00:00Z', end: '2026-12-03T12:00:00Z',
    attendees: 10, title: 'Board meeting', bookedFor: people.jordan, bookedBy: people.priya, createdAt: '2026-11-23T09:30:00Z',
    catering: sandwichPlatter,
  }),
  /** 820 as the API returns it once cancelled by Jordan Lee, whom it is for, at the design now (signed cancelled.html). */
  boardMeetingCancelled: booking({
    id: '00000000-0000-4000-8000-400000000820', resource: resources.boardRoom, start: '2026-12-03T10:00:00Z', end: '2026-12-03T12:00:00Z',
    attendees: 10, title: 'Board meeting', bookedFor: people.jordan, bookedBy: people.priya, createdAt: '2026-11-23T09:30:00Z',
    catering: { ...sandwichPlatter, status: 'Cancelled' },
    cancelled: { at: '2026-11-23T10:00:00Z', by: people.jordan, reason: null },
  }),
  /** 828: Thames, Wed 25/11/2026 15:00–17:00, Ben Carter's Supplier meeting, 6 people. */
  thamesSupplier: booking({
    id: '00000000-0000-4000-8000-400000000828', resource: resources.thames, start: '2026-11-25T15:00:00Z', end: '2026-11-25T17:00:00Z',
    attendees: 6, title: 'Supplier meeting', bookedFor: people.ben, bookedBy: people.ben, createdAt: '2026-11-22T10:00:00Z',
  }),
  /** 828 moved to Tue 24/11/2026 13:00–14:00 (the signed booking success state). */
  thamesSupplierMoved: booking({
    id: '00000000-0000-4000-8000-400000000828', resource: resources.thames, start: '2026-11-24T13:00:00Z', end: '2026-11-24T14:00:00Z',
    attendees: 6, title: 'Supplier meeting', bookedFor: people.ben, bookedBy: people.ben, createdAt: '2026-11-22T10:00:00Z',
  }),
  /** 838: Focus Pod 1, Mon 23/11/2026 10:15–11:15, Sam Okafor's Interview prep (upcoming). */
  interviewPrep: booking({
    id: '00000000-0000-4000-8000-400000000838', resource: focusPod1, start: '2026-11-23T10:15:00Z', end: '2026-11-23T11:15:00Z',
    attendees: 1, title: 'Interview prep', bookedFor: people.sam, bookedBy: people.sam, createdAt: '2026-11-20T16:00:00Z',
  }),
  /** 819: Hampstead, Wed 25/11/2026 09:00–10:00, Sam Okafor's 1:1 (upcoming). */
  oneToOne: booking({
    id: '00000000-0000-4000-8000-400000000819', resource: hampstead, start: '2026-11-25T09:00:00Z', end: '2026-11-25T10:00:00Z',
    attendees: 2, title: '1:1', bookedFor: people.sam, bookedBy: people.sam, createdAt: '2026-11-23T09:13:00Z',
  }),
  /** 774: Kew, Fri 20/11/2026 17:30–18:30, Sam Okafor's Interview (past). */
  kewInterview: booking({
    id: '00000000-0000-4000-8000-400000000774', resource: resources.kew, start: '2026-11-20T17:30:00Z', end: '2026-11-20T18:30:00Z',
    attendees: 5, title: 'Interview', bookedFor: people.sam, bookedBy: people.sam, createdAt: '2026-11-14T17:30:00Z',
  }),
  /** 740: Focus Pod 1, Wed 18/11/2026 09:15–11:15, cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online. */
  cancelledRetro: booking({
    id: '00000000-0000-4000-8000-400000000740', resource: focusPod1, start: '2026-11-18T09:15:00Z', end: '2026-11-18T11:15:00Z',
    attendees: 2, title: 'Retrospective', bookedFor: people.sam, bookedBy: people.sam, createdAt: '2026-11-13T09:15:00Z',
    cancelled: { at: '2026-11-17T23:15:00Z', by: people.sam, reason: 'Meeting moved online' },
  }),
};

/** A Thames booking for Sam Okafor, Tue 24/11/2026 14:00–15:00, Team workshop for 6 (clash-409's request), as the
 * API's 201 would return it; `resource` and the slot can be swapped for an alternative's. */
export const newBooking = (resource: SeedResource, start: string, end: string) => booking({
  id: '00000000-0000-4000-8000-4000000f4001', resource, start, end, attendees: 6, title: 'Team workshop',
  bookedFor: people.sam, bookedBy: people.sam, createdAt: '2026-11-23T10:00:00Z',
});

export const page = <T>(items: T[], totalCount = items.length) => ({ items, page: 1, pageSize: 25, totalCount });

// --- variant words (api-contract C2.8, first sentence) -------------------------------------------------------------

const alternative = (kind: 'SameResourceOtherTime' | 'OtherResourceSameTime', r: SeedResource, start: string, end: string) =>
  ({ kind, resourceId: r.id, resourceName: r.name, start, end, seats: r.seats });

/** variant clash-409: Thames, Tue 24/11/2026 14:00–15:00 is taken; three other times on Thames, and Kew. */
export const clash409 = {
  type: '/problems/book-1', title: 'Resource already booked', status: 409,
  detail: 'Thames is booked 14:00–15:00 on 24/11/2026 (including a 0 min buffer). Pick another time or another room.',
  instance: '/api/bookings', ruleId: 'BOOK-1', traceId: '00-design-fixture',
  conflict: { start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z' },
  alternatives: [
    alternative('SameResourceOtherTime', resources.thames, '2026-11-24T13:00:00Z', '2026-11-24T14:00:00Z'),
    alternative('SameResourceOtherTime', resources.thames, '2026-11-24T15:00:00Z', '2026-11-24T16:00:00Z'),
    alternative('SameResourceOtherTime', resources.thames, '2026-11-24T12:45:00Z', '2026-11-24T13:45:00Z'),
    alternative('OtherResourceSameTime', resources.kew, '2026-11-24T14:00:00Z', '2026-11-24T15:00:00Z'),
  ],
};

/** variant block-res5: blocking Board Room Tue 24/11/2026 08:00–19:00 clashes with Priya Shah's Supplier meeting. */
export const blockClash409 = {
  type: '/problems/book-1', title: 'Bookings clash with the block', status: 409,
  detail: "1 booking on Board Room clashes with this block. Cancel it with the block's reason, or pick another period.",
  instance: `/api/resources/${ids.boardRoom}/blocks`, ruleId: 'BOOK-1', traceId: '00-design-fixture',
  clashingBookings: [bookings.boardRoomSupplier],
};

/** variant already-cancelled-409: booking 820 cancelled a second time. */
export const alreadyCancelled409 = {
  type: '/problems/book-4', title: 'Booking already cancelled', status: 409,
  detail: 'This booking was already cancelled, so nothing changed.',
  instance: `/api/bookings/${bookings.boardMeeting.id}/cancellation`, ruleId: 'BOOK-4', traceId: '00-design-fixture',
};

/** variant field-400: the start off the quarter hour, the end before it. */
export const fields400 = {
  type: 'https://tools.ietf.org/html/rfc9110#section-15.5.1', title: 'One or more fields are invalid.', status: 400,
  instance: '/api/bookings', traceId: '00-design-fixture',
  errors: {
    '$.start': ['Times are on the quarter hour, e.g. 14:15'],
    '$.end': ['End must be after the start. Pick an end after 14:10.'],
  },
};

/** A failed read: a 500 with api-contract C2.7's generic title. */
export const serverError = (traceId: string) => ({ type: '/problems/server-error', title: 'Something went wrong', status: 500, traceId });

// --- UNPINNED: api-contract C2.8 has no row for these yet (the red receipt asks for them) -------------------------

const oneViolation = (ruleId: string, detail: string, instance: string) => ({
  type: `/problems/${ruleId.toLowerCase()}`, title: 'Rule not met', status: 422, detail, instance, ruleId,
  violations: [{ ruleId, detail }], traceId: `00-unpinned-${ruleId.toLowerCase()}-422`,
});

export const UNPINNED = {
  /** 422 BOOK-2: a start before now (the design now, Mon 23/11/2026 10:00). */
  startInPast: oneViolation('BOOK-2', 'The start, 23/11/2026 09:00, is in the past. Pick a start from 23/11/2026 10:00 on.', '/api/bookings'),
  /** 422 BOOK-2 on a block: the end before the start. */
  blockEndsFirst: oneViolation('BOOK-2', 'The end, 24/11/2026 08:00, is before the start, 24/11/2026 19:00. Pick an end after the start.',
    `/api/resources/${ids.boardRoom}/blocks`),
  /** 422 BOOK-4: an admin cancelling another user's booking with no reason. */
  cancelNeedsReason: oneViolation('BOOK-4', "You are cancelling Ben Carter's booking, so a reason is needed. Give a reason for the cancellation.",
    `/api/bookings/${bookings.thamesSupplier.id}/cancellation`),
  /** 422 RES-2: booking a retired resource. */
  resourceRetired: oneViolation('RES-2', 'Thames is retired, so it can’t be booked. Pick another room.', '/api/bookings'),
  /** 403 BOOK-4: a member reading another user's booking (the screen shows its own signed line instead). */
  notYours: {
    type: '/problems/book-4', title: 'Not allowed', status: 403,
    detail: 'This booking belongs to another user. Open one of your own bookings.',
    instance: `/api/bookings/${bookings.boardMeeting.id}`, ruleId: 'BOOK-4', traceId: '00-unpinned-book-4-403',
  },
};
