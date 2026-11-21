import { Page, Request, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { apiResource, futureBookingsOf, page as pageOf, resource, variant } from '../support/fixture';
import { ROLE_REFUSED_DETAIL, roleRefused } from '../support/pinned-problems';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';
import { previewRows, readResponse, rulesResponse } from '../support/constraints';
import { filtersOf } from '../support/utilisation';
import { expectParity, regionsInScope } from '../parity';

// docs/design/screens/admin-resource, F3 regions: resource-form, retire, block. `block` is drawn here but its
// behaviour (RES-5) is a later node's: F3 checks only that it is present, in order (the dispatch's ruling).
//
// Retire lists the resource's future bookings first (RES-2). F3's seed has no bookings (they arrive with the
// bookings node), so the read of them, `GET /api/bookings?resourceId=<id>` (api-contract C8.6), is answered with
// the seed rows the signed pages show: Board Room's five (preview) and Hampstead's two (confirm, busy, success,
// variant retire-res2). The retirement itself is answered in success so the shared database keeps Hampstead in
// service for every other test; the resource reads after it then say retired, as the API would.
const SCREEN = 'admin-resource';

const boardRoom = resource('board-room');
const hampstead = resource('hampstead');
const retirement = variant<{ request: { resourceId: string; reason: string }; response: { resourceId: string; affectedBookings: string[] } }>('retire-res2');

const form = (page: Page) => page.locator('[data-region="resource-form"]');
const retire = (page: Page) => page.locator('[data-region="retire"]');
const readOf = (id: string) => api('GET', `/api/resources/${id}`);

async function answerFutureBookings(page: Page, id: string) {
  await answer(page, api('GET', '/api/bookings', { resourceId: id }), 200, pageOf(futureBookingsOf(id)));
}

async function open(page: Page, id: string) {
  await signedInAs(page, 'Admin');
  await page.goto(`/admin/resources/${id}`);
}

async function openReady(page: Page, id: string, name: string) {
  await open(page, id);
  await expect(form(page).getByLabel('Name')).toHaveValue(name);
}

/** Retire → the future bookings, listed first (preview). */
async function startRetiring(page: Page, id: string, name: string) {
  await answerFutureBookings(page, id);
  await openReady(page, id, name);
  await form(page).getByRole('button', { name: new RegExp(`^Retire ${name}`) }).click();
  await expect(retire(page).locator('[data-comp^="impact-list"]')).toBeVisible();
}

/** … → the confirm dialog, with the reason given (confirm). */
async function askToRetireHampstead(page: Page) {
  await startRetiring(page, hampstead.id, hampstead.name);
  await retire(page).getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) }).click();
  await retire(page).getByLabel(/Reason/).fill(retirement.request.reason);
}

const confirmRetirement = (page: Page) => retire(page).locator('[data-comp^="confirm-dialog"]').getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) });

