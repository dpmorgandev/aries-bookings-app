import { Locator, Page, Request, expect } from '@playwright/test';
import { SeedBooking, apiBooking, resource, seed, user, variant } from './fixture';

// F4's way through the seeded app (find → book → my bookings → booking; the admin's block), and api-contract C9
// shapes of seed rows for the states the seeded app can't show without changing the shared database. Every value
// is seed.json's or a fixture variant's (docs/design/fixture). The screens are reached as a person reaches them:
// find's form, its Book link, the booking's own link; no screen URL is typed in except the ones the signed pages
// link to (/find, /bookings, /bookings/{id}, /admin/resources/{id}).

export const boardRoom = resource('board-room');
export const thames = resource('thames');
export const kew = resource('kew');
export const focusPod2 = resource('focus-pod-2');
export const sam = user('sam-okafor');
export const priya = user('priya-shah');

export const seedBooking = (id: string): SeedBooking => {
  const row = seed.bookings.find((b) => b.id === id);
  if (!row) throw new Error(`seed.json has no booking ${id}`);
  return row;
};

/** Seed 820: Board Room, Thu 03/12/2026 10:00–12:00, for Jordan Lee, booked by Priya Shah, Sandwich platter for 10. */
export const BOARD_MEETING = '00000000-0000-4000-8000-400000000820';
/** Seed 828: Thames, Wed 25/11/2026 15:00–17:00, Ben Carter's Supplier meeting for 6. */
export const BEN_SUPPLIER = '00000000-0000-4000-8000-400000000828';
/** Seed 833: Board Room, Wed 02/12/2026 14:00–15:00, Ben Carter's Client call. */
export const BEN_CLIENT_CALL = '00000000-0000-4000-8000-400000000833';

interface SeedCatering { cateringItemId: string; itemName: string; headcount: number; notes: string | null; status: string }

/** fixture.ts apiBooking (api-contract C9 `Booking`) of a seed row, with its catering line (amendment AC) and
 * `overrides` on top. */
export function apiBookingOf(b: SeedBooking, overrides: Record<string, unknown> = {}) {
  const catering = (Array.isArray(b.catering) ? (b.catering as SeedCatering[]) : [])[0];
  return {
    ...apiBooking(b),
    catering: catering ? { itemId: catering.cateringItemId, itemName: catering.itemName, headcount: catering.headcount, notes: catering.notes, status: catering.status } : null,
    ...overrides,
  };
}

// --- the fixture variants' problem bodies (api-contract C2.8: a variant's words are the API's) --------------------

interface Variant<P> { request: Record<string, unknown>; problem: P }
export const clashVariant = variant<Variant<{ detail: string }>>('clash-409');
export const fieldsVariant = variant<Variant<Record<string, unknown>>>('field-400');
export const alreadyCancelledVariant = variant<{ bookingId: string; problem: Record<string, unknown> }>('already-cancelled-409');
export const blockVariant = variant<{ request: { reason: string } }>('block-res5');

// --- form filling ---------------------------------------------------------------------------------------------------

/** Types into a kit date or time field as a person does, then leaves it. */
export async function typeInto(field: Locator, value: string) {
  await field.fill(value);
  await field.press('Escape');
  await field.blur();
}

const searchForm = (page: Page) => page.locator('[data-region="search-form"]');
export const results = (page: Page) => page.locator('[data-region="results"]');

export interface Search { type?: 'Room' | 'Car'; date: string; start: string; end: string; people: number; features?: string[] }

/** The signed find ready state's search: Room, Tue 24/11/2026 14:00–15:00, 6 people, Screen (Kew is the only room). */
export const READY_SEARCH: Search = { date: '24/11/2026', start: '14:00', end: '15:00', people: 6, features: ['Screen'] };
/** The same an hour later, when Thames is free too (seed 817 ends at 15:00). */
export const THAMES_FREE_SEARCH: Search = { ...READY_SEARCH, start: '15:00', end: '16:00' };

