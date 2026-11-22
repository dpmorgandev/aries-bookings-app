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
  await expect(locator, what).toBeVisible();
  const viewport = page.viewportSize();
  const box = await locator.boundingBox();
  const scrollY = await page.evaluate(() => window.scrollY);
  expect(viewport, 'the viewport size').not.toBeNull();
  expect(box, `${what}: a box`).not.toBeNull();
  if (!viewport || !box) return;
  expect(scrollY, 'the page is not scrolled').toBe(0);
  expect(box.y, `${what}: top edge inside the viewport (${viewport.width} × ${viewport.height})`).toBeGreaterThanOrEqual(0);
  expect(box.y + box.height, `${what}: bottom edge inside the viewport (${viewport.width} × ${viewport.height})`).toBeLessThanOrEqual(viewport.height);
  expect(box.x, `${what}: left edge inside the viewport`).toBeGreaterThanOrEqual(0);
  expect(box.x + box.width, `${what}: right edge inside the viewport`).toBeLessThanOrEqual(viewport.width);
}

async function expectComposerInView(page: Page, when: string) {
  for (const inner of ['start', 'end'] as const) {
    await resetScroll(page, inner);
    const where = `${when}, the conversation scrolled to its ${inner}`;
    await expectInsideTheViewport(page, messageBox(page), `the message box (${where})`);
    await expectInsideTheViewport(page, sendButton(page), `Send message (${where})`);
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

  await expectComposerInView(page, `after ${TURNS} turns`);
});

test('A11Y-1 · at 390 × 844 the message box and Send message are inside the viewport without scrolling the page after five turns', async ({ page }) => {
  await openAt(page, { width: 390, height: 844 });
  await expectComposerInView(page, 'before any message');

  await talkPastTheFold(page);

  await expectComposerInView(page, `after ${TURNS} turns`);
});