const states: Record<string, Reach> = {
  ready: (page) => openReady(page, boardRoom.id, boardRoom.name),

  // F6/3: utilisation-summary (in scope from F6) has its own read, so the signed loading page holds it as well as the
  // resource read; both are in flight.
  loading: async (page) => {
    const read = await hold(page, readOf(boardRoom.id));
    const use = await hold(page, api('GET', '/api/utilisation', { resourceId: boardRoom.id }));
    await open(page, boardRoom.id);
    await Promise.all([read.sent, use.sent]);
  },

  error: async (page) => {
    await answer(page, readOf(boardRoom.id), 500, problem(500, 'Something went wrong'));
    await open(page, boardRoom.id);
    await expect(form(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  busy: async (page) => {
    const retiring = await hold(page, api('POST', `/api/resources/${hampstead.id}/retirement`));
    await askToRetireHampstead(page);
    await confirmRetirement(page).click();
    await retiring.sent;
  },

  success: async (page) => {
    const retired = { ...apiResource(hampstead), retired: true };
    const affected = futureBookingsOf(hampstead.id).filter((b) => retirement.response.affectedBookings.includes(b.id));
    await askToRetireHampstead(page);
    await answer(page, readOf(hampstead.id), 200, retired);
    await answer(page, api('POST', `/api/resources/${hampstead.id}/retirement`), 200, { resource: retired, affectedBookings: affected });
    await confirmRetirement(page).click();
    await expect(retire(page).locator('[data-comp^="success-banner"]')).toBeVisible();
  },

  // Shape errors, caught before anything is sent or by the API's 400: the name and the seats emptied.
  violation: async (page) => {
    await openReady(page, boardRoom.id, boardRoom.name);
    await form(page).getByLabel('Name').fill('');
    await form(page).getByLabel('Seats').fill('');
    await form(page).getByRole('button', { name: 'Save resource' }).click();
    await expect(form(page).locator('[data-comp^="error-summary"]')).toBeVisible();
  },

  // Found at F5 green (B1): the signed preview page shows the retire preview and the rules' preview together, so its
  // state is reached with both (retireWithTheRulesPreview, in the F5 section below).
  preview: (page) => retireWithTheRulesPreview(page),

  confirm: askToRetireHampstead,

  // Signed in as Admin, the read refused for the role (the API decides, web-architecture C5), with the API's own role
  // refusal (api-contract C2.8, F3/10).
  forbidden: async (page) => {
    await answer(page, readOf(boardRoom.id), 403, roleRefused(`/api/resources/${boardRoom.id}`));
    await open(page, boardRoom.id);
    await expect(form(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },
};

parityTests(SCREEN, states, { presenceOnly: ['block'] });

test('A11Y-1 · admin-resource · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// F6/8 (F6-8.2): api-contract C8.8, "A booking or resource page links here with entityId set". The success state as
// its parity test reaches and checks it (the retirement answered, so the shared database keeps Hampstead in service),
// then the banner's history link followed: the activity page opens on Hampstead's own history, read once with
// entityId and no other filter, never the unfiltered list of every user's entries.
test('AUDIT-2 · F6-8.2 · admin-resource · success: See every change to Hampstead opens /activity?entityId=<Hampstead>, read once with that filter alone', async ({ page }) => {
  await preparePage(page);
  await states.success(page);
  await expectParity(page, SCREEN, 'success', regionsInScope(SCREEN), { presenceOnly: ['block'] });

  const activityReads: Request[] = [];
  page.on('request', (r) => {
    if (r.method() === 'GET' && new URL(r.url()).pathname === '/api/activity-entries') activityReads.push(r);
  });
  const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === '/api/activity-entries', { timeout: 10_000 });
  await retire(page).locator('[data-comp^="success-banner"]').getByRole('link', { name: `See every change to ${hampstead.name}`, exact: true }).click();
  await page.waitForURL((url) => url.pathname === '/activity');

  const opened = new URL(page.url());
  expect(opened.pathname).toBe('/activity');
  expect(Object.fromEntries(opened.searchParams), 'the activity page URL').toStrictEqual({ entityId: hampstead.id });
  await read;
  await expect(page.locator('[data-region="entries"]')).not.toHaveAttribute('aria-busy', 'true');
  expect(activityReads.length, 'GET /api/activity-entries requests').toBe(1);
  // F6/9 (F6-9.1): API-4's paging defaults (page=1, pageSize=25) are not filters; any other value or filter still fails.
  const query = filtersOf(activityReads[0]!.url());
  expect(query, 'GET /api/activity-entries query, API-4 defaults left out').toStrictEqual({ entityId: hampstead.id });
});

// F3/10 (F3-10.5): the name and seats emptied are caught by the form's shape check before anything is sent, and its
// summary reads the signed lines of docs/design/screens/admin-resource/violation.html:51-52, word for word, in order.
test('RES-2 · admin-resource · emptied name and seats read the signed shape messages, in order, and send no PUT', async ({ page }) => {
  const putsSent: string[] = [];
  page.on('request', (request) => {
    if (request.method() === 'PUT' && new URL(request.url()).pathname.startsWith('/api/resources/')) putsSent.push(request.url());
  });
  await preparePage(page);
  await states.violation(page);

  await expect(form(page).locator('.k-error-summary__list li')).toHaveText([
    'The name is empty. Enter a name for this resource.',
    'Seats is empty. Enter a whole number of seats, 1 or more.',
  ]);
  expect(putsSent, 'PUT /api/resources/{id} requests').toEqual([]);
});

// F3/10 (F3-10.6): the read refused with the API's real role refusal shows the screen's own signed line
// (docs/design/screens/admin-resource/forbidden.html:47-48, web-architecture C7), never the API's detail.
test('USER-2 · admin-resource · forbidden shows its own signed line, not the API detail', async ({ page }) => {
  await preparePage(page);
  await states.forbidden(page);

  const alert = form(page).locator('[data-comp^="inline-alert"]');
  await expect(alert.locator('.k-inline-alert__title')).toHaveText('You don’t have access to this.');
  await expect(alert.locator('.k-inline-alert__text'))
    .toHaveText('Resource settings are for admins, and you are signed in as a member. Go back to find to book a room.');
  await expect(page.locator('main')).not.toContainText(ROLE_REFUSED_DETAIL);
});

// bug1 (CI run 44450638491): busy holds the retirement unanswered so that the one shared database keeps Hampstead in
// service, but a held request is no guarantee. In CI's A11Y-1 · admin-resource · axe the busy page at 390 closed with
// its POST still held; the next page's real read of Hampstead said retired (CI's trace, 03:22:57 false, 03:22:59
// true), and every later Retire Hampstead click waited out its test (busy, success, confirm · 390; the axe test at its
// 9-minute limit). Here the hold is let go on purpose with page.unrouteAll(), which sends a held request on
// (Playwright 1.65.1), as the closing page did by chance; the next test, on the same worker and in this fixed order,
// must still read the seed.
test.describe.serial('admin-resource · held writes and the shared database', () => {
  test('A11Y-1 · admin-resource · busy, then its held retirement let go, as a closing page can let it go', async ({ page }) => {
    const writes: Request[] = [];
    page.on('request', (r) => {
      if (r.method() === 'POST' && new URL(r.url()).pathname.startsWith('/api/resources/')) writes.push(r);
    });
    await preparePage(page);
    await states.busy(page);
    expect(writes.map((w) => new URL(w.url()).pathname), 'busy holds one write').toEqual([`/api/resources/${hampstead.id}/retirement`]);
    await page.unrouteAll();
    await Promise.all(writes.map((w) => w.response()));
  });

  test('A11Y-1 · admin-resource · Hampstead after busy is still in service as seeded, its Retire button there', async ({ page }) => {
    await preparePage(page);
    const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === `/api/resources/${hampstead.id}`);
    await openReady(page, hampstead.id, hampstead.name);
    const body = (await (await read).json()) as { retired: boolean };
    expect(body.retired, `GET /api/resources/${hampstead.id}: ${hampstead.name} is already retired, which the seed is not; a busy state's held POST /api/resources/${hampstead.id}/retirement reached the shared database`).toBe(false);
    await expect(form(page).getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) }),
      `${hampstead.name}'s Retire button in resource-form (gone once it is retired)`).toHaveCount(1);
  });
});

// F4 (RES-5, RES-2, UX-1, UX-2): the block region's behaviour and the retire preview's real read, added after F3's
// tests above, which stay as they are (F3's parity keeps `block` presence-only; these check it in full). The block
// is variant block-res5's: Board Room, Tue 24/11/2026 08:00–19:00, "Projector replacement". It clashes with Priya
// Shah's Supplier meeting 13:00–16:00 (seed 826), so the first POST is the real API's 409 with clashingBookings[],
// which writes nothing; the confirm (cancelClashes: true) is held, never sent, so the shared database keeps 826
// (bug1). Block states taken: ready (the empty form) and preview (the clash listed first). Its busy and success
// states are the retire flow's, on Hampstead, with the block form idle as in ready.
const blockRegion = (page: Page) => page.locator('[data-region="block"]');
const blocksPath = `/api/resources/${boardRoom.id}/blocks`;
const blockVariant = variant<{ request: { start: string; end: string; reason: string } }>('block-res5');
const blockConfirm = (page: Page) => blockRegion(page).getByRole('button', { name: /^(Block Board Room and cancel 1 booking|Blocking…)$/ });
const bodyOfPost = (r: Request) => JSON.parse(r.postData() ?? '{}') as Record<string, unknown>;

function blockPostsOf(page: Page): Request[] {
  const posts: Request[] = [];
  page.on('request', (r) => {
    if (r.method() === 'POST' && new URL(r.url()).pathname === blocksPath) posts.push(r);
  });
  return posts;
}

async function typeIntoBlock(page: Page, label: string | RegExp, value: string) {
  const field = blockRegion(page).getByLabel(label, typeof label === 'string' ? { exact: true } : {});
  await field.fill(value);
  await field.press('Escape');
  await field.blur();
}

/** Board Room → the block form filled as variant block-res5 and Block Board Room pressed (the API's 409 comes back). */
async function blockBoardRoom(page: Page) {
  await openReady(page, boardRoom.id, boardRoom.name);
  await typeIntoBlock(page, 'From date', '24/11/2026');
  await typeIntoBlock(page, 'From time', '08:00');
  await typeIntoBlock(page, 'To date', '24/11/2026');
  await typeIntoBlock(page, 'To time', '19:00');
  await typeIntoBlock(page, /^Reason/, blockVariant.request.reason);
  await blockRegion(page).getByRole('button', { name: /^Block Board Room$/ }).click();
}

test('RES-5 · admin-resource · block · ready · the empty block form, with Block Board Room, as signed', async ({ page }) => {
  await preparePage(page);
  await openReady(page, boardRoom.id, boardRoom.name);
  await expect(blockRegion(page).getByRole('button', { name: /^Block Board Room$/ })).toBeVisible();
  await expectParity(page, SCREEN, 'ready', ['block']);
});

test('RES-5 · admin-resource · block · preview · the real 409 lists Priya Shah’s Supplier meeting 24/11/2026 13:00–16:00 first, as signed, and cancels nothing', async ({ page }) => {
  const posts = blockPostsOf(page);
  await preparePage(page);
  const refused = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === blocksPath);
  await blockBoardRoom(page);
  const response = await refused;

  expect(response.status(), `POST …/blocks answered ${await response.text()}`).toBe(409);
  const rows = blockRegion(page).locator('[data-comp^="impact-list"] tbody tr');
  await expect(rows).toHaveCount(1);
  await expect(rows.first()).toContainText('24/11/2026');
  await expect(rows.first()).toContainText('13:00–16:00');
  await expect(rows.first()).toContainText('Priya Shah');
  await expect(rows.first()).toContainText('Supplier meeting');
  await expect(blockConfirm(page)).toBeEnabled();
  await expectParity(page, SCREEN, 'preview', ['block']);
  expect(posts.length, 'one POST …/blocks before the confirm').toBe(1);
  const sent = bodyOfPost(posts[0]);
  expect(Object.keys(sent).sort()).toEqual(['cancelClashes', 'end', 'reason', 'start']);
  expect({ ...sent, start: new Date(String(sent['start'])).toISOString(), end: new Date(String(sent['end'])).toISOString() }).toStrictEqual({
    start: new Date(blockVariant.request.start).toISOString(), end: new Date(blockVariant.request.end).toISOString(),
    reason: blockVariant.request.reason, cancelClashes: false,
  });
});

