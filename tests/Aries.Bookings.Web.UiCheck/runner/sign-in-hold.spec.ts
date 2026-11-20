import { Browser, BrowserContext, Page, Route, expect, test } from '@playwright/test';
import { createServer } from 'node:http';
import { AddressInfo, Socket } from 'node:net';
import type * as AppModule from '../support/app';

// F11-2.1 (finding F11/2, tightens USER-2): a demo sign-in whose page never finishes loading, or whose demo accounts
// never answer, fails inside the test within 12 s with one error naming the role, the /sign-in URL and the request
// that was sent with no answer, never as 'Test timeout of 30000ms exceeded' or as the context.close in
// signInThroughPicker's finally block (support/app.ts:44).
//
// The sign-in context is the one signInThroughPicker makes for itself (browser.newContext), so for these tests the
// worker's browser hands it out with the sign-in served by a stand-in: /sign-in and the main bundle are answered by
// context routes at STAND_IN, the bundle reads GET /api/demo-accounts and draws the demo picker's buttons, and a click
// stores a session under `aries.session` as the app does. The one held request goes, as hold() sends one, to a sink:
// a server in this worker that takes it and never answers. Nothing reaches the seeded API, and nothing here needs the
// app, so this runs with or without BASE_URL.
//
// signedInAs signs in once per role per worker (support/app.ts:30); a worker that ran a parity test as Admin first
// would never reach the picker. So each test loads its own copy of support/app.ts, whose session map is empty, and
// puts the worker's shared copy back at once, so no other spec in this worker sees the change.

const STAND_IN = 'http://localhost:47111';
const MAIN_BUNDLE = '/main-STANDIN.js';
const SESSION_KEY = 'aries.session';
/** How long a test waits for signedInAs to give up before it records that it was still waiting. */
const RACE_MS = 15_000;

// docs/design/fixture/seed.json: the two demo accounts.
const DEMO_ACCOUNTS = [
  { userId: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin' },
  { userId: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member' },
];

const SIGN_IN_HTML =
  '<!doctype html><html lang="en"><head><title>Sign in · Aries bookings</title>' +
  `<script type="module" src="${MAIN_BUNDLE}"></script></head>` +
  '<body><main><h1>Sign in</h1><section data-region="demo-picker" aria-busy="true">' +
  '<p>Loading the demo accounts</p></section></main></body></html>';

const MAIN_JS = `
const picker = document.querySelector('[data-region="demo-picker"]');
fetch('/api/demo-accounts').then((r) => r.json()).then((accounts) => {
  picker.removeAttribute('aria-busy');
  picker.replaceChildren(...accounts.map((account) => {
    const button = document.createElement('button');
    button.type = 'button';
    button.textContent = 'Sign in as ' + account.role + ' ' + account.name;
    button.addEventListener('click', () => sessionStorage.setItem(${JSON.stringify(SESSION_KEY)}, 'stand-in-session-' + account.role));
    return button;
  }));
});
`;

/** A copy of support/app.ts with an empty session map; the worker's shared copy is put back in the cache at once. */
function freshApp(): typeof AppModule {
  const id = require.resolve('../support/app');
  const shared = require.cache[id];
  delete require.cache[id];
  try {
    return require('../support/app') as typeof AppModule;
  } finally {
    if (shared) require.cache[id] = shared;
    else delete require.cache[id];
  }
}

/** As hold()'s sink (support/app.ts:92): takes every request sent to it and never answers until `letGo()`. */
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

type Held = 'demo-accounts' | 'main-bundle' | null;

/** Serves the stand-in sign-in on `context`; the `held` request is left paused and never answered. */
async function serveStandIn(context: BrowserContext, held: Held, sinkOrigin: string) {
  await context.route(`${STAND_IN}/**`, async (route: Route) => {
    const url = new URL(route.request().url());
    const isHeld = (held === 'demo-accounts' && url.pathname === '/api/demo-accounts') || (held === 'main-bundle' && url.pathname === MAIN_BUNDLE);
    // Left paused, never answered: Chromium fails a request from this server-less page sent on to a loopback sink at once.
    if (isHeld) return new Promise<void>(() => undefined);
    if (url.pathname === '/sign-in') return route.fulfill({ status: 200, contentType: 'text/html', body: SIGN_IN_HTML });
    if (url.pathname === MAIN_BUNDLE) return route.fulfill({ status: 200, contentType: 'text/javascript', body: MAIN_JS });
    if (url.pathname === '/api/demo-accounts') return route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify(DEMO_ACCOUNTS) });
    return route.fulfill({ status: 404, contentType: 'text/plain', body: 'not part of the stand-in' });
  });
}

/**
 * Until `restore()`, every context the worker's browser makes is the stand-in sign-in (its baseURL STAND_IN, `held`
 * sent to a sink). `restore()` puts newContext back, closes those contexts and lets the sink go.
 */
async function standInSignIn(browser: Browser, held: Held) {
  const sink = await openSink();
  const made: BrowserContext[] = [];
  const original = browser.newContext;
  browser.newContext = async (options) => {
    const context = await original.call(browser, { ...options, baseURL: STAND_IN });
    made.push(context);
    await serveStandIn(context, held, sink.origin);
    return context;
  };
  return {
    made,
    restore: async () => {
      browser.newContext = original;
      for (const context of made) await context.close().catch(() => undefined);
      sink.letGo();
    },
  };
}

