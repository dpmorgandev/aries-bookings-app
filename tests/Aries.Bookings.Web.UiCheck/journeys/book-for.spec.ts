import { expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import { apiGet, bodyOf, bookButton, bookingForm, openBookFromResults, openFind, priya, requestsTo, sam } from '../support/bookings';
import { bookFor, hampstead } from '../support/constraints';

// e2e (BOOK-10): an admin books for a member, against the real API and the seeded database, nothing intercepted.
// Priya Shah finds a room for Thu 26/11/2026 14:00–15:00 for 4 and books Hampstead (free then; seed 819 and 830 are
// other days) for Sam Okafor. The booking is Sam's (bookedFor) and made by Priya (bookedBy); Sam then sees it in My
// bookings. F4/7: the booking is found by the id from its 201; the title is this journey's own.
const title = 'Sprint planning for Sam';
let bookingId = '';

test.describe.serial('an admin books Hampstead for a member', () => {
  test('BOOK-10 · Priya books Hampstead 26/11/2026 14:00–15:00 for Sam Okafor; the POST carries forUserId and the API holds it for Sam, made by Priya', async ({ page }) => {
    const posts = requestsTo(page, 'POST', '/api/bookings');
    await preparePage(page);
    await signedInAs(page, 'Admin');
    await openFind(page, { date: '26/11/2026', start: '14:00', end: '15:00', people: 4 });
    await openBookFromResults(page, hampstead.name);
    await expect(bookFor(page).getByLabel('Book for', { exact: true }), 'an admin’s Book for').toBeVisible();
    await bookFor(page).getByLabel('Book for', { exact: true }).selectOption({ label: sam.name });
    await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);

    const made = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
    await bookButton(page, hampstead.name).click();
    const response = await made;
    expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
    expect(posts.length, 'POST /api/bookings requests').toBe(1);
    expect(bodyOf(posts[0])).toStrictEqual({
      resourceId: hampstead.id, start: '2026-11-26T14:00:00.000Z', end: '2026-11-26T15:00:00.000Z', attendees: 4, title, forUserId: sam.id,
    });
    bookingId = String(((await response.json()) as { id: string }).id);

    const held = (await apiGet(page, `/api/bookings/${bookingId}`)).body as { bookedFor: { id: string }; bookedBy: { id: string } };
    expect(held.bookedFor.id, 'booked for Sam').toBe(sam.id);
    expect(held.bookedBy.id, 'made by Priya').toBe(priya.id);
    await expect(page.locator('[data-region="success"] [data-comp^="booking-card"]')).toContainText(sam.name);
  });

  test('BOOK-10 · Sam sees the booking Priya made for him in My bookings, linked to its page', async ({ page }) => {
    expect(bookingId, 'the booking made in the step before').not.toBe('');
    await preparePage(page);
    await signedInAs(page, 'Member');
    await page.goto('/bookings');

    const mine = page.locator('[data-region="booking-list"] [data-comp^="booking-card"]')
      .filter({ has: page.locator(`a.k-booking-card__link[href="/bookings/${bookingId}"]`) });
    await expect(mine).toHaveCount(1);
    await expect(mine).toContainText(hampstead.name);
    await expect(mine).toContainText('26/11/2026');
    await expect(mine).toContainText('14:00–15:00');
    await expect(mine.locator('.k-booking-card__title')).toHaveText(title);
  });
});