test('UX-2 · admin-resource · block · a double click on Block Board Room and cancel 1 booking sends one POST with cancelClashes: true and a new Idempotency-Key, and the button is busy', async ({ page }) => {
  const posts = blockPostsOf(page);
  await preparePage(page);
  await blockBoardRoom(page);
  await expect(blockConfirm(page)).toBeEnabled();
  const held = await hold(page, api('POST', blocksPath));
  await blockConfirm(page).dblclick();
  await held.sent;

  await expect(blockConfirm(page)).toBeDisabled();
  await expect(blockConfirm(page)).toHaveAttribute('aria-busy', 'true');
  expect(posts.length, 'the refused POST and one confirm').toBe(2);
  expect(bodyOfPost(posts[1])).toMatchObject({ cancelClashes: true, reason: blockVariant.request.reason });
  const [first, second] = posts.map((p) => p.headers()['idempotency-key']);
  expect(first, 'the first block carries an Idempotency-Key').toBeTruthy();
  expect(second, 'the confirm carries an Idempotency-Key').toBeTruthy();
  expect(second, 'the confirm is a new action with a new key').not.toBe(first);
});

// RES-2 against the real API (F4 seeds bookings): retiring Board Room lists its future active bookings from the real
// read, the seed's five, soonest first. The read sends `startsAfterNow=true` and no `from` (api-contract C8.6, F4/10), so
// "future" is "starts after the API's own clock", the bound `affectedBookings` uses; the app runs at Clock:FixedNow.
test('RES-2 · admin-resource · retire preview reads Board Room’s future bookings from the real API: the seed’s five, soonest first', async ({ page }) => {
  const expected = futureBookingsOf(boardRoom.id);
  await preparePage(page);
  const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === '/api/bookings');
  await openReady(page, boardRoom.id, boardRoom.name);
  await form(page).getByRole('button', { name: new RegExp(`^Retire ${boardRoom.name}`) }).click();
  const response = await read;

  const params = new URL(response.url()).searchParams;
  expect(params.get('startsAfterNow'), 'startsAfterNow is true (F4/10)').toBe('true');
  expect(params.has('from'), 'no from: the bound is the API’s now, not a London date (F4/10)').toBe(false);
  expect(response.status(), `GET ${response.url()} answered ${await response.text()}`).toBe(200);
  const rows = retire(page).locator('[data-comp^="impact-list"] tbody tr');
  await expect(rows).toHaveCount(expected.length);
  await expect(rows.first()).toContainText(expected[0].title);
  await expect(rows.last()).toContainText(expected[expected.length - 1].title);
  await expect(retire(page)).toContainText(`${expected.length} future bookings on ${boardRoom.name}`);
});

