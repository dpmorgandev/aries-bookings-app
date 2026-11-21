import { Page, Request, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import {
  READY_SEARCH, THAMES_FREE_SEARCH, apiBookingOf, bodyOf, boardRoom, bookButton, bookLink, bookingForm, clashVariant, fieldsVariant, kew,
  openBookFromResults, openFind, requestsTo, sam, seedBooking, setSlot, thames, typeInto,
} from '../support/bookings';
import {
  activeUsers, bookFor, carVariant, catering, cateringItem, chooseCatering, itemsOf, jordan, menu, overflowVariant, pendingBoardRoom,
  poolCar2, readResponse, ruleLines, rulesPanel, rulesResponse, twoRulesVariant, violationLines, violationList,
} from '../support/constraints';
import { driversOnly, kewOverflow } from '../support/pinned-problems';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';
import { RuledLine, expectParity, regionsInScope } from '../parity';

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

// F5 (CON-1..10, BOOK-3, BOOK-10, CON-9, RES-4): the regions rules-panel, violation-list, catering and book-for, and
// the states violation, out-of-hours, overflow, pending and error. Each is reached from find as a person reaches it.
// - violation: Sam finds a Car for Tue 24/11/2026 09:00–13:00 for 2 and books Pool Car 2 as "Client visit" (variant
//   car-422). Sam is a driver, so the real API would book it; the POST is answered with car-422's 422 (CON-6, Jordan
//   Lee is not a driver) as api-contract C2.8's row words it: one violation, so its top-level detail is its own
//   message, not the fixture's "1 rule failed." (the known difference C2.8 names). This also keeps the shared database
//   as it was.
// - out-of-hours: Thames moved to Wed 25/11/2026 16:00–21:00, "Offsite prep" (variant violations-422): the real API's
//   one 422 with CON-1 and CON-4 (its rules run before the overlap with seed 828). Nothing is written.
// - overflow: Kew moved to Mon 23/11/2026 18:00–01:00 for 9 with Sandwich platter for 9 (variant overflow); the POST
//   is answered with C2.8's four violations, CON-1, CON-2 (catering), CON-4 and CON-5: CON-4 "ends outside it", and
//   the fixture's BOOK-2 "ends on another day" dropped, as C2.8 rules (it has no rule behind it).
// Parity compares what the API sends: where a signed state shows the fixture's other words, that is the known
// difference David ruled (C2.8, commit c4004e0).
// - pending: Board Room, Tue 24/11/2026 10:00–11:00 for 2 (Board Room needs an admin's approval, CON-9); the POST is
//   answered with the 201 Pending the API gives, so the shared database keeps the slot free.
// - error: the rules read answered 500; the screen says the booking can't be checked yet.
// Left: nudge (UTIL-4, F6). book · ready and book · busy are reached as the signed pages' Admin, Priya Shah (see states).
const PENDING_TITLE = 'Team workshop';
const RULES_DID_NOT_LOAD = 'The rules for Thames did not load, so this booking can’t be checked yet. Reload the page to try again.';

async function openCarSearch(page: Page, slot: { date: string; start: string; end: string; people: number }) {
  await page.goto('/find');
  const form = page.locator('[data-region="search-form"]');
  await form.getByLabel('Type', { exact: true }).selectOption('Car');
  await typeInto(form.getByLabel('Date', { exact: true }), slot.date);
  await typeInto(form.getByLabel('Start', { exact: true }), slot.start);
  await typeInto(form.getByLabel('End', { exact: true }), slot.end);
  await form.getByLabel('People', { exact: true }).fill(String(slot.people));
  await form.getByRole('button', { name: /^Find / }).click();
}

async function openPoolCar2(page: Page) {
  await preparePage(page);
  await signedInAs(page, 'Member');
  await openCarSearch(page, { date: '24/11/2026', start: '09:00', end: '13:00', people: 2 });
  await openBookFromResults(page, poolCar2.name);
}

async function openThamesOutOfHours(page: Page) {
  await openThames(page);
  await setSlot(bookingForm(page), { date: '25/11/2026', start: '16:00', end: '21:00' });
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(String(twoRulesVariant.request['title']));
}

async function openBoardRoom(page: Page) {
  await preparePage(page);
  await signedInAs(page, 'Member');
  await openFind(page, { date: '24/11/2026', start: '10:00', end: '11:00', people: 2 });
  await openBookFromResults(page, boardRoom.name);
}

async function openThamesAsAdmin(page: Page) {
  await preparePage(page);
  await signedInAs(page, 'Admin');
  await openFind(page, THAMES_FREE_SEARCH);
  await openBookFromResults(page, thames.name);
}

/** The signed ready page as its Admin, Priya Shah, sees it: Thames, with Book for, Sam Okafor chosen as signed. */
async function readyAsAdmin(page: Page) {
  await openThamesAsAdmin(page);
  const forWhom = bookFor(page).getByLabel('Book for', { exact: true });
  await expect(forWhom, 'an admin’s Book for').toBeVisible();
  await forWhom.selectOption({ label: sam.name });
}

// Found at F5 green (B1): the signed ready and busy pages are an Admin's (Priya Shah, with Book for, Sam Okafor chosen)
// and book-for is in scope, so these two states are reached as that Admin; a Member has no Book for (BOOK-10 · a Member
// sees … no Book for, below).
const states: Record<string, Reach> = {
  ready: readyAsAdmin,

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
    await readyAsAdmin(page);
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

  // F5 states (see the F5 note below the parity tests for how each is reached and why).
  violation: async (page) => {
    await openPoolCar2(page);
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(String(carVariant.request['title']));
    await answer(page, api('POST', '/api/bookings'), 422, driversOnly);
    await bookButton(page, poolCar2.name).click();
    await expect(errorSummary(page).locator('.k-error-summary__list li')).toHaveText(violationLines(driversOnly));
  },

  'out-of-hours': async (page) => {
    await openThamesOutOfHours(page);
    await bookButton(page, thames.name).click();
    await expect(errorSummary(page).locator('.k-error-summary__list li')).toHaveText(violationLines(twoRulesVariant.problem));
  },

  overflow: async (page) => {
    await preparePage(page);
    await signedInAs(page, 'Member');
    await openFind(page, READY_SEARCH);
    await openBookFromResults(page, kew.name);
    await setSlot(bookingForm(page), { date: '23/11/2026', start: '18:00', end: '01:00' });
    await bookingForm(page).getByLabel('People', { exact: true }).fill(String(overflowVariant.request['attendees']));
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(String(overflowVariant.request['title']));
    await chooseCatering(page, 'Sandwich platter', 9);
    await answer(page, api('POST', '/api/bookings'), 422, kewOverflow);
    await bookButton(page, kew.name).click();
    await expect(errorSummary(page).locator('.k-error-summary__list li')).toHaveText(violationLines(kewOverflow));
  },

  pending: async (page) => {
    await openBoardRoom(page);
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(PENDING_TITLE);
    await answer(page, api('POST', '/api/bookings'), 201, pendingBoardRoom(PENDING_TITLE));
    await bookButton(page, boardRoom.name).click();
    await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toBeVisible();
  },

  error: async (page) => {
    await preparePage(page);
    await signedInAs(page, 'Member');
    await openFind(page, THAMES_FREE_SEARCH);
    await answer(page, api('GET', `/api/resources/${thames.id}/rules`), 500, problem(500, 'Something went wrong'));
    await bookLink(page, thames.name).click();
    await expect(bookingForm(page)).toContainText(RULES_DID_NOT_LOAD);
  },

  // F6 (UTIL-4): the signed nudge page is the Member's Board Room (12 seats) for 2 on Tue 24/11/2026 10:00–11:00, the
  // same opening as pending; the real API's availability for that slot names Focus Pod 2 as the smaller free room.
  nudge: async (page) => {
    await openBoardRoom(page);
    await expect(page.locator('[data-region="nudge"] [data-comp^="nudge"]')).toBeVisible();
  },
};

// Found at F5 green (B1): book · overflow's signed page shows two lines api-contract C2.8 rules otherwise, so check 7
// compares them as C2.8 does. The signed words are docs/design/screens/book/overflow.html's; the sent words are
// kewOverflow's, the C2.8 row the reach answers with.
const overflowCon4 = kewOverflow.violations.find((v) => v.ruleId === 'CON-4')?.detail;
if (!overflowCon4) throw new Error('kewOverflow has no CON-4 violation');
const ruledLines: RuledLine[] = [
  { state: 'overflow', signed: 'Kew can be booked Mon–Fri 08:00–19:00; 18:00–01:00 runs outside it. Move it inside those hours.',
    sent: overflowCon4, ruling: 'api-contract C2.8, 422 CON-4: fixture overflow’s "runs outside it" is a known difference' },
  { state: 'overflow', signed: 'The booking ends on another day. Book one day at a time.',
    sent: null, ruling: 'api-contract C2.8: fixture overflow’s BOOK-2 "ends on another day" has no rule behind it and is dropped' },
];

parityTests(SCREEN, states, { ruledLines });

// Finding F6/10 (F6-10.1): the signed book screen lists the nudge region only in its nudge state (screen.json), and its
// violation state is drawn for the same Pool Car 2 with 2 people whose availability names a smaller car. So after the
// book · violation reach and its parity check, with that availability answered on the book page, the nudge is absent
// and the violation state's own regions are each there once. The screenshot half is book · violation's existing shot.
for (const width of [1440, 390] as const) {
  test(`UTIL-4 · F6-10.1 · book · violation: after Pool Car 2 for 2 is refused with the 422 CON-6, no nudge, and error-summary, rules-panel, violation-list and catering once · ${width}`, async ({ page }) => {
    expect(page.viewportSize()?.width, 'the project’s viewport width').toBe(width);
    const bookPageReads: Request[] = [];
    page.on('request', (r) => {
      if (r.method() === 'GET' && new URL(r.url()).pathname === '/api/availability' && new URL(page.url()).pathname === '/book') bookPageReads.push(r);
    });
    await preparePage(page);
    const reach = states['violation'];
    if (!reach) throw new Error('book has no violation reach');
    await reach(page);
    await expectParity(page, SCREEN, 'violation', regionsInScope(SCREEN), { ruledLines });

    await expect.poll(() => bookPageReads.length, 'GET /api/availability requests from the book page').toBeGreaterThan(0);
    const read = await bookPageReads[0].response();
    expect(read?.status(), 'the book page’s availability answer').toBe(200);
    const rows = (await read?.json()) as { resource: { id: string }; smallerAlternative: { name: string } | null }[];
    const own = rows.find((row) => row.resource.id === poolCar2.id);
    expect(own?.smallerAlternative, 'the API names a smaller car for Pool Car 2, so the data would trigger the nudge').not.toBeNull();
    await page.evaluate(() => new Promise((done) => requestAnimationFrame(() => requestAnimationFrame(() => done(null)))));

    await expect(page.locator('[data-region="nudge"]')).toHaveCount(0);
    await expect(errorSummary(page)).toHaveCount(1);
    await expect(rulesPanel(page)).toHaveCount(1);
    await expect(violationList(page)).toHaveCount(1);
    await expect(catering(page)).toHaveCount(1);
  });
}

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

// --- F5 -----------------------------------------------------------------------------------------------------------------

// BOOK-10: the signed ready and busy pages are an Admin's (Book for lists the seven active users). These reach them as
// Priya Shah and run checks 1-7 over every region in scope. They take no shot: the one baseline name per state belongs
// to the parity tests above, which reach the same states as the same Admin since B1.
for (const width of ['1440', '390'] as const) {
  test(`BOOK-10 · book · ready as an Admin, with Book for, matches the signed ready page · ${width}`, async ({ page }) => {
    await readyAsAdmin(page);

    await expectParity(page, SCREEN, 'ready', regionsInScope(SCREEN));
  });

  test(`BOOK-10 · book · busy as an Admin, with Book for, matches the signed busy page · ${width}`, async ({ page }) => {
    await openThamesAsAdmin(page);
    await moveToTheTakenSlot(page);
    const booking = await hold(page, api('POST', '/api/bookings'));
    await bookButton(page, thames.name).click();
    await booking.sent;

    await expectParity(page, SCREEN, 'busy', regionsInScope(SCREEN));
  });
}

test('A11Y-1 · book · axe of ready as an Admin, with Book for, at both widths', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, { ready: readyAsAdmin })).toEqual([]);
});

