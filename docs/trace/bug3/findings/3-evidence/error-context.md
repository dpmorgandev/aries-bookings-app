# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: journeys\assistant-composer.spec.ts >> A11Y-1 · at 1440 × 540 the message box and Send message are inside the viewport without scrolling the page, before and after five turns
- Location: journeys\assistant-composer.spec.ts:94:1

# Error details

```
Error: Send message (before any message, the conversation scrolled to its start): bottom edge inside the viewport (1440 × 540)

expect(received).toBeLessThanOrEqual(expected)

Expected: <= 540
Received:    573
```

# Page snapshot

```yaml
- generic [ref=e3]:
  - link "Skip to main content" [ref=e4] [cursor=pointer]:
    - /url: "#main-member"
  - banner [ref=e5]:
    - link "Aries bookings" [ref=e6] [cursor=pointer]:
      - /url: /find
    - navigation "Primary" [ref=e7]:
      - list [ref=e8]:
        - listitem [ref=e9]:
          - link "Find" [ref=e10] [cursor=pointer]:
            - /url: /find
        - listitem [ref=e11]:
          - link "My bookings" [ref=e12] [cursor=pointer]:
            - /url: /bookings
        - listitem [ref=e13]:
          - link "Activity" [ref=e14] [cursor=pointer]:
            - /url: /activity
    - generic [ref=e15]:
      - button "Assistant" [expanded] [active] [ref=e16] [cursor=pointer]
      - generic [ref=e21]:
        - text: Sam Okafor
        - generic [ref=e22]: · Member
      - button "Sign out" [ref=e23] [cursor=pointer]
  - main [ref=e28]:
    - generic [ref=e30]:
      - generic [ref=e32]:
        - heading "Find" [level=1] [ref=e35]
        - paragraph [ref=e36]: Times are UK time.
      - search "Find a resource" [ref=e38]:
        - generic [ref=e39]:
          - generic [ref=e40]:
            - generic [ref=e41]: Type
            - combobox "Type" [ref=e43] [cursor=pointer]:
              - option "Room" [selected]
              - option "Car"
          - generic [ref=e44]:
            - generic [ref=e45]: Date
            - generic [ref=e46]:
              - textbox "Date" [ref=e47]:
                - /placeholder: dd/mm/yyyy
              - button "Choose date" [ref=e48] [cursor=pointer]
            - paragraph [ref=e52]: dd/mm/yyyy
          - generic [ref=e53]:
            - generic [ref=e54]: Start
            - combobox "Start" [ref=e56]
          - generic [ref=e57]:
            - generic [ref=e58]: End
            - combobox "End" [ref=e60]
          - generic [ref=e61]:
            - generic [ref=e62]: People
            - spinbutton "People" [ref=e63]
        - generic [ref=e64]:
          - group "Features" [ref=e65]:
            - generic [ref=e67]:
              - generic [ref=e68] [cursor=pointer]:
                - checkbox "Screen" [ref=e70]
                - generic [ref=e71]: Screen
              - generic [ref=e72] [cursor=pointer]:
                - checkbox "Video conference" [ref=e74]
                - generic [ref=e75]: Video conference
              - generic [ref=e76] [cursor=pointer]:
                - checkbox "Whiteboard" [ref=e78]
                - generic [ref=e79]: Whiteboard
          - button "Find rooms" [ref=e81] [cursor=pointer]
      - region "Results" [ref=e86]:
        - heading "Results" [level=2] [ref=e87]
        - paragraph [ref=e88]: Choose a type, a day, a start and end, and how many people, then press Find.
  - complementary "Assistant" [ref=e89]:
    - generic [ref=e91]:
      - heading "Assistant" [level=2] [ref=e92]
      - paragraph [ref=e97]:
        - generic [ref=e98]: gpt-6-luna
      - button "Close the assistant" [ref=e99] [cursor=pointer]
    - log "Conversation with the assistant" [ref=e106]:
      - generic [ref=e107]:
        - paragraph [ref=e108]: Ask for a room, a car, or what changed.
        - paragraph [ref=e113]: I find a free slot and show it as a proposal. Nothing is booked until you confirm it.
    - generic [ref=e116]:
      - generic [ref=e117]:
        - generic [ref=e118]: Message
        - textbox "Message" [ref=e119]
      - generic [ref=e120]:
        - paragraph [ref=e121]: Nothing is booked until you confirm.
        - button "Send message" [ref=e122] [cursor=pointer]
```