// --- F5: the rules (constraints, CON-1..9) and their preview (constraint-preview, CON-11) -----------------------------
//
// constraints is checked by the parity tests above through ready, busy, success, violation and preview (it is in scope
// now). constraint-preview is drawn only in the signed preview state, which shows it beside the retire preview, so
// `admin-resource · preview` reaches both: Retire Board Room started (F3) and the rules' preview below (B1). The signed
// constraint preview is variant preview-con11, "Max 4 h to 2 h for every room": it is scoped to every room, so it
// previews the Room defaults with POST /api/resource-types/Room/constraint-previews, not Board Room's route
// (api-contract C8.5, F5 David 2026-11-20). The parity reach answers that route, and only that route, with
// preview-con11's rows in C2.8's words (support/constraints.ts previewRows); a test below sends it to the real API.
// The tests against the real API for Board Room alone preview with POST /api/resources/{id}/constraint-previews.
// A preview saves nothing (CON-11); every save is held at the sink, so the shared database keeps the seed's rules.

const constraintsOf = (id: string) => `/api/resources/${id}/constraints`;
const previewPath = `/api/resources/${boardRoom.id}/constraint-previews`;
const typePreviewPath = '/api/resource-types/Room/constraint-previews';
const typeConstraintsPath = '/api/resource-types/Room/constraints';
const typePreview = api('POST', typePreviewPath);
/** The Room defaults (seed constraints 001–003) with Max duration 2 h, as the ConstraintSet wire. */
const roomDefaultsAtTwoHours = {
  maxDurationMinutes: 120, minNoticeMinutes: null, horizonDays: 60,
  availabilityWindow: { days: [1, 2, 3, 4, 5], opens: '08:00', closes: '19:00' }, whoMayBook: null,
  bufferMinutes: null, quota: null, requiresApproval: false,
};
const rulesForm = (page: Page) => page.locator('[data-region="constraints"]');
const constraintPreview = (page: Page) => page.locator('[data-region="constraint-preview"]');
const saveRules = (page: Page) => rulesForm(page).getByRole('button', { name: /^(Save the rules|Checking…|Saving…)$/ });
const saveAnyway = (page: Page) => constraintPreview(page).getByRole('button', { name: /^(Save the rules anyway|Saving…)$/ });

