import AxeBuilder from '@axe-core/playwright';
import { Browser, Page, Request, Route, expect } from '@playwright/test';
import { DESIGN_NOW } from './fixture';
import { assertSecureContext } from './secure-context';

// Reaching a state on the seeded app (e2e C1): sign in through the demo picker, pin the browser clock to the design
// "now" the server runs at (Clock:FixedNow), and hold or answer the one call a state needs.

export type Role = 'Admin' | 'Member';
export const SESSION_KEY = 'aries.session';
export const WIDTHS = [1440, 390] as const;
export type Width = (typeof WIDTHS)[number];

const contextOptions = {
  baseURL: process.env['BASE_URL'],
  locale: 'en-US',
  timezoneId: 'America/New_York',
  colorScheme: 'dark' as const,
};

/** Every page starts at the design now, so a session's `expiresAt` reads as the server meant it. */
export async function preparePage(page: Page) {
  await page.clock.setFixedTime(new Date(DESIGN_NOW));
}

// One demo sign-in per role per worker (the demo route is rate-limited, api-contract C3.8); each page then starts
// with that worker's stored session, the opaque value the app itself wrote under `aries.session`.
const sessions = new Map<Role, string>();

async function signInThroughPicker(browser: Browser, role: Role): Promise<string> {
  const context = await browser.newContext(contextOptions);
  try {
    const page = await context.newPage();
    await preparePage(page);
    await page.goto('/sign-in');
    await assertSecureContext(page);
    await page.locator('[data-region="demo-picker"]').getByRole('button', { name: new RegExp(`Sign in as ${role}`) }).click();
    const stored = await waitForStoredSession(page, role, 10_000);
    expect(stored, `the demo picker signed in as ${role}`).toBeTruthy();
    return stored;
  } finally {
    await context.close();
  }
}

/**
 * F3/2: waits at most `timeoutMs` for the app to store `aries.session` after a demo-picker click and returns the
 * stored value; past that it throws one error saying the demo picker did not store a session for `role`, so a
 * sign-in fault reads as that error and not as a test (or axe) timeout.
 */
export async function waitForStoredSession(page: Page, role: Role, timeoutMs = 10_000): Promise<string> {
  try {
    const handle = await page.waitForFunction((key) => sessionStorage.getItem(key), SESSION_KEY, { timeout: timeoutMs });
    return (await handle.jsonValue()) as string;
  } catch (e) {
    const why = e instanceof Error ? e.message.split('\n')[0] : String(e);
    throw new Error(`the demo picker did not store a session for ${role} within ${timeoutMs / 1000} s at ${page.url()} (${why})`);
  }
}

/** Starts `page` signed in as `role`, through the real demo picker once per worker. */
export async function signedInAs(page: Page, role: Role) {
  let stored = sessions.get(role);
  if (!stored) {
    const browser = page.context().browser();
    if (!browser) throw new Error('no browser to sign in with');
    stored = await signInThroughPicker(browser, role);
    sessions.set(role, stored);
  }
  await page.addInitScript(([key, value]) => {
    if (sessionStorage.getItem(key) === null) sessionStorage.setItem(key, value);
  }, [SESSION_KEY, stored] as const);
}

type Matcher = (url: URL, request: Request) => boolean;

export const api = (method: string, path: string | RegExp, query: Record<string, string> = {}): Matcher => (url, request) =>
  request.method() === method &&
  (typeof path === 'string' ? url.pathname === path : path.test(url.pathname)) &&
  Object.entries(query).every(([k, v]) => url.searchParams.get(k) === v);

/** Holds every request that matches, unanswered, so the screen stays in flight (busy and loading states). Resolves
 * once the first one has been sent. The held requests are dropped when the page closes. */
export async function hold(page: Page, matches: Matcher): Promise<{ sent: Promise<Request> }> {
  let markSent: (r: Request) => void = () => undefined;
  const sent = new Promise<Request>((resolve) => (markSent = resolve));
  await page.route((url) => url.pathname.startsWith('/api/'), async (route: Route) => {
    const request = route.request();
    if (!matches(new URL(request.url()), request)) return route.fallback();
    markSent(request);
    // Never answered: the test ends with the request in flight.
  });
  return { sent };
}

