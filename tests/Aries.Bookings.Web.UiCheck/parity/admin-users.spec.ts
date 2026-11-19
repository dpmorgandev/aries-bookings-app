import { Page, Request, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { apiUser, page as pageOf, seed, user, variant } from '../support/fixture';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/admin-users, F3 regions: user-table, add-user, deactivate. Signed in as the seed's Admin.
// Reads come from the seeded app. Writes that would change the one shared database for every later test (the
// 201 of success, the 200 of deactivated) are answered with their fixture variants; refusals (violation) go to
// the real API, which writes nothing.
const SCREEN = 'admin-users';

const added = variant<{ request: { name: string; email: string }; response: { name: string; email: string; role: 'Member'; flags: string[]; isActive: boolean } }>('user-201');
const duplicate = variant<{ request: { name: string; email: string } }>('user-409');
const deactivation = variant<{ userId: string; request: { reason: string }; response: { id: string; name: string; email: string; role: 'Member'; flags: string[]; isActive: boolean } }>('deactivate-ben');
const ben = user('ben-carter');

const usersList = api('GET', '/api/users');
const createUser = api('POST', '/api/users');
const deactivateBen = api('POST', `/api/users/${ben.id}/deactivation`);

const table = (page: Page) => page.locator('[data-region="user-table"]');
const addForm = (page: Page) => page.locator('[data-region="add-user"]');
const dialog = (page: Page) => page.locator('[data-region="deactivate"]');

async function open(page: Page) {
  await signedInAs(page, 'Admin');
  await page.goto('/admin/users');
}

async function openReady(page: Page) {
  await open(page);
  await expect(table(page)).toContainText(ben.email);
}

async function fillAddUser(page: Page, name: string, email: string) {
  await addForm(page).getByLabel('Name').fill(name);
  await addForm(page).getByLabel('Email').fill(email);
  await addForm(page).getByLabel('Role').selectOption({ label: 'Member' });
}

async function askToDeactivateBen(page: Page) {
  await table(page).getByRole('button', { name: new RegExp(`Deactivate.*${ben.name}`) }).click();
  await dialog(page).getByLabel(/Reason/).fill(deactivation.request.reason);
}

const confirmDeactivation = (page: Page) => dialog(page).getByRole('button', { name: new RegExp(`^Deactivate ${ben.name}`) });

const states: Record<string, Reach> = {
  ready: openReady,

  loading: async (page) => {
    const list = await hold(page, usersList);
    await open(page);
    await list.sent;
  },

  empty: async (page) => {
    await answer(page, usersList, 200, pageOf([]));
    await open(page);
    await expect(table(page).locator('[data-comp^="empty-state"]')).toBeVisible();
  },

  error: async (page) => {
    await answer(page, usersList, 500, problem(500, 'Something went wrong'));
    await open(page);
    await expect(table(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  busy: async (page) => {
    const create = await hold(page, createUser);
    const deactivate = await hold(page, deactivateBen);
    await openReady(page);
    await fillAddUser(page, added.request.name, added.request.email);
    await addForm(page).getByRole('button', { name: 'Add user' }).click();
    await create.sent;
    await askToDeactivateBen(page);
    await confirmDeactivation(page).click();
    await deactivate.sent;
  },

  success: async (page) => {
    await answer(page, createUser, 201, { ...apiUser({ ...added.response, id: '0193b2c3-0000-7000-8000-000000000301', role: 'Member' }) });
    await openReady(page);
    await fillAddUser(page, added.request.name, added.request.email);
    await addForm(page).getByRole('button', { name: 'Add user' }).click();
    await expect(addForm(page).locator('[data-comp^="success-banner"]')).toBeVisible();
  },

  violation: async (page) => {
    await openReady(page);
    await fillAddUser(page, duplicate.request.name, duplicate.request.email);
    await addForm(page).getByRole('button', { name: 'Add user' }).click();
    await expect(addForm(page).locator('[data-comp^="error-summary"]')).toBeVisible();
  },

  confirm: async (page) => {
    await openReady(page);
    await askToDeactivateBen(page);
  },

  deactivated: async (page) => {
    await answer(page, deactivateBen, 200, apiUser({ ...deactivation.response, role: 'Member' }));
    await openReady(page);
    await askToDeactivateBen(page);
    await confirmDeactivation(page).click();
    await expect(dialog(page).locator('[data-comp^="success-banner"]')).toBeVisible();
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · admin-users · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// F3/10 (F3-10.3): a duplicate email sent to the real API (no route intercepted) reads the signed words of
// docs/design/screens/admin-users/violation.html:49 and :61, word for word, in the summary and on the email field.
test('USER-1 · admin-users · a duplicate email through the real API reads the signed words in the summary and on the email field', async ({ page }) => {
  await preparePage(page);
  await states.violation(page);

  const signed = 'maya.chen@example.com is already used by another user. Enter a different email.';
  await expect(addForm(page).locator('.k-error-summary__list li')).toHaveText([signed]);
  await expect(addForm(page).locator('.k-field__error')).toHaveText([signed]);
});

// bug1 (CI run 44450638491): busy holds its writes unanswered so that the one shared database stays as seeded, but a
// held request is no guarantee. In CI an axe test's busy page closed with its write still held and the write reached
// the API (CI's trace: the next page's real read already had the change); every later state then read a database the
// seed does not have (admin-users · ready · 390 listed Grace Owusu, its page 33 px taller), in whatever order the run
// put them. Here the hold is let go on purpose with page.unrouteAll(), which sends a held request on (Playwright
// 1.65.1), as the closing page did by chance; the next test, on the same worker and in this fixed order, must still
// read the seed.
test.describe.serial('admin-users · held writes and the shared database', () => {
  test('A11Y-1 · admin-users · busy, then its held writes let go, as a closing page can let them go', async ({ page }) => {
    const writes: Request[] = [];
    page.on('request', (r) => {
      if (r.method() === 'POST' && new URL(r.url()).pathname.startsWith('/api/users')) writes.push(r);
    });
    await preparePage(page);
    await states.busy(page);
    expect(writes.map((w) => new URL(w.url()).pathname), 'busy holds its two writes').toEqual(['/api/users', `/api/users/${ben.id}/deactivation`]);
    await page.unrouteAll();
    await Promise.all(writes.map((w) => w.response()));
  });

  test('A11Y-1 · admin-users · ready after busy lists exactly the seeded users, with Ben Carter still active', async ({ page }) => {
    await preparePage(page);
    await states.ready(page);
    const listed = (await table(page).getByRole('rowheader').allInnerTexts()).map((n) => n.trim()).sort();
    const seeded = seed.users.map((u) => u.name).sort();
    expect(listed.filter((n) => !seeded.includes(n)),
      'users on ready that the seed does not have: a busy state\'s held POST /api/users reached the shared database').toEqual([]);
    expect(listed, 'ready lists exactly the seeded users').toEqual(seeded);
    await expect(table(page).getByRole('button', { name: new RegExp(`Deactivate.*${ben.name}`) }),
      `${ben.name} is still active as seeded (a busy state's held deactivation did not reach the shared database)`).toHaveCount(1);
  });
});