# Test source

```ts
  1   | import { Locator, Page, expect, test } from '@playwright/test';
  2   | import { preparePage, signedInAs } from '../support/app';
  3   | import {
  4   |   ASK_THE_USUAL, messageBox, messagesPath, misunderstoodTurn, openPanel, panelRegion, scriptAssistant, sendButton,
  5   | } from '../support/assistant';
  6   | import { requestsTo } from '../support/bookings';
  7   | 
  8   | // bug3 item 1 (AGENT-1, A11Y-1): the assistant composer in a real browser. Enter sends the message and Shift+Enter
  9   | // adds a newline; at a short window (1440 × 540) and at the signed narrow width (390 × 844) the message box and Send
  10  | // message stay inside the viewport without the page being scrolled, while the conversation above them grows past
  11  | // the window and scrolls on its own.
  12  | //
  13  | // The app under test has no OpenAI key (e2e C1), so the assistant's routes are answered in the browser in the API's
  14  | // shapes with variant misunderstood's turn (support/assistant.ts; e2e C2's scripted model); nothing reaches the
  15  | // database, so no other journey's data matters (F4/7, F11/3). Sam Okafor (Member) on /find.
  16  | const TURNS = 5;
  17  | 
  18  | const assistantReplies = (page: Page) => panelRegion(page, 'chat-log').locator('[data-comp="chat-message · pattern · assistant"]');
  19  | 
  20  | async function openAt(page: Page, size: { width: number; height: number }) {
  21  |   await preparePage(page);
  22  |   await scriptAssistant(page, { turn: misunderstoodTurn });
  23  |   await signedInAs(page, 'Member');
  24  |   await page.setViewportSize(size);
  25  |   await page.goto('/find');
  26  |   await openPanel(page);
  27  | }
  28  | 
  29  | /** Sends `TURNS` messages with Send message and waits for each reply, so the conversation is taller than the window. */
  30  | async function talkPastTheFold(page: Page) {
  31  |   for (let n = 1; n <= TURNS; n++) {
  32  |     await messageBox(page).fill(`${ASK_THE_USUAL} (${n})`);
  33  |     await sendButton(page).click();
  34  |     await expect(assistantReplies(page)).toHaveCount(n);
  35  |   }
  36  | }
  37  | 
  38  | /** Puts every scroll position back: the page's and each scrolling box's (Playwright scrolls to click). With `inner`
  39  |  * 'end', each box inside the page (the conversation's own scroller, for one) is scrolled to its end instead. */
  40  | async function resetScroll(page: Page, inner: 'start' | 'end') {
  41  |   await page.evaluate((where) => {
  42  |     const root = document.scrollingElement ?? document.documentElement;
  43  |     window.scrollTo(0, 0);
  44  |     for (const el of Array.from(document.querySelectorAll<HTMLElement>('*'))) {
  45  |       if (el === root || el.scrollHeight <= el.clientHeight) continue;
  46  |       el.scrollTop = where === 'end' ? el.scrollHeight : 0;
  47  |     }
  48  |     window.scrollTo(0, 0);
  49  |   }, inner);
  50  | }
  51  | 
  52  | /** The element is visible and its whole box lies inside the viewport, with the page not scrolled. */
  53  | async function expectInsideTheViewport(page: Page, locator: Locator, what: string) {
  54  |   await expect(locator, what).toBeVisible();
  55  |   const viewport = page.viewportSize();
  56  |   const box = await locator.boundingBox();
  57  |   const scrollY = await page.evaluate(() => window.scrollY);
  58  |   expect(viewport, 'the viewport size').not.toBeNull();
  59  |   expect(box, `${what}: a box`).not.toBeNull();
  60  |   if (!viewport || !box) return;
  61  |   expect(scrollY, 'the page is not scrolled').toBe(0);
  62  |   expect(box.y, `${what}: top edge inside the viewport (${viewport.width} × ${viewport.height})`).toBeGreaterThanOrEqual(0);
> 63  |   expect(box.y + box.height, `${what}: bottom edge inside the viewport (${viewport.width} × ${viewport.height})`).toBeLessThanOrEqual(viewport.height);
      |                                                                                                                   ^ Error: Send message (before any message, the conversation scrolled to its start): bottom edge inside the viewport (1440 × 540)
  64  |   expect(box.x, `${what}: left edge inside the viewport`).toBeGreaterThanOrEqual(0);
  65  |   expect(box.x + box.width, `${what}: right edge inside the viewport`).toBeLessThanOrEqual(viewport.width);
  66  | }
  67  | 
  68  | async function expectComposerInView(page: Page, when: string) {
  69  |   for (const inner of ['start', 'end'] as const) {
  70  |     await resetScroll(page, inner);
  71  |     const where = `${when}, the conversation scrolled to its ${inner}`;
  72  |     await expectInsideTheViewport(page, messageBox(page), `the message box (${where})`);
  73  |     await expectInsideTheViewport(page, sendButton(page), `Send message (${where})`);
  74  |   }
  75  | }
  76  | 
  77  | test('AGENT-1 · in the browser, Shift+Enter adds a newline and sends nothing; Enter then sends the message once and the reply shows', async ({ page }) => {
  78  |   const sent = requestsTo(page, 'POST', messagesPath(misunderstoodTurn.conversationId));
  79  |   await openAt(page, { width: 1440, height: 900 });
  80  | 
  81  |   await messageBox(page).fill(ASK_THE_USUAL);
  82  |   await messageBox(page).press('Shift+Enter');
  83  |   await expect(messageBox(page), 'the message after Shift+Enter').toHaveValue(`${ASK_THE_USUAL}\n`);
  84  |   expect(sent.length, 'messages sent by Shift+Enter').toBe(0);
  85  | 
  86  |   await messageBox(page).press('Enter');
  87  | 
  88  |   await expect(assistantReplies(page)).toHaveCount(1);
  89  |   await expect(panelRegion(page, 'chat-log')).toContainText(misunderstoodTurn.reply);
  90  |   expect(sent.length, 'messages sent by one Enter').toBe(1);
  91  |   expect(sent[0].postDataJSON(), 'the message’s body').toStrictEqual({ text: ASK_THE_USUAL });
  92  | });
  93  | 
  94  | test('A11Y-1 · at 1440 × 540 the message box and Send message are inside the viewport without scrolling the page, before and after five turns', async ({ page }) => {
  95  |   await openAt(page, { width: 1440, height: 540 });
  96  |   await expectComposerInView(page, 'before any message');
  97  | 
  98  |   await talkPastTheFold(page);
  99  | 
  100 |   await expectComposerInView(page, `after ${TURNS} turns`);
  101 | });
  102 | 
  103 | test('A11Y-1 · at 390 × 844 the message box and Send message are inside the viewport without scrolling the page after five turns', async ({ page }) => {
  104 |   await openAt(page, { width: 390, height: 844 });
  105 |   await expectComposerInView(page, 'before any message');
  106 | 
  107 |   await talkPastTheFold(page);
  108 | 
  109 |   await expectComposerInView(page, `after ${TURNS} turns`);
  110 | });
  111 | 
```