/** Answers every request that matches with `status` and `body` (states the seeded app can't show by itself:
 * an empty list, a failed load, a refusal for a role, a write that would change the shared database). */
export async function answer(page: Page, matches: Matcher, status: number, body: unknown) {
  await page.route((url) => url.pathname.startsWith('/api/'), async (route: Route) => {
    const request = route.request();
    if (!matches(new URL(request.url()), request)) return route.fallback();
    await route.fulfill({
      status,
      contentType: status >= 400 ? 'application/problem+json' : 'application/json',
      headers: { 'Cache-Control': 'no-store' },
      body: JSON.stringify(body),
    });
  });
}

/** A problem body as api-contract C2 shapes it; the trace ID is the signed pages' (`00-design-fixture`). */
export const problem = (status: number, title: string, extra: Record<string, unknown> = {}) =>
  ({ type: extra['ruleId'] ? `/problems/${String(extra['ruleId']).toLowerCase()}` : '/problems/server-error', title, status, traceId: '00-design-fixture', ...extra });

/** e2e C1, A11Y-1: axe at WCAG 2.2 AA, every pointer target at least 24 × 24 px, and a Tab shows a visible focus
 * outline. Returns the problems found, one line each, so one test can report every state and width at once. */
export async function accessibilityProblems(page: Page, where: string): Promise<string[]> {
  const found: string[] = [];
  const result = await new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa']).analyze();
  for (const v of result.violations) found.push(`${where} · axe ${v.id}: ${v.nodes.map((n) => n.target.join(' ')).join(', ')}`);

  const small = await page.evaluate(() => {
    const interactive = 'a[href], button, input:not([type="hidden"]), select, textarea, summary, [role="button"], [role="link"], [role="checkbox"], [role="option"], [tabindex]:not([tabindex="-1"])';
    return [...document.querySelectorAll<HTMLElement>(interactive)]
      .filter((el) => el.checkVisibility({ checkOpacity: false, checkVisibilityCSS: true }))
      .map((el) => ({ el, box: el.getBoundingClientRect() }))
      .filter(({ box }) => box.width > 0 && box.height > 0 && (box.width < 24 || box.height < 24))
      .map(({ el, box }) => `${el.tagName.toLowerCase()}${el.id ? '#' + el.id : ''} "${(el.textContent ?? el.getAttribute('aria-label') ?? '').trim().slice(0, 40)}" ${Math.round(box.width)}×${Math.round(box.height)}`);
  });
  for (const s of small) found.push(`${where} · target under 24 × 24 px: ${s}`);

  // e2e C1, "a Tab from the top" (F3/5): put the sequential focus starting point back at the start of the document, so
  // the Tab measures the page and not where the state's last click left focus. A marker that can take focus only by
  // script goes in first in body, takes focus and is removed; focus falls back to body and the starting point stays
  // at the top, so the one Tab goes to the first focusable element (or out of a page that has none).
  await page.evaluate(() => {
    (document.activeElement as HTMLElement | null)?.blur?.();
    const start = document.createElement('span');
    start.tabIndex = -1;
    document.body.prepend(start);
    start.focus({ preventScroll: true });
    start.remove();
  });
  await page.keyboard.press('Tab');
  const focus = await page.evaluate(() => {
    const el = document.activeElement as HTMLElement | null;
    if (!el || el === document.body) return 'nothing took focus';
    const style = getComputedStyle(el);
    const outline = style.outlineStyle !== 'none' && parseFloat(style.outlineWidth) >= 2;
    return outline ? null : `${el.tagName.toLowerCase()} "${(el.textContent ?? '').trim().slice(0, 40)}" has no visible 2 px outline`;
  });
  if (focus) found.push(`${where} · focus: ${focus}`);
  return found;
}
