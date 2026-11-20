// F5 web test data: seed.json rows (docs/design/fixture/seed.json) and the F5 fixture variants as api-contract C8.3,
// C8.5, C8.6 and C9 shapes. Test data only: no app code imports this.
//
// Rule words (CON-10) are derived.json's `rules`, in the API's `text` form (screens C4), the same words the red API
// tests pin for the seed's type defaults (tests/Aries.Bookings.Api.Tests/Constraints/RulesAndPreviewEndpointTests.cs).
// Problem words: the 422s below are fixture variants violations-422, car-422 and preview-con11, word for word.
// api-contract C2.8 binds the API to a variant's words ("Where a signed screen state or a fixture variant shows a
// problem's title or detail, the API sends those words exactly"), but its table has no CON-* row yet, so they are
// kept here and not in pinned-problems.ts (whose rows follow C2.8's table); the tester's receipt asks for the rows.

import { booking, ids, people, resources } from './f4-bookings';

export const DESIGN_NOW = '2026-11-23T10:00:00Z';

const more = {
  tom: '00000000-0000-4000-8000-100000000005',
  aisha: '00000000-0000-4000-8000-100000000006',
  poolCar2: '00000000-0000-4000-8000-200000000008',
} as const;

// --- users (api-contract C9 `User`), the seven active seed users in seed order ----------------------------------

const user = (id: string, name: string, email: string, role: 'Admin' | 'Member', isDriver: boolean) => ({ id, name, email, role, isDriver, active: true });

export const users = {
  priya: user(ids.priya, 'Priya Shah', 'priya.shah@example.com', 'Admin', false),
  sam: user(ids.sam, 'Sam Okafor', 'sam.okafor@example.com', 'Member', true),
  maya: user(ids.maya, 'Maya Chen', 'maya.chen@example.com', 'Member', true),
  jordan: user(ids.jordan, 'Jordan Lee', 'jordan.lee@example.com', 'Member', false),
  tom: user(more.tom, 'Tom Hughes', 'tom.hughes@example.com', 'Member', false),
  aisha: user(more.aisha, 'Aisha Rahman', 'aisha.rahman@example.com', 'Member', false),
  ben: user(ids.ben, 'Ben Carter', 'ben.carter@example.com', 'Member', false),
};
export const activeUsers = [users.priya, users.sam, users.maya, users.jordan, users.tom, users.aisha, users.ben];

/** A session (api-contract C9 `Session`) for a seed user, live for the design day. */
export const sessionOf = (u: (typeof users)[keyof typeof users]) => ({ accessToken: `token-of-${u.id}`, expiresAt: '2026-11-23T18:00:00Z', user: u });

// --- CON-10 words (derived.json rules) ------------------------------------------------------------------------------

const rule = (ruleId: string, text: string) => ({ ruleId, text });

export const rules = {
  thames: [
    rule('CON-1', 'Max 4 h'), rule('CON-2', 'Catering: order 24 h ahead'), rule('CON-3', 'Book up to 60 days ahead'),
    rule('CON-4', 'Mon–Fri 08:00–19:00'), rule('CON-5', 'Up to 8 people'),
  ],
  kew: [
    rule('CON-1', 'Max 4 h'), rule('CON-2', 'Catering: order 24 h ahead'), rule('CON-3', 'Book up to 60 days ahead'),
    rule('CON-4', 'Mon–Fri 08:00–19:00'), rule('CON-5', 'Up to 6 people'),
  ],
  boardRoom: [
    rule('CON-1', 'Max 4 h'), rule('CON-2', 'Catering: order 24 h ahead'), rule('CON-3', 'Book up to 60 days ahead'),
    rule('CON-4', 'Mon–Fri 08:00–19:00'), rule('CON-5', 'Up to 12 people'), rule('CON-9', 'Needs an admin’s approval'),
  ],
};

// --- RES-4 catering menu (api-contract C9 `CateringItem`), the seed's five in seed order -------------------------

const item = (n: number, name: string) => ({ id: `00000000-0000-4000-8000-30000000000${n}`, name, description: name, retired: false });

export const cateringItems = {
  coffee: item(1, 'Coffee and tea'),
  pastries: item(2, 'Breakfast pastries'),
  sandwiches: item(3, 'Sandwich platter'),
  fruit: item(4, 'Fruit bowl'),
  vegan: item(5, 'Vegan lunch box'),
};
export const menu = [cateringItems.coffee, cateringItems.pastries, cateringItems.sandwiches, cateringItems.fruit, cateringItems.vegan];

/** Variant catering-retire: Fruit bowl, retired. */
export const fruitBowlRetired = { ...cateringItems.fruit, retired: true };

// --- ConstraintSets (api-contract C8.5; data-model's fields), from seed.json `constraints` ----------------------

export const NO_RULES = {
  maxDurationMinutes: null, minNoticeMinutes: null, horizonDays: null, availabilityWindow: null, whoMayBook: null,
  bufferMinutes: null, quota: null, requiresApproval: false,
};

