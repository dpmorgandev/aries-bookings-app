# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\admin-bookings.spec.ts >> admin-bookings · busy · 1440
- Location: support\suite.ts:19:7

# Error details

```
Error: booking-table has a status-tag component

expect(locator).toHaveCount(expected) failed

Locator:  locator('[data-region="booking-table"]').locator('[data-comp="status-tag"], [data-comp^="status-tag ·"]').first()
Expected: 1
Received: 0
Timeout:  5000ms

Call log:
  - booking-table has a status-tag component locator('[data-region="booking-table"]').locator('[data-comp="status-tag"], [data-comp^="status-tag ·"]').first() with timeout 5000ms
  - waiting for locator('[data-region="booking-table"]').locator('[data-comp="status-tag"], [data-comp^="status-tag ·"]').first()
    14 × locator resolved to 0 elements
       - unexpected value "0"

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
        - heading "All bookings" [level=1] [ref=e38]
        - paragraph [ref=e39]: Every booking, cancelled ones included, with who cancelled them and why. Times are UK time.
      - region "Filters" [ref=e40]:
        - search "Filter bookings" [ref=e41]:
          - generic [ref=e42]:
            - generic [ref=e43]:
              - generic [ref=e44]: Resource
              - combobox "Resource" [ref=e46] [cursor=pointer]:
                - option "Any resource" [selected]
                - option "Board Room"
                - option "Focus Pod 1"
                - option "Focus Pod 2"
                - option "Hampstead"
                - option "Kew"
                - option "Pool Car 1"
                - option "Pool Car 2"
                - option "Thames"
                - option "Van"
            - generic [ref=e47]:
              - generic [ref=e48]: User
              - combobox "User" [ref=e50] [cursor=pointer]:
                - option "Anyone" [selected]
                - option "Aisha Rahman"
                - option "Ben Carter"
                - option "Jordan Lee"
                - option "Lucy Evans"
                - option "Maya Chen"
                - option "Priya Shah"
                - option "Sam Okafor"
                - option "Tom Hughes"
            - generic [ref=e51]:
              - generic [ref=e52]: Type
              - combobox "Type" [ref=e54] [cursor=pointer]:
                - option "Any type" [selected]
                - option "Room"
                - option "Car"
            - generic [ref=e55]:
              - generic [ref=e56]: Status
              - combobox "Status" [ref=e58] [cursor=pointer]:
                - option "Any status" [selected]
                - option "Confirmed"
                - option "Pending"
                - option "Cancelled"
            - generic [ref=e59]:
              - generic [ref=e60]: From
              - generic [ref=e61]:
                - textbox "From" [ref=e62]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e63] [cursor=pointer]
              - paragraph [ref=e67]: dd/mm/yyyy
            - generic [ref=e68]:
              - generic [ref=e69]: To
              - generic [ref=e70]:
                - textbox "To" [ref=e71]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e72] [cursor=pointer]
              - paragraph [ref=e76]: dd/mm/yyyy
            - button "Filter bookings" [ref=e78] [cursor=pointer]
      - region "Bookings" [ref=e83]:
        - region "All bookings · by start, oldest first · cancelled bookings keep who cancelled them and why; — means not cancelled" [ref=e84]:
          - table "All bookings · by start, oldest first · cancelled bookings keep who cancelled them and why; — means not cancelled" [ref=e85]:
            - caption [ref=e86]:
              - strong [ref=e87]: All bookings
              - text: · by start, oldest first · cancelled bookings keep who cancelled them and why; — means not cancelled
            - rowgroup [ref=e88]:
              - row [ref=e89]:
                - columnheader "Resource" [ref=e90]
                - columnheader "Date" [ref=e91]
                - columnheader "Time" [ref=e92]
                - columnheader "People / seats" [ref=e93]
                - columnheader "For" [ref=e94]
                - columnheader "Status" [ref=e95]
                - columnheader "Cancelled by" [ref=e96]
                - columnheader "Reason" [ref=e97]
                - columnheader "Action" [ref=e98]
            - rowgroup [ref=e99]:
              - row [ref=e100]:
                - rowheader "Thames" [ref=e101]:
                  - link "Thames" [ref=e102] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000828
                - cell "Wed 25/11/2026" [ref=e103]
                - cell "15:00–17:00" [ref=e104]
                - cell "6 / 8" [ref=e105]
                - cell "Ben Carter" [ref=e106]
                - cell "Confirmed" [ref=e107]
                - cell "—" [ref=e113]
                - cell "—" [ref=e114]
                - cell [ref=e115]:
                  - link "Cancel Ben Carter’s Thames booking, Wed 25/11/2026" [disabled] [ref=e116] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000828
                    - text: Cancel
              - row [ref=e117]:
                - rowheader "Pool Car 2" [ref=e118]:
                  - link "Pool Car 2" [ref=e119] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000837
                - cell "Thu 26/11/2026" [ref=e120]
                - cell "08:00–12:00" [ref=e121]
                - cell "3 / 5" [ref=e122]
                - cell "Maya Chen" [ref=e123]
                - cell "Confirmed" [ref=e124]
                - cell "—" [ref=e130]
                - cell "—" [ref=e131]
                - cell [ref=e132]:
                  - link "Cancel Maya Chen’s Pool Car 2 booking, Thu 26/11/2026" [disabled] [ref=e133] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000837
                    - text: Cancel
              - row [ref=e134]:
                - rowheader "Kew" [ref=e135]:
                  - link "Kew" [ref=e136] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000829
                - cell "Thu 26/11/2026" [ref=e137]
                - cell "10:00–11:00" [ref=e138]
                - cell "4 / 6" [ref=e139]
                - cell "Jordan Lee" [ref=e140]
                - cell "Confirmed" [ref=e141]
                - cell "—" [ref=e147]
                - cell "—" [ref=e148]
                - cell [ref=e149]:
                  - link "Cancel Jordan Lee’s Kew booking, Thu 26/11/2026" [disabled] [ref=e150] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000829
                    - text: Cancel
              - row [ref=e151]:
                - rowheader "Board Room" [ref=e152]:
                  - link "Board Room" [ref=e153] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000821
                - cell "Thu 26/11/2026" [ref=e154]
                - cell "14:00–16:00" [ref=e155]
                - cell "9 / 12" [ref=e156]
                - cell "Aisha Rahman" [ref=e157]
                - cell "Pending" [ref=e158]
                - cell "—" [ref=e164]
                - cell "—" [ref=e165]
                - cell [ref=e166]:
                  - link "Cancel Aisha Rahman’s Board Room booking, Thu 26/11/2026" [disabled] [ref=e167] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000821
                    - text: Cancel
              - row [ref=e168]:
                - rowheader "Board Room" [ref=e169]:
                  - link "Board Room" [ref=e170] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000822
                - cell "Fri 27/11/2026" [ref=e171]
                - cell "09:00–12:30" [ref=e172]
                - cell "11 / 12" [ref=e173]
                - cell "Tom Hughes" [ref=e174]
                - cell "Confirmed" [ref=e175]
                - cell "—" [ref=e181]
                - cell "—" [ref=e182]
                - cell [ref=e183]:
                  - link "Cancel Tom Hughes’s Board Room booking, Fri 27/11/2026" [disabled] [ref=e184] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000822
                    - text: Cancel
              - row [ref=e185]:
                - rowheader "Hampstead" [ref=e186]:
                  - link "Hampstead" [ref=e187] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000830
                - cell "Fri 27/11/2026" [ref=e188]
                - cell "14:00–15:00" [ref=e189]
                - cell "3 / 4" [ref=e190]
                - cell "Tom Hughes" [ref=e191]
                - cell "Confirmed" [ref=e192]
                - cell "—" [ref=e198]
                - cell "—" [ref=e199]
                - cell [ref=e200]:
                  - link "Cancel Tom Hughes’s Hampstead booking, Fri 27/11/2026" [disabled] [ref=e201] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000830
                    - text: Cancel
              - row [ref=e202]:
                - rowheader "Kew" [ref=e203]:
                  - link "Kew" [ref=e204] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000818
                - cell "Mon 30/11/2026" [ref=e205]
                - cell "08:00–19:00" [ref=e206]
                - cell "— / 6" [ref=e207]
                - cell "Priya Shah" [ref=e208]
                - cell "Confirmed" [ref=e209]
                - cell "—" [ref=e215]
                - cell "—" [ref=e216]
                - cell "—" [ref=e217]
              - row [ref=e218]:
                - rowheader "Thames" [ref=e219]:
                  - link "Thames" [ref=e220] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000831
                - cell "Mon 30/11/2026" [ref=e221]
                - cell "10:00–14:00" [ref=e222]
                - cell "7 / 8" [ref=e223]
                - cell "Aisha Rahman" [ref=e224]
                - cell "Confirmed" [ref=e225]
                - cell "—" [ref=e231]
                - cell "—" [ref=e232]
                - cell [ref=e233]:
                  - link "Cancel Aisha Rahman’s Thames booking, Mon 30/11/2026" [disabled] [ref=e234] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000831
                    - text: Cancel
              - row [ref=e235]:
                - rowheader "Focus Pod 1" [ref=e236]:
                  - link "Focus Pod 1" [ref=e237] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000832
                - cell "Tue 01/12/2026" [ref=e238]
                - cell "11:00–12:00" [ref=e239]
                - cell "2 / 2" [ref=e240]
                - cell "Sam Okafor" [ref=e241]
                - cell "Confirmed" [ref=e242]
                - cell "—" [ref=e248]
                - cell "—" [ref=e249]
                - cell [ref=e250]:
                  - link "Cancel Sam Okafor’s Focus Pod 1 booking, Tue 01/12/2026" [disabled] [ref=e251] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000832
                    - text: Cancel
              - row [ref=e252]:
                - rowheader "Board Room" [ref=e253]:
                  - link "Board Room" [ref=e254] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000833
                - cell "Wed 02/12/2026" [ref=e255]
                - cell "14:00–15:00" [ref=e256]
                - cell "2 / 12" [ref=e257]
                - cell "Ben Carter" [ref=e258]
                - cell "Confirmed" [ref=e259]
                - cell "—" [ref=e265]
                - cell "—" [ref=e266]
                - cell [ref=e267]:
                  - link "Cancel Ben Carter’s Board Room booking, Wed 02/12/2026" [disabled] [ref=e268] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000833
                    - text: Cancel
              - row [ref=e269]:
                - rowheader "Board Room" [ref=e270]:
                  - link "Board Room" [ref=e271] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000820
                - cell "Thu 03/12/2026" [ref=e272]
                - cell "10:00–12:00" [ref=e273]
                - cell "10 / 12" [ref=e274]
                - cell "Jordan Lee" [ref=e275]
                - cell "Confirmed" [ref=e276]
                - cell "—" [ref=e282]
                - cell "—" [ref=e283]
                - cell [ref=e284]:
                  - link "Cancel Jordan Lee’s Board Room booking, Thu 03/12/2026" [disabled] [ref=e285] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000820
                    - text: Cancel
              - row [ref=e286]:
                - rowheader "Thames" [ref=e287]:
                  - link "Thames" [ref=e288] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000834
                - cell "Thu 03/12/2026" [ref=e289]
                - cell "14:00–15:00" [ref=e290]
                - cell "5 / 8" [ref=e291]
                - cell "Maya Chen" [ref=e292]
                - cell "Confirmed" [ref=e293]
                - cell "—" [ref=e299]
                - cell "—" [ref=e300]
                - cell [ref=e301]:
                  - link "Cancel Maya Chen’s Thames booking, Thu 03/12/2026" [disabled] [ref=e302] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000834
                    - text: Cancel
              - row [ref=e303]:
                - rowheader "Focus Pod 2" [ref=e304]:
                  - link "Focus Pod 2" [ref=e305] [cursor=pointer]:
                    - /url: /bookings/00000000-0000-4000-8000-400000000835
                - cell "Fri 04/12/2026" [ref=e306]
                - cell "09:00–10:30" [ref=e307]
                - cell "1 / 2" [ref=e308]
                - cell "Jordan Lee" [ref=e309]
                - cell "Confirmed" [ref=e310]
                - cell "—" [ref=e316]
                - cell "—" [ref=e317]
                - cell [ref=e318]:
                  - link "Cancel Jordan Lee’s Focus Pod 2 booking, Fri 04/12/2026" [disabled] [ref=e319] [cursor=pointer]:
                    - /url: /admin/bookings?cancel=00000000-0000-4000-8000-400000000835
                    - text: Cancel
        - navigation "Pages" [ref=e320]:
          - paragraph [ref=e321]: 826–838 of 838 bookings · page 34 of 34
          - list [ref=e322]:
            - listitem [ref=e323]:
              - link "Previous" [ref=e324] [cursor=pointer]:
                - /url: "?page=33"
            - listitem [ref=e328]:
              - link "Page 1" [ref=e329] [cursor=pointer]:
                - /url: "?page=1"
                - text: "1"
            - listitem [aria-hidden] [ref=e330]: …
            - listitem [ref=e331]:
              - link "Page 33" [ref=e332] [cursor=pointer]:
                - /url: "?page=33"
                - text: "33"
            - listitem [ref=e333]:
              - link "Page 34" [ref=e334] [cursor=pointer]:
                - /url: "?page=34"
                - text: "34"
            - listitem [ref=e335]:
              - link "Next" [disabled] [ref=e336]
      - region "Cancel a booking" [ref=e340]:
        - dialog "Cancel Ben Carter’s booking?" [ref=e341]:
          - heading "Cancel Ben Carter’s booking?" [level=2] [ref=e342]
          - paragraph [ref=e343]: Thames, Wed 25/11/2026, 15:00–17:00, for 6. Ben Carter sees your reason on the booking, and Thames goes back on the board for that time.
          - generic [ref=e344]:
            - generic [ref=e345]: Reason (required)
            - textbox "Reason (required)" [disabled] [ref=e346]: Client postponed
            - paragraph [ref=e347]: Ben Carter sees this reason on the booking.
          - generic [ref=e348]:
            - button "Cancelling…" [disabled] [ref=e349]
            - button "Keep Ben Carter’s booking" [disabled] [ref=e354]
      - region "Waiting for approval · 1" [ref=e355]:
        - heading "Waiting for approval · 1" [level=2] [ref=e356]
        - list "Waiting for approval · 1" [ref=e357]:
          - listitem [ref=e358]:
            - generic [ref=e359]:
              - generic [ref=e360]:
                - strong [ref=e361]: Board Room
                - generic [ref=e362]: 9 / 12 people / seats
                - generic [ref=e363]: Pending
              - generic [ref=e368]: Thu 26/11/2026 · 14:00–16:00 · for Aisha Rahman · Design review
              - generic [ref=e369]:
                - text: Needs an admin’s approval
                - generic [ref=e370]: CON-9
              - generic [ref=e371]: A rejection asks for a reason, which Aisha Rahman sees.
            - generic [ref=e372]:
              - button "Approve Board Room booking" [disabled] [ref=e373]
              - button "Reject Board Room booking" [disabled] [ref=e374]
```

