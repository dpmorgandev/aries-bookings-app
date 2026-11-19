import { Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import {
  THAMES_FREE_SEARCH, apiGet, bodyOf, bookButton, bookingForm, clashVariant, openBookFromResults, openFind, requestsTo, setSlot, thames,
} from '../support/bookings';

// e2e: a clash offers alternatives and one click books one (BOOK-1, BOOK-9), against the real API and the seeded
// database, nothing intercepted. Sam Okafor finds Thames free on Tue 24/11/2026 15:00–16:00 for 6 with Screen, then
// asks for 14:00–15:00 instead, which the seed has taken (variant clash-409, seed 817). The 409 offers Thames
// 13:00–14:00 among its alternatives; one click books it. The journeys project runs after every parity test
// (playwright config), so this write can't change a parity state.
const title = String(clashVariant.request['title']);

/** Find → Book Thames → moved to the taken 14:00–15:00 (Book not yet pressed). */
async function askForTheTakenSlot(page: Page) {
  await preparePage(page);
  await signedInAs(page, 'Member');
  await openFind(page, THAMES_FREE_SEARCH);
  await openBookFromResults(page, thames.name);
  await setSlot(bookingForm(page), { start: '14:00', end: '15:00' });
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
}

test('BOOK-1 · Thames 24/11/2026 14:00–15:00, the seed’s taken slot, is refused with 409; the clash panel names 14:00–15:00 and nothing is booked', async ({ page }) => {
  await askForTheTakenSlot(page);
  const refused = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
  await bookButton(page, thames.name).click();
  const response = await refused;

  expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(409);
  expect(((await response.json()) as { ruleId?: string }).ruleId).toBe('BOOK-1');
  const panel = page.locator('[data-region="clash-panel"] [data-comp^="clash-panel"]');
  await expect(panel).toContainText('Resource already booked');
  await expect(panel).toContainText('BOOK-1');
  await expect(panel.locator('.k-clash-panel__clash')).toContainText('14:00–15:00');
  await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toHaveCount(0);
});

test('BOOK-9 · Thames 24/11/2026 14:00–15:00 clashes; one click on Book Thames 13:00–14:00 books that slot, once, and it is in my bookings', async ({ page }) => {
  const posts = requestsTo(page, 'POST', '/api/bookings');
  await askForTheTakenSlot(page);

  const refused = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
  await bookButton(page, thames.name).click();
  expect((await refused).status(), 'the asked-for slot is taken (BOOK-1)').toBe(409);

  const panel = page.locator('[data-region="clash-panel"] [data-comp^="clash-panel"]');
  await expect(panel).toContainText('BOOK-1');
  await expect(panel.locator('.k-clash-panel__clash')).toContainText('14:00–15:00');
  const offer = panel.getByRole('button', { name: /^Book Thames 13:00–14:00$/ });
  await expect(offer).toBeEnabled();

  const made = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings' && r.status() !== 409);
  await offer.click();
  const response = await made;

  expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
  expect(posts.length, 'the refused POST and one for the alternative').toBe(2);
  expect(bodyOf(posts[1])).toStrictEqual({
    resourceId: thames.id, start: '2026-11-24T13:00:00.000Z', end: '2026-11-24T14:00:00.000Z', attendees: 6, title,
  });
  expect(posts[1].headers()['idempotency-key'], 'the alternative is a new action with a new key').not.toBe(posts[0].headers()['idempotency-key']);
  const id = String(((await response.json()) as { id: string }).id);
  await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toContainText('Booked Thames');
  await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toContainText('24/11/2026, 13:00–14:00');

  const held = await apiGet(page, `/api/bookings/${id}`);
  expect(held.body['status']).toBe('Active');
  await page.goto('/bookings');
  // F4/7: found by the id from the 201, not by its resource, slot or title, which another journey on the one shared
  // database may also write.
  const mine = page.locator('[data-region="booking-list"] [data-comp^="booking-card"]')
    .filter({ has: page.locator(`a.k-booking-card__link[href="/bookings/${id}"]`) });
  await expect(mine).toHaveCount(1);
  await expect(mine.getByRole('link', { name: thames.name })).toHaveAttribute('href', `/bookings/${id}`);
  await expect(mine).toContainText(thames.name);
  await expect(mine).toContainText('24/11/2026');
  await expect(mine).toContainText('13:00–14:00');
  await expect(mine.locator('.k-booking-card__title'), 'the title shown is the one sent').toHaveText(title);
});
