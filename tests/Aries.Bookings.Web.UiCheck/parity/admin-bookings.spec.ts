import { Page, Route, expect, test } from '@playwright/test';
import { answer, api, hold, problem, signedInAs } from '../support/app';
import { BEN_SUPPLIER, apiBookingOf, priya, seedBooking, typeInto } from '../support/bookings';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';
import { ApiPage, cancelVariant, van } from '../support/utilisation';

// docs/design/screens/admin-bookings, F6 regions: filters, booking-table, cancel-any, approvals (UTIL-2, API-4, BOOK-4,
// CON-9, UX-1, UX-2). The demo admin, Priya Shah, on /admin/bookings over the seeded 838 bookings, oldest start first.
// States taken, all ten:
// - ready, overflow (/admin/bookings?pageSize=60, the signed page's own page links), loading (the list read held at
//   this worker's sink), error (the list read answered 500), empty (Van + Cancelled: the Van's two seeded bookings are
//   both confirmed, so the real API's answer is empty).
// - confirm, busy, cancelled: seed 828, Ben Carter's Thames booking on Wed 25/11/2026, on the last page (page 34 of 34,
//   as signed), cancelled with variant cancel-828's reason. Busy holds the cancellation at the sink (bug1); cancelled
//   answers it with 828 as the API returns it cancelled, and the list read after it is the real API's with that one
//   row as the answer says, so the shared database keeps 828 as seeded.
// - pending: Status Pending, seed 821 (Aisha Rahman's Board Room request, the only pending booking), as signed.
// - reject: the unfiltered last page (page 34 of 34, as signed: no filters region), then 821's Reject in approvals,
//   the dialog open; nothing is sent (F6/3).
const SCREEN = 'admin-bookings';
const CANCEL_828 = 'Cancel Ben Carter’s Thames booking, Wed 25/11/2026';

const filters = (page: Page) => page.locator('[data-region="filters"]');
const tableRegion = (page: Page) => page.locator('[data-region="booking-table"]');
const table = (page: Page) => tableRegion(page).locator('table');
const cancelAny = (page: Page) => page.locator('[data-region="cancel-any"]');
const approvals = (page: Page) => page.locator('[data-region="approvals"]');
const cancelDialog = (page: Page) => cancelAny(page).locator('[data-comp^="confirm-dialog"]');
const confirmCancel = (page: Page) => cancelDialog(page).getByRole('button', { name: /^(Cancel Ben Carter’s booking|Cancelling…)$/ });

const ben = seedBooking(BEN_SUPPLIER);
/** 828 as the API returns it once the demo admin cancels it with cancel-828's reason at the design now. */
const benCancelled = apiBookingOf(ben, {
  status: 'Cancelled', cancelledAt: '2026-11-23T10:00:00Z', cancelledBy: { id: priya.id, name: priya.name }, cancelReason: cancelVariant.request.reason,
});

async function openBookings(page: Page, url = '/admin/bookings') {
  await signedInAs(page, 'Admin');
  await page.goto(url);
}

async function ready(page: Page, url?: string) {
  await openBookings(page, url);
  await expect(table(page).locator('tbody tr').first()).toBeVisible();
}

async function filterBy(page: Page, chosen: { resource?: string; status?: string }) {
  if (chosen.resource) await filters(page).getByLabel('Resource', { exact: true }).selectOption({ label: chosen.resource });
  if (chosen.status) await filters(page).getByLabel('Status', { exact: true }).selectOption({ label: chosen.status });
  await filters(page).getByRole('button', { name: /^Filter bookings$/ }).click();
}

/** The last page, as a person reaches it: its page link in the pagination. */
async function lastPage(page: Page) {
  await ready(page);
  await tableRegion(page).locator('[data-comp^="pagination"]').getByLabel('Page 34', { exact: true }).click();
  await expect(table(page).getByLabel(CANCEL_828, { exact: true })).toBeVisible();
}

async function askToCancelBen(page: Page) {
  await lastPage(page);
  await table(page).getByLabel(CANCEL_828, { exact: true }).click();
  await expect(cancelDialog(page)).toBeVisible();
}

async function giveTheReason(page: Page) {
  await askToCancelBen(page);
  await typeInto(cancelDialog(page).getByLabel(/^Reason/), cancelVariant.request.reason);
}

/** Every list read from now on is the real API's, with 828 as `row` (what the cancellation's answer says it is now). */
async function listWith828As(page: Page, row: unknown) {
  await page.route((url) => url.pathname === '/api/bookings', async (route: Route) => {
    if (route.request().method() !== 'GET') return route.fallback();
    const response = await route.fetch();
    const body = (await response.json()) as ApiPage<{ id: string }>;
    await route.fulfill({ response, json: { ...body, items: body.items.map((item) => (item.id === ben.id ? row : item)) } });
  });
}

async function pending(page: Page) {
  await ready(page);
  await filterBy(page, { status: 'Pending' });
  await expect(approvals(page).getByRole('button', { name: /^Approve Board Room booking$/ })).toBeVisible();
}

const states: Record<string, Reach> = {
  ready: (page) => ready(page),

  loading: async (page) => {
    const read = await hold(page, api('GET', '/api/bookings'));
    await openBookings(page);
    await read.sent;
  },

  empty: async (page) => {
    await ready(page);
    await filterBy(page, { resource: van.name, status: 'Cancelled' });
    await expect(tableRegion(page).locator('[data-comp^="empty-state"]')).toBeVisible();
  },

  error: async (page) => {
    await answer(page, api('GET', '/api/bookings'), 500, problem(500, 'Something went wrong'));
    await openBookings(page);
    await expect(tableRegion(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  overflow: async (page) => {
    await ready(page, '/admin/bookings?pageSize=60');
    await expect(table(page).locator('tbody tr')).toHaveCount(60);
  },

  confirm: askToCancelBen,

  busy: async (page) => {
    await giveTheReason(page);
    const post = await hold(page, api('POST', `/api/bookings/${ben.id}/cancellation`));
    await confirmCancel(page).click();
    await post.sent;
  },

  cancelled: async (page) => {
    await giveTheReason(page);
    await answer(page, api('POST', `/api/bookings/${ben.id}/cancellation`), 200, benCancelled);
    await listWith828As(page, benCancelled);
    await confirmCancel(page).click();
    await expect(cancelAny(page).locator('[data-comp^="success-banner"]')).toBeVisible();
  },

  pending,

  reject: async (page) => {
    await lastPage(page);
    await approvals(page).getByRole('button', { name: /^Reject Board Room booking$/ }).click();
    await expect(approvals(page).locator('[data-comp^="confirm-dialog"]')).toBeVisible();
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · admin-bookings · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});
