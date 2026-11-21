# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\admin-resource.spec.ts >> AUDIT-2 · F6-8.2 · admin-resource · success: See every change to Hampstead opens /activity?entityId=<Hampstead>, read once with that filter alone
- Location: parity\admin-resource.spec.ts:127:1

# Error details

```
Error: GET /api/activity-entries query

expect(received).toStrictEqual(expected) // deep equality

- Expected  - 0
+ Received  + 1

  Object {
    "entityId": "00000000-0000-4000-8000-200000000004",
+   "page": "1",
  }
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
        - heading "Activity" [level=1] [ref=e38]
        - paragraph [ref=e39]: Everyone’s activity, newest first · Times are UK time.
      - search "Filter activity" [ref=e41]:
        - generic [ref=e42]:
          - generic [ref=e43]:
            - generic [ref=e44]: User
            - combobox "User" [ref=e46] [cursor=pointer]:
              - option "Any user" [selected]
              - option "Aisha Rahman"
              - option "Ben Carter"
              - option "Jordan Lee"
              - option "Lucy Evans"
              - option "Maya Chen"
              - option "Priya Shah"
              - option "Sam Okafor"
              - option "Tom Hughes"
          - generic [ref=e47]:
            - generic [ref=e48]: Entity
            - combobox "Entity" [ref=e50] [cursor=pointer]:
              - option "Any entity" [selected]
              - option "Booking"
              - option "Catering order"
              - option "Block"
              - option "User"
          - generic [ref=e51]:
            - generic [ref=e52]: Action
            - combobox "Action" [ref=e54] [cursor=pointer]:
              - option "Any action" [selected]
              - option "Booking created"
              - option "Booking cancelled"
              - option "Booking released"
              - option "Catering ordered"
              - option "Block created"
              - option "User deactivated"
          - generic [ref=e55]:
            - generic [ref=e56]: Channel
            - combobox "Channel" [ref=e58] [cursor=pointer]:
              - option "Any channel" [selected]
              - option "UI"
              - option "Assistant"
              - option "System"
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
          - button "Filter activity" [ref=e78] [cursor=pointer]
        - generic [ref=e83]:
          - status [ref=e84]: 44 entries match
          - list "Filters applied" [ref=e85]:
            - listitem [ref=e86]:
              - generic [ref=e87]: Record
              - text: Hampstead 25/11/2026 09:00–10:00
          - link "Clear filters" [ref=e88] [cursor=pointer]:
            - /url: /activity
      - generic [ref=e89]:
        - list "Activity entries, newest first" [ref=e90]:
          - listitem [ref=e91]:
            - group [ref=e92]:
              - generic "23/11/2026 09:13 Sam Okafor booked Hampstead 25/11/2026 09:00–10:00 Assistant" [ref=e93] [cursor=pointer]:
                - time [ref=e94]: 23/11/2026 09:13
                - generic [ref=e95]: Sam Okafor booked Hampstead 25/11/2026 09:00–10:00
                - generic [ref=e97]: Assistant
          - listitem [ref=e106]:
            - group [ref=e107]:
              - generic "20/11/2026 10:00 Tom Hughes booked Hampstead 27/11/2026 14:00–15:00 System" [ref=e108] [cursor=pointer]:
                - time [ref=e109]: 20/11/2026 10:00
                - generic [ref=e110]: Tom Hughes booked Hampstead 27/11/2026 14:00–15:00
                - generic [ref=e112]: System
          - listitem [ref=e120]:
            - group [ref=e121]:
              - generic "18/11/2026 17:00 Aisha Rahman cancelled Hampstead 19/11/2026 11:00–12:00 System" [ref=e122] [cursor=pointer]:
                - time [ref=e123]: 18/11/2026 17:00
                - generic [ref=e124]: Aisha Rahman cancelled Hampstead 19/11/2026 11:00–12:00
                - generic [ref=e126]: System
          - listitem [ref=e134]:
            - group [ref=e135]:
              - generic "16/11/2026 11:00 Aisha Rahman booked Hampstead 19/11/2026 11:00–12:00 System" [ref=e136] [cursor=pointer]:
                - time [ref=e137]: 16/11/2026 11:00
                - generic [ref=e138]: Aisha Rahman booked Hampstead 19/11/2026 11:00–12:00
                - generic [ref=e140]: System
          - listitem [ref=e148]:
            - group [ref=e149]:
              - generic "14/11/2026 15:30 Aisha Rahman booked Hampstead 20/11/2026 15:30–16:30 System" [ref=e150] [cursor=pointer]:
                - time [ref=e151]: 14/11/2026 15:30
                - generic [ref=e152]: Aisha Rahman booked Hampstead 20/11/2026 15:30–16:30
                - generic [ref=e154]: System
          - listitem [ref=e162]:
            - group [ref=e163]:
              - generic "14/11/2026 10:00 Jordan Lee ordered Vegan lunch box System" [ref=e164] [cursor=pointer]:
                - time [ref=e165]: 14/11/2026 10:00
                - generic [ref=e166]: Jordan Lee ordered Vegan lunch box
                - generic [ref=e168]: System
          - listitem [ref=e176]:
            - group [ref=e177]:
              - generic "14/11/2026 10:00 Jordan Lee booked Hampstead 18/11/2026 10:00–11:00 System" [ref=e178] [cursor=pointer]:
                - time [ref=e179]: 14/11/2026 10:00
                - generic [ref=e180]: Jordan Lee booked Hampstead 18/11/2026 10:00–11:00
                - generic [ref=e182]: System
          - listitem [ref=e190]:
            - group [ref=e191]:
              - generic "13/11/2026 09:15 Priya Shah cancelled Hampstead 13/11/2026 11:15–12:15 System" [ref=e192] [cursor=pointer]:
                - time [ref=e193]: 13/11/2026 09:15
                - generic [ref=e194]: Priya Shah cancelled Hampstead 13/11/2026 11:15–12:15
                - generic [ref=e196]: System
          - listitem [ref=e204]:
            - group [ref=e205]:
              - generic "12/11/2026 10:30 Jordan Lee booked Hampstead 17/11/2026 10:30–11:30 System" [ref=e206] [cursor=pointer]:
                - time [ref=e207]: 12/11/2026 10:30
                - generic [ref=e208]: Jordan Lee booked Hampstead 17/11/2026 10:30–11:30
                - generic [ref=e210]: System
          - listitem [ref=e218]:
            - group [ref=e219]:
              - generic "10/11/2026 17:00 Maya Chen booked Hampstead 16/11/2026 17:00–18:00 System" [ref=e220] [cursor=pointer]:
                - time [ref=e221]: 10/11/2026 17:00
                - generic [ref=e222]: Maya Chen booked Hampstead 16/11/2026 17:00–18:00
                - generic [ref=e224]: System
          - listitem [ref=e232]:
            - group [ref=e233]:
              - generic "10/11/2026 11:00 Jordan Lee booked Hampstead 11/11/2026 11:00–12:00 System" [ref=e234] [cursor=pointer]:
                - time [ref=e235]: 10/11/2026 11:00
                - generic [ref=e236]: Jordan Lee booked Hampstead 11/11/2026 11:00–12:00
                - generic [ref=e238]: System
          - listitem [ref=e246]:
            - group [ref=e247]:
              - generic "09/11/2026 16:30 Sam Okafor booked Hampstead 10/11/2026 16:30–17:30 System" [ref=e248] [cursor=pointer]:
                - time [ref=e249]: 09/11/2026 16:30
                - generic [ref=e250]: Sam Okafor booked Hampstead 10/11/2026 16:30–17:30
                - generic [ref=e252]: System
          - listitem [ref=e260]:
            - group [ref=e261]:
              - generic "09/11/2026 14:45 Maya Chen booked Hampstead 12/11/2026 14:45–15:45 System" [ref=e262] [cursor=pointer]:
                - time [ref=e263]: 09/11/2026 14:45
                - generic [ref=e264]: Maya Chen booked Hampstead 12/11/2026 14:45–15:45
                - generic [ref=e266]: System
          - listitem [ref=e274]:
            - group [ref=e275]:
              - generic "07/11/2026 11:15 Priya Shah booked Hampstead 13/11/2026 11:15–12:15 System" [ref=e276] [cursor=pointer]:
                - time [ref=e277]: 07/11/2026 11:15
                - generic [ref=e278]: Priya Shah booked Hampstead 13/11/2026 11:15–12:15
                - generic [ref=e280]: System
          - listitem [ref=e288]:
            - group [ref=e289]:
              - generic "04/11/2026 15:30 Tom Hughes booked Hampstead 09/11/2026 15:30–16:30 System" [ref=e290] [cursor=pointer]:
                - time [ref=e291]: 04/11/2026 15:30
                - generic [ref=e292]: Tom Hughes booked Hampstead 09/11/2026 15:30–16:30
                - generic [ref=e294]: System
          - listitem [ref=e302]:
            - group [ref=e303]:
              - generic "03/11/2026 11:15 Ben Carter booked Hampstead 05/11/2026 11:15–12:15 System" [ref=e304] [cursor=pointer]:
                - time [ref=e305]: 03/11/2026 11:15
                - generic [ref=e306]: Ben Carter booked Hampstead 05/11/2026 11:15–12:15
                - generic [ref=e308]: System
          - listitem [ref=e316]:
            - group [ref=e317]:
              - generic "01/11/2026 14:30 Aisha Rahman booked Hampstead 04/11/2026 14:30–15:30 System" [ref=e318] [cursor=pointer]:
                - time [ref=e319]: 01/11/2026 14:30
                - generic [ref=e320]: Aisha Rahman booked Hampstead 04/11/2026 14:30–15:30
                - generic [ref=e322]: System
          - listitem [ref=e330]:
            - group [ref=e331]:
              - generic "31/10/2026 15:15 Ben Carter ordered Coffee and tea System" [ref=e332] [cursor=pointer]:
                - time [ref=e333]: 31/10/2026 15:15
                - generic [ref=e334]: Ben Carter ordered Coffee and tea
                - generic [ref=e336]: System
          - listitem [ref=e344]:
            - group [ref=e345]:
              - generic "31/10/2026 15:15 Ben Carter booked Hampstead 06/11/2026 15:15–16:15 System" [ref=e346] [cursor=pointer]:
                - time [ref=e347]: 31/10/2026 15:15
                - generic [ref=e348]: Ben Carter booked Hampstead 06/11/2026 15:15–16:15
                - generic [ref=e350]: System
          - listitem [ref=e358]:
            - group [ref=e359]:
              - generic "31/10/2026 13:00 Tom Hughes booked Hampstead 02/11/2026 13:00–14:00 System" [ref=e360] [cursor=pointer]:
                - time [ref=e361]: 31/10/2026 13:00
                - generic [ref=e362]: Tom Hughes booked Hampstead 02/11/2026 13:00–14:00
                - generic [ref=e364]: System
          - listitem [ref=e372]:
            - group [ref=e373]:
              - generic "27/10/2026 11:00 Tom Hughes booked Hampstead 28/10/2026 11:00–12:00 System" [ref=e374] [cursor=pointer]:
                - time [ref=e375]: 27/10/2026 11:00
                - generic [ref=e376]: Tom Hughes booked Hampstead 28/10/2026 11:00–12:00
                - generic [ref=e378]: System
          - listitem [ref=e386]:
            - group [ref=e387]:
              - generic "26/10/2026 14:30 Ben Carter booked Hampstead 30/10/2026 14:30–15:30 System" [ref=e388] [cursor=pointer]:
                - time [ref=e389]: 26/10/2026 14:30
                - generic [ref=e390]: Ben Carter booked Hampstead 30/10/2026 14:30–15:30
                - generic [ref=e392]: System
          - listitem [ref=e400]:
            - group [ref=e401]:
              - generic "25/10/2026 15:15 Priya Shah booked Hampstead 27/10/2026 15:15–16:15 System" [ref=e402] [cursor=pointer]:
                - time [ref=e403]: 25/10/2026 15:15
                - generic [ref=e404]: Priya Shah booked Hampstead 27/10/2026 15:15–16:15
                - generic [ref=e406]: System
          - listitem [ref=e414]:
            - group [ref=e415]:
              - generic "20/10/2026 16:30 Aisha Rahman booked Hampstead 26/10/2026 15:30–16:30 System" [ref=e416] [cursor=pointer]:
                - time [ref=e417]: 20/10/2026 16:30
                - generic [ref=e418]: Aisha Rahman booked Hampstead 26/10/2026 15:30–16:30
                - generic [ref=e420]: System
          - listitem [ref=e428]:
            - group [ref=e429]:
              - generic "20/10/2026 14:15 Priya Shah booked Hampstead 21/10/2026 14:15–15:15 System" [ref=e430] [cursor=pointer]:
                - time [ref=e431]: 20/10/2026 14:15
                - generic [ref=e432]: Priya Shah booked Hampstead 21/10/2026 14:15–15:15
                - generic [ref=e434]: System
        - navigation "Pages" [ref=e442]:
          - paragraph [ref=e443]: 1–25 of 44 entries · page 1 of 2
          - list [ref=e444]:
            - listitem [ref=e445]:
              - link "Previous" [disabled] [ref=e446]
            - listitem [ref=e450]:
              - link "Page 1" [ref=e451] [cursor=pointer]:
                - /url: "?page=1"
                - text: "1"
            - listitem [ref=e452]:
              - link "Page 2" [ref=e453] [cursor=pointer]:
                - /url: "?page=2"
                - text: "2"
            - listitem [ref=e454]:
              - link "Next" [ref=e455] [cursor=pointer]:
                - /url: "?page=2"
```

