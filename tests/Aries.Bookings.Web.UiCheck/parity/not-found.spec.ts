import { Page, expect, test } from '@playwright/test';
import { signedInAs } from '../support/app';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/not-found, F3 region: message. Signed in as the seed's Member: an unknown page (empty), and an
// admin page she may not open (forbidden, flows FL-1 step 5). The signed forbidden page names /admin/utilisation,
// which F3 doesn't build yet; /admin/users is F3's admin route.
const SCREEN = 'not-found';

async function openAsMember(page: Page, path: string) {
  await signedInAs(page, 'Member');
  await page.goto(path);
  await expect(page.locator('[data-region="message"]')).toContainText(path);
}

const states: Record<string, Reach> = {
  empty: (page) => openAsMember(page, '/rooms'),
  forbidden: (page) => openAsMember(page, '/admin/users'),
};

parityTests(SCREEN, states);

test('A11Y-1 · not-found · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});
