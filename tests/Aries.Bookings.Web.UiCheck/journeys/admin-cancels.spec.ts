import { Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import { bodyOf, priya, requestsTo, sam, typeInto } from '../support/bookings';
import { apiCall, cancelVariant, hampstead } from '../support/utilisation';

// e2e C2 admin-cancels (BOOK-4, UTIL-2, UX-2): an Admin cancels a Member's booking with a reason, and admin-bookings
// shows it Cancelled with who and why. The booking is this journey's own (F4/7): the demo member, Sam Okafor, books
// Hampstead for Tue 01/12/2026 16:00–17:00 for 2 through the API (free in the seed; no other journey or seed row uses
// that slot or the title), and the steps find it by the id of that 201, never by its title. The reason is variant
// cancel-828's. The journeys project runs after every parity test, so this write can't change a parity state.
const title = 'Supplier hand-over';
const reason = cancelVariant.request.reason;
let bookingId = '';

const filters = (page: Page) => page.locator('[data-region="filters"]');
const table = (page: Page) => page.locator('[data-region="booking-table"] table');
const cancelAny = (page: Page) => page.locator('[data-region="cancel-any"]');
const dialog = (page: Page) => cancelAny(page).locator('[data-comp^="confirm-dialog"]');
const confirm = (page: Page) => dialog(page).getByRole('button', { name: /^(Cancel Sam Okafor’s booking|Cancelling…)$/ });
/** The row whose link opens this journey's booking. */
const row = (page: Page) => table(page).locator('tbody tr').filter({ has: page.locator(`a[href$="/bookings/${bookingId}"]`) });
/** One cell of that row, by its column's header. */
async function cell(page: Page, column: string) {
  const headers = (await table(page).locator('thead th').allTextContents()).map((h) => h.trim());
  const at = headers.indexOf(column);
  expect(at, `the ${column} column`).toBeGreaterThanOrEqual(0);
  return row(page).locator(':scope > *').nth(at);
}

async function openHampsteadOnTheFirst(page: Page) {
  await page.goto('/admin/bookings');
  await expect(table(page).locator('tbody tr').first()).toBeVisible();
  await filters(page).getByLabel('Resource', { exact: true }).selectOption({ label: hampstead.name });
  await typeInto(filters(page).getByLabel('From', { exact: true }), '01/12/2026');
  await typeInto(filters(page).getByLabel('To', { exact: true }), '01/12/2026');
  await filters(page).getByRole('button', { name: /^Filter bookings$/ }).click();
  await expect(row(page)).toHaveCount(1);
}

test.describe.serial('an Admin cancels a Member’s booking with a reason', () => {
  test('BOOK-4 · admin-cancels · Sam Okafor books Hampstead for Tue 01/12/2026 16:00–17:00 for 2 through the API', async ({ page }) => {
    await preparePage(page);
    await signedInAs(page, 'Member');
    await page.goto('/find');
    const made = await apiCall<{ id: string; status: string }>(page, 'POST', '/api/bookings', {
      resourceId: hampstead.id, start: '2026-12-01T16:00:00Z', end: '2026-12-01T17:00:00Z', attendees: 2, title,
    });
    expect(made.status, 'POST /api/bookings').toBe(201);
    expect(made.body.status).toBe('Active');
    bookingId = made.body.id;
  });

  test('BOOK-4 · admin-cancels · the confirm with no reason is refused by the API with its 422 words, and the booking stays Confirmed', async ({ page }) => {
    await preparePage(page);
    await signedInAs(page, 'Admin');
    await openHampsteadOnTheFirst(page);
    await row(page).getByLabel(/^Cancel Sam Okafor’s Hampstead booking, Tue 01\/12\/2026$/).click();
    await expect(dialog(page)).toBeVisible();
    const refused = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === `/api/bookings/${bookingId}/cancellation`);
    await confirm(page).click();
    const response = await refused;

    expect(response.status()).toBe(422);
    const problem = (await response.json()) as { detail: string; ruleId: string };
    expect(problem.ruleId).toBe('BOOK-4');
    await expect(cancelAny(page)).toContainText(problem.detail);
    await expect(await cell(page, 'Status')).toHaveText('Confirmed');
  });

  test('UX-2 · admin-cancels · a double click on the confirm with the reason sends one POST of exactly { reason }, then the row reads Cancelled, by Priya Shah, Client postponed', async ({ page }) => {
    const posts = requestsTo(page, 'POST', `/api/bookings/${bookingId}/cancellation`);
    await preparePage(page);
    await signedInAs(page, 'Admin');
    await openHampsteadOnTheFirst(page);
    await row(page).getByLabel(/^Cancel Sam Okafor’s Hampstead booking, Tue 01\/12\/2026$/).click();
    await typeInto(dialog(page).getByLabel(/^Reason/), reason);
    const cancelled = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === `/api/bookings/${bookingId}/cancellation`);
    await confirm(page).dblclick();
    const response = await cancelled;

    expect(response.status(), `POST …/cancellation answered ${await response.text()}`).toBe(200);
    expect(posts.length, 'cancellation POSTs').toBe(1);
    expect(bodyOf(posts[0])).toStrictEqual({ reason });
    expect(posts[0].headers()['idempotency-key']).toBeUndefined();
    await expect(cancelAny(page).locator('[data-comp^="success-banner"]')).toContainText(`for ${sam.name}. Reason: ${reason}.`);
    await expect(await cell(page, 'Status')).toHaveText('Cancelled');
    await expect(await cell(page, 'Cancelled by')).toHaveText(priya.name);
    await expect(await cell(page, 'Reason')).toHaveText(reason);
  });

  test('UTIL-2 · admin-cancels · a fresh visit still lists it with Cancelled, who and why, as the API holds it', async ({ page }) => {
    await preparePage(page);
    await signedInAs(page, 'Admin');
    await openHampsteadOnTheFirst(page);

    await expect(await cell(page, 'Status')).toHaveText('Cancelled');
    await expect(await cell(page, 'Cancelled by')).toHaveText(priya.name);
    await expect(await cell(page, 'Reason')).toHaveText(reason);
    const held = await apiCall<{ status: string; cancelledBy: { id: string } | null; cancelReason: string | null }>(page, 'GET', `/api/bookings/${bookingId}`);
    expect(held.status).toBe(200);
    expect(held.body.status).toBe('Cancelled');
    expect(held.body.cancelledBy?.id).toBe(priya.id);
    expect(held.body.cancelReason).toBe(reason);
  });
});
