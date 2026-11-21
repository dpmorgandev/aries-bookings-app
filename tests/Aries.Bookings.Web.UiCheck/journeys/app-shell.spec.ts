import AxeBuilder from '@axe-core/playwright';
import { Page, Response, expect, test } from '@playwright/test';
import { SESSION_KEY, WIDTHS, Width, answer, api, preparePage, signedInAs, waitForStoredSession } from '../support/app';
import {
  THAMES_FREE_SEARCH, apiBookingOf, apiGet, bookLink, boardRoom, openBookFromResults, openFind, priya, requestsTo, sam, seedBooking, thames,
} from '../support/bookings';
import { resource, user } from '../support/fixture';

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

// F11/4 (criteria F11-4.1, F11-4.2; design-system C7): a screen inside the app-shell draws no frame of its own. Every
// signed shell page puts the screen's div.s-stack-loose (div.s-stack-loose s-measure on not-found) straight inside
// main.k-app-shell__main (docs/design/screens/my-bookings/ready.html:29-30, not-found/empty.html:29-30); s-page, the
// same 75rem frame with the same gutters (kit data-assistant.css:99-106, :290-297), is only for a page with no shell,
// on that page's own main (sign-in, kit). Each width is loaded fresh (journeys run at 1440; 390 is set here). Nothing
// here writes: Sam's booking is the one this file's beforeAll made, found by its id; the rest are seed rows.
const VIEWPORTS: Record<Width, { width: number; height: number }> = { 1440: { width: 1440, height: 900 }, 390: { width: 390, height: 844 } };
/** main.k-app-shell__main's padding-left and padding-right at each width: --sp-5 at 48rem and up, --sp-4 below. */
const SHELL_GUTTER: Record<Width, number> = { 1440: 24, 390: 16 };
/** The ids the eight screens' own s-page roots carried before F11/4; none may be in the document. */
const SCREEN_MAIN_IDS = [
  'main-find', 'main-book', 'main-booking', 'main-my-bookings', 'main-not-found', 'main-admin-users', 'main-admin-resources', 'main-admin-resource',
];
const NOT_FOUND_PATH = '/no-such-page';
const ben = user('ben-carter');
const STACK = ['s-stack-loose'];
const NARROW_STACK = ['s-stack-loose', 's-measure'];

/**
 * F11-4.1 on the page as it stands: no s-page anywhere, no screen main id, exactly one main (`mainId`), and the routed
 * screen's first element inside main.k-app-shell__main (through its component host, the one child that is not the
 * router-outlet) a div whose classes are exactly `rootClasses`. Returns one line per problem, prefixed with `where`.
 */
async function shellFrameProblems(page: Page, where: string, mainId: string, rootClasses: string[]): Promise<string[]> {
  const found = await page.evaluate(({ mainId, rootClasses, screenIds }) => {
    const describe = (el: Element) => {
      const id = el.id ? `#${el.id}` : '';
      const cls = (el.getAttribute('class') ?? '').trim().split(/\s+/).filter(Boolean).map((c) => `.${c}`).join('');
      return `${el.tagName.toLowerCase()}${id}${cls}`;
    };
    const problems: string[] = [];
    const framed = [...document.querySelectorAll('.s-page')];
    if (framed.length) problems.push(`elements with class s-page: ${framed.map(describe).join(', ')}`);
    const ids = screenIds.filter((id) => document.getElementById(id) !== null);
    if (ids.length) problems.push(`elements with a screen's own main id: ${ids.map((id) => describe(document.getElementById(id) as Element)).join(', ')}`);
    const mains = [...document.querySelectorAll('main')];
    if (mains.length !== 1) problems.push(`${mains.length} main elements (${mains.map(describe).join(', ')}), not 1`);
    else if (mains[0].id !== mainId) problems.push(`the one main is ${describe(mains[0])}, not id ${mainId}`);
    const shellMain = document.querySelector('main.k-app-shell__main');
    if (!shellMain) {
      problems.push('no main.k-app-shell__main');
      return problems;
    }
    const hosts = [...shellMain.children].filter((el) => el.tagName !== 'ROUTER-OUTLET');
    if (hosts.length !== 1) {
      problems.push(`main.k-app-shell__main holds ${hosts.length} screen hosts (${hosts.map(describe).join(', ')}), not 1`);
      return problems;
    }
    const root = hosts[0].firstElementChild;
    const want = [...rootClasses].sort().join(' ');
    const got = root ? (root.getAttribute('class') ?? '').trim().split(/\s+/).filter(Boolean).sort().join(' ') : '';
    if (!root || root.tagName !== 'DIV' || got !== want) {
      problems.push(`the screen's first element inside main.k-app-shell__main (through ${describe(hosts[0])}) is ${root ? describe(root) : 'nothing'}, not a div whose classes are exactly "${rootClasses.join(' ')}"`);
    }
    return problems;
  }, { mainId, rootClasses, screenIds: SCREEN_MAIN_IDS });
  return found.map((p) => `${where} · ${p}`);
}