// CON-10 on the real API: the panel shows exactly the words GET /api/resources/{id}/rules sent, each with its rule ID,
// in the API's order, and no words of the screen's own.
test('CON-10 · book · Thames’s rules panel shows the words GET /api/resources/{id}/rules sent, each with its rule ID, in order', async ({ page }) => {
  const rulesRead = rulesResponse(page, thames.id);
  await openThames(page);
  const response = await rulesRead;
  expect(response.status(), `GET /api/resources/${thames.id}/rules answered ${await response.text()}`).toBe(200);
  const rules = (await response.json()) as { ruleId: string; text: string }[];
  expect(rules.length, 'the API sends Thames’s rules').toBeGreaterThan(0);

  await expect(rulesPanel(page)).toContainText(`Rules for ${thames.name}`);
  expect(await itemsOf(rulesPanel(page))).toEqual(ruleLines(rules));
});

// BOOK-3 on the real API: one 422 lists every violated rule at once; the summary and the violation list show each
// detail with its rule ID, word for word what the API sent, and nothing is booked.
test('BOOK-3 · book · Thames 25/11/2026 16:00–21:00 is refused by the real API with one 422 naming CON-1 and CON-4, and both are listed with their rule IDs', async ({ page }) => {
  const posts = requestsTo(page, 'POST', '/api/bookings');
  await openThamesOutOfHours(page);
  const refused = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
  await bookButton(page, thames.name).click();
  const response = await refused;

  expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(422);
  const body = (await response.json()) as { violations: { ruleId: string; detail: string }[] };
  expect(body.violations.map((v) => v.ruleId)).toEqual(['CON-1', 'CON-4']);
  await expect(errorSummary(page).locator('.k-error-summary__list li')).toHaveText(violationLines(body));
  expect(await itemsOf(violationList(page))).toEqual(violationLines(body));
  await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toHaveCount(0);
  expect(posts.length, 'POST /api/bookings requests').toBe(1);
  expect(bodyOf(posts[0])).toStrictEqual({
    resourceId: thames.id, start: '2026-11-25T16:00:00.000Z', end: '2026-11-25T21:00:00.000Z', attendees: 6, title: String(twoRulesVariant.request['title']),
  });
});

