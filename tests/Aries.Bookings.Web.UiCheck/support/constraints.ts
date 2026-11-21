import { Locator, Page, Response, expect } from '@playwright/test';
import { apiBookingOf, seedBooking } from './bookings';
import { apiResource, resource, seed, user, variant } from './fixture';
import { tooLongInPreview } from './pinned-problems';

// F5's way through the seeded app: the rules (CON-1..11), the catering menu (RES-4), booking for someone else
// (BOOK-10) and a booking that waits for approval (CON-9). Every value is seed.json's or a fixture variant's
// (docs/design/fixture). The rule words on screen are compared with what the API sent (CON-10: the screen shows the
// API's `RuleText[]` and no words of its own), read from the response the page itself received.

export const poolCar2 = resource('pool-car-2');
export const hampstead = resource('hampstead');
export const focusPod1 = resource('focus-pod-1');
export const jordan = user('jordan-lee');

/** The seven active seed users, in seed order (Lucy Evans is inactive, so never offered for Book for). */
export const activeUsers = seed.users.filter((u) => u.isActive);

// --- the fixture variants: their requests and rows. A problem a reach answers with is api-contract C2.8's row
// (support/pinned-problems.ts, commit c4004e0), not the variant's own words where C2.8 names a known difference. ----

interface Violation { ruleId: string; detail: string }
interface BookingVariant { request: Record<string, unknown>; problem: Record<string, unknown> & { violations: Violation[] } }

/** Thames, Wed 25/11/2026 16:00–21:00 for 6, "Offsite prep": CON-1 and CON-4 (book · out-of-hours). */
export const twoRulesVariant = variant<BookingVariant>('violations-422');
/** Pool Car 2, Tue 24/11/2026 09:00–13:00 for 2, "Client visit": CON-6 (book · violation). */
export const carVariant = variant<BookingVariant>('car-422');
/** Kew, Mon 23/11/2026 18:00–01:00 for 9 with Sandwich platter for 9: five violations (book · overflow). */
export const overflowVariant = variant<BookingVariant>('overflow');
/** Max 4 h to 2 h for every room: 822, 826 and 831 would break (admin-resource · preview). */
export const previewVariant = variant<{ response: { brokenBookings: { bookingId: string; violations: Violation[] }[] } }>('preview-con11');
/** Fruit bowl retired. */
export const cateringRetireVariant = variant<{ itemId: string; response: { id: string; name: string; description: string; isRetired: boolean } }>('catering-retire');

// --- api-contract C9 shapes of seed rows ------------------------------------------------------------------------------

interface SeedCateringItem { id: string; name: string; description: string; isRetired: boolean }
const seedMenu = (seed as unknown as { cateringItems: SeedCateringItem[] }).cateringItems;

/** `CateringItem` = `{id, name, description, retired}` (amendment AC). */
export const apiCateringItem = (i: SeedCateringItem) => ({ id: i.id, name: i.name, description: i.description, retired: i.isRetired });
export const menu = seedMenu.map(apiCateringItem);
export const cateringItem = (name: string) => {
  const item = menu.find((i) => i.name === name);
  if (!item) throw new Error(`seed.json has no catering item ${name}`);
  return item;
};

/** preview-con11's three rows (Max 4 h to 2 h for every room) in api-contract C2.8's CON-1 words with the proposed
 * values, each naming its own resource: the fixture's "N h booked; rooms would allow at most 2 h." is the known
 * difference C2.8 names. The booking's hours are literals per seed row. */
const PREVIEW_WORDS: Record<string, string> = {
  '00000000-0000-4000-8000-400000000822': tooLongInPreview('3.5', 'Board Room', 2),
  '00000000-0000-4000-8000-400000000826': tooLongInPreview('3', 'Board Room', 2),
  '00000000-0000-4000-8000-400000000831': tooLongInPreview('4', 'Thames', 2),
};

/** preview-con11's rows as the API sends them for POST /api/resource-types/Room/constraint-previews: `{booking,
 * violations}` with each booking in C9's shape and each violation in C2.8's words. */