# Test source

```ts
  47  | }
  48  | 
  49  | /** … → the confirm dialog, with the reason given (confirm). */
  50  | async function askToRetireHampstead(page: Page) {
  51  |   await startRetiring(page, hampstead.id, hampstead.name);
  52  |   await retire(page).getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) }).click();
  53  |   await retire(page).getByLabel(/Reason/).fill(retirement.request.reason);
  54  | }
  55  | 
  56  | const confirmRetirement = (page: Page) => retire(page).locator('[data-comp^="confirm-dialog"]').getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) });
  57  | 
  58  | const states: Record<string, Reach> = {
  59  |   ready: (page) => openReady(page, boardRoom.id, boardRoom.name),
  60  | 
  61  |   // F6/3: utilisation-summary (in scope from F6) has its own read, so the signed loading page holds it as well as the
  62  |   // resource read; both are in flight.
  63  |   loading: async (page) => {
  64  |     const read = await hold(page, readOf(boardRoom.id));
  65  |     const use = await hold(page, api('GET', '/api/utilisation', { resourceId: boardRoom.id }));
  66  |     await open(page, boardRoom.id);
  67  |     await Promise.all([read.sent, use.sent]);
  68  |   },
  69  | 
  70  |   error: async (page) => {
  71  |     await answer(page, readOf(boardRoom.id), 500, problem(500, 'Something went wrong'));
  72  |     await open(page, boardRoom.id);
  73  |     await expect(form(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  74  |   },
  75  | 
  76  |   busy: async (page) => {
  77  |     const retiring = await hold(page, api('POST', `/api/resources/${hampstead.id}/retirement`));
  78  |     await askToRetireHampstead(page);
  79  |     await confirmRetirement(page).click();
  80  |     await retiring.sent;
  81  |   },
  82  | 
  83  |   success: async (page) => {
  84  |     const retired = { ...apiResource(hampstead), retired: true };
  85  |     const affected = futureBookingsOf(hampstead.id).filter((b) => retirement.response.affectedBookings.includes(b.id));
  86  |     await askToRetireHampstead(page);
  87  |     await answer(page, readOf(hampstead.id), 200, retired);
  88  |     await answer(page, api('POST', `/api/resources/${hampstead.id}/retirement`), 200, { resource: retired, affectedBookings: affected });
  89  |     await confirmRetirement(page).click();
  90  |     await expect(retire(page).locator('[data-comp^="success-banner"]')).toBeVisible();
  91  |   },
  92  | 
  93  |   // Shape errors, caught before anything is sent or by the API's 400: the name and the seats emptied.
  94  |   violation: async (page) => {
  95  |     await openReady(page, boardRoom.id, boardRoom.name);
  96  |     await form(page).getByLabel('Name').fill('');
  97  |     await form(page).getByLabel('Seats').fill('');
  98  |     await form(page).getByRole('button', { name: 'Save resource' }).click();
  99  |     await expect(form(page).locator('[data-comp^="error-summary"]')).toBeVisible();
  100 |   },
  101 | 
  102 |   // Found at F5 green (B1): the signed preview page shows the retire preview and the rules' preview together, so its
  103 |   // state is reached with both (retireWithTheRulesPreview, in the F5 section below).
  104 |   preview: (page) => retireWithTheRulesPreview(page),
  105 | 
  106 |   confirm: askToRetireHampstead,
  107 | 
  108 |   // Signed in as Admin, the read refused for the role (the API decides, web-architecture C5), with the API's own role
  109 |   // refusal (api-contract C2.8, F3/10).
  110 |   forbidden: async (page) => {
  111 |     await answer(page, readOf(boardRoom.id), 403, roleRefused(`/api/resources/${boardRoom.id}`));
  112 |     await open(page, boardRoom.id);
  113 |     await expect(form(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  114 |   },
  115 | };
  116 | 
  117 | parityTests(SCREEN, states, { presenceOnly: ['block'] });
  118 | 
  119 | test('A11Y-1 · admin-resource · axe', async ({ context }) => {
  120 |   expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
  121 | });
  122 | 
  123 | // F6/8 (F6-8.2): api-contract C8.8, "A booking or resource page links here with entityId set". The success state as
  124 | // its parity test reaches and checks it (the retirement answered, so the shared database keeps Hampstead in service),
  125 | // then the banner's history link followed: the activity page opens on Hampstead's own history, read once with
  126 | // entityId and no other filter, never the unfiltered list of every user's entries.
  127 | test('AUDIT-2 · F6-8.2 · admin-resource · success: See every change to Hampstead opens /activity?entityId=<Hampstead>, read once with that filter alone', async ({ page }) => {
  128 |   await preparePage(page);
  129 |   await states.success(page);
  130 |   await expectParity(page, SCREEN, 'success', regionsInScope(SCREEN), { presenceOnly: ['block'] });
  131 | 
  132 |   const activityReads: Request[] = [];
  133 |   page.on('request', (r) => {
  134 |     if (r.method() === 'GET' && new URL(r.url()).pathname === '/api/activity-entries') activityReads.push(r);
  135 |   });
  136 |   const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === '/api/activity-entries', { timeout: 10_000 });
  137 |   await retire(page).locator('[data-comp^="success-banner"]').getByRole('link', { name: `See every change to ${hampstead.name}`, exact: true }).click();
  138 |   await page.waitForURL((url) => url.pathname === '/activity');
  139 | 
  140 |   const opened = new URL(page.url());
  141 |   expect(opened.pathname).toBe('/activity');
  142 |   expect(Object.fromEntries(opened.searchParams), 'the activity page URL').toStrictEqual({ entityId: hampstead.id });
  143 |   await read;
  144 |   await expect(page.locator('[data-region="entries"]')).not.toHaveAttribute('aria-busy', 'true');
  145 |   expect(activityReads.length, 'GET /api/activity-entries requests').toBe(1);
  146 |   const query = Object.fromEntries(new URL(activityReads[0]!.url()).searchParams);
> 147 |   expect(query, 'GET /api/activity-entries query').toStrictEqual({ entityId: hampstead.id });
      |                                                    ^ Error: GET /api/activity-entries query
  148 | });
  149 | 
  150 | // F3/10 (F3-10.5): the name and seats emptied are caught by the form's shape check before anything is sent, and its
  151 | // summary reads the signed lines of docs/design/screens/admin-resource/violation.html:51-52, word for word, in order.
  152 | test('RES-2 · admin-resource · emptied name and seats read the signed shape messages, in order, and send no PUT', async ({ page }) => {
  153 |   const putsSent: string[] = [];
  154 |   page.on('request', (request) => {
  155 |     if (request.method() === 'PUT' && new URL(request.url()).pathname.startsWith('/api/resources/')) putsSent.push(request.url());
  156 |   });
  157 |   await preparePage(page);
  158 |   await states.violation(page);
  159 | 
  160 |   await expect(form(page).locator('.k-error-summary__list li')).toHaveText([
  161 |     'The name is empty. Enter a name for this resource.',
  162 |     'Seats is empty. Enter a whole number of seats, 1 or more.',
  163 |   ]);
  164 |   expect(putsSent, 'PUT /api/resources/{id} requests').toEqual([]);
  165 | });
  166 | 
  167 | // F3/10 (F3-10.6): the read refused with the API's real role refusal shows the screen's own signed line
  168 | // (docs/design/screens/admin-resource/forbidden.html:47-48, web-architecture C7), never the API's detail.
  169 | test('USER-2 · admin-resource · forbidden shows its own signed line, not the API detail', async ({ page }) => {
  170 |   await preparePage(page);
  171 |   await states.forbidden(page);
  172 | 
  173 |   const alert = form(page).locator('[data-comp^="inline-alert"]');
  174 |   await expect(alert.locator('.k-inline-alert__title')).toHaveText('You don’t have access to this.');
  175 |   await expect(alert.locator('.k-inline-alert__text'))
  176 |     .toHaveText('Resource settings are for admins, and you are signed in as a member. Go back to find to book a room.');
  177 |   await expect(page.locator('main')).not.toContainText(ROLE_REFUSED_DETAIL);
  178 | });
  179 | 
  180 | // bug1 (CI run 44450638491): busy holds the retirement unanswered so that the one shared database keeps Hampstead in
  181 | // service, but a held request is no guarantee. In CI's A11Y-1 · admin-resource · axe the busy page at 390 closed with
  182 | // its POST still held; the next page's real read of Hampstead said retired (CI's trace, 03:22:57 false, 03:22:59
  183 | // true), and every later Retire Hampstead click waited out its test (busy, success, confirm · 390; the axe test at its
  184 | // 9-minute limit). Here the hold is let go on purpose with page.unrouteAll(), which sends a held request on
  185 | // (Playwright 1.65.1), as the closing page did by chance; the next test, on the same worker and in this fixed order,
  186 | // must still read the seed.
  187 | test.describe.serial('admin-resource · held writes and the shared database', () => {
  188 |   test('A11Y-1 · admin-resource · busy, then its held retirement let go, as a closing page can let it go', async ({ page }) => {
  189 |     const writes: Request[] = [];
  190 |     page.on('request', (r) => {
  191 |       if (r.method() === 'POST' && new URL(r.url()).pathname.startsWith('/api/resources/')) writes.push(r);
  192 |     });
  193 |     await preparePage(page);
  194 |     await states.busy(page);
  195 |     expect(writes.map((w) => new URL(w.url()).pathname), 'busy holds one write').toEqual([`/api/resources/${hampstead.id}/retirement`]);
  196 |     await page.unrouteAll();
  197 |     await Promise.all(writes.map((w) => w.response()));
  198 |   });
  199 | 
  200 |   test('A11Y-1 · admin-resource · Hampstead after busy is still in service as seeded, its Retire button there', async ({ page }) => {
  201 |     await preparePage(page);
  202 |     const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === `/api/resources/${hampstead.id}`);
  203 |     await openReady(page, hampstead.id, hampstead.name);
  204 |     const body = (await (await read).json()) as { retired: boolean };
  205 |     expect(body.retired, `GET /api/resources/${hampstead.id}: ${hampstead.name} is already retired, which the seed is not; a busy state's held POST /api/resources/${hampstead.id}/retirement reached the shared database`).toBe(false);
  206 |     await expect(form(page).getByRole('button', { name: new RegExp(`^Retire ${hampstead.name}`) }),
  207 |       `${hampstead.name}'s Retire button in resource-form (gone once it is retired)`).toHaveCount(1);
  208 |   });
  209 | });
  210 | 
  211 | // F4 (RES-5, RES-2, UX-1, UX-2): the block region's behaviour and the retire preview's real read, added after F3's
  212 | // tests above, which stay as they are (F3's parity keeps `block` presence-only; these check it in full). The block
  213 | // is variant block-res5's: Board Room, Tue 24/11/2026 08:00–19:00, "Projector replacement". It clashes with Priya
  214 | // Shah's Supplier meeting 13:00–16:00 (seed 826), so the first POST is the real API's 409 with clashingBookings[],
  215 | // which writes nothing; the confirm (cancelClashes: true) is held, never sent, so the shared database keeps 826
  216 | // (bug1). Block states taken: ready (the empty form) and preview (the clash listed first). Its busy and success
  217 | // states are the retire flow's, on Hampstead, with the block form idle as in ready.
  218 | const blockRegion = (page: Page) => page.locator('[data-region="block"]');
  219 | const blocksPath = `/api/resources/${boardRoom.id}/blocks`;
  220 | const blockVariant = variant<{ request: { start: string; end: string; reason: string } }>('block-res5');
  221 | const blockConfirm = (page: Page) => blockRegion(page).getByRole('button', { name: /^(Block Board Room and cancel 1 booking|Blocking…)$/ });
  222 | const bodyOfPost = (r: Request) => JSON.parse(r.postData() ?? '{}') as Record<string, unknown>;
  223 | 
  224 | function blockPostsOf(page: Page): Request[] {
  225 |   const posts: Request[] = [];
  226 |   page.on('request', (r) => {
  227 |     if (r.method() === 'POST' && new URL(r.url()).pathname === blocksPath) posts.push(r);
  228 |   });
  229 |   return posts;
  230 | }
  231 | 
  232 | async function typeIntoBlock(page: Page, label: string | RegExp, value: string) {
  233 |   const field = blockRegion(page).getByLabel(label, typeof label === 'string' ? { exact: true } : {});
  234 |   await field.fill(value);
  235 |   await field.press('Escape');
  236 |   await field.blur();
  237 | }
  238 | 
  239 | /** Board Room → the block form filled as variant block-res5 and Block Board Room pressed (the API's 409 comes back). */
  240 | async function blockBoardRoom(page: Page) {
  241 |   await openReady(page, boardRoom.id, boardRoom.name);
  242 |   await typeIntoBlock(page, 'From date', '24/11/2026');
  243 |   await typeIntoBlock(page, 'From time', '08:00');
  244 |   await typeIntoBlock(page, 'To date', '24/11/2026');
  245 |   await typeIntoBlock(page, 'To time', '19:00');
  246 |   await typeIntoBlock(page, /^Reason/, blockVariant.request.reason);
  247 |   await blockRegion(page).getByRole('button', { name: /^Block Board Room$/ }).click();
```