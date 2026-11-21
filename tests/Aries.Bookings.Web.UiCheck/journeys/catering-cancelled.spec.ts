import { Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import { apiGet, bodyOf, bookButton, bookingForm, kew, openBookFromResults, openFind, requestsTo } from '../support/bookings';
import { cateringItem, chooseCatering } from '../support/constraints';

// e2e (RES-4): a member books a room with catering, and cancelling the booking cancels the catering, against the real
// API and the seeded database, nothing intercepted. Sam Okafor finds a room for Thu 26/11/2026 14:00–15:00 for 4,
// books Kew (free then; seed 829 is 10:00–11:00) with Coffee and tea for 4 (more than 24 h ahead, CON-2), then
// cancels it from the booking's page. F4/7: the booking is found by the id from its 201; the title is this journey's.
const title = 'Catering tasting';
const coffee = cateringItem('Coffee and tea');
let bookingId = '';

const card = (page: Page) => page.locator('[data-region="booking-detail"] [data-comp^="booking-card"]');
const cancelRegion = (page: Page) => page.locator('[data-region="cancel"]');

test.describe.serial('a member books Kew with catering, then cancels it', () => {
  test('RES-4 · Sam books Kew 26/11/2026 14:00–15:00 for 4 with Coffee and tea for 4; the POST carries the catering and the booking shows it', async ({ page }) => {
    const posts = requestsTo(page, 'POST', '/api/bookings');
    await preparePage(page);
    await signedInAs(page, 'Member');
    await openFind(page, { date: '26/11/2026', start: '14:00', end: '15:00', people: 4 });
    await openBookFromResults(page, kew.name);
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
    await chooseCatering(page, coffee.name, 4);

    const made = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
    await bookButton(page, kew.name).click();
    const response = await made;
    expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
    expect(bodyOf(posts[0])).toStrictEqual({
      resourceId: kew.id, start: '2026-11-26T14:00:00.000Z', end: '2026-11-26T15:00:00.000Z', attendees: 4, title,
      catering: { itemId: coffee.id, headcount: 4, notes: null },
    });
    const booking = (await response.json()) as { id: string; catering: { itemId: string; itemName: string; headcount: number; status: string } | null };
    bookingId = booking.id;
    expect(booking.catering).toMatchObject({ itemId: coffee.id, itemName: coffee.name, headcount: 4, status: 'Active' });
    await expect(page.locator('[data-region="success"] [data-comp^="booking-card"]')).toContainText(coffee.name);
  });

  test('RES-4 · cancelling the booking cancels its catering: the API holds both as Cancelled', async ({ page }) => {
    expect(bookingId, 'the booking made in the step before').not.toBe('');
    await preparePage(page);
    await signedInAs(page, 'Member');
    await page.goto(`/bookings/${bookingId}`);
    await expect(card(page)).toContainText(coffee.name);
    await cancelRegion(page).getByRole('button', { name: /^Cancel booking$/ }).click();
    const dialog = cancelRegion(page).locator('[data-comp^="confirm-dialog"]');
    await expect(dialog).toContainText(coffee.name);

    const cancelled = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === `/api/bookings/${bookingId}/cancellation`);
    await dialog.getByRole('button', { name: /^Cancel booking$/ }).click();
    expect((await cancelled).status()).toBe(200);

    await expect(card(page)).toContainText('Cancelled');
    const held = (await apiGet(page, `/api/bookings/${bookingId}`)).body as { status: string; catering: { status: string } | null };
    expect(held.status).toBe('Cancelled');
    expect(held.catering?.status, 'the catering order is cancelled with its booking').toBe('Cancelled');
  });
});
