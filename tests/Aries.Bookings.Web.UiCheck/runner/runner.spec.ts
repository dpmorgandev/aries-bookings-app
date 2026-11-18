import fs from 'node:fs';
import path from 'node:path';
import { Page, expect, test } from '@playwright/test';
import config from '../playwright.config';
import { expectParity, expectVisibleInside, shoot, shotWanted } from '../parity';
import { SESSION_KEY, accessibilityProblems, waitForStoredSession } from '../support/app';
import { assertSecureContext, secureOriginArgs } from '../support/secure-context';

// The UI check's own guards. F3/2: the browser must see the app on a secure context and fail fast, naming the
// origin, when it does not (e2e C1, Secure context). F3/3: a gate run takes no shots and writes no snapshot file;
// only an explicit --update-snapshots writes one (e2e C1, testing C10). None of these needs the app: pages here are
// answered by page.route, on a made-up plain-HTTP host (not a secure context) or on localhost (one).

const INSECURE = 'http://aries-e2e.invalid';
const LOOPBACK = 'http://localhost:9';

async function serve(page: Page, origin: string, script = '') {
  await page.route(`${origin}/**`, (route) =>
    route.fulfill({ status: 200, contentType: 'text/html', body: `<!doctype html><title>probe</title><main>probe</main><script>${script}</script>` }));
  await page.goto(`${origin}/sign-in`);
}

// --- F3/2: secure context -------------------------------------------------------------------------------------------

test('USER-2 · a plain-HTTP BASE_URL on the Docker host gets the secure-origin switch for exactly that origin', () => {
  expect(secureOriginArgs('http://host.docker.internal:5123')).toEqual(['--unsafely-treat-insecure-origin-as-secure=http://host.docker.internal:5123']);
  expect(secureOriginArgs('http://host.docker.internal:5123/')).toEqual(['--unsafely-treat-insecure-origin-as-secure=http://host.docker.internal:5123']);
});

test('USER-2 · a loopback or HTTPS BASE_URL, or none, gets no secure-origin switch', () => {
  expect(secureOriginArgs('http://127.0.0.1:5123')).toEqual([]);
  expect(secureOriginArgs('http://localhost:5123')).toEqual([]);
  expect(secureOriginArgs('https://aries-bookings.example')).toEqual([]);
  expect(secureOriginArgs(undefined)).toEqual([]);
});

test('A11Y-1 · the secure-context guard fails at once with one error naming an origin that is not a secure context', async ({ page }) => {
  await serve(page, INSECURE);
  expect(await page.evaluate(() => window.isSecureContext), 'the probe origin is not a secure context').toBe(false);
  const started = Date.now();
  const outcome = await assertSecureContext(page).then(() => null, (e: unknown) => (e instanceof Error ? e.message : String(e)));
  expect(outcome, 'the guard refuses the page').not.toBeNull();
  expect(outcome).toContain(INSECURE);
  expect(outcome).toContain('not a secure context');
  expect(Date.now() - started, 'the guard answers in under 5 s').toBeLessThan(5_000);
});

test('A11Y-1 · the secure-context guard lets a page that is a secure context through', async ({ page }) => {
  await serve(page, LOOPBACK);
  expect(await page.evaluate(() => window.isSecureContext), 'localhost is a secure context').toBe(true);
  await expect(assertSecureContext(page)).resolves.toBeUndefined();
});

test('A11Y-1 · a demo sign-in that stores no session fails in about 10 s naming the role, not at the test timeout', async ({ page }) => {
  test.setTimeout(30_000);
  await serve(page, LOOPBACK);
  const started = Date.now();
  const outcome = await waitForStoredSession(page, 'Admin').then(() => null, (e: unknown) => (e instanceof Error ? e.message : String(e)));
  const waited = Date.now() - started;
  expect(outcome, 'the wait gives up with an error').not.toBeNull();
  expect(outcome).toContain('did not store a session');
  expect(outcome).toContain('Admin');
  expect(waited, 'it waited the 10 s bound').toBeGreaterThanOrEqual(9_000);
  expect(waited, 'and no longer').toBeLessThan(15_000);
});

test('A11Y-1 · the session wait returns the stored session as soon as the app writes it', async ({ page }) => {
  await serve(page, LOOPBACK, `setTimeout(() => sessionStorage.setItem(${JSON.stringify(SESSION_KEY)}, 'probe-session'), 200);`);
  await expect(waitForStoredSession(page, 'Member')).resolves.toBe('probe-session');
});

// --- F3/3: shots and snapshot files ---------------------------------------------------------------------------------

