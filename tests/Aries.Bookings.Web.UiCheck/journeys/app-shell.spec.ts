import AxeBuilder from '@axe-core/playwright';
import { Page, Response, expect, test } from '@playwright/test';
import { SESSION_KEY, preparePage, signedInAs, waitForStoredSession } from '../support/app';
import { apiGet, priya, requestsTo, sam, seedBooking } from '../support/bookings';
import { resource } from '../support/fixture';

// F11, the app-shell (design-system C7, C10; web-architecture C5, C6), on the seeded app (criteria F4-6.2, F4-6.3,
// F4-6.4). Sam Okafor (the demo Member) on /bookings, Priya Shah (the demo Admin) on /admin/resources, both signed in
// through the real demo picker. The shell is checked by role and name, the way a screen reader meets it: one banner
// (the header outside the main) holding the nav named Primary, the one main holding every data-region, a Sign out
// button. Nothing is answered for the API. This file writes a sign-in and one booking of its own for Sam (the
// beforeAll below), and other journeys write to Sam's My bookings while this file runs (clash-alternative books
// Thames for him, member-books books and cancels Focus Pod 2), on the one shared database in no fixed order. So no
// reach here counts Sam's cards (F11/3): it waits for both GET /api/bookings reads to answer 200 and for the seed's
// first upcoming (838) and first past (774) cards, which no journey can move.
const MEMBER_NAV = ['Find', 'My bookings', 'Activity'];
const ADMIN_NAV = ['Find', 'My bookings', 'All bookings', 'Resources', 'Users', 'Utilisation', 'Activity'];

const banner = (page: Page) => page.getByRole('banner');
const primaryNav = (page: Page) => page.getByRole('navigation', { name: 'Primary' });
const skipLink = (page: Page) => page.getByRole('link', { name: 'Skip to main content' });
const signOut = (page: Page) => banner(page).getByRole('button', { name: 'Sign out' });
const bookingList = (page: Page) => page.locator('[data-region="booking-list"]');
/** The first card's link in the booking list's list named "Upcoming · n" or "Past · n". */
const firstCardLink = (page: Page, list: 'Upcoming' | 'Past') => bookingList(page)
  .getByRole('list', { name: new RegExp(`^${list} · `) }).locator('[data-comp^="booking-card"]').first().locator('a.k-booking-card__link');

// bug2/4: every wait on a real API read has its own limit and names the read, so a stall reads as that read.
const READ_LIMIT = 15_000;

// F11/3: the journeys share one database with each other, in no fixed file order (playwright.config.ts, F4/7), and
// clash-alternative and member-books both book for Sam. So before any test here reads /bookings, this file writes one
// booking of its own for Sam through the API, and every read below meets a list another journey has already written
// to, whichever file ran first. Hampstead, Thu 26/11/2026 16:00–17:00 London (GMT, so 16:00Z), for 2: a slot no
// other journey or parity test uses (Hampstead's seed rows are 819 on 25/11 and 830 on 27/11), after 24/11/2026 so
// the seed's 838 stays first in upcoming, and in the future so 774 stays first in past. The write has a fixed
// Idempotency-Key (api-contract C11), so the beforeAll a restarted worker runs again replays the first 201, the same
// id, and writes nothing twice. It is found by that id, never by its slot or title (playwright.config.ts :54-57); the
// title is its own all the same.
const hampstead = resource('hampstead');
const OWN_BOOKING = {
  key: 'f11-app-shell-sam-hampstead-2026-11-26-1600',
  body: { resourceId: hampstead.id, start: '2026-11-26T16:00:00.000Z', end: '2026-11-26T17:00:00.000Z', attendees: 2, title: 'App-shell order check' },
};
let ownBookingId = '';

