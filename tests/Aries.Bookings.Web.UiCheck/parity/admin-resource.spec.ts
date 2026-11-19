import { Page, Request, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { apiResource, futureBookingsOf, page as pageOf, resource, variant } from '../support/fixture';
import { ROLE_REFUSED_DETAIL, roleRefused } from '../support/pinned-problems';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/admin-resource, F3 regions: resource-form, retire, block. `block` is drawn here but its
// behaviour (RES-5) is a later node's: F3 checks only that it is present, in order (the dispatch's ruling).
//
// Retire lists the resource's future bookings first (RES-2). F3's seed has no bookings (they arrive with the
// bookings node), so the read of them, `GET /api/bookings?resourceId=<id>` (api-contract C8.6), is answered with
// the seed rows the signed pages show: Board Room's five (preview) and Hampstead's two (confirm, busy, success,
// variant retire-res2). The retirement itself is answered in success so the shared database keeps Hampstead in
// service for every other test; the resource reads after it then say retired, as the API would.
const SCREEN = 'admin-resource';

const boardRoom = resource('board-room');
const hampstead = resource('hampstead');
const retirement = variant<{ request: { resourceId: string; reason: string }; response: { resourceId: string; affectedBookings: string[] } }>('retire-res2');

const form = (page: Page) => page.locator('[data-region="resource-form"]');
const retire = (page: Page) => page.locator('[data-region="retire"]');
const readOf = (id: string) => api('GET', `/api/resources/${id}`);

async function answerFutureBookings(page: Page, id: string) {
  await answer(page, api('GET', '/api/bookings', { resourceId: id }), 200, pageOf(futureBookingsOf(id)));
}

async function open(page: Page, id: string) {
  await signedInAs(page, 'Admin');
  await page.goto(`/admin/resources/${id}`);
}

async function openReady(page: Page, id: string, name: string) {
  await open(page, id);
  await expect(form(page).getByLabel('Name')).toHaveValue(name);
}

/** Retire → the future bookings, listed first (preview). */
async function startRetiring(page: Page, id: string, name: string) {
  await answerFutureBookings(page, id);
  await openReady(page, id, name);
  await form(page).getByRole('button', { name: new RegExp(`^Retire ${name}`) }).click();
  await expect(retire(page).locator('[data-comp^="impact-list"]')).toBeVisible();
}

/** … → the confirm dialog, with the reason given (confirm). */
async function askToRetireHampstead(page: Page) {
  await startRetiring(page, hampstead.id, hampstead.name);
  await retire(page).getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) }).click();
  await retire(page).getByLabel(/Reason/).fill(retirement.request.reason);
}

const confirmRetirement = (page: Page) => retire(page).locator('[data-comp^="confirm-dialog"]').getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) });

