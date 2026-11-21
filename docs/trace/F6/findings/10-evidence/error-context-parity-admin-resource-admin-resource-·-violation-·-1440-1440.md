# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity/admin-resource.spec.ts >> admin-resource · violation · 1440
- Location: support/suite.ts:19:7

# Error details

```
Error: expect(page).toHaveScreenshot(expected) failed

  Expected an image 1440px by 1933px, received 1440px by 2131px. 281563 pixels (ratio 0.10 of all image pixels) are different.

  Snapshot: admin-resource-violation-1440.png

Call log:
  - Expect "toHaveScreenshot(admin-resource-violation-1440.png)" with timeout 5000ms
    - verifying given screenshot expectation
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - Expected an image 1440px by 1933px, received 1440px by 2131px. 281563 pixels (ratio 0.10 of all image pixels) are different.
  - waiting 100ms before taking screenshot
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - captured a stable screenshot
  - Expected an image 1440px by 1933px, received 1440px by 2131px. 281563 pixels (ratio 0.10 of all image pixels) are different.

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
        - link "Back to resources" [ref=e36] [cursor=pointer]:
          - /url: /admin/resources
        - heading "Board Room" [level=1] [ref=e42]
        - paragraph [ref=e43]: Room · London office · 12 seats · Times are UK time.
      - region "Details" [ref=e44]:
        - heading "Details" [level=2] [ref=e45]
        - alert [active] [ref=e46]:
          - heading "2 fields to fix" [level=4] [ref=e47]
          - list [ref=e52]:
            - listitem [ref=e53]:
              - link "The name is empty. Enter a name for this resource." [ref=e54] [cursor=pointer]:
                - /url: "#rs-name"
            - listitem [ref=e55]:
              - link "Seats is empty. Enter a whole number of seats, 1 or more." [ref=e56] [cursor=pointer]:
                - /url: "#rs-seats"
        - generic [ref=e57]:
          - generic [ref=e58]:
            - generic [ref=e59]:
              - generic [ref=e60]: Name
              - textbox "Name" [invalid] [ref=e61]
              - paragraph [ref=e62]: The name is empty. Enter a name for this resource.
            - generic [ref=e66]:
              - generic [ref=e67]: Location
              - textbox "Location" [ref=e68]: London office
            - generic [ref=e69]:
              - generic [ref=e70]: Description
              - textbox "Description" [ref=e71]: L5, 12 seats
          - generic [ref=e72]:
            - generic [ref=e73]:
              - generic [ref=e74]: Seats
              - spinbutton "Seats" [invalid] [ref=e75]
              - paragraph [ref=e76]: Members can book for up to 12 people
              - paragraph [ref=e77]: Seats is empty. Enter a whole number of seats, 1 or more.
            - group "Features" [ref=e81]:
              - paragraph [ref=e82]: Features
              - generic [ref=e83]:
                - generic [ref=e84] [cursor=pointer]:
                  - checkbox "Screen" [checked] [ref=e86]
                  - generic [ref=e87]: Screen
                - generic [ref=e88] [cursor=pointer]:
                  - checkbox "Video conference" [checked] [ref=e90]
                  - generic [ref=e91]: Video conference
                - generic [ref=e92] [cursor=pointer]:
                  - checkbox "Whiteboard" [checked] [ref=e94]
                  - generic [ref=e95]: Whiteboard
          - generic [ref=e96]:
            - button "Save resource" [ref=e97] [cursor=pointer]
            - button "Retire Board Room" [ref=e98] [cursor=pointer]
      - region "Rules" [ref=e100]:
        - heading "Rules" [level=2] [ref=e101]
        - generic [ref=e102]:
          - generic [ref=e104]:
            - generic [ref=e105]: Rules for
            - combobox "Rules for" [ref=e107] [cursor=pointer]:
              - option "Board Room only" [selected]
              - option "Every room"
            - paragraph [ref=e108]: A value set here overrides the room default for Board Room alone.
          - generic [ref=e109]:
            - generic [ref=e110]:
              - generic [ref=e111]: Max duration (h)
              - spinbutton "Max duration (h)" [ref=e112]: "4"
              - paragraph [ref=e113]:
                - text: Room default
                - generic [ref=e114]: CON-1
            - generic [ref=e115]:
              - generic [ref=e116]: Book at least (h ahead)
              - spinbutton "Book at least (h ahead)" [ref=e117]
              - paragraph [ref=e118]:
                - text: None set
                - generic [ref=e119]: CON-2
            - generic [ref=e120]:
              - generic [ref=e121]: Book up to (days ahead)
              - spinbutton "Book up to (days ahead)" [ref=e122]: "60"
              - paragraph [ref=e123]:
                - text: Room default
                - generic [ref=e124]: CON-3
          - group "Open days" [ref=e125]:
            - paragraph [ref=e126]: Open days
            - generic [ref=e127]:
              - generic [ref=e128] [cursor=pointer]:
                - checkbox "Mon" [checked] [ref=e130]
                - generic [ref=e131]: Mon
              - generic [ref=e132] [cursor=pointer]:
                - checkbox "Tue" [checked] [ref=e134]
                - generic [ref=e135]: Tue
              - generic [ref=e136] [cursor=pointer]:
                - checkbox "Wed" [checked] [ref=e138]
                - generic [ref=e139]: Wed
              - generic [ref=e140] [cursor=pointer]:
                - checkbox "Thu" [checked] [ref=e142]
                - generic [ref=e143]: Thu
              - generic [ref=e144] [cursor=pointer]:
                - checkbox "Fri" [checked] [ref=e146]
                - generic [ref=e147]: Fri
              - generic [ref=e148] [cursor=pointer]:
                - checkbox "Sat" [ref=e150]
                - generic [ref=e151]: Sat
              - generic [ref=e152] [cursor=pointer]:
                - checkbox "Sun" [ref=e154]
                - generic [ref=e155]: Sun
            - paragraph [ref=e156]:
              - text: Room default
              - generic [ref=e157]: CON-4
          - generic [ref=e158]:
            - generic [ref=e159]:
              - generic [ref=e160]: Opens
              - combobox "Opens" [ref=e162]: 08:00
              - paragraph [ref=e163]:
                - text: Room default
                - generic [ref=e164]: CON-4
            - generic [ref=e165]:
              - generic [ref=e166]: Closes
              - combobox "Closes" [ref=e168]: 19:00
              - paragraph [ref=e169]:
                - text: Room default
                - generic [ref=e170]: CON-4
            - generic [ref=e171]:
              - generic [ref=e172]: Who may book
              - combobox "Who may book" [ref=e174] [cursor=pointer]:
                - option "Everyone" [selected]
                - option "Drivers only"
                - option "Admins only"
              - paragraph [ref=e175]:
                - text: None set
                - generic [ref=e176]: CON-6
          - generic [ref=e177]:
            - generic [ref=e178]:
              - generic [ref=e179]: Gap after each booking (min)
              - spinbutton "Gap after each booking (min)" [ref=e180]
              - paragraph [ref=e181]:
                - text: None set
                - generic [ref=e182]: CON-7
            - generic [ref=e183]:
              - generic [ref=e184]: Future bookings per person
              - spinbutton "Future bookings per person" [ref=e185]
              - paragraph [ref=e186]:
                - text: None set
                - generic [ref=e187]: CON-8
            - generic [ref=e188]:
              - paragraph [ref=e189]: Approval
              - generic [ref=e190] [cursor=pointer]:
                - checkbox "Needs an admin’s approval" [checked] [ref=e192]
                - generic [ref=e193]: Needs an admin’s approval
              - paragraph [ref=e194]:
                - text: Set for Board Room
                - generic [ref=e195]: CON-9
          - paragraph [ref=e196]: "Members see, for Board Room: Max 4 h · Catering: order 24 h ahead · Book up to 60 days ahead · Mon–Fri 08:00–19:00 · Up to 12 people · Needs an admin’s approval"
          - button "Save the rules" [ref=e198] [cursor=pointer]
      - region "Block Board Room for maintenance" [ref=e199]:
        - heading "Block Board Room for maintenance" [level=2] [ref=e200]
        - generic [ref=e201]:
          - paragraph [ref=e202]: Bookings the block clashes with are listed first. Nothing is cancelled until you confirm; then they are cancelled with your reason.
          - generic [ref=e204]:
            - generic [ref=e205]:
              - generic [ref=e206]: From date
              - generic [ref=e207]:
                - textbox "From date" [ref=e208]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e209] [cursor=pointer]
            - generic [ref=e213]:
              - generic [ref=e214]: From time
              - combobox "From time" [ref=e216]
            - generic [ref=e217]:
              - generic [ref=e218]: To date
              - generic [ref=e219]:
                - textbox "To date" [ref=e220]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e221] [cursor=pointer]
            - generic [ref=e225]:
              - generic [ref=e226]: To time
              - combobox "To time" [ref=e228]
          - generic [ref=e230]:
            - generic [ref=e231]: Reason (required)
            - textbox "Reason (required)" [ref=e232]
          - button "Block Board Room" [ref=e234] [cursor=pointer]
      - generic [ref=e235]:
        - region "Use 26/10/2026–22/11/2026" [ref=e236]:
          - heading "Use 26/10/2026–22/11/2026" [level=2] [ref=e237]
          - generic [ref=e239]:
            - generic [ref=e240]:
              - generic [ref=e241]: Board Room · booked
              - generic [ref=e242]: 56%
            - meter "Board Room · booked" [ref=e243]: 122.5 of 220 h
            - paragraph [ref=e244]:
              - generic [ref=e245]: 122.5 of 220 open hours · 27% of seats used · 63 bookings
        - link "See every change to Board Room in Activity" [ref=e247] [cursor=pointer]:
          - /url: /activity?entityId=00000000-0000-4000-8000-200000000001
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