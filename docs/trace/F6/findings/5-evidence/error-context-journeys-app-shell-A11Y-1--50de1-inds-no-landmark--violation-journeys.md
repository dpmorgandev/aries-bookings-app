# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: journeys\app-shell.spec.ts >> A11Y-1 · app-shell · Sam on /bookings at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation
- Location: journeys\app-shell.spec.ts:166:1

# Error details

```
Error: axe landmark-* violations

expect(received).toEqual(expected) // deep equality

- Expected  - 1
+ Received  + 3

- Array []
+ Array [
+   "landmark-unique: section[aria-labelledby=\"mb-upcoming\"] > .k-pagination[aria-label=\"Pages\"][data-comp=\"pagination · pattern · first\"]",
+ ]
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
    - generic [ref=e25]:
      - generic [ref=e27]:
        - heading "My bookings" [level=1] [ref=e30]
        - paragraph [ref=e31]: For Sam Okafor · Times are UK time.
      - generic [ref=e32]:
        - region "Upcoming · 6" [ref=e33]:
          - heading "Upcoming · 6" [level=2] [ref=e34]
          - list "Upcoming · 6" [ref=e35]:
            - listitem [ref=e36]:
              - article [ref=e37]:
                - generic [ref=e38]:
                  - paragraph [ref=e39]: Mon 23/11/2026
                  - paragraph [ref=e40]: 10:15–11:15
                - generic [ref=e41]:
                  - generic [ref=e42]:
                    - heading [level=3] [ref=e43]:
                      - link "Focus Pod 1" [ref=e44] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000838
                    - generic [ref=e45]:
                      - generic [ref=e46]: "1"
                      - generic [ref=e47]: / 2
                    - generic [ref=e48]: people / seats
                  - paragraph [ref=e49]: Interview prep
                  - paragraph [ref=e50]: For Sam Okafor
                - generic [ref=e51]: Confirmed
            - listitem [ref=e57]:
              - article [ref=e58]:
                - generic [ref=e59]:
                  - paragraph [ref=e60]: Wed 25/11/2026
                  - paragraph [ref=e61]: 09:00–10:00
                - generic [ref=e62]:
                  - generic [ref=e63]:
                    - heading [level=3] [ref=e64]:
                      - link "Hampstead" [ref=e65] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000819
                    - generic [ref=e66]:
                      - generic [ref=e67]: "2"
                      - generic [ref=e68]: / 4
                    - generic [ref=e69]: people / seats
                  - paragraph [ref=e70]: 1:1
                  - paragraph [ref=e71]: For Sam Okafor
                - generic [ref=e72]: Confirmed
            - listitem [ref=e78]:
              - article [ref=e79]:
                - generic [ref=e80]:
                  - paragraph [ref=e81]: Wed 25/11/2026
                  - paragraph [ref=e82]: 09:00–15:00
                - generic [ref=e83]:
                  - generic [ref=e84]:
                    - heading [level=3] [ref=e85]:
                      - link "Pool Car 1" [ref=e86] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000836
                    - generic [ref=e87]:
                      - generic [ref=e88]: "2"
                      - generic [ref=e89]: / 5
                    - generic [ref=e90]: people / seats
                  - paragraph [ref=e91]: Budget review
                  - paragraph [ref=e92]: For Sam Okafor · AR24 BKA
                - generic [ref=e93]: Confirmed
            - listitem [ref=e99]:
              - article [ref=e100]:
                - generic [ref=e101]:
                  - paragraph [ref=e102]: Thu 26/11/2026
                  - paragraph [ref=e103]: 16:00–17:00
                - generic [ref=e104]:
                  - generic [ref=e105]:
                    - heading [level=3] [ref=e106]:
                      - link "Hampstead" [ref=e107] [cursor=pointer]:
                        - /url: /bookings/01a207d9-2100-7b32-a503-a82d53ce4ffe
                    - generic [ref=e108]:
                      - generic [ref=e109]: "2"
                      - generic [ref=e110]: / 4
                    - generic [ref=e111]: people / seats
                  - paragraph [ref=e112]: App-shell order check
                  - paragraph [ref=e113]: For Sam Okafor
                - generic [ref=e114]: Confirmed
            - listitem [ref=e120]:
              - article [ref=e121]:
                - generic [ref=e122]:
                  - paragraph [ref=e123]: Tue 01/12/2026
                  - paragraph [ref=e124]: 11:00–12:00
                - generic [ref=e125]:
                  - generic [ref=e126]:
                    - heading [level=3] [ref=e127]:
                      - link "Focus Pod 1" [ref=e128] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000832
                    - generic [ref=e129]:
                      - generic [ref=e130]: "2"
                      - generic [ref=e131]: / 2
                    - generic [ref=e132]: people / seats
                  - paragraph [ref=e133]: Interview
                  - paragraph [ref=e134]: For Sam Okafor
                - generic [ref=e135]: Confirmed
          - navigation "Pages" [ref=e141]:
            - paragraph [ref=e142]: 1–5 of 6 upcoming bookings · page 1 of 2
            - list [ref=e143]:
              - listitem [ref=e144]:
                - link "Previous" [disabled] [ref=e145]
              - listitem [ref=e149]:
                - link "Page 1" [ref=e150] [cursor=pointer]:
                  - /url: /bookings?upcomingPage=1
                  - text: "1"
              - listitem [ref=e151]:
                - link "Page 2" [ref=e152] [cursor=pointer]:
                  - /url: /bookings?upcomingPage=2
                  - text: "2"
              - listitem [ref=e153]:
                - link "Next" [ref=e154] [cursor=pointer]:
                  - /url: /bookings?upcomingPage=2
        - region "Past · 111" [ref=e158]:
          - heading "Past · 111" [level=2] [ref=e159]
          - list "Past · 111" [ref=e160]:
            - listitem [ref=e161]:
              - article [ref=e162]:
                - generic [ref=e163]:
                  - paragraph [ref=e164]: Fri 20/11/2026
                  - paragraph [ref=e165]: 17:30–18:30
                - generic [ref=e166]:
                  - generic [ref=e167]:
                    - heading [level=3] [ref=e168]:
                      - link "Kew" [ref=e169] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000774
                    - generic [ref=e170]:
                      - generic [ref=e171]: "5"
                      - generic [ref=e172]: / 6
                    - generic [ref=e173]: people / seats
                  - paragraph [ref=e174]: Interview
                  - paragraph [ref=e175]: For Sam Okafor
                - generic [ref=e176]: Confirmed
            - listitem [ref=e182]:
              - article [ref=e183]:
                - generic [ref=e184]:
                  - paragraph [ref=e185]: Fri 20/11/2026
                  - paragraph [ref=e186]: 08:45–16:45
                - generic [ref=e187]:
                  - generic [ref=e188]:
                    - heading [level=3] [ref=e189]:
                      - link "Pool Car 1" [ref=e190] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000812
                    - generic [ref=e191]:
                      - generic [ref=e192]: "3"
                      - generic [ref=e193]: / 5
                    - generic [ref=e194]: people / seats
                  - paragraph [ref=e195]: Airport pick-up
                  - paragraph [ref=e196]: For Sam Okafor · AR24 BKA
                - generic [ref=e197]: Confirmed
            - listitem [ref=e203]:
              - article [ref=e204]:
                - generic [ref=e205]:
                  - paragraph [ref=e206]: Thu 19/11/2026
                  - paragraph [ref=e207]: 15:15–18:15
                - generic [ref=e208]:
                  - generic [ref=e209]:
                    - heading [level=3] [ref=e210]:
                      - link "Kew" [ref=e211] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000757
                    - generic [ref=e212]:
                      - generic [ref=e213]: "2"
                      - generic [ref=e214]: / 6
                    - generic [ref=e215]: people / seats
                  - paragraph [ref=e216]: Workshop
                  - paragraph [ref=e217]: For Sam Okafor
                - generic [ref=e218]: Confirmed
            - listitem [ref=e224]:
              - article [ref=e225]:
                - generic [ref=e226]:
                  - paragraph [ref=e227]: Thu 19/11/2026
                  - paragraph [ref=e228]: 12:00–17:00
                - generic [ref=e229]:
                  - generic [ref=e230]:
                    - heading [level=3] [ref=e231]:
                      - link "Pool Car 2" [ref=e232] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000814
                    - generic [ref=e233]:
                      - generic [ref=e234]: "3"
                      - generic [ref=e235]: / 5
                    - generic [ref=e236]: people / seats
                  - paragraph [ref=e237]: Site visit
                  - paragraph [ref=e238]: For Sam Okafor · AR24 BKB
                - generic [ref=e239]: Confirmed
            - listitem [ref=e245]:
              - article [ref=e246]:
                - generic [ref=e247]:
                  - paragraph [ref=e248]: Wed 18/11/2026
                  - paragraph [ref=e249]: 11:30–13:30
                - generic [ref=e250]:
                  - generic [ref=e251]:
                    - heading [level=3] [ref=e252]:
                      - link "Thames" [ref=e253] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000735
                    - generic [ref=e254]:
                      - generic [ref=e255]: "5"
                      - generic [ref=e256]: / 8
                    - generic [ref=e257]: people / seats
                  - paragraph [ref=e258]: Supplier meeting
                  - paragraph [ref=e259]: For Sam Okafor
                - generic [ref=e260]: Confirmed
          - navigation "Pages" [ref=e266]:
            - paragraph [ref=e267]: 1–5 of 111 past bookings · page 1 of 23
            - list [ref=e268]:
              - listitem [ref=e269]:
                - link "Previous" [disabled] [ref=e270]
              - listitem [ref=e274]:
                - link "Page 1" [ref=e275] [cursor=pointer]:
                  - /url: /bookings?pastPage=1
                  - text: "1"
              - listitem [ref=e276]:
                - link "Page 2" [ref=e277] [cursor=pointer]:
                  - /url: /bookings?pastPage=2
                  - text: "2"
              - listitem [aria-hidden] [ref=e278]: …
              - listitem [ref=e279]:
                - link "Page 23" [ref=e280] [cursor=pointer]:
                  - /url: /bookings?pastPage=23
                  - text: "23"
              - listitem [ref=e281]:
                - link "Next" [ref=e282] [cursor=pointer]:
                  - /url: /bookings?pastPage=2
```

