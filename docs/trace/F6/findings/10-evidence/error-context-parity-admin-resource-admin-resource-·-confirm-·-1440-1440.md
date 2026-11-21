# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity/admin-resource.spec.ts >> admin-resource · confirm · 1440
- Location: support/suite.ts:19:7

# Error details

```
Error: expect(page).toHaveScreenshot(expected) failed

  Expected an image 1440px by 2363px, received 1440px by 2560px. 280431 pixels (ratio 0.08 of all image pixels) are different.

  Snapshot: admin-resource-confirm-1440.png

Call log:
  - Expect "toHaveScreenshot(admin-resource-confirm-1440.png)" with timeout 5000ms
    - verifying given screenshot expectation
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - Expected an image 1440px by 2363px, received 1440px by 2560px. 280431 pixels (ratio 0.08 of all image pixels) are different.
  - waiting 100ms before taking screenshot
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - captured a stable screenshot
  - Expected an image 1440px by 2363px, received 1440px by 2560px. 280431 pixels (ratio 0.08 of all image pixels) are different.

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
          - generic [ref=e47]:
            - generic [ref=e48]:
              - generic [ref=e49]: Name
              - textbox "Name" [ref=e50]: Hampstead
            - generic [ref=e51]:
              - generic [ref=e52]: Location
              - textbox "Location" [ref=e53]: London office
            - generic [ref=e54]:
              - generic [ref=e55]: Description
              - textbox "Description" [ref=e56]: L3, 4 seats
          - generic [ref=e57]:
            - generic [ref=e58]:
              - generic [ref=e59]: Seats
              - spinbutton "Seats" [ref=e60]: "4"
              - paragraph [ref=e61]: Members can book for up to 4 people
            - group "Features" [ref=e62]:
              - paragraph [ref=e63]: Features
              - generic [ref=e64]:
                - generic [ref=e65] [cursor=pointer]:
                  - checkbox "Screen" [checked] [ref=e67]
                  - generic [ref=e68]: Screen
                - generic [ref=e69] [cursor=pointer]:
                  - checkbox "Video conference" [ref=e71]
                  - generic [ref=e72]: Video conference
                - generic [ref=e73] [cursor=pointer]:
                  - checkbox "Whiteboard" [ref=e75]
                  - generic [ref=e76]: Whiteboard
          - generic [ref=e77]:
            - button "Save resource" [ref=e78] [cursor=pointer]
            - button "Retire Hampstead" [disabled] [ref=e79]
      - region "Rules" [ref=e81]:
        - heading "Rules" [level=2] [ref=e82]
        - generic [ref=e83]:
          - generic [ref=e85]:
            - generic [ref=e86]: Rules for
            - combobox "Rules for" [ref=e88] [cursor=pointer]:
              - option "Hampstead only" [selected]
              - option "Every room"
            - paragraph [ref=e89]: A value set here overrides the room default for Hampstead alone.
          - generic [ref=e90]:
            - generic [ref=e91]:
              - generic [ref=e92]: Max duration (h)
              - spinbutton "Max duration (h)" [ref=e93]: "4"
              - paragraph [ref=e94]:
                - text: Room default
                - generic [ref=e95]: CON-1
            - generic [ref=e96]:
              - generic [ref=e97]: Book at least (h ahead)
              - spinbutton "Book at least (h ahead)" [ref=e98]
              - paragraph [ref=e99]:
                - text: None set
                - generic [ref=e100]: CON-2
            - generic [ref=e101]:
              - generic [ref=e102]: Book up to (days ahead)
              - spinbutton "Book up to (days ahead)" [ref=e103]: "60"
              - paragraph [ref=e104]:
                - text: Room default
                - generic [ref=e105]: CON-3
          - group "Open days" [ref=e106]:
            - paragraph [ref=e107]: Open days
            - generic [ref=e108]:
              - generic [ref=e109] [cursor=pointer]:
                - checkbox "Mon" [checked] [ref=e111]
                - generic [ref=e112]: Mon
              - generic [ref=e113] [cursor=pointer]:
                - checkbox "Tue" [checked] [ref=e115]
                - generic [ref=e116]: Tue
              - generic [ref=e117] [cursor=pointer]:
                - checkbox "Wed" [checked] [ref=e119]
                - generic [ref=e120]: Wed
              - generic [ref=e121] [cursor=pointer]:
                - checkbox "Thu" [checked] [ref=e123]
                - generic [ref=e124]: Thu
              - generic [ref=e125] [cursor=pointer]:
                - checkbox "Fri" [checked] [ref=e127]
                - generic [ref=e128]: Fri
              - generic [ref=e129] [cursor=pointer]:
                - checkbox "Sat" [ref=e131]
                - generic [ref=e132]: Sat
              - generic [ref=e133] [cursor=pointer]:
                - checkbox "Sun" [ref=e135]
                - generic [ref=e136]: Sun
            - paragraph [ref=e137]:
              - text: Room default
              - generic [ref=e138]: CON-4
          - generic [ref=e139]:
            - generic [ref=e140]:
              - generic [ref=e141]: Opens
              - combobox "Opens" [ref=e143]: 08:00
              - paragraph [ref=e144]:
                - text: Room default
                - generic [ref=e145]: CON-4
            - generic [ref=e146]:
              - generic [ref=e147]: Closes
              - combobox "Closes" [ref=e149]: 19:00
              - paragraph [ref=e150]:
                - text: Room default
                - generic [ref=e151]: CON-4
            - generic [ref=e152]:
              - generic [ref=e153]: Who may book
              - combobox "Who may book" [ref=e155] [cursor=pointer]:
                - option "Everyone" [selected]
                - option "Drivers only"
                - option "Admins only"
              - paragraph [ref=e156]:
                - text: None set
                - generic [ref=e157]: CON-6
          - generic [ref=e158]:
            - generic [ref=e159]:
              - generic [ref=e160]: Gap after each booking (min)
              - spinbutton "Gap after each booking (min)" [ref=e161]
              - paragraph [ref=e162]:
                - text: None set
                - generic [ref=e163]: CON-7
            - generic [ref=e164]:
              - generic [ref=e165]: Future bookings per person
              - spinbutton "Future bookings per person" [ref=e166]
              - paragraph [ref=e167]:
                - text: None set
                - generic [ref=e168]: CON-8
            - generic [ref=e169]:
              - paragraph [ref=e170]: Approval
              - generic [ref=e171] [cursor=pointer]:
                - checkbox "Needs an admin’s approval" [ref=e173]
                - generic [ref=e174]: Needs an admin’s approval
              - paragraph [ref=e175]:
                - text: None set
                - generic [ref=e176]: CON-9
          - paragraph [ref=e177]: "Members see, for Hampstead: Max 4 h · Catering: order 24 h ahead · Book up to 60 days ahead · Mon–Fri 08:00–19:00 · Up to 4 people"
          - button "Save the rules" [ref=e179] [cursor=pointer]
      - region "Retire Hampstead" [ref=e180]:
        - heading "Retire Hampstead" [level=2] [ref=e181]
        - region "2 future bookings on Hampstead" [ref=e182]:
          - heading "2 future bookings on Hampstead" [level=3] [ref=e183]
          - paragraph [ref=e184]: Retiring Hampstead affects these. They stay booked until you cancel them.
          - table [ref=e185]:
            - rowgroup [ref=e186]:
              - row [ref=e187]:
                - columnheader "Date" [ref=e188]
                - columnheader "Time" [ref=e189]
                - columnheader "Resource · people / seats" [ref=e190]
                - columnheader "Booked for" [ref=e191]
                - columnheader "Booking" [ref=e192]
            - rowgroup [ref=e193]:
              - row [ref=e194]:
                - cell "25/11/2026" [ref=e195]
                - cell "09:00–10:00" [ref=e196]
                - rowheader "Hampstead 2 / 4" [ref=e197]:
                  - text: Hampstead
                  - generic [ref=e198]:
                    - generic [ref=e199]: "2"
                    - generic [ref=e200]: / 4
                - cell "Sam Okafor" [ref=e201]
                - cell "1:1" [ref=e202]
              - row [ref=e204]:
                - cell "27/11/2026" [ref=e205]
                - cell "14:00–15:00" [ref=e206]
                - rowheader "Hampstead 3 / 4" [ref=e207]:
                  - text: Hampstead
                  - generic [ref=e208]:
                    - generic [ref=e209]: "3"
                    - generic [ref=e210]: / 4
                - cell "Tom Hughes" [ref=e211]
                - cell "Sprint planning" [ref=e212]
        - dialog "Retire Hampstead?" [ref=e214]:
          - heading "Retire Hampstead?" [level=2] [ref=e215]
          - paragraph [ref=e216]: New bookings on Hampstead are refused; its history stays. Its 2 future bookings stay booked until you cancel them.
          - generic [ref=e217]:
            - generic [ref=e218]: Reason (required)
            - textbox "Reason (required)" [active] [ref=e219]: Floor L3 closing for refurbishment
            - paragraph [ref=e220]: The activity log shows this reason.
          - generic [ref=e221]:
            - button "Retire Hampstead" [ref=e222] [cursor=pointer]
            - button "Keep Hampstead" [ref=e223] [cursor=pointer]
      - region "Block Hampstead for maintenance" [ref=e224]:
        - heading "Block Hampstead for maintenance" [level=2] [ref=e225]
        - generic [ref=e226]:
          - paragraph [ref=e227]: Bookings the block clashes with are listed first. Nothing is cancelled until you confirm; then they are cancelled with your reason.
          - generic [ref=e229]:
            - generic [ref=e230]:
              - generic [ref=e231]: From date
              - generic [ref=e232]:
                - textbox "From date" [ref=e233]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e234] [cursor=pointer]
            - generic [ref=e238]:
              - generic [ref=e239]: From time
              - combobox "From time" [ref=e241]
            - generic [ref=e242]:
              - generic [ref=e243]: To date
              - generic [ref=e244]:
                - textbox "To date" [ref=e245]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e246] [cursor=pointer]
            - generic [ref=e250]:
              - generic [ref=e251]: To time
              - combobox "To time" [ref=e253]
          - generic [ref=e255]:
            - generic [ref=e256]: Reason (required)
            - textbox "Reason (required)" [ref=e257]
          - button "Block Hampstead" [ref=e259] [cursor=pointer]
      - generic [ref=e260]:
        - region "Use 26/10/2026–22/11/2026" [ref=e261]:
          - heading "Use 26/10/2026–22/11/2026" [level=2] [ref=e262]
          - generic [ref=e264]:
            - generic [ref=e265]:
              - generic [ref=e266]: Hampstead · booked
              - generic [ref=e267]: 7%
            - meter "Hampstead · booked" [ref=e268]: 16 of 220 h
            - paragraph [ref=e269]:
              - generic [ref=e270]: 16 of 220 open hours · 70% of seats used · 16 bookings
        - link "See every change to Hampstead in Activity" [ref=e272] [cursor=pointer]:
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