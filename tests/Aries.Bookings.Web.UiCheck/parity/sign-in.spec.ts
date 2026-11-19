import { Page, Response, expect, test } from '@playwright/test';
import { SESSION_KEY, api, hold, preparePage } from '../support/app';
import { user } from '../support/fixture';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/sign-in, F3 regions: demo-picker, sign-in-form. Signed out; the seed's own accounts. Every
// seeded account shares the run's seed password, which `npm run e2e` makes at random and passes as
// E2E_SEED_PASSWORD; no password is written here.
const SCREEN = 'sign-in';

function seedPassword(): string {
  const value = process.env['E2E_SEED_PASSWORD'];
  if (!value) throw new Error('E2E_SEED_PASSWORD is not set: run the UI check through `npm run e2e`');
  return value;
}

const form = (page: Page) => page.locator('[data-region="sign-in-form"]');

async function open(page: Page) {
  await page.goto('/sign-in');
  await expect(page.locator('[data-region="demo-picker"]')).toBeVisible();
}

async function signInWithEmail(page: Page, email: string, password: string) {
  await open(page);
  await form(page).getByLabel('Email').fill(email);
  await form(page).getByLabel('Password').fill(password);
  await form(page).getByRole('button', { name: 'Sign in with email' }).click();
  await expect(form(page).locator('[data-comp^="error-summary"]')).toBeVisible();
}

const states: Record<string, Reach> = {
  ready: open,

  busy: async (page) => {
    const demo = await hold(page, api('POST', '/api/demo-sessions'));
    await open(page);
    await page.locator('[data-region="demo-picker"]').getByRole('button', { name: /Sign in as Member/ }).click();
    await demo.sent;
  },

  // A seed user with a password that isn't the run's: 401, "not recognised".
  error: (page) => signInWithEmail(page, user('maya-chen').email, `${seedPassword()}-but-not-this`),

  // The seed's deactivated user with the right password: the same 401 and the same words (USER-3).
  deactivated: (page) => signInWithEmail(page, user('lucy-evans').email, seedPassword()),
};

parityTests(SCREEN, states);

