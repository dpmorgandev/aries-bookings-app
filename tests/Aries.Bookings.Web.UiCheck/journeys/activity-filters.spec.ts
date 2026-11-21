import { Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import { priya, sam } from '../support/bookings';
import { ActivityEntry, ApiPage, apiCall, nextRead, queryOf } from '../support/utilisation';

// e2e C2 activity-filters (AUDIT-2, API-4): an Admin filters the activity history by user and entity type and every
// row shown matches; a Member sees only their own rows and the API refuses another's. What the screen shows is
// compared with the response it received for its own read (the journeys share one database, F4/7, so a second read
// could already hold another journey's entry).
const filters = (page: Page) => page.locator('[data-region="filters"]');
const entries = (page: Page) => page.locator('[data-region="entries"]');
const shown = (page: Page) => entries(page).locator('.k-activity-entry');

/** The entries on screen, as the API's ids of the entries the screen received, in the order shown (each entry's
 * `time` carries its instant; the sentence carries the actor). */
async function expectShownAs(page: Page, items: ActivityEntry[]) {
  await expect(shown(page)).toHaveCount(items.length);
  for (const [i, entry] of items.entries()) {
    const row = shown(page).nth(i);
    const datetime = await row.locator('time').first().getAttribute('datetime');
    expect(Date.parse(datetime ?? ''), `entry ${i + 1}'s instant`).toBe(Date.parse(entry.at));
    if (entry.actor) await expect(row.locator('.k-activity-entry__sentence'), `entry ${i + 1}'s actor`).toContainText(entry.actor.name);
  }
}

test('AUDIT-2 · activity-filters · an Admin filters by Priya Shah and Booking: one read with exactly userId and entityType, and every row shown is hers and a booking’s', async ({ page }) => {
  await preparePage(page);
  await signedInAs(page, 'Admin');
  await page.goto('/activity');
  await expect(shown(page).first()).toBeVisible();

  const read = nextRead(page, '/api/activity-entries');
  await filters(page).getByLabel('User', { exact: true }).selectOption({ label: priya.name });
  await filters(page).getByLabel('Entity', { exact: true }).selectOption({ label: 'Booking' });
  await filters(page).getByRole('button', { name: /^Filter activity$/ }).click();
  const response = await read;

  const query = queryOf(response.url());
  delete query['page'];
  delete query['pageSize'];
  expect(query).toStrictEqual({ userId: priya.id, entityType: 'Booking' });
  const body = (await response.json()) as ApiPage<ActivityEntry>;
  expect(body.items.length, 'Priya Shah’s booking entries').toBeGreaterThan(0);
  for (const entry of body.items) {
    expect(entry.entityType, `entry ${entry.id}`).toBe('Booking');
    expect([entry.actor?.id, entry.onBehalfOf?.id], `entry ${entry.id} is Priya Shah’s`).toContain(priya.id);
  }
  await expectShownAs(page, body.items);
});

test('AUDIT-2 · activity-filters · the list is newest first, as the API sent it', async ({ page }) => {
  await preparePage(page);
  const read = nextRead(page, '/api/activity-entries');
  await signedInAs(page, 'Admin');
  await page.goto('/activity');
  const body = (await (await read).json()) as ApiPage<ActivityEntry>;

  const instants = body.items.map((e) => Date.parse(e.at));
  expect(instants, 'newest first').toEqual([...instants].sort((a, b) => b - a));
  await expectShownAs(page, body.items);
});

test('API-4 · activity-filters · Next reads page 2 with the same filter, and the screen shows that page', async ({ page }) => {
  await preparePage(page);
  await signedInAs(page, 'Admin');
  await page.goto('/activity');
  await expect(shown(page).first()).toBeVisible();
  const first = nextRead(page, '/api/activity-entries');
  await filters(page).getByLabel('User', { exact: true }).selectOption({ label: priya.name });
  await filters(page).getByRole('button', { name: /^Filter activity$/ }).click();
  await first;

  const second = nextRead(page, '/api/activity-entries');
  const pager = entries(page).locator('[data-comp^="pagination"]');
  await pager.getByRole('link', { name: /^Next$/ }).or(pager.getByRole('button', { name: /^Next$/ })).click();
  const response = await second;

  const query = queryOf(response.url());
  expect(query['userId']).toBe(priya.id);
  expect(query['page']).toBe('2');
  const body = (await response.json()) as ApiPage<ActivityEntry>;
  expect(body.page).toBe(2);
  await expectShownAs(page, body.items);
});

test('AUDIT-2 · activity-filters · a Member sees only their own rows, has no other user to choose, and the API refuses another user’s with 403', async ({ page }) => {
  await preparePage(page);
  const read = nextRead(page, '/api/activity-entries');
  await signedInAs(page, 'Member');
  await page.goto('/activity');
  const response = await read;

  expect(response.status()).toBe(200);
  expect(queryOf(response.url())['userId'] ?? sam.id, 'a Member’s own read').toBe(sam.id);
  const body = (await response.json()) as ApiPage<ActivityEntry>;
  expect(body.items.length, 'Sam Okafor’s entries').toBeGreaterThan(0);
  for (const entry of body.items) expect([entry.actor?.id, entry.onBehalfOf?.id], `entry ${entry.id} is Sam’s`).toContain(sam.id);
  await expectShownAs(page, body.items);

  const options = await filters(page).getByLabel('User', { exact: true }).locator('option').allTextContents();
  expect(options.map((o) => o.trim())).toEqual([sam.name]);

  const refused = await apiCall<{ ruleId?: string; status?: number }>(page, 'GET', `/api/activity-entries?userId=${priya.id}`);
  expect(refused.status, 'another user’s entries').toBe(403);
});

// AUDIT-2 from a booking: its history link opens activity with entityId set, and every entry shown is that booking's.
test('AUDIT-2 · activity-filters · a booking’s history link shows only that booking’s entries', async ({ page }) => {
  const board = '00000000-0000-4000-8000-400000000820';
  await preparePage(page);
  await signedInAs(page, 'Admin');
  await page.goto(`/bookings/${board}`);
  const read = nextRead(page, '/api/activity-entries');
  await page.locator('[data-region="history-link"]').getByRole('link', { name: /^See this booking’s history$/ }).click();
  const response = await read;

  expect(queryOf(response.url())['entityId']).toBe(board);
  const body = (await response.json()) as ApiPage<ActivityEntry>;
  expect(body.items.length, 'entries of 820').toBeGreaterThan(0);
  for (const entry of body.items) expect(entry.entityId, `entry ${entry.id}`).toBe(board);
  await expectShownAs(page, body.items);
});
