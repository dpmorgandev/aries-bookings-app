import { Page, Request, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { cateringRetireVariant, menu, readResponse } from '../support/constraints';
import { page as pageOf, resource, variant } from '../support/fixture';
import { ROLE_REFUSED_DETAIL, roleRefused } from '../support/pinned-problems';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/admin-resources, F3 regions: resource-table, add-resource (catering-items is F5's). Signed in
// as the seed's Admin. The 201 of success is answered with variant resource-201 so the shared database keeps the
// seed's nine resources for every other test; the 409 of violation (resource-409) comes from the real API.
const SCREEN = 'admin-resources';

interface ResourceVariant {
  request: { name: string; typeCode: string; location: string; seats: number; features: string[] };
  response: { name: string; typeCode: string; location: string; seats: number; features: string[]; plate: string | null; isRetired: boolean };
}
const added = variant<ResourceVariant>('resource-201');
const duplicate = variant<ResourceVariant>('resource-409');

const resourcesList = api('GET', '/api/resources');
const createResource = api('POST', '/api/resources');

const table = (page: Page) => page.locator('[data-region="resource-table"]');
const addForm = (page: Page) => page.locator('[data-region="add-resource"]');

const FEATURE_LABEL: Record<string, string> = { Screen: 'Screen', VideoConference: 'Video conference', Whiteboard: 'Whiteboard' };

async function open(page: Page) {
  await signedInAs(page, 'Admin');
  await page.goto('/admin/resources');
}

async function openReady(page: Page) {
  await open(page);
  await expect(table(page)).toContainText(resource('van').plate ?? '');
}

async function fillRoom(page: Page, room: ResourceVariant['request']) {
  await addForm(page).getByLabel('Name').fill(room.name);
  await addForm(page).getByLabel('Type').selectOption({ label: room.typeCode });
  await addForm(page).getByLabel('Seats').fill(String(room.seats));
  await addForm(page).getByLabel('Location').fill(room.location);
  for (const feature of room.features) await addForm(page).getByLabel(FEATURE_LABEL[feature]).check();
}

const addButton = (page: Page) => addForm(page).getByRole('button', { name: 'Add resource' });

const states: Record<string, Reach> = {
  ready: openReady,

  loading: async (page) => {
    const list = await hold(page, resourcesList);
    await open(page);
    await list.sent;
  },

  empty: async (page) => {
    await answer(page, resourcesList, 200, pageOf([]));
    await open(page);
    await expect(table(page)).toContainText('No rooms or cars yet');
  },

  error: async (page) => {
    await answer(page, resourcesList, 500, problem(500, 'Something went wrong'));
    await open(page);
    await expect(table(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  // The signed overflow page holds the same nine rows as ready; the variant is the table's wrapping at width.
  overflow: openReady,

  busy: async (page) => {
    const create = await hold(page, createResource);
    await openReady(page);
    await fillRoom(page, added.request);
    await addButton(page).click();
    await create.sent;
  },

  success: async (page) => {
    await answer(page, createResource, 201, {
      id: '0193b2c3-0000-7000-8000-000000000401', name: added.response.name, type: added.response.typeCode,
      location: added.response.location, description: '', seats: added.response.seats, features: added.response.features,
      plate: added.response.plate, retired: added.response.isRetired,
    });
    await openReady(page);
    await fillRoom(page, added.request);
    await addButton(page).click();
    await expect(addForm(page).locator('[data-comp^="success-banner"]')).toBeVisible();
  },

  violation: async (page) => {
    await openReady(page);
    await fillRoom(page, duplicate.request);
    await addButton(page).click();
    await expect(addForm(page).locator('[data-comp^="error-summary"]')).toBeVisible();
  },

  // Signed in as Admin, the list read refused for the role (the API decides, web-architecture C5), with the API's own
  // role refusal (api-contract C2.8, F3/10).
  forbidden: async (page) => {
    await answer(page, resourcesList, 403, roleRefused('/api/resources'));
    await open(page);
    await expect(table(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · admin-resources · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// F3/7 (F3-7.3): the forbidden page's "Back to find" (docs/design/screens/admin-resources/forbidden.html:33) is a link
// out of the refused page. Enter on it navigates inside the app to /find, and the refused list is not read again.
// From F4 on, /find is the find screen (app.routes.ts, Finding: F4/3); F3-7.3's '**' not-found answer held only in F3.
test('USER-2 · admin-resources · forbidden · Enter on Back to find opens /find in the app with no second resource read', async ({ page }) => {
  const listReads: string[] = [];
  page.on('request', (request) => {
    if (request.method() === 'GET' && new URL(request.url()).pathname === '/api/resources') listReads.push(request.url());
  });
  await preparePage(page);
  await states.forbidden(page);
  expect(listReads.length, 'GET /api/resources reads on reaching forbidden').toBe(1);

  const back = page.locator('[data-region="page-header"]').getByRole('link', { name: 'Back to find', exact: true });
  await expect(back).toHaveCount(1);
  // A full document load would drop this marker; a client-side navigation keeps it.
  await page.evaluate(() => ((window as unknown as Record<string, unknown>)['__f3BackToFind'] = 'same document'));
  await back.focus();
  await page.keyboard.press('Enter');

  await expect(page).toHaveURL((url) => url.pathname === '/find');
  await expect(page.locator('[data-region="page-header"] h1')).toHaveText('Find');
  const searchForm = page.locator('[data-region="search-form"]');
  await expect(searchForm).toBeVisible();
  await expect(searchForm.getByRole('search', { name: 'Find a resource', exact: true })).toBeVisible();
  await expect(page.locator('[data-region="message"]')).toHaveCount(0);
  await expect(page.getByText('There is no page at /find.')).toHaveCount(0);
  expect(await page.evaluate(() => (window as unknown as Record<string, unknown>)['__f3BackToFind'])).toBe('same document');
  expect(listReads.length, 'GET /api/resources reads after Back to find').toBe(1);
});

// F3/10 (F3-10.3): a duplicate name sent to the real API (no route intercepted) reads the signed words of
// docs/design/screens/admin-resources/violation.html:50 and :57, word for word, in the summary and on the name field.
test('RES-1 · admin-resources · a duplicate name through the real API reads the signed words in the summary and on the name field', async ({ page }) => {
  await preparePage(page);
  await states.violation(page);

  const signed = 'A resource called Thames already exists. Choose another name.';
  await expect(addForm(page).locator('.k-error-summary__list li')).toHaveText([signed]);
  await expect(addForm(page).locator('.k-field__error')).toHaveText([signed]);
});

// F3/10 (F3-10.6): the list read refused with the API's real role refusal shows the screen's own signed line
// (docs/design/screens/admin-resources/forbidden.html:45-46, web-architecture C7), never the API's detail.
test('USER-2 · admin-resources · forbidden shows its own signed line, not the API detail', async ({ page }) => {
  await preparePage(page);
  await states.forbidden(page);

  const alert = table(page).locator('[data-comp^="inline-alert"]');
  await expect(alert.locator('.k-inline-alert__title')).toHaveText('You don’t have access to this.');
  await expect(alert.locator('.k-inline-alert__text')).toHaveText('Only admins can see and change resources. Go back to find to book a room or car.');
  await expect(page.locator('main')).not.toContainText(ROLE_REFUSED_DETAIL);
});

// --- F5: the catering menu (catering-items, RES-4) ------------------------------------------------------------------
//
// catering-items is checked by the parity tests above through ready, empty, busy and success (it is in scope now).
// The tests below read the menu from the real API; an add is held at the sink and a retirement is answered with
// variant catering-retire, so the shared database keeps the seed's five items for every other test. The fixture has
// no row for an added item; the red API tests' Cheese board stands in. The signed region has no rename control and
// no reason field for a retirement (C8.3's reason is optional, so Retire sends `{}`).

const menuRegion = (page: Page) => page.locator('[data-region="catering-items"]');
const menuRows = (page: Page) => menuRegion(page).locator('tbody tr');
const addMenuItem = (page: Page) => menuRegion(page).getByRole('button', { name: /^(Add menu item|Adding…)$/ });
const menuRead = api('GET', '/api/catering-items');

test('RES-4 · admin-resources · the catering menu lists each item GET /api/catering-items sent, Active, each with its Retire button', async ({ page }) => {
  await preparePage(page);
  const read = readResponse(page, '/api/catering-items');
  await openReady(page);
  const items = (await (await read).json()) as { name: string; retired: boolean }[];
  expect(items.map((i) => i.name), 'the API’s menu is the seed’s').toEqual(menu.map((i) => i.name));

  await expect(menuRows(page)).toHaveCount(items.length);
  for (const [n, item] of items.entries()) {
    await expect(menuRows(page).nth(n)).toContainText(item.name);
    await expect(menuRows(page).nth(n)).toContainText(item.retired ? 'Retired' : 'Active');
    await expect(menuRows(page).nth(n).getByRole('button', { name: `Retire ${item.name}`, exact: true })).toHaveCount(item.retired ? 0 : 1);
  }
  await expect(menuRegion(page)).toContainText(`Menu items · ${items.length} · none retired`);
});

// RES-4, UX-2: Add menu item sends one POST, held, with exactly the red API tests' {name, description}.
test('UX-2 · admin-resources · a double click on Add menu item sends one POST with exactly {name, description}, and the button is busy', async ({ page }) => {
  const posts: Request[] = [];
  page.on('request', (r) => {
    if (r.method() === 'POST' && new URL(r.url()).pathname === '/api/catering-items') posts.push(r);
  });
  await preparePage(page);
  await openReady(page);
  await expect(menuRegion(page), 'the catering menu').toBeVisible();
  await menuRegion(page).getByLabel('New menu item').fill('Cheese board');
  const adding = await hold(page, api('POST', '/api/catering-items'));
  await addMenuItem(page).dblclick();
  await adding.sent;

  await expect(addMenuItem(page)).toBeDisabled();
  await expect(addMenuItem(page)).toHaveAttribute('aria-busy', 'true');
  expect(posts.length, 'POST /api/catering-items requests').toBe(1);
  expect(JSON.parse(posts[0].postData() ?? 'null')).toStrictEqual({ name: 'Cheese board', description: 'Cheese board' });
});

// RES-4: Retire Fruit bowl, answered with variant catering-retire; the row then reads Retired with no Retire button.
// api-contract C8.3's retirement body is `{reason?}`, the reason optional, and the signed region has no reason field
// (F5, David 2026-11-20): one click on Retire sends exactly `{}`.
test('RES-4 · admin-resources · one click on Retire Fruit bowl sends exactly {} with no reason asked, and, answered as variant catering-retire, shows Fruit bowl Retired with no Retire button', async ({ page }) => {
  const retired = cateringRetireVariant.response;
  const asApi = { id: retired.id, name: retired.name, description: retired.description, retired: retired.isRetired };
  const retirementPath = `/api/catering-items/${cateringRetireVariant.itemId}/retirement`;
  const posts: Request[] = [];
  page.on('request', (r) => {
    if (r.method() === 'POST' && new URL(r.url()).pathname === retirementPath) posts.push(r);
  });
  await preparePage(page);
  await openReady(page);
  await expect(menuRows(page)).toHaveCount(menu.length);
  await answer(page, api('POST', retirementPath), 200, asApi);
  await answer(page, menuRead, 200, menu.map((i) => (i.id === asApi.id ? asApi : i)));
  await menuRegion(page).getByRole('button', { name: 'Retire Fruit bowl', exact: true }).click();

  const fruit = menuRows(page).filter({ hasText: 'Fruit bowl' });
  await expect(fruit).toContainText('Retired');
  await expect(menuRegion(page).getByLabel(/Reason/), 'the signed catering-items region has no reason field').toHaveCount(0);
  expect(posts.length, `POST ${retirementPath} requests`).toBe(1);
  expect(JSON.parse(posts[0].postData() ?? 'null'), 'C8.3 `{reason?}` with no reason').toStrictEqual({});
  await expect(fruit).toContainText('Retired');
  await expect(fruit.getByRole('button', { name: 'Retire Fruit bowl', exact: true })).toHaveCount(0);
});