/** F11-4.1 on a page with no shell (sign-in, kit): one main, carrying s-page and `mainId`, and no app-shell at all. */
async function ownFrameProblems(page: Page, where: string, mainId: string): Promise<string[]> {
  const found = await page.evaluate((mainId) => {
    const problems: string[] = [];
    const mains = [...document.querySelectorAll('main')];
    if (mains.length !== 1) problems.push(`${mains.length} main elements, not 1`);
    else {
      if (mains[0].id !== mainId) problems.push(`the one main has id "${mains[0].id}", not ${mainId}`);
      if (!mains[0].classList.contains('s-page')) problems.push(`the one main has classes "${mains[0].getAttribute('class') ?? ''}", without s-page`);
    }
    const shell = [...document.querySelectorAll('app-shell, .k-app-shell, .k-app-shell__main, .k-app-shell__bar, [data-comp^="app-shell"]')];
    if (shell.length) problems.push(`app-shell elements: ${shell.map((el) => `${el.tagName.toLowerCase()}.${(el.getAttribute('class') ?? '').trim().replace(/\s+/g, '.')}`).join(', ')}`);
    return problems;
  }, mainId);
  return found.map((p) => `${where} · ${p}`);
}

test('A11Y-1 · app-shell frame · Sam at 1440 and 390 on /find, /bookings, /bookings/<his id>, Book Thames from Find and /no-such-page: no s-page, no main-<screen> id, the screen’s root inside main.k-app-shell__main is div.s-stack-loose (s-stack-loose s-measure on not-found), one main#main-member', async ({ page }) => {
  test.setTimeout(180_000);
  await preparePage(page);
  await signedInAs(page, 'Member');
  const problems: string[] = [];

  for (const width of WIDTHS) {
    await page.setViewportSize(VIEWPORTS[width]);

    await page.goto('/find');
    await expect(page.locator('[data-region="search-form"]'), `/find at ${width}: the search form`).toBeVisible({ timeout: READ_LIMIT });
    problems.push(...await shellFrameProblems(page, `/find at ${width}`, 'main-member', STACK));

    await openSamsBookings(page);
    problems.push(...await shellFrameProblems(page, `/bookings at ${width}`, 'main-member', STACK));

    await page.goto(`/bookings/${ownBookingId}`);
    await expect(page.locator('[data-region="booking-detail"]'), `/bookings/${ownBookingId} at ${width}: GET /api/bookings/${ownBookingId} answered with Sam’s Hampstead booking`)
      .toContainText(OWN_BOOKING.body.title, { timeout: READ_LIMIT });
    problems.push(...await shellFrameProblems(page, `/bookings/<Sam’s Hampstead id> at ${width}`, 'main-member', STACK));

    await openFind(page, THAMES_FREE_SEARCH);
    await expect(bookLink(page, thames.name), `/find at ${width}: the search for 24/11/2026 15:00–16:00 answered with Thames’s Book link`)
      .toBeVisible({ timeout: READ_LIMIT });
    await openBookFromResults(page, thames.name);
    problems.push(...await shellFrameProblems(page, `Book Thames from Find at ${width}`, 'main-member', STACK));

    await page.goto(NOT_FOUND_PATH);
    await expect(page.locator('[data-region="message"]'), `${NOT_FOUND_PATH} at ${width}: the not-found message naming the path`)
      .toContainText(NOT_FOUND_PATH, { timeout: READ_LIMIT });
    problems.push(...await shellFrameProblems(page, `${NOT_FOUND_PATH} at ${width}`, 'main-member', NARROW_STACK));
  }

  expect(problems, 'F11-4.1: Sam’s screens draw no frame of their own inside the shell’s main').toEqual([]);
});

