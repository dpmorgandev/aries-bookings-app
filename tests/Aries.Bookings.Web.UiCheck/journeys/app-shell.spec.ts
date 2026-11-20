import AxeBuilder from '@axe-core/playwright';
import { Page, expect, test } from '@playwright/test';
import { SESSION_KEY, preparePage, signedInAs, waitForStoredSession } from '../support/app';
import { priya, requestsTo, sam } from '../support/bookings';
import { resource } from '../support/fixture';

// F11, the app-shell (design-system C7, C10; web-architecture C5, C6), on the seeded app (criteria F4-6.2, F4-6.3,
// F4-6.4). Sam Okafor (the demo Member) on /bookings, Priya Shah (the demo Admin) on /admin/resources, both signed in
// through the real demo picker. The shell is checked by role and name, the way a screen reader meets it: one banner
// (the header outside the main) holding the nav named Primary, the one main holding every data-region, a Sign out
// button. Nothing is answered for the API; nothing is written but a sign-in.
const MEMBER_NAV = ['Find', 'My bookings', 'Activity'];
const ADMIN_NAV = ['Find', 'My bookings', 'All bookings', 'Resources', 'Users', 'Utilisation', 'Activity'];

const banner = (page: Page) => page.getByRole('banner');
const primaryNav = (page: Page) => page.getByRole('navigation', { name: 'Primary' });
const skipLink = (page: Page) => page.getByRole('link', { name: 'Skip to main content' });
const signOut = (page: Page) => banner(page).getByRole('button', { name: 'Sign out' });
const bookingCards = (page: Page) => page.locator('[data-region="booking-list"] [data-comp^="booking-card"]');

// bug2/4: every wait on a real API read has its own limit and names the read, so a stall reads as that read.
const READ_LIMIT = 15_000;

/** Sam on /bookings, ready: GET /api/bookings (upcoming and past) answered, his nine cards drawn. */
async function samOnMyBookings(page: Page) {
  await signedInAs(page, 'Member');
  await page.goto('/bookings');
  await expect(bookingCards(page), 'GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn')
    .toHaveCount(9, { timeout: READ_LIMIT });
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
    };
  });
  expect(next.inNav, `the Tab after the skip link reached ${next.focused}, in the Primary nav`).toBe(false);
  expect(next.isFirstInList, `the Tab after the skip link reached ${next.focused}, not the booking list’s first control`).toBe(true);
});

test('USER-2 · app-shell · Sam signs out from /bookings: sessionStorage holds no session, /sign-in draws no shell, and /bookings then redirects to /sign-in?returnUrl=%2Fbookings with no GET /api/bookings sent', async ({ page }) => {
  await preparePage(page);
  // His own demo-picker sign-in on this page (not signedInAs, whose init script would put the session back on the
  // next page load and so hide a sign-out that did not clear it).
  await page.goto('/sign-in');
  await page.locator('[data-region="demo-picker"]').getByRole('button', { name: /Sign in as Member/ }).click();
  await waitForStoredSession(page, 'Member');
  await page.goto('/bookings');
  await expect(bookingCards(page), 'GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn')
    .toHaveCount(9, { timeout: READ_LIMIT });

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