// RES-4 on the real API: the add-on offers No catering and the items GET /api/catering-items sent, in its order.
test('RES-4 · book · the catering add-on offers No catering, then each item GET /api/catering-items sent, in order', async ({ page }) => {
  const menuRead = readResponse(page, '/api/catering-items');
  await openThames(page);
  const items = (await (await menuRead).json()) as { name: string; retired: boolean }[];
  expect(items.map((i) => i.name), 'the API’s menu is the seed’s').toEqual(menu.map((i) => i.name));

  const options = catering(page).getByLabel('Item', { exact: true }).locator('option');
  await expect(options).toHaveText(['No catering', ...items.map((i) => i.name)]);
});

// RES-4, UX-2, API-5: with catering chosen, a double click sends one POST, held at the sink, with an Idempotency-Key
// and exactly api-contract C8.6's body with `catering {itemId, headcount, notes}` (F3/8).
test('UX-2 · book · with Sandwich platter for 6, a double click on Book Thames sends one POST with exactly the C8.6 body and catering, and the button is busy', async ({ page }) => {
  const posts = requestsTo(page, 'POST', '/api/bookings');
  await openThames(page);
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
  await chooseCatering(page, 'Sandwich platter', 6);
  const booking = await hold(page, api('POST', '/api/bookings'));
  await bookButton(page, thames.name).dblclick();
  await booking.sent;

  await expect(bookButton(page, thames.name)).toBeDisabled();
  await expect(bookButton(page, thames.name)).toHaveAttribute('aria-busy', 'true');
  expect(posts.length, 'POST /api/bookings requests').toBe(1);
  expect(posts[0].headers()['idempotency-key'], 'the Idempotency-Key header').toMatch(/^[A-Za-z0-9-]{1,64}$/);
  expect(bodyOf(posts[0])).toStrictEqual({
    resourceId: thames.id, start: '2026-11-24T15:00:00.000Z', end: '2026-11-24T16:00:00.000Z', attendees: 6, title,
    catering: { itemId: cateringItem('Sandwich platter').id, headcount: 6, notes: null },
  });
});

