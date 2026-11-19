import { Page, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { variant } from '../support/fixture';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/my-bookings, F4 region: booking-list (BOOK-6, BOOK-4, UX-1). Sam Okafor, the demo member, reads
// his own bookings from the seeded app: four upcoming (from Mon 23/11/2026, soonest first) and 111 past, five a page,
// newest first. States taken: ready, loading, error (a 500 the seeded app can't give), empty (variant
// empty-bookings: a member with no bookings is not in the seed), cancelled (the past list's page 2, reached with
// Next: Sam's Retrospective, 740, cancelled 17/11/2026 23:15, BOOK-4). Left to later nodes: busy and released
// (check-in, BOOK-7), pending (CON-9, F5), overflow (Tom Hughes, not a demo account; API-4 paging, F6).
const SCREEN = 'my-bookings';
const emptyPage = variant<{ page: unknown }>('empty-bookings').page;

const list = (page: Page) => page.locator('[data-region="booking-list"]');
const cards = (page: Page) => list(page).locator('[data-comp^="booking-card"]');

async function openMine(page: Page) {
  await signedInAs(page, 'Member');
  await page.goto('/bookings');
}

const states: Record<string, Reach> = {
  ready: async (page) => {
    await openMine(page);
    await expect(cards(page)).toHaveCount(9);
  },

  loading: async (page) => {
    const read = await hold(page, api('GET', '/api/bookings'));
    await openMine(page);
    await read.sent;
  },

  empty: async (page) => {
    await answer(page, api('GET', '/api/bookings'), 200, emptyPage);
    await openMine(page);
    await expect(list(page).locator('[data-comp^="empty-state"]')).toBeVisible();
  },

  error: async (page) => {
    await answer(page, api('GET', '/api/bookings'), 500, problem(500, 'Something went wrong'));
    await openMine(page);
    await expect(list(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  cancelled: async (page) => {
    await openMine(page);
    await expect(cards(page)).toHaveCount(9);
    await list(page).locator('[data-comp^="pagination"]').getByRole('link', { name: /^Next/ }).click();
    await expect(cards(page).filter({ hasText: 'Retrospective' })).toHaveCount(1);
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · my-bookings · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// BOOK-6 on the seeded app: the upcoming list is read from today's London date, soonest first; the past list up to
// yesterday's, newest first (api-contract C8.6). The browser is in New York (UX-1), five hours behind London.
test('BOOK-6 · my-bookings · reads upcoming from=2026-11-23 sort=start and past to=2026-11-22 sort=-start, and shows Interview prep first', async ({ page }) => {
  const reads: URL[] = [];
  page.on('request', (r) => {
    const url = new URL(r.url());
    if (r.method() === 'GET' && url.pathname === '/api/bookings') reads.push(url);
  });
  await preparePage(page);
  await states.ready(page);

  const query = reads.map((u) => Object.fromEntries(u.searchParams));
  expect(query.some((q) => q['from'] === '2026-11-23' && q['sort'] === 'start'), JSON.stringify(query)).toBe(true);
  expect(query.some((q) => q['to'] === '2026-11-22' && q['sort'] === '-start'), JSON.stringify(query)).toBe(true);
  await expect(cards(page).first()).toContainText('Interview prep');
  await expect(cards(page).first()).toContainText('23/11/2026');
  await expect(cards(page).first()).toContainText('10:15–11:15');
});

// BOOK-4 on the seeded app: a cancelled booking stays in the history with when, by whom and why.
test('BOOK-4 · my-bookings · Sam’s cancelled Retrospective stays in the past list: Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online', async ({ page }) => {
  await preparePage(page);
  await states.cancelled(page);

  await expect(cards(page).filter({ hasText: 'Retrospective' }))
    .toContainText('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
});
