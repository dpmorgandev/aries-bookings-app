// F5 web test data: seed.json rows (docs/design/fixture/seed.json) and the F5 fixture variants as api-contract C8.3,
// C8.5, C8.6 and C9 shapes. Test data only: no app code imports this.
//
// Rule words (CON-10) are derived.json's `rules`, in the API's `text` form (screens C4), the same words the red API
// tests pin for the seed's type defaults (tests/Aries.Bookings.Api.Tests/Constraints/RulesAndPreviewEndpointTests.cs).
// Problem words: every F5 problem a web spec mocks is api-contract C2.8's row (commit c4004e0), word for word, and
// lives in pinned-problems.ts with the earlier rows; the two 422s re-exported below are those rows. The CON-11 preview
// rows carry C2.8's CON-1 detail with the proposed values (C2.8 "CON-11 preview violations"), so fixture
// preview-con11's "3.5 h booked; rooms would allow at most 2 h." is a known difference, as C2.8 names it.

import { booking, ids, people, resources } from './f4-bookings';
import { PINNED_PROBLEMS } from './pinned-problems';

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

/** C2.8's CON-1 detail of a preview row: the booking's own length, its resource, and the proposed most (CON-11). The
 * placeholder {asked} is filled as the booking's hours; C2.8 pins no form for a half hour, so 822's 3.5 h is written
 * "3.5" (the receipt asks). */
const tooLongFor = (asked: string, resource: string, most: number) =>
  `${asked} h asked; ${resource} allows at most ${most} h. Shorten the booking or pick another room.`;

/** Seed 826: Board Room, Tue 24/11/2026 13:00–16:00, Priya Shah's Supplier meeting for 3. */
export const supplierMeeting = booking({
  id: '00000000-0000-4000-8000-400000000826', resource: boardRoom, start: '2026-11-24T13:00:00Z', end: '2026-11-24T16:00:00Z',
  attendees: 3, title: 'Supplier meeting', bookedFor: people.priya, bookedBy: people.priya, createdAt: '2026-11-22T10:00:00Z',
});

/** Seed 831: Thames, Mon 30/11/2026 10:00–14:00, Aisha Rahman's Client call for 7. */
export const thamesClientCall = booking({
  id: '00000000-0000-4000-8000-400000000831', resource: resources.thames, start: '2026-11-30T10:00:00Z', end: '2026-11-30T14:00:00Z',
  attendees: 7, title: 'Client call', bookedFor: { id: more.aisha, name: 'Aisha Rahman' }, bookedBy: { id: more.aisha, name: 'Aisha Rahman' },
  createdAt: '2026-11-18T10:00:00Z',
});

/** `POST /api/resources/{Board Room}/constraint-previews` with Max 2 h: variant preview-con11's Board Room rows (822,
 * 826; its third row, 831, is Thames's), in C2.8's words. */
export const previewOfTwoHours = {
  brokenBookings: [
    { booking: quarterlyPlanning, violations: [{ ruleId: 'CON-1', detail: tooLongFor('3.5', 'Board Room', 2) }] },
    { booking: supplierMeeting, violations: [{ ruleId: 'CON-1', detail: tooLongFor('3', 'Board Room', 2) }] },
  ],
};

/** `POST /api/resource-types/Room/constraint-previews` with the Room defaults at Max 2 h (api-contract C8.5, F5
 * David 2026-11-20): variant preview-con11's three rows, every room that takes the Room default (822, 826, 831), in
 * C2.8's words, each naming its own resource. */
export const previewOfTwoHoursForEveryRoom = {
  brokenBookings: [
    ...previewOfTwoHours.brokenBookings,
    { booking: thamesClientCall, violations: [{ ruleId: 'CON-1', detail: tooLongFor('4', 'Thames', 2) }] },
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

// --- 422 bodies: api-contract C2.8's rows (pinned-problems.ts) -----------------------------------------------------

/** Variant violations-422: Thames, Wed 25/11/2026 16:00–21:00, 5 h and past 19:00, refused for CON-1 and CON-4. */
export const twoRulesBroken = PINNED_PROBLEMS.twoRulesBroken;

/** Variant car-422: Pool Car 2 for Jordan Lee, who is not a driver (CON-6); one violation, its own top-level detail. */
export const driversOnly = PINNED_PROBLEMS.driversOnly;

export const poolCar2 = {
  id: more.poolCar2, name: 'Pool Car 2', type: 'Car', location: 'London office', description: '5 seats', seats: 5, features: null,
  plate: 'AR24 BKB', retired: false,
};