const states: Record<string, Reach> = {
  ready: (page) => openReady(page, boardRoom.id, boardRoom.name),

  loading: async (page) => {
    const read = await hold(page, readOf(boardRoom.id));
    await open(page, boardRoom.id);
    await read.sent;
  },

  error: async (page) => {
    await answer(page, readOf(boardRoom.id), 500, problem(500, 'Something went wrong'));
    await open(page, boardRoom.id);
    await expect(form(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  busy: async (page) => {
    const retiring = await hold(page, api('POST', `/api/resources/${hampstead.id}/retirement`));
    await askToRetireHampstead(page);
    await confirmRetirement(page).click();
    await retiring.sent;
  },

  success: async (page) => {
    const retired = { ...apiResource(hampstead), retired: true };
    const affected = futureBookingsOf(hampstead.id).filter((b) => retirement.response.affectedBookings.includes(b.id));
    await askToRetireHampstead(page);
    await answer(page, readOf(hampstead.id), 200, retired);
    await answer(page, api('POST', `/api/resources/${hampstead.id}/retirement`), 200, { resource: retired, affectedBookings: affected });
    await confirmRetirement(page).click();
    await expect(retire(page).locator('[data-comp^="success-banner"]')).toBeVisible();
  },

  // Shape errors, caught before anything is sent or by the API's 400: the name and the seats emptied.
  violation: async (page) => {
    await openReady(page, boardRoom.id, boardRoom.name);
    await form(page).getByLabel('Name').fill('');
    await form(page).getByLabel('Seats').fill('');
    await form(page).getByRole('button', { name: 'Save resource' }).click();
    await expect(form(page).locator('[data-comp^="error-summary"]')).toBeVisible();
  },

  preview: (page) => startRetiring(page, boardRoom.id, boardRoom.name),

  confirm: askToRetireHampstead,

  // Signed in as Admin, the read refused for the role (the API decides, web-architecture C5), with the API's own role
  // refusal (api-contract C2.8, F3/10).
  forbidden: async (page) => {
    await answer(page, readOf(boardRoom.id), 403, roleRefused(`/api/resources/${boardRoom.id}`));
    await open(page, boardRoom.id);
    await expect(form(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },
};

parityTests(SCREEN, states, { presenceOnly: ['block'] });

test('A11Y-1 · admin-resource · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// F3/10 (F3-10.5): the name and seats emptied are caught by the form's shape check before anything is sent, and its
// summary reads the signed lines of docs/design/screens/admin-resource/violation.html:51-52, word for word, in order.
test('RES-2 · admin-resource · emptied name and seats read the signed shape messages, in order, and send no PUT', async ({ page }) => {
  const putsSent: string[] = [];
  page.on('request', (request) => {
    if (request.method() === 'PUT' && new URL(request.url()).pathname.startsWith('/api/resources/')) putsSent.push(request.url());
  });
  await preparePage(page);
  await states.violation(page);

  await expect(form(page).locator('.k-error-summary__list li')).toHaveText([
    'The name is empty. Enter a name for this resource.',
    'Seats is empty. Enter a whole number of seats, 1 or more.',
  ]);
  expect(putsSent, 'PUT /api/resources/{id} requests').toEqual([]);
});

// F3/10 (F3-10.6): the read refused with the API's real role refusal shows the screen's own signed line
// (docs/design/screens/admin-resource/forbidden.html:47-48, web-architecture C7), never the API's detail.
test('USER-2 · admin-resource · forbidden shows its own signed line, not the API detail', async ({ page }) => {
  await preparePage(page);
  await states.forbidden(page);

  const alert = form(page).locator('[data-comp^="inline-alert"]');
  await expect(alert.locator('.k-inline-alert__title')).toHaveText('You don’t have access to this.');
  await expect(alert.locator('.k-inline-alert__text'))
    .toHaveText('Resource settings are for admins, and you are signed in as a member. Go back to find to book a room.');
  await expect(page.locator('main')).not.toContainText(ROLE_REFUSED_DETAIL);
});

// bug1 (CI run 44450638491): busy holds the retirement unanswered so that the one shared database keeps Hampstead in
// service, but a held request is no guarantee. In CI's A11Y-1 · admin-resource · axe the busy page at 390 closed with
// its POST still held; the next page's real read of Hampstead said retired (CI's trace, 03:22:57 false, 03:22:59
// true), and every later Retire Hampstead click waited out its test (busy, success, confirm · 390; the axe test at its
// 9-minute limit). Here the hold is let go on purpose with page.unrouteAll(), which sends a held request on
// (Playwright 1.65.1), as the closing page did by chance; the next test, on the same worker and in this fixed order,
// must still read the seed.
test.describe.serial('admin-resource · held writes and the shared database', () => {
  test('A11Y-1 · admin-resource · busy, then its held retirement let go, as a closing page can let it go', async ({ page }) => {
    const writes: Request[] = [];
    page.on('request', (r) => {
      if (r.method() === 'POST' && new URL(r.url()).pathname.startsWith('/api/resources/')) writes.push(r);
    });
    await preparePage(page);
    await states.busy(page);
    expect(writes.map((w) => new URL(w.url()).pathname), 'busy holds one write').toEqual([`/api/resources/${hampstead.id}/retirement`]);
    await page.unrouteAll();
    await Promise.all(writes.map((w) => w.response()));
  });

  test('A11Y-1 · admin-resource · Hampstead after busy is still in service as seeded, its Retire button there', async ({ page }) => {
    await preparePage(page);
    const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === `/api/resources/${hampstead.id}`);
    await openReady(page, hampstead.id, hampstead.name);
    const body = (await (await read).json()) as { retired: boolean };
    expect(body.retired, `GET /api/resources/${hampstead.id}: ${hampstead.name} is already retired, which the seed is not; a busy state's held POST /api/resources/${hampstead.id}/retirement reached the shared database`).toBe(false);
    await expect(form(page).getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) }),
      `${hampstead.name}'s Retire button in resource-form (gone once it is retired)`).toHaveCount(1);
  });
});
