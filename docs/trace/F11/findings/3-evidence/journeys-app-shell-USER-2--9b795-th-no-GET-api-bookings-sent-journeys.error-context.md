# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: journeys\app-shell.spec.ts >> USER-2 · app-shell · Sam signs out from /bookings: sessionStorage holds no session, /sign-in draws no shell, and /bookings then redirects to /sign-in?returnUrl=%2Fbookings with no GET /api/bookings sent
- Location: journeys\app-shell.spec.ts:133:1

# Error details

```
Error: GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn

expect(locator).toHaveCount(expected) failed

Locator:  locator('[data-region="booking-list"] [data-comp^="booking-card"]')
Expected: 9
Received: 10
Timeout:  15000ms

Call log:
  - GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn locator('[data-region="booking-list"] [data-comp^="booking-card"]') with timeout 15000ms
  - waiting for locator('[data-region="booking-list"] [data-comp^="booking-card"]')
    33 × locator resolved to 10 elements
       - unexpected value "10"

```

# Page snapshot

```yaml
- generic [ref=f1e3]:
  - link "Skip to main content" [ref=f1e4] [cursor=pointer]:
    - /url: "#main-member"
  - banner [ref=f1e5]:
    - link "Aries bookings" [ref=f1e6] [cursor=pointer]:
      - /url: /find
    - navigation "Primary" [ref=f1e7]:
      - list [ref=f1e8]:
        - listitem [ref=f1e9]:
          - link "Find" [ref=f1e10] [cursor=pointer]:
            - /url: /find
        - listitem [ref=f1e11]:
          - link "My bookings" [ref=f1e12] [cursor=pointer]:
            - /url: /bookings
        - listitem [ref=f1e13]:
          - link "Activity" [ref=f1e14] [cursor=pointer]:
            - /url: /activity
    - generic [ref=f1e15]:
      - generic [ref=f1e16]:
        - text: Sam Okafor
        - generic [ref=f1e17]: · Member
      - button "Sign out" [ref=f1e18] [cursor=pointer]
  - main [ref=f1e23]:
    - generic [ref=f1e26]:
      - generic [ref=f1e28]:
        - heading "My bookings" [level=1] [ref=f1e31]
        - paragraph [ref=f1e32]: For Sam Okafor · Times are UK time.
      - generic [ref=f1e33]:
        - region "Upcoming · 6" [ref=f1e34]:
          - heading "Upcoming · 6" [level=2] [ref=f1e35]
          - list "Upcoming · 6" [ref=f1e36]:
            - listitem [ref=f1e37]:
              - article [ref=f1e38]:
                - generic [ref=f1e39]:
                  - paragraph [ref=f1e40]: Mon 23/11/2026
                  - paragraph [ref=f1e41]: 10:15–11:15
                - generic [ref=f1e42]:
                  - generic [ref=f1e43]:
                    - heading [level=3] [ref=f1e44]:
                      - link "Focus Pod 1" [ref=f1e45] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000838
                    - generic [ref=f1e46]:
                      - generic [ref=f1e47]: "1"
                      - generic [ref=f1e48]: / 2
                    - generic [ref=f1e49]: people / seats
                  - paragraph [ref=f1e50]: Interview prep
                  - paragraph [ref=f1e51]: For Sam Okafor
                - generic [ref=f1e52]: Confirmed
            - listitem [ref=f1e58]:
              - article [ref=f1e59]:
                - generic [ref=f1e60]:
                  - paragraph [ref=f1e61]: Tue 24/11/2026
                  - paragraph [ref=f1e62]: 13:00–14:00
                - generic [ref=f1e63]:
                  - generic [ref=f1e64]:
                    - heading [level=3] [ref=f1e65]:
                      - link "Thames" [ref=f1e66] [cursor=pointer]:
                        - /url: /bookings/01a207d9-2100-7c45-a35b-3831602d1503
                    - generic [ref=f1e67]:
                      - generic [ref=f1e68]: "6"
                      - generic [ref=f1e69]: / 8
                    - generic [ref=f1e70]: people / seats
                  - paragraph [ref=f1e71]: Team workshop
                  - paragraph [ref=f1e72]: For Sam Okafor
                - generic [ref=f1e73]: Confirmed
            - listitem [ref=f1e79]:
              - article [ref=f1e80]:
                - generic [ref=f1e81]:
                  - paragraph [ref=f1e82]: Tue 24/11/2026
                  - paragraph [ref=f1e83]: 15:00–16:00
                - generic [ref=f1e84]:
                  - generic [ref=f1e85]:
                    - heading [level=3] [ref=f1e86]:
                      - link "Focus Pod 2" [ref=f1e87] [cursor=pointer]:
                        - /url: /bookings/01a207d9-2100-73f1-9a17-57abf9105247
                    - generic [ref=f1e88]:
                      - generic [ref=f1e89]: "2"
                      - generic [ref=f1e90]: / 2
                    - generic [ref=f1e91]: people / seats
                  - paragraph [ref=f1e92]: Pairing session
                  - paragraph [ref=f1e93]: For Sam Okafor
                  - paragraph [ref=f1e94]: Cancelled 23/11/2026 10:00 by Sam Okafor
                - generic [ref=f1e95]: Cancelled
            - listitem [ref=f1e101]:
              - article [ref=f1e102]:
                - generic [ref=f1e103]:
                  - paragraph [ref=f1e104]: Wed 25/11/2026
                  - paragraph [ref=f1e105]: 09:00–10:00
                - generic [ref=f1e106]:
                  - generic [ref=f1e107]:
                    - heading [level=3] [ref=f1e108]:
                      - link "Hampstead" [ref=f1e109] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000819
                    - generic [ref=f1e110]:
                      - generic [ref=f1e111]: "2"
                      - generic [ref=f1e112]: / 4
                    - generic [ref=f1e113]: people / seats
                  - paragraph [ref=f1e114]: 1:1
                  - paragraph [ref=f1e115]: For Sam Okafor
                - generic [ref=f1e116]: Confirmed
            - listitem [ref=f1e122]:
              - article [ref=f1e123]:
                - generic [ref=f1e124]:
                  - paragraph [ref=f1e125]: Wed 25/11/2026
                  - paragraph [ref=f1e126]: 09:00–15:00
                - generic [ref=f1e127]:
                  - generic [ref=f1e128]:
                    - heading [level=3] [ref=f1e129]:
                      - link "Pool Car 1" [ref=f1e130] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000836
                    - generic [ref=f1e131]:
                      - generic [ref=f1e132]: "2"
                      - generic [ref=f1e133]: / 5
                    - generic [ref=f1e134]: people / seats
                  - paragraph [ref=f1e135]: Budget review
                  - paragraph [ref=f1e136]: For Sam Okafor · AR24 BKA
                - generic [ref=f1e137]: Confirmed
          - navigation "Pages" [ref=f1e143]:
            - paragraph [ref=f1e144]: 1–5 of 6 upcoming bookings · page 1 of 2
            - list [ref=f1e145]:
              - listitem [ref=f1e146]:
                - link "Previous" [disabled] [ref=f1e147]
              - listitem [ref=f1e151]:
                - link "Page 1" [ref=f1e152] [cursor=pointer]:
                  - /url: /bookings?upcomingPage=1
                  - text: "1"
              - listitem [ref=f1e153]:
                - link "Page 2" [ref=f1e154] [cursor=pointer]:
                  - /url: /bookings?upcomingPage=2
                  - text: "2"
              - listitem [ref=f1e155]:
                - link "Next" [ref=f1e156] [cursor=pointer]:
                  - /url: /bookings?upcomingPage=2
        - region "Past · 111" [ref=f1e160]:
          - heading "Past · 111" [level=2] [ref=f1e161]
          - list "Past · 111" [ref=f1e162]:
            - listitem [ref=f1e163]:
              - article [ref=f1e164]:
                - generic [ref=f1e165]:
                  - paragraph [ref=f1e166]: Fri 20/11/2026
                  - paragraph [ref=f1e167]: 17:30–18:30
                - generic [ref=f1e168]:
                  - generic [ref=f1e169]:
                    - heading [level=3] [ref=f1e170]:
                      - link "Kew" [ref=f1e171] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000774
                    - generic [ref=f1e172]:
                      - generic [ref=f1e173]: "5"
                      - generic [ref=f1e174]: / 6
                    - generic [ref=f1e175]: people / seats
                  - paragraph [ref=f1e176]: Interview
                  - paragraph [ref=f1e177]: For Sam Okafor
                - generic [ref=f1e178]: Confirmed
            - listitem [ref=f1e184]:
              - article [ref=f1e185]:
                - generic [ref=f1e186]:
                  - paragraph [ref=f1e187]: Fri 20/11/2026
                  - paragraph [ref=f1e188]: 08:45–16:45
                - generic [ref=f1e189]:
                  - generic [ref=f1e190]:
                    - heading [level=3] [ref=f1e191]:
                      - link "Pool Car 1" [ref=f1e192] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000812
                    - generic [ref=f1e193]:
                      - generic [ref=f1e194]: "3"
                      - generic [ref=f1e195]: / 5
                    - generic [ref=f1e196]: people / seats
                  - paragraph [ref=f1e197]: Airport pick-up
                  - paragraph [ref=f1e198]: For Sam Okafor · AR24 BKA
                - generic [ref=f1e199]: Confirmed
            - listitem [ref=f1e205]:
              - article [ref=f1e206]:
                - generic [ref=f1e207]:
                  - paragraph [ref=f1e208]: Thu 19/11/2026
                  - paragraph [ref=f1e209]: 15:15–18:15
                - generic [ref=f1e210]:
                  - generic [ref=f1e211]:
                    - heading [level=3] [ref=f1e212]:
                      - link "Kew" [ref=f1e213] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000757
                    - generic [ref=f1e214]:
                      - generic [ref=f1e215]: "2"
                      - generic [ref=f1e216]: / 6
                    - generic [ref=f1e217]: people / seats
                  - paragraph [ref=f1e218]: Workshop
                  - paragraph [ref=f1e219]: For Sam Okafor
                - generic [ref=f1e220]: Confirmed
            - listitem [ref=f1e226]:
              - article [ref=f1e227]:
                - generic [ref=f1e228]:
                  - paragraph [ref=f1e229]: Thu 19/11/2026
                  - paragraph [ref=f1e230]: 12:00–17:00
                - generic [ref=f1e231]:
                  - generic [ref=f1e232]:
                    - heading [level=3] [ref=f1e233]:
                      - link "Pool Car 2" [ref=f1e234] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000814
                    - generic [ref=f1e235]:
                      - generic [ref=f1e236]: "3"
                      - generic [ref=f1e237]: / 5
                    - generic [ref=f1e238]: people / seats
                  - paragraph [ref=f1e239]: Site visit
                  - paragraph [ref=f1e240]: For Sam Okafor · AR24 BKB
                - generic [ref=f1e241]: Confirmed
            - listitem [ref=f1e247]:
              - article [ref=f1e248]:
                - generic [ref=f1e249]:
                  - paragraph [ref=f1e250]: Wed 18/11/2026
                  - paragraph [ref=f1e251]: 11:30–13:30
                - generic [ref=f1e252]:
                  - generic [ref=f1e253]:
                    - heading [level=3] [ref=f1e254]:
                      - link "Thames" [ref=f1e255] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000735
                    - generic [ref=f1e256]:
                      - generic [ref=f1e257]: "5"
                      - generic [ref=f1e258]: / 8
                    - generic [ref=f1e259]: people / seats
                  - paragraph [ref=f1e260]: Supplier meeting
                  - paragraph [ref=f1e261]: For Sam Okafor
                - generic [ref=f1e262]: Confirmed
          - navigation "Pages" [ref=f1e268]:
            - paragraph [ref=f1e269]: 1–5 of 111 past bookings · page 1 of 23
            - list [ref=f1e270]:
              - listitem [ref=f1e271]:
                - link "Previous" [disabled] [ref=f1e272]
              - listitem [ref=f1e276]:
                - link "Page 1" [ref=f1e277] [cursor=pointer]:
                  - /url: /bookings?pastPage=1
                  - text: "1"
              - listitem [ref=f1e278]:
                - link "Page 2" [ref=f1e279] [cursor=pointer]:
                  - /url: /bookings?pastPage=2
                  - text: "2"
              - listitem [aria-hidden] [ref=f1e280]: …
              - listitem [ref=f1e281]:
                - link "Page 23" [ref=f1e282] [cursor=pointer]:
                  - /url: /bookings?pastPage=23
                  - text: "23"
              - listitem [ref=f1e283]:
                - link "Next" [ref=f1e284] [cursor=pointer]:
                  - /url: /bookings?pastPage=2
```

