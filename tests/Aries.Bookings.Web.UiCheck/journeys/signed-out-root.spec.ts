import { expect, test } from '@playwright/test';
import { preparePage } from '../support/app';

// bug2 (web-architecture C5, USER-2): `/sign-in` is public and every other route has authGuard, `/` included. A
// visitor with no session who opens `/` is sent to sign-in with a returnUrl, never shown the not-found screen ("Not
// found · There is no page at /"). Signed out: no stored session, nothing intercepted, nothing written.
test('USER-2 · a signed-out visitor who opens / lands on /sign-in with a returnUrl and the demo picker, not Not found', async ({ page }) => {
  await preparePage(page);

  await page.goto('/');

  await expect(page, 'opening / signed out ends on sign-in with a returnUrl').toHaveURL('/sign-in?returnUrl=%2Ffind');
  await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
  await expect(page.getByRole('heading', { name: 'Not found' }), 'no not-found heading').toHaveCount(0);
  await expect(page.getByText('There is no page at'), 'no not-found message').toHaveCount(0);
});
