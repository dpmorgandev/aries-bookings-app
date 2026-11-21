import { Page, expect, test } from '@playwright/test';
import { answer, api, hold, problem, signedInAs } from '../support/app';
import { typeInto } from '../support/bookings';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/admin-utilisation, F6 regions: period-filter, utilisation-table, insights (UTIL-1, UTIL-3, UTIL-4,
// UX-1). The demo admin, Priya Shah, opens /admin/utilisation at the design now (Mon 23/11/2026 10:00 London, the
// browser's and the API's clock), so the screen opens on the last 4 full weeks, 26/10/2026–22/11/2026, and every
// figure is the real API's for that period over the seeded bookings.
// States taken: ready (the seeded period), loading (both reads held at this worker's sink), empty (Sat 21/11–Sun
// 22/11/2026, which has no seeded booking, through the period filter, the real API's zeros), error (the table read
// answered 500). Left: none of the four; the ask-assistant region of ready is ASSIST's (F7) and is not in scope.
const SCREEN = 'admin-utilisation';

const filter = (page: Page) => page.locator('[data-region="period-filter"]');
const tableRegion = (page: Page) => page.locator('[data-region="utilisation-table"]');
const table = (page: Page) => tableRegion(page).locator('table');

async function openUtilisation(page: Page) {
  await signedInAs(page, 'Admin');
  await page.goto('/admin/utilisation');
}

async function changePeriod(page: Page, from: string, to: string) {
  await typeInto(filter(page).getByLabel('From', { exact: true }), from);
  await typeInto(filter(page).getByLabel('To', { exact: true }), to);
  await filter(page).getByRole('button', { name: /^Change period$/ }).click();
}

const states: Record<string, Reach> = {
  ready: async (page) => {
    await openUtilisation(page);
    await expect(table(page).locator('tbody tr').first()).toBeVisible();
  },

  loading: async (page) => {
    const read = await hold(page, (url, request) => request.method() === 'GET' && url.pathname.startsWith('/api/utilisation'));
    await openUtilisation(page);
    await read.sent;
  },

  empty: async (page) => {
    await openUtilisation(page);
    await expect(table(page).locator('tbody tr').first()).toBeVisible();
    await changePeriod(page, '21/11/2026', '22/11/2026');
    await expect(tableRegion(page).locator('[data-comp^="empty-state"]')).toBeVisible();
  },

  error: async (page) => {
    await answer(page, api('GET', '/api/utilisation'), 500, problem(500, 'Something went wrong'));
    await openUtilisation(page);
    await expect(tableRegion(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · admin-utilisation · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