function requestsOf(page: Page, method: string, path: string | RegExp): Request[] {
  const sent: Request[] = [];
  page.on('request', (r) => {
    const p = new URL(r.url()).pathname;
    if (r.method() === method && (typeof path === 'string' ? p === path : path.test(p))) sent.push(r);
  });
  return sent;
}

/** Board Room's rules form as read, Max duration typed `hours`, for `scope` ("Board Room only" or "Every room"). */
async function editMaxDuration(page: Page, hours: string, scope = 'Board Room only') {
  await openReady(page, boardRoom.id, boardRoom.name);
  await expect(rulesForm(page).getByLabel('Max duration (h)')).toHaveValue('4');
  await rulesForm(page).getByLabel('Rules for').selectOption({ label: scope });
  await rulesForm(page).getByLabel('Max duration (h)').fill(hours);
}

/** The signed preview: every room, Max 4 h to 2 h, POST /api/resource-types/Room/constraint-previews answered with
 * preview-con11's three rows in C2.8's words. */
async function previewEveryRoomAtTwoHours(page: Page) {
  const rows = previewRows();
  await answer(page, typePreview, 200, rows);
  await editMaxDuration(page, '2', 'Every room');
  await saveRules(page).click();
  await expect(constraintPreview(page).locator('[data-comp^="impact-list"] tbody tr')).toHaveCount(rows.brokenBookings.length);
}