test.beforeAll(async ({ browser }) => {
  const context = await browser.newContext({ baseURL: process.env['BASE_URL'], locale: 'en-US', timezoneId: 'America/New_York', colorScheme: 'dark' });
  try {
    const page = await context.newPage();
    await preparePage(page);
    await signedInAs(page, 'Member');
    await page.goto('/sign-in');
    const made = await page.evaluate(async ({ key, body, limit }) => {
      const stored = sessionStorage.getItem('aries.session');
      const token = stored ? (JSON.parse(stored) as { accessToken?: string }).accessToken : undefined;
      if (!token) return { status: -1, text: 'no stored session for Sam to write with' };
      try {
        const response = await fetch('/api/bookings', {
          method: 'POST',
          headers: { Authorization: `Bearer ${token}`, 'X-Client': 'web', 'Content-Type': 'application/json', 'Idempotency-Key': key },
          body: JSON.stringify(body),
          signal: AbortSignal.timeout(limit),
        });
        return { status: response.status, text: await response.text() };
      } catch (e) {
        return { status: 0, text: `POST /api/bookings did not answer within ${limit / 1000} s (${String(e)})` };
      }
    }, { key: OWN_BOOKING.key, body: OWN_BOOKING.body, limit: READ_LIMIT });
    expect(made.status, `POST /api/bookings for Sam, Hampstead 26/11/2026 16:00–17:00, answered ${made.text}`).toBe(201);
    ownBookingId = String((JSON.parse(made.text) as { id?: string }).id ?? '');
    expect(ownBookingId, 'the id of Sam’s Hampstead booking from the 201').not.toBe('');

    const held = await apiGet(page, `/api/bookings/${ownBookingId}`);
    expect(held.status, `GET /api/bookings/${ownBookingId} (Sam’s Hampstead booking) answered`).toBe(200);
    expect((held.body['resource'] as { id?: string } | undefined)?.id, 'Sam’s own booking, found by its id, is on Hampstead').toBe(hampstead.id);
    expect((held.body['bookedFor'] as { id?: string } | undefined)?.id, 'Sam’s own booking, found by its id, is for Sam').toBe(sam.id);
    expect(held.body['status'], 'Sam’s own booking, found by its id, holds its slot').toBe('Active');
    expect(new Date(String(held.body['start'])).toISOString(), 'Sam’s own booking, found by its id, starts 26/11/2026 16:00').toBe(OWN_BOOKING.body.start);
  } finally {
    await context.close();
  }
});

// F11/3: the seed anchors of Sam's two lists. 838 (Focus Pod 1, Mon 23/11/2026 10:15–11:15, 'Interview prep') is his
// first upcoming booking and 774 (Kew, Fri 20/11/2026 17:30–18:30) his latest past one. Every journey books on or
// after 24/11/2026 and none writes a past booking, so whatever has been booked for Sam, these two stay first.
const FIRST_UPCOMING = seedBooking('00000000-0000-4000-8000-400000000838');
const FIRST_PAST = seedBooking('00000000-0000-4000-8000-400000000774');

// My bookings' two reads at the design now (Mon 23/11/2026, London): upcoming from today by start, past to yesterday
// by start descending.
const READS = {
  upcoming: { query: { from: '2026-11-23', sort: 'start' }, name: 'GET /api/bookings upcoming (from=2026-11-23, sort=start)' },
  past: { query: { to: '2026-11-22', sort: '-start' }, name: 'GET /api/bookings past (to=2026-11-22, sort=-start)' },
} as const;

/** Waits at most READ_LIMIT for one of My bookings' reads to answer; past that, an error naming the read (bug2/4). */
function bookingsRead(page: Page, read: (typeof READS)[keyof typeof READS]): Promise<Response> {
  return page.waitForResponse((r) => {
    const url = new URL(r.url());
    return r.request().method() === 'GET' && url.pathname === '/api/bookings'
      && Object.entries(read.query).every(([k, v]) => url.searchParams.get(k) === v);
  }, { timeout: READ_LIMIT }).catch((e: unknown) => {
    const why = e instanceof Error ? e.message.split('\n')[0] : String(e);
    throw new Error(`${read.name} did not answer within ${READ_LIMIT / 1000} s at ${page.url()} (${why})`);
  });
}

/** Opens /bookings (already signed in as Sam) and waits until it is ready and his: both reads answered 200, the
 * seed's 838 first in Upcoming and 774 first in Past. No card total (F11/3). */
