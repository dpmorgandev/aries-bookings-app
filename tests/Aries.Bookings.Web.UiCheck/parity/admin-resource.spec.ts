import { Page, expect, test } from '@playwright/test';
import { answer, api, hold, problem, signedInAs } from '../support/app';
import { apiResource, futureBookingsOf, page as pageOf, resource, variant } from '../support/fixture';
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

  // Signed in as Admin, the read refused for the role (the API decides, web-architecture C5).
  forbidden: async (page) => {
    await answer(page, readOf(boardRoom.id), 403, problem(403, "You don't have access to this", { ruleId: 'USER-2', detail: 'Resource settings are for admins.' }));
    await open(page, boardRoom.id);
    await expect(form(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },
};

parityTests(SCREEN, states, { presenceOnly: ['block'] });

test('A11Y-1 · admin-resource · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});