/** The whole signed preview state (preview.html): Retire Board Room started with its five future bookings listed, then
 * the rules for every room at Max 2 h previewed with preview-con11's three rows. */
async function retireWithTheRulesPreview(page: Page) {
  const rows = previewRows();
  await answer(page, typePreview, 200, rows);
  await startRetiring(page, boardRoom.id, boardRoom.name);
  await expect(rulesForm(page).getByLabel('Max duration (h)')).toHaveValue('4');
  await rulesForm(page).getByLabel('Rules for').selectOption({ label: 'Every room' });
  await rulesForm(page).getByLabel('Max duration (h)').fill('2');
  await saveRules(page).click();
  await expect(constraintPreview(page).locator('[data-comp^="impact-list"] tbody tr')).toHaveCount(rows.brokenBookings.length);
  await expect(retire(page).locator('[data-comp^="impact-list"] tbody tr')).toHaveCount(futureBookingsOf(boardRoom.id).length);
}

for (const width of ['1440', '390'] as const) {
  test(`CON-11 · admin-resource · preview · the rules’ preview, Max 4 h to 2 h for every room, matches the signed preview’s rules and constraint preview · ${width}`, async ({ page }) => {
    await preparePage(page);
    await previewEveryRoomAtTwoHours(page);

    await expectParity(page, SCREEN, 'preview', ['page-header', 'constraints', 'constraint-preview']);
  });
}

test('A11Y-1 · admin-resource · axe of the rules’ preview, at both widths', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, { preview: previewEveryRoomAtTwoHours })).toEqual([]);
});

test('CON-1 · admin-resource · the Rules form shows Board Room’s rules as GET …/constraints and the Room defaults read them: 4 h, 60 days, Mon–Fri 08:00–19:00, Everyone, approval ticked', async ({ page }) => {
  await preparePage(page);
  const own = readResponse(page, constraintsOf(boardRoom.id));
  await openReady(page, boardRoom.id, boardRoom.name);
  expect((await own).status(), 'GET …/constraints').toBe(200);

  const rules = rulesForm(page);
  await expect(rules.getByLabel('Rules for').locator('option:checked')).toHaveText('Board Room only');
  await expect(rules.getByLabel('Max duration (h)')).toHaveValue('4');
  await expect(rules.getByLabel('Book at least (h ahead)')).toHaveValue('');
  await expect(rules.getByLabel('Book up to (days ahead)')).toHaveValue('60');
  for (const day of ['Mon', 'Tue', 'Wed', 'Thu', 'Fri']) await expect(rules.getByLabel(day, { exact: true })).toBeChecked();
  for (const day of ['Sat', 'Sun']) await expect(rules.getByLabel(day, { exact: true })).not.toBeChecked();
  await expect(rules.getByLabel('Opens')).toHaveValue('08:00');
  await expect(rules.getByLabel('Closes')).toHaveValue('19:00');
  await expect(rules.getByLabel('Who may book').locator('option:checked')).toHaveText('Everyone');
  await expect(rules.getByLabel('Needs an admin’s approval')).toBeChecked();
});

test('CON-10 · admin-resource · Members see, for Board Room, the words GET /api/resources/{id}/rules sent, joined with " · "', async ({ page }) => {
  await preparePage(page);
  const rulesRead = rulesResponse(page, boardRoom.id);
  await openReady(page, boardRoom.id, boardRoom.name);
  const rules = (await (await rulesRead).json()) as { ruleId: string; text: string }[];
  expect(rules.map((r) => r.ruleId), 'Board Room needs an admin’s approval').toContain('CON-9');

  await expect(rulesForm(page)).toContainText(`Members see, for ${boardRoom.name}: ${rules.map((r) => r.text).join(' · ')}`);
});

