import { Page, expect } from '@playwright/test';
import { FixtureField, ScreenRegion, regionsInScope, screenJson, seed, signedPage } from './support/fixture';

export { regionsInScope };

// e2e C1: the seven parity checks between a signed screen (docs/design/screens/<id>) and the built app.

/** Its own en-GB, Europe/London formatter (e2e C1: never the app's helper). */
const londonDate = new Intl.DateTimeFormat('en-GB', { timeZone: 'Europe/London', day: '2-digit', month: '2-digit', year: 'numeric' });
const londonTime = new Intl.DateTimeFormat('en-GB', { timeZone: 'Europe/London', hour: '2-digit', minute: '2-digit', hourCycle: 'h23' });
export const ukDate = (instant: string) => londonDate.format(new Date(instant));
export const ukTime = (instant: string) => londonTime.format(new Date(instant));

const PLACEHOLDERS: RegExp[] = [
  /\blorem\b/i, /\bipsum\b/i, /\bTODO\b/, /\bTBD\b/, /\bplaceholder\b/i, /\{\{/, /\bundefined\b/, /\bnull\b/, /\bNaN\b/, /Invalid Date/,
];
const UNSETTLED = new Set(['busy', 'loading']);
const INSTANT = /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}(:\d{2}(\.\d+)?)?(Z|[+-]\d{2}:\d{2})$/;

export interface ParityOptions {
  /** Regions checked for presence and order only (check 1), because their behaviour belongs to a later node. */
  presenceOnly?: readonly string[];
}

/** The text a fixture field must show, resolved from seed.json (`seed.users[priya-shah].name`); instants in UX-1's
 * form. `derived.*` sources are generated figures and are not compared (e2e C1.6, screens O2). */
function fixtureText(field: FixtureField): string | null {
  const m = field.source.match(/^seed\.([A-Za-z]+)\[([a-z0-9-]+)\]\.([A-Za-z]+)$/);
  if (!m) return null;
  const [, collection, key, prop] = m;
  const rows = seed[collection];
  if (!Array.isArray(rows)) throw new Error(`fixture source ${field.source}: no seed collection ${collection}`);
  const row = (rows as Record<string, unknown>[]).find((r) => typeof r['name'] === 'string' && (r['name'] as string).toLowerCase()
    .replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '') === key);
  if (!row) throw new Error(`fixture source ${field.source}: no seed row ${key}`);
  const value = row[prop];
  if (typeof value === 'string' && INSTANT.test(value)) {
    if (/^\d{2}:\d{2}$/.test(field.text)) return ukTime(value);
    if (/^\d{2}\/\d{2}\/\d{4}$/.test(field.text)) return ukDate(value);
    return `${ukDate(value)} ${ukTime(value)}`;
  }
  return String(value);
}

/** Wait until the page has settled: no `[aria-busy="true"]` and no `ab-spinner` (except in the busy and loading
 * states, where they are the point). */
async function settle(page: Page, state: string) {
  await page.waitForLoadState('domcontentloaded');
  if (UNSETTLED.has(state)) return;
  await expect(page.locator('[aria-busy="true"]'), 'the page settles: nothing aria-busy').toHaveCount(0);
  await expect(page.locator('ab-spinner'), 'the page settles: no spinner').toHaveCount(0);
}

/** The component names the signed page carries inside each region for this state (`data-comp="button · primitive ·
 * busy"` → `button`). screen.json lists a region's components over all its states; the signed page says which of
 * them this state shows. */
async function signedComponents(page: Page, screenId: string, state: string): Promise<Record<string, string[]>> {
  return page.evaluate((html) => {
    const doc = new DOMParser().parseFromString(html, 'text/html');
    const out: Record<string, string[]> = {};
    for (const region of doc.querySelectorAll('[data-region]')) {
      const names = [...region.querySelectorAll('[data-comp]')].map((el) => (el.getAttribute('data-comp') ?? '').split(' · ')[0].trim());
      out[region.getAttribute('data-region') ?? ''] = [...new Set(names)];
    }
    return out;
  }, signedPage(screenId, state));
}

/** e2e C1 check 7 (F3/10): the message lines a signed page shows. The trace line is not one. */
const MESSAGE_LINES = '.k-error-summary__title, .k-error-summary__list li, .k-field__error, .k-inline-alert__title, .k-inline-alert__text';

const normalise = (text: string) => text.replace(/\s+/g, ' ').trim();

/** The signed page's message lines of this state, whitespace-normalised, by the `data-region` they sit in. */
async function signedMessageLines(page: Page, screenId: string, state: string): Promise<Record<string, string[]>> {
  const byRegion = await page.evaluate(([html, selector]) => {
    const doc = new DOMParser().parseFromString(html, 'text/html');
    const out: Record<string, string[]> = {};
    for (const el of doc.querySelectorAll(selector)) {
      const region = el.closest('[data-region]')?.getAttribute('data-region');
      if (!region) continue;
      (out[region] ??= []).push(el.textContent ?? '');
    }
    return out;
  }, [signedPage(screenId, state), MESSAGE_LINES] as const);
  return Object.fromEntries(Object.entries(byRegion).map(([region, lines]) => [region, lines.map(normalise).filter((l) => l !== '')]));
}