test('A11Y-1 · sign-in · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// F3/2 (e2e C1, Secure context): the sign-in page runs on a secure context, as in CI and on live, so the writes that
// sign in (writeAction, crypto.randomUUID, web-architecture C5a) go out once each. Run through `npm run e2e`.

/** Every page error and console error, one line each (Angular's ErrorHandler reports through console.error). */
function pageErrors(page: Page): string[] {
  const seen: string[] = [];
  page.on('pageerror', (e) => seen.push(`${e.name}: ${e.message}`));
  page.on('console', (m) => { if (m.type() === 'error') seen.push(m.text()); });
  return seen;
}

const isCall = (method: string, pathname: string) => (r: { method(): string; url(): string }) =>
  r.method() === method && new URL(r.url()).pathname === pathname;

/** Counts the matching requests the page sends from now on. */
function sent(page: Page, method: string, pathname: string): { count: () => number } {
  let n = 0;
  page.on('request', (r) => { if (isCall(method, pathname)(r)) n++; });
  return { count: () => n };
}

const answerTo = (page: Page, method: string, pathname: string): Promise<Response | null> =>
  page.waitForResponse((r) => isCall(method, pathname)(r.request()), { timeout: 10_000 }).catch(() => null);

test('USER-2 · the sign-in page is a secure context, so crypto.randomUUID exists', async ({ page }) => {
  await preparePage(page);
  await open(page);
  const seen = await page.evaluate(() => ({ isSecureContext: window.isSecureContext, randomUUID: typeof crypto.randomUUID }));
  expect(seen, `${new URL(page.url()).origin} as the page sees it`).toEqual({ isSecureContext: true, randomUUID: 'function' });
});

for (const [role, who] of [['Admin', 'priya-shah'], ['Member', 'sam-okafor']] as const) {
  test(`USER-2 · Sign in as ${role} sends one POST /api/demo-sessions, answers 201 and stores the session in 10 s`, async ({ page }) => {
    const errors = pageErrors(page);
    const posts = sent(page, 'POST', '/api/demo-sessions');
    await preparePage(page);
    await open(page);
    const answered = answerTo(page, 'POST', '/api/demo-sessions');
    await page.locator('[data-region="demo-picker"]').getByRole('button', { name: new RegExp(`Sign in as ${role}.*${user(who).name}`) }).click();
    const stored = await page.waitForFunction((key) => !!sessionStorage.getItem(key), SESSION_KEY, { timeout: 10_000 }).then(() => true, () => false);
    const response = await answered;

    expect(errors.filter((e) => e.includes('TypeError')), 'no TypeError on the page').toEqual([]);
    expect(posts.count(), 'exactly one POST /api/demo-sessions').toBe(1);
    expect(response?.status() ?? null, 'the demo session answers 201').toBe(201);
    expect(stored, `${SESSION_KEY} is stored within 10 s`).toBe(true);
  });
}

/** The signed sign-in screen's summary title and list item (docs/design/screens/sign-in/error.html, deactivated.html);
 * the title is the API's 401 detail, word for word (api-contract C3.5, web-architecture C7, F3/4). */
const NOT_RECOGNISED = 'Email or password not recognised';
const CHECK_AND_RETRY = 'Check your email and password, then sign in again';

/** One email sign-in on a fresh /sign-in: the POSTs it sent, the answer, the error summary's words and its title's
 * words (null if none). */
async function emailSignIn(page: Page, email: string, password: string) {
  const errors = pageErrors(page);
  const posts = sent(page, 'POST', '/api/sessions');
  await preparePage(page);
  await open(page);
  await form(page).getByLabel('Email').fill(email);
  await form(page).getByLabel('Password').fill(password);
  const answered = answerTo(page, 'POST', '/api/sessions');
  await form(page).getByRole('button', { name: 'Sign in with email' }).click();
  const response = await answered;
  const summary = form(page).locator('[data-comp^="error-summary"]');
  const words = await summary.waitFor({ state: 'visible', timeout: 10_000 })
    .then(async () => ((await summary.textContent()) ?? '').replace(/\s+/g, ' ').trim(), () => null);
  const titleEl = form(page).locator('#signin-summary-title');
  const title = words === null || (await titleEl.count()) === 0 ? null : ((await titleEl.textContent()) ?? '').replace(/\s+/g, ' ').trim();
  return { typeErrors: errors.filter((e) => e.includes('TypeError')), posts: posts.count(), status: response?.status() ?? null, words, title };
}

test('USER-2 · a wrong password sends one POST /api/sessions, answers 401 and shows "not recognised"', async ({ page }) => {
  const result = await emailSignIn(page, user('maya-chen').email, `${seedPassword()}-but-not-this`);
  expect(result.typeErrors, 'no TypeError on the page').toEqual([]);
  expect(result.posts, 'exactly one POST /api/sessions').toBe(1);
  expect(result.status, 'the sign-in answers 401').toBe(401);
  expect(result.words, 'the error summary shows').not.toBeNull();
  expect(result.words ?? '').toMatch(/not recognised/i);
  expect(result.title, 'the summary title is the signed words, exactly').toBe(NOT_RECOGNISED);
  expect(result.words ?? '', 'the summary shows the signed line to check and retry').toContain(CHECK_AND_RETRY);
  expect(result.words ?? '', 'a refused sign-in shows no trace ID (web-architecture C7)').not.toMatch(/trace id/i);
});

test('USER-3 · a deactivated user with the right password gets one POST, 401 and the same words as a wrong password', async ({ context }) => {
  const wrong = await emailSignIn(await context.newPage(), user('maya-chen').email, `${seedPassword()}-but-not-this`);
  const deactivated = await emailSignIn(await context.newPage(), user('lucy-evans').email, seedPassword());
  expect(deactivated.typeErrors, 'no TypeError on the page').toEqual([]);
  expect(deactivated.posts, 'exactly one POST /api/sessions').toBe(1);
  expect(deactivated.status, 'the sign-in answers 401').toBe(401);
  expect(deactivated.words, 'the error summary shows').not.toBeNull();
  expect(deactivated.words ?? '').toMatch(/not recognised/i);
  expect(wrong.title, 'the wrong-password summary title is the signed words, exactly').toBe(NOT_RECOGNISED);
  expect(deactivated.title, 'the deactivated summary title is the signed words, exactly').toBe(NOT_RECOGNISED);
  expect(deactivated.words ?? '', 'the summary shows the signed line to check and retry').toContain(CHECK_AND_RETRY);
  expect(deactivated.words ?? '', 'a refused sign-in shows no trace ID (web-architecture C7)').not.toMatch(/trace id/i);
  expect(deactivated.words, 'the same words as a wrong password').toBe(wrong.words);
});