// BOOK-10: an Admin's Book for lists the active users the API sent, in the API's order (GET /api/users lists by name,
// as admin-users shows since F3); choosing Jordan Lee sends `forUserId`, held.
test('BOOK-10 · book · as an Admin, Book for offers the seven active users and booking for Jordan Lee sends forUserId with exactly the C8.6 body', async ({ page }) => {
  const posts = requestsTo(page, 'POST', '/api/bookings');
  await preparePage(page);
  await signedInAs(page, 'Admin');
  await openFind(page, THAMES_FREE_SEARCH);
  const usersRead = readResponse(page, '/api/users');
  await openBookFromResults(page, thames.name);
  const usersResponse = await usersRead;
  expect(usersResponse.status(), `GET ${usersResponse.url()} answered ${await usersResponse.text()}`).toBe(200);
  const sent = ((await usersResponse.json()) as { items: { name: string; active: boolean }[] }).items.filter((u) => u.active).map((u) => u.name);
  expect([...sent].sort(), 'the API’s active users are the seed’s seven').toEqual(activeUsers.map((u) => u.name).sort());
  const forWhom = bookFor(page).getByLabel('Book for', { exact: true });
  await expect(forWhom, 'an admin’s Book for').toBeVisible();
  await expect(forWhom.locator('option')).toHaveText(sent);
  await forWhom.selectOption({ label: jordan.name });
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
  const booking = await hold(page, api('POST', '/api/bookings'));
  await bookButton(page, thames.name).click();
  await booking.sent;

  expect(posts.length, 'POST /api/bookings requests').toBe(1);
  expect(bodyOf(posts[0])).toStrictEqual({
    resourceId: thames.id, start: '2026-11-24T15:00:00.000Z', end: '2026-11-24T16:00:00.000Z', attendees: 6, title, forUserId: jordan.id,
  });
});

test('BOOK-10 · book · a Member sees the rules and the catering add-on but no Book for', async ({ page }) => {
  await openThames(page);

  await expect(rulesPanel(page)).toBeVisible();
  await expect(catering(page)).toBeVisible();
  await expect(bookFor(page)).toHaveCount(0);
});

// CON-9: Board Room needs an admin's approval; its 201 Pending reads as pending, never as Booked.
test('CON-9 · book · Board Room’s 201 with status Pending reads Sent for approval, says an admin approves it, and never says Booked', async ({ page }) => {
  await states['pending'](page);

  const banner = page.locator('[data-region="success"] [data-comp^="success-banner"]');
  await expect(banner).toContainText('Sent for approval');
  await expect(banner).toContainText('An admin approves it before it is confirmed.');
  await expect(banner).not.toContainText('Booked');
  await expect(page.locator('[data-region="success"] [data-comp^="booking-card"]')).toContainText('Pending');
});

// CON-10: the rules read failing leaves the booking unchecked, and the screen says so in its own signed words.
test('CON-10 · book · the rules read failing says the rules for Thames did not load, so the booking can’t be checked yet', async ({ page }) => {
  await states['error'](page);

  await expect(bookingForm(page)).toContainText(RULES_DID_NOT_LOAD);
});
