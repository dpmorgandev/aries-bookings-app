import { Page, expect, test } from '@playwright/test';
import { signedInAsSeedUser } from '../support/accounts';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { apiBookingOf, requestsTo } from '../support/bookings';
import { seed, variant } from '../support/fixture';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/my-bookings, F4 region: booking-list (BOOK-6, BOOK-4, UX-1). Sam Okafor, the demo member, reads
// his own bookings from the seeded app: four upcoming (from Mon 23/11/2026, soonest first) and 111 past, five a page,
// newest first. States taken: ready, loading, error (a 500 the seeded app can't give), empty (variant
// empty-bookings: a member with no bookings is not in the seed), cancelled (the past list's page 2, reached with
// Next: Sam's Retrospective, 740, cancelled 17/11/2026 23:15, BOOK-4). Left to later nodes: pending (CON-9, F5),
// overflow (Tom Hughes, not a demo account; API-4 paging, F6).
// F8 region: check-in (BOOK-7; signed in ready, busy, released). Ready is F4's reach, unchanged: at the design now
// (10:00) Sam's seeded 838 (Focus Pod 1, 10:15) is inside its window, so the region is drawn from the real API. Busy:
// the same, with Check in to Focus Pod 1 pressed and the POST held at this worker's sink, so 838 is never checked in.
// Released: Maya Chen (not a demo account; the seed's email sign-in) reads her own lists from the real API; her past
// page 1 holds 770 (Thames, Fri 20/11/2026 10:15–12:15), which the seed released at 10:30. Nothing is routed.
const SCREEN = 'my-bookings';
const emptyPage = variant<{ page: unknown }>('empty-bookings').page;

const list = (page: Page) => page.locator('[data-region="booking-list"]');
const cards = (page: Page) => list(page).locator('[data-comp^="booking-card"]');

async function openMine(page: Page) {
  await signedInAs(page, 'Member');
  await page.goto('/bookings');
}

// --- F8 (BOOK-7) ---------------------------------------------------------------------------------------------------

/** Seed 838: Focus Pod 1, Mon 23/11/2026 10:15–11:15, Sam Okafor's Interview prep; never checked in by a test. */
const SAMS_INTERVIEW_PREP = '00000000-0000-4000-8000-400000000838';
/** Seed 770: Thames, Fri 20/11/2026 10:15–12:15, Maya Chen's Sprint planning, released by the seed at 10:30. */
const MAYAS_RELEASED = '00000000-0000-4000-8000-400000000770';

const checkInRegion = (page: Page) => page.locator('[data-region="check-in"]');
const checkInOf = (id: string) => api('POST', `/api/bookings/${id}/check-in`);
const cardOf = (page: Page, id: string) => cards(page).filter({ has: page.locator(`a[href="/bookings/${id}"]`) });

/** Maya Chen's /bookings, through the seed's email sign-in. */
async function openMayas(page: Page) {
  await signedInAsSeedUser(page, 'maya-chen');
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

  busy: async (page) => {
    await openMine(page);
    await expect(cards(page)).toHaveCount(9);
    const post = await hold(page, checkInOf(SAMS_INTERVIEW_PREP));
    await checkInRegion(page).getByRole('button', { name: 'Check in to Focus Pod 1', exact: true }).click();
    await post.sent;
    await expect(checkInRegion(page).getByRole('button', { name: 'Checking in…', exact: true })).toBeDisabled();
  },

  released: async (page) => {
    await openMayas(page);
    await expect(cards(page)).toHaveCount(8);
    await expect(checkInRegion(page)).toContainText('Released');
  },
};

parityTests(SCREEN, states);

// F4/6, David's ruling of 2026-11-19: F4 left the loading state's focus line ("nothing took focus": the screen has
// nothing to focus until the read answers) to the app-shell node. F11 (criterion F4-6.1) removes that exception: the
// shell's "Skip to main content" link takes the first Tab in every state, loading included, and every line of every
// state fails the test.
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

