# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\book.spec.ts >> book · loading · 1440
- Location: support\suite.ts:19:7

# Error details

```
Error: page-header shows seed.resources[thames].name

expect(received).toContain(expected) // indexOf

Expected substring: "Thames"
Received string:    "Back to resultsBook Times are UK time."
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
      - generic [ref=e16]:
        - text: Sam Okafor
        - generic [ref=e17]: · Member
      - button "Sign out" [ref=e18] [cursor=pointer]
  - main [ref=e23]:
    - generic [ref=e26]:
      - generic [ref=e28]:
        - link "Back to results" [ref=e29] [cursor=pointer]:
          - /url: /find
        - heading "Book" [level=1] [ref=e35]
        - paragraph [ref=e36]: Times are UK time.
      - region "Request" [ref=e37]:
        - generic [ref=e38]: Loading the resource
```

# Test source

```ts
  80  |       const region = el.closest('[data-region]')?.getAttribute('data-region');
  81  |       if (!region) continue;
  82  |       (out[region] ??= []).push(el.textContent ?? '');
  83  |     }
  84  |     return out;
  85  |   }, [signedPage(screenId, state), MESSAGE_LINES] as const);
  86  |   return Object.fromEntries(Object.entries(byRegion).map(([region, lines]) => [region, lines.map(normalise).filter((l) => l !== '')]));
  87  | }
  88  | 
  89  | /**
  90  |  * Whether `line` is an exact sentence of `text` (both whitespace-normalised): it starts `text` or follows a sentence's
  91  |  * end and a space, and it ends `text` or, when the line ends a sentence itself, is followed by a space. So
  92  |  * "Enter a name" is not a sentence of "Enter a name for this resource.". Exported as a seam for the runner's probes.
  93  |  */
  94  | export function hasSentence(text: string, line: string): boolean {
  95  |   if (line === '') return false;
  96  |   const endsSentence = /[.!?…]$/.test(line);
  97  |   for (let at = text.indexOf(line); at !== -1; at = text.indexOf(line, at + 1)) {
  98  |     const end = at + line.length;
  99  |     const startOk = at === 0 || /[.!?…:]\s$/.test(text.slice(Math.max(0, at - 2), at));
  100 |     const endOk = end === text.length || (endsSentence && text[end] === ' ');
  101 |     if (startOk && endOk) return true;
  102 |   }
  103 |   return false;
  104 | }
  105 | 
  106 | const regionSelector = (id: string) => `[data-region="${id}"]`;
  107 | 
  108 | /**
  109 |  * e2e C1, checks 1-7, for one state of one screen at the current viewport:
  110 |  * 1. each in-scope region of the state is exactly one `[data-region]`, in screen.json's order;
  111 |  * 2. its `data-req` equals screen.json's `req`;
  112 |  * 3. each component the region shows in this state has a `[data-comp]` inside it;
  113 |  * 4. regions and components are visible, at least 1×1 px, inside the viewport width (no sideways scroll of the page);
  114 |  *    a component in a frame built to scroll sideways is scrolled into view there and lies inside the frame too (F3/6);
  115 |  * 5. settled, the region's text is not empty (unless the state is `empty`) and has no placeholder words; images load;
  116 |  * 6. each fixture field of the region appears in its text, dates and times in UX-1's form;
  117 |  * 7. each message line of the signed state page (error-summary title and items, field errors, inline-alert titles and
  118 |  *    texts; not the trace line) appears, whitespace-normalised, as an exact sentence in the same region (F3/10).
  119 |  *    The live region is read line by line as it is laid out (`innerText`), so two blocks never run into one sentence.
  120 |  */
  121 | export async function expectParity(page: Page, screenId: string, state: string, inScope: readonly string[], options: ParityOptions = {}) {
  122 |   const screen = screenJson(screenId);
  123 |   expect(screen.states, `${screenId} has a signed ${state} state`).toContain(state);
  124 |   const regions: ScreenRegion[] = screen.regions.filter((r) => r.states.includes(state) && inScope.includes(r.id));
  125 |   expect(regions.length, `${screenId} · ${state} has at least one region in scope`).toBeGreaterThan(0);
  126 |   const presenceOnly = new Set(options.presenceOnly ?? []);
  127 | 
  128 |   await settle(page, state);
  129 |   const viewportWidth = page.viewportSize()?.width ?? 0;
  130 | 
  131 |   // 1. Present, exactly once each, in order.
  132 |   for (const r of regions) await expect(page.locator(regionSelector(r.id)), `${r.id} is present exactly once`).toHaveCount(1);
  133 |   const outOfOrder = await page.evaluate((ids) => {
  134 |     const els = ids.map((id) => document.querySelector(`[data-region="${id}"]`));
  135 |     for (let i = 1; i < els.length; i++) {
  136 |       const before = els[i - 1];
  137 |       const after = els[i];
  138 |       if (!before || !after || !(before.compareDocumentPosition(after) & Node.DOCUMENT_POSITION_FOLLOWING)) return `${ids[i - 1]} is not before ${ids[i]}`;
  139 |     }
  140 |     return null;
  141 |   }, regions.map((r) => r.id));
  142 |   expect(outOfOrder, 'regions are in screen.json order').toBeNull();
  143 | 
  144 |   const scrollWidth = await page.evaluate(() => document.documentElement.scrollWidth);
  145 |   expect(scrollWidth, 'no sideways scroll').toBeLessThanOrEqual(viewportWidth);
  146 | 
  147 |   const signed = await signedComponents(page, screenId, state);
  148 |   const signedLines = await signedMessageLines(page, screenId, state);
  149 | 
  150 |   for (const r of regions) {
  151 |     const region = page.locator(regionSelector(r.id));
  152 | 
  153 |     // 4. Visible, with a box, inside the viewport width.
  154 |     await expectVisibleInside(region, r.id, viewportWidth, 'region');
  155 |     if (presenceOnly.has(r.id)) continue;
  156 | 
  157 |     // 2. Tags.
  158 |     expect(await region.getAttribute('data-req'), `${r.id} data-req`).toBe(r.dataReq.join(' '));
  159 | 
  160 |     // 3. Components (those screen.json lists for the region that the signed page shows in this state).
  161 |     const shown = signed[r.id] ?? [];
  162 |     for (const name of r.components.filter((c) => shown.includes(c))) {
  163 |       const comp = region.locator(`[data-comp="${name}"], [data-comp^="${name} ·"]`).first();
  164 |       await expect(comp, `${r.id} has a ${name} component`).toHaveCount(1);
  165 |       await expectVisibleInside(comp, `${r.id} › ${name}`, viewportWidth);
  166 |     }
  167 | 
  168 |     // 5. Not a placeholder.
  169 |     const text = ((await region.textContent()) ?? '').replace(/\s+/g, ' ').trim();
  170 |     if (state !== 'empty') expect(text, `${r.id} has text`).not.toBe('');
  171 |     for (const word of PLACEHOLDERS) expect(text, `${r.id} has no placeholder text ${word}`).not.toMatch(word);
  172 |     const brokenImages = await region.evaluate((el) => [...el.querySelectorAll('img')].filter((img) => !(img.complete && img.naturalWidth > 0)).length);
  173 |     expect(brokenImages, `${r.id} images load`).toBe(0);
  174 | 
  175 |     // 6. Text vs fixture.
  176 |     for (const field of screen.fixtureFields.filter((f) => f.state === state && f.region === r.id)) {
  177 |       const expected = fixtureText(field);
  178 |       if (expected === null) continue;
  179 |       expect(expected, `${field.source} still reads "${field.text}" in seed.json`).toBe(field.text);
> 180 |       expect(text, `${r.id} shows ${field.source}`).toContain(expected);
      |                                                     ^ Error: page-header shows seed.resources[thames].name
  181 |     }
  182 | 
  183 |     // 7. Signed message lines, each an exact sentence of one laid-out line of the live region.
  184 |     const lines = signedLines[r.id] ?? [];
  185 |     if (lines.length > 0) {
  186 |       const live = (await region.innerText()).split(/\n+/).map(normalise).filter((l) => l !== '');
  187 |       for (const line of lines) {
  188 |         expect(live.some((l) => hasSentence(l, line)), `${r.id} shows the signed message line "${line}"`).toBe(true);
  189 |       }
  190 |     }
  191 |   }
  192 | }
  193 | 
  194 | /**
  195 |  * e2e C1 check 4 for one region or component root. Exported as a seam for the runner's probes (F3/6).
  196 |  *
  197 |  * A component root whose nearest clipping ancestor (below body) has computed `overflow-x: auto` or `scroll` sits in a
  198 |  * frame built to scroll sideways (the kit's k-data-table at 390): that frame alone is scrolled, just enough to bring
  199 |  * the component into view (no generic scroll-into-view, which would also move an `overflow-x: hidden` box), and the
  200 |  * frame stays where it was scrolled. The frame must lie inside the viewport width, and the component inside both the
  201 |  * frame's box and the viewport width. A component whose nearest clipping ancestor is `hidden` or `clip` cannot be
  202 |  * reached by scrolling and is checked against the viewport alone, as is every region root.
  203 |  */
  204 | export async function expectVisibleInside(locator: ReturnType<Page['locator']>, what: string, viewportWidth: number,
  205 |   kind: 'component' | 'region' = 'component') {
  206 |   await expect(locator, `${what} is visible`).toBeVisible();
  207 |   const frame = kind === 'region' ? null : await locator.evaluate((el) => {
  208 |     for (let node = el.parentElement; node && node !== document.body && node !== document.documentElement; node = node.parentElement) {
  209 |       const overflowX = getComputedStyle(node).overflowX;
  210 |       if (overflowX === 'visible') continue;
  211 |       if (overflowX !== 'auto' && overflowX !== 'scroll') return null;
  212 |       const outer = node.getBoundingClientRect();
  213 |       const left = outer.left + node.clientLeft;
  214 |       const right = left + node.clientWidth;
  215 |       const box = el.getBoundingClientRect();
  216 |       const delta = box.left < left ? box.left - left : box.right > right ? Math.min(box.right - right, box.left - left) : 0;
  217 |       if (delta !== 0) node.scrollBy({ left: delta, behavior: 'instant' });
  218 |       const after = node.getBoundingClientRect();
  219 |       return { x: after.left, width: after.width };
  220 |     }
  221 |     return null;
  222 |   });
  223 |   const box = await locator.boundingBox();
  224 |   expect(box, `${what} has a box`).not.toBeNull();
  225 |   if (!box) return;
  226 |   expect(box.width, `${what} is at least 1 px wide`).toBeGreaterThanOrEqual(1);
  227 |   expect(box.height, `${what} is at least 1 px high`).toBeGreaterThanOrEqual(1);
  228 |   if (frame) {
  229 |     expect(frame.x, `${what}'s scrolling frame starts inside the viewport`).toBeGreaterThanOrEqual(-0.5);
  230 |     expect(frame.x + frame.width, `${what}'s scrolling frame ends inside the viewport width`).toBeLessThanOrEqual(viewportWidth + 0.5);
  231 |     expect(box.x, `${what} starts inside its scrolling frame`).toBeGreaterThanOrEqual(frame.x - 0.5);
  232 |     expect(box.x + box.width, `${what} ends inside its scrolling frame`).toBeLessThanOrEqual(frame.x + frame.width + 0.5);
  233 |   }
  234 |   expect(box.x, `${what} starts inside the viewport`).toBeGreaterThanOrEqual(-0.5);
  235 |   expect(box.x + box.width, `${what} ends inside the viewport width`).toBeLessThanOrEqual(viewportWidth + 0.5);
  236 | }
  237 | 
  238 | /**
  239 |  * Whether `shoot` takes a screen's shot under `E2E_SHOTS` (comma-separated screen ids). Unset (CI on main): every
  240 |  * screen. Set: only the screens it names, so set but empty or whitespace names none (testing C10, F3/3). With no
  241 |  * second argument it reads the environment; a second argument of `undefined` means unset (not a default parameter,
  242 |  * which would read the environment for an explicit `undefined` too).
  243 |  */
  244 | export function shotWanted(screenId: string, ...given: [shots?: string | undefined]): boolean {
  245 |   const shots = given.length > 0 ? given[0] : process.env['E2E_SHOTS'];
  246 |   if (shots === undefined) return true;
  247 |   return shots.split(',').map((s) => s.trim()).filter((s) => s !== '').includes(screenId);
  248 | }
  249 | 
  250 | /**
  251 |  * e2e C1, pixel baselines: the last call of a parity test. Only screens named in `E2E_SHOTS` (comma-separated) are
  252 |  * shot when it is set (none when it is set but empty); with it unset (CI on main) every screen is.
  253 |  */
  254 | export async function shoot(page: Page, screenId: string, state: string, width: number) {
  255 |   if (!shotWanted(screenId)) return;
  256 |   await expect(page).toHaveScreenshot(`${screenId}-${state}-${width}.png`, { fullPage: true, animations: 'disabled', maxDiffPixelRatio: 0.001 });
  257 | }
  258 | 
```