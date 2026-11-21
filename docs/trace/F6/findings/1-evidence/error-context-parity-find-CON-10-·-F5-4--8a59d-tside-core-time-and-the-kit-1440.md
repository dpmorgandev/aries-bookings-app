# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\find.spec.ts >> CON-10 · F5-4.8 · find · src/Aries.Bookings.Web/src/app holds no regex over CON-4 words: no openHoursOf, no runsOutside, no clock-time pattern outside core/time and the kit
- Location: parity\find.spec.ts:283:1

# Error details

```
Error: files outside core/time and the kit with a clock-time regular expression

expect(received).toEqual(expected) // deep equality

- Expected  - 1
+ Received  + 3

- Array []
+ Array [
+   "features/activity/activity/activity-words.ts",
+ ]
```

# Test source

```ts
  193 | /** The action inside the empty state's content box, and that box no wider than the results region it sits in. */
  194 | function expectInsideTheEmptyState(g: ActionGeometry) {
  195 |   expect(g.state.right, `the empty state's right edge (${g.state.right}) is at or left of the results region's content box (${g.region.right})`)
  196 |     .toBeLessThanOrEqual(g.region.right + 0.5);
  197 |   expect(g.action.left, 'the action starts inside the content box').toBeGreaterThanOrEqual(g.content.left - 0.5);
  198 |   expect(g.action.right, `the action's right edge (${g.action.right}) is at or left of the content box's (${g.content.right})`)
  199 |     .toBeLessThanOrEqual(g.content.right + 0.5);
  200 | }
  201 | 
  202 | test('RES-3 · Finding F4/11 · find · empty · a 60-character action label wraps inside the content box and the page does not scroll sideways · 390', async ({ page }) => {
  203 |   expect(LONG_LABEL.length, 'the long label is 60 characters').toBe(60);
  204 |   const action = await openEmptyAt390(page);
  205 | 
  206 |   await action.evaluate((el, label) => {
  207 |     for (const node of [...el.childNodes]) if (node.nodeType === Node.TEXT_NODE) node.remove();
  208 |     el.append(document.createTextNode(label));
  209 |   }, LONG_LABEL);
  210 |   await expect(action).toHaveText(LONG_LABEL);
  211 | 
  212 |   const g = await emptyActionGeometry(page);
  213 |   expect(g.lines, 'the 60-character label wraps onto more than one line').toBeGreaterThan(1);
  214 |   expectInsideTheEmptyState(g);
  215 |   expect(g.scrollWidth, 'no sideways scroll').toBeLessThanOrEqual(390);
  216 | });
  217 | 
  218 | // --- F5 -----------------------------------------------------------------------------------------------------------------
  219 | 
  220 | // CON-10 on the real API: each card's rules are the words its `AvailabilityResult.rules` carried, in the API's order,
  221 | // joined as the signed card joins them, and no words of the screen's own.
  222 | test('CON-10 · find · Room 24/11/2026 08:00–09:00 for 2: each of the six cards shows the rules the availability answer sent for it, in order', async ({ page }) => {
  223 |   await openSignedIn(page);
  224 |   const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === '/api/availability');
  225 |   await openFind(page, OVERFLOW_SEARCH);
  226 |   const answered = (await (await read).json()) as { resource: { name: string }; rules: { ruleId: string; text: string }[] }[];
  227 | 
  228 |   expect(answered.map((r) => r.resource.name).sort(), 'the six rooms the API offers').toEqual(
  229 |     ['Board Room', 'Focus Pod 1', 'Focus Pod 2', 'Hampstead', 'Kew', 'Thames']);
  230 |   await expect(resultCards(page)).toHaveCount(answered.length);
  231 |   for (const result of answered) {
  232 |     expect(result.rules.length, `the API sends ${result.resource.name}’s rules`).toBeGreaterThan(0);
  233 |     const card = resultCards(page).filter({ hasText: result.resource.name });
  234 |     await expect(card.locator('.k-resource-card__rules')).toHaveText(`Rules ${result.rules.map((r) => r.text).join(' · ')}`);
  235 |   }
  236 | });
  237 | 
  238 | // CON-4: a search outside the rooms' hours offers nothing, and says why in the signed words.
  239 | test('CON-4 · find · Room 24/11/2026 18:00–20:00 offers no room and says rooms can be booked Mon–Fri 08:00–19:00, naming CON-4', async ({ page }) => {
  240 |   await states['out-of-hours'](page);
  241 | 
  242 |   await expect(results(page)).toContainText('Rooms can be booked Mon–Fri 08:00–19:00; 18:00–20:00 runs outside it. Move it inside those hours.');
  243 |   await expect(results(page)).toContainText('CON-4');
  244 |   await expect(resultCards(page)).toHaveCount(0);
  245 | });
  246 | 
  247 | // CON-10 on the real API: the out-of-hours line's window is the CON-4 text GET /api/resource-types/Room/rules sent
  248 | // (api-contract C8.5, F5 David 2026-11-20), never a window of the screen's own.
  249 | test('CON-10 · find · out-of-hours words its window with the CON-4 text GET /api/resource-types/Room/rules sent', async ({ page }) => {
  250 |   await openSignedIn(page);
  251 |   const typeRules = typeRulesResponse(page, 'Room');
  252 |   await openFind(page, OUT_OF_HOURS_SEARCH);
  253 |   const response = await typeRules;
  254 |   expect(response.status(), `GET /api/resource-types/Room/rules answered ${await response.text()}`).toBe(200);
  255 |   expect(slotOf(response), 'the rules read carries the asked start and end').toEqual(OUT_OF_HOURS_SLOT);
  256 |   const con4 = ((await response.json()) as { ruleId: string; text: string }[]).find((r) => r.ruleId === 'CON-4');
  257 |   expect(con4, 'the Room defaults carry CON-4').toBeTruthy();
  258 | 
  259 |   await expect(results(page)).toContainText(`Rooms can be booked ${con4?.text}; 18:00–20:00 runs outside it. Move it inside those hours.`);
  260 |   await expect(resultCards(page)).toHaveCount(0);
  261 | });
  262 | 
  263 | // Finding F5/4, F5-4.8 (api-contract C8.5 as changed by David, 2026-11-20): the strip's sub-line names the hours the
  264 | // API's CON-4 item sent in `opens` and `closes` for the asked day, never times read out of its words.
  265 | test('CON-10 · F5-4.8 · find · out-of-hours: the rules read carries 18:00Z–20:00Z, CON-4 answers outside, and the strip’s sub-line reads Tue 24/11/2026 · rooms open 08:00–19:00 from its opens and closes', async ({ page }) => {
  266 |   await openSignedIn(page);
  267 |   const typeRules = typeRulesResponse(page, 'Room');
  268 |   await openFind(page, OUT_OF_HOURS_SEARCH);
  269 |   const response = await typeRules;
  270 |   expect(response.status(), `GET /api/resource-types/Room/rules answered ${await response.text()}`).toBe(200);
  271 |   expect(slotOf(response), 'the rules read carries the asked start and end').toEqual(OUT_OF_HOURS_SLOT);
  272 |   const con4 = ((await response.json()) as Con4Item[]).find((r) => r.ruleId === 'CON-4');
  273 |   expect(con4, 'the API’s CON-4 verdict and hours for Tue 24/11/2026 18:00–20:00')
  274 |     .toEqual({ ruleId: 'CON-4', text: 'Mon–Fri 08:00–19:00', outside: true, opens: '08:00', closes: '19:00' });
  275 | 
  276 |   const strip = results(page).locator('[data-comp="availability-strip · pattern · out-of-hours"]');
  277 |   await expect(strip.locator('.k-availability-strip__sub')).toHaveText(`Tue 24/11/2026 · rooms open ${con4?.opens}–${con4?.closes}`);
  278 | });
  279 | 
  280 | // Finding F5/4, F5-4.8 (web-architecture C4.3): the web reads no CON-4 window out of the rule words. No source file of
  281 | // the app defines openHoursOf or runsOutside, and none outside core/time and the kit (UX-1's parsers of what a person
  282 | // types) holds a regular expression for a clock time.
  283 | test('CON-10 · F5-4.8 · find · src/Aries.Bookings.Web/src/app holds no regex over CON-4 words: no openHoursOf, no runsOutside, no clock-time pattern outside core/time and the kit', () => {
  284 |   const sources = webAppSources();
  285 |   expect(sources.map((s) => s.file), 'the web app sources are read').toContain('features/bookings/find/find.ts');
  286 | 
  287 |   const deciders = sources.filter((s) => /\b(openHoursOf|runsOutside)\b/.test(s.text)).map((s) => s.file);
  288 |   expect(deciders, 'files that define or call openHoursOf or runsOutside').toEqual([]);
  289 | 
  290 |   const clockPattern = /\\d\{[12](,2)?\}\)?:/;
  291 |   const outsideParsers = (file: string) => !file.startsWith('core/time/') && !file.startsWith('kit/');
  292 |   const timeRegexes = sources.filter((s) => outsideParsers(s.file) && clockPattern.test(s.text)).map((s) => s.file);
> 293 |   expect(timeRegexes, 'files outside core/time and the kit with a clock-time regular expression').toEqual([]);
      |                                                                                                   ^ Error: files outside core/time and the kit with a clock-time regular expression
  294 | });
  295 | 
```