test('A11Y-1 · app-shell frame · Priya at 1440 and 390 on /admin/users, /admin/resources and /admin/resources/<Board Room id>: no s-page, no main-<screen> id, the screen’s root inside main.k-app-shell__main is div.s-stack-loose, one main#main-admin', async ({ page }) => {
  test.setTimeout(120_000);
  await preparePage(page);
  await signedInAs(page, 'Admin');
  const problems: string[] = [];

  for (const width of WIDTHS) {
    await page.setViewportSize(VIEWPORTS[width]);

    await page.goto('/admin/users');
    await expect(page.locator('[data-region="user-table"]'), `/admin/users at ${width}: GET /api/users answered with the seed’s Ben Carter, by his email`)
      .toContainText(ben.email, { timeout: READ_LIMIT });
    problems.push(...await shellFrameProblems(page, `/admin/users at ${width}`, 'main-admin', STACK));

    await priyaOnResources(page);
    problems.push(...await shellFrameProblems(page, `/admin/resources at ${width}`, 'main-admin', STACK));

    await page.goto(`/admin/resources/${boardRoom.id}`);
    await expect(page.locator('[data-region="resource-form"]').getByLabel('Name'), `/admin/resources/${boardRoom.id} at ${width}: GET /api/resources/${boardRoom.id} answered with Board Room`)
      .toHaveValue(boardRoom.name, { timeout: READ_LIMIT });
    problems.push(...await shellFrameProblems(page, `/admin/resources/<Board Room id> at ${width}`, 'main-admin', STACK));
  }

  expect(problems, 'F11-4.1: Priya’s screens draw no frame of their own inside the shell’s main').toEqual([]);
});

test('A11Y-1 · app-shell frame · /sign-in and /kit at 1440 and 390 keep their own frame: one main with s-page and id main-sign-in or main-kit, and no app-shell', async ({ page }) => {
  await preparePage(page);
  const problems: string[] = [];

  for (const width of WIDTHS) {
    await page.setViewportSize(VIEWPORTS[width]);

    await page.goto('/sign-in');
    await expect(page.locator('[data-region="demo-picker"]'), `/sign-in at ${width}: the demo picker`).toBeVisible({ timeout: READ_LIMIT });
    problems.push(...await ownFrameProblems(page, `/sign-in at ${width}`, 'main-sign-in'));

    await page.goto('/kit');
    await expect(page.locator('main'), `/kit at ${width}: the kit sink’s main`).toBeVisible({ timeout: READ_LIMIT });
    problems.push(...await ownFrameProblems(page, `/kit at ${width}`, 'main-kit'));
  }

  expect(problems, 'F11-4.1: the pages with no shell keep their own s-page main').toEqual([]);
});

/**
 * F11-4.2 on the page as it stands: main.k-app-shell__main's padding is `gutter` on both sides, the page-header
 * region's left edge is main's left edge plus its padding-left, and its right edge main's right edge minus its
 * padding-right, each within 0.5 px. Returns one line per problem, prefixed with `where`.
 */
async function headerInsetProblems(page: Page, where: string, gutter: number): Promise<string[]> {
  const m = await page.evaluate(() => {
    const main = document.querySelector('main.k-app-shell__main');
    const headers = [...document.querySelectorAll('[data-region="page-header"]')];
    if (!main || headers.length !== 1) return { main: !!main, headers: headers.length };
    const mb = main.getBoundingClientRect();
    const hb = headers[0].getBoundingClientRect();
    const style = getComputedStyle(main);
    return {
      main: true, headers: 1, mainLeft: mb.left, mainRight: mb.right, padLeft: parseFloat(style.paddingLeft), padRight: parseFloat(style.paddingRight),
      headerLeft: hb.left, headerRight: hb.right,
    };
  });
  if (!m.main) return [`${where} · no main.k-app-shell__main`];
  if (m.mainLeft === undefined || m.mainRight === undefined || m.padLeft === undefined || m.padRight === undefined
    || m.headerLeft === undefined || m.headerRight === undefined) return [`${where} · ${m.headers} page-header regions, not 1`];
  const problems: string[] = [];
  if (m.padLeft !== gutter || m.padRight !== gutter) problems.push(`main.k-app-shell__main's padding is ${m.padLeft} px left and ${m.padRight} px right, not ${gutter} px`);
  const leftInset = m.headerLeft - m.mainLeft;
  const rightInset = m.mainRight - m.headerRight;
  if (Math.abs(leftInset - m.padLeft) > 0.5) problems.push(`the page-header region's left edge is ${leftInset.toFixed(1)} px inside main's left edge, not main's padding-left (${m.padLeft} px)`);
  if (Math.abs(rightInset - m.padRight) > 0.5) problems.push(`the page-header region's right edge is ${rightInset.toFixed(1)} px inside main's right edge, not main's padding-right (${m.padRight} px)`);
  return problems.map((p) => `${where} · ${p}`);
}

test('A11Y-1 · app-shell frame · Sam on /bookings ready at 1440 and 390: the page-header region is inset from main.k-app-shell__main by main’s padding only (24 px, then 16 px), on both sides', async ({ page }) => {
  await preparePage(page);
  await signedInAs(page, 'Member');
  const problems: string[] = [];

  for (const width of WIDTHS) {
    await page.setViewportSize(VIEWPORTS[width]);
    await openSamsBookings(page);
    problems.push(...await headerInsetProblems(page, `/bookings at ${width}`, SHELL_GUTTER[width]));
  }

  expect(problems, 'F11-4.2: the page header sits on the shell’s one frame').toEqual([]);
});