async function openSamsBookings(page: Page) {
  const upcoming = bookingsRead(page, READS.upcoming);
  const past = bookingsRead(page, READS.past);
  await page.goto('/bookings');
  expect((await upcoming).status(), `${READS.upcoming.name} status`).toBe(200);
  expect((await past).status(), `${READS.past.name} status`).toBe(200);
  await expect(firstCardLink(page, 'Upcoming'), `the first Upcoming card on Sam’s /bookings is the seed’s ${FIRST_UPCOMING.id}`)
    .toHaveAttribute('href', `/bookings/${FIRST_UPCOMING.id}`, { timeout: READ_LIMIT });
  await expect(firstCardLink(page, 'Past'), `the first Past card on Sam’s /bookings is the seed’s ${FIRST_PAST.id}`)
    .toHaveAttribute('href', `/bookings/${FIRST_PAST.id}`, { timeout: READ_LIMIT });
}

/** Sam on /bookings, ready: both GET /api/bookings reads answered 200, the seed's 838 and 774 first in their lists. */
async function samOnMyBookings(page: Page) {
  await signedInAs(page, 'Member');
  await openSamsBookings(page);
}

/** Priya on /admin/resources, ready: GET /api/resources answered, the van's plate in the table. */
async function priyaOnResources(page: Page) {
  await signedInAs(page, 'Admin');
  await page.goto('/admin/resources');
  await expect(page.locator('[data-region="resource-table"]'), 'GET /api/resources answered and the seed’s van listed by its plate')
    .toContainText(resource('van').plate ?? '', { timeout: READ_LIMIT });
}

/** Every data-region that is not inside the page's one main, by id. */
const regionsOutsideMain = (page: Page) => page.evaluate(() => {
  const main = document.querySelector('main');
  return [...document.querySelectorAll('[data-region]')].filter((r) => !main?.contains(r)).map((r) => r.getAttribute('data-region'));
});

/** axe with every rule it runs by default (the landmark rules are best-practice, not WCAG-tagged): its landmark-* lines. */
async function landmarkViolations(page: Page): Promise<string[]> {
  const result = await new AxeBuilder({ page }).analyze();
  return result.violations.filter((v) => v.id.startsWith('landmark')).map((v) => `${v.id}: ${v.nodes.map((n) => n.target.join(' ')).join(', ')}`);
}

async function expectOneShellAroundTheScreen(page: Page) {
  await expect(page.getByRole('main'), 'main landmarks').toHaveCount(1);
  expect(await page.locator('[data-region]').count(), 'the screen’s data-regions').toBeGreaterThan(0);
  expect(await regionsOutsideMain(page), 'data-regions outside the one main').toEqual([]);
  await expect(banner(page), 'banner landmarks (a header outside the main)').toHaveCount(1);
  await expect(primaryNav(page), 'navs named Primary').toHaveCount(1);
  await expect(banner(page).getByRole('navigation', { name: 'Primary' }), 'the Primary nav inside the banner').toHaveCount(1);
  expect(await landmarkViolations(page), 'axe landmark-* violations').toEqual([]);
}

/** The Primary nav's links as [name, aria-current]. */
const navState = (page: Page) => primaryNav(page).getByRole('link').evaluateAll((links) =>
  links.map((a) => [(a.textContent ?? '').replace(/\s+/g, ' ').trim(), a.getAttribute('aria-current')]));

test('A11Y-1 · app-shell · Sam on /bookings at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation', async ({ page }) => {
  await preparePage(page);
  await samOnMyBookings(page);

  await expectOneShellAroundTheScreen(page);
});

test('A11Y-1 · app-shell · Priya on /admin/resources at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation', async ({ page }) => {
  await preparePage(page);
  await priyaOnResources(page);

  await expectOneShellAroundTheScreen(page);
});

test('USER-2 · app-shell · Sam on /bookings: the Primary nav is exactly Find, My bookings, Activity with My bookings current, the header reads "Sam Okafor · Member", and there is a Sign out button', async ({ page }) => {
  await preparePage(page);
  await samOnMyBookings(page);

  expect(await navState(page), 'the Primary nav’s links and aria-current').toEqual(MEMBER_NAV.map((name) => [name, name === 'My bookings' ? 'page' : null]));
  await expect(banner(page).getByText(`${sam.name} · Member`, { exact: true }), 'the signed-in user and role').toBeVisible();
  await expect(signOut(page), 'the Sign out button').toBeVisible();
});

