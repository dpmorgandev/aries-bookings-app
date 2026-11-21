import { Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import { typeInto } from '../support/bookings';
import { Insights, UtilisationRow, apiCall, nextRead, percent, queryOf } from '../support/utilisation';

// e2e C2 admin-utilisation (UTIL-1, UTIL-3, UTIL-4, DATA-2): the demo admin reads utilisation over the seeded past
// bookings. Every figure on screen is compared with the response the screen itself received for the same query
// (Playwright's `request` for the page's own read), and that response with a second read of the same query through the
// API, never with a literal: derived.json is a design estimate, the API is the truth. The journeys share one database
// (F4/7), but none of them books before 23/11/2026, so the 4 weeks before the design now read the same for every one.
const table = (page: Page) => page.locator('[data-region="utilisation-table"] table');
const insights = (page: Page) => page.locator('[data-region="insights"]');
const filter = (page: Page) => page.locator('[data-region="period-filter"]');
const rowOf = (page: Page, name: string) => table(page).locator('tbody tr').filter({ has: page.locator('th', { hasText: new RegExp(`^\\s*${name}\\s*$`) }) });
const listOf = (page: Page, title: string) =>
  insights(page).locator('[data-comp^="ranking-list"]').filter({ has: page.locator('.k-ranking-list__title', { hasText: new RegExp(`^${title}$`) }) });

async function openUtilisation(page: Page): Promise<{ rows: UtilisationRow[]; insight: Insights; query: Record<string, string> }> {
  await preparePage(page);
  const tableRead = nextRead(page, '/api/utilisation');
  const insightsRead = nextRead(page, '/api/utilisation/insights');
  await signedInAs(page, 'Admin');
  await page.goto('/admin/utilisation');
  const [t, i] = await Promise.all([tableRead, insightsRead]);
  expect(t.status(), 'GET /api/utilisation').toBe(200);
  expect(i.status(), 'GET /api/utilisation/insights').toBe(200);
  return { rows: (await t.json()) as UtilisationRow[], insight: (await i.json()) as Insights, query: queryOf(t.url()) };
}

test('UTIL-1 · admin-utilisation · the screen asks for 26/10/2026–22/11/2026 and shows each row’s % booked, open hours, booked hours and bookings as the API answered them', async ({ page }) => {
  const { rows, query } = await openUtilisation(page);

  expect(query).toStrictEqual({ from: '2026-10-26', to: '2026-11-22' });
  await expect(table(page).locator('tbody tr')).toHaveCount(rows.length);
  for (const row of rows) {
    const tr = rowOf(page, row.resourceName);
    await expect(tr, row.resourceName).toHaveCount(1);
    await expect(tr, `${row.resourceName} % booked`).toContainText(percent(row.utilisation));
    await expect(tr, `${row.resourceName} open hours`).toContainText(String(row.availableHours));
    await expect(tr, `${row.resourceName} booked hours`).toContainText(String(row.bookedHours));
    await expect(tr, `${row.resourceName} bookings`).toContainText(String(row.bookingCount));
  }
  const again = await apiCall<UtilisationRow[]>(page, 'GET', '/api/utilisation?from=2026-10-26&to=2026-11-22');
  expect(again.status).toBe(200);
  expect(again.body).toStrictEqual(rows);
});

// The acceptance of this node (DATA-2): the seed writes past bookings, so the last 4 weeks are not empty on the live
// app; every resource booked in them shows above 0%.
test('DATA-2 · admin-utilisation · the seeded past bookings give non-zero utilisation: every room and car the API names has bookings and above 0% booked', async ({ page }) => {
  const { rows } = await openUtilisation(page);

  expect(rows.length, 'utilisation rows for the last 4 weeks').toBeGreaterThan(0);
  for (const row of rows) {
    expect(row.bookingCount, `${row.resourceName} bookings in the last 4 weeks`).toBeGreaterThan(0);
    expect(row.utilisation ?? 0, `${row.resourceName} utilisation`).toBeGreaterThan(0);
    await expect(rowOf(page, row.resourceName), `${row.resourceName} % booked`).toContainText(percent(row.utilisation));
  }
});

test('UTIL-4 · admin-utilisation · seats used shows each row’s seatUtilisation as the API answered it', async ({ page }) => {
  const { rows } = await openUtilisation(page);

  for (const row of rows) {
    await expect(rowOf(page, row.resourceName), `${row.resourceName} seats used`).toContainText(percent(row.seatUtilisation));
  }
});

test('UTIL-3 · admin-utilisation · Most used and Least used list the API’s mostUsed and leastUsed rooms, in its order, with their % booked', async ({ page }) => {
  const { insight } = await openUtilisation(page);

  for (const [title, rows] of [['Most used', insight.mostUsed], ['Least used', insight.leastUsed]] as const) {
    const items = listOf(page, title).locator('.k-ranking-list__item');
    await expect(items, title).toHaveCount(rows.length);
    await expect(listOf(page, title).locator('.k-ranking-list__name')).toHaveText(rows.map((r) => r.resourceName));
    for (const [i, row] of rows.entries()) await expect(items.nth(i)).toContainText(`${percent(row.utilisation)} booked`);
  }
});

test('UTIL-4 · admin-utilisation · Booked, half empty lists the API’s halfEmpty rooms, each with its seats used', async ({ page }) => {
  const { insight } = await openUtilisation(page);

  const list = listOf(page, 'Booked, half empty');
  await expect(list.locator('.k-ranking-list__name')).toHaveText(insight.halfEmpty.map((r) => r.resourceName));
  for (const [i, row] of insight.halfEmpty.entries()) {
    await expect(list.locator('.k-ranking-list__item').nth(i)).toContainText(`${percent(row.seatUtilisation)} seats used`);
  }
});

// dayOfWeek is ISO (1 = Mon … 7 = Sun), as the red Api.Tests read it; the screen puts each figure in its day's column
// and its London hour's row, whatever order the API sends them in.
test('UTIL-3 · admin-utilisation · peak hours show the API’s busiest hour in its weekday column and hour row', async ({ page }) => {
  const { insight } = await openUtilisation(page);
  expect(insight.peakHours.length, 'peak hours in the last 4 weeks').toBeGreaterThan(0);
  const busiest = [...insight.peakHours].sort((a, b) => b.bookedHours - a.bookedHours)[0];
  const day = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'][busiest.dayOfWeek - 1];
  const hour = `${String(busiest.hour).padStart(2, '0')}:00`;

  const bars = insights(page).locator('[data-comp^="hour-bars"] table');
  const column = await bars.locator('thead th').allTextContents().then((cells) => cells.map((c) => c.trim()).indexOf(day));
  expect(column, `the ${day} column`).toBeGreaterThan(0);
  const cell = bars.locator('tbody tr').filter({ has: page.locator('th', { hasText: hour }) }).locator(':scope > *').nth(column);
  await expect(cell).toHaveText(String(busiest.bookedHours));
});

test('UTIL-1 · admin-utilisation · Change period to 02/11/2026–15/11/2026, Room, reads that period and type, and the table shows that response', async ({ page }) => {
  await openUtilisation(page);
  await expect(table(page).locator('tbody tr').first()).toBeVisible();

  const read = nextRead(page, '/api/utilisation');
  await typeInto(filter(page).getByLabel('From', { exact: true }), '02/11/2026');
  await typeInto(filter(page).getByLabel('To', { exact: true }), '15/11/2026');
  await filter(page).getByLabel('Type', { exact: true }).selectOption({ label: 'Room' });
  await filter(page).getByRole('button', { name: /^Change period$/ }).click();
  const response = await read;

  expect(queryOf(response.url())).toStrictEqual({ from: '2026-11-02', to: '2026-11-15', type: 'Room' });
  const rows = (await response.json()) as UtilisationRow[];
  expect(rows.every((r) => r.type === 'Room'), 'every row a room').toBe(true);
  await expect(table(page).locator('tbody tr')).toHaveCount(rows.length);
  for (const row of rows) await expect(rowOf(page, row.resourceName)).toContainText(percent(row.utilisation));
});
