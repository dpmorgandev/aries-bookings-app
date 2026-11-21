import { Page, expect, test } from '@playwright/test';
import { Role, answer, api, hold, problem, signedInAs } from '../support/app';
import { priya } from '../support/bookings';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';
import { maya } from '../support/utilisation';

// docs/design/screens/activity, F6 regions: filters, entries (AUDIT-2, API-4, UX-1). /activity over the seeded
// activity entries, newest first, at the design now.
// States taken, all six: ready (the demo admin, Priya Shah, every entry), loading (the read held at this worker's
// sink), empty (Maya Chen + Assistant: Maya has no assistant entry, so the real API's answer is empty), error (the read
// answered 500), overflow (Priya Shah's own entries, page 3 of 7, reached with Next twice), member-own (the demo
// member, Sam Okafor, who sees only his own).
// Seed gap (F4/1, named for David): the signed ready, overflow and member-own pages draw seed.json's whole activity,
// catering.ordered, user.deactivated, booking.released and the UI, assistant and on-behalf entries among them. The
// app's demo seed writes only the System booking.created, block.created and booking.cancelled entries, so those
// fixture fields (Sandwich platter, Vegan lunch box, Fruit bowl, Lucy Evans, Breakfast pastries …) can show only once
// DATA-2's seed writes them.
const SCREEN = 'activity';

const filters = (page: Page) => page.locator('[data-region="filters"]');
const entries = (page: Page) => page.locator('[data-region="entries"]');
const shown = (page: Page) => entries(page).locator('.k-activity-entry').first();

async function openActivity(page: Page, role: Role) {
  await signedInAs(page, role);
  await page.goto('/activity');
}

async function ready(page: Page, role: Role = 'Admin') {
  await openActivity(page, role);
  await expect(shown(page)).toBeVisible();
}

async function filterBy(page: Page, chosen: { user?: string; channel?: string }) {
  if (chosen.user) await filters(page).getByLabel('User', { exact: true }).selectOption({ label: chosen.user });
  if (chosen.channel) await filters(page).getByLabel('Channel', { exact: true }).selectOption({ label: chosen.channel });
  await filters(page).getByRole('button', { name: /^Filter activity$/ }).click();
}

const pagination = (page: Page) => entries(page).locator('[data-comp^="pagination"]');

const states: Record<string, Reach> = {
  ready: (page) => ready(page),

  loading: async (page) => {
    const read = await hold(page, api('GET', '/api/activity-entries'));
    await openActivity(page, 'Admin');
    await read.sent;
  },

  empty: async (page) => {
    await ready(page);
    await filterBy(page, { user: maya.name, channel: 'Assistant' });
    await expect(entries(page).locator('[data-comp^="empty-state"]')).toBeVisible();
  },

  error: async (page) => {
    await answer(page, api('GET', '/api/activity-entries'), 500, problem(500, 'Something went wrong'));
    await openActivity(page, 'Admin');
    await expect(entries(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  overflow: async (page) => {
    await ready(page);
    await filterBy(page, { user: priya.name });
    await expect(pagination(page).locator('.k-pagination__summary')).toContainText('page 1 of');
    for (const next of [2, 3]) {
      await pagination(page).getByRole('link', { name: /^Next$/ }).or(pagination(page).getByRole('button', { name: /^Next$/ })).click();
      await expect(pagination(page).locator('.k-pagination__summary')).toContainText(`page ${next} of`);
    }
  },

  'member-own': (page) => ready(page, 'Member'),
};

parityTests(SCREEN, states);

test('A11Y-1 · activity · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});
