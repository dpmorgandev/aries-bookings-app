# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\activity.spec.ts >> activity · overflow · 1440
- Location: support\suite.ts:19:7

# Error details

```
Error: entries shows seed.cateringItems[vegan-lunch-box].name

expect(received).toContain(expected) // indexOf

Expected substring: "Vegan lunch box"
Received string:    "02/11/2026 11:00Priya Shah booked Kew 05/11/2026 11:00–13:00SystemEnd—none → 05/11/2026 13:00 Start—none → 05/11/2026 11:00 Title—none → Design review Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data02/11/2026 09:30Priya Shah booked Board Room 03/11/2026 09:30–11:00SystemEnd—none → 03/11/2026 11:00 Start—none → 03/11/2026 09:30 Title—none → 1:1 Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data02/11/2026 09:15Priya Shah booked Thames 05/11/2026 09:15–11:15SystemEnd—none → 05/11/2026 11:15 Start—none → 05/11/2026 09:15 Title—none → Sprint planning Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data02/11/2026 09:15Priya Shah booked Focus Pod 2 04/11/2026 09:15–11:15SystemEnd—none → 04/11/2026 11:15 Start—none → 04/11/2026 09:15 Title—none → Interview Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data02/11/2026 01:30Priya Shah cancelled Thames 02/11/2026 15:30–16:30SystemStatusConfirmed → Cancelled Cancelled at—none → 02/11/2026 01:30 Cancelled by—none → 00000000-0000-4000-8000-100000000001 Cancellation reason—none → Meeting moved online Why: Meeting moved online01/11/2026 10:00Priya Shah booked Focus Pod 1 05/11/2026 10:00–11:00SystemEnd—none → 05/11/2026 11:00 Start—none → 05/11/2026 10:00 Title—none → Design review Status—none → Confirmed Attendees—none → 1 Why: Seeded demo data31/10/2026 14:00Priya Shah booked Focus Pod 1 06/11/2026 14:00–16:00SystemEnd—none → 06/11/2026 16:00 Start—none → 06/11/2026 14:00 Title—none → Interview Status—none → Confirmed Attendees—none → 1 Why: Seeded demo data31/10/2026 11:30Priya Shah booked Focus Pod 2 05/11/2026 11:30–12:30SystemEnd—none → 05/11/2026 12:30 Start—none → 05/11/2026 11:30 Title—none → Client call Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data31/10/2026 09:30Priya Shah booked Board Room 05/11/2026 09:30–13:30SystemEnd—none → 05/11/2026 13:30 Start—none → 05/11/2026 09:30 Title—none → 1:1 Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data30/10/2026 15:30Priya Shah booked Focus Pod 1 04/11/2026 15:30–17:30SystemEnd—none → 04/11/2026 17:30 Start—none → 04/11/2026 15:30 Title—none → Team stand-up Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data30/10/2026 15:30Priya Shah booked Thames 02/11/2026 15:30–16:30SystemEnd—none → 02/11/2026 16:30 Start—none → 02/11/2026 15:30 Title—none → Design review Status—none → Confirmed Attendees—none → 6 Why: Seeded demo data30/10/2026 14:30Priya Shah booked Focus Pod 2 02/11/2026 14:30–15:30SystemEnd—none → 02/11/2026 15:30 Start—none → 02/11/2026 14:30 Title—none → Client call Status—none → Confirmed Attendees—none → 1 Why: Seeded demo data30/10/2026 12:45Priya Shah booked Focus Pod 1 05/11/2026 12:45–14:15SystemEnd—none → 05/11/2026 14:15 Start—none → 05/11/2026 12:45 Title—none → Workshop Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data30/10/2026 12:15Priya Shah booked Focus Pod 1 02/11/2026 12:15–14:15SystemEnd—none → 02/11/2026 14:15 Start—none → 02/11/2026 12:15 Title—none → Retrospective Status—none → Confirmed Attendees—none → 1 Why: Seeded demo data30/10/2026 11:45Priya Shah booked Board Room 03/11/2026 11:45–13:45SystemEnd—none → 03/11/2026 13:45 Start—none → 03/11/2026 11:45 Title—none → Retrospective Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data29/10/2026 18:00Priya Shah cancelled Thames 30/10/2026 11:00–15:00SystemStatusConfirmed → Cancelled Cancelled at—none → 29/10/2026 18:00 Cancelled by—none → 00000000-0000-4000-8000-100000000001 Cancellation reason—none → Client postponed Why: Client postponed29/10/2026 11:00Priya Shah booked Thames 30/10/2026 11:00–15:00SystemEnd—none → 30/10/2026 15:00 Start—none → 30/10/2026 11:00 Title—none → 1:1 Status—none → Confirmed Attendees—none → 6 Why: Seeded demo data29/10/2026 09:00Priya Shah booked Board Room 30/10/2026 09:00–10:00SystemEnd—none → 30/10/2026 10:00 Start—none → 30/10/2026 09:00 Title—none → Client call Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data28/10/2026 14:30Priya Shah booked Focus Pod 1 29/10/2026 14:30–16:30SystemEnd—none → 29/10/2026 16:30 Start—none → 29/10/2026 14:30 Title—none → Sprint planning Status—none → Confirmed Attendees—none → 1 Why: Seeded demo data28/10/2026 11:45Priya Shah booked Board Room 29/10/2026 11:45–12:45SystemEnd—none → 29/10/2026 12:45 Start—none → 29/10/2026 11:45 Title—none → Supplier meeting Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data27/10/2026 15:45Priya Shah booked Kew 02/11/2026 15:45–18:45SystemEnd—none → 02/11/2026 18:45 Start—none → 02/11/2026 15:45 Title—none → Client call Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data27/10/2026 15:15Priya Shah cancelled Thames 27/10/2026 17:15–18:15SystemStatusConfirmed → Cancelled Cancelled at—none → 27/10/2026 15:15 Cancelled by—none → 00000000-0000-4000-8000-100000000001 Cancellation reason—none → Meeting moved online Why: Meeting moved online27/10/2026 14:45Priya Shah booked Focus Pod 2 30/10/2026 14:45–15:45SystemEnd—none → 30/10/2026 15:45 Start—none → 30/10/2026 14:45 Title—none → Client call Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data27/10/2026 14:15Priya Shah booked Focus Pod 2 28/10/2026 14:15–16:15SystemEnd—none → 28/10/2026 16:15 Start—none → 28/10/2026 14:15 Title—none → Workshop Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data26/10/2026 17:15Priya Shah booked Thames 27/10/2026 17:15–18:15SystemEnd—none → 27/10/2026 18:15 Start—none → 27/10/2026 17:15 Title—none → Budget review Status—none → Confirmed Attendees—none → 7 Why: Seeded demo data51–75 of 143 entries · page 3 of 6Previous1234…6Next"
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
              - option "Any user"
              - option "Aisha Rahman"
              - option "Ben Carter"
              - option "Jordan Lee"
              - option "Lucy Evans"
              - option "Maya Chen"
              - option "Priya Shah" [selected]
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
          - status [ref=e84]: 143 entries match
          - list "Filters applied" [ref=e85]:
            - listitem [ref=e86]:
              - generic [ref=e87]: User
              - text: Priya Shah
          - link "Clear filters" [ref=e88] [cursor=pointer]:
            - /url: /activity
      - generic [ref=e89]:
        - list "Activity entries, newest first" [ref=e90]:
          - listitem [ref=e91]:
            - group [ref=e92]:
              - generic "02/11/2026 11:00 Priya Shah booked Kew 05/11/2026 11:00–13:00 System" [ref=e93] [cursor=pointer]:
                - time [ref=e94]: 02/11/2026 11:00
                - generic [ref=e95]: Priya Shah booked Kew 05/11/2026 11:00–13:00
                - generic [ref=e97]: System
          - listitem [ref=e105]:
            - group [ref=e106]:
              - generic "02/11/2026 09:30 Priya Shah booked Board Room 03/11/2026 09:30–11:00 System" [ref=e107] [cursor=pointer]:
                - time [ref=e108]: 02/11/2026 09:30
                - generic [ref=e109]: Priya Shah booked Board Room 03/11/2026 09:30–11:00
                - generic [ref=e111]: System
          - listitem [ref=e119]:
            - group [ref=e120]:
              - generic "02/11/2026 09:15 Priya Shah booked Thames 05/11/2026 09:15–11:15 System" [ref=e121] [cursor=pointer]:
                - time [ref=e122]: 02/11/2026 09:15
                - generic [ref=e123]: Priya Shah booked Thames 05/11/2026 09:15–11:15
                - generic [ref=e125]: System
          - listitem [ref=e133]:
            - group [ref=e134]:
              - generic "02/11/2026 09:15 Priya Shah booked Focus Pod 2 04/11/2026 09:15–11:15 System" [ref=e135] [cursor=pointer]:
                - time [ref=e136]: 02/11/2026 09:15
                - generic [ref=e137]: Priya Shah booked Focus Pod 2 04/11/2026 09:15–11:15
                - generic [ref=e139]: System
          - listitem [ref=e147]:
            - group [ref=e148]:
              - generic "02/11/2026 01:30 Priya Shah cancelled Thames 02/11/2026 15:30–16:30 System" [ref=e149] [cursor=pointer]:
                - time [ref=e150]: 02/11/2026 01:30
                - generic [ref=e151]: Priya Shah cancelled Thames 02/11/2026 15:30–16:30
                - generic [ref=e153]: System
          - listitem [ref=e161]:
            - group [ref=e162]:
              - generic "01/11/2026 10:00 Priya Shah booked Focus Pod 1 05/11/2026 10:00–11:00 System" [ref=e163] [cursor=pointer]:
                - time [ref=e164]: 01/11/2026 10:00
                - generic [ref=e165]: Priya Shah booked Focus Pod 1 05/11/2026 10:00–11:00
                - generic [ref=e167]: System
          - listitem [ref=e175]:
            - group [ref=e176]:
              - generic "31/10/2026 14:00 Priya Shah booked Focus Pod 1 06/11/2026 14:00–16:00 System" [ref=e177] [cursor=pointer]:
                - time [ref=e178]: 31/10/2026 14:00
                - generic [ref=e179]: Priya Shah booked Focus Pod 1 06/11/2026 14:00–16:00
                - generic [ref=e181]: System
          - listitem [ref=e189]:
            - group [ref=e190]:
              - generic "31/10/2026 11:30 Priya Shah booked Focus Pod 2 05/11/2026 11:30–12:30 System" [ref=e191] [cursor=pointer]:
                - time [ref=e192]: 31/10/2026 11:30
                - generic [ref=e193]: Priya Shah booked Focus Pod 2 05/11/2026 11:30–12:30
                - generic [ref=e195]: System
          - listitem [ref=e203]:
            - group [ref=e204]:
              - generic "31/10/2026 09:30 Priya Shah booked Board Room 05/11/2026 09:30–13:30 System" [ref=e205] [cursor=pointer]:
                - time [ref=e206]: 31/10/2026 09:30
                - generic [ref=e207]: Priya Shah booked Board Room 05/11/2026 09:30–13:30
                - generic [ref=e209]: System
          - listitem [ref=e217]:
            - group [ref=e218]:
              - generic "30/10/2026 15:30 Priya Shah booked Focus Pod 1 04/11/2026 15:30–17:30 System" [ref=e219] [cursor=pointer]:
                - time [ref=e220]: 30/10/2026 15:30
                - generic [ref=e221]: Priya Shah booked Focus Pod 1 04/11/2026 15:30–17:30
                - generic [ref=e223]: System
          - listitem [ref=e231]:
            - group [ref=e232]:
              - generic "30/10/2026 15:30 Priya Shah booked Thames 02/11/2026 15:30–16:30 System" [ref=e233] [cursor=pointer]:
                - time [ref=e234]: 30/10/2026 15:30
                - generic [ref=e235]: Priya Shah booked Thames 02/11/2026 15:30–16:30
                - generic [ref=e237]: System
          - listitem [ref=e245]:
            - group [ref=e246]:
              - generic "30/10/2026 14:30 Priya Shah booked Focus Pod 2 02/11/2026 14:30–15:30 System" [ref=e247] [cursor=pointer]:
                - time [ref=e248]: 30/10/2026 14:30
                - generic [ref=e249]: Priya Shah booked Focus Pod 2 02/11/2026 14:30–15:30
                - generic [ref=e251]: System
          - listitem [ref=e259]:
            - group [ref=e260]:
              - generic "30/10/2026 12:45 Priya Shah booked Focus Pod 1 05/11/2026 12:45–14:15 System" [ref=e261] [cursor=pointer]:
                - time [ref=e262]: 30/10/2026 12:45
                - generic [ref=e263]: Priya Shah booked Focus Pod 1 05/11/2026 12:45–14:15
                - generic [ref=e265]: System
          - listitem [ref=e273]:
            - group [ref=e274]:
              - generic "30/10/2026 12:15 Priya Shah booked Focus Pod 1 02/11/2026 12:15–14:15 System" [ref=e275] [cursor=pointer]:
                - time [ref=e276]: 30/10/2026 12:15
                - generic [ref=e277]: Priya Shah booked Focus Pod 1 02/11/2026 12:15–14:15
                - generic [ref=e279]: System
          - listitem [ref=e287]:
            - group [ref=e288]:
              - generic "30/10/2026 11:45 Priya Shah booked Board Room 03/11/2026 11:45–13:45 System" [ref=e289] [cursor=pointer]:
                - time [ref=e290]: 30/10/2026 11:45
                - generic [ref=e291]: Priya Shah booked Board Room 03/11/2026 11:45–13:45
                - generic [ref=e293]: System
          - listitem [ref=e301]:
            - group [ref=e302]:
              - generic "29/10/2026 18:00 Priya Shah cancelled Thames 30/10/2026 11:00–15:00 System" [ref=e303] [cursor=pointer]:
                - time [ref=e304]: 29/10/2026 18:00
                - generic [ref=e305]: Priya Shah cancelled Thames 30/10/2026 11:00–15:00
                - generic [ref=e307]: System
          - listitem [ref=e315]:
            - group [ref=e316]:
              - generic "29/10/2026 11:00 Priya Shah booked Thames 30/10/2026 11:00–15:00 System" [ref=e317] [cursor=pointer]:
                - time [ref=e318]: 29/10/2026 11:00
                - generic [ref=e319]: Priya Shah booked Thames 30/10/2026 11:00–15:00
                - generic [ref=e321]: System
          - listitem [ref=e329]:
            - group [ref=e330]:
              - generic "29/10/2026 09:00 Priya Shah booked Board Room 30/10/2026 09:00–10:00 System" [ref=e331] [cursor=pointer]:
                - time [ref=e332]: 29/10/2026 09:00
                - generic [ref=e333]: Priya Shah booked Board Room 30/10/2026 09:00–10:00
                - generic [ref=e335]: System
          - listitem [ref=e343]:
            - group [ref=e344]:
              - generic "28/10/2026 14:30 Priya Shah booked Focus Pod 1 29/10/2026 14:30–16:30 System" [ref=e345] [cursor=pointer]:
                - time [ref=e346]: 28/10/2026 14:30
                - generic [ref=e347]: Priya Shah booked Focus Pod 1 29/10/2026 14:30–16:30
                - generic [ref=e349]: System
          - listitem [ref=e357]:
            - group [ref=e358]:
              - generic "28/10/2026 11:45 Priya Shah booked Board Room 29/10/2026 11:45–12:45 System" [ref=e359] [cursor=pointer]:
                - time [ref=e360]: 28/10/2026 11:45
                - generic [ref=e361]: Priya Shah booked Board Room 29/10/2026 11:45–12:45
                - generic [ref=e363]: System
          - listitem [ref=e371]:
            - group [ref=e372]:
              - generic "27/10/2026 15:45 Priya Shah booked Kew 02/11/2026 15:45–18:45 System" [ref=e373] [cursor=pointer]:
                - time [ref=e374]: 27/10/2026 15:45
                - generic [ref=e375]: Priya Shah booked Kew 02/11/2026 15:45–18:45
                - generic [ref=e377]: System
          - listitem [ref=e385]:
            - group [ref=e386]:
              - generic "27/10/2026 15:15 Priya Shah cancelled Thames 27/10/2026 17:15–18:15 System" [ref=e387] [cursor=pointer]:
                - time [ref=e388]: 27/10/2026 15:15
                - generic [ref=e389]: Priya Shah cancelled Thames 27/10/2026 17:15–18:15
                - generic [ref=e391]: System
          - listitem [ref=e399]:
            - group [ref=e400]:
              - generic "27/10/2026 14:45 Priya Shah booked Focus Pod 2 30/10/2026 14:45–15:45 System" [ref=e401] [cursor=pointer]:
                - time [ref=e402]: 27/10/2026 14:45
                - generic [ref=e403]: Priya Shah booked Focus Pod 2 30/10/2026 14:45–15:45
                - generic [ref=e405]: System
          - listitem [ref=e413]:
            - group [ref=e414]:
              - generic "27/10/2026 14:15 Priya Shah booked Focus Pod 2 28/10/2026 14:15–16:15 System" [ref=e415] [cursor=pointer]:
                - time [ref=e416]: 27/10/2026 14:15
                - generic [ref=e417]: Priya Shah booked Focus Pod 2 28/10/2026 14:15–16:15
                - generic [ref=e419]: System
          - listitem [ref=e427]:
            - group [ref=e428]:
              - generic "26/10/2026 17:15 Priya Shah booked Thames 27/10/2026 17:15–18:15 System" [ref=e429] [cursor=pointer]:
                - time [ref=e430]: 26/10/2026 17:15
                - generic [ref=e431]: Priya Shah booked Thames 27/10/2026 17:15–18:15
                - generic [ref=e433]: System
        - navigation "Pages" [ref=e441]:
          - paragraph [ref=e442]: 51–75 of 143 entries · page 3 of 6
          - list [ref=e443]:
            - listitem [ref=e444]:
              - link "Previous" [ref=e445] [cursor=pointer]:
                - /url: "?page=2"
            - listitem [ref=e449]:
              - link "Page 1" [ref=e450] [cursor=pointer]:
                - /url: "?page=1"
                - text: "1"
            - listitem [ref=e451]:
              - link "Page 2" [ref=e452] [cursor=pointer]:
                - /url: "?page=2"
                - text: "2"
            - listitem [ref=e453]:
              - link "Page 3" [ref=e454] [cursor=pointer]:
                - /url: "?page=3"
                - text: "3"
            - listitem [ref=e455]:
              - link "Page 4" [ref=e456] [cursor=pointer]:
                - /url: "?page=4"
                - text: "4"
            - listitem [aria-hidden] [ref=e457]: …
            - listitem [ref=e458]:
              - link "Page 6" [ref=e459] [cursor=pointer]:
                - /url: "?page=6"
                - text: "6"
            - listitem [ref=e460]:
              - link "Next" [active] [ref=e461] [cursor=pointer]:
                - /url: "?page=4"
```

# Test source

```ts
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
  210 |       await expect(comp, `${r.id} has a ${name} component`).toHaveCount(1);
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
> 226 |       expect(text, `${r.id} shows ${field.source}`).toContain(expected);
      |                                                     ^ Error: entries shows seed.cateringItems[vegan-lunch-box].name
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
  311 |   await expect(page).toHaveScreenshot(`${screenId}-${state}-${width}.png`, { fullPage: true, animations: 'disabled', maxDiffPixelRatio: 0.001 });
  312 | }
  313 | 
```