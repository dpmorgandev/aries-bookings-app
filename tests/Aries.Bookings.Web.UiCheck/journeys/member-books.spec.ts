import { Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import {
  apiGet, bodyOf, bookButton, bookingForm, focusPod2, openBookFromResults, openFind, requestsTo, setSlot,
} from '../support/bookings';

// e2e C2 member-books (BOOK-6, UX-1, UX-2), with the dispatch's change and cancel after it (BOOK-5, BOOK-4): a member
// finds a room, books it, sees it in my bookings, changes it and cancels it, against the real API and the seeded
// database. Sam Okafor (the demo member) books Focus Pod 2 for Tue 24/11/2026 14:00–15:00 for 2 (free in the seed),
// moves it to 15:00–16:00 and cancels it. The steps run in order on one booking; each reads what the one before
// wrote. The journeys project runs after every parity test (playwright config), so these writes can't change a
// parity state.
//
// The in-flight window of a real POST is too short to look at, so the booking's POST is gated: the test holds it in
// the route until it has looked at the busy button and the absent success, then sends it on, unchanged, to the real
// API (route.continue()). Nothing is answered for the API.
//
// F4/7: the journeys share one database, and clash-alternative also books for Sam on 24/11/2026. This journey finds
// its own booking by the id from its 201 (the card whose link goes to /bookings/<id>), never by its title; the title
// is its own all the same (no other journey and no seed row uses it), a second line of defence.
const title = 'Pairing session';
const slot = { date: '24/11/2026', start: '14:00', end: '15:00' };
let bookingId = '';

const card = (page: Page) => page.locator('[data-region="booking-detail"] [data-comp^="booking-card"]');
const changeForm = (page: Page) => page.locator('[data-region="change-form"]');
const cancelRegion = (page: Page) => page.locator('[data-region="cancel"]');
const successBanner = (page: Page) => page.locator('[data-region="success"] [data-comp^="success-banner"]');

async function openMyBooking(page: Page) {
  await preparePage(page);
  await signedInAs(page, 'Member');
  await page.goto(`/bookings/${bookingId}`);
  await expect(card(page)).toBeVisible();
}

test.describe.serial('a member books, changes and cancels Focus Pod 2', () => {
  test('UX-2 · Sam finds Focus Pod 2 free on 24/11/2026 14:00–15:00 for 2; a double click on Book sends one POST, the button is busy while it is in flight, and the booking shows only after the 201', async ({ page }) => {
    const posts = requestsTo(page, 'POST', '/api/bookings');
    await preparePage(page);
    await signedInAs(page, 'Member');
    await openFind(page, { ...slot, people: 2 });
    await openBookFromResults(page, focusPod2.name);
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);

    let sendOn: () => void = () => undefined;
    const gate = new Promise<void>((resolve) => (sendOn = resolve));
    let reachedGate: () => void = () => undefined;
    const atGate = new Promise<void>((resolve) => (reachedGate = resolve));
    await page.route((url) => url.pathname === '/api/bookings', async (route) => {
      if (route.request().method() !== 'POST') return route.fallback();
      reachedGate();
      await gate;
      await route.continue();
    });

    await bookButton(page, focusPod2.name).dblclick();
    await atGate;
    await expect(bookButton(page, focusPod2.name)).toBeDisabled();
    await expect(bookButton(page, focusPod2.name)).toHaveAttribute('aria-busy', 'true');
    await expect(successBanner(page), 'no booking shown before the server answers').toHaveCount(0);

    const made = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
    sendOn();
    const response = await made;

    expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
    expect(posts.length, 'POST /api/bookings requests for one double click').toBe(1);
    expect(posts[0].headers()['x-client'], 'the UI channel for the audit (AUDIT-1)').toBe('web');
    expect(posts[0].headers()['idempotency-key'], 'the Idempotency-Key header (API-5)').toBeTruthy();
    expect(bodyOf(posts[0])).toStrictEqual({
      resourceId: focusPod2.id, start: '2026-11-24T14:00:00.000Z', end: '2026-11-24T15:00:00.000Z', attendees: 2, title,
    });
    bookingId = String(((await response.json()) as { id: string }).id);
    await expect(successBanner(page)).toContainText(`Booked ${focusPod2.name}`);
    await expect(successBanner(page)).toContainText('24/11/2026, 14:00–15:00');
  });

  test('BOOK-6 · My bookings shows the new booking as Focus Pod 2, 24/11/2026 14:00–15:00, linked to its page', async ({ page }) => {
    expect(bookingId, 'the booking made in the step before').not.toBe('');
    await preparePage(page);
    await signedInAs(page, 'Member');
    await page.goto('/bookings');

    // F4/7: found by the id from step 1's 201, not by its title, so another journey's booking can't change the count.
    const mine = page.locator('[data-region="booking-list"] [data-comp^="booking-card"]')
      .filter({ has: page.locator(`a.k-booking-card__link[href="/bookings/${bookingId}"]`) });
    await expect(mine).toHaveCount(1);
    await expect(mine.getByRole('link', { name: focusPod2.name })).toHaveAttribute('href', `/bookings/${bookingId}`);
    await expect(mine).toContainText(focusPod2.name);
    await expect(mine).toContainText('24/11/2026');
    await expect(mine).toContainText('14:00–15:00');
    await expect(mine.locator('.k-booking-card__title'), 'the title shown is the one sent').toHaveText(title);
    await mine.getByRole('link', { name: focusPod2.name }).click();
    await expect(page).toHaveURL(new RegExp(`/bookings/${bookingId}$`));
  });

  test('UX-1 · in the en-US New York browser the booking’s page shows 24/11/2026, 14:00 and 15:00, the London times booked', async ({ page }) => {
    await openMyBooking(page);

    await expect(card(page)).toContainText('24/11/2026');
    await expect(card(page)).toContainText('14:00–15:00');
    await expect(changeForm(page).getByLabel('Date', { exact: true })).toHaveValue('24/11/2026');
    await expect(changeForm(page).getByLabel('Start', { exact: true })).toHaveValue('14:00');
    await expect(changeForm(page).getByLabel('End', { exact: true })).toHaveValue('15:00');
  });

  test('BOOK-5 · Sam moves it to 15:00–16:00 with Save change; the page shows the new time and the API holds it', async ({ page }) => {
    await openMyBooking(page);
    await setSlot(changeForm(page), { start: '15:00', end: '16:00' });

    const changed = page.waitForResponse((r) => r.request().method() === 'PUT' && new URL(r.url()).pathname === `/api/bookings/${bookingId}`);
    await changeForm(page).getByRole('button', { name: /^Save change$/ }).click();
    const response = await changed;

    expect(response.status(), `PUT /api/bookings/${bookingId} answered ${await response.text()}`).toBe(200);
    await expect(page.locator('[data-region="booking-detail"] .k-inline-alert__title')).toHaveText('Booking changed');
    await expect(card(page)).toContainText('15:00–16:00');
    const held = await apiGet(page, `/api/bookings/${bookingId}`);
    expect(new Date(String(held.body['start'])).toISOString()).toBe('2026-11-24T15:00:00.000Z');
    expect(new Date(String(held.body['end'])).toISOString()).toBe('2026-11-24T16:00:00.000Z');
  });

  test('BOOK-4 · Sam cancels it after the confirm; the page says Booking cancelled and the API holds it as Cancelled', async ({ page }) => {
    await openMyBooking(page);
    await cancelRegion(page).getByRole('button', { name: /^Cancel booking$/ }).click();
    const dialog = cancelRegion(page).locator('[data-comp^="confirm-dialog"]');
    await expect(dialog).toContainText('Cancel this booking?');

    const cancelled = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === `/api/bookings/${bookingId}/cancellation`);
    await dialog.getByRole('button', { name: /^Cancel booking$/ }).click();
    const response = await cancelled;

    expect(response.status(), `POST …/cancellation answered ${await response.text()}`).toBe(200);
    await expect(page.locator('[data-region="booking-detail"] .k-inline-alert__title')).toHaveText('Booking cancelled');
    await expect(card(page)).toContainText('Cancelled');
    await expect(cancelRegion(page)).toContainText('Nothing left to cancel.');
    expect((await apiGet(page, `/api/bookings/${bookingId}`)).body['status']).toBe('Cancelled');
  });
});
