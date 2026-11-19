import { Page, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { READY_SEARCH, fillSearch, kew, openFind, results } from '../support/bookings';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/find, F4 regions: search-form, results (RES-3, UX-1). The search is the signed ready state's
// (Room, Tue 24/11/2026 14:00–15:00, 6 people, Screen) against the seeded app: Kew is the only room free and allowed.
// States taken: ready, loading, empty (Screen and Video conference: no room has both free then), error. Left to
// later nodes: out-of-hours (CON-4, F5), nudge (UTIL-4, F6), proposal (AGENT-4, F7), overflow (the variant's 60
// results and CON-9 rule lines; F5's rules). A failed search is answered with a 500 the seeded app can't give.
const SCREEN = 'find';

const resultCards = (page: Page) => results(page).locator('[data-comp^="resource-card"]');

/** Every page starts at the design now (parity tests already do; the rule tests below call this too). */
async function openSignedIn(page: Page) {
  await preparePage(page);
  await signedInAs(page, 'Member');
}

const states: Record<string, Reach> = {
  ready: async (page) => {
    await openSignedIn(page);
    await openFind(page, READY_SEARCH);
    await expect(resultCards(page).filter({ hasText: kew.name })).toHaveCount(1);
  },

  loading: async (page) => {
    await openSignedIn(page);
    await page.goto('/find');
    const search = await hold(page, api('GET', '/api/availability'));
    await fillSearch(page, READY_SEARCH);
    await search.sent;
  },

  empty: async (page) => {
    await openSignedIn(page);
    await openFind(page, { ...READY_SEARCH, features: ['Screen', 'VideoConference'] });
    await expect(results(page).locator('[data-comp^="empty-state"]')).toBeVisible();
  },

  error: async (page) => {
    await openSignedIn(page);
    await page.goto('/find');
    await answer(page, api('GET', '/api/availability'), 500, problem(500, 'Something went wrong'));
    await fillSearch(page, READY_SEARCH);
    await expect(results(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · find · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// RES-3 on the seeded app: an hour later Thames is free too, and the results are the API's, fewest seats first.
test('RES-3 · find · Room 24/11/2026 15:00–16:00 for 6 with Screen offers Kew, then Thames, from the real API', async ({ page }) => {
  await openSignedIn(page);
  await openFind(page, { ...READY_SEARCH, start: '15:00', end: '16:00' });

  await expect(resultCards(page)).toHaveCount(2);
  await expect(resultCards(page).nth(0)).toContainText('Kew');
  await expect(resultCards(page).nth(1)).toContainText('Thames');
});

// UX-1 under the en-US browser: what was typed stays dd/mm/yyyy and 24-hour, and goes to the API as UTC instants.
test('UX-1 · find · 24/11/2026 14:00–15:00 typed in an en-US browser stays 24/11/2026, 14:00, 15:00 and is sent as 14:00Z–15:00Z', async ({ page }) => {
  await openSignedIn(page);
  const sent = page.waitForRequest((r) => r.method() === 'GET' && new URL(r.url()).pathname === '/api/availability');
  await openFind(page, READY_SEARCH);
  const url = new URL((await sent).url());

  expect(new Date(url.searchParams.get('start') ?? '').toISOString()).toBe('2026-11-24T14:00:00.000Z');
  expect(new Date(url.searchParams.get('end') ?? '').toISOString()).toBe('2026-11-24T15:00:00.000Z');
  const form = page.locator('[data-region="search-form"]');
  await expect(form.getByLabel('Date', { exact: true })).toHaveValue('24/11/2026');
  await expect(form.getByLabel('Start', { exact: true })).toHaveValue('14:00');
  await expect(form.getByLabel('End', { exact: true })).toHaveValue('15:00');
});
