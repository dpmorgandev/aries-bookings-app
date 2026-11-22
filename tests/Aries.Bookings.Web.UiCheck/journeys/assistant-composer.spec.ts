import { Locator, Page, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import {
  ASK_THE_USUAL, messageBox, messagesPath, misunderstoodTurn, openPanel, panelRegion, scriptAssistant, sendButton,
} from '../support/assistant';
import { requestsTo } from '../support/bookings';

// bug3 item 1 (AGENT-1, A11Y-1): the assistant composer in a real browser. Enter sends the message and Shift+Enter
// adds a newline; at a short window (1440 × 540) and at the signed narrow width (390 × 844) the message box and Send
// message stay inside the viewport without the page being scrolled, while the conversation above them grows past
// the window and scrolls on its own.
//
// The app under test has no OpenAI key (e2e C1), so the assistant's routes are answered in the browser in the API's
// shapes with variant misunderstood's turn (support/assistant.ts; e2e C2's scripted model); nothing reaches the
// database, so no other journey's data matters (F4/7, F11/3). Sam Okafor (Member) on /find.
const TURNS = 5;

/** The panel as a screen reader meets it: the complementary landmark named by its title, Assistant. */
const assistantLandmark = (page: Page) => page.getByRole('complementary', { name: 'Assistant', exact: true });

const assistantReplies = (page: Page) => panelRegion(page, 'chat-log').locator('[data-comp="chat-message · pattern · assistant"]');

async function openAt(page: Page, size: { width: number; height: number }) {
  await preparePage(page);
  await scriptAssistant(page, { turn: misunderstoodTurn });
  await signedInAs(page, 'Member');
  await page.setViewportSize(size);
  await page.goto('/find');
  await openPanel(page);
}

/** Sends `TURNS` messages with Send message and waits for each reply, so the conversation is taller than the window. */
async function talkPastTheFold(page: Page) {
  for (let n = 1; n <= TURNS; n++) {
    await messageBox(page).fill(`${ASK_THE_USUAL} (${n})`);
    await sendButton(page).click();
    await expect(assistantReplies(page)).toHaveCount(n);
  }
}

/** Puts every scroll position back: the page's and each scrolling box's (Playwright scrolls to click). With `inner`
 * 'end', each box inside the page (the conversation's own scroller, for one) is scrolled to its end instead. */
async function resetScroll(page: Page, inner: 'start' | 'end') {
  await page.evaluate((where) => {
    const root = document.scrollingElement ?? document.documentElement;
    window.scrollTo(0, 0);
    for (const el of Array.from(document.querySelectorAll<HTMLElement>('*'))) {
      if (el === root || el.scrollHeight <= el.clientHeight) continue;
      el.scrollTop = where === 'end' ? el.scrollHeight : 0;
    }
    window.scrollTo(0, 0);
  }, inner);
}

/** The element is visible and its whole box lies inside the viewport, with the page not scrolled. */
async function expectInsideTheViewport(page: Page, locator: Locator, what: string) {
  const scrollY = await page.evaluate(() => window.scrollY);
  expect(scrollY, 'the page is not scrolled').toBe(0);
  await expectWhollyInside(page, locator, what);
}

/** bug3/3 (David, 2026-11-22: "Panel = window minus bar"): the 'Assistant' complementary landmark's top edge is at 0
 * or more and its bottom edge at the viewport's height or less, wherever the page is scrolled. */
async function expectPanelInsideTheHeight(page: Page, what: string) {
  const landmark = assistantLandmark(page);
  await expect(landmark, `the Assistant landmark (${what})`).toBeVisible();
  const viewport = page.viewportSize();
  const box = await landmark.boundingBox();
  expect(viewport, 'the viewport size').not.toBeNull();
  expect(box, `the Assistant landmark (${what}): a box`).not.toBeNull();
  if (!viewport || !box) return;
  expect(box.y, `the Assistant landmark’s top edge (${what})`).toBeGreaterThanOrEqual(0);
  expect(box.y + box.height, `the Assistant landmark’s bottom edge (${what}), viewport ${viewport.width} × ${viewport.height}`)
    .toBeLessThanOrEqual(viewport.height);
}

/** The element is visible and its whole box lies inside the viewport, wherever the page is scrolled. */
async function expectWhollyInside(page: Page, locator: Locator, what: string) {
  await expect(locator, what).toBeVisible();
  const viewport = page.viewportSize();
  const box = await locator.boundingBox();
  expect(viewport, 'the viewport size').not.toBeNull();
  expect(box, `${what}: a box`).not.toBeNull();
  if (!viewport || !box) return;
  expect(box.y, `${what}: top edge inside the viewport (${viewport.width} × ${viewport.height})`).toBeGreaterThanOrEqual(0);
  expect(box.y + box.height, `${what}: bottom edge inside the viewport (${viewport.width} × ${viewport.height})`).toBeLessThanOrEqual(viewport.height);
  expect(box.x, `${what}: left edge inside the viewport`).toBeGreaterThanOrEqual(0);
  expect(box.x + box.width, `${what}: right edge inside the viewport`).toBeLessThanOrEqual(viewport.width);
}

async function expectComposerInView(page: Page, when: string, panelToo = false) {
  for (const inner of ['start', 'end'] as const) {
    await resetScroll(page, inner);
    const where = `${when}, the conversation scrolled to its ${inner}`;
    await expectInsideTheViewport(page, messageBox(page), `the message box (${where})`);
    await expectInsideTheViewport(page, sendButton(page), `Send message (${where})`);
    if (panelToo) await expectPanelInsideTheHeight(page, where);
  }
}

test('AGENT-1 · in the browser, Shift+Enter adds a newline and sends nothing; Enter then sends the message once and the reply shows', async ({ page }) => {
  const sent = requestsTo(page, 'POST', messagesPath(misunderstoodTurn.conversationId));
  await openAt(page, { width: 1440, height: 900 });

  await messageBox(page).fill(ASK_THE_USUAL);
  await messageBox(page).press('Shift+Enter');
  await expect(messageBox(page), 'the message after Shift+Enter').toHaveValue(`${ASK_THE_USUAL}\n`);
  expect(sent.length, 'messages sent by Shift+Enter').toBe(0);

  await messageBox(page).press('Enter');

  await expect(assistantReplies(page)).toHaveCount(1);
  await expect(panelRegion(page, 'chat-log')).toContainText(misunderstoodTurn.reply);
  expect(sent.length, 'messages sent by one Enter').toBe(1);
  expect(sent[0].postDataJSON(), 'the message’s body').toStrictEqual({ text: ASK_THE_USUAL });
});

test('A11Y-1 · at 1440 × 540 the message box and Send message are inside the viewport without scrolling the page, before and after five turns', async ({ page }) => {
  await openAt(page, { width: 1440, height: 540 });
  await expectComposerInView(page, 'before any message');

  await talkPastTheFold(page);

  // bug3-3.3: the same five turns, and the panel's own bottom edge inside the window too.
  await expectComposerInView(page, `after ${TURNS} turns`, true);
});

test('A11Y-1 · at 390 × 844 the message box and Send message are inside the viewport without scrolling the page after five turns', async ({ page }) => {
  await openAt(page, { width: 390, height: 844 });
  await expectComposerInView(page, 'before any message');

  await talkPastTheFold(page);

  await expectComposerInView(page, `after ${TURNS} turns`);
});

// bug3/3 (docs/trace/bug3/findings/3.json): from 48rem up the kit draws the panel as a sticky column 100vh tall, in the
// shell's grid row under the 49 px header bar, so at scrollY 0 its foot hangs below the window. David's ruling,
// 2026-11-22: "Panel = window minus bar (Recommended)": the panel is the viewport's height less the bar, and the bar
// stays edge to edge.

test('A11Y-1 · bug3-3.1 · at 1440 × 540 with no message sent, the Assistant landmark ends at 540 or above, and the message box and Send message are wholly inside the viewport at scrollY 0', async ({ page }) => {
  await openAt(page, { width: 1440, height: 540 });
  await resetScroll(page, 'start');

  await expectPanelInsideTheHeight(page, 'at 1440 × 540, nothing sent, scrollY 0');
  await expectInsideTheViewport(page, messageBox(page), 'the message box (at 1440 × 540, nothing sent)');
  await expectInsideTheViewport(page, sendButton(page), 'Send message (at 1440 × 540, nothing sent)');
  expect(await page.evaluate(() => window.scrollY), 'scrollY after measuring').toBe(0);
});

test('A11Y-1 · bug3-3.2 · at 1440 × 900 the Assistant landmark lies between 0 and 900 and Send message is wholly inside the viewport, at scrollY 0 and with the page scrolled to its end', async ({ page }) => {
  await openAt(page, { width: 1440, height: 900 });

  await resetScroll(page, 'start');
  expect(await page.evaluate(() => window.scrollY), 'scrollY at the start').toBe(0);
  await expectPanelInsideTheHeight(page, 'at 1440 × 900, scrollY 0');
  await expectWhollyInside(page, sendButton(page), 'Send message (at 1440 × 900, scrollY 0)');

  const end = await page.evaluate(() => {
    const root = document.scrollingElement ?? document.documentElement;
    window.scrollTo(0, root.scrollHeight);
    return { scrollY: Math.round(window.scrollY), most: root.scrollHeight - root.clientHeight };
  });
  expect(end.scrollY, 'the page scrolled to its end').toBe(end.most);
  await expectPanelInsideTheHeight(page, `at 1440 × 900, the page scrolled to its end (scrollY ${end.scrollY})`);
  await expectWhollyInside(page, sendButton(page), `Send message (at 1440 × 900, the page scrolled to its end, scrollY ${end.scrollY})`);
});