// CON-11 on the real API: Board Room alone at 2 h; the preview lists what the API said would break (seed 822 and 826
// break a 2 h limit), with each booking's detail and rule ID, and Cancel the change sends no PUT.
test('CON-11 · admin-resource · Board Room only at 2 h: the real preview lists the bookings the API says would break, and Cancel the change saves nothing', async ({ page }) => {
  const puts = requestsOf(page, 'PUT', constraintsOf(boardRoom.id));
  const previews = requestsOf(page, 'POST', previewPath);
  await preparePage(page);
  await editMaxDuration(page, '2');
  const previewed = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === previewPath);
  await saveRules(page).click();
  const response = await previewed;
  expect(response.status(), `POST ${previewPath} answered ${await response.text()}`).toBe(200);
  const broken = ((await response.json()) as { brokenBookings: { booking: { id: string; title: string }; violations: { ruleId: string; detail: string }[] }[] }).brokenBookings;
  expect(broken.map((b) => b.booking.id).sort(), 'Board Room’s bookings over 2 h (seed 822, 826)').toEqual([
    '00000000-0000-4000-8000-400000000822', '00000000-0000-4000-8000-400000000826',
  ]);

  const rows = constraintPreview(page).locator('[data-comp^="impact-list"] tbody tr');
  await expect(rows).toHaveCount(broken.length);
  for (const b of broken) {
    const row = rows.filter({ hasText: b.booking.title });
    await expect(row).toHaveCount(1);
    for (const v of b.violations) await expect(row).toContainText(`${v.detail} ${v.ruleId}`);
  }
  expect(previews.length, 'POST …/constraint-previews requests').toBe(1);
  expect(bodyOfPost(previews[0])).toStrictEqual({
    maxDurationMinutes: 120, minNoticeMinutes: null, horizonDays: null, availabilityWindow: null, whoMayBook: null,
    bufferMinutes: null, quota: null, requiresApproval: true,
  });

  await constraintPreview(page).getByRole('button', { name: /^Cancel the change$/ }).click();
  await expect(constraintPreview(page)).toHaveCount(0);
  await expect(rulesForm(page).getByLabel('Max duration (h)')).toHaveValue('4');
  expect(puts.length, 'PUT …/constraints requests').toBe(0);
});

// CON-1, UX-2: Save the rules anyway sends exactly the previewed set once, held at the sink, and is busy meanwhile.
test('UX-2 · admin-resource · a double click on Save the rules anyway sends one PUT with exactly the previewed set, and the button is busy', async ({ page }) => {
  const puts = requestsOf(page, 'PUT', constraintsOf(boardRoom.id));
  await preparePage(page);
  await editMaxDuration(page, '2');
  await saveRules(page).click();
  await expect(saveAnyway(page)).toBeEnabled();
  const saving = await hold(page, api('PUT', constraintsOf(boardRoom.id)));
  await saveAnyway(page).dblclick();
  await saving.sent;

  await expect(saveAnyway(page)).toBeDisabled();
  await expect(saveAnyway(page)).toHaveAttribute('aria-busy', 'true');
  expect(puts.length, 'PUT …/constraints requests').toBe(1);
  expect(bodyOfPost(puts[0])).toStrictEqual({
    maxDurationMinutes: 120, minNoticeMinutes: null, horizonDays: null, availabilityWindow: null, whoMayBook: null,
    bufferMinutes: null, quota: null, requiresApproval: true,
  });
});

test('UX-2 · admin-resource · a double click on Save the rules sends one preview, held, and the button is busy', async ({ page }) => {
  const previews = requestsOf(page, 'POST', previewPath);
  await preparePage(page);
  await editMaxDuration(page, '2');
  const checking = await hold(page, api('POST', previewPath));
  await saveRules(page).dblclick();
  await checking.sent;

  await expect(saveRules(page)).toBeDisabled();
  await expect(saveRules(page)).toHaveAttribute('aria-busy', 'true');
  expect(previews.length, 'POST …/constraint-previews requests').toBe(1);
});

