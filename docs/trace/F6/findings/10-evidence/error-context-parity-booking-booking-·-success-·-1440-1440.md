# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity/booking.spec.ts >> booking · success · 1440
- Location: support/suite.ts:19:7

# Error details

```
Error: expect(page).toHaveScreenshot(expected) failed

  Expected an image 1440px by 900px, received 1440px by 919px. 28235 pixels (ratio 0.03 of all image pixels) are different.

  Snapshot: booking-success-1440.png

Call log:
  - Expect "toHaveScreenshot(booking-success-1440.png)" with timeout 5000ms
    - verifying given screenshot expectation
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - Expected an image 1440px by 900px, received 1440px by 919px. 28235 pixels (ratio 0.03 of all image pixels) are different.
  - waiting 100ms before taking screenshot
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - captured a stable screenshot
  - Expected an image 1440px by 900px, received 1440px by 919px. 28235 pixels (ratio 0.03 of all image pixels) are different.

```

# Page snapshot

```yaml
- generic [ref=e3]:
  - link "Skip to main content" [ref=e4] [cursor=pointer]:
    - /url: "#main-admin"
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
          - link "All bookings" [ref=e14] [cursor=pointer]:
            - /url: /admin/bookings
        - listitem [ref=e15]:
          - link "Resources" [ref=e16] [cursor=pointer]:
            - /url: /admin/resources
        - listitem [ref=e17]:
          - link "Users" [ref=e18] [cursor=pointer]:
            - /url: /admin/users
        - listitem [ref=e19]:
          - link "Utilisation" [ref=e20] [cursor=pointer]:
            - /url: /admin/utilisation
        - listitem [ref=e21]:
          - link "Activity" [ref=e22] [cursor=pointer]:
            - /url: /activity
    - generic [ref=e23]:
      - generic [ref=e24]:
        - text: Priya Shah
        - generic [ref=e25]: · Admin
      - button "Sign out" [ref=e26] [cursor=pointer]
  - main [ref=e31]:
    - generic [ref=e33]:
      - generic [ref=e35]:
        - link "Back to all bookings" [ref=e36] [cursor=pointer]:
          - /url: /admin/bookings
        - generic [ref=e41]:
          - heading "Thames" [level=1] [ref=e42]
          - generic [ref=e43]:
            - generic [ref=e44]: "6"
            - generic [ref=e45]: / 8
            - generic [ref=e46]: people / seats
        - paragraph [ref=e47]: Supplier meeting · Times are UK time.
      - region "Booking details" [ref=e48]:
        - status [ref=e49]:
          - generic [ref=e53]:
            - paragraph [ref=e54]: Booking changed
            - paragraph [ref=e55]: Thames, Tue 24/11/2026, 13:00–14:00, for 6. Wed 25/11/2026, 15:00–17:00 is free again.
        - article [ref=e56]:
          - generic [ref=e57]:
            - paragraph [ref=e58]: Tue 24/11/2026
            - paragraph [ref=e59]: 13:00–14:00
          - generic [ref=e60]:
            - generic [ref=e61]:
              - heading [level=3] [ref=e62]:
                - link "Thames" [ref=e63] [cursor=pointer]:
                  - /url: /bookings/00000000-0000-4000-8000-400000000828
              - generic [ref=e64]:
                - generic [ref=e65]: "6"
                - generic [ref=e66]: / 8
              - generic [ref=e67]: people / seats
            - paragraph [ref=e68]: Supplier meeting
            - paragraph [ref=e69]: For Ben Carter
          - generic [ref=e70]: Confirmed
      - region "Change this booking" [ref=e76]:
        - heading "Change this booking" [level=2] [ref=e77]
        - generic [ref=e78]: Change the date, time or people; the change is checked as a new booking.
        - generic [ref=e79]:
          - generic [ref=e80]:
            - generic [ref=e81]:
              - generic [ref=e82]: Date
              - generic [ref=e83]:
                - textbox "Date" [ref=e84]:
                  - /placeholder: dd/mm/yyyy
                  - text: 24/11/2026
                - button "Choose date" [ref=e85] [cursor=pointer]
              - paragraph [ref=e89]: dd/mm/yyyy
            - generic [ref=e90]:
              - generic [ref=e91]: Start
              - combobox "Start" [ref=e93]: 13:00
              - paragraph [ref=e94]: HH:mm
            - generic [ref=e95]:
              - generic [ref=e96]: End
              - combobox "End" [ref=e98]: 14:00
              - paragraph [ref=e99]: HH:mm
            - generic [ref=e100]:
              - generic [ref=e101]: People
              - spinbutton "People" [ref=e102]: "6"
              - paragraph [ref=e103]: Thames seats 8
          - button "Save change" [active] [ref=e105] [cursor=pointer]
      - region "Cancel this booking" [ref=e106]:
        - heading "Cancel this booking" [level=2] [ref=e107]
        - paragraph [ref=e108]: If you cancel, Thames goes back on the board for that time. You confirm first.
        - button "Cancel booking" [ref=e110] [cursor=pointer]
      - link "See this booking’s history" [ref=e112] [cursor=pointer]:
        - /url: /activity?entityId=00000000-0000-4000-8000-400000000828
```