test('A11Y-1 · app-shell frame · Priya on /admin/resources ready at 1440 and 390: the page-header region is inset from main.k-app-shell__main by main’s padding only (24 px, then 16 px), on both sides', async ({ page }) => {
  await preparePage(page);
  const problems: string[] = [];

  for (const width of WIDTHS) {
    await page.setViewportSize(VIEWPORTS[width]);
    await priyaOnResources(page);
    problems.push(...await headerInsetProblems(page, `/admin/resources at ${width}`, SHELL_GUTTER[width]));
  }

  expect(problems, 'F11-4.2: the page header sits on the shell’s one frame').toEqual([]);
});

// Finding F6/5 (criterion F6-5.3): My bookings draws one pager per list, from one #pager template, whenever that list's
// totalCount is over its pageSize (5). Sam's seed holds 4 upcoming and 111 past, so the seeded page draws only the
// Past pager; whether the shared database gives him more than 5 upcoming depends on which journeys ran first (F4/7;
// admin-cancels books and cancels one for him, this file's beforeAll books another). So the upcoming read is answered
// here, page 1 of totalCount 6 at pageSize 5, with Sam's own four seed upcoming rows (838, 819, 836, 832, soonest
// first; the seed has no fifth upcoming row for him); the past read is the real API's 111. Both pagers are then drawn
// in every run order, and axe runs with its default rules (landmark-unique is best-practice, not WCAG-tagged).
const SAMS_SEED_UPCOMING = ['838', '819', '836', '832'].map((n) => seedBooking(`00000000-0000-4000-8000-400000000${n}`));
const UPCOMING_PAGE_OF_SIX = { items: SAMS_SEED_UPCOMING.map((b) => apiBookingOf(b)), page: 1, pageSize: 5, totalCount: 6 };

/** The accessible name (aria-label) of every navigation landmark on the page, in document order. */
const navigationNames = (page: Page) => page.getByRole('navigation').evaluateAll((navs) =>
  navs.map((n) => n.getAttribute('aria-label') ?? `(a ${n.tagName.toLowerCase()} with no aria-label)`));

test('A11Y-1 · F6-5.3 · Sam on /bookings at 1440 with 6 upcoming and 111 past: both pagers drawn, axe finds no landmark-* violation, and the navigation landmarks besides Primary are exactly Upcoming pages and Pages', async ({ page }) => {
  await preparePage(page);
  await signedInAs(page, 'Member');
  await answer(page, api('GET', '/api/bookings', READS.upcoming.query), 200, UPCOMING_PAGE_OF_SIX);
  await openSamsBookings(page);

  const upcomingSection = bookingList(page).locator('section[aria-labelledby="mb-upcoming"]');
  const pastSection = bookingList(page).locator('section[aria-labelledby="mb-past"]');
  await expect(upcomingSection.getByRole('heading', { name: 'Upcoming · 6', exact: true }), 'the Upcoming heading from the answered read').toBeVisible({ timeout: READ_LIMIT });
  await expect(pastSection.getByRole('heading', { name: 'Past · 111', exact: true }), 'the Past heading from the real read').toBeVisible({ timeout: READ_LIMIT });
  await expect(upcomingSection.locator('nav.k-pagination'), 'pagers in the Upcoming section').toHaveCount(1);
  await expect(pastSection.locator('nav.k-pagination'), 'pagers in the Past section').toHaveCount(1);
  await expect(upcomingSection.locator('.k-pagination__summary'), 'the Upcoming pager’s summary').toHaveText('1–5 of 6 upcoming bookings · page 1 of 2');
  await expect(pastSection.locator('.k-pagination__summary'), 'the Past pager’s summary').toHaveText('1–5 of 111 past bookings · page 1 of 23');

  expect(await landmarkViolations(page), 'axe landmark-* violations with both pagers drawn').toEqual([]);
  await expect(primaryNav(page), 'navs named Primary').toHaveCount(1);
  expect((await navigationNames(page)).filter((name) => name !== 'Primary'), 'the navigation landmarks besides Primary, in order')
    .toEqual(['Upcoming pages', 'Pages']);
  await expect(upcomingSection.getByRole('navigation', { name: 'Upcoming pages', exact: true }), 'the Upcoming pager, named Upcoming pages').toHaveCount(1);
  await expect(pastSection.getByRole('navigation', { name: 'Pages', exact: true }), 'the Past pager, named Pages').toHaveCount(1);
});
