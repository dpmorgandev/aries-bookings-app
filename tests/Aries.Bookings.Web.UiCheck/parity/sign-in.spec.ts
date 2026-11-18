import { Page, expect, test } from '@playwright/test';
import { api, hold } from '../support/app';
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
