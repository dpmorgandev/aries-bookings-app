# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: journeys\app-shell.spec.ts >> A11Y-1 · app-shell · Sam on /bookings at 390: Tab from the top focuses the skip link, Enter moves focus to the shell’s main, and the next Tab reaches the booking list’s first control, not a nav link
- Location: journeys\app-shell.spec.ts:98:1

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
        - heading "My bookings" [level=1] [ref=e31]
        - paragraph [ref=e32]: For Sam Okafor · Times are UK time.
      - generic [ref=e33]:
        - region "Upcoming · 5" [ref=e34]:
          - heading "Upcoming · 5" [level=2] [ref=e35]
          - list "Upcoming · 5" [ref=e36]:
            - listitem [ref=e37]:
              - article [ref=e38]:
                - generic [ref=e39]:
                  - paragraph [ref=e40]: Mon 23/11/2026
                  - paragraph [ref=e41]: 10:15–11:15
                - generic [ref=e42]:
                  - generic [ref=e43]:
                    - heading [level=3] [ref=e44]:
                      - link "Focus Pod 1" [ref=e45] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000838
                    - generic [ref=e46]:
                      - generic [ref=e47]: "1"
                      - generic [ref=e48]: / 2
                    - generic [ref=e49]: people / seats
                  - paragraph [ref=e50]: Interview prep
                  - paragraph [ref=e51]: For Sam Okafor
                - generic [ref=e52]: Confirmed
            - listitem [ref=e58]:
              - article [ref=e59]:
                - generic [ref=e60]:
                  - paragraph [ref=e61]: Tue 24/11/2026
                  - paragraph [ref=e62]: 13:00–14:00
                - generic [ref=e63]:
                  - generic [ref=e64]:
                    - heading [level=3] [ref=e65]:
                      - link "Thames" [ref=e66] [cursor=pointer]:
                        - /url: /bookings/01a207d9-2100-7c45-a35b-3831602d1503
                    - generic [ref=e67]:
                      - generic [ref=e68]: "6"
                      - generic [ref=e69]: / 8
                    - generic [ref=e70]: people / seats
                  - paragraph [ref=e71]: Team workshop
                  - paragraph [ref=e72]: For Sam Okafor
                - generic [ref=e73]: Confirmed
            - listitem [ref=e79]:
              - article [ref=e80]:
                - generic [ref=e81]:
                  - paragraph [ref=e82]: Wed 25/11/2026
                  - paragraph [ref=e83]: 09:00–10:00
                - generic [ref=e84]:
                  - generic [ref=e85]:
                    - heading [level=3] [ref=e86]:
                      - link "Hampstead" [ref=e87] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000819
                    - generic [ref=e88]:
                      - generic [ref=e89]: "2"
                      - generic [ref=e90]: / 4
                    - generic [ref=e91]: people / seats
                  - paragraph [ref=e92]: 1:1
                  - paragraph [ref=e93]: For Sam Okafor
                - generic [ref=e94]: Confirmed
            - listitem [ref=e100]:
              - article [ref=e101]:
                - generic [ref=e102]:
                  - paragraph [ref=e103]: Wed 25/11/2026
                  - paragraph [ref=e104]: 09:00–15:00
                - generic [ref=e105]:
                  - generic [ref=e106]:
                    - heading [level=3] [ref=e107]:
                      - link "Pool Car 1" [ref=e108] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000836
                    - generic [ref=e109]:
                      - generic [ref=e110]: "2"
                      - generic [ref=e111]: / 5
                    - generic [ref=e112]: people / seats
                  - paragraph [ref=e113]: Budget review
                  - paragraph [ref=e114]: For Sam Okafor · AR24 BKA
                - generic [ref=e115]: Confirmed
            - listitem [ref=e121]:
              - article [ref=e122]:
                - generic [ref=e123]:
                  - paragraph [ref=e124]: Tue 01/12/2026
                  - paragraph [ref=e125]: 11:00–12:00
                - generic [ref=e126]:
                  - generic [ref=e127]:
                    - heading [level=3] [ref=e128]:
                      - link "Focus Pod 1" [ref=e129] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000832
                    - generic [ref=e130]:
                      - generic [ref=e131]: "2"
                      - generic [ref=e132]: / 2
                    - generic [ref=e133]: people / seats
                  - paragraph [ref=e134]: Interview
                  - paragraph [ref=e135]: For Sam Okafor
                - generic [ref=e136]: Confirmed
        - region "Past · 111" [ref=e142]:
          - heading "Past · 111" [level=2] [ref=e143]
          - list "Past · 111" [ref=e144]:
            - listitem [ref=e145]:
              - article [ref=e146]:
                - generic [ref=e147]:
                  - paragraph [ref=e148]: Fri 20/11/2026
                  - paragraph [ref=e149]: 17:30–18:30
                - generic [ref=e150]:
                  - generic [ref=e151]:
                    - heading [level=3] [ref=e152]:
                      - link "Kew" [ref=e153] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000774
                    - generic [ref=e154]:
                      - generic [ref=e155]: "5"
                      - generic [ref=e156]: / 6
                    - generic [ref=e157]: people / seats
                  - paragraph [ref=e158]: Interview
                  - paragraph [ref=e159]: For Sam Okafor
                - generic [ref=e160]: Confirmed
            - listitem [ref=e166]:
              - article [ref=e167]:
                - generic [ref=e168]:
                  - paragraph [ref=e169]: Fri 20/11/2026
                  - paragraph [ref=e170]: 08:45–16:45
                - generic [ref=e171]:
                  - generic [ref=e172]:
                    - heading [level=3] [ref=e173]:
                      - link "Pool Car 1" [ref=e174] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000812
                    - generic [ref=e175]:
                      - generic [ref=e176]: "3"
                      - generic [ref=e177]: / 5
                    - generic [ref=e178]: people / seats
                  - paragraph [ref=e179]: Airport pick-up
                  - paragraph [ref=e180]: For Sam Okafor · AR24 BKA
                - generic [ref=e181]: Confirmed
            - listitem [ref=e187]:
              - article [ref=e188]:
                - generic [ref=e189]:
                  - paragraph [ref=e190]: Thu 19/11/2026
                  - paragraph [ref=e191]: 15:15–18:15
                - generic [ref=e192]:
                  - generic [ref=e193]:
                    - heading [level=3] [ref=e194]:
                      - link "Kew" [ref=e195] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000757
                    - generic [ref=e196]:
                      - generic [ref=e197]: "2"
                      - generic [ref=e198]: / 6
                    - generic [ref=e199]: people / seats
                  - paragraph [ref=e200]: Workshop
                  - paragraph [ref=e201]: For Sam Okafor
                - generic [ref=e202]: Confirmed
            - listitem [ref=e208]:
              - article [ref=e209]:
                - generic [ref=e210]:
                  - paragraph [ref=e211]: Thu 19/11/2026
                  - paragraph [ref=e212]: 12:00–17:00
                - generic [ref=e213]:
                  - generic [ref=e214]:
                    - heading [level=3] [ref=e215]:
                      - link "Pool Car 2" [ref=e216] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000814
                    - generic [ref=e217]:
                      - generic [ref=e218]: "3"
                      - generic [ref=e219]: / 5
                    - generic [ref=e220]: people / seats
                  - paragraph [ref=e221]: Site visit
                  - paragraph [ref=e222]: For Sam Okafor · AR24 BKB
                - generic [ref=e223]: Confirmed
            - listitem [ref=e229]:
              - article [ref=e230]:
                - generic [ref=e231]:
                  - paragraph [ref=e232]: Wed 18/11/2026
                  - paragraph [ref=e233]: 11:30–13:30
                - generic [ref=e234]:
                  - generic [ref=e235]:
                    - heading [level=3] [ref=e236]:
                      - link "Thames" [ref=e237] [cursor=pointer]:
                        - /url: /bookings/00000000-0000-4000-8000-400000000735
                    - generic [ref=e238]:
                      - generic [ref=e239]: "5"
                      - generic [ref=e240]: / 8
                    - generic [ref=e241]: people / seats
                  - paragraph [ref=e242]: Supplier meeting
                  - paragraph [ref=e243]: For Sam Okafor
                - generic [ref=e244]: Confirmed
          - navigation "Pages" [ref=e250]:
            - paragraph [ref=e251]: 1–5 of 111 past bookings · page 1 of 23
            - list [ref=e252]:
              - listitem [ref=e253]:
                - link "Previous" [disabled] [ref=e254]
              - listitem [ref=e258]:
                - link "Page 1" [ref=e259] [cursor=pointer]:
                  - /url: /bookings?pastPage=1
                  - text: "1"
              - listitem [ref=e260]:
                - link "Page 2" [ref=e261] [cursor=pointer]:
                  - /url: /bookings?pastPage=2
                  - text: "2"
              - listitem [aria-hidden] [ref=e262]: …
              - listitem [ref=e263]:
                - link "Page 23" [ref=e264] [cursor=pointer]:
                  - /url: /bookings?pastPage=23
                  - text: "23"
              - listitem [ref=e265]:
                - link "Next" [ref=e266] [cursor=pointer]:
                  - /url: /bookings?pastPage=2
