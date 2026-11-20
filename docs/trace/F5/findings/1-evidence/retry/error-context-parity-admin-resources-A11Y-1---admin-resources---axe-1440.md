# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\admin-resources.spec.ts >> A11Y-1 · admin-resources · axe
- Location: parity\admin-resources.spec.ts:110:1

# Error details

```
Error: expect(locator).toContainText(expected) failed

Locator: locator('[data-region="resource-table"]')
Expected substring: "AR73 VAN"
Received string:    "Rooms and cars · LoadingResourceSeatsTypeFeaturesPlateStatusLocation"
Timeout: 5000ms

Call log:
  - Expect "toContainText" locator('[data-region="resource-table"]') with timeout 5000ms
  - waiting for locator('[data-region="resource-table"]')
    14 × locator resolved to <section class="s-stack" aria-busy="true" data-req="RES-1 API-4" aria-label="Rooms and cars" data-region="resource-table">…</section>
       - unexpected value "Rooms and cars · LoadingResourceSeatsTypeFeaturesPlateStatusLocation"

```

```yaml
- region "Rooms and cars":
  - region "Rooms and cars · Loading":
    - table "Rooms and cars · Loading":
      - caption:
        - strong: Rooms and cars
        - text: · Loading
      - rowgroup:
        - row "Resource Seats Type Features Plate Status Location":
          - columnheader "Resource"
          - columnheader "Seats"
          - columnheader "Type"
          - columnheader "Features"
          - columnheader "Plate"
          - columnheader "Status"
          - columnheader "Location"
      - rowgroup:
        - row:
          - rowheader
          - cell
          - cell
          - cell
          - cell
          - cell
          - cell
        - row:
          - rowheader
          - cell
          - cell
          - cell
          - cell
          - cell
          - cell
        - row:
          - rowheader
          - cell
          - cell
          - cell
          - cell
          - cell
          - cell
        - row:
          - rowheader
          - cell
          - cell
          - cell
          - cell
          - cell
          - cell
        - row:
          - rowheader
          - cell
          - cell
          - cell
          - cell
          - cell
          - cell
        - row:
          - rowheader
          - cell
          - cell
          - cell
          - cell
          - cell
          - cell
```

# Test source