test('USER-2 · app-shell · Priya on /admin/resources: the Primary nav is exactly Find, My bookings, All bookings, Resources, Users, Utilisation, Activity with Resources current, the header reads "Priya Shah · Admin", and there is a Sign out button', async ({ page }) => {
  await preparePage(page);
  await priyaOnResources(page);

  expect(await navState(page), 'the Primary nav’s links and aria-current').toEqual(ADMIN_NAV.map((name) => [name, name === 'Resources' ? 'page' : null]));
  await expect(banner(page).getByText(`${priya.name} · Admin`, { exact: true }), 'the signed-in user and role').toBeVisible();
  await expect(signOut(page), 'the Sign out button').toBeVisible();
});

test('A11Y-1 · app-shell · Sam on /bookings at 390: Tab from the top focuses the skip link, Enter moves focus to the shell’s main, and the next Tab reaches the booking list’s first control, not a nav link', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await preparePage(page);
  await samOnMyBookings(page);

  // F3/5: the Tab starts from the top of the document, not where loading left focus.
  await page.evaluate(() => {
    (document.activeElement as HTMLElement | null)?.blur?.();
    const start = document.createElement('span');
    start.tabIndex = -1;
    document.body.prepend(start);
    start.focus({ preventScroll: true });
    start.remove();
  });
  await page.keyboard.press('Tab');
  await expect(skipLink(page), 'the first Tab from the top').toBeFocused();

  await page.keyboard.press('Enter');
  await expect(page.getByRole('main'), 'focus after Enter on the skip link').toBeFocused();

  await page.keyboard.press('Tab');
  const next = await page.evaluate(() => {
    const el = document.activeElement;
    const list = document.querySelector('[data-region="booking-list"]');
    const first = list?.querySelector('a[href], button:not([disabled]), input:not([type="hidden"]):not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])') ?? null;
    return {
      focused: el ? `${el.tagName.toLowerCase()} "${(el.textContent ?? '').replace(/\s+/g, ' ').trim().slice(0, 60)}"` : 'nothing',
      inNav: !!el?.closest('nav[aria-label="Primary"]'),
      isFirstInList: first !== null && el === first,
      href: el?.getAttribute('href') ?? null,
    };
  });
  expect(next.inNav, `the Tab after the skip link reached ${next.focused}, in the Primary nav`).toBe(false);
  expect(next.isFirstInList, `the Tab after the skip link reached ${next.focused}, not the booking list’s first control`).toBe(true);
  // F11-3.1: with this reach, the booking list's first control is the seed's 838 card's link.
  expect(next.href, `the Tab after the skip link reached ${next.focused}, not the 838 card’s link`).toBe(`/bookings/${FIRST_UPCOMING.id}`);
});

test('USER-2 · app-shell · Sam signs out from /bookings: sessionStorage holds no session, /sign-in draws no shell, and /bookings then redirects to /sign-in?returnUrl=%2Fbookings with no GET /api/bookings sent', async ({ page }) => {
  await preparePage(page);
  // His own demo-picker sign-in on this page (not signedInAs, whose init script would put the session back on the
  // next page load and so hide a sign-out that did not clear it).
  await page.goto('/sign-in');
  await page.locator('[data-region="demo-picker"]').getByRole('button', { name: /Sign in as Member/ }).click();
  await waitForStoredSession(page, 'Member');
  await openSamsBookings(page);

  await expect(signOut(page), 'the Sign out button in the banner on /bookings').toBeVisible({ timeout: 5_000 });
  await signOut(page).click();

  await expect(page, 'Sign out goes to /sign-in').toHaveURL('/sign-in');
  expect(await page.evaluate((key) => sessionStorage.getItem(key), SESSION_KEY), 'sessionStorage aries.session after Sign out').toBeNull();
  await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
  await expect(skipLink(page), 'the skip link on /sign-in').toHaveCount(0);
  await expect(banner(page), 'a banner on /sign-in').toHaveCount(0);
  await expect(primaryNav(page), 'the Primary nav on /sign-in').toHaveCount(0);
  await expect(page.getByRole('button', { name: 'Sign out' }), 'Sign out on /sign-in').toHaveCount(0);

  const reads = requestsTo(page, 'GET', '/api/bookings');
  await page.goto('/bookings');

  await expect(page, '/bookings after Sign out').toHaveURL('/sign-in?returnUrl=%2Fbookings');
  await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
  expect(reads.map((r) => r.url()), 'GET /api/bookings sent after Sign out').toEqual([]);
});