// BOOK-4 on the seeded app: a cancelled booking stays in the history with when, by whom and why. The read is the real
// API's, unfilled (F4/5, criterion F4-5.3).
test('BOOK-4 · my-bookings · Sam’s cancelled Retrospective stays in the past list: Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online', async ({ page }) => {
  await preparePage(page);
  await openPastPageTwo(page);

  await expect(cards(page).filter({ hasText: 'Retrospective' }))
    .toContainText('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
});

// BOOK-7 on the seeded app (F8): at 10:00 Sam's 838 (10:15) is the one booking of his inside the check-in window (from
// 15 min before the start to 15 min after it, api-contract C8.6.1.1). The region says so in the signed ready words. The
// expectParity checks do not read these words (they are no message line, e2e C1.7), so this test does.
test('BOOK-7 · my-bookings · at 10:00 Sam’s 838 is the one booking offered check-in: Check in to Focus Pod 1, with the signed check-in line', async ({ page }) => {
  await preparePage(page);
  await states.ready(page);

  const region = checkInRegion(page);
  await expect(region).toHaveAttribute('data-req', 'BOOK-7');
  await expect(region.getByRole('button', { name: /^Check in to / })).toHaveCount(1);
  await expect(region.getByRole('button', { name: 'Check in to Focus Pod 1', exact: true })).toBeEnabled();
  await expect(region).toContainText(
    'Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in yet. If you don’t check in within 15 min of the start, the booking is released.');
});

// David's ruling, 2026-11-22, "Data decides": the check-in region shows for every qualifying row in every state. The
// cancelled state (F4's reach, unchanged: Sam's past page 2) still lists 838 in Upcoming, so it is offered check-in
// there too. expectParity does not check the region in cancelled (screen.json does not list it there), so this does.
test('BOOK-7 · my-bookings · data decides: on the cancelled state Sam’s 838 still offers Check in to Focus Pod 1, with the signed check-in line', async ({ page }) => {
  await preparePage(page);
  await states.cancelled(page);

  const region = checkInRegion(page);
  await expect(region).toHaveCount(1);
  await expect(region).toHaveAttribute('data-req', 'BOOK-7');
  await expect(region.getByRole('button', { name: /^Check in to / })).toHaveCount(1);
  await expect(region.getByRole('button', { name: 'Check in to Focus Pod 1', exact: true })).toBeEnabled();
  await expect(region).toContainText('Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in yet.');
});

// UX-2 and BOOK-7: a double click sends one check-in, held at the sink so the seeded 838 is never checked in (bug1).
// api-contract C8.6 gives the route no body and C11 does not list it, so no Idempotency-Key. No optimistic change: the
// line still says Not checked in yet. while the POST is in flight.
test('UX-2 · my-bookings · a double click on Check in to Focus Pod 1 sends one POST /api/bookings/838/check-in, with no body and no Idempotency-Key; the button is busy', async ({ page }) => {
  const posts = requestsTo(page, 'POST', /^\/api\/bookings\/[^/]+\/check-in$/);
  await preparePage(page);
  await openMine(page);
  await expect(cards(page)).toHaveCount(9);
  const post = await hold(page, checkInOf(SAMS_INTERVIEW_PREP));
  await checkInRegion(page).getByRole('button', { name: 'Check in to Focus Pod 1', exact: true }).dblclick();
  await post.sent;

  const busy = checkInRegion(page).getByRole('button', { name: 'Checking in…', exact: true });
  await expect(busy).toBeDisabled();
  await expect(busy).toHaveAttribute('aria-busy', 'true');
  await expect(checkInRegion(page)).toContainText('Not checked in yet.');
  expect(posts.map((r) => new URL(r.url()).pathname), 'check-in POSTs').toStrictEqual([`/api/bookings/${SAMS_INTERVIEW_PREP}/check-in`]);
  expect(posts[0].postData(), 'the check-in POST body').toBeNull();
  expect(posts[0].headers()['idempotency-key'], 'an Idempotency-Key header').toBeUndefined();
});

// BOOK-7 auto-release on the seeded app: the real API's past list for Maya holds 770 as api-contract C8.6.1.4 puts it
// (status Cancelled, releasedAt the seed's release instant, no cancellation fields), and the screen tells it from a
// cancellation by releasedAt alone: the card's "Released 10:30: not checked in." and the region's signed line.
test('BOOK-7 · my-bookings · Maya’s 770, released at 10:30 by the seed, reads Released 10:30: not checked in. on its card and the signed released line in check-in', async ({ page }) => {
  await preparePage(page);
  const past = page.waitForResponse((r) => {
    const url = new URL(r.url());
    return r.request().method() === 'GET' && url.pathname === '/api/bookings' && url.searchParams.get('sort') === '-start';
  });
  await states.released(page);

  const body = (await (await past).json()) as { items: Record<string, unknown>[] };
  const sent = body.items.find((item) => item['id'] === MAYAS_RELEASED);
  expect(sent, 'the past read holds 770').toBeDefined();
  expect(sent?.['status']).toBe('Cancelled');
  expect(sent?.['releasedAt']).toBe('2026-11-20T10:30:00Z');
  expect(sent?.['cancelledAt']).toBeNull();
  const card = cardOf(page, MAYAS_RELEASED);
  await expect(card).toHaveCount(1);
  await expect(card).toHaveAttribute('data-comp', 'booking-card · pattern · released');
  await expect(card).toContainText('Released 10:30: not checked in.');
  await expect(card.locator('.k-status-tag')).toHaveText('Released');
  const region = checkInRegion(page);
  await expect(region).toContainText('Thames · Fri 20/11/2026 · 10:15–12:15. Released 10:30: not checked in within 15 min of the start.');
  await expect(region.locator('[data-comp^="status-tag"]')).toHaveText('Released');
  await expect(region.getByRole('button', { name: /^Check in to / })).toHaveCount(0);
});
