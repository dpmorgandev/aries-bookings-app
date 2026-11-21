import { Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import { bodyOf, boardRoom, bookButton, bookingForm, openBookFromResults, openFind, requestsTo } from '../support/bookings';
import { nextRead, queryOf } from '../support/utilisation';

// e2e C2 right-size-nudge (UTIL-4): the demo member, Sam Okafor, books 2 people into the 12-seat Board Room for Mon
// 30/11/2026 15:00–16:00 (free in the seed; Kew is blocked that day). The book screen offers the smaller free room the
// real API names as the Board Room's smallerAlternative for that slot, read here from the screen's own availability
// response, never a literal. Switch is looked at and books nothing; Keep then Book books the Board Room, which waits
// for an admin (CON-9). The slot and the title are this journey's own (F4/7).
const title = 'Two-person sync';
const slot = { date: '30/11/2026', start: '15:00', end: '16:00', people: 2 };

const nudge = (page: Page) => page.locator('[data-region="nudge"] [data-comp^="nudge"]');

interface AvailabilityResult { resource: { id: string; name: string }; smallerAlternative: { id: string; name: string } | null }

/** Find → the Board Room for 2, with the book screen's own availability read for that slot. */
async function openBoardRoomForTwo(page: Page): Promise<{ name: string }> {
  await preparePage(page);
  await signedInAs(page, 'Member');
  await openFind(page, slot);
  const read = nextRead(page, '/api/availability');
  await openBookFromResults(page, boardRoom.name);
  const response = await read;
  const query = queryOf(response.url());
  expect({ type: query['type'], attendees: query['attendees'] }).toStrictEqual({ type: 'Room', attendees: '2' });
  expect(new Date(query['start']).toISOString()).toBe('2026-11-30T15:00:00.000Z');
  const results = (await response.json()) as AvailabilityResult[];
  const smaller = results.find((r) => r.resource.id === boardRoom.id)?.smallerAlternative;
  expect(smaller, 'the API’s smallerAlternative for the Board Room').toBeTruthy();
  return { name: smaller?.name ?? '' };
}

test.describe.serial('a member is offered a smaller free room and may ignore it', () => {
  test('UTIL-4 · right-size-nudge · the Board Room for 2 offers the smaller free room the API names, with Switch and Keep', async ({ page }) => {
    const smaller = await openBoardRoomForTwo(page);

    await expect(nudge(page).locator('.k-nudge__title')).toHaveText(`${smaller.name} fits your 2 and is free 15:00–16:00`);
    await expect(nudge(page).getByRole('button', { name: `Switch to ${smaller.name}` })).toBeVisible();
    await expect(nudge(page).getByRole('button', { name: `Keep ${boardRoom.name}` })).toBeVisible();
  });

  test('UTIL-4 · right-size-nudge · Switch moves the form to that room for the same slot and 2 people, and books nothing', async ({ page }) => {
    const posts = requestsTo(page, 'POST', '/api/bookings');
    const smaller = await openBoardRoomForTwo(page);

    await nudge(page).getByRole('button', { name: `Switch to ${smaller.name}` }).click();

    await expect(bookButton(page, smaller.name)).toBeVisible();
    await expect(bookingForm(page).getByLabel('Start', { exact: true })).toHaveValue('15:00');
    await expect(bookingForm(page).getByLabel('People', { exact: true })).toHaveValue('2');
    expect(posts.length, 'POST /api/bookings after Switch').toBe(0);
  });

  test('UTIL-4 · right-size-nudge · Keep Board Room, then Book, books the Board Room for 2: the API’s 201 waits for an admin', async ({ page }) => {
    const posts = requestsTo(page, 'POST', '/api/bookings');
    await openBoardRoomForTwo(page);

    await nudge(page).getByRole('button', { name: `Keep ${boardRoom.name}` }).click();
    await expect(nudge(page)).toHaveCount(0);
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
    const made = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
    await bookButton(page, boardRoom.name).click();
    const response = await made;

    expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
    expect(((await response.json()) as { status: string }).status).toBe('Pending');
    expect(posts.length).toBe(1);
    expect(bodyOf(posts[0])['resourceId']).toBe(boardRoom.id);
    expect(bodyOf(posts[0])['attendees']).toBe(2);
  });
});