```ts
  1   | import { Page, Request, expect, test } from '@playwright/test';
  2   | import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
  3   | import { cateringRetireVariant, menu, readResponse } from '../support/constraints';
  4   | import { page as pageOf, resource, variant } from '../support/fixture';
  5   | import { ROLE_REFUSED_DETAIL, roleRefused } from '../support/pinned-problems';
  6   | import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';
  7   | 
  8   | // docs/design/screens/admin-resources, F3 regions: resource-table, add-resource (catering-items is F5's). Signed in
  9   | // as the seed's Admin. The 201 of success is answered with variant resource-201 so the shared database keeps the
  10  | // seed's nine resources for every other test; the 409 of violation (resource-409) comes from the real API.
  11  | const SCREEN = 'admin-resources';
  12  | 
  13  | interface ResourceVariant {
  14  |   request: { name: string; typeCode: string; location: string; seats: number; features: string[] };
  15  |   response: { name: string; typeCode: string; location: string; seats: number; features: string[]; plate: string | null; isRetired: boolean };
  16  | }
  17  | const added = variant<ResourceVariant>('resource-201');
  18  | const duplicate = variant<ResourceVariant>('resource-409');
  19  | 
  20  | const resourcesList = api('GET', '/api/resources');
  21  | const createResource = api('POST', '/api/resources');
  22  | 
  23  | const table = (page: Page) => page.locator('[data-region="resource-table"]');
  24  | const addForm = (page: Page) => page.locator('[data-region="add-resource"]');
  25  | 
  26  | const FEATURE_LABEL: Record<string, string> = { Screen: 'Screen', VideoConference: 'Video conference', Whiteboard: 'Whiteboard' };
  27  | 
  28  | async function open(page: Page) {
  29  |   await signedInAs(page, 'Admin');
  30  |   await page.goto('/admin/resources');
  31  | }
  32  | 
  33  | async function openReady(page: Page) {
  34  |   await open(page);
> 35  |   await expect(table(page)).toContainText(resource('van').plate ?? '');
      |                             ^ Error: expect(locator).toContainText(expected) failed
  36  | }
  37  | 
  38  | async function fillRoom(page: Page, room: ResourceVariant['request']) {
  39  |   await addForm(page).getByLabel('Name').fill(room.name);
  40  |   await addForm(page).getByLabel('Type').selectOption({ label: room.typeCode });
  41  |   await addForm(page).getByLabel('Seats').fill(String(room.seats));
  42  |   await addForm(page).getByLabel('Location').fill(room.location);
  43  |   for (const feature of room.features) await addForm(page).getByLabel(FEATURE_LABEL[feature]).check();
  44  | }
  45  | 
  46  | const addButton = (page: Page) => addForm(page).getByRole('button', { name: 'Add resource' });
  47  | 
  48  | const states: Record<string, Reach> = {
  49  |   ready: openReady,
  50  | 
  51  |   loading: async (page) => {
  52  |     const list = await hold(page, resourcesList);
  53  |     await open(page);
  54  |     await list.sent;
  55  |   },
  56  | 
  57  |   empty: async (page) => {
  58  |     await answer(page, resourcesList, 200, pageOf([]));
  59  |     await open(page);
  60  |     await expect(table(page)).toContainText('No rooms or cars yet');
  61  |   },
  62  | 
  63  |   error: async (page) => {
  64  |     await answer(page, resourcesList, 500, problem(500, 'Something went wrong'));
  65  |     await open(page);
  66  |     await expect(table(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  67  |   },
  68  | 
  69  |   // The signed overflow page holds the same nine rows as ready; the variant is the table's wrapping at width.
  70  |   overflow: openReady,
  71  | 
  72  |   busy: async (page) => {
  73  |     const create = await hold(page, createResource);
  74  |     await openReady(page);
  75  |     await fillRoom(page, added.request);
  76  |     await addButton(page).click();
  77  |     await create.sent;
  78  |   },
  79  | 
  80  |   success: async (page) => {
  81  |     await answer(page, createResource, 201, {
  82  |       id: '0193b2c3-0000-7000-8000-000000000401', name: added.response.name, type: added.response.typeCode,
  83  |       location: added.response.location, description: '', seats: added.response.seats, features: added.response.features,
  84  |       plate: added.response.plate, retired: added.response.isRetired,
  85  |     });
  86  |     await openReady(page);
  87  |     await fillRoom(page, added.request);
  88  |     await addButton(page).click();
  89  |     await expect(addForm(page).locator('[data-comp^="success-banner"]')).toBeVisible();
  90  |   },
  91  | 
  92  |   violation: async (page) => {
  93  |     await openReady(page);
  94  |     await fillRoom(page, duplicate.request);
  95  |     await addButton(page).click();
  96  |     await expect(addForm(page).locator('[data-comp^="error-summary"]')).toBeVisible();
  97  |   },
  98  | 
  99  |   // Signed in as Admin, the list read refused for the role (the API decides, web-architecture C5), with the API's own
  100 |   // role refusal (api-contract C2.8, F3/10).
  101 |   forbidden: async (page) => {
  102 |     await answer(page, resourcesList, 403, roleRefused('/api/resources'));
  103 |     await open(page);
  104 |     await expect(table(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  105 |   },
  106 | };
  107 | 
  108 | parityTests(SCREEN, states);
  109 | 
  110 | test('A11Y-1 · admin-resources · axe', async ({ context }) => {
  111 |   expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
  112 | });
  113 | 
  114 | // F3/7 (F3-7.3): the forbidden page's "Back to find" (docs/design/screens/admin-resources/forbidden.html:33) is a link
  115 | // out of the refused page. Enter on it navigates inside the app to /find, and the refused list is not read again.
  116 | // From F4 on, /find is the find screen (app.routes.ts, Finding: F4/3); F3-7.3's '**' not-found answer held only in F3.
  117 | test('USER-2 · admin-resources · forbidden · Enter on Back to find opens /find in the app with no second resource read', async ({ page }) => {
  118 |   const listReads: string[] = [];
  119 |   page.on('request', (request) => {
  120 |     if (request.method() === 'GET' && new URL(request.url()).pathname === '/api/resources') listReads.push(request.url());
  121 |   });
  122 |   await preparePage(page);
  123 |   await states.forbidden(page);
  124 |   expect(listReads.length, 'GET /api/resources reads on reaching forbidden').toBe(1);
  125 | 
  126 |   const back = page.locator('[data-region="page-header"]').getByRole('link', { name: 'Back to find', exact: true });
  127 |   await expect(back).toHaveCount(1);
  128 |   // A full document load would drop this marker; a client-side navigation keeps it.
  129 |   await page.evaluate(() => ((window as unknown as Record<string, unknown>)['__f3BackToFind'] = 'same document'));
  130 |   await back.focus();
  131 |   await page.keyboard.press('Enter');
  132 | 
  133 |   await expect(page).toHaveURL((url) => url.pathname === '/find');
  134 |   await expect(page.locator('[data-region="page-header"] h1')).toHaveText('Find');
  135 |   const searchForm = page.locator('[data-region="search-form"]');
```