test('A11Y-1 · E2E_SHOTS set to the empty string shoots no screen', () => {
  expect(shotWanted('sign-in', '')).toBe(false);
  expect(shotWanted('admin-users', '')).toBe(false);
});

test('A11Y-1 · E2E_SHOTS set to whitespace shoots no screen', () => {
  expect(shotWanted('sign-in', '  ')).toBe(false);
  expect(shotWanted('sign-in', ' , ')).toBe(false);
});

test('A11Y-1 · E2E_SHOTS naming another screen does not shoot this one', () => {
  expect(shotWanted('sign-in', 'admin-users')).toBe(false);
});

test('A11Y-1 · E2E_SHOTS unset, or naming the screen, shoots it', () => {
  expect(shotWanted('sign-in', undefined)).toBe(true);
  expect(shotWanted('sign-in', 'sign-in')).toBe(true);
  expect(shotWanted('sign-in', 'admin-users, sign-in')).toBe(true);
});

test('A11Y-1 · with E2E_SHOTS empty, shoot() takes no screenshot and writes no snapshot file', async ({ page }) => {
  const state = 'shot-filter-probe';
  const folder = path.join(__dirname, `${path.basename(__filename)}-snapshots`);
  const file = path.join(folder, `sign-in-${state}-1440-${process.platform}.png`);
  const before = process.env['E2E_SHOTS'];
  process.env['E2E_SHOTS'] = '';
  let failure: string | null = null;
  let written = false;
  try {
    await page.setContent('<main>probe</main>');
    await shoot(page, 'sign-in', state, 1440);
  } catch (e) {
    failure = e instanceof Error ? e.message.split('\n')[0] : String(e);
  } finally {
    if (before === undefined) delete process.env['E2E_SHOTS'];
    else process.env['E2E_SHOTS'] = before;
    // No test leaves a snapshot file: remove what a shot wrote, and the folder if that leaves it empty.
    written = fs.existsSync(file);
    fs.rmSync(file, { force: true });
    if (fs.existsSync(folder) && fs.readdirSync(folder).length === 0) fs.rmdirSync(folder);
  }
  expect(written, 'no snapshot file was written').toBe(false);
  expect(failure, 'no screenshot assertion ran').toBeNull();
});

test('A11Y-1 · Playwright writes no snapshot unless --update-snapshots is given', () => {
  expect(config.updateSnapshots, 'playwright.config.ts: a missing baseline fails and writes no file').toBe('none');
});

// --- F3/5: the A11Y-1 Tab check starts from the top -----------------------------------------------------------------
// e2e C1: "a `Tab` from the top shows a visible focus outline". The check measures the page, not where a state's
// reach left focus; a real missing outline is still reported, and a page with nothing to focus still says so.

/** Only the Tab check's lines (the axe and target lines are not under test here). */
const focusLines = (found: string[]) => found.filter((line) => line.includes(' · focus: '));

test('A11Y-1 · the Tab check starts from the top: with focus left on the last control it still reports a missing outline, and nothing to focus', async ({ page }) => {
  // F3-5.3, page one: the only focusable element is a button drawn with outline: none; the last click left focus on it.
  await page.setContent(
    '<!doctype html><html lang="en"><title>probe</title><main><h1>Outline probe</h1>' +
    '<button type="button" style="outline: none; min-width: 48px; min-height: 48px">Save</button></main></html>');
  await page.getByRole('button', { name: 'Save' }).click();
  expect(await page.evaluate(() => document.activeElement?.textContent), 'the probe left focus on the last control').toBe('Save');
  expect(focusLines(await accessibilityProblems(page, 'outline-probe'))).toEqual([
    'outline-probe · focus: button "Save" has no visible 2 px outline',
  ]);

  // F3-5.3, page two: the last click was on the only control, which then went away (as a closed dialog's confirm
  // does), so nothing on the page can take focus.
  await page.setContent(
    '<!doctype html><html lang="en"><title>probe</title><main><h1>Nothing to focus</h1>' +
    '<button type="button" id="last" style="min-width: 48px; min-height: 48px">Confirm</button></main></html>');
  await page.getByRole('button', { name: 'Confirm' }).click();
  await page.evaluate(() => document.getElementById('last')?.remove());
  expect(focusLines(await accessibilityProblems(page, 'empty-probe'))).toEqual([
    'empty-probe · focus: nothing took focus',
  ]);
});

// --- F3/6: check 4 and a table frame built to scroll sideways --------------------------------------------------------
// e2e C1 check 4: the page never scrolls sideways; a component root inside a frame whose nearest ancestor has
// overflow-x auto or scroll (the kit's k-data-table at 390) is scrolled into view within that frame, then lies inside
// both the frame's box and the viewport width. Content clipped by an ancestor that cannot scroll still fails.

