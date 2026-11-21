# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\activity.spec.ts >> activity · member-own · 1440
- Location: support\suite.ts:19:7

# Error details

```
Error: entries shows seed.cateringItems[breakfast-pastries].name

expect(received).toContain(expected) // indexOf

Expected substring: "Breakfast pastries"
Received string:    "23/11/2026 09:13Sam Okafor booked Hampstead 25/11/2026 09:00–10:00SystemEnd—none → 25/11/2026 10:00 Start—none → 25/11/2026 09:00 Title—none → 1:1 Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data22/11/2026 10:00Sam Okafor booked Pool Car 1 25/11/2026 09:00–15:00SystemEnd—none → 25/11/2026 15:00 Start—none → 25/11/2026 09:00 Title—none → Budget review Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data20/11/2026 16:00Sam Okafor booked Focus Pod 1 23/11/2026 10:15–11:15SystemEnd—none → 23/11/2026 11:15 Start—none → 23/11/2026 10:15 Title—none → Interview prep Status—none → Confirmed Attendees—none → 1 Why: Seeded demo data19/11/2026 08:45Sam Okafor booked Pool Car 1 20/11/2026 08:45–16:45SystemEnd—none → 20/11/2026 16:45 Start—none → 20/11/2026 08:45 Title—none → Airport pick-up Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data18/11/2026 10:00Sam Okafor booked Focus Pod 1 01/12/2026 11:00–12:00SystemEnd—none → 01/12/2026 12:00 Start—none → 01/12/2026 11:00 Title—none → Interview Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data17/11/2026 23:15Sam Okafor cancelled Focus Pod 1 18/11/2026 09:15–11:15SystemStatusConfirmed → Cancelled Cancelled at—none → 17/11/2026 23:15 Cancelled by—none → 00000000-0000-4000-8000-100000000002 Cancellation reason—none → Meeting moved online Why: Meeting moved online17/11/2026 12:00Sam Okafor booked Pool Car 2 19/11/2026 12:00–17:00SystemEnd—none → 19/11/2026 17:00 Start—none → 19/11/2026 12:00 Title—none → Site visit Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data16/11/2026 15:15Sam Okafor booked Kew 19/11/2026 15:15–18:15SystemEnd—none → 19/11/2026 18:15 Start—none → 19/11/2026 15:15 Title—none → Workshop Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data15/11/2026 11:30Sam Okafor booked Thames 18/11/2026 11:30–13:30SystemEnd—none → 18/11/2026 13:30 Start—none → 18/11/2026 11:30 Title—none → Supplier meeting Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data14/11/2026 17:30Sam Okafor booked Kew 20/11/2026 17:30–18:30SystemEnd—none → 20/11/2026 18:30 Start—none → 20/11/2026 17:30 Title—none → Interview Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data14/11/2026 16:15Sam Okafor booked Board Room 16/11/2026 16:15–18:15SystemEnd—none → 16/11/2026 18:15 Start—none → 16/11/2026 16:15 Title—none → Supplier meeting Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data13/11/2026 14:15Sam Okafor booked Board Room 17/11/2026 14:15–15:15SystemEnd—none → 17/11/2026 15:15 Start—none → 17/11/2026 14:15 Title—none → Budget review Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data13/11/2026 09:15Sam Okafor booked Focus Pod 1 18/11/2026 09:15–11:15SystemEnd—none → 18/11/2026 11:15 Start—none → 18/11/2026 09:15 Title—none → Retrospective Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data12/11/2026 11:30Sam Okafor booked Focus Pod 1 13/11/2026 11:30–12:30SystemEnd—none → 13/11/2026 12:30 Start—none → 13/11/2026 11:30 Title—none → Design review Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data11/11/2026 12:45Sam Okafor booked Thames 12/11/2026 12:45–13:45SystemEnd—none → 12/11/2026 13:45 Start—none → 12/11/2026 12:45 Title—none → Retrospective Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data11/11/2026 08:00Sam Okafor booked Pool Car 1 16/11/2026 08:00–16:00SystemEnd—none → 16/11/2026 16:00 Start—none → 16/11/2026 08:00 Title—none → Client visit Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data10/11/2026 17:30Sam Okafor booked Thames 11/11/2026 17:30–18:30SystemEnd—none → 11/11/2026 18:30 Start—none → 11/11/2026 17:30 Title—none → Supplier meeting Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data10/11/2026 16:15Sam Okafor booked Kew 12/11/2026 16:15–18:15SystemEnd—none → 12/11/2026 18:15 Start—none → 12/11/2026 16:15 Title—none → Sprint planning Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data09/11/2026 16:30Sam Okafor booked Hampstead 10/11/2026 16:30–17:30SystemEnd—none → 10/11/2026 17:30 Start—none → 10/11/2026 16:30 Title—none → Sprint planning Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data09/11/2026 09:45Sam Okafor booked Board Room 11/11/2026 09:45–11:45SystemEnd—none → 11/11/2026 11:45 Start—none → 11/11/2026 09:45 Title—none → Retrospective Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data09/11/2026 07:00Sam Okafor cancelled Focus Pod 2 09/11/2026 10:00–12:00SystemStatusConfirmed → Cancelled Cancelled at—none → 09/11/2026 07:00 Cancelled by—none → 00000000-0000-4000-8000-100000000002 Cancellation reason—none → Meeting moved online Why: Meeting moved online07/11/2026 13:30Sam Okafor booked Kew 11/11/2026 13:30–15:30SystemEnd—none → 11/11/2026 15:30 Start—none → 11/11/2026 13:30 Title—none → Interview Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data07/11/2026 09:30Sam Okafor booked Thames 10/11/2026 09:30–11:30SystemEnd—none → 10/11/2026 11:30 Start—none → 10/11/2026 09:30 Title—none → Interview Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data07/11/2026 09:15Sam Okafor booked Focus Pod 2 13/11/2026 09:15–10:45SystemEnd—none → 13/11/2026 10:45 Start—none → 13/11/2026 09:15 Title—none → Client call Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data06/11/2026 13:15Sam Okafor booked Focus Pod 2 09/11/2026 13:15–14:15SystemEnd—none → 09/11/2026 14:15 Start—none → 09/11/2026 13:15 Title—none → Sprint planning Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data1–25 of 124 entries · page 1 of 5Previous12…5Next"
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
        - heading "Activity" [level=1] [ref=e30]
        - paragraph [ref=e31]: Sam Okafor’s activity, newest first · Times are UK time.
      - search "Filter activity" [ref=e33]:
        - generic [ref=e34]:
          - generic [ref=e35]:
            - generic [ref=e36]: User
            - combobox "User" [disabled] [ref=e38]:
              - option "Sam Okafor" [selected]
            - paragraph [ref=e39]: Members see only their own activity.
          - generic [ref=e40]:
            - generic [ref=e41]: Entity
            - combobox "Entity" [ref=e43] [cursor=pointer]:
              - option "Any entity" [selected]
              - option "Booking"
              - option "Catering order"
          - generic [ref=e44]:
            - generic [ref=e45]: Action
            - combobox "Action" [ref=e47] [cursor=pointer]:
              - option "Any action" [selected]
              - option "Booking created"
              - option "Booking cancelled"
              - option "Booking released"
              - option "Catering ordered"
          - generic [ref=e48]:
            - generic [ref=e49]: Channel
            - combobox "Channel" [ref=e51] [cursor=pointer]:
              - option "Any channel" [selected]
              - option "UI"
              - option "Assistant"
              - option "System"
          - generic [ref=e52]:
            - generic [ref=e53]: From
            - generic [ref=e54]:
              - textbox "From" [ref=e55]:
                - /placeholder: dd/mm/yyyy
              - button "Choose date" [ref=e56] [cursor=pointer]
            - paragraph [ref=e60]: dd/mm/yyyy
          - generic [ref=e61]:
            - generic [ref=e62]: To
            - generic [ref=e63]:
              - textbox "To" [ref=e64]:
                - /placeholder: dd/mm/yyyy
              - button "Choose date" [ref=e65] [cursor=pointer]
            - paragraph [ref=e69]: dd/mm/yyyy
          - button "Filter activity" [ref=e71] [cursor=pointer]
      - generic [ref=e76]:
        - list "Activity entries, newest first" [ref=e77]:
          - listitem [ref=e78]:
            - group [ref=e79]:
              - generic "23/11/2026 09:13 Sam Okafor booked Hampstead 25/11/2026 09:00–10:00 System" [ref=e80] [cursor=pointer]:
                - time [ref=e81]: 23/11/2026 09:13
                - generic [ref=e82]: Sam Okafor booked Hampstead 25/11/2026 09:00–10:00
                - generic [ref=e84]: System
          - listitem [ref=e92]:
            - group [ref=e93]:
              - generic "22/11/2026 10:00 Sam Okafor booked Pool Car 1 25/11/2026 09:00–15:00 System" [ref=e94] [cursor=pointer]:
                - time [ref=e95]: 22/11/2026 10:00
                - generic [ref=e96]: Sam Okafor booked Pool Car 1 25/11/2026 09:00–15:00
                - generic [ref=e98]: System
          - listitem [ref=e106]:
            - group [ref=e107]:
              - generic "20/11/2026 16:00 Sam Okafor booked Focus Pod 1 23/11/2026 10:15–11:15 System" [ref=e108] [cursor=pointer]:
                - time [ref=e109]: 20/11/2026 16:00
                - generic [ref=e110]: Sam Okafor booked Focus Pod 1 23/11/2026 10:15–11:15
                - generic [ref=e112]: System
          - listitem [ref=e120]:
            - group [ref=e121]:
              - generic "19/11/2026 08:45 Sam Okafor booked Pool Car 1 20/11/2026 08:45–16:45 System" [ref=e122] [cursor=pointer]:
                - time [ref=e123]: 19/11/2026 08:45
                - generic [ref=e124]: Sam Okafor booked Pool Car 1 20/11/2026 08:45–16:45
                - generic [ref=e126]: System
          - listitem [ref=e134]:
            - group [ref=e135]:
              - generic "18/11/2026 10:00 Sam Okafor booked Focus Pod 1 01/12/2026 11:00–12:00 System" [ref=e136] [cursor=pointer]:
                - time [ref=e137]: 18/11/2026 10:00
                - generic [ref=e138]: Sam Okafor booked Focus Pod 1 01/12/2026 11:00–12:00
                - generic [ref=e140]: System
          - listitem [ref=e148]:
            - group [ref=e149]:
              - generic "17/11/2026 23:15 Sam Okafor cancelled Focus Pod 1 18/11/2026 09:15–11:15 System" [ref=e150] [cursor=pointer]:
                - time [ref=e151]: 17/11/2026 23:15
                - generic [ref=e152]: Sam Okafor cancelled Focus Pod 1 18/11/2026 09:15–11:15
                - generic [ref=e154]: System
          - listitem [ref=e162]:
            - group [ref=e163]:
              - generic "17/11/2026 12:00 Sam Okafor booked Pool Car 2 19/11/2026 12:00–17:00 System" [ref=e164] [cursor=pointer]:
                - time [ref=e165]: 17/11/2026 12:00
                - generic [ref=e166]: Sam Okafor booked Pool Car 2 19/11/2026 12:00–17:00
                - generic [ref=e168]: System
          - listitem [ref=e176]:
            - group [ref=e177]:
              - generic "16/11/2026 15:15 Sam Okafor booked Kew 19/11/2026 15:15–18:15 System" [ref=e178] [cursor=pointer]:
                - time [ref=e179]: 16/11/2026 15:15
                - generic [ref=e180]: Sam Okafor booked Kew 19/11/2026 15:15–18:15
                - generic [ref=e182]: System
          - listitem [ref=e190]:
            - group [ref=e191]:
              - generic "15/11/2026 11:30 Sam Okafor booked Thames 18/11/2026 11:30–13:30 System" [ref=e192] [cursor=pointer]:
                - time [ref=e193]: 15/11/2026 11:30
                - generic [ref=e194]: Sam Okafor booked Thames 18/11/2026 11:30–13:30
                - generic [ref=e196]: System
          - listitem [ref=e204]:
            - group [ref=e205]:
              - generic "14/11/2026 17:30 Sam Okafor booked Kew 20/11/2026 17:30–18:30 System" [ref=e206] [cursor=pointer]:
                - time [ref=e207]: 14/11/2026 17:30
                - generic [ref=e208]: Sam Okafor booked Kew 20/11/2026 17:30–18:30
                - generic [ref=e210]: System
          - listitem [ref=e218]:
            - group [ref=e219]:
              - generic "14/11/2026 16:15 Sam Okafor booked Board Room 16/11/2026 16:15–18:15 System" [ref=e220] [cursor=pointer]:
                - time [ref=e221]: 14/11/2026 16:15
                - generic [ref=e222]: Sam Okafor booked Board Room 16/11/2026 16:15–18:15
                - generic [ref=e224]: System
          - listitem [ref=e232]:
            - group [ref=e233]:
              - generic "13/11/2026 14:15 Sam Okafor booked Board Room 17/11/2026 14:15–15:15 System" [ref=e234] [cursor=pointer]:
                - time [ref=e235]: 13/11/2026 14:15
                - generic [ref=e236]: Sam Okafor booked Board Room 17/11/2026 14:15–15:15
                - generic [ref=e238]: System
          - listitem [ref=e246]:
            - group [ref=e247]:
              - generic "13/11/2026 09:15 Sam Okafor booked Focus Pod 1 18/11/2026 09:15–11:15 System" [ref=e248] [cursor=pointer]:
                - time [ref=e249]: 13/11/2026 09:15
                - generic [ref=e250]: Sam Okafor booked Focus Pod 1 18/11/2026 09:15–11:15
                - generic [ref=e252]: System
          - listitem [ref=e260]:
            - group [ref=e261]:
              - generic "12/11/2026 11:30 Sam Okafor booked Focus Pod 1 13/11/2026 11:30–12:30 System" [ref=e262] [cursor=pointer]:
                - time [ref=e263]: 12/11/2026 11:30
                - generic [ref=e264]: Sam Okafor booked Focus Pod 1 13/11/2026 11:30–12:30
                - generic [ref=e266]: System
          - listitem [ref=e274]:
            - group [ref=e275]:
              - generic "11/11/2026 12:45 Sam Okafor booked Thames 12/11/2026 12:45–13:45 System" [ref=e276] [cursor=pointer]:
                - time [ref=e277]: 11/11/2026 12:45
                - generic [ref=e278]: Sam Okafor booked Thames 12/11/2026 12:45–13:45
                - generic [ref=e280]: System
          - listitem [ref=e288]:
            - group [ref=e289]:
              - generic "11/11/2026 08:00 Sam Okafor booked Pool Car 1 16/11/2026 08:00–16:00 System" [ref=e290] [cursor=pointer]:
                - time [ref=e291]: 11/11/2026 08:00
                - generic [ref=e292]: Sam Okafor booked Pool Car 1 16/11/2026 08:00–16:00
                - generic [ref=e294]: System
          - listitem [ref=e302]:
            - group [ref=e303]:
              - generic "10/11/2026 17:30 Sam Okafor booked Thames 11/11/2026 17:30–18:30 System" [ref=e304] [cursor=pointer]:
                - time [ref=e305]: 10/11/2026 17:30
                - generic [ref=e306]: Sam Okafor booked Thames 11/11/2026 17:30–18:30
                - generic [ref=e308]: System
          - listitem [ref=e316]:
            - group [ref=e317]:
              - generic "10/11/2026 16:15 Sam Okafor booked Kew 12/11/2026 16:15–18:15 System" [ref=e318] [cursor=pointer]:
                - time [ref=e319]: 10/11/2026 16:15
                - generic [ref=e320]: Sam Okafor booked Kew 12/11/2026 16:15–18:15
                - generic [ref=e322]: System
          - listitem [ref=e330]:
            - group [ref=e331]:
              - generic "09/11/2026 16:30 Sam Okafor booked Hampstead 10/11/2026 16:30–17:30 System" [ref=e332] [cursor=pointer]:
                - time [ref=e333]: 09/11/2026 16:30
                - generic [ref=e334]: Sam Okafor booked Hampstead 10/11/2026 16:30–17:30
                - generic [ref=e336]: System
          - listitem [ref=e344]:
            - group [ref=e345]:
              - generic "09/11/2026 09:45 Sam Okafor booked Board Room 11/11/2026 09:45–11:45 System" [ref=e346] [cursor=pointer]:
                - time [ref=e347]: 09/11/2026 09:45
                - generic [ref=e348]: Sam Okafor booked Board Room 11/11/2026 09:45–11:45
                - generic [ref=e350]: System
          - listitem [ref=e358]:
            - group [ref=e359]:
              - generic "09/11/2026 07:00 Sam Okafor cancelled Focus Pod 2 09/11/2026 10:00–12:00 System" [ref=e360] [cursor=pointer]:
                - time [ref=e361]: 09/11/2026 07:00
                - generic [ref=e362]: Sam Okafor cancelled Focus Pod 2 09/11/2026 10:00–12:00
                - generic [ref=e364]: System
          - listitem [ref=e372]:
            - group [ref=e373]:
              - generic "07/11/2026 13:30 Sam Okafor booked Kew 11/11/2026 13:30–15:30 System" [ref=e374] [cursor=pointer]:
                - time [ref=e375]: 07/11/2026 13:30
                - generic [ref=e376]: Sam Okafor booked Kew 11/11/2026 13:30–15:30
                - generic [ref=e378]: System
          - listitem [ref=e386]:
            - group [ref=e387]:
              - generic "07/11/2026 09:30 Sam Okafor booked Thames 10/11/2026 09:30–11:30 System" [ref=e388] [cursor=pointer]:
                - time [ref=e389]: 07/11/2026 09:30
                - generic [ref=e390]: Sam Okafor booked Thames 10/11/2026 09:30–11:30
                - generic [ref=e392]: System
          - listitem [ref=e400]:
            - group [ref=e401]:
              - generic "07/11/2026 09:15 Sam Okafor booked Focus Pod 2 13/11/2026 09:15–10:45 System" [ref=e402] [cursor=pointer]:
                - time [ref=e403]: 07/11/2026 09:15
                - generic [ref=e404]: Sam Okafor booked Focus Pod 2 13/11/2026 09:15–10:45
                - generic [ref=e406]: System
          - listitem [ref=e414]:
            - group [ref=e415]:
              - generic "06/11/2026 13:15 Sam Okafor booked Focus Pod 2 09/11/2026 13:15–14:15 System" [ref=e416] [cursor=pointer]:
                - time [ref=e417]: 06/11/2026 13:15
                - generic [ref=e418]: Sam Okafor booked Focus Pod 2 09/11/2026 13:15–14:15
                - generic [ref=e420]: System
        - navigation "Pages" [ref=e428]:
          - paragraph [ref=e429]: 1–25 of 124 entries · page 1 of 5
          - list [ref=e430]:
            - listitem [ref=e431]:
              - link "Previous" [disabled] [ref=e432]
            - listitem [ref=e436]:
              - link "Page 1" [ref=e437] [cursor=pointer]:
                - /url: "?page=1"
                - text: "1"
            - listitem [ref=e438]:
              - link "Page 2" [ref=e439] [cursor=pointer]:
                - /url: "?page=2"
                - text: "2"
            - listitem [aria-hidden] [ref=e440]: …
            - listitem [ref=e441]:
              - link "Page 5" [ref=e442] [cursor=pointer]:
                - /url: "?page=5"
                - text: "5"
            - listitem [ref=e443]:
              - link "Next" [ref=e444] [cursor=pointer]:
                - /url: "?page=2"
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
      |                                                     ^ Error: entries shows seed.cateringItems[breakfast-pastries].name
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