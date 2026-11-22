import fs from 'node:fs';
import { APIRequestContext, Page, expect, test } from '@playwright/test';
import { SESSION_KEY, preparePage, signedInAs } from '../support/app';
import { requestsTo } from '../support/bookings';
import { resource } from '../support/fixture';

// F8 journeys (BOOK-7, BOOK-8) against the real API and the seeded database, nothing intercepted. The app runs at the
// design now, Mon 23/11/2026 10:00 London (Clock:FixedNow, so the release job never moves past it). F4/7: each journey
// makes its own booking through the API, with a title of its own, and finds it by the id the API returned; neither
// checks in, releases or changes a seeded row (the parity specs shoot Sam's 838 and Maya's 770).
// - BOOK-7: Priya Shah (the demo admin) books Focus Pod 2 for herself at 10:00–10:30 today, inside the check-in window
//   (from 15 min before the start to 15 min after, api-contract C8.6.1.1). She is its owner; Sam's seeded 838 (Focus
//   Pod 1, 10:15), in her admin list too, is not hers. Booking as Priya keeps Sam's lists as F11/3 anchors them (838
//   first in his Upcoming): no booking of Sam's starts on 23/11 before or with 838.
// - BOOK-8: Sam (the demo member) books Hampstead, Fri 27/11/2026 11:00–12:00 (free in the seed; no other journey
//   books it), and downloads its invite from the booking's page (api-contract C8.6.2).

const focusPod2 = resource('focus-pod-2');
const hampstead = resource('hampstead');
/** Seed 838: Sam Okafor's Focus Pod 1, 10:15–11:15 today; never checked in by a test. */
const SAMS_INTERVIEW_PREP = '00000000-0000-4000-8000-400000000838';
const DESIGN_NOW = '2026-11-23T10:00:00Z';

/** The bearer token the app stored for this page's session. */
async function tokenOf(page: Page): Promise<string> {
  const stored = await page.evaluate((key) => sessionStorage.getItem(key), SESSION_KEY);
  const token = stored ? (JSON.parse(stored) as { accessToken?: string }).accessToken : undefined;
  if (!token) throw new Error('no stored session to call the API with');
  return token;
}

const bearer = (token: string) => ({ Authorization: `Bearer ${token}` });

/** `POST /api/bookings` with the page's session; the id of the 201's booking. */
async function book(request: APIRequestContext, token: string, body: Record<string, unknown>): Promise<string> {
  const response = await request.post('/api/bookings', { headers: bearer(token), data: body });
  expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
  return ((await response.json()) as { id: string }).id;
}

/** `GET path` with the page's session, as a check of what the server holds. */
async function read(request: APIRequestContext, token: string, path: string): Promise<Record<string, unknown>> {
  const response = await request.get(path, { headers: bearer(token) });
  expect(response.status(), `GET ${path} answered ${await response.text()}`).toBe(200);
  return (await response.json()) as Record<string, unknown>;
}

test('BOOK-7 · Priya books Focus Pod 2 23/11/2026 10:00–10:30 through the API, checks in from My bookings, and the API holds checkedInAt 2026-11-23T10:00:00Z', async ({ page, request }) => {
  const seededCheckIns = requestsTo(page, 'POST', `/api/bookings/${SAMS_INTERVIEW_PREP}/check-in`);
  await preparePage(page);
  await signedInAs(page, 'Admin');
  await page.goto('/find');
  const token = await tokenOf(page);
  const id = await book(request, token, {
    resourceId: focusPod2.id, start: '2026-11-23T10:00:00Z', end: '2026-11-23T10:30:00Z', attendees: 1, title: 'Check-in journey',
  });

  await page.goto('/bookings');
  const region = page.locator('[data-region="check-in"]');
  const button = region.getByRole('button', { name: `Check in to ${focusPod2.name}`, exact: true });
  await expect(button).toBeEnabled();
  await expect(region.getByRole('button', { name: 'Check in to Focus Pod 1', exact: true }), 'Sam’s seeded 838 is not Priya’s').toHaveCount(0);

  const checkedIn = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === `/api/bookings/${id}/check-in`);
  await button.click();
  const response = await checkedIn;
  expect(response.status(), `POST /api/bookings/${id}/check-in answered ${await response.text()}`).toBe(200);
  expect(((await response.json()) as { checkedInAt: unknown }).checkedInAt).toBe(DESIGN_NOW);

  await expect(region).toContainText('Checked in');
  await expect(button).toHaveCount(0);
  const held = await read(request, token, `/api/bookings/${id}`);
  expect(held['status']).toBe('Active');
  expect(held['checkedInAt']).toBe(DESIGN_NOW);
  expect(held['releasedAt']).toBeNull();

  // A fresh load reads the check-in back from the API: it is still checked in, and offers no second check-in.
  await page.reload();
  await expect(page.locator(`[data-region="booking-list"] a[href="/bookings/${id}"]`)).toHaveCount(1);
  await expect(page.getByRole('button', { name: `Check in to ${focusPod2.name}`, exact: true })).toHaveCount(0);
  await expect(page.locator('main'), 'Checked in (case-sensitive: not the "Not checked in yet." line)').toContainText('Checked in');
  expect(seededCheckIns.length, 'check-in POSTs for the seeded 838').toBe(0);
});

test('BOOK-8 · Sam books Hampstead 27/11/2026 11:00–12:00 through the API; the booking page’s invite link downloads aries-booking-<id>.ics holding UID:<id>@aries-bookings', async ({ page, request }) => {
  await preparePage(page);
  await signedInAs(page, 'Member');
  await page.goto('/find');
  const token = await tokenOf(page);
  const id = await book(request, token, {
    resourceId: hampstead.id, start: '2026-11-27T11:00:00Z', end: '2026-11-27T12:00:00Z', attendees: 3, title: 'Invite journey',
  });

  await page.goto(`/bookings/${id}`);
  const link = page.locator('[data-region="calendar-invite"]').getByRole('link', { name: 'Download the calendar invite (.ics)', exact: true });
  await expect(link).toHaveAttribute('href', `/api/bookings/${id}/calendar-invite`);
  const downloaded = page.waitForEvent('download');
  await link.click();
  const download = await downloaded;

  expect(download.suggestedFilename()).toBe(`aries-booking-${id}.ics`);
  const lines = fs.readFileSync(await download.path(), 'utf8').split('\r\n');
  expect(lines[0]).toBe('BEGIN:VCALENDAR');
  expect(lines).toContain(`UID:${id}@aries-bookings`);
  expect(lines).toContain('DTSTART:20261127T110000Z');
  expect(lines).toContain('DTEND:20261127T120000Z');
  expect(lines).toContain('STATUS:CONFIRMED');
});