const PHONE = { width: 390, height: 844 };

/** A 600 px table of four columns, its last column holding the probe's button, inside a frame with `overflow`. */
const wideTable = (overflow: 'auto' | 'visible') =>
  '<!doctype html><html lang="en"><title>probe</title><body style="margin: 0"><main>' +
  '<section data-region="user-table" data-req="USER-1 USER-3 CON-6 API-4">' +
  `<div id="frame" style="max-width: 100%; overflow-x: ${overflow}">` +
  '<table style="width: 600px; border-collapse: collapse"><thead><tr>' +
  '<th style="width: 150px">Name</th><th style="width: 150px">Email</th><th style="width: 150px">Role</th><th style="width: 150px">Sign-in</th>' +
  '</tr></thead><tbody><tr><td>Ben Carter</td><td>ben.carter@example.com</td><td>Member</td>' +
  '<td><button type="button" data-comp="button · primitive · default" style="min-width: 48px; min-height: 48px">Deactivate</button></td>' +
  '</tr></tbody></table></div></section></main></body></html>';

/** The helper's first failing line, or null when it passed. */
const failureOf = (check: Promise<void>) => check.then(() => null, (e: unknown) => (e instanceof Error ? e.message : String(e)));

test('A11Y-1 · check 4 still fails a button clipped out of view by an overflow-x: hidden region', async ({ page }) => {
  // F3-6.3: the region clips its content and cannot scroll by the user's hand, so the button is out of reach.
  await page.setViewportSize(PHONE);
  await page.setContent(
    '<!doctype html><html lang="en"><title>probe</title><body style="margin: 0"><main>' +
    '<section data-region="probe" style="position: relative; overflow-x: hidden; height: 120px">' +
    '<p>Probe</p>' +
    '<button type="button" data-comp="button · primitive · default" style="position: absolute; left: 500px; top: 40px; min-width: 48px; min-height: 48px">Save</button>' +
    '</section></main></body></html>');
  expect(await page.evaluate(() => document.documentElement.scrollWidth), 'the page itself does not scroll sideways').toBe(PHONE.width);

  const button = page.locator('[data-region="probe"] [data-comp^="button ·"]');
  const failure = await failureOf(expectVisibleInside(button, 'probe › button', PHONE.width));
  expect(failure, 'check 4 refuses the clipped button').not.toBeNull();
  expect(failure ?? '').toContain('probe › button ends inside the viewport width');
});

test('A11Y-1 · check 4 scrolls a button in a sideways-scrolling table frame into view and passes it inside the frame and the viewport', async ({ page }) => {
  // F3-6.4: the button sits in the last column of a 600 px table inside an overflow-x: auto frame at 390.
  await page.setViewportSize(PHONE);
  await page.setContent(wideTable('auto'));
  expect(await page.evaluate(() => document.documentElement.scrollWidth), 'the page itself does not scroll sideways').toBe(PHONE.width);

  const button = page.locator('[data-region="user-table"] [data-comp^="button ·"]');
  expect(await failureOf(expectVisibleInside(button, 'user-table › button', PHONE.width)), 'check 4 passes the button').toBeNull();

  const frame = await page.locator('#frame').boundingBox();
  const box = await button.boundingBox();
  expect(frame, 'the frame has a box').not.toBeNull();
  expect(box, 'the button has a box').not.toBeNull();
  if (!frame || !box) return;
  expect(box.x, 'the button starts inside the frame').toBeGreaterThanOrEqual(frame.x - 0.5);
  expect(box.x + box.width, 'the button ends inside the frame').toBeLessThanOrEqual(frame.x + frame.width + 0.5);
  expect(box.x, 'the button starts inside the viewport').toBeGreaterThanOrEqual(-0.5);
  expect(box.x + box.width, 'the button ends inside 390 px').toBeLessThanOrEqual(PHONE.width + 0.5);
});

test('A11Y-1 · the same table in an overflow-x: visible frame scrolls the page sideways and fails expectParity on no sideways scroll', async ({ page }) => {
  // F3-6.4, second half: the page-level check stays the hard limit.
  await page.setViewportSize(PHONE);
  await page.setContent(wideTable('visible'));
  expect(await page.evaluate(() => document.documentElement.scrollWidth), 'the page scrolls sideways').toBeGreaterThan(PHONE.width);

  const failure = await failureOf(expectParity(page, 'admin-users', 'ready', ['user-table']));
  expect(failure, 'expectParity refuses the page').not.toBeNull();
  expect(failure ?? '').toContain('no sideways scroll');
});
