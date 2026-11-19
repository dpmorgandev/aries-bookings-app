import { Page, expect, test } from '@playwright/test';
import { WIDTHS, answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { apiBookingOf } from '../support/bookings';
import { seed, variant } from '../support/fixture';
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

/** Sam's past list, page 2 (Next from page 1), as the real API sends it: his Retrospective, 740, is on it. */
async function openPastPageTwo(page: Page) {
  await openMine(page);
  await expect(cards(page)).toHaveCount(9);
  await list(page).locator('[data-comp^="pagination"]').getByRole('link', { name: /^Next/ }).click();
  await expect(cards(page).filter({ hasText: 'Retrospective' })).toHaveCount(1);
}

// The past list's page-2 read (api-contract C8.6: up to yesterday's London date, newest first).
const pastPageTwo = api('GET', '/api/bookings', { to: '2026-11-22', sort: '-start', page: '2' });
// The signed cancelled page's cards, in order: 740 Retrospective, 717 Budget review, 698 Supplier meeting, 813 Client
// visit, 688 Design review.
const CANCELLED_PAGE_IDS = ['740', '717', '698', '813', '688'].map((n) => `00000000-0000-4000-8000-400000000${n}`);

type ApiItem = Record<string, unknown>;
interface ApiPage { items: ApiItem[]; totalCount: number }

/** The page with every item's `catering` left out, so two bodies compare on everything else. */
function withoutCatering(body: ApiPage): unknown {
  return {
    ...body,
    items: body.items.map((item) => {
      const rest = { ...item };
      delete rest['catering'];
      return rest;
    }),
  };
}

/** seed.json's catering line of booking `id`, as api-contract C9 shapes it (support/bookings.ts apiBookingOf). */
function seedCateringOf(id: unknown): unknown {
  const row = seed.bookings.find((b) => b.id === id);
  return row ? apiBookingOf(row).catering : null;
}

// F4/5 (criteria F4-5.1, F4-5.2): F4's API sends catering null, by David's ruling of 2026-11-19 (catering lines are
// seeded with RES-4's tables, not in F4). The signed cancelled state names two catering lines (Vegan lunch box · 4 on
// 698, Fruit bowl · 4 on 717). So the past list's page-2 read still goes to the real seeded API, and before the page
// sees it only items[].catering is filled from seed.json's row of the same id. Every other field, the order and
// totalCount stay the API's own, and the reach checks that. The node that seeds catering lines removes this fill and
// reads catering from the real API.
async function fillPastPageTwoCateringFromSeed(page: Page): Promise<{ api: ApiPage | null }> {
  const fromApi: { api: ApiPage | null } = { api: null };
  await page.route((url) => url.pathname === '/api/bookings', async (route) => {
    const request = route.request();
    if (!pastPageTwo(new URL(request.url()), request)) return route.fallback();
    const response = await route.fetch();
    const body = (await response.json()) as ApiPage;
    fromApi.api = body;
    await route.fulfill({ response, json: { ...body, items: body.items.map((item) => ({ ...item, catering: seedCateringOf(item['id']) })) } });
  });
  return fromApi;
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
    const fromApi = await fillPastPageTwoCateringFromSeed(page);
    const received = page.waitForResponse((r) => pastPageTwo(new URL(r.url()), r.request()));
    await openPastPageTwo(page);

    const seen = (await (await received).json()) as ApiPage;
    const api = fromApi.api;
    expect(api, 'the real API answered the past list’s page-2 read').not.toBeNull();
    if (!api) return;
    expect(seen.items.map((item) => item['id']), 'the page-2 items, in order').toEqual(CANCELLED_PAGE_IDS);
    expect(seen.totalCount, 'totalCount is the API’s own').toBe(api.totalCount);
    expect(withoutCatering(seen), 'every field but items[].catering is the API’s own').toEqual(withoutCatering(api));
    expect(seen.items.map((item) => item['catering']), 'items[].catering is seed.json’s').toEqual(api.items.map((item) => seedCateringOf(item['id'])));
  },
};

parityTests(SCREEN, states);

// F4/6, David's ruling of 2026-11-19: the app-shell (skip link, header, nav) is a new node before F5, and F4 leaves
// the my-bookings loading state's focus line to it. In that state the screen has nothing to focus until the read
// answers, and the shell's skip link is what will take the first Tab. So exactly these lines are left out, by name;
// every other axe, target and focus line of every state, loading included, still fails the test. The app-shell
// node removes this exception.
const LEFT_TO_THE_APP_SHELL_NODE = WIDTHS.map((width) => `${SCREEN} · loading · ${width} · focus: nothing took focus`);

test('A11Y-1 · my-bookings · axe', async ({ context }) => {
  const problems = await accessibilityOfEveryState(context, SCREEN, states);
  expect(problems.filter((line) => !LEFT_TO_THE_APP_SHELL_NODE.includes(line))).toEqual([]);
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

// BOOK-4 on the seeded app: a cancelled booking stays in the history with when, by whom and why. The read is the real
// API's, unfilled (F4/5, criterion F4-5.3).
test('BOOK-4 · my-bookings · Sam’s cancelled Retrospective stays in the past list: Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online', async ({ page }) => {
  await preparePage(page);
  await openPastPageTwo(page);

  await expect(cards(page).filter({ hasText: 'Retrospective' }))
    .toContainText('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
});