# Test source

```ts
  211 |       await expectVisibleInside(comp, `${r.id} › ${name}`, viewportWidth);
  212 |     }
  213 | 
  214 |     // 5. Not a placeholder.
  215 |     const text = ((await region.textContent()) ?? '').replace(/\s+/g, ' ').trim();
  216 |     if (state !== 'empty') expect(text, `${r.id} has text`).not.toBe('');
  217 |     for (const word of PLACEHOLDERS) expect(text, `${r.id} has no placeholder text ${word}`).not.toMatch(word);
  218 |     const brokenImages = await region.evaluate((el) => [...el.querySelectorAll('img')].filter((img) => !(img.complete && img.naturalWidth > 0)).length);
  219 |     expect(brokenImages, `${r.id} images load`).toBe(0);
  220 | 
  221 |     // 6. Text vs fixture.
  222 |     for (const field of screen.fixtureFields.filter((f) => f.state === state && f.region === r.id)) {
  223 |       const expected = fixtureText(field);
  224 |       if (expected === null) continue;
  225 |       expect(expected, `${field.source} still reads "${field.text}" in seed.json`).toBe(field.text);
  226 |       expect(text, `${r.id} shows ${field.source}`).toContain(expected);
  227 |     }
  228 | 
  229 |     // 7. Signed message lines, each an exact sentence of one laid-out line of the live region; a line with a rule chip,
  230 |     //    an exact sentence of a live line of its kind that carries a rule chip too, read as the signed line is read.
  231 |     const lines = signedLines[r.id] ?? [];
  232 |     if (lines.length > 0) {
  233 |       const live = (await region.innerText()).split(/\n+/).map(normalise).filter((l) => l !== '');
  234 |       for (const line of lines) {
  235 |         const ruling = ruled.find((rl) => hasSentence(line.text, rl.signed));
  236 |         if (ruling && ruling.sent === null) {
  237 |           expect(text, `${r.id} does not show the dropped line "${ruling.signed}" (${ruling.ruling})`).not.toContain(ruling.signed);
  238 |           continue;
  239 |         }
  240 |         const expected = ruling ? line.text.replace(ruling.signed, ruling.sent ?? '') : line.text;
  241 |         const candidates = line.chip ? await liveChipLines(region, line.kind) : live;
  242 |         expect(candidates.some((l) => hasSentence(l, expected)),
  243 |           `${r.id} shows the signed message line "${expected}"${ruling ? ` (${ruling.ruling})` : ''}`).toBe(true);
  244 |       }
  245 |     }
  246 |   }
  247 | }
  248 | 
  249 | /**
  250 |  * e2e C1 check 4 for one region or component root. Exported as a seam for the runner's probes (F3/6).
  251 |  *
  252 |  * A component root whose nearest clipping ancestor (below body) has computed `overflow-x: auto` or `scroll` sits in a
  253 |  * frame built to scroll sideways (the kit's k-data-table at 390): that frame alone is scrolled, just enough to bring
  254 |  * the component into view (no generic scroll-into-view, which would also move an `overflow-x: hidden` box), and the
  255 |  * frame stays where it was scrolled. The frame must lie inside the viewport width, and the component inside both the
  256 |  * frame's box and the viewport width. A component whose nearest clipping ancestor is `hidden` or `clip` cannot be
  257 |  * reached by scrolling and is checked against the viewport alone, as is every region root.
  258 |  */
  259 | export async function expectVisibleInside(locator: ReturnType<Page['locator']>, what: string, viewportWidth: number,
  260 |   kind: 'component' | 'region' = 'component') {
  261 |   await expect(locator, `${what} is visible`).toBeVisible();
  262 |   const frame = kind === 'region' ? null : await locator.evaluate((el) => {
  263 |     for (let node = el.parentElement; node && node !== document.body && node !== document.documentElement; node = node.parentElement) {
  264 |       const overflowX = getComputedStyle(node).overflowX;
  265 |       if (overflowX === 'visible') continue;
  266 |       if (overflowX !== 'auto' && overflowX !== 'scroll') return null;
  267 |       const outer = node.getBoundingClientRect();
  268 |       const left = outer.left + node.clientLeft;
  269 |       const right = left + node.clientWidth;
  270 |       const box = el.getBoundingClientRect();
  271 |       const delta = box.left < left ? box.left - left : box.right > right ? Math.min(box.right - right, box.left - left) : 0;
  272 |       if (delta !== 0) node.scrollBy({ left: delta, behavior: 'instant' });
  273 |       const after = node.getBoundingClientRect();
  274 |       return { x: after.left, width: after.width };
  275 |     }
  276 |     return null;
  277 |   });
  278 |   const box = await locator.boundingBox();
  279 |   expect(box, `${what} has a box`).not.toBeNull();
  280 |   if (!box) return;
  281 |   expect(box.width, `${what} is at least 1 px wide`).toBeGreaterThanOrEqual(1);
  282 |   expect(box.height, `${what} is at least 1 px high`).toBeGreaterThanOrEqual(1);
  283 |   if (frame) {
  284 |     expect(frame.x, `${what}'s scrolling frame starts inside the viewport`).toBeGreaterThanOrEqual(-0.5);
  285 |     expect(frame.x + frame.width, `${what}'s scrolling frame ends inside the viewport width`).toBeLessThanOrEqual(viewportWidth + 0.5);
  286 |     expect(box.x, `${what} starts inside its scrolling frame`).toBeGreaterThanOrEqual(frame.x - 0.5);
  287 |     expect(box.x + box.width, `${what} ends inside its scrolling frame`).toBeLessThanOrEqual(frame.x + frame.width + 0.5);
  288 |   }
  289 |   expect(box.x, `${what} starts inside the viewport`).toBeGreaterThanOrEqual(-0.5);
  290 |   expect(box.x + box.width, `${what} ends inside the viewport width`).toBeLessThanOrEqual(viewportWidth + 0.5);
  291 | }
  292 | 
  293 | /**
  294 |  * Whether `shoot` takes a screen's shot under `E2E_SHOTS` (comma-separated screen ids). Unset (CI on main): every
  295 |  * screen. Set: only the screens it names, so set but empty or whitespace names none (testing C10, F3/3). With no
  296 |  * second argument it reads the environment; a second argument of `undefined` means unset (not a default parameter,
  297 |  * which would read the environment for an explicit `undefined` too).
  298 |  */
  299 | export function shotWanted(screenId: string, ...given: [shots?: string | undefined]): boolean {
  300 |   const shots = given.length > 0 ? given[0] : process.env['E2E_SHOTS'];
  301 |   if (shots === undefined) return true;
  302 |   return shots.split(',').map((s) => s.trim()).filter((s) => s !== '').includes(screenId);
  303 | }
  304 | 
  305 | /**
  306 |  * e2e C1, pixel baselines: the last call of a parity test. Only screens named in `E2E_SHOTS` (comma-separated) are
  307 |  * shot when it is set (none when it is set but empty); with it unset (CI on main) every screen is.
  308 |  */
  309 | export async function shoot(page: Page, screenId: string, state: string, width: number) {
  310 |   if (!shotWanted(screenId)) return;
> 311 |   await expect(page).toHaveScreenshot(`${screenId}-${state}-${width}.png`, { fullPage: true, animations: 'disabled', maxDiffPixelRatio: 0.001 });
      |                      ^ Error: expect(page).toHaveScreenshot(expected) failed
  312 | }
  313 | 
```