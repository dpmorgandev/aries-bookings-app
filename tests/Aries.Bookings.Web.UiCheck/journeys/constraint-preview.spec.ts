import { Page, Request, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import { apiGet } from '../support/bookings';
import { focusPod1, rulesResponse } from '../support/constraints';

// e2e (CON-11, CON-1): an admin tightens a rule, previews the bookings it would break, then saves, against the real
// API and the seeded database, nothing intercepted. Focus Pod 1's own rule is Max 2 h (seed constraint 010); Priya
// Shah changes it to 1 h for Focus Pod 1 alone. The preview is the API's: Tom Hughes's 2 h 1:1 of Tue 24/11/2026
// 09:00–11:00 (seed 825) would break it. She saves anyway; the change applies to new bookings, the old one stands.
// Then she puts it back to 2 h, which breaks nothing and saves at once, so the seed's rules hold again. Focus Pod 1
// is in no other journey (F4/7), so no other journey books it while its rule is 1 h.
const constraintsPath = `/api/resources/${focusPod1.id}/constraints`;
const previewPath = `/api/resources/${focusPod1.id}/constraint-previews`;
const TOM_TWO_HOURS = '00000000-0000-4000-8000-400000000825';
const ownRules = { minNoticeMinutes: null, horizonDays: null, availabilityWindow: null, whoMayBook: null, bufferMinutes: null, quota: null, requiresApproval: false };

const rulesForm = (page: Page) => page.locator('[data-region="constraints"]');
const constraintPreview = (page: Page) => page.locator('[data-region="constraint-preview"]');
const maxDuration = (page: Page) => rulesForm(page).getByLabel('Max duration (h)');

function requestsOf(page: Page, method: string, path: string): Request[] {
  const sent: Request[] = [];
  page.on('request', (r) => {
    if (r.method() === method && new URL(r.url()).pathname === path) sent.push(r);
  });
  return sent;
}

const answerTo = (page: Page, method: string, path: string) =>
  page.waitForResponse((r) => r.request().method() === method && new URL(r.url()).pathname === path);

test('CON-11 · Priya sets Focus Pod 1 to 1 h, the preview lists Tom Hughes’s 2 h 1:1 as the API says, Save the rules anyway saves it, and 2 h is put back', async ({ page }) => {
  const previews = requestsOf(page, 'POST', previewPath);
  const puts = requestsOf(page, 'PUT', constraintsPath);
  await preparePage(page);
  await signedInAs(page, 'Admin');
  await page.goto(`/admin/resources/${focusPod1.id}`);
  await expect(maxDuration(page)).toHaveValue('2');
  await expect(rulesForm(page).getByLabel('Rules for').locator('option:checked')).toHaveText(`${focusPod1.name} only`);

  // The preview: nothing saved yet.
  await maxDuration(page).fill('1');
  const previewed = answerTo(page, 'POST', previewPath);
  await rulesForm(page).getByRole('button', { name: /^Save the rules$/ }).click();
  const preview = await previewed;
  expect(preview.status(), `POST ${previewPath} answered ${await preview.text()}`).toBe(200);
  const broken = ((await preview.json()) as { brokenBookings: { booking: { id: string; title: string }; violations: { ruleId: string; detail: string }[] }[] }).brokenBookings;
  expect(broken.map((b) => b.booking.id)).toEqual([TOM_TWO_HOURS]);
  expect(bodyOf(previews[0])).toStrictEqual({ maxDurationMinutes: 60, ...ownRules });
  expect(puts.length, 'nothing saved by the preview').toBe(0);
  expect((await apiGet(page, constraintsPath)).body['maxDurationMinutes'], 'the API still holds 2 h').toBe(120);

  const rows = constraintPreview(page).locator('[data-comp^="impact-list"] tbody tr');
  await expect(rows).toHaveCount(broken.length);
  await expect(rows.first()).toContainText('24/11/2026');
  await expect(rows.first()).toContainText('09:00–11:00');
  await expect(rows.first()).toContainText('Tom Hughes');
  for (const v of broken[0].violations) await expect(rows.first()).toContainText(`${v.detail} ${v.ruleId}`);

  // Saved anyway: the API holds 1 h, and members are told the new rule in the API's words.
  const rulesAfter = rulesResponse(page, focusPod1.id);
  const saved = answerTo(page, 'PUT', constraintsPath);
  await constraintPreview(page).getByRole('button', { name: /^Save the rules anyway$/ }).click();
  expect((await saved).status()).toBe(200);
  expect(bodyOf(puts[0])).toStrictEqual({ maxDurationMinutes: 60, ...ownRules });
  await expect(constraintPreview(page)).toHaveCount(0);
  await expect(maxDuration(page)).toHaveValue('1');
  expect((await apiGet(page, constraintsPath)).body['maxDurationMinutes']).toBe(60);
  const newRules = (await (await rulesAfter).json()) as { ruleId: string; text: string }[];
  await expect(rulesForm(page)).toContainText(`Members see, for ${focusPod1.name}: ${newRules.map((r) => r.text).join(' · ')}`);
  expect((await apiGet(page, `/api/bookings/${TOM_TWO_HOURS}`)).body['status'], 'the old booking stands').toBe('Active');

  // Put back: 2 h breaks nothing, so it saves at once.
  await maxDuration(page).fill('2');
  const restored = answerTo(page, 'PUT', constraintsPath);
  await rulesForm(page).getByRole('button', { name: /^Save the rules$/ }).click();
  expect((await restored).status()).toBe(200);
  expect(bodyOf(puts[1])).toStrictEqual({ maxDurationMinutes: 120, ...ownRules });
  expect((await apiGet(page, constraintsPath)).body['maxDurationMinutes'], 'the seed’s 2 h again').toBe(120);
});

function bodyOf(request: Request | undefined): unknown {
  if (!request) throw new Error('the request was not sent');
  return JSON.parse(request.postData() ?? 'null');
}
