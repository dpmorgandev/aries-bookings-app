# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\activity.spec.ts >> activity · ready · 1440
- Location: support\suite.ts:19:7

# Error details

```
Error: entries shows seed.cateringItems[sandwich-platter].name

expect(received).toContain(expected) // indexOf

Expected substring: "Sandwich platter"
Received string:    "23/11/2026 09:30Priya Shah booked Board Room 03/12/2026 10:00–12:00SystemEnd—none → 03/12/2026 12:00 Start—none → 03/12/2026 10:00 Title—none → Board meeting Status—none → Confirmed Attendees—none → 10 Why: Seeded demo data23/11/2026 09:13Sam Okafor booked Hampstead 25/11/2026 09:00–10:00SystemEnd—none → 25/11/2026 10:00 Start—none → 25/11/2026 09:00 Title—none → 1:1 Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data22/11/2026 16:00Aisha Rahman requested Board Room 26/11/2026 14:00–16:00SystemEnd—none → 26/11/2026 16:00 Start—none → 26/11/2026 14:00 Title—none → Design review Status—none → Pending Attendees—none → 9 Why: Seeded demo data22/11/2026 10:00Sam Okafor booked Pool Car 1 25/11/2026 09:00–15:00SystemEnd—none → 25/11/2026 15:00 Start—none → 25/11/2026 09:00 Title—none → Budget review Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data22/11/2026 10:00Ben Carter booked Thames 25/11/2026 15:00–17:00SystemEnd—none → 25/11/2026 17:00 Start—none → 25/11/2026 15:00 Title—none → Supplier meeting Status—none → Confirmed Attendees—none → 6 Why: Seeded demo data22/11/2026 10:00Aisha Rahman booked Focus Pod 2 25/11/2026 14:00–15:00SystemEnd—none → 25/11/2026 15:00 Start—none → 25/11/2026 14:00 Title—none → Team stand-up Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data22/11/2026 10:00Priya Shah booked Board Room 24/11/2026 13:00–16:00SystemEnd—none → 24/11/2026 16:00 Start—none → 24/11/2026 13:00 Title—none → Supplier meeting Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data21/11/2026 10:00Maya Chen booked Pool Car 2 26/11/2026 08:00–12:00SystemEnd—none → 26/11/2026 12:00 Start—none → 26/11/2026 08:00 Title—none → Interview Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data20/11/2026 16:00Sam Okafor booked Focus Pod 1 23/11/2026 10:15–11:15SystemEnd—none → 23/11/2026 11:15 Start—none → 23/11/2026 10:15 Title—none → Interview prep Status—none → Confirmed Attendees—none → 1 Why: Seeded demo data20/11/2026 10:45Tom Hughes cancelled Focus Pod 1 20/11/2026 12:45–13:45SystemStatusConfirmed → Cancelled Cancelled at—none → 20/11/2026 10:45 Cancelled by—none → 00000000-0000-4000-8000-100000000005 Cancellation reason—none → Meeting moved online Why: Meeting moved online20/11/2026 10:00Ben Carter booked Board Room 02/12/2026 14:00–15:00SystemEnd—none → 02/12/2026 15:00 Start—none → 02/12/2026 14:00 Title—none → Client call Status—none → Confirmed Attendees—none → 2 Why: Seeded demo data20/11/2026 10:00Tom Hughes booked Hampstead 27/11/2026 14:00–15:00SystemEnd—none → 27/11/2026 15:00 Start—none → 27/11/2026 14:00 Title—none → Sprint planning Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data20/11/2026 10:00Jordan Lee booked Kew 26/11/2026 10:00–11:00SystemEnd—none → 26/11/2026 11:00 Start—none → 26/11/2026 10:00 Title—none → Retrospective Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data20/11/2026 10:00Ben Carter booked Kew 24/11/2026 11:00–12:30SystemEnd—none → 24/11/2026 12:30 Start—none → 24/11/2026 11:00 Title—none → Design review Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data20/11/2026 09:00Maya Chen booked Thames 24/11/2026 14:00–15:00SystemEnd—none → 24/11/2026 15:00 Start—none → 24/11/2026 14:00 Title—none → Client call Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data20/11/2026 02:15Maya Chen cancelled Pool Car 2 20/11/2026 11:15–19:15SystemStatusConfirmed → Cancelled Cancelled at—none → 20/11/2026 02:15 Cancelled by—none → 00000000-0000-4000-8000-100000000003 Cancellation reason—none → Meeting moved online Why: Meeting moved online19/11/2026 20:30Tom Hughes cancelled Focus Pod 1 20/11/2026 09:30–11:30SystemStatusConfirmed → Cancelled Cancelled at—none → 19/11/2026 20:30 Cancelled by—none → 00000000-0000-4000-8000-100000000005 Cancellation reason—none → Meeting moved online Why: Meeting moved online19/11/2026 15:00Tom Hughes booked Board Room 27/11/2026 09:00–12:30SystemEnd—none → 27/11/2026 12:30 Start—none → 27/11/2026 09:00 Title—none → Quarterly planning and cross-team dependency review with the London, Manchester and Edinburgh delivery leads Status—none → Confirmed Attendees—none → 11 Why: Seeded demo data19/11/2026 14:00Tom Hughes booked Kew 20/11/2026 14:00–16:00SystemEnd—none → 20/11/2026 16:00 Start—none → 20/11/2026 14:00 Title—none → Design review Status—none → Confirmed Attendees—none → 6 Why: Seeded demo data19/11/2026 11:30Priya Shah booked Focus Pod 1 20/11/2026 11:30–12:30SystemEnd—none → 20/11/2026 12:30 Start—none → 20/11/2026 11:30 Title—none → Design review Status—none → Confirmed Attendees—none → 1 Why: Seeded demo data19/11/2026 10:15Ben Carter booked Kew 20/11/2026 10:15–12:15SystemEnd—none → 20/11/2026 12:15 Start—none → 20/11/2026 10:15 Title—none → Design review Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data19/11/2026 10:00Maya Chen booked Thames 03/12/2026 14:00–15:00SystemEnd—none → 03/12/2026 15:00 Start—none → 03/12/2026 14:00 Title—none → Budget review Status—none → Confirmed Attendees—none → 5 Why: Seeded demo data19/11/2026 10:00Jordan Lee booked Thames 24/11/2026 10:00–11:00SystemEnd—none → 24/11/2026 11:00 Start—none → 24/11/2026 10:00 Title—none → Supplier meeting Status—none → Confirmed Attendees—none → 4 Why: Seeded demo data19/11/2026 08:45Sam Okafor booked Pool Car 1 20/11/2026 08:45–16:45SystemEnd—none → 20/11/2026 16:45 Start—none → 20/11/2026 08:45 Title—none → Airport pick-up Status—none → Confirmed Attendees—none → 3 Why: Seeded demo data18/11/2026 17:00Aisha Rahman cancelled Hampstead 19/11/2026 11:00–12:00SystemStatusConfirmed → Cancelled Cancelled at—none → 18/11/2026 17:00 Cancelled by—none → 00000000-0000-4000-8000-100000000006 Cancellation reason—none → Meeting moved online Why: Meeting moved online1–25 of 914 entries · page 1 of 37Previous12…37Next"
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
        - list "Activity entries, newest first" [ref=e84]:
          - listitem [ref=e85]:
            - group [ref=e86]:
              - generic "23/11/2026 09:30 Priya Shah booked Board Room 03/12/2026 10:00–12:00 System" [ref=e87] [cursor=pointer]:
                - time [ref=e88]: 23/11/2026 09:30
                - generic [ref=e89]: Priya Shah booked Board Room 03/12/2026 10:00–12:00
                - generic [ref=e91]: System
          - listitem [ref=e99]:
            - group [ref=e100]:
              - generic "23/11/2026 09:13 Sam Okafor booked Hampstead 25/11/2026 09:00–10:00 System" [ref=e101] [cursor=pointer]:
                - time [ref=e102]: 23/11/2026 09:13
                - generic [ref=e103]: Sam Okafor booked Hampstead 25/11/2026 09:00–10:00
                - generic [ref=e105]: System
          - listitem [ref=e113]:
            - group [ref=e114]:
              - generic "22/11/2026 16:00 Aisha Rahman requested Board Room 26/11/2026 14:00–16:00 System" [ref=e115] [cursor=pointer]:
                - time [ref=e116]: 22/11/2026 16:00
                - generic [ref=e117]: Aisha Rahman requested Board Room 26/11/2026 14:00–16:00
                - generic [ref=e119]: System
          - listitem [ref=e127]:
            - group [ref=e128]:
              - generic "22/11/2026 10:00 Sam Okafor booked Pool Car 1 25/11/2026 09:00–15:00 System" [ref=e129] [cursor=pointer]:
                - time [ref=e130]: 22/11/2026 10:00
                - generic [ref=e131]: Sam Okafor booked Pool Car 1 25/11/2026 09:00–15:00
                - generic [ref=e133]: System
          - listitem [ref=e141]:
            - group [ref=e142]:
              - generic "22/11/2026 10:00 Ben Carter booked Thames 25/11/2026 15:00–17:00 System" [ref=e143] [cursor=pointer]:
                - time [ref=e144]: 22/11/2026 10:00
                - generic [ref=e145]: Ben Carter booked Thames 25/11/2026 15:00–17:00
                - generic [ref=e147]: System
          - listitem [ref=e155]:
            - group [ref=e156]:
              - generic "22/11/2026 10:00 Aisha Rahman booked Focus Pod 2 25/11/2026 14:00–15:00 System" [ref=e157] [cursor=pointer]:
                - time [ref=e158]: 22/11/2026 10:00
                - generic [ref=e159]: Aisha Rahman booked Focus Pod 2 25/11/2026 14:00–15:00
                - generic [ref=e161]: System
          - listitem [ref=e169]:
            - group [ref=e170]:
              - generic "22/11/2026 10:00 Priya Shah booked Board Room 24/11/2026 13:00–16:00 System" [ref=e171] [cursor=pointer]:
                - time [ref=e172]: 22/11/2026 10:00
                - generic [ref=e173]: Priya Shah booked Board Room 24/11/2026 13:00–16:00
                - generic [ref=e175]: System
          - listitem [ref=e183]:
            - group [ref=e184]:
              - generic "21/11/2026 10:00 Maya Chen booked Pool Car 2 26/11/2026 08:00–12:00 System" [ref=e185] [cursor=pointer]:
                - time [ref=e186]: 21/11/2026 10:00
                - generic [ref=e187]: Maya Chen booked Pool Car 2 26/11/2026 08:00–12:00
                - generic [ref=e189]: System
          - listitem [ref=e197]:
            - group [ref=e198]:
              - generic "20/11/2026 16:00 Sam Okafor booked Focus Pod 1 23/11/2026 10:15–11:15 System" [ref=e199] [cursor=pointer]:
                - time [ref=e200]: 20/11/2026 16:00
                - generic [ref=e201]: Sam Okafor booked Focus Pod 1 23/11/2026 10:15–11:15
                - generic [ref=e203]: System
          - listitem [ref=e211]:
            - group [ref=e212]:
              - generic "20/11/2026 10:45 Tom Hughes cancelled Focus Pod 1 20/11/2026 12:45–13:45 System" [ref=e213] [cursor=pointer]:
                - time [ref=e214]: 20/11/2026 10:45
                - generic [ref=e215]: Tom Hughes cancelled Focus Pod 1 20/11/2026 12:45–13:45
                - generic [ref=e217]: System
          - listitem [ref=e225]:
            - group [ref=e226]:
              - generic "20/11/2026 10:00 Ben Carter booked Board Room 02/12/2026 14:00–15:00 System" [ref=e227] [cursor=pointer]:
                - time [ref=e228]: 20/11/2026 10:00
                - generic [ref=e229]: Ben Carter booked Board Room 02/12/2026 14:00–15:00
                - generic [ref=e231]: System
          - listitem [ref=e239]:
            - group [ref=e240]:
              - generic "20/11/2026 10:00 Tom Hughes booked Hampstead 27/11/2026 14:00–15:00 System" [ref=e241] [cursor=pointer]:
                - time [ref=e242]: 20/11/2026 10:00
                - generic [ref=e243]: Tom Hughes booked Hampstead 27/11/2026 14:00–15:00
                - generic [ref=e245]: System
          - listitem [ref=e253]:
            - group [ref=e254]:
              - generic "20/11/2026 10:00 Jordan Lee booked Kew 26/11/2026 10:00–11:00 System" [ref=e255] [cursor=pointer]:
                - time [ref=e256]: 20/11/2026 10:00
                - generic [ref=e257]: Jordan Lee booked Kew 26/11/2026 10:00–11:00
                - generic [ref=e259]: System
          - listitem [ref=e267]:
            - group [ref=e268]:
              - generic "20/11/2026 10:00 Ben Carter booked Kew 24/11/2026 11:00–12:30 System" [ref=e269] [cursor=pointer]:
                - time [ref=e270]: 20/11/2026 10:00
                - generic [ref=e271]: Ben Carter booked Kew 24/11/2026 11:00–12:30
                - generic [ref=e273]: System
          - listitem [ref=e281]:
            - group [ref=e282]:
              - generic "20/11/2026 09:00 Maya Chen booked Thames 24/11/2026 14:00–15:00 System" [ref=e283] [cursor=pointer]:
                - time [ref=e284]: 20/11/2026 09:00
                - generic [ref=e285]: Maya Chen booked Thames 24/11/2026 14:00–15:00
                - generic [ref=e287]: System
          - listitem [ref=e295]:
            - group [ref=e296]:
              - generic "20/11/2026 02:15 Maya Chen cancelled Pool Car 2 20/11/2026 11:15–19:15 System" [ref=e297] [cursor=pointer]:
                - time [ref=e298]: 20/11/2026 02:15
                - generic [ref=e299]: Maya Chen cancelled Pool Car 2 20/11/2026 11:15–19:15
                - generic [ref=e301]: System
          - listitem [ref=e309]:
            - group [ref=e310]:
              - generic "19/11/2026 20:30 Tom Hughes cancelled Focus Pod 1 20/11/2026 09:30–11:30 System" [ref=e311] [cursor=pointer]:
                - time [ref=e312]: 19/11/2026 20:30
                - generic [ref=e313]: Tom Hughes cancelled Focus Pod 1 20/11/2026 09:30–11:30
                - generic [ref=e315]: System
          - listitem [ref=e323]:
            - group [ref=e324]:
              - generic "19/11/2026 15:00 Tom Hughes booked Board Room 27/11/2026 09:00–12:30 System" [ref=e325] [cursor=pointer]:
                - time [ref=e326]: 19/11/2026 15:00
                - generic [ref=e327]: Tom Hughes booked Board Room 27/11/2026 09:00–12:30
                - generic [ref=e329]: System
          - listitem [ref=e337]:
            - group [ref=e338]:
              - generic "19/11/2026 14:00 Tom Hughes booked Kew 20/11/2026 14:00–16:00 System" [ref=e339] [cursor=pointer]:
                - time [ref=e340]: 19/11/2026 14:00
                - generic [ref=e341]: Tom Hughes booked Kew 20/11/2026 14:00–16:00
                - generic [ref=e343]: System
          - listitem [ref=e351]:
            - group [ref=e352]:
              - generic "19/11/2026 11:30 Priya Shah booked Focus Pod 1 20/11/2026 11:30–12:30 System" [ref=e353] [cursor=pointer]:
                - time [ref=e354]: 19/11/2026 11:30
                - generic [ref=e355]: Priya Shah booked Focus Pod 1 20/11/2026 11:30–12:30
                - generic [ref=e357]: System
          - listitem [ref=e365]:
            - group [ref=e366]:
              - generic "19/11/2026 10:15 Ben Carter booked Kew 20/11/2026 10:15–12:15 System" [ref=e367] [cursor=pointer]:
                - time [ref=e368]: 19/11/2026 10:15
                - generic [ref=e369]: Ben Carter booked Kew 20/11/2026 10:15–12:15
                - generic [ref=e371]: System
          - listitem [ref=e379]:
            - group [ref=e380]:
              - generic "19/11/2026 10:00 Maya Chen booked Thames 03/12/2026 14:00–15:00 System" [ref=e381] [cursor=pointer]:
                - time [ref=e382]: 19/11/2026 10:00
                - generic [ref=e383]: Maya Chen booked Thames 03/12/2026 14:00–15:00
                - generic [ref=e385]: System
          - listitem [ref=e393]:
            - group [ref=e394]:
              - generic "19/11/2026 10:00 Jordan Lee booked Thames 24/11/2026 10:00–11:00 System" [ref=e395] [cursor=pointer]:
                - time [ref=e396]: 19/11/2026 10:00
                - generic [ref=e397]: Jordan Lee booked Thames 24/11/2026 10:00–11:00
                - generic [ref=e399]: System
          - listitem [ref=e407]:
            - group [ref=e408]:
              - generic "19/11/2026 08:45 Sam Okafor booked Pool Car 1 20/11/2026 08:45–16:45 System" [ref=e409] [cursor=pointer]:
                - time [ref=e410]: 19/11/2026 08:45
                - generic [ref=e411]: Sam Okafor booked Pool Car 1 20/11/2026 08:45–16:45
                - generic [ref=e413]: System
          - listitem [ref=e421]:
            - group [ref=e422]:
              - generic "18/11/2026 17:00 Aisha Rahman cancelled Hampstead 19/11/2026 11:00–12:00 System" [ref=e423] [cursor=pointer]:
                - time [ref=e424]: 18/11/2026 17:00
                - generic [ref=e425]: Aisha Rahman cancelled Hampstead 19/11/2026 11:00–12:00
                - generic [ref=e427]: System
        - navigation "Pages" [ref=e435]:
          - paragraph [ref=e436]: 1–25 of 914 entries · page 1 of 37
          - list [ref=e437]:
            - listitem [ref=e438]:
              - link "Previous" [disabled] [ref=e439]
            - listitem [ref=e443]:
              - link "Page 1" [ref=e444] [cursor=pointer]:
                - /url: "?page=1"
                - text: "1"
            - listitem [ref=e445]:
              - link "Page 2" [ref=e446] [cursor=pointer]:
                - /url: "?page=2"
                - text: "2"
            - listitem [aria-hidden] [ref=e447]: …
            - listitem [ref=e448]:
              - link "Page 37" [ref=e449] [cursor=pointer]:
                - /url: "?page=37"
                - text: "37"
            - listitem [ref=e450]:
              - link "Next" [ref=e451] [cursor=pointer]:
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
      |                                                     ^ Error: entries shows seed.cateringItems[sandwich-platter].name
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