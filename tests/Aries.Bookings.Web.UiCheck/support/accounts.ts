import { Browser, Page } from '@playwright/test';
import { SESSION_KEY, contextOptions, preparePage } from './app';
import { user } from './fixture';

// F8: a seed account that is not a demo account (Maya Chen, whose Thames booking 770 the seed released), signed in
// through the real email form on /sign-in, once per worker per account; each page then starts with the session the app
// itself stored under `aries.session`, as signedInAs does for the demo roles. Every seeded account shares the run's seed
// password, which `npm run e2e` makes at random and passes as E2E_SEED_PASSWORD; no password is written here.

const SIGN_IN_STEP_MS = 10_000;

const sessions = new Map<string, string>();

function seedPassword(): string {
  const value = (globalThis as { process?: { env: Record<string, string | undefined> } }).process?.env['E2E_SEED_PASSWORD'];
  if (!value) throw new Error('E2E_SEED_PASSWORD is not set: run the UI check through `npm run e2e`');
  return value;
}

async function signInWithEmail(browser: Browser, email: string, name: string): Promise<string> {
  const context = await browser.newContext(contextOptions);
  try {
    const page = await context.newPage();
    await preparePage(page);
    await page.goto('/sign-in', { timeout: SIGN_IN_STEP_MS });
    const form = page.locator('[data-region="sign-in-form"]');
    await form.getByLabel('Email').fill(email);
    await form.getByLabel('Password').fill(seedPassword());
    await form.getByRole('button', { name: 'Sign in with email' }).click();
    try {
      const handle = await page.waitForFunction((key) => sessionStorage.getItem(key), SESSION_KEY, { timeout: SIGN_IN_STEP_MS });
      return (await handle.jsonValue()) as string;
    } catch (e) {
      const why = e instanceof Error ? e.message.split('\n')[0] : String(e);
      throw new Error(`the email sign-in did not store a session for ${name} within ${SIGN_IN_STEP_MS / 1000} s at ${page.url()} (${why})`);
    }
  } finally {
    await context.close().catch(() => undefined);
  }
}

/** Starts `page` signed in as the seed user `key` (`maya-chen`), through the real email sign-in once per worker. */
export async function signedInAsSeedUser(page: Page, key: string) {
  let stored = sessions.get(key);
  if (!stored) {
    const browser = page.context().browser();
    if (!browser) throw new Error('no browser to sign in with');
    const account = user(key);
    stored = await signInWithEmail(browser, account.email, account.name);
    sessions.set(key, stored);
  }
  await page.addInitScript(([storageKey, value]) => {
    if (sessionStorage.getItem(storageKey) === null) sessionStorage.setItem(storageKey, value);
  }, [SESSION_KEY, stored] as const);
}
