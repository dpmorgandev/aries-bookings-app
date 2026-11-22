import AxeBuilder from '@axe-core/playwright';
import { Browser, Page, Request, Route, expect } from '@playwright/test';
import { createServer } from 'node:http';
import { AddressInfo, Socket } from 'node:net';
import { DESIGN_NOW } from './fixture';
import { assertSecureContext } from './secure-context';

// Reaching a state on the seeded app (e2e C1): sign in through the demo picker, pin the browser clock to the design
// "now" the server runs at (Clock:FixedNow), and hold or answer the one call a state needs.

export type Role = 'Admin' | 'Member';
export const SESSION_KEY = 'aries.session';
export const WIDTHS = [1440, 390] as const;
export type Width = (typeof WIDTHS)[number];

/** The browser every test runs (e2e C1); support/accounts.ts signs seed users in with it too. */
export const contextOptions = {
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

// F11/2 (bug2-5.2): the sign-in page's load and the wait for the demo-picker button each get a limit of their own,
// well inside the 30 s test, so a held request reads as the request and not as a test timeout.
const SIGN_IN_STEP_MS = 10_000;

type Pending = { method: string; origin: string; path: string; sentAt: number; answered: number | null };
type Failed = Pending & { failedAt: number; why: string };

/**
 * Tracks `page`'s requests from now on: `waiting()` lists those to the sign-in page's own origin (the origin of its
 * first navigation) that have neither finished nor failed, `failed()` those that failed. Each keeps the origin and path it was sent with (a route
 * may send it on elsewhere), the path only (a query could carry a value that must not reach a log).
 */
function trackRequests(page: Page) {
  const pending = new Map<Request, Pending>();
  const failures: Failed[] = [];
  let origin: string | null = null;
  let firstNavigation: string | null = null;
  page.on('request', (request) => {
    const url = new URL(request.url());
    if (firstNavigation === null && request.isNavigationRequest()) {
      firstNavigation = url.href;
      origin = url.origin;
    }
    pending.set(request, { method: request.method(), origin: url.origin, path: url.pathname, sentAt: Date.now(), answered: null });
  });
  page.on('response', (response) => {
    const entry = pending.get(response.request());
    if (entry) entry.answered = response.status();
  });
  page.on('requestfinished', (request) => void pending.delete(request));
  page.on('requestfailed', (request) => {
    const entry = pending.get(request);
    pending.delete(request);
    if (entry) failures.push({ ...entry, failedAt: Date.now(), why: request.failure()?.errorText ?? 'no reason given' });
  });
  // Before any navigation there is no origin yet, so every request is listed.
  const sameOrigin = (entry: Pending) => origin === null || entry.origin === origin;
  return {
    signInUrl: () => firstNavigation,
    waiting: (): Pending[] => [...pending.values()].filter(sameOrigin),
    failed: (): Failed[] => failures.filter(sameOrigin),
  };
}

/**
 * One error naming the role, the step, the page URL and every same-origin request still waiting, one per line, then
 * any that failed (a request that failed was not held: it is no answer only while it waits).
 */
function heldSignInError(role: Role, step: string, page: Page, requests: ReturnType<typeof trackRequests>, cause: unknown): Error {
  const now = Date.now();
  const shown = page.url();
  const url = shown && shown !== 'about:blank' ? shown : (requests.signInUrl() ?? shown);
  const why = cause instanceof Error ? cause.message.split('\n')[0] : String(cause);
  const waiting = requests.waiting().sort((a, b) => a.sentAt - b.sentAt);
  const lines = waiting.map((r) => {
    const seconds = ((now - r.sentAt) / 1000).toFixed(1);
    return r.answered === null
      ? `  ${r.method} ${r.path} · sent, no answer after ${seconds} s`
      : `  ${r.method} ${r.path} · answered ${r.answered}, body not finished after ${seconds} s`;
  });
  const failed = requests.failed().map((r) => {
    const seconds = ((r.failedAt - r.sentAt) / 1000).toFixed(1);
    return `  ${r.method} ${r.path} · failed ${seconds} s after it was sent (${r.why})`;
  });
  return new Error(
    `signing in as ${role} through the demo picker: ${step} did not finish within ${SIGN_IN_STEP_MS / 1000} s at ${url} (${why}); ` +
      (lines.length > 0 ? `same-origin requests still waiting:\n${lines.join('\n')}` : 'no same-origin request was still waiting') +
      (failed.length > 0 ? `\nsame-origin requests that failed:\n${failed.join('\n')}` : ''),
  );
}

async function signInThroughPicker(browser: Browser, role: Role): Promise<string> {
  const context = await browser.newContext(contextOptions);
  let failed = false;
  try {
    const page = await context.newPage();
    await preparePage(page);
    const requests = trackRequests(page);
    try {
      await page.goto('/sign-in', { timeout: SIGN_IN_STEP_MS });
    } catch (e) {
      throw heldSignInError(role, 'the /sign-in page load', page, requests, e);
    }
    await assertSecureContext(page);
    const button = page.locator('[data-region="demo-picker"]').getByRole('button', { name: new RegExp(`Sign in as ${role}`) });
    try {
      await button.waitFor({ state: 'visible', timeout: SIGN_IN_STEP_MS });
    } catch (e) {
      throw heldSignInError(role, `the wait for the demo picker's 'Sign in as ${role}' button`, page, requests, e);
    }
    await button.click();
    const stored = await waitForStoredSession(page, role, 10_000);
    expect(stored, `the demo picker signed in as ${role}`).toBeTruthy();
    return stored;
  } catch (e) {
    failed = true;
    throw e;
  } finally {
    // A failed close must not replace the error that says why the sign-in failed.
    if (failed) await context.close().catch(() => undefined);
    else await context.close();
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

// bug1: a held request must never reach the API. Left paused in the route, it is not held at all: page.unrouteAll()
// sends it on, and so does page.close() (Playwright 1.65.1, Chromium: 10 of 10 paused POSTs reached the server on a
// page close, 0 of 10 on a context close). So a held request is sent on at once, with its own path and query, to a
// sink: a server in this worker that takes it and never answers. The page sees it in flight exactly as before; the
// API never sees it, whatever lets it go. The sink lets it go (closes the connection: the request fails, no answer
// is made up) when the page's routes are removed with page.unrouteAll() or the page closes.

/** A server in this worker that takes every request sent to it and never answers until `letGo()`. */
async function openSink(): Promise<{ origin: string; letGo: () => void }> {
  const held = new Set<Socket>();
  let open = true;
  const server = createServer((request) => {
    if (!open) request.socket.destroy();
  });
  server.on('connection', (socket) => {
    if (!open) return void socket.destroy();
    held.add(socket);
    socket.on('close', () => held.delete(socket));
  });
  server.unref();
  await new Promise<void>((resolve, reject) => {
    server.once('error', reject);
    server.listen(0, '127.0.0.1', () => resolve());
  });
  const { port } = server.address() as AddressInfo;
  return {
    origin: `http://127.0.0.1:${port}`,
    letGo: () => {
      if (!open) return;
      open = false;
      for (const socket of held) socket.destroy();
      server.close();
    },
  };
}

// The holds on each page, let go together when its routes are removed (page.unrouteAll) or it closes.
const letGoes = new WeakMap<Page, (() => void)[]>();

function letGoWithPage(page: Page, letGo: () => void) {
  let list = letGoes.get(page);
  if (!list) {
    const all = (list = [] as (() => void)[]);
    letGoes.set(page, all);
    const letGoAll = () => all.splice(0).forEach((f) => f());
    const unrouteAll = page.unrouteAll.bind(page);
    page.unrouteAll = async (options) => {
      try {
        await unrouteAll(options);
      } finally {
        letGoAll();
      }
    };
    page.once('close', letGoAll);
  }
  list.push(letGo);
}

/** Holds every request that matches, unanswered, so the screen stays in flight (busy and loading states). Resolves
 * once the first one has been sent. A held request goes to this worker's sink, never to the API, so a held write
 * cannot change the shared database (bug1); it fails, unanswered, when the page's routes are removed or the page
 * closes. */
export async function hold(page: Page, matches: Matcher): Promise<{ sent: Promise<Request> }> {
  let markSent: (r: Request) => void = () => undefined;
  const sent = new Promise<Request>((resolve) => (markSent = resolve));
  const sink = await openSink();
  letGoWithPage(page, sink.letGo);
  await page.route((url) => url.pathname.startsWith('/api/'), async (route: Route) => {
    const request = route.request();
    const url = new URL(request.url());
    if (!matches(url, request)) return route.fallback();
    markSent(request);
    // Never answered: the test ends with the request in flight, at the sink.
    await route.continue({ url: `${sink.origin}${url.pathname}${url.search}` });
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
  // F11 (criteria F4-6.1, F4-6.5; design-system C10): on a signed-in screen (a session held under `aries.session`) the
  // one Tab from the top must land on the app-shell's "Skip to main content" link, drawn with a solid outline of at
  // least 2 px; any other first stop is a line. A page with no session (sign-in, or a probe page with no storage)
  // keeps the plain check: something takes focus and shows a visible 2 px outline.
  const focus = await page.evaluate((key) => {
    let signedIn = false;
    try {
      signedIn = sessionStorage.getItem(key) !== null;
    } catch {
      signedIn = false;
    }
    const el = document.activeElement as HTMLElement | null;
    if (!el || el === document.body) return signedIn ? 'nothing took focus, not the "Skip to main content" link' : 'nothing took focus';
    const what = `${el.tagName.toLowerCase()} "${(el.textContent ?? '').replace(/\s+/g, ' ').trim().slice(0, 40)}"`;
    const style = getComputedStyle(el);
    const width = parseFloat(style.outlineWidth);
    if (signedIn) {
      const isSkip = el.tagName === 'A' && (el.textContent ?? '').replace(/\s+/g, ' ').trim() === 'Skip to main content';
      if (!isSkip) return `the first Tab reached ${what}, not the "Skip to main content" link`;
      return style.outlineStyle === 'solid' && width >= 2 ? null : `${what} has no solid 2 px outline (${style.outlineStyle} ${style.outlineWidth})`;
    }
    const outline = style.outlineStyle !== 'none' && width >= 2;
    return outline ? null : `${what} has no visible 2 px outline`;
  }, SESSION_KEY);
  if (focus) found.push(`${where} · focus: ${focus}`);
  return found;
}
