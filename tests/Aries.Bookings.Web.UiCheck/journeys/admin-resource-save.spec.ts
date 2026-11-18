import { expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import { resource } from '../support/fixture';

// F3/8 (F3-8.3): one save of the admin-resource edit form against the real API and the seeded database, with no
// route intercepted (api-contract C8.3: the PUT body carries no `type`). Pool Car 1 is saved with the values it
// loaded with, so the shared seed stays as it was for every other test.
const poolCar1 = resource('pool-car-1');

test('RES-2 · saving Pool Car 1 unchanged through the real API answers 200 and shows Saved Pool Car 1.', async ({ page }) => {
  await preparePage(page);
  await signedInAs(page, 'Admin');
  await page.goto(`/admin/resources/${poolCar1.id}`);
  const form = page.locator('[data-region="resource-form"]');
  await expect(form.getByLabel('Name')).toHaveValue(poolCar1.name);
  await expect(form.getByLabel('Plate')).toHaveValue(poolCar1.plate ?? '');

  const saved = page.waitForResponse((response) =>
    response.request().method() === 'PUT' && new URL(response.url()).pathname === `/api/resources/${poolCar1.id}`);
  await form.getByRole('button', { name: 'Save resource' }).click();
  const response = await saved;

  expect(response.status(), `PUT /api/resources/${poolCar1.id} answered ${await response.text()}`).toBe(200);
  await expect(form.locator('[data-comp^="success-banner"]')).toHaveText(`Saved ${poolCar1.name}.`);
  await expect(form.locator('[data-comp^="error-summary"]')).toHaveCount(0);
  await expect(form.locator('[data-comp^="inline-alert"]')).toHaveCount(0);
});
