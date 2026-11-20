import { Page, Request, expect, test } from '@playwright/test';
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
const errorSummary = (page: Page) => page.locator('[data-region="error-summary"]');

// Finding F4/2 (F4-2.2): book · invalid is reached with a request the screen really sends. The kit's time-field
// refuses an off-grid time itself (design-system C14), so a typed 14:10 never reaches the API; the form keeps
// find's 15:00 start, takes an on-grid End 13:00 and field-400's title, and its one POST is answered with
// field-400's 400. Its errors{} words are the signed state's summary and field lines.
const fieldsTitle = String(fieldsVariant.request['title']);
const fieldErrors = fieldsVariant.problem['errors'] as Record<string, string[]>;
const START_ERROR = fieldErrors['$.start'][0];
const END_ERROR = fieldErrors['$.end'][0];

/** The words of the field error a labelled control points to with aria-describedby. */
async function fieldErrorOf(page: Page, label: string): Promise<string> {
  return bookingForm(page).getByLabel(label, { exact: true }).evaluate((el) => (el.getAttribute('aria-describedby') ?? '')
    .split(/\s+/).filter((id) => id !== '')
    .map((id) => document.getElementById(id))
    .filter((e): e is HTMLElement => e !== null && e.classList.contains('k-field__error'))
    .map((e) => (e.textContent ?? '').replace(/\s+/g, ' ').trim())
    .join(' | '));
}

/** Thames at find's 24/11/2026 15:00–16:00, End typed 13:00, field-400's title, Book Thames answered with field-400's
 * 400; returns the POSTs the page sent (exactly one). */
async function refusedWithField400(page: Page): Promise<Request[]> {
  const posts = requestsTo(page, 'POST', '/api/bookings');
  await openThames(page);
  await setSlot(bookingForm(page), { end: '13:00' });
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(fieldsTitle);
  await answer(page, api('POST', '/api/bookings'), 400, fieldsVariant.problem);
  await bookButton(page, thames.name).click();
  await expect(errorSummary(page).locator('.k-error-summary__list li')).toHaveText([START_ERROR, END_ERROR]);
  expect(posts.length, 'POST /api/bookings requests').toBe(1);
  return posts;
}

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
    await refusedWithField400(page);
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

// BOOK-2, finding F4/2 (F4-2.2): the 400 is the answer to the one POST the screen sent for 15:00 → 13:00, and its
// errors{} show in the summary and beside Start and End.
test('BOOK-2 · book · End 13:00 before the 15:00 start is sent once, and its 400 shows 2 fields to fix and each error beside its field', async ({ page }) => {
  const posts = await refusedWithField400(page);

  expect(bodyOf(posts[0])).toStrictEqual({
    resourceId: thames.id, start: '2026-11-24T15:00:00.000Z', end: '2026-11-24T13:00:00.000Z', attendees: 6, title: fieldsTitle,
  });
  await expect(errorSummary(page).locator('.k-error-summary__title')).toHaveText(/^\s*2 fields to fix\s*$/);
  await expect(errorSummary(page).locator('.k-error-summary__list li')).toHaveText([START_ERROR, END_ERROR]);
  await expect(bookingForm(page).getByLabel('Start', { exact: true })).toHaveAttribute('aria-invalid', 'true');
  await expect(bookingForm(page).getByLabel('End', { exact: true })).toHaveAttribute('aria-invalid', 'true');
  expect(await fieldErrorOf(page, 'Start')).toBe(START_ERROR);
  expect(await fieldErrorOf(page, 'End')).toBe(END_ERROR);
  expect(posts.length, 'POST /api/bookings requests').toBe(1);
});

// BOOK-2, finding F4/2 (F4-2.3): an off-grid Start is refused by the kit's own time-field (design-system C14); the
// summary names that one field and nothing is sent.
test('BOOK-2 · book · Start 14:10 shows the time-field’s own quarter-hour error under 1 field to fix, and sends no POST', async ({ page }) => {
  const posts = requestsTo(page, 'POST', '/api/bookings');
  await openThames(page);
  await setSlot(bookingForm(page), { start: '14:10' });
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(fieldsTitle);
  await bookButton(page, thames.name).click();

  await expect(errorSummary(page).locator('.k-error-summary__title')).toHaveText(/^\s*1 field to fix\s*$/);
  await expect(errorSummary(page).locator('.k-error-summary__list li')).toHaveText(['Times are on the quarter hour, e.g. 14:15']);
  await expect(bookingForm(page).getByLabel('Start', { exact: true })).toHaveAttribute('aria-invalid', 'true');
  expect(await fieldErrorOf(page, 'Start')).toBe('Times are on the quarter hour, e.g. 14:15');
  expect(posts.length, 'POST /api/bookings requests').toBe(0);
});

// Finding F11/1 (F11-1.1): book · loading reached from Find's 'Book Thames' with GET /api/resources/<thames id> and
// GET /api/resources held at the sink. Parity compares only the page header's name (screen.json's fixture field); the
// signed loading page also draws the fit and the meta, and keeps the booking form loading. One test per width (the
// title's last part picks the project); the meta has its own test, so its line is routed on its own.
const pageHeader = (page: Page) => page.locator('[data-region="page-header"]');

for (const width of ['1440', '390'] as const) {
  test(`A11Y-1 · book · Finding F11/1 · loading from Find’s Book Thames: the header reads Thames and 6 / 8 people / seats, and the booking form is still loading · ${width}`, async ({ page }) => {
    await states['loading'](page);

    await expect(pageHeader(page).locator('h1'), 'the page-header h1 while the resource read is held').toHaveText('Thames');
    await expect(pageHeader(page).locator('.k-page-header__fit > span'), 'the page-header fit, part by part').toHaveText(['6', '/ 8', 'people / seats']);
    await expect(bookingForm(page), 'the booking form is aria-busy while the read is held').toHaveAttribute('aria-busy', 'true');
    await expect(bookingForm(page).locator('[data-comp^="skeleton"]'), 'the booking form shows its skeleton').toBeVisible();
  });

  // F11-1.1 as amended (f1ced7a): the meta is what the ready state shows from the API, whose Thames has no floor field
  // and the description 'L4, 8 seats'. A string toHaveText compares whitespace-normalised.
  test(`A11Y-1 · book · Finding F11/1 · loading from Find’s Book Thames: the header meta reads Room · London office · L4, 8 seats · Times are UK time. · ${width}`, async ({ page }) => {
    await states['loading'](page);

    await expect(pageHeader(page).locator('.k-page-header__meta'), 'the page-header meta while the resource read is held')
      .toHaveText('Room · London office · L4, 8 seats · Times are UK time.');
  });
}
