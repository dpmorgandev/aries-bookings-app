# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity/admin-resource.spec.ts >> admin-resource · success · 1440
- Location: support/suite.ts:19:7

# Error details

```
Error: expect(page).toHaveScreenshot(expected) failed

  Expected an image 1440px by 2159px, received 1440px by 2357px. 281977 pixels (ratio 0.09 of all image pixels) are different.

  Snapshot: admin-resource-success-1440.png

Call log:
  - Expect "toHaveScreenshot(admin-resource-success-1440.png)" with timeout 5000ms
    - verifying given screenshot expectation
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - Expected an image 1440px by 2159px, received 1440px by 2357px. 281977 pixels (ratio 0.09 of all image pixels) are different.
  - waiting 100ms before taking screenshot
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - captured a stable screenshot
  - Expected an image 1440px by 2159px, received 1440px by 2357px. 281977 pixels (ratio 0.09 of all image pixels) are different.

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
        - heading "Hampstead" [level=1] [ref=e42]
        - paragraph [ref=e43]: Room · London office · 4 seats · Times are UK time.
      - region "Details" [ref=e44]:
        - heading "Details" [level=2] [ref=e45]
        - generic [ref=e46]:
          - generic [ref=e47]: Retired
          - paragraph [ref=e52]: New bookings are refused; past bookings stay in the history.
        - generic [ref=e53]:
          - generic [ref=e54]:
            - generic [ref=e55]:
              - generic [ref=e56]: Name
              - textbox "Name" [ref=e57]: Hampstead
            - generic [ref=e58]:
              - generic [ref=e59]: Location
              - textbox "Location" [ref=e60]: London office
            - generic [ref=e61]:
              - generic [ref=e62]: Description
              - textbox "Description" [ref=e63]: L3, 4 seats
          - generic [ref=e64]:
            - generic [ref=e65]:
              - generic [ref=e66]: Seats
              - spinbutton "Seats" [ref=e67]: "4"
              - paragraph [ref=e68]: Members can book for up to 4 people
            - group "Features" [ref=e69]:
              - paragraph [ref=e70]: Features
              - generic [ref=e71]:
                - generic [ref=e72] [cursor=pointer]:
                  - checkbox "Screen" [checked] [ref=e74]
                  - generic [ref=e75]: Screen
                - generic [ref=e76] [cursor=pointer]:
                  - checkbox "Video conference" [ref=e78]
                  - generic [ref=e79]: Video conference
                - generic [ref=e80] [cursor=pointer]:
                  - checkbox "Whiteboard" [ref=e82]
                  - generic [ref=e83]: Whiteboard
          - button "Save resource" [ref=e85] [cursor=pointer]
      - region "Rules" [ref=e87]:
        - heading "Rules" [level=2] [ref=e88]
        - generic [ref=e89]:
          - generic [ref=e91]:
            - generic [ref=e92]: Rules for
            - combobox "Rules for" [ref=e94] [cursor=pointer]:
              - option "Hampstead only" [selected]
              - option "Every room"
            - paragraph [ref=e95]: A value set here overrides the room default for Hampstead alone.
          - generic [ref=e96]:
            - generic [ref=e97]:
              - generic [ref=e98]: Max duration (h)
              - spinbutton "Max duration (h)" [ref=e99]: "4"
              - paragraph [ref=e100]:
                - text: Room default
                - generic [ref=e101]: CON-1
            - generic [ref=e102]:
              - generic [ref=e103]: Book at least (h ahead)
              - spinbutton "Book at least (h ahead)" [ref=e104]
              - paragraph [ref=e105]:
                - text: None set
                - generic [ref=e106]: CON-2
            - generic [ref=e107]:
              - generic [ref=e108]: Book up to (days ahead)
              - spinbutton "Book up to (days ahead)" [ref=e109]: "60"
              - paragraph [ref=e110]:
                - text: Room default
                - generic [ref=e111]: CON-3
          - group "Open days" [ref=e112]:
            - paragraph [ref=e113]: Open days
            - generic [ref=e114]:
              - generic [ref=e115] [cursor=pointer]:
                - checkbox "Mon" [checked] [ref=e117]
                - generic [ref=e118]: Mon
              - generic [ref=e119] [cursor=pointer]:
                - checkbox "Tue" [checked] [ref=e121]
                - generic [ref=e122]: Tue
              - generic [ref=e123] [cursor=pointer]:
                - checkbox "Wed" [checked] [ref=e125]
                - generic [ref=e126]: Wed
              - generic [ref=e127] [cursor=pointer]:
                - checkbox "Thu" [checked] [ref=e129]
                - generic [ref=e130]: Thu
              - generic [ref=e131] [cursor=pointer]:
                - checkbox "Fri" [checked] [ref=e133]
                - generic [ref=e134]: Fri
              - generic [ref=e135] [cursor=pointer]:
                - checkbox "Sat" [ref=e137]
                - generic [ref=e138]: Sat
              - generic [ref=e139] [cursor=pointer]:
                - checkbox "Sun" [ref=e141]
                - generic [ref=e142]: Sun
            - paragraph [ref=e143]:
              - text: Room default
              - generic [ref=e144]: CON-4
          - generic [ref=e145]:
            - generic [ref=e146]:
              - generic [ref=e147]: Opens
              - combobox "Opens" [ref=e149]: 08:00
              - paragraph [ref=e150]:
                - text: Room default
                - generic [ref=e151]: CON-4
            - generic [ref=e152]:
              - generic [ref=e153]: Closes
              - combobox "Closes" [ref=e155]: 19:00
              - paragraph [ref=e156]:
                - text: Room default
                - generic [ref=e157]: CON-4
            - generic [ref=e158]:
              - generic [ref=e159]: Who may book
              - combobox "Who may book" [ref=e161] [cursor=pointer]:
                - option "Everyone" [selected]
                - option "Drivers only"
                - option "Admins only"
              - paragraph [ref=e162]:
                - text: None set
                - generic [ref=e163]: CON-6
          - generic [ref=e164]:
            - generic [ref=e165]:
              - generic [ref=e166]: Gap after each booking (min)
              - spinbutton "Gap after each booking (min)" [ref=e167]
              - paragraph [ref=e168]:
                - text: None set
                - generic [ref=e169]: CON-7
            - generic [ref=e170]:
              - generic [ref=e171]: Future bookings per person
              - spinbutton "Future bookings per person" [ref=e172]
              - paragraph [ref=e173]:
                - text: None set
                - generic [ref=e174]: CON-8
            - generic [ref=e175]:
              - paragraph [ref=e176]: Approval
              - generic [ref=e177] [cursor=pointer]:
                - checkbox "Needs an admin’s approval" [ref=e179]
                - generic [ref=e180]: Needs an admin’s approval
              - paragraph [ref=e181]:
                - text: None set
                - generic [ref=e182]: CON-9
          - paragraph [ref=e183]: "Members see, for Hampstead: Max 4 h · Catering: order 24 h ahead · Book up to 60 days ahead · Mon–Fri 08:00–19:00 · Up to 4 people"
          - button "Save the rules" [ref=e185] [cursor=pointer]
      - region "Retire Hampstead" [ref=e186]:
        - heading "Retire Hampstead" [level=2] [ref=e187]
        - status [ref=e188]:
          - paragraph [ref=e193]:
            - strong [ref=e194]: Retired
            - text: Hampstead. New bookings are refused; its history stays.
          - link "See every change to Hampstead" [ref=e195] [cursor=pointer]:
            - /url: /activity?entityId=00000000-0000-4000-8000-200000000004
        - region "2 future bookings affected" [ref=e196]:
          - heading "2 future bookings affected" [level=3] [ref=e197]
          - paragraph [ref=e198]: They are still booked. Cancel each one from its booking.
          - table [ref=e199]:
            - rowgroup [ref=e200]:
              - row [ref=e201]:
                - columnheader "Date" [ref=e202]
                - columnheader "Time" [ref=e203]
                - columnheader "Resource · people / seats" [ref=e204]
                - columnheader "Booked for" [ref=e205]
                - columnheader "Booking" [ref=e206]
            - rowgroup [ref=e207]:
              - row [ref=e208]:
                - cell "25/11/2026" [ref=e209]
                - cell "09:00–10:00" [ref=e210]
                - rowheader "Hampstead 2 / 4" [ref=e211]:
                  - text: Hampstead
                  - generic [ref=e212]:
                    - generic [ref=e213]: "2"
                    - generic [ref=e214]: / 4
                - cell "Sam Okafor" [ref=e215]
                - cell "1:1" [ref=e216]
              - row [ref=e218]:
                - cell "27/11/2026" [ref=e219]
                - cell "14:00–15:00" [ref=e220]
                - rowheader "Hampstead 3 / 4" [ref=e221]:
                  - text: Hampstead
                  - generic [ref=e222]:
                    - generic [ref=e223]: "3"
                    - generic [ref=e224]: / 4
                - cell "Tom Hughes" [ref=e225]
                - cell "Sprint planning" [ref=e226]
      - region "Block Hampstead for maintenance" [ref=e228]:
        - heading "Block Hampstead for maintenance" [level=2] [ref=e229]
        - generic [ref=e230]:
          - paragraph [ref=e231]: Bookings the block clashes with are listed first. Nothing is cancelled until you confirm; then they are cancelled with your reason.
          - generic [ref=e233]:
            - generic [ref=e234]:
              - generic [ref=e235]: From date
              - generic [ref=e236]:
                - textbox "From date" [ref=e237]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e238] [cursor=pointer]
            - generic [ref=e242]:
              - generic [ref=e243]: From time
              - combobox "From time" [ref=e245]
            - generic [ref=e246]:
              - generic [ref=e247]: To date
              - generic [ref=e248]:
                - textbox "To date" [ref=e249]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e250] [cursor=pointer]
            - generic [ref=e254]:
              - generic [ref=e255]: To time
              - combobox "To time" [ref=e257]
          - generic [ref=e259]:
            - generic [ref=e260]: Reason (required)
            - textbox "Reason (required)" [ref=e261]
          - button "Block Hampstead" [ref=e263] [cursor=pointer]
      - generic [ref=e264]:
        - region "Use 26/10/2026–22/11/2026" [ref=e265]:
          - heading "Use 26/10/2026–22/11/2026" [level=2] [ref=e266]
          - generic [ref=e268]:
            - generic [ref=e269]:
              - generic [ref=e270]: Hampstead · booked
              - generic [ref=e271]: 7%
            - meter "Hampstead · booked" [ref=e272]: 16 of 220 h
            - paragraph [ref=e273]:
              - generic [ref=e274]: 16 of 220 open hours · 70% of seats used · 16 bookings
        - link "See every change to Hampstead in Activity" [ref=e276] [cursor=pointer]:
          - /url: /activity?entityId=00000000-0000-4000-8000-200000000004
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