/**
 * Whether `line` is an exact sentence of `text` (both whitespace-normalised): it starts `text` or follows a sentence's
 * end and a space, and it ends `text` or, when the line ends a sentence itself, is followed by a space. So
 * "Enter a name" is not a sentence of "Enter a name for this resource.". Exported as a seam for the runner's probes.
 */
export function hasSentence(text: string, line: string): boolean {
  if (line === '') return false;
  const endsSentence = /[.!?…]$/.test(line);
  for (let at = text.indexOf(line); at !== -1; at = text.indexOf(line, at + 1)) {
    const end = at + line.length;
    const startOk = at === 0 || /[.!?…:]\s$/.test(text.slice(Math.max(0, at - 2), at));
    const endOk = end === text.length || (endsSentence && text[end] === ' ');
    if (startOk && endOk) return true;
  }
  return false;
}

const regionSelector = (id: string) => `[data-region="${id}"]`;

/**
 * e2e C1, checks 1-7, for one state of one screen at the current viewport:
 * 1. each in-scope region of the state is exactly one `[data-region]`, in screen.json's order;
 * 2. its `data-req` equals screen.json's `req`;
 * 3. each component the region shows in this state has a `[data-comp]` inside it;
 * 4. regions and components are visible, at least 1×1 px, inside the viewport width (no sideways scroll of the page);
 *    a component in a frame built to scroll sideways is scrolled into view there and lies inside the frame too (F3/6);
 * 5. settled, the region's text is not empty (unless the state is `empty`) and has no placeholder words; images load;
 * 6. each fixture field of the region appears in its text, dates and times in UX-1's form;
 * 7. each message line of the signed state page (error-summary title and items, field errors, inline-alert titles and
 *    texts; not the trace line) appears, whitespace-normalised, as an exact sentence in the same region (F3/10).
 *    The live region is read line by line as it is laid out (`innerText`), so two blocks never run into one sentence.
 */
export async function expectParity(page: Page, screenId: string, state: string, inScope: readonly string[], options: ParityOptions = {}) {
  const screen = screenJson(screenId);
  expect(screen.states, `${screenId} has a signed ${state} state`).toContain(state);
  const regions: ScreenRegion[] = screen.regions.filter((r) => r.states.includes(state) && inScope.includes(r.id));
  expect(regions.length, `${screenId} · ${state} has at least one region in scope`).toBeGreaterThan(0);
  const presenceOnly = new Set(options.presenceOnly ?? []);

  await settle(page, state);
  const viewportWidth = page.viewportSize()?.width ?? 0;

  // 1. Present, exactly once each, in order.
  for (const r of regions) await expect(page.locator(regionSelector(r.id)), `${r.id} is present exactly once`).toHaveCount(1);
  const outOfOrder = await page.evaluate((ids) => {
    const els = ids.map((id) => document.querySelector(`[data-region="${id}"]`));
    for (let i = 1; i < els.length; i++) {
      const before = els[i - 1];
      const after = els[i];
      if (!before || !after || !(before.compareDocumentPosition(after) & Node.DOCUMENT_POSITION_FOLLOWING)) return `${ids[i - 1]} is not before ${ids[i]}`;
    }
    return null;
  }, regions.map((r) => r.id));
  expect(outOfOrder, 'regions are in screen.json order').toBeNull();

  const scrollWidth = await page.evaluate(() => document.documentElement.scrollWidth);
  expect(scrollWidth, 'no sideways scroll').toBeLessThanOrEqual(viewportWidth);

  const signed = await signedComponents(page, screenId, state);
  const signedLines = await signedMessageLines(page, screenId, state);

  for (const r of regions) {
    const region = page.locator(regionSelector(r.id));

    // 4. Visible, with a box, inside the viewport width.
    await expectVisibleInside(region, r.id, viewportWidth, 'region');
    if (presenceOnly.has(r.id)) continue;

    // 2. Tags.
    expect(await region.getAttribute('data-req'), `${r.id} data-req`).toBe(r.dataReq.join(' '));

    // 3. Components (those screen.json lists for the region that the signed page shows in this state).
    const shown = signed[r.id] ?? [];
    for (const name of r.components.filter((c) => shown.includes(c))) {
      const comp = region.locator(`[data-comp="${name}"], [data-comp^="${name} ·"]`).first();
      await expect(comp, `${r.id} has a ${name} component`).toHaveCount(1);
      await expectVisibleInside(comp, `${r.id} › ${name}`, viewportWidth);
    }

    // 5. Not a placeholder.
    const text = ((await region.textContent()) ?? '').replace(/\s+/g, ' ').trim();
    if (state !== 'empty') expect(text, `${r.id} has text`).not.toBe('');
    for (const word of PLACEHOLDERS) expect(text, `${r.id} has no placeholder text ${word}`).not.toMatch(word);
    const brokenImages = await region.evaluate((el) => [...el.querySelectorAll('img')].filter((img) => !(img.complete && img.naturalWidth > 0)).length);
    expect(brokenImages, `${r.id} images load`).toBe(0);

    // 6. Text vs fixture.
    for (const field of screen.fixtureFields.filter((f) => f.state === state && f.region === r.id)) {
      const expected = fixtureText(field);
      if (expected === null) continue;
      expect(expected, `${field.source} still reads "${field.text}" in seed.json`).toBe(field.text);
      expect(text, `${r.id} shows ${field.source}`).toContain(expected);
    }

    // 7. Signed message lines, each an exact sentence of one laid-out line of the live region.
    const lines = signedLines[r.id] ?? [];
    if (lines.length > 0) {
      const live = (await region.innerText()).split(/\n+/).map(normalise).filter((l) => l !== '');
      for (const line of lines) {
        expect(live.some((l) => hasSentence(l, line)), `${r.id} shows the signed message line "${line}"`).toBe(true);
      }
    }
  }
}

