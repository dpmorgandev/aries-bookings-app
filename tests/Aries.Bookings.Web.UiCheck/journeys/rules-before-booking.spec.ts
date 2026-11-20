import { expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import {
  THAMES_FREE_SEARCH, apiGet, bodyOf, bookButton, bookingForm, openBookFromResults, openFind, requestsTo, setSlot, thames,
} from '../support/bookings';
import { errorSummary, itemsOf, ruleLines, rulesPanel, rulesResponse, violationLines, violationList } from '../support/constraints';

// e2e (BOOK-3, CON-10): a member sees a room's rules before booking, breaks two of them at once, sees both listed,
// fixes them and books, against the real API and the seeded database, nothing intercepted. Sam Okafor opens Thames
// from find, reads its rules (the words GET /api/resources/{id}/rules sent), asks for Wed 25/11/2026 16:00–21:00
// (5 h, and past the rooms' 19:00 close: CON-1 and CON-4, variant violations-422), gets one 422 listing both, then
// moves it to 17:00–19:00 (after Ben Carter's 15:00–17:00, seed 828) and books it. F4/7: the booking is found by the
// id from its 201; the title is this journey's own.
const title = 'Offsite prep, inside the rules';

test('BOOK-3 · Sam reads Thames’s rules, asks for 25/11/2026 16:00–21:00, sees CON-1 and CON-4 listed from one 422, moves it to 17:00–19:00 and books it', async ({ page }) => {
  const posts = requestsTo(page, 'POST', '/api/bookings');
  await preparePage(page);
  await signedInAs(page, 'Member');
  const rulesRead = rulesResponse(page, thames.id);
  await openFind(page, THAMES_FREE_SEARCH);
  await openBookFromResults(page, thames.name);

  // CON-10: the rules, before anything is sent, are the API's words.
  const rules = (await (await rulesRead).json()) as { ruleId: string; text: string }[];
  expect(rules.map((r) => r.ruleId), 'Thames’s rules include its duration and hours').toEqual(expect.arrayContaining(['CON-1', 'CON-4']));
  expect(await itemsOf(rulesPanel(page))).toEqual(ruleLines(rules));

  // Two rules broken at once: one 422, both listed with their rule IDs, nothing booked.
  await setSlot(bookingForm(page), { date: '25/11/2026', start: '16:00', end: '21:00' });
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(title);
  const refused = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
  await bookButton(page, thames.name).click();
  const refusal = await refused;
  expect(refusal.status(), `POST /api/bookings answered ${await refusal.text()}`).toBe(422);
  const problem = (await refusal.json()) as { violations: { ruleId: string; detail: string }[] };
  expect(problem.violations.map((v) => v.ruleId)).toEqual(['CON-1', 'CON-4']);
  await expect(errorSummary(page).locator('.k-error-summary__list li')).toHaveText(violationLines(problem));
  expect(await itemsOf(violationList(page))).toEqual(violationLines(problem));
  await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toHaveCount(0);

  // Fixed: inside the hours and under 4 h; the API books it.
  await setSlot(bookingForm(page), { start: '17:00', end: '19:00' });
  const made = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings' && r.status() !== 422);
  await bookButton(page, thames.name).click();
  const response = await made;
  expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
  const bookingId = String(((await response.json()) as { id: string }).id);

  expect(posts.length, 'POST /api/bookings requests: the refused one and the booked one').toBe(2);
  expect(bodyOf(posts[1])).toStrictEqual({
    resourceId: thames.id, start: '2026-11-25T17:00:00.000Z', end: '2026-11-25T19:00:00.000Z', attendees: 6, title,
  });
  await expect(errorSummary(page)).toHaveCount(0);
  await expect(violationList(page)).toHaveCount(0);
  await expect(page.locator('[data-region="success"] [data-comp^="success-banner"]')).toContainText('25/11/2026, 17:00–19:00');
  const held = (await apiGet(page, `/api/bookings/${bookingId}`)).body;
  expect(held['status']).toBe('Active');
  expect(held['title']).toBe(title);
});
