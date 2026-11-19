import { Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import {
  BEN_CLIENT_CALL, apiGet, blockVariant, bodyOf, boardRoom, fillSearch, requestsTo, results, seedBooking, typeInto,
} from '../support/bookings';

// e2e: an admin blocks a room for maintenance (RES-5), against the real API and the seeded database, nothing
// intercepted. Board Room, Wed 02/12/2026 13:00–16:00, with variant block-res5's reason. It clashes with Ben
// Carter's Client call 14:00–15:00 (seed 833), which is listed first; the confirm cancels it with the block's reason,
// and the room is no longer offered for that time. The journeys project runs after every parity test (playwright
// config), so these writes can't change a parity state.
const reason = blockVariant.request.reason;
const clientCall = seedBooking(BEN_CLIENT_CALL);
const tenPeopleAt = { date: '02/12/2026', start: '15:00', end: '16:00', people: 10 };

const block = (page: Page) => page.locator('[data-region="block"]');
const boardRoomOffered = (page: Page) => results(page).locator('[data-comp^="resource-card"]').filter({ hasText: boardRoom.name });

async function findTenPeople(page: Page) {
  await page.goto('/find');
  const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === '/api/availability');
  await fillSearch(page, tenPeopleAt);
  expect((await read).status()).toBe(200);
}

test('RES-5 · an admin blocks Board Room 02/12/2026 13:00–16:00; Ben Carter’s Client call is listed first, then cancelled with the reason, and the room is no longer offered', async ({ page }) => {
  const posts = requestsTo(page, 'POST', `/api/resources/${boardRoom.id}/blocks`);
  await preparePage(page);
  await signedInAs(page, 'Admin');

  await findTenPeople(page);
  await expect(boardRoomOffered(page), 'Board Room is free for 10 at 15:00–16:00 before the block').toHaveCount(1);

  await page.goto(`/admin/resources/${boardRoom.id}`);
  await typeInto(block(page).getByLabel('From date', { exact: true }), '02/12/2026');
  await typeInto(block(page).getByLabel('From time', { exact: true }), '13:00');
  await typeInto(block(page).getByLabel('To date', { exact: true }), '02/12/2026');
  await typeInto(block(page).getByLabel('To time', { exact: true }), '16:00');
  await typeInto(block(page).getByLabel(/^Reason/), reason);
  const refused = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === `/api/resources/${boardRoom.id}/blocks`);
  await block(page).getByRole('button', { name: /^Block Board Room$/ }).click();
  expect((await refused).status(), 'the block clashes, so nothing is written yet').toBe(409);

  const rows = block(page).locator('[data-comp^="impact-list"] tbody tr');
  await expect(rows).toHaveCount(1);
  await expect(rows.first()).toContainText('02/12/2026');
  await expect(rows.first()).toContainText('14:00–15:00');
  await expect(rows.first()).toContainText('Ben Carter');
  await expect(rows.first()).toContainText(clientCall.title);
  expect((await apiGet(page, `/api/bookings/${clientCall.id}`)).body['status'], 'still active before the confirm').toBe('Active');

  const made = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === `/api/resources/${boardRoom.id}/blocks` && r.status() !== 409);
  await block(page).getByRole('button', { name: /^Block Board Room and cancel 1 booking$/ }).click();
  const response = await made;
  expect(response.status(), `POST …/blocks answered ${await response.text()}`).toBe(201);

  const cancelled = (await apiGet(page, `/api/bookings/${clientCall.id}`)).body;
  expect(cancelled['status']).toBe('Cancelled');
  expect(cancelled['cancelReason']).toBe(reason);
  // AUDIT-1: both block writes say they came from the UI, so the audit records the channel (the audit itself is
  // read through /api/activity-entries, built in F6).
  expect(posts.map((p) => p.headers()['x-client'])).toEqual(['web', 'web']);
  expect(bodyOf(posts[1])).toStrictEqual({
    start: '2026-12-02T13:00:00.000Z', end: '2026-12-02T16:00:00.000Z', reason, cancelClashes: true,
  });

  await findTenPeople(page);
  await expect(boardRoomOffered(page), 'Board Room is blocked at 15:00–16:00').toHaveCount(0);
});