type Outcome = { kind: 'signed-in' } | { kind: 'error'; message: string } | { kind: 'still-waiting' };

/** Runs a fresh signedInAs(page, 'Admin') against the stand-in with `held` held; what it did within RACE_MS, and when. */
async function signInAsAdminWith(page: Page, held: Held): Promise<{ outcome: Outcome; waited: number; contexts: number }> {
  const browser = page.context().browser();
  if (!browser) throw new Error('no browser to sign in with');
  const app = freshApp();
  const standIn = await standInSignIn(browser, held);
  const started = Date.now();
  let timer: NodeJS.Timeout | undefined;
  try {
    const attempt = app.signedInAs(page, 'Admin').then(
      (): Outcome => ({ kind: 'signed-in' }),
      (e: unknown): Outcome => ({ kind: 'error', message: e instanceof Error ? e.message : String(e) }),
    );
    const late = new Promise<Outcome>((resolve) => (timer = setTimeout(() => resolve({ kind: 'still-waiting' }), RACE_MS)));
    const outcome = await Promise.race([attempt, late]);
    return { outcome, waited: Date.now() - started, contexts: standIn.made.length };
  } finally {
    clearTimeout(timer);
    await standIn.restore();
  }
}

/** The error's message, or a line saying what happened instead, so a failed check reads as what went wrong. */
function messageOf(outcome: Outcome): string {
  if (outcome.kind === 'error') return outcome.message;
  return outcome.kind === 'signed-in'
    ? '(no error: signedInAs signed in although a request was held)'
    : `(no error: signedInAs was still waiting after ${RACE_MS / 1000} s)`;
}

/** The seconds the message gives just after `path` on the same line, e.g. "/api/demo-accounts … no answer after 10.0 s". */
function secondsNamedFor(message: string, path: RegExp): number | null {
  for (const line of message.split('\n')) {
    const at = line.search(path);
    if (at < 0) continue;
    const found = /(\d+(?:\.\d+)?)\s?s\b/.exec(line.slice(at));
    if (found) return Number(found[1]);
  }
  return null;
}

function expectHeldSignInError(result: { outcome: Outcome; waited: number }, heldPath: RegExp, heldLabel: string) {
  const { outcome, waited } = result;
  const message = messageOf(outcome);
  expect(outcome.kind, `signedInAs(page, 'Admin') fails with an error inside ${RACE_MS / 1000} s: ${message}`).toBe('error');
  expect(waited, 'it fails within 12 s, well under the 30 s test timeout').toBeLessThan(12_000);
  expect(waited, 'after waiting its own limit of about 10 s, not at once').toBeGreaterThanOrEqual(9_000);
  expect(message, 'the error names the role').toContain('Admin');
  expect(message, 'the error names the page URL').toContain(`${STAND_IN}/sign-in`);
  expect(message, `the error names the held request's path (${heldLabel})`).toMatch(heldPath);
  expect(message, 'the error says the request had no answer').toMatch(/no answer/i);
  const seconds = secondsNamedFor(message, heldPath);
  expect(seconds, `the error gives how long ${heldLabel} waited, after its path`).not.toBeNull();
  expect(seconds ?? 0, `${heldLabel} waited about 10 s`).toBeGreaterThanOrEqual(8);
  expect(seconds ?? 99, `${heldLabel} waited about 10 s`).toBeLessThanOrEqual(12);
  expect(message, 'not the test timeout').not.toContain('Test timeout of 30000ms exceeded');
  expect(message, 'not the context.close in the finally block').not.toContain('browserContext.close: Target page, context or browser has been closed');
}

test('stand-in sign-in · with nothing held, a fresh signedInAs signs in as Admin through the stand-in demo picker', async ({ page }) => {
  // The stand-in itself works: what the two USER-2 tests below hold is all that stops the sign-in.
  test.setTimeout(30_000);
  const result = await signInAsAdminWith(page, null);
  expect(result.contexts, 'signedInAs made its own sign-in context').toBe(1);
  expect(result.outcome, messageOf(result.outcome)).toEqual({ kind: 'signed-in' });
  await page.route(`${STAND_IN}/**`, (route) => route.fulfill({ status: 200, contentType: 'text/html', body: '<!doctype html><title>probe</title><main>probe</main>' }));
  await page.goto(`${STAND_IN}/probe`);
  expect(await page.evaluate((key) => sessionStorage.getItem(key), SESSION_KEY), 'the page starts with the session the picker stored').toBe('stand-in-session-Admin');
});

test('USER-2 · a demo sign-in whose GET /api/demo-accounts never answers fails within 12 s, naming Admin, /sign-in and /api/demo-accounts', async ({ page }) => {
  test.setTimeout(30_000);
  const result = await signInAsAdminWith(page, 'demo-accounts');
  expect(result.contexts, 'signedInAs made its own sign-in context, so the worker had not signed in as Admin yet').toBe(1);
  expectHeldSignInError(result, /\/api\/demo-accounts/, '/api/demo-accounts');
});

test('USER-2 · a demo sign-in whose main bundle (main-*.js) never answers fails within 12 s, naming Admin, /sign-in and /main-*.js', async ({ page }) => {
  test.setTimeout(30_000);
  const result = await signInAsAdminWith(page, 'main-bundle');
  expect(result.contexts, 'signedInAs made its own sign-in context, so the worker had not signed in as Admin yet').toBe(1);
  expectHeldSignInError(result, /\/main-[A-Za-z0-9]+\.js/, '/main-*.js');
});