```

# Test source

```ts
  1   | import AxeBuilder from '@axe-core/playwright';
  2   | import { Page, expect, test } from '@playwright/test';
  3   | import { SESSION_KEY, preparePage, signedInAs, waitForStoredSession } from '../support/app';
  4   | import { priya, requestsTo, sam } from '../support/bookings';
  5   | import { resource } from '../support/fixture';
  6   | 
  7   | // F11, the app-shell (design-system C7, C10; web-architecture C5, C6), on the seeded app (criteria F4-6.2, F4-6.3,
  8   | // F4-6.4). Sam Okafor (the demo Member) on /bookings, Priya Shah (the demo Admin) on /admin/resources, both signed in
  9   | // through the real demo picker. The shell is checked by role and name, the way a screen reader meets it: one banner
  10  | // (the header outside the main) holding the nav named Primary, the one main holding every data-region, a Sign out
  11  | // button. Nothing is answered for the API; nothing is written but a sign-in.
  12  | const MEMBER_NAV = ['Find', 'My bookings', 'Activity'];
  13  | const ADMIN_NAV = ['Find', 'My bookings', 'All bookings', 'Resources', 'Users', 'Utilisation', 'Activity'];
  14  | 
  15  | const banner = (page: Page) => page.getByRole('banner');
  16  | const primaryNav = (page: Page) => page.getByRole('navigation', { name: 'Primary' });
  17  | const skipLink = (page: Page) => page.getByRole('link', { name: 'Skip to main content' });
  18  | const signOut = (page: Page) => banner(page).getByRole('button', { name: 'Sign out' });
  19  | const bookingCards = (page: Page) => page.locator('[data-region="booking-list"] [data-comp^="booking-card"]');
  20  | 
  21  | // bug2/4: every wait on a real API read has its own limit and names the read, so a stall reads as that read.
  22  | const READ_LIMIT = 15_000;
  23  | 
  24  | /** Sam on /bookings, ready: GET /api/bookings (upcoming and past) answered, his nine cards drawn. */
  25  | async function samOnMyBookings(page: Page) {
  26  |   await signedInAs(page, 'Member');
  27  |   await page.goto('/bookings');
  28  |   await expect(bookingCards(page), 'GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn')
> 29  |     .toHaveCount(9, { timeout: READ_LIMIT });
      |      ^ Error: GET /api/bookings (upcoming and past) answered and Sam’s nine booking cards drawn
  30  | }
  31  | 
  32  | /** Priya on /admin/resources, ready: GET /api/resources answered, the van's plate in the table. */
  33  | async function priyaOnResources(page: Page) {
  34  |   await signedInAs(page, 'Admin');
  35  |   await page.goto('/admin/resources');
  36  |   await expect(page.locator('[data-region="resource-table"]'), 'GET /api/resources answered and the seed’s van listed by its plate')
  37  |     .toContainText(resource('van').plate ?? '', { timeout: READ_LIMIT });
  38  | }
  39  | 
  40  | /** Every data-region that is not inside the page's one main, by id. */
  41  | const regionsOutsideMain = (page: Page) => page.evaluate(() => {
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
```