/** The Room type's defaults: 4 h, 60 days, Mon–Fri 08:00–19:00 (seed constraints 001–003). */
export const roomDefaults = {
  ...NO_RULES, maxDurationMinutes: 240, horizonDays: 60, availabilityWindow: { days: [1, 2, 3, 4, 5], opens: '08:00', closes: '19:00' },
};

/** Board Room's own set: it needs an admin's approval (seed constraint 012, CON-9), nothing else of its own. */
export const boardRoomOwn = { ...NO_RULES, requiresApproval: true };

// --- bookings ------------------------------------------------------------------------------------------------------

const boardRoom = { id: ids.boardRoom, name: 'Board Room', type: 'Room', seats: 12, plate: null };

/** Seed 822: Board Room, Fri 27/11/2026 09:00–12:30, Tom Hughes's Quarterly planning for 11. */
export const quarterlyPlanning = booking({
  id: '00000000-0000-4000-8000-400000000822', resource: boardRoom, start: '2026-11-27T09:00:00Z', end: '2026-11-27T12:30:00Z',
  attendees: 11, title: 'Quarterly planning and cross-team dependency review with the London, Manchester and Edinburgh delivery leads',
  bookedFor: { id: more.tom, name: 'Tom Hughes' }, bookedBy: { id: more.tom, name: 'Tom Hughes' }, createdAt: '2026-11-19T15:00:00Z',
});

/** Variant preview-con11's Board Room rows: Max 4 h to 2 h breaks 822 and 826 (its third row, 831, is Thames's). */
export const previewOfTwoHours = {
  brokenBookings: [
    { booking: quarterlyPlanning, violations: [{ ruleId: 'CON-1', detail: '3.5 h booked; rooms would allow at most 2 h.' }] },
    { booking: { ...booking({
      id: '00000000-0000-4000-8000-400000000826', resource: boardRoom, start: '2026-11-24T13:00:00Z', end: '2026-11-24T16:00:00Z',
      attendees: 3, title: 'Supplier meeting', bookedFor: people.priya, bookedBy: people.priya, createdAt: '2026-11-22T10:00:00Z',
    }) }, violations: [{ ruleId: 'CON-1', detail: '3 h booked; rooms would allow at most 2 h.' }] },
  ],
};

/** A Board Room booking for Sam Okafor, Tue 24/11/2026 10:00–11:00 for 2, as the API's 201 returns it while it waits
 * for an admin (CON-9, the signed pending state). */
export const pendingBoardRoom = {
  ...booking({
    id: '00000000-0000-4000-8000-4000000f5001', resource: boardRoom, start: '2026-11-24T10:00:00Z', end: '2026-11-24T11:00:00Z',
    attendees: 2, title: 'Team workshop', bookedFor: people.sam, bookedBy: people.sam, createdAt: DESIGN_NOW,
  }),
  status: 'Pending',
};

/** A Thames booking, Tue 24/11/2026 14:00–15:00 for 6, as the 201 returns it with a catering order. */
export const cateredThames = booking({
  id: '00000000-0000-4000-8000-4000000f5002', resource: resources.thames, start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z',
  attendees: 6, title: 'Team workshop', bookedFor: people.sam, bookedBy: people.sam, createdAt: DESIGN_NOW,
  catering: { itemId: cateringItems.sandwiches.id, itemName: 'Sandwich platter', headcount: 6, notes: null, status: 'Active' },
});

/** The same Thames booking made by Priya Shah for Jordan Lee (BOOK-10). */
export const thamesForJordan = booking({
  id: '00000000-0000-4000-8000-4000000f5003', resource: resources.thames, start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z',
  attendees: 6, title: 'Team workshop', bookedFor: people.jordan, bookedBy: people.priya, createdAt: DESIGN_NOW,
});

// --- 422 bodies (fixture variants; see the note at the top) -------------------------------------------------------

/** Variant violations-422: Thames, Wed 25/11/2026 16:00–21:00, 5 h and past 19:00, refused for CON-1 and CON-4. */
export const twoRulesBroken = {
  type: '/problems/con-1', title: 'Booking too long', status: 422, detail: '2 rules failed.', instance: '/api/bookings',
  ruleId: 'CON-1', traceId: '00-design-fixture',
  violations: [
    { ruleId: 'CON-1', detail: '5 h asked; Thames allows at most 4 h. Shorten the booking or pick another room.' },
    { ruleId: 'CON-4', detail: 'Thames can be booked Mon–Fri 08:00–19:00; 16:00–21:00 ends outside it. Move it inside those hours.' },
  ],
};

/** Variant car-422: Pool Car 2 for Jordan Lee, who is not a driver (CON-6). */
export const driversOnly = {
  type: '/problems/con-6', title: 'Drivers only', status: 422, detail: '1 rule failed.', instance: '/api/bookings',
  ruleId: 'CON-6', traceId: '00-design-fixture',
  violations: [
    { ruleId: 'CON-6', detail: 'Pool Car 2 can be booked by drivers only, and Jordan Lee is not marked as a driver. Ask an admin to mark you as a driver, or book a room.' },
  ],
};

export const poolCar2 = {
  id: more.poolCar2, name: 'Pool Car 2', type: 'Car', location: 'London office', description: '5 seats', seats: 5, features: null,
  plate: 'AR24 BKB', retired: false,
};