# Test source

```ts
  42  |   const main = document.querySelector('main');
  43  |   return [...document.querySelectorAll('[data-region]')].filter((r) => !main?.contains(r)).map((r) => r.getAttribute('data-region'));
  44  | });
  45  | 
  46  | /** axe with every rule it runs by default (the landmark rules are best-practice, not WCAG-tagged): its landmark-* lines. */
  47  | async function landmarkViolations(page: Page): Promise<string[]> {
  48  |   const result = await new AxeBuilder({ page }).analyze();
  49  |   return result.violations.filter((v) => v.id.startsWith('landmark')).map((v) => `${v.id}: ${v.nodes.map((n) => n.target.join(' ')).join(', ')}`);
  50  | }
  51  | 
  52  | async function expectOneShellAroundTheScreen(page: Page) {
  53  |   await expect(page.getByRole('main'), 'main landmarks').toHaveCount(1);
  54  |   expect(await page.locator('[data-region]').count(), 'the screen’s data-regions').toBeGreaterThan(0);
  55  |   expect(await regionsOutsideMain(page), 'data-regions outside the one main').toEqual([]);
  56  |   await expect(banner(page), 'banner landmarks (a header outside the main)').toHaveCount(1);
  57  |   await expect(primaryNav(page), 'navs named Primary').toHaveCount(1);
  58  |   await expect(banner(page).getByRole('navigation', { name: 'Primary' }), 'the Primary nav inside the banner').toHaveCount(1);
  59  |   expect(await landmarkViolations(page), 'axe landmark-* violations').toEqual([]);
  60  | }
  61  | 
  62  | /** The Primary nav's links as [name, aria-current]. */
  63  | const navState = (page: Page) => primaryNav(page).getByRole('link').evaluateAll((links) =>
  64  |   links.map((a) => [(a.textContent ?? '').replace(/\s+/g, ' ').trim(), a.getAttribute('aria-current')]));
  65  | 
  66  | test('A11Y-1 · app-shell · Sam on /bookings at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation', async ({ page }) => {
  67  |   await preparePage(page);
  68  |   await samOnMyBookings(page);
  69  | 
  70  |   await expectOneShellAroundTheScreen(page);
  71  | });
  72  | 
  73  | test('A11Y-1 · app-shell · Priya on /admin/resources at 1440: one main holds every data-region, one banner holds the nav named Primary, and axe finds no landmark-* violation', async ({ page }) => {
  74  |   await preparePage(page);
  75  |   await priyaOnResources(page);
  76  | 
  77  |   await expectOneShellAroundTheScreen(page);
  78  | });
  79  | 
  80  | test('USER-2 · app-shell · Sam on /bookings: the Primary nav is exactly Find, My bookings, Activity with My bookings current, the header reads "Sam Okafor · Member", and there is a Sign out button', async ({ page }) => {
  81  |   await preparePage(page);
  82  |   await samOnMyBookings(page);
  83  | 
  84  |   expect(await navState(page), 'the Primary nav’s links and aria-current').toEqual(MEMBER_NAV.map((name) => [name, name === 'My bookings' ? 'page' : null]));
  85  |   await expect(banner(page).getByText(`${sam.name} · Member`, { exact: true }), 'the signed-in user and role').toBeVisible();
  86  |   await expect(signOut(page), 'the Sign out button').toBeVisible();
  87  | });
  88  | 
  89  | test('USER-2 · app-shell · Priya on /admin/resources: the Primary nav is exactly Find, My bookings, All bookings, Resources, Users, Utilisation, Activity with Resources current, the header reads "Priya Shah · Admin", and there is a Sign out button', async ({ page }) => {
  90  |   await preparePage(page);
  91  |   await priyaOnResources(page);
  92  | 
  93  |   expect(await navState(page), 'the Primary nav’s links and aria-current').toEqual(ADMIN_NAV.map((name) => [name, name === 'Resources' ? 'page' : null]));
  94  |   await expect(banner(page).getByText(`${priya.name} · Admin`, { exact: true }), 'the signed-in user and role').toBeVisible();
  95  |   await expect(signOut(page), 'the Sign out button').toBeVisible();
  96  | });
  97  | 
  98  | test('A11Y-1 · app-shell · Sam on /bookings at 390: Tab from the top focuses the skip link, Enter moves focus to the shell’s main, and the next Tab reaches the booking list’s first control, not a nav link', async ({ page }) => {
  99  |   await page.setViewportSize({ width: 390, height: 844 });
  100 |   await preparePage(page);
  101 |   await samOnMyBookings(page);
  102 | 
  103 |   // F3/5: the Tab starts from the top of the document, not where loading left focus.
  104 |   await page.evaluate(() => {
  105 |     (document.activeElement as HTMLElement | null)?.blur?.();
  106 |     const start = document.createElement('span');
  107 |     start.tabIndex = -1;
  108 |     document.body.prepend(start);
  109 |     start.focus({ preventScroll: true });
  110 |     start.remove();
  111 |   });
  112 |   await page.keyboard.press('Tab');
  113 |   await expect(skipLink(page), 'the first Tab from the top').toBeFocused();
  114 | 
  115 |   await page.keyboard.press('Enter');
  116 |   await expect(page.getByRole('main'), 'focus after Enter on the skip link').toBeFocused();
  117 | 
  118 |   await page.keyboard.press('Tab');
  119 |   const next = await page.evaluate(() => {
  120 |     const el = document.activeElement;
  121 |     const list = document.querySelector('[data-region="booking-list"]');
  122 |     const first = list?.querySelector('a[href], button:not([disabled]), input:not([type="hidden"]):not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])') ?? null;
  123 |     return {
  124 |       focused: el ? `${el.tagName.toLowerCase()} "${(el.textContent ?? '').replace(/\s+/g, ' ').trim().slice(0, 60)}"` : 'nothing',
  125 |       inNav: !!el?.closest('nav[aria-label="Primary"]'),
  126 |       isFirstInList: first !== null && el === first,
  127 |     };
  128 |   });
  129 |   expect(next.inNav, `the Tab after the skip link reached ${next.focused}, in the Primary nav`).toBe(false);
  130 |   expect(next.isFirstInList, `the Tab after the skip link reached ${next.focused}, not the booking list’s first control`).toBe(true);
  131 | });
  132 | 
  133 | test('USER-2 · app-shell · Sam signs out from /bookings: sessionStorage holds no session, /sign-in draws no shell, and /bookings then redirects to /sign-in?returnUrl=%2Fbookings with no GET /api/bookings sent', async ({ page }) => {
  134 |   await preparePage(page);
  135 |   // His own demo-picker sign-in on this page (not signedInAs, whose init script would put the session back on the
  136 |   // next page load and so hide a sign-out that did not clear it).
  137 |   await page.goto('/sign-in');
  138 |   await page.locator('[data-region="demo-picker"]').getByRole('button', { name: /Sign in as Member/ }).click();
  139 |   await waitForStoredSession(page, 'Member');
  140 |   await page.goto('/bookings');
  141 |   await expect(bookingCards(page), 'GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn')
> 142 |     .toHaveCount(9, { timeout: READ_LIMIT });
      |      ^ Error: GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn
  143 | 
  144 |   await expect(signOut(page), 'the Sign out button in the banner on /bookings').toBeVisible({ timeout: 5_000 });
  145 |   await signOut(page).click();
  146 | 
  147 |   await expect(page, 'Sign out goes to /sign-in').toHaveURL('/sign-in');
  148 |   expect(await page.evaluate((key) => sessionStorage.getItem(key), SESSION_KEY), 'sessionStorage aries.session after Sign out').toBeNull();
  149 |   await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
  150 |   await expect(skipLink(page), 'the skip link on /sign-in').toHaveCount(0);
  151 |   await expect(banner(page), 'a banner on /sign-in').toHaveCount(0);
  152 |   await expect(primaryNav(page), 'the Primary nav on /sign-in').toHaveCount(0);
  153 |   await expect(page.getByRole('button', { name: 'Sign out' }), 'Sign out on /sign-in').toHaveCount(0);
  154 | 
  155 |   const reads = requestsTo(page, 'GET', '/api/bookings');
  156 |   await page.goto('/bookings');
  157 | 
  158 |   await expect(page, '/bookings after Sign out').toHaveURL('/sign-in?returnUrl=%2Fbookings');
  159 |   await expect(page.locator('[data-region="demo-picker"]'), 'the sign-in screen’s demo picker').toBeVisible();
  160 |   expect(reads.map((r) => r.url()), 'GET /api/bookings sent after Sign out').toEqual([]);
  161 | });
  162 | 
```