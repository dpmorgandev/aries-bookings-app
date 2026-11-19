import { Page, expect, test } from '@playwright/test';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import { READY_SEARCH, fillSearch, kew, openFind, results } from '../support/bookings';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/find, F4 regions: search-form, results (RES-3, UX-1). The search is the signed ready state's
// (Room, Tue 24/11/2026 14:00–15:00, 6 people, Screen) against the seeded app: Kew is the only room free and allowed.
// States taken: ready, loading, empty (Screen and Video conference: no room has both free then), error. Left to
// later nodes: out-of-hours (CON-4, F5), nudge (UTIL-4, F6), proposal (AGENT-4, F7), overflow (the variant's 60
// results and CON-9 rule lines; F5's rules). A failed search is answered with a 500 the seeded app can't give.
const SCREEN = 'find';

const resultCards = (page: Page) => results(page).locator('[data-comp^="resource-card"]');

/** Every page starts at the design now (parity tests already do; the rule tests below call this too). */
async function openSignedIn(page: Page) {
  await preparePage(page);
  await signedInAs(page, 'Member');
}

const states: Record<string, Reach> = {
  ready: async (page) => {
    await openSignedIn(page);
    await openFind(page, READY_SEARCH);
    await expect(resultCards(page).filter({ hasText: kew.name })).toHaveCount(1);
  },

  loading: async (page) => {
    await openSignedIn(page);
    await page.goto('/find');
    const search = await hold(page, api('GET', '/api/availability'));
    await fillSearch(page, READY_SEARCH);
    await search.sent;
  },

  empty: async (page) => {
    await openSignedIn(page);
    await openFind(page, { ...READY_SEARCH, features: ['Screen', 'VideoConference'] });
    await expect(results(page).locator('[data-comp^="empty-state"]')).toBeVisible();
  },

  error: async (page) => {
    await openSignedIn(page);
    await page.goto('/find');
    await answer(page, api('GET', '/api/availability'), 500, problem(500, 'Something went wrong'));
    await fillSearch(page, READY_SEARCH);
    await expect(results(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · find · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// RES-3 on the seeded app: an hour later Thames is free too, and the results are the API's, fewest seats first.
test('RES-3 · find · Room 24/11/2026 15:00–16:00 for 6 with Screen offers Kew, then Thames, from the real API', async ({ page }) => {
  await openSignedIn(page);
  await openFind(page, { ...READY_SEARCH, start: '15:00', end: '16:00' });

  await expect(resultCards(page)).toHaveCount(2);
  await expect(resultCards(page).nth(0)).toContainText('Kew');
  await expect(resultCards(page).nth(1)).toContainText('Thames');
});

// UX-1 under the en-US browser: what was typed stays dd/mm/yyyy and 24-hour, and goes to the API as UTC instants.
test('UX-1 · find · 24/11/2026 14:00–15:00 typed in an en-US browser stays 24/11/2026, 14:00, 15:00 and is sent as 14:00Z–15:00Z', async ({ page }) => {
  await openSignedIn(page);
  const sent = page.waitForRequest((r) => r.method() === 'GET' && new URL(r.url()).pathname === '/api/availability');
  await openFind(page, READY_SEARCH);
  const url = new URL((await sent).url());

  expect(new Date(url.searchParams.get('start') ?? '').toISOString()).toBe('2026-11-24T14:00:00.000Z');
  expect(new Date(url.searchParams.get('end') ?? '').toISOString()).toBe('2026-11-24T15:00:00.000Z');
  const form = page.locator('[data-region="search-form"]');
  await expect(form.getByLabel('Date', { exact: true })).toHaveValue('24/11/2026');
  await expect(form.getByLabel('Start', { exact: true })).toHaveValue('14:00');
  await expect(form.getByLabel('End', { exact: true })).toHaveValue('15:00');
});

// RES-3, finding F4/11 (F4-11.3, F4-11.4): at 390 the empty state's action stays inside the empty state's content box
// (its border box minus border and padding), whatever the platform's fonts. F4-11.5 is 'find · empty · 390' above,
// unchanged. Measured after document.fonts.ready, so a fallback font is never what is measured.
// In the built app the one-line action does not cross the content box: it widens the empty state's auto grid column,
// so the empty state itself grows past the results region (Windows Chromium at HEAD: region 24–366, empty state
// 24–386, action ending exactly at the content box's 361). The content box is only a bound if the empty state keeps
// to its region, so that is checked too.
const EMPTY_STATE = '[data-comp^="empty-state"]';
const ACTION = '.k-empty-state__action';
const EMPTY_ACTION = `${EMPTY_STATE} ${ACTION}`;
/** 60 characters: longer than any label the screen makes, so only an action that wraps fits at 390. */
const LONG_LABEL = 'Find rooms without Video conference, Screen, or a Whiteboard';

/** The signed empty state's search (Screen and Video conference: no room has both free then), its action on screen. */
async function openEmptyAt390(page: Page) {
  await openSignedIn(page);
  await openFind(page, { ...READY_SEARCH, features: ['Screen', 'VideoConference'] });
  const action = results(page).locator(EMPTY_ACTION);
  await expect(action, 'the empty-state action').toBeVisible();
  return action;
}

interface Edges { left: number; right: number }
interface ActionGeometry { region: Edges; state: Edges; content: Edges; action: Edges; lines: number; scrollWidth: number }

/** The results region's content box, the empty state's border and content boxes, the action's border box, the number
 * of lines the action's text is laid out on, and the page's scrollWidth. */
async function emptyActionGeometry(page: Page): Promise<ActionGeometry> {
  await page.evaluate(async () => { await document.fonts.ready; });
  return page.evaluate(([stateSelector, actionSelector]) => {
    const px = (value: string) => Number.parseFloat(value) || 0;
    const contentBox = (el: Element) => {
      const css = getComputedStyle(el);
      const outer = el.getBoundingClientRect();
      return {
        left: outer.left + px(css.borderLeftWidth) + px(css.paddingLeft),
        right: outer.right - px(css.borderRightWidth) - px(css.paddingRight),
      };
    };
    const regionEl = document.querySelector('[data-region="results"]') as HTMLElement;
    const state = regionEl.querySelector(stateSelector) as HTMLElement;
    const action = state.querySelector(actionSelector) as HTMLElement;
    const region = contentBox(regionEl);
    const outer = state.getBoundingClientRect();
    const content = contentBox(state);
    const box = action.getBoundingClientRect();
    const tops = new Set<number>();
    for (const node of action.childNodes) {
      if (node.nodeType !== Node.TEXT_NODE || (node.textContent ?? '').trim() === '') continue;
      const range = document.createRange();
      range.selectNodeContents(node);
      for (const rect of range.getClientRects()) if (rect.width > 0) tops.add(Math.round(rect.top));
    }
    return {
      region, state: { left: outer.left, right: outer.right }, content, action: { left: box.left, right: box.right },
      lines: tops.size, scrollWidth: document.documentElement.scrollWidth,
    };
  }, [EMPTY_STATE, ACTION] as const);
}

test('RES-3 · Finding F4/11 · find · empty · the action’s right edge is at or left of the empty state’s content box · 390', async ({ page }) => {
  await openEmptyAt390(page);

  const g = await emptyActionGeometry(page);
  expectInsideTheEmptyState(g);
});

/** The action inside the empty state's content box, and that box no wider than the results region it sits in. */
function expectInsideTheEmptyState(g: ActionGeometry) {
  expect(g.state.right, `the empty state's right edge (${g.state.right}) is at or left of the results region's content box (${g.region.right})`)
    .toBeLessThanOrEqual(g.region.right + 0.5);
  expect(g.action.left, 'the action starts inside the content box').toBeGreaterThanOrEqual(g.content.left - 0.5);
  expect(g.action.right, `the action's right edge (${g.action.right}) is at or left of the content box's (${g.content.right})`)
    .toBeLessThanOrEqual(g.content.right + 0.5);
}

test('RES-3 · Finding F4/11 · find · empty · a 60-character action label wraps inside the content box and the page does not scroll sideways · 390', async ({ page }) => {
  expect(LONG_LABEL.length, 'the long label is 60 characters').toBe(60);
  const action = await openEmptyAt390(page);

  await action.evaluate((el, label) => {
    for (const node of [...el.childNodes]) if (node.nodeType === Node.TEXT_NODE) node.remove();
    el.append(document.createTextNode(label));
  }, LONG_LABEL);
  await expect(action).toHaveText(LONG_LABEL);

  const g = await emptyActionGeometry(page);
  expect(g.lines, 'the 60-character label wraps onto more than one line').toBeGreaterThan(1);
  expectInsideTheEmptyState(g);
  expect(g.scrollWidth, 'no sideways scroll').toBeLessThanOrEqual(390);
});