export const previewRows = () => ({
  brokenBookings: previewVariant.response.brokenBookings.map((row) => {
    const detail = PREVIEW_WORDS[row.bookingId];
    if (!detail) throw new Error(`no C2.8 words for preview row ${row.bookingId}`);
    return { booking: apiBookingOf(seedBooking(row.bookingId)), violations: row.violations.map((v) => ({ ruleId: v.ruleId, detail })) };
  }),
});

/** A Board Room booking for Sam Okafor, Tue 24/11/2026 10:00–11:00 for 2, as the API's 201 returns it while it waits
 * for an admin (Board Room needs an admin's approval, seed constraint 012, CON-9). */
export function pendingBoardRoom(title: string) {
  const sam = user('sam-okafor');
  const boardRoom = apiResource(resource('board-room'));
  return {
    ...apiBookingOf(seedBooking('00000000-0000-4000-8000-400000000821')),
    id: '00000000-0000-4000-8000-4000000f5101', status: 'Pending',
    resource: { id: boardRoom.id, name: boardRoom.name, type: boardRoom.type, seats: boardRoom.seats, plate: null },
    start: '2026-11-24T10:00:00Z', end: '2026-11-24T11:00:00Z', attendees: 2, title, catering: null,
    bookedFor: { id: sam.id, name: sam.name }, bookedBy: { id: sam.id, name: sam.name }, createdAt: seed.now,
  };
}

// --- reading the screen ------------------------------------------------------------------------------------------------

export const region = (page: Page, id: string) => page.locator(`[data-region="${id}"]`);
export const rulesPanel = (page: Page) => region(page, 'rules-panel');
export const catering = (page: Page) => region(page, 'catering');
export const bookFor = (page: Page) => region(page, 'book-for');
export const violationList = (page: Page) => region(page, 'violation-list');
export const errorSummary = (page: Page) => region(page, 'error-summary');
export const constraints = (page: Page) => region(page, 'constraints');
export const constraintPreview = (page: Page) => region(page, 'constraint-preview');
export const cateringItems = (page: Page) => region(page, 'catering-items');

/** How long a test waits for a read the screen must send (a screen that never sends it fails here, not at the test's
 * own timeout). */
export const READ_WAIT = { timeout: 10_000 };

/** The next response to a GET of `path` the page receives. Start waiting before the step that sends it. */
export const readResponse = (page: Page, path: string): Promise<Response> =>
  page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === path, READ_WAIT);

/** The next response to GET /api/resources/{id}/rules the page receives. Start waiting before the step that sends it. */
export const rulesResponse = (page: Page, resourceId: string): Promise<Response> => readResponse(page, `/api/resources/${resourceId}/rules`);

/** The next response to GET /api/resource-types/{type}/rules the page receives (CON-10, the type defaults in words;
 * api-contract C8.5, F5 David 2026-11-20). Start waiting before the step that sends it. */
export const typeRulesResponse = (page: Page, type: 'Room' | 'Car'): Promise<Response> => readResponse(page, `/api/resource-types/${type}/rules`);

/** The rules panel's items as a person reads them, whitespace-normalised. */
export async function itemsOf(list: Locator): Promise<string[]> {
  return (await list.locator('li').allInnerTexts()).map((t) => t.replace(/\s+/g, ' ').trim());
}

/** Each rule the API sent, as the panel must show it: its words, then its rule ID. */
export const ruleLines = (rules: { ruleId: string; text: string }[]) => rules.map((r) => `${r.text} ${r.ruleId}`);

/** Each violation of a 422, as the summary and the violation list show it: its detail, then its rule ID. */
export const violationLines = (problem: { violations: Violation[] }) => problem.violations.map((v) => `${v.detail} ${v.ruleId}`);

/** Chooses a catering item and headcount in the book screen's catering add-on. */
export async function chooseCatering(page: Page, item: string, headcount: number) {
  await expect(catering(page), 'the catering add-on').toBeVisible();
  await catering(page).getByLabel('Item', { exact: true }).selectOption({ label: item });
  await catering(page).getByLabel('Headcount', { exact: true }).fill(String(headcount));
}