// CON-11 on the real API, scoped to every room (api-contract C8.5's type route, F5 David 2026-11-20): Every room at
// 2 h previews the Room defaults with POST /api/resource-types/Room/constraint-previews and exactly the Room defaults at
// 120 min, never Board Room's own route. The API lists every future active booking on a room that takes the Room
// default Max duration; the seed's over 2 h are 822 and 826 (Board Room) and 831 (Thames), preview-con11's three
// (Focus Pods 1 and 2 have their own 2 h). Each row shows the API's detail and rule ID. Cancel the change saves nothing.
test('CON-11 · admin-resource · Every room at 2 h: the real POST /api/resource-types/Room/constraint-previews lists 822, 826 and 831 as the API says, and Cancel the change saves nothing', async ({ page }) => {
  const typePreviews = requestsOf(page, 'POST', typePreviewPath);
  const resourcePreviews = requestsOf(page, 'POST', /^\/api\/resources\/[^/]+\/constraint-previews$/);
  const puts = requestsOf(page, 'PUT', /\/constraints$/);
  await preparePage(page);
  await editMaxDuration(page, '2', 'Every room');
  const previewed = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === typePreviewPath);
  await saveRules(page).click();
  const response = await previewed;
  expect(response.status(), `POST ${typePreviewPath} answered ${await response.text()}`).toBe(200);
  const broken = ((await response.json()) as { brokenBookings: { booking: { id: string; title: string }; violations: { ruleId: string; detail: string }[] }[] }).brokenBookings;
  // The seed's three are listed; the shared database may hold more once a journey has run (admin-block's 3 h block),
  // and whatever else the API lists is shown as it sent it.
  expect(broken.map((b) => b.booking.id), 'the rooms’ seed bookings over 2 h that take the Room default (822, 826, 831)').toEqual(expect.arrayContaining([
    '00000000-0000-4000-8000-400000000822', '00000000-0000-4000-8000-400000000826', '00000000-0000-4000-8000-400000000831',
  ]));
  expect(typePreviews.length, `POST ${typePreviewPath} requests`).toBe(1);
  expect(bodyOfPost(typePreviews[0])).toStrictEqual(roomDefaultsAtTwoHours);
  expect(resourcePreviews.map((r) => new URL(r.url()).pathname), 'POST /api/resources/{id}/constraint-previews requests').toEqual([]);

  const rows = constraintPreview(page).locator('[data-comp^="impact-list"] tbody tr');
  await expect(rows).toHaveCount(broken.length);
  for (const b of broken) {
    const row = rows.filter({ hasText: b.booking.title });
    await expect(row).toHaveCount(1);
    for (const v of b.violations) await expect(row).toContainText(`${v.detail} ${v.ruleId}`);
  }

  await constraintPreview(page).getByRole('button', { name: /^Cancel the change$/ }).click();
  await expect(constraintPreview(page)).toHaveCount(0);
  expect(puts.map((r) => new URL(r.url()).pathname), 'PUT …/constraints requests').toEqual([]);
});

// CON-11, UX-2: Every room's Save the rules anyway sends exactly the previewed Room defaults once to
// PUT /api/resource-types/Room/constraints, held at the sink, and never to Board Room's own route.
test('UX-2 · admin-resource · Every room: a double click on Save the rules anyway sends one PUT /api/resource-types/Room/constraints with exactly the previewed defaults, and the button is busy', async ({ page }) => {
  const typePuts = requestsOf(page, 'PUT', typeConstraintsPath);
  const resourcePuts = requestsOf(page, 'PUT', constraintsOf(boardRoom.id));
  await preparePage(page);
  await previewEveryRoomAtTwoHours(page);
  await expect(saveAnyway(page)).toBeEnabled();
  const saving = await hold(page, api('PUT', typeConstraintsPath));
  await saveAnyway(page).dblclick();
  await saving.sent;

  await expect(saveAnyway(page)).toBeDisabled();
  await expect(saveAnyway(page)).toHaveAttribute('aria-busy', 'true');
  expect(typePuts.length, `PUT ${typeConstraintsPath} requests`).toBe(1);
  expect(bodyOfPost(typePuts[0])).toStrictEqual(roomDefaultsAtTwoHours);
  expect(resourcePuts.length, `PUT ${constraintsOf(boardRoom.id)} requests`).toBe(0);
});