# Test source

```ts
  110 |     return out;
  111 |   }, [signedPage(screenId, state), [...MESSAGE_LINE_KINDS], RULE_CHIP] as const);
  112 |   return Object.fromEntries(Object.entries(byRegion).map(([region, lines]) => [region,
  113 |     lines.map((l) => ({ ...l, text: normalise(l.text) })).filter((l) => l.text !== '')]));
  114 | }
  115 | 
  116 | /** The live region's message lines of one kind that carry a rule chip, each read as the signed side reads its line: the
  117 |  * element's text, whitespace-normalised. */
  118 | async function liveChipLines(region: ReturnType<Page['locator']>, kind: string): Promise<string[]> {
  119 |   const texts = await region.evaluate((el, [selector, chip]) => [...el.querySelectorAll(selector)]
  120 |     .filter((line) => line.querySelector(chip) !== null)
  121 |     .map((line) => line.textContent ?? ''), [kind, RULE_CHIP] as const);
  122 |   return texts.map(normalise).filter((t) => t !== '');
  123 | }
  124 | 
  125 | /**
  126 |  * Whether `line` is an exact sentence of `text` (both whitespace-normalised): it starts `text` or follows a sentence's
  127 |  * end and a space, and it ends `text` or, when the line ends a sentence itself, is followed by a space. So
  128 |  * "Enter a name" is not a sentence of "Enter a name for this resource.". Exported as a seam for the runner's probes.
  129 |  */
  130 | export function hasSentence(text: string, line: string): boolean {
  131 |   if (line === '') return false;
  132 |   const endsSentence = /[.!?…]$/.test(line);
  133 |   for (let at = text.indexOf(line); at !== -1; at = text.indexOf(line, at + 1)) {
  134 |     const end = at + line.length;
  135 |     const startOk = at === 0 || /[.!?…:]\s$/.test(text.slice(Math.max(0, at - 2), at));
  136 |     const endOk = end === text.length || (endsSentence && text[end] === ' ');
  137 |     if (startOk && endOk) return true;
  138 |   }
  139 |   return false;
  140 | }
  141 | 
  142 | const regionSelector = (id: string) => `[data-region="${id}"]`;
  143 | 
  144 | /**
  145 |  * e2e C1, checks 1-7, for one state of one screen at the current viewport:
  146 |  * 1. each in-scope region of the state is exactly one `[data-region]`, in screen.json's order;
  147 |  * 2. its `data-req` equals screen.json's `req`;
  148 |  * 3. each component the region shows in this state has a `[data-comp]` inside it;
  149 |  * 4. regions and components are visible, at least 1×1 px, inside the viewport width (no sideways scroll of the page);
  150 |  *    a component in a frame built to scroll sideways is scrolled into view there and lies inside the frame too (F3/6);
  151 |  * 5. settled, the region's text is not empty (unless the state is `empty`) and has no placeholder words; images load;
  152 |  * 6. each fixture field of the region appears in its text, dates and times in UX-1's form;
  153 |  * 7. each message line of the signed state page (error-summary title and items, field errors, inline-alert titles and
  154 |  *    texts; not the trace line) appears, whitespace-normalised, as an exact sentence in the same region (F3/10).
  155 |  *    The live region is read line by line as it is laid out (`innerText`), so two blocks never run into one sentence.
  156 |  *    A signed line that carries a rule chip is the one exception: the chip's layout breaks the laid-out line before its
  157 |  *    rule ID on both sides, so that line is matched, as an exact sentence, against the text of each live line of the
  158 |  *    same kind (say `.k-error-summary__list li`) that carries a rule chip: "detail CON-1" against "detail CON-1".
  159 |  *    A line the contract rules a known difference (options.ruledLines) is compared in the contract's words, exactly, or,
  160 |  *    where the contract drops it, must not be shown.
  161 |  */
  162 | export async function expectParity(page: Page, screenId: string, state: string, inScope: readonly string[], options: ParityOptions = {}) {
  163 |   const screen = screenJson(screenId);
  164 |   expect(screen.states, `${screenId} has a signed ${state} state`).toContain(state);
  165 |   const regions: ScreenRegion[] = screen.regions.filter((r) => r.states.includes(state) && inScope.includes(r.id));
  166 |   expect(regions.length, `${screenId} · ${state} has at least one region in scope`).toBeGreaterThan(0);
  167 |   const presenceOnly = new Set(options.presenceOnly ?? []);
  168 | 
  169 |   await settle(page, state);
  170 |   const viewportWidth = page.viewportSize()?.width ?? 0;
  171 | 
  172 |   // 1. Present, exactly once each, in order.
  173 |   for (const r of regions) await expect(page.locator(regionSelector(r.id)), `${r.id} is present exactly once`).toHaveCount(1);
  174 |   const outOfOrder = await page.evaluate((ids) => {
  175 |     const els = ids.map((id) => document.querySelector(`[data-region="${id}"]`));
  176 |     for (let i = 1; i < els.length; i++) {
  177 |       const before = els[i - 1];
  178 |       const after = els[i];
  179 |       if (!before || !after || !(before.compareDocumentPosition(after) & Node.DOCUMENT_POSITION_FOLLOWING)) return `${ids[i - 1]} is not before ${ids[i]}`;
  180 |     }
  181 |     return null;
  182 |   }, regions.map((r) => r.id));
  183 |   expect(outOfOrder, 'regions are in screen.json order').toBeNull();
  184 | 
  185 |   const scrollWidth = await page.evaluate(() => document.documentElement.scrollWidth);
  186 |   expect(scrollWidth, 'no sideways scroll').toBeLessThanOrEqual(viewportWidth);
  187 | 
  188 |   const signed = await signedComponents(page, screenId, state);
  189 |   const signedLines = await signedMessageLines(page, screenId, state);
  190 |   const ruled = (options.ruledLines ?? []).filter((r) => r.state === state);
  191 |   for (const r of ruled) {
  192 |     expect(Object.values(signedLines).flat().some((l) => hasSentence(l.text, r.signed)),
  193 |       `${screenId} · ${state} signs the ruled line "${r.signed}" (${r.ruling})`).toBe(true);
  194 |   }
  195 | 
  196 |   for (const r of regions) {
  197 |     const region = page.locator(regionSelector(r.id));
  198 | 
  199 |     // 4. Visible, with a box, inside the viewport width.
  200 |     await expectVisibleInside(region, r.id, viewportWidth, 'region');
  201 |     if (presenceOnly.has(r.id)) continue;
  202 | 
  203 |     // 2. Tags.
  204 |     expect(await region.getAttribute('data-req'), `${r.id} data-req`).toBe(r.dataReq.join(' '));
  205 | 
  206 |     // 3. Components (those screen.json lists for the region that the signed page shows in this state).
  207 |     const shown = signed[r.id] ?? [];
  208 |     for (const name of r.components.filter((c) => shown.includes(c))) {
  209 |       const comp = region.locator(`[data-comp="${name}"], [data-comp^="${name} ·"]`).first();
> 210 |       await expect(comp, `${r.id} has a ${name} component`).toHaveCount(1);
      |                                                             ^ Error: booking-table has a status-tag component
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
```