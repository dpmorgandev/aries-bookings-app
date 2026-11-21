# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity/admin-resource.spec.ts >> admin-resource · preview · 1440
- Location: support/suite.ts:19:7

# Error details

```
Error: expect(page).toHaveScreenshot(expected) failed

  Expected an image 1440px by 2743px, received 1440px by 2941px. 281563 pixels (ratio 0.07 of all image pixels) are different.

  Snapshot: admin-resource-preview-1440.png

Call log:
  - Expect "toHaveScreenshot(admin-resource-preview-1440.png)" with timeout 5000ms
    - verifying given screenshot expectation
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - Expected an image 1440px by 2743px, received 1440px by 2941px. 281563 pixels (ratio 0.07 of all image pixels) are different.
  - waiting 100ms before taking screenshot
  - taking page screenshot
    - disabled all CSS animations
  - waiting for fonts to load...
  - fonts loaded
  - captured a stable screenshot
  - Expected an image 1440px by 2743px, received 1440px by 2941px. 281563 pixels (ratio 0.07 of all image pixels) are different.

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
        - generic [ref=e46]:
          - generic [ref=e47]:
            - generic [ref=e48]:
              - generic [ref=e49]: Name
              - textbox "Name" [ref=e50]: Board Room
            - generic [ref=e51]:
              - generic [ref=e52]: Location
              - textbox "Location" [ref=e53]: London office
            - generic [ref=e54]:
              - generic [ref=e55]: Description
              - textbox "Description" [ref=e56]: L5, 12 seats
          - generic [ref=e57]:
            - generic [ref=e58]:
              - generic [ref=e59]: Seats
              - spinbutton "Seats" [ref=e60]: "12"
              - paragraph [ref=e61]: Members can book for up to 12 people
            - group "Features" [ref=e62]:
              - paragraph [ref=e63]: Features
              - generic [ref=e64]:
                - generic [ref=e65] [cursor=pointer]:
                  - checkbox "Screen" [checked] [ref=e67]
                  - generic [ref=e68]: Screen
                - generic [ref=e69] [cursor=pointer]:
                  - checkbox "Video conference" [checked] [ref=e71]
                  - generic [ref=e72]: Video conference
                - generic [ref=e73] [cursor=pointer]:
                  - checkbox "Whiteboard" [checked] [ref=e75]
                  - generic [ref=e76]: Whiteboard
          - generic [ref=e77]:
            - button "Save resource" [ref=e78] [cursor=pointer]
            - button "Retire Board Room" [disabled] [ref=e79]
      - generic [ref=e80]:
        - region "Rules" [ref=e81]:
          - heading "Rules" [level=2] [ref=e82]
          - generic [ref=e83]:
            - generic [ref=e85]:
              - generic [ref=e86]: Rules for
              - combobox "Rules for" [disabled] [ref=e88]:
                - option "Board Room only"
                - option "Every room" [selected]
              - paragraph [ref=e89]: A change here applies to every room without its own value.
            - generic [ref=e90]:
              - generic [ref=e91]:
                - generic [ref=e92]: Max duration (h)
                - spinbutton "Max duration (h)" [ref=e93]: "2"
                - paragraph [ref=e94]:
                  - text: Was 4 h, the room default
                  - generic [ref=e95]: CON-1
              - generic [ref=e96]:
                - generic [ref=e97]: Book at least (h ahead)
                - spinbutton "Book at least (h ahead)" [ref=e98]
                - paragraph [ref=e99]:
                  - text: None set for rooms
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
                  - text: None set for rooms
                  - generic [ref=e157]: CON-6
            - generic [ref=e158]:
              - generic [ref=e159]:
                - generic [ref=e160]: Gap after each booking (min)
                - spinbutton "Gap after each booking (min)" [ref=e161]
                - paragraph [ref=e162]:
                  - text: None set for rooms
                  - generic [ref=e163]: CON-7
              - generic [ref=e164]:
                - generic [ref=e165]: Future bookings per person
                - spinbutton "Future bookings per person" [ref=e166]
                - paragraph [ref=e167]:
                  - text: None set for rooms
                  - generic [ref=e168]: CON-8
              - generic [ref=e169]:
                - paragraph [ref=e170]: Approval
                - generic [ref=e171] [cursor=pointer]:
                  - checkbox "Needs an admin’s approval" [ref=e173]
                  - generic [ref=e174]: Needs an admin’s approval
                - paragraph [ref=e175]:
                  - text: None set for rooms
                  - generic [ref=e176]: CON-9
            - paragraph [ref=e177]: "Members see, for Board Room: Max 4 h · Catering: order 24 h ahead · Book up to 60 days ahead · Mon–Fri 08:00–19:00 · Up to 12 people · Needs an admin’s approval"
            - button "Save the rules" [disabled] [ref=e179]
        - region "What the change would break" [ref=e180]:
          - region "3 future bookings would break this rule" [ref=e181]:
            - heading "3 future bookings would break this rule" [level=3] [ref=e182]
            - paragraph [ref=e186]: Max 4 h to 2 h for every room. If you save, these stand; new bookings follow the new rule.
            - table [ref=e187]:
              - rowgroup [ref=e188]:
                - row [ref=e189]:
                  - columnheader "Date" [ref=e190]
                  - columnheader "Time" [ref=e191]
                  - columnheader "Resource · people / seats" [ref=e192]
                  - columnheader "Booked for" [ref=e193]
                  - columnheader "Booking and the rule it breaks" [ref=e194]
              - rowgroup [ref=e195]:
                - row [ref=e196]:
                  - cell "Fri 27/11/2026" [ref=e197]
                  - cell "09:00–12:30" [ref=e198]
                  - rowheader "Board Room 11 / 12" [ref=e199]:
                    - text: Board Room
                    - generic [ref=e200]:
                      - generic [ref=e201]: "11"
                      - generic [ref=e202]: / 12
                  - cell "Tom Hughes" [ref=e203]
                  - cell "Quarterly planning and cross-team dependency review with the London, Manchester and Edinburgh delivery leads 3.5 h asked; Board Room allows at most 2 h. Shorten the booking or pick another room. CON-1" [ref=e204]:
                    - generic [ref=e205]: Quarterly planning and cross-team dependency review with the London, Manchester and Edinburgh delivery leads
                    - generic [ref=e206]:
                      - text: 3.5 h asked; Board Room allows at most 2 h. Shorten the booking or pick another room.
                      - generic [ref=e207]: CON-1
                - row [ref=e208]:
                  - cell "Tue 24/11/2026" [ref=e209]
                  - cell "13:00–16:00" [ref=e210]
                  - rowheader "Board Room 3 / 12" [ref=e211]:
                    - text: Board Room
                    - generic [ref=e212]:
                      - generic [ref=e213]: "3"
                      - generic [ref=e214]: / 12
                  - cell "Priya Shah" [ref=e215]
                  - cell "Supplier meeting 3 h asked; Board Room allows at most 2 h. Shorten the booking or pick another room. CON-1" [ref=e216]:
                    - generic [ref=e217]: Supplier meeting
                    - generic [ref=e218]:
                      - text: 3 h asked; Board Room allows at most 2 h. Shorten the booking or pick another room.
                      - generic [ref=e219]: CON-1
                - row [ref=e220]:
                  - cell "Mon 30/11/2026" [ref=e221]
                  - cell "10:00–14:00" [ref=e222]
                  - rowheader "Thames 7 / 8" [ref=e223]:
                    - text: Thames
                    - generic [ref=e224]:
                      - generic [ref=e225]: "7"
                      - generic [ref=e226]: / 8
                  - cell "Aisha Rahman" [ref=e227]
                  - cell "Client call 4 h asked; Thames allows at most 2 h. Shorten the booking or pick another room. CON-1" [ref=e228]:
                    - generic [ref=e229]: Client call
                    - generic [ref=e230]:
                      - text: 4 h asked; Thames allows at most 2 h. Shorten the booking or pick another room.
                      - generic [ref=e231]: CON-1
          - generic [ref=e232]:
            - button "Save the rules anyway" [ref=e233] [cursor=pointer]
            - button "Cancel the change" [ref=e234] [cursor=pointer]
      - region "Retire Board Room" [ref=e235]:
        - heading "Retire Board Room" [level=2] [ref=e236]
        - region "5 future bookings on Board Room" [ref=e237]:
          - heading "5 future bookings on Board Room" [level=3] [ref=e238]
          - paragraph [ref=e239]: Retiring Board Room affects these. They stay booked until you cancel them.
          - table [ref=e240]:
            - rowgroup [ref=e241]:
              - row [ref=e242]:
                - columnheader "Date" [ref=e243]
                - columnheader "Time" [ref=e244]
                - columnheader "Resource · people / seats" [ref=e245]
                - columnheader "Booked for" [ref=e246]
                - columnheader "Booking" [ref=e247]
            - rowgroup [ref=e248]:
              - row [ref=e249]:
                - cell "24/11/2026" [ref=e250]
                - cell "13:00–16:00" [ref=e251]
                - rowheader "Board Room 3 / 12" [ref=e252]:
                  - text: Board Room
                  - generic [ref=e253]:
                    - generic [ref=e254]: "3"
                    - generic [ref=e255]: / 12
                - cell "Priya Shah" [ref=e256]
                - cell "Supplier meeting" [ref=e257]
              - row [ref=e259]:
                - cell "26/11/2026" [ref=e260]
                - cell "14:00–16:00" [ref=e261]
                - rowheader "Board Room 9 / 12" [ref=e262]:
                  - text: Board Room
                  - generic [ref=e263]:
                    - generic [ref=e264]: "9"
                    - generic [ref=e265]: / 12
                - cell "Aisha Rahman" [ref=e266]
                - cell "Design review" [ref=e267]
              - row [ref=e269]:
                - cell "27/11/2026" [ref=e270]
                - cell "09:00–12:30" [ref=e271]
                - rowheader "Board Room 11 / 12" [ref=e272]:
                  - text: Board Room
                  - generic [ref=e273]:
                    - generic [ref=e274]: "11"
                    - generic [ref=e275]: / 12
                - cell "Tom Hughes" [ref=e276]
                - cell "Quarterly planning and cross-team dependency review with the London, Manchester and Edinburgh delivery leads" [ref=e277]
              - row [ref=e279]:
                - cell "02/12/2026" [ref=e280]
                - cell "14:00–15:00" [ref=e281]
                - rowheader "Board Room 2 / 12" [ref=e282]:
                  - text: Board Room
                  - generic [ref=e283]:
                    - generic [ref=e284]: "2"
                    - generic [ref=e285]: / 12
                - cell "Ben Carter" [ref=e286]
                - cell "Client call" [ref=e287]
              - row [ref=e289]:
                - cell "03/12/2026" [ref=e290]
                - cell "10:00–12:00" [ref=e291]
                - rowheader "Board Room 10 / 12" [ref=e292]:
                  - text: Board Room
                  - generic [ref=e293]:
                    - generic [ref=e294]: "10"
                    - generic [ref=e295]: / 12
                - cell "Jordan Lee" [ref=e296]
                - cell "Board meeting" [ref=e297]
        - button "Retire Board Room" [ref=e300] [cursor=pointer]
      - region "Block Board Room for maintenance" [ref=e301]:
        - heading "Block Board Room for maintenance" [level=2] [ref=e302]
        - generic [ref=e303]:
          - paragraph [ref=e304]: Bookings the block clashes with are listed first. Nothing is cancelled until you confirm; then they are cancelled with your reason.
          - generic [ref=e306]:
            - generic [ref=e307]:
              - generic [ref=e308]: From date
              - generic [ref=e309]:
                - textbox "From date" [ref=e310]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e311] [cursor=pointer]
            - generic [ref=e315]:
              - generic [ref=e316]: From time
              - combobox "From time" [ref=e318]
            - generic [ref=e319]:
              - generic [ref=e320]: To date
              - generic [ref=e321]:
                - textbox "To date" [ref=e322]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e323] [cursor=pointer]
            - generic [ref=e327]:
              - generic [ref=e328]: To time
              - combobox "To time" [ref=e330]
          - generic [ref=e332]:
            - generic [ref=e333]: Reason (required)
            - textbox "Reason (required)" [ref=e334]
          - button "Block Board Room" [ref=e336] [cursor=pointer]
      - generic [ref=e337]:
        - region "Use 26/10/2026–22/11/2026" [ref=e338]:
          - heading "Use 26/10/2026–22/11/2026" [level=2] [ref=e339]
          - generic [ref=e341]:
            - generic [ref=e342]:
              - generic [ref=e343]: Board Room · booked
              - generic [ref=e344]: 56%
            - meter "Board Room · booked" [ref=e345]: 122.5 of 220 h
            - paragraph [ref=e346]:
              - generic [ref=e347]: 122.5 of 220 open hours · 27% of seats used · 63 bookings
        - link "See every change to Board Room in Activity" [ref=e349] [cursor=pointer]:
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