/** Fills find's search form and presses its Find button (it does not wait for the results). */
export async function fillSearch(page: Page, search: Search) {
  const form = searchForm(page);
  await expect(form, 'the search form').toBeVisible();
  await form.getByLabel('Type', { exact: true }).selectOption(search.type ?? 'Room');
  await typeInto(form.getByLabel('Date', { exact: true }), search.date);
  await typeInto(form.getByLabel('Start', { exact: true }), search.start);
  await typeInto(form.getByLabel('End', { exact: true }), search.end);
  await form.getByLabel('People', { exact: true }).fill(String(search.people));
  for (const feature of ['Screen', 'VideoConference', 'Whiteboard']) {
    await form.locator(`input[type="checkbox"][value="${feature}"]`).setChecked((search.features ?? []).includes(feature));
  }
  await form.getByRole('button', { name: /^Find / }).click();
}

/** Opens find (already signed in) and searches. */
export async function openFind(page: Page, search: Search) {
  await page.goto('/find');
  await fillSearch(page, search);
}

/** The Book link of one result card. */
export const bookLink = (page: Page, name: string) => results(page).getByRole('link', { name: new RegExp(`^Book ${name}\\b`) });

export const bookingForm = (page: Page) => page.locator('[data-region="booking-form"]');
export const bookButton = (page: Page, name: string) => bookingForm(page).getByRole('button', { name: new RegExp(`^(Book ${name}|Booking…)$`) });

/** From find's results, the book screen for `name`, ready (its Book button is there and enabled). */
export async function openBookFromResults(page: Page, name: string) {
  await bookLink(page, name).click();
  await expect(bookingForm(page).getByLabel('Title', { exact: true }), `the book form for ${name}`).toBeVisible();
  await expect(bookButton(page, name)).toBeEnabled();
}

/** Sets the book form's (or the change form's) date and times. */
export async function setSlot(form: Locator, slot: { date?: string; start?: string; end?: string }) {
  if (slot.date) await typeInto(form.getByLabel('Date', { exact: true }), slot.date);
  if (slot.start) await typeInto(form.getByLabel('Start', { exact: true }), slot.start);
  if (slot.end) await typeInto(form.getByLabel('End', { exact: true }), slot.end);
}

/** Every request of `method` to `path` the page sends from now on. */
export function requestsTo(page: Page, method: string, path: string | RegExp): Request[] {
  const sent: Request[] = [];
  page.on('request', (r) => {
    const p = new URL(r.url()).pathname;
    if (r.method() === method && (typeof path === 'string' ? p === path : path.test(p))) sent.push(r);
  });
  return sent;
}

/** A JSON body with its instants in one spelling (`…T14:00:00Z` and `…T14:00:00.000Z` are one instant). */
export function bodyOf(request: Request): Record<string, unknown> {
  const body = JSON.parse(request.postData() ?? 'null') as Record<string, unknown>;
  const out: Record<string, unknown> = {};
  for (const [k, v] of Object.entries(body ?? {})) out[k] = typeof v === 'string' && /^\d{4}-\d{2}-\d{2}T/.test(v) ? new Date(v).toISOString() : v;
  return out;
}

/** Reads `path` from the real API with the page's own session (the token the app stored), as a check of what the
 * server holds; nothing on screen is taken from it. */
export async function apiGet(page: Page, path: string): Promise<{ status: number; body: Record<string, unknown> }> {
  return page.evaluate(async (p) => {
    const stored = sessionStorage.getItem('aries.session');
    const token = stored ? (JSON.parse(stored) as { accessToken?: string }).accessToken : undefined;
    if (!token) throw new Error('no stored session to read the API with');
    const response = await fetch(p, { headers: { Authorization: `Bearer ${token}`, 'X-Client': 'web' } });
    return { status: response.status, body: (await response.json()) as Record<string, unknown> };
  }, path);
}
