# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\admin-resources.spec.ts >> admin-resources · ready · 1440
- Location: support\suite.ts:19:7

# Error details

```
Error: signing in as Admin through the demo picker: the /sign-in page load did not finish within 10 s at http://127.0.0.1:56652/sign-in (page.goto: Timeout 10000ms exceeded.); same-origin requests still waiting:
  GET /main-5TX63OOF.js · sent, no answer after 10.0 s
  GET /styles-6XMSCCLT.css · sent, no answer after 10.0 s
```

# Test source

```ts
  1   | import AxeBuilder from '@axe-core/playwright';
  2   | import { Browser, Page, Request, Route, expect } from '@playwright/test';
  3   | import { createServer } from 'node:http';
  4   | import { AddressInfo, Socket } from 'node:net';
  5   | import { DESIGN_NOW } from './fixture';
  6   | import { assertSecureContext } from './secure-context';
  7   | 
  8   | // Reaching a state on the seeded app (e2e C1): sign in through the demo picker, pin the browser clock to the design
  9   | // "now" the server runs at (Clock:FixedNow), and hold or answer the one call a state needs.
  10  | 
  11  | export type Role = 'Admin' | 'Member';
  12  | export const SESSION_KEY = 'aries.session';
  13  | export const WIDTHS = [1440, 390] as const;
  14  | export type Width = (typeof WIDTHS)[number];
  15  | 
  16  | const contextOptions = {
  17  |   baseURL: process.env['BASE_URL'],
  18  |   locale: 'en-US',
  19  |   timezoneId: 'America/New_York',
  20  |   colorScheme: 'dark' as const,
  21  | };
  22  | 
  23  | /** Every page starts at the design now, so a session's `expiresAt` reads as the server meant it. */
  24  | export async function preparePage(page: Page) {
  25  |   await page.clock.setFixedTime(new Date(DESIGN_NOW));
  26  | }
  27  | 
  28  | // One demo sign-in per role per worker (the demo route is rate-limited, api-contract C3.8); each page then starts
  29  | // with that worker's stored session, the opaque value the app itself wrote under `aries.session`.
  30  | const sessions = new Map<Role, string>();
  31  | 
  32  | // F11/2 (bug2-5.2): the sign-in page's load and the wait for the demo-picker button each get a limit of their own,
  33  | // well inside the 30 s test, so a held request reads as the request and not as a test timeout.
  34  | const SIGN_IN_STEP_MS = 10_000;
  35  | 
  36  | type Pending = { method: string; origin: string; path: string; sentAt: number; answered: number | null };
  37  | type Failed = Pending & { failedAt: number; why: string };
  38  | 
  39  | /**
  40  |  * Tracks `page`'s requests from now on: `waiting()` lists those to the sign-in page's own origin (the origin of its
  41  |  * first navigation) that have neither finished nor failed, `failed()` those that failed. Each keeps the origin and path it was sent with (a route
  42  |  * may send it on elsewhere), the path only (a query could carry a value that must not reach a log).
  43  |  */
  44  | function trackRequests(page: Page) {
  45  |   const pending = new Map<Request, Pending>();
  46  |   const failures: Failed[] = [];
  47  |   let origin: string | null = null;
  48  |   let firstNavigation: string | null = null;
  49  |   page.on('request', (request) => {
  50  |     const url = new URL(request.url());
  51  |     if (firstNavigation === null && request.isNavigationRequest()) {
  52  |       firstNavigation = url.href;
  53  |       origin = url.origin;
  54  |     }
  55  |     pending.set(request, { method: request.method(), origin: url.origin, path: url.pathname, sentAt: Date.now(), answered: null });
  56  |   });
  57  |   page.on('response', (response) => {
  58  |     const entry = pending.get(response.request());
  59  |     if (entry) entry.answered = response.status();
  60  |   });
  61  |   page.on('requestfinished', (request) => void pending.delete(request));
  62  |   page.on('requestfailed', (request) => {
  63  |     const entry = pending.get(request);
  64  |     pending.delete(request);
  65  |     if (entry) failures.push({ ...entry, failedAt: Date.now(), why: request.failure()?.errorText ?? 'no reason given' });
  66  |   });
  67  |   // Before any navigation there is no origin yet, so every request is listed.
  68  |   const sameOrigin = (entry: Pending) => origin === null || entry.origin === origin;
  69  |   return {
  70  |     signInUrl: () => firstNavigation,
  71  |     waiting: (): Pending[] => [...pending.values()].filter(sameOrigin),
  72  |     failed: (): Failed[] => failures.filter(sameOrigin),
  73  |   };
  74  | }
  75  | 
  76  | /**
  77  |  * One error naming the role, the step, the page URL and every same-origin request still waiting, one per line, then
  78  |  * any that failed (a request that failed was not held: it is no answer only while it waits).
  79  |  */
  80  | function heldSignInError(role: Role, step: string, page: Page, requests: ReturnType<typeof trackRequests>, cause: unknown): Error {
  81  |   const now = Date.now();
  82  |   const shown = page.url();
  83  |   const url = shown && shown !== 'about:blank' ? shown : (requests.signInUrl() ?? shown);
  84  |   const why = cause instanceof Error ? cause.message.split('\n')[0] : String(cause);
  85  |   const waiting = requests.waiting().sort((a, b) => a.sentAt - b.sentAt);
  86  |   const lines = waiting.map((r) => {
  87  |     const seconds = ((now - r.sentAt) / 1000).toFixed(1);
  88  |     return r.answered === null
  89  |       ? `  ${r.method} ${r.path} · sent, no answer after ${seconds} s`
  90  |       : `  ${r.method} ${r.path} · answered ${r.answered}, body not finished after ${seconds} s`;
  91  |   });
  92  |   const failed = requests.failed().map((r) => {
  93  |     const seconds = ((r.failedAt - r.sentAt) / 1000).toFixed(1);
  94  |     return `  ${r.method} ${r.path} · failed ${seconds} s after it was sent (${r.why})`;
  95  |   });
> 96  |   return new Error(
      |          ^ Error: signing in as Admin through the demo picker: the /sign-in page load did not finish within 10 s at http://127.0.0.1:56652/sign-in (page.goto: Timeout 10000ms exceeded.); same-origin requests still waiting:
  97  |     `signing in as ${role} through the demo picker: ${step} did not finish within ${SIGN_IN_STEP_MS / 1000} s at ${url} (${why}); ` +
  98  |       (lines.length > 0 ? `same-origin requests still waiting:\n${lines.join('\n')}` : 'no same-origin request was still waiting') +
  99  |       (failed.length > 0 ? `\nsame-origin requests that failed:\n${failed.join('\n')}` : ''),
  100 |   );
  101 | }
  102 | 
  103 | async function signInThroughPicker(browser: Browser, role: Role): Promise<string> {
  104 |   const context = await browser.newContext(contextOptions);
  105 |   let failed = false;
  106 |   try {
  107 |     const page = await context.newPage();
  108 |     await preparePage(page);
  109 |     const requests = trackRequests(page);
  110 |     try {
  111 |       await page.goto('/sign-in', { timeout: SIGN_IN_STEP_MS });
  112 |     } catch (e) {
  113 |       throw heldSignInError(role, 'the /sign-in page load', page, requests, e);
  114 |     }
  115 |     await assertSecureContext(page);
  116 |     const button = page.locator('[data-region="demo-picker"]').getByRole('button', { name: new RegExp(`Sign in as ${role}`) });
  117 |     try {
  118 |       await button.waitFor({ state: 'visible', timeout: SIGN_IN_STEP_MS });
  119 |     } catch (e) {
  120 |       throw heldSignInError(role, `the wait for the demo picker's 'Sign in as ${role}' button`, page, requests, e);
  121 |     }
  122 |     await button.click();
  123 |     const stored = await waitForStoredSession(page, role, 10_000);
  124 |     expect(stored, `the demo picker signed in as ${role}`).toBeTruthy();
  125 |     return stored;
  126 |   } catch (e) {
  127 |     failed = true;
  128 |     throw e;
  129 |   } finally {
  130 |     // A failed close must not replace the error that says why the sign-in failed.
  131 |     if (failed) await context.close().catch(() => undefined);
  132 |     else await context.close();
  133 |   }
  134 | }
  135 | 
  136 | /**
  137 |  * F3/2: waits at most `timeoutMs` for the app to store `aries.session` after a demo-picker click and returns the
  138 |  * stored value; past that it throws one error saying the demo picker did not store a session for `role`, so a
  139 |  * sign-in fault reads as that error and not as a test (or axe) timeout.
  140 |  */
  141 | export async function waitForStoredSession(page: Page, role: Role, timeoutMs = 10_000): Promise<string> {
  142 |   try {
  143 |     const handle = await page.waitForFunction((key) => sessionStorage.getItem(key), SESSION_KEY, { timeout: timeoutMs });
  144 |     return (await handle.jsonValue()) as string;
  145 |   } catch (e) {
  146 |     const why = e instanceof Error ? e.message.split('\n')[0] : String(e);
  147 |     throw new Error(`the demo picker did not store a session for ${role} within ${timeoutMs / 1000} s at ${page.url()} (${why})`);
  148 |   }
  149 | }
  150 | 
  151 | /** Starts `page` signed in as `role`, through the real demo picker once per worker. */
  152 | export async function signedInAs(page: Page, role: Role) {
  153 |   let stored = sessions.get(role);
  154 |   if (!stored) {
  155 |     const browser = page.context().browser();
  156 |     if (!browser) throw new Error('no browser to sign in with');
  157 |     stored = await signInThroughPicker(browser, role);
  158 |     sessions.set(role, stored);
  159 |   }
  160 |   await page.addInitScript(([key, value]) => {
  161 |     if (sessionStorage.getItem(key) === null) sessionStorage.setItem(key, value);
  162 |   }, [SESSION_KEY, stored] as const);
  163 | }
  164 | 
  165 | type Matcher = (url: URL, request: Request) => boolean;
  166 | 
  167 | export const api = (method: string, path: string | RegExp, query: Record<string, string> = {}): Matcher => (url, request) =>
  168 |   request.method() === method &&
  169 |   (typeof path === 'string' ? url.pathname === path : path.test(url.pathname)) &&
  170 |   Object.entries(query).every(([k, v]) => url.searchParams.get(k) === v);
  171 | 
  172 | // bug1: a held request must never reach the API. Left paused in the route, it is not held at all: page.unrouteAll()
  173 | // sends it on, and so does page.close() (Playwright 1.65.1, Chromium: 10 of 10 paused POSTs reached the server on a
  174 | // page close, 0 of 10 on a context close). So a held request is sent on at once, with its own path and query, to a
  175 | // sink: a server in this worker that takes it and never answers. The page sees it in flight exactly as before; the
  176 | // API never sees it, whatever lets it go. The sink lets it go (closes the connection: the request fails, no answer
  177 | // is made up) when the page's routes are removed with page.unrouteAll() or the page closes.
  178 | 
  179 | /** A server in this worker that takes every request sent to it and never answers until `letGo()`. */
  180 | async function openSink(): Promise<{ origin: string; letGo: () => void }> {
  181 |   const held = new Set<Socket>();
  182 |   let open = true;
  183 |   const server = createServer((request) => {
  184 |     if (!open) request.socket.destroy();
  185 |   });
  186 |   server.on('connection', (socket) => {
  187 |     if (!open) return void socket.destroy();
  188 |     held.add(socket);
  189 |     socket.on('close', () => held.delete(socket));
  190 |   });
  191 |   server.unref();
  192 |   await new Promise<void>((resolve, reject) => {
  193 |     server.once('error', reject);
  194 |     server.listen(0, '127.0.0.1', () => resolve());
  195 |   });
  196 |   const { port } = server.address() as AddressInfo;
```