# Test source

```ts
  59  |       if (!token) return { status: -1, text: 'no stored session for Sam to write with' };
  60  |       try {
  61  |         const response = await fetch('/api/bookings', {
  62  |           method: 'POST',
  63  |           headers: { Authorization: `Bearer ${token}`, 'X-Client': 'web', 'Content-Type': 'application/json', 'Idempotency-Key': key },
  64  |           body: JSON.stringify(body),
  65  |           signal: AbortSignal.timeout(limit),
  66  |         });
  67  |         return { status: response.status, text: await response.text() };
  68  |       } catch (e) {
  69  |         return { status: 0, text: `POST /api/bookings did not answer within ${limit / 1000} s (${String(e)})` };
  70  |       }
  71  |     }, { key: OWN_BOOKING.key, body: OWN_BOOKING.body, limit: READ_LIMIT });
  72  |     expect(made.status, `POST /api/bookings for Sam, Hampstead 26/11/2026 16:00–17:00, answered ${made.text}`).toBe(201);
  73  |     ownBookingId = String((JSON.parse(made.text) as { id?: string }).id ?? '');
  74  |     expect(ownBookingId, 'the id of Sam’s Hampstead booking from the 201').not.toBe('');
  75  | 
  76  |     const held = await apiGet(page, `/api/bookings/${ownBookingId}`);
  77  |     expect(held.status, `GET /api/bookings/${ownBookingId} (Sam’s Hampstead booking) answered`).toBe(200);
  78  |     expect((held.body['resource'] as { id?: string } | undefined)?.id, 'Sam’s own booking, found by its id, is on Hampstead').toBe(hampstead.id);
  79  |     expect((held.body['bookedFor'] as { id?: string } | undefined)?.id, 'Sam’s own booking, found by its id, is for Sam').toBe(sam.id);
  80  |     expect(held.body['status'], 'Sam’s own booking, found by its id, holds its slot').toBe('Active');
  81  |     expect(new Date(String(held.body['start'])).toISOString(), 'Sam’s own booking, found by its id, starts 26/11/2026 16:00').toBe(OWN_BOOKING.body.start);
  82  |   } finally {
  83  |     await context.close();
  84  |   }
  85  | });
  86  | 
  87  | // F11/3: the seed anchors of Sam's two lists. 838 (Focus Pod 1, Mon 23/11/2026 10:15–11:15, 'Interview prep') is his
  88  | // first upcoming booking and 774 (Kew, Fri 20/11/2026 17:30–18:30) his latest past one. Every journey books on or
  89  | // after 24/11/2026 and none writes a past booking, so whatever has been booked for Sam, these two stay first.
  90  | const FIRST_UPCOMING = seedBooking('00000000-0000-4000-8000-400000000838');
  91  | const FIRST_PAST = seedBooking('00000000-0000-4000-8000-400000000774');
  92  | 
  93  | // My bookings' two reads at the design now (Mon 23/11/2026, London): upcoming from today by start, past to yesterday
  94  | // by start descending.
  95  | const READS = {
  96  |   upcoming: { query: { from: '2026-11-23', sort: 'start' }, name: 'GET /api/bookings upcoming (from=2026-11-23, sort=start)' },
  97  |   past: { query: { to: '2026-11-22', sort: '-start' }, name: 'GET /api/bookings past (to=2026-11-22, sort=-start)' },
  98  | } as const;
  99  | 
  100 | /** Waits at most READ_LIMIT for one of My bookings' reads to answer; past that, an error naming the read (bug2/4). */
  101 | function bookingsRead(page: Page, read: (typeof READS)[keyof typeof READS]): Promise<Response> {
  102 |   return page.waitForResponse((r) => {
  103 |     const url = new URL(r.url());
  104 |     return r.request().method() === 'GET' && url.pathname === '/api/bookings'
  105 |       && Object.entries(read.query).every(([k, v]) => url.searchParams.get(k) === v);
  106 |   }, { timeout: READ_LIMIT }).catch((e: unknown) => {
  107 |     const why = e instanceof Error ? e.message.split('\n')[0] : String(e);
  108 |     throw new Error(`${read.name} did not answer within ${READ_LIMIT / 1000} s at ${page.url()} (${why})`);
  109 |   });
  110 | }
  111 | 
  112 | /** Opens /bookings (already signed in as Sam) and waits until it is ready and his: both reads answered 200, the
  113 |  * seed's 838 first in Upcoming and 774 first in Past. No card total (F11/3). */
  114 | async function openSamsBookings(page: Page) {
  115 |   const upcoming = bookingsRead(page, READS.upcoming);
  116 |   const past = bookingsRead(page, READS.past);
  117 |   await page.goto('/bookings');
  118 |   expect((await upcoming).status(), `${READS.upcoming.name} status`).toBe(200);
  119 |   expect((await past).status(), `${READS.past.name} status`).toBe(200);
  120 |   await expect(firstCardLink(page, 'Upcoming'), `the first Upcoming card on Sam’s /bookings is the seed’s ${FIRST_UPCOMING.id}`)
  121 |     .toHaveAttribute('href', `/bookings/${FIRST_UPCOMING.id}`, { timeout: READ_LIMIT });
  122 |   await expect(firstCardLink(page, 'Past'), `the first Past card on Sam’s /bookings is the seed’s ${FIRST_PAST.id}`)
  123 |     .toHaveAttribute('href', `/bookings/${FIRST_PAST.id}`, { timeout: READ_LIMIT });
  124 | }
  125 | 
  126 | /** Sam on /bookings, ready: both GET /api/bookings reads answered 200, the seed's 838 and 774 first in their lists. */
  127 | async function samOnMyBookings(page: Page) {
  128 |   await signedInAs(page, 'Member');
  129 |   await openSamsBookings(page);
  130 | }
  131 | 
  132 | /** Priya on /admin/resources, ready: GET /api/resources answered, the van's plate in the table. */
  133 | async function priyaOnResources(page: Page) {
  134 |   await signedInAs(page, 'Admin');
  135 |   await page.goto('/admin/resources');
  136 |   await expect(page.locator('[data-region="resource-table"]'), 'GET /api/resources answered and the seed’s van listed by its plate')
  137 |     .toContainText(resource('van').plate ?? '', { timeout: READ_LIMIT });
  138 | }
  139 | 
  140 | /** Every data-region that is not inside the page's one main, by id. */
  141 | const regionsOutsideMain = (page: Page) => page.evaluate(() => {
  142 |   const main = document.querySelector('main');
  143 |   return [...document.querySelectorAll('[data-region]')].filter((r) => !main?.contains(r)).map((r) => r.getAttribute('data-region'));
  144 | });
  145 | 
  146 | /** axe with every rule it runs by default (the landmark rules are best-practice, not WCAG-tagged): its landmark-* lines. */
  147 | async function landmarkViolations(page: Page): Promise<string[]> {
  148 |   const result = await new AxeBuilder({ page }).analyze();
  149 |   return result.violations.filter((v) => v.id.startsWith('landmark')).map((v) => `${v.id}: ${v.nodes.map((n) => n.target.join(' ')).join(', ')}`);
  150 | }
  151 | 
  152 | async function expectOneShellAroundTheScreen(page: Page) {
  153 |   await expect(page.getByRole('main'), 'main landmarks').toHaveCount(1);
  154 |   expect(await page.locator('[data-region]').count(), 'the screen’s data-regions').toBeGreaterThan(0);
  155 |   expect(await regionsOutsideMain(page), 'data-regions outside the one main').toEqual([]);
  156 |   await expect(banner(page), 'banner landmarks (a header outside the main)').toHaveCount(1);
  157 |   await expect(primaryNav(page), 'navs named Primary').toHaveCount(1);
  158 |   await expect(banner(page).getByRole('navigation', { name: 'Primary' }), 'the Primary nav inside the banner').toHaveCount(1);
> 159 |   expect(await landmarkViolations(page), 'axe landmark-* violations').toEqual([]);
      |                                                                       ^ Error: axe landmark-* violations
  160 | }
  161 | 
  162 | /** The Primary nav's links as [name, aria-current]. */
  163 | const navState = (page: Page) => primaryNav(page).getByRole('link').evaluateAll((links) =>
  164 |   links.map((a) => [(a.textContent ?? '').replace(/\s+/g, ' ').trim(), a.getAttribute('aria-current')]));
  165 | 
  166 | test('A11Y-1 · app-shell · Sam on /bookings at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation', async ({ page }) => {
  167 |   await preparePage(page);
  168 |   await samOnMyBookings(page);
  169 | 
  170 |   await expectOneShellAroundTheScreen(page);
  171 | });
  172 | 
  173 | test('A11Y-1 · app-shell · Priya on /admin/resources at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation', async ({ page }) => {
  174 |   await preparePage(page);
  175 |   await priyaOnResources(page);
  176 | 
  177 |   await expectOneShellAroundTheScreen(page);
  178 | });
  179 | 
  180 | test('USER-2 · app-shell · Sam on /bookings: the Primary nav is exactly Find, My bookings, Activity with My bookings current, the header reads "Sam Okafor · Member", and there is a Sign out button', async ({ page }) => {
  181 |   await preparePage(page);
  182 |   await samOnMyBookings(page);
  183 | 
  184 |   expect(await navState(page), 'the Primary nav’s links and aria-current').toEqual(MEMBER_NAV.map((name) => [name, name === 'My bookings' ? 'page' : null]));
  185 |   await expect(banner(page).getByText(`${sam.name} · Member`, { exact: true }), 'the signed-in user and role').toBeVisible();
  186 |   await expect(signOut(page), 'the Sign out button').toBeVisible();
  187 | });
  188 | 
  189 | test('USER-2 · app-shell · Priya on /admin/resources: the Primary nav is exactly Find, My bookings, All bookings, Resources, Users, Utilisation, Activity with Resources current, the header reads "Priya Shah · Admin", and there is a Sign out button', async ({ page }) => {
  190 |   await preparePage(page);
  191 |   await priyaOnResources(page);
  192 | 
  193 |   expect(await navState(page), 'the Primary nav’s links and aria-current').toEqual(ADMIN_NAV.map((name) => [name, name === 'Resources' ? 'page' : null]));
  194 |   await expect(banner(page).getByText(`${priya.name} · Admin`, { exact: true }), 'the signed-in user and role').toBeVisible();
  195 |   await expect(signOut(page), 'the Sign out button').toBeVisible();
  196 | });
  197 | 
  198 | test('A11Y-1 · app-shell · Sam on /bookings at 390: Tab from the top focuses the skip link, Enter moves focus to the shell’s main, and the next Tab reaches the booking list’s first control, not a nav link', async ({ page }) => {
  199 |   await page.setViewportSize({ width: 390, height: 844 });
  200 |   await preparePage(page);
  201 |   await samOnMyBookings(page);
  202 | 
  203 |   // F3/5: the Tab starts from the top of the document, not where loading left focus.
  204 |   await page.evaluate(() => {
  205 |     (document.activeElement as HTMLElement | null)?.blur?.();
  206 |     const start = document.createElement('span');
  207 |     start.tabIndex = -1;
  208 |     document.body.prepend(start);
  209 |     start.focus({ preventScroll: true });
  210 |     start.remove();
  211 |   });
  212 |   await page.keyboard.press('Tab');
  213 |   await expect(skipLink(page), 'the first Tab from the top').toBeFocused();
  214 | 
  215 |   await page.keyboard.press('Enter');
  216 |   await expect(page.getByRole('main'), 'focus after Enter on the skip link').toBeFocused();
  217 | 
  218 |   await page.keyboard.press('Tab');
  219 |   const next = await page.evaluate(() => {
  220 |     const el = document.activeElement;
  221 |     const list = document.querySelector('[data-region="booking-list"]');
  222 |     const first = list?.querySelector('a[href], button:not([disabled]), input:not([type="hidden"]):not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])') ?? null;
  223 |     return {
  224 |       focused: el ? `${el.tagName.toLowerCase()} "${(el.textContent ?? '').replace(/\s+/g, ' ').trim().slice(0, 60)}"` : 'nothing',
  225 |       inNav: !!el?.closest('nav[aria-label="Primary"]'),
  226 |       isFirstInList: first !== null && el === first,
  227 |       href: el?.getAttribute('href') ?? null,
  228 |     };
  229 |   });
  230 |   expect(next.inNav, `the Tab after the skip link reached ${next.focused}, in the Primary nav`).toBe(false);
  231 |   expect(next.isFirstInList, `the Tab after the skip link reached ${next.focused}, not the booking list’s first control`).toBe(true);
  232 |   // F11-3.1: with this reach, the booking list's first control is the seed's 838 card's link.
  233 |   expect(next.href, `the Tab after the skip link reached ${next.focused}, not the 838 card’s link`).toBe(`/bookings/${FIRST_UPCOMING.id}`);
  234 | });
  235 | 
  236 | test('USER-2 · app-shell · Sam signs out from /bookings: sessionStorage holds no session, /sign-in draws no shell, and /bookings then redirects to /sign-in?returnUrl=%2Fbookings with no GET /api/bookings sent', async ({ page }) => {
  237 |   await preparePage(page);
  238 |   // His own demo-picker sign-in on this page (not signedInAs, whose init script would put the session back on the
  239 |   // next page load and so hide a sign-out that did not clear it).
  240 |   await page.goto('/sign-in');
  241 |   await page.locator('[data-region="demo-picker"]').getByRole('button', { name: /Sign in as Member/ }).click();
  242 |   await waitForStoredSession(page, 'Member');
  243 |   await openSamsBookings(page);
  244 | 
  245 |   await expect(signOut(page), 'the Sign out button in the banner on /bookings').toBeVisible({ timeout: 5_000 });
  246 |   await signOut(page).click();
  247 | 
  248 |   await expect(page, 'Sign out goes to /sign-in').toHaveURL('/sign-in');
  249 |   expect(await page.evaluate((key) => sessionStorage.getItem(key), SESSION_KEY), 'sessionStorage aries.session after Sign out').toBeNull();
  250 |   await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
  251 |   await expect(skipLink(page), 'the skip link on /sign-in').toHaveCount(0);
  252 |   await expect(banner(page), 'a banner on /sign-in').toHaveCount(0);
  253 |   await expect(primaryNav(page), 'the Primary nav on /sign-in').toHaveCount(0);
  254 |   await expect(page.getByRole('button', { name: 'Sign out' }), 'Sign out on /sign-in').toHaveCount(0);
  255 | 
  256 |   const reads = requestsTo(page, 'GET', '/api/bookings');
  257 |   await page.goto('/bookings');
  258 | 
  259 |   await expect(page, '/bookings after Sign out').toHaveURL('/sign-in?returnUrl=%2Fbookings');
```