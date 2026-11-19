import { Page, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, signedInAs } from '../support/app';
import {
  READY_SEARCH, THAMES_FREE_SEARCH, apiBookingOf, bodyOf, bookButton, bookingForm, clashVariant, fieldsVariant, kew, openBookFromResults,
  openFind, requestsTo, sam, seedBooking, setSlot, thames,
} from '../support/bookings';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/book, F4 regions: booking-form, clash-panel, success (BOOK-1, BOOK-2, BOOK-9, UX-1, UX-2). The
// book screen is reached as a member reaches it: find (Room, Tue 24/11/2026, 6 people, Screen), then a result's Book
// link. Thames is offered at 15:00–16:00; its form is then moved to 14:00–15:00, the seed's taken slot (variant
// clash-409, seed 817), so the clash is the real API's 409, which writes nothing. Busy holds the POST at this worker's
// sink (bug1); success answers it with the 201 the API would give, so the shared database keeps Kew free at 14:00.
// States taken: ready, loading, busy, clash, success, invalid (BOOK-2: the 400 of variant field-400). Left to later
// nodes: error (its signed words are the rules read failing, CON-10, F5), violation and out-of-hours (CON rules,
// BOOK-3, F5), nudge (UTIL-4, F6), pending (CON-9), overflow (five violations, F5).
const SCREEN = 'book';
const title = String(clashVariant.request['title']);

async function openThames(page: Page) {
  await preparePage(page);
  await signedInAs(page, 'Member');
  await openFind(page, THAMES_FREE_SEARCH);
  await openBookFromResults(page, thames.name);
}

async function moveToTheTakenSlot(page: Page) {
  await setSlot(bookingForm(page), { date: '24/11/2026', start: '14:00', end: '15:00' });
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
}

const clashPanel = (page: Page) => page.locator('[data-region="clash-panel"]');

const states: Record<string, Reach> = {
  ready: openThames,

  loading: async (page) => {
    await preparePage(page);
    await signedInAs(page, 'Member');
    await openFind(page, THAMES_FREE_SEARCH);
    const read = await hold(page, (url, request) => request.method() === 'GET'
      && (url.pathname === `/api/resources/${thames.id}` || url.pathname === '/api/resources'));
    await page.locator('[data-region="results"]').getByRole('link', { name: /^Book Thames\b/ }).click();
    await read.sent;
  },

  busy: async (page) => {
    await openThames(page);
    await moveToTheTakenSlot(page);
    const booking = await hold(page, api('POST', '/api/bookings'));
    await bookButton(page, thames.name).click();
    await booking.sent;
  },

  clash: async (page) => {
    await openThames(page);
    await moveToTheTakenSlot(page);
    await bookButton(page, thames.name).click();
    await expect(clashPanel(page).locator('[data-comp^="clash-panel"]')).toBeVisible();
  },

  success: async (page) => {
    await preparePage(page);
    await signedInAs(page, 'Member');
    await openFind(page, READY_SEARCH);
    await openBookFromResults(page, kew.name);
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
    const made = apiBookingOf({ ...seedBooking('00000000-0000-4000-8000-400000000817') }, {
      id: '00000000-0000-4000-8000-4000000f4001', resource: { id: kew.id, name: kew.name, type: kew.typeCode, seats: kew.seats, plate: null },
      attendees: 6, title, bookedFor: { id: sam.id, name: sam.name }, bookedBy: { id: sam.id, name: sam.name }, createdAt: '2026-11-23T10:00:00Z',
    });
    await answer(page, api('POST', '/api/bookings'), 201, made);
    await bookButton(page, kew.name).click();
    await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toBeVisible();
  },

  invalid: async (page) => {
    await openThames(page);
    await setSlot(bookingForm(page), { date: '24/11/2026', start: '14:10', end: '13:00' });
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
    await answer(page, api('POST', '/api/bookings'), 400, fieldsVariant.problem);
    await bookButton(page, thames.name).click();
    await expect(page.locator('[data-region="error-summary"]')).toBeVisible();
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · book · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// BOOK-1 against the real API: the seed's taken slot is refused with 409 naming 14:00–15:00, and nothing is written.
test('BOOK-1 · book · Thames 24/11/2026 14:00–15:00, the seed’s taken slot, is refused by the API with 409 and the clash panel names 14:00–15:00', async ({ page }) => {
  await openThames(page);
  await moveToTheTakenSlot(page);
  const refused = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
  await bookButton(page, thames.name).click();
  const response = await refused;

  expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(409);
  const panel = clashPanel(page).locator('[data-comp^="clash-panel"]');
  await expect(panel).toContainText('BOOK-1');
  await expect(panel.locator('.k-clash-panel__clash')).toContainText('14:00–15:00');
  await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toHaveCount(0);
});

// BOOK-9 against the real API: the 409's alternatives are offered as one-click bookings, Kew among them.
test('BOOK-9 · book · the 409 offers Thames at another time and Kew at 14:00–15:00, each as one Book button', async ({ page }) => {
  await openThames(page);
  await moveToTheTakenSlot(page);
  await bookButton(page, thames.name).click();

  const offers = clashPanel(page).locator('[data-comp^="alternative-card"]');
  await expect(offers.getByRole('button', { name: /^Book Kew 14:00–15:00$/ })).toHaveCount(1);
  await expect(offers.getByRole('button', { name: /^Book Thames \d{2}:\d{2}–\d{2}:\d{2}$/ }).first()).toBeVisible();
});

// UX-2 and API-5 on the real page: a double click on Book sends one POST, held at the sink, with an Idempotency-Key and
// exactly api-contract C8.6's body (F3/8).
test('UX-2 · book · a double click on Book Thames sends one POST, with an Idempotency-Key and exactly the C8.6 body, and the button is busy', async ({ page }) => {
  const posts = requestsTo(page, 'POST', '/api/bookings');
  await openThames(page);
  await moveToTheTakenSlot(page);
  const booking = await hold(page, api('POST', '/api/bookings'));
  await bookButton(page, thames.name).dblclick();
  await booking.sent;

  await expect(bookButton(page, thames.name)).toBeDisabled();
  await expect(bookButton(page, thames.name)).toHaveAttribute('aria-busy', 'true');
  expect(posts.length, 'POST /api/bookings requests').toBe(1);
  expect(posts[0].headers()['idempotency-key'], 'the Idempotency-Key header').toMatch(/^[A-Za-z0-9-]{1,64}$/);
  expect(bodyOf(posts[0])).toStrictEqual({
    resourceId: thames.id, start: '2026-11-24T14:00:00.000Z', end: '2026-11-24T15:00:00.000Z', attendees: 6, title,
  });
});