/**
 * e2e C1 check 4 for one region or component root. Exported as a seam for the runner's probes (F3/6).
 *
 * A component root whose nearest clipping ancestor (below body) has computed `overflow-x: auto` or `scroll` sits in a
 * frame built to scroll sideways (the kit's k-data-table at 390): that frame alone is scrolled, just enough to bring
 * the component into view (no generic scroll-into-view, which would also move an `overflow-x: hidden` box), and the
 * frame stays where it was scrolled. The frame must lie inside the viewport width, and the component inside both the
 * frame's box and the viewport width. A component whose nearest clipping ancestor is `hidden` or `clip` cannot be
 * reached by scrolling and is checked against the viewport alone, as is every region root.
 */
export async function expectVisibleInside(locator: ReturnType<Page['locator']>, what: string, viewportWidth: number,
  kind: 'component' | 'region' = 'component') {
  await expect(locator, `${what} is visible`).toBeVisible();
  const frame = kind === 'region' ? null : await locator.evaluate((el) => {
    for (let node = el.parentElement; node && node !== document.body && node !== document.documentElement; node = node.parentElement) {
      const overflowX = getComputedStyle(node).overflowX;
      if (overflowX === 'visible') continue;
      if (overflowX !== 'auto' && overflowX !== 'scroll') return null;
      const outer = node.getBoundingClientRect();
      const left = outer.left + node.clientLeft;
      const right = left + node.clientWidth;
      const box = el.getBoundingClientRect();
      const delta = box.left < left ? box.left - left : box.right > right ? Math.min(box.right - right, box.left - left) : 0;
      if (delta !== 0) node.scrollBy({ left: delta, behavior: 'instant' });
      const after = node.getBoundingClientRect();
      return { x: after.left, width: after.width };
    }
    return null;
  });
  const box = await locator.boundingBox();
  expect(box, `${what} has a box`).not.toBeNull();
  if (!box) return;
  expect(box.width, `${what} is at least 1 px wide`).toBeGreaterThanOrEqual(1);
  expect(box.height, `${what} is at least 1 px high`).toBeGreaterThanOrEqual(1);
  if (frame) {
    expect(frame.x, `${what}'s scrolling frame starts inside the viewport`).toBeGreaterThanOrEqual(-0.5);
    expect(frame.x + frame.width, `${what}'s scrolling frame ends inside the viewport width`).toBeLessThanOrEqual(viewportWidth + 0.5);
    expect(box.x, `${what} starts inside its scrolling frame`).toBeGreaterThanOrEqual(frame.x - 0.5);
    expect(box.x + box.width, `${what} ends inside its scrolling frame`).toBeLessThanOrEqual(frame.x + frame.width + 0.5);
  }
  expect(box.x, `${what} starts inside the viewport`).toBeGreaterThanOrEqual(-0.5);
  expect(box.x + box.width, `${what} ends inside the viewport width`).toBeLessThanOrEqual(viewportWidth + 0.5);
}

/**
 * Whether `shoot` takes a screen's shot under `E2E_SHOTS` (comma-separated screen ids). Unset (CI on main): every
 * screen. Set: only the screens it names, so set but empty or whitespace names none (testing C10, F3/3). With no
 * second argument it reads the environment; a second argument of `undefined` means unset (not a default parameter,
 * which would read the environment for an explicit `undefined` too).
 */
export function shotWanted(screenId: string, ...given: [shots?: string | undefined]): boolean {
  const shots = given.length > 0 ? given[0] : process.env['E2E_SHOTS'];
  if (shots === undefined) return true;
  return shots.split(',').map((s) => s.trim()).filter((s) => s !== '').includes(screenId);
}

/**
 * e2e C1, pixel baselines: the last call of a parity test. Only screens named in `E2E_SHOTS` (comma-separated) are
 * shot when it is set (none when it is set but empty); with it unset (CI on main) every screen is.
 */
export async function shoot(page: Page, screenId: string, state: string, width: number) {
  if (!shotWanted(screenId)) return;
  await expect(page).toHaveScreenshot(`${screenId}-${state}-${width}.png`, { fullPage: true, animations: 'disabled', maxDiffPixelRatio: 0